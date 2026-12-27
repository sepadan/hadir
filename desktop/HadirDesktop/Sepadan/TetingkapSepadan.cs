using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Cangkerang HADIR Desktop untuk SePadan. Dua WebView2 dengan profil berasingan: paparan aplikasi (fail terbenam, tiada rangkaian) dan
/// halaman MOEIS. Skrip paparan tidak dapat mencapai sesi MOEIS; halaman MOEIS tidak dapat menghantar arahan kepada aplikasi.
/// </summary>
public sealed class TetingkapSepadan : Form, IMarshalUi
{
    private const string AsalUi = "https://hadir-desktop.invalid";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } };

    private readonly StorSepadan _stor;
    private readonly HttpClient _http = PelayanSepadan.BuatHttp();
    private readonly AutostartManager _autostart;
    private readonly PengawalEnjin _enjin;
    private readonly WebView2 _ui = new() { Dock = DockStyle.Fill };
    private readonly WebView2 _moeis = new() { Visible = true };
    private readonly NotifyIcon _dulang;
    private readonly ToolStripMenuItem _menuEnjin = new("Mula");
    private readonly bool _mulaTersembunyi;
    private SimulatorMoeis? _sim;
    private PortalDemo? _demo;
    private bool _tutupSebenar, _uiSedia, _beritahuDulang;
    private int _tertunda;

    public PengawalEnjin Enjin => _enjin;
    internal WebView2 PaparanUi => _ui;
    internal WebView2 PaparanMoeis => _moeis;

    public TetingkapSepadan(StorSepadan? stor = null, bool mulaTersembunyi = false)
    {
        _stor = stor ?? new StorSepadan();
        _mulaTersembunyi = mulaTersembunyi;
        _autostart = new AutostartManager(new RegistryRunKey(), "\"" + Environment.ProcessPath + "\" --dulang", BinaanSepadan.NamaFolder);
        _enjin = new PengawalEnjin(_stor, BuatPortal, s => new HalamanMoeisWebView2(() => _moeis.CoreWebView2, this, s.Saluran == "ujian"));

        Text = BinaanSepadan.NamaPaparan;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(LogicalToDeviceUnits(1080), LogicalToDeviceUnits(740));
        MinimumSize = new Size(LogicalToDeviceUnits(480), LogicalToDeviceUnits(520));
        StartPosition = FormStartPosition.CenterScreen;
        using (var b = new Bitmap(new MemoryStream(SumberTerbenam.Bait("lencana.png")))) Icon = BuatIkon(b);
        // Di luar kawasan nampak, bukan tersembunyi: halaman yang disembunyikan boleh melambatkan skripnya.
        _moeis.SetBounds(-4000, 0, 1100, 800);
        Controls.Add(_moeis);
        Controls.Add(_ui);

        var menu = new ContextMenuStrip();
        menu.Items.Add("Buka HADIR Desktop", null, (_, _) => Tunjuk());
        menu.Items.Add(_menuEnjin);
        menu.Items.Add("Selaras sekarang", null, (_, _) => _enjin.SelarasSekarang());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Keluar", null, async (_, _) => await KeluarAsync());
        _menuEnjin.Click += (_, _) => { if (_enjin.Hidup) _enjin.Jeda(); else _enjin.Mula(); };
        _dulang = new NotifyIcon { Icon = Icon, Text = BinaanSepadan.NamaPaparan, ContextMenuStrip = menu, Visible = true };
        _dulang.DoubleClick += (_, _) => Tunjuk();
        _dulang.BalloonTipClicked += (_, _) => Tunjuk();

        _enjin.Berubah += () => { if (IsHandleCreated && Interlocked.Exchange(ref _tertunda, 1) == 0) BeginInvoke(HantarKeadaan); };
        _enjin.Makluman += (t, x) => { if (IsHandleCreated) BeginInvoke(() => _dulang.ShowBalloonTip(8000, t, x, ToolTipIcon.Info)); };
        SystemEvents.PowerModeChanged += Kuasa;
        SystemEvents.UserPreferenceChanged += TemaWindows;
        _ = Handle; // pegangan awal supaya enjin boleh berjalan semasa tetingkap tersembunyi
        BeginInvoke(async () => await MulaAsync());
    }

    private static Icon BuatIkon(Bitmap lencana)
    {
        using var b = new Bitmap(64, 64);
        using (var g = Graphics.FromImage(b)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; g.DrawImage(lencana, new Rectangle(0, 5, 64, 53)); }
        return Icon.FromHandle(b.GetHicon());
    }

    protected override void SetVisibleCore(bool value) => base.SetVisibleCore(value && (!_mulaTersembunyi || _dibuka));
    private bool _dibuka;

    public void Tunjuk()
    {
        _dibuka = true;
        Show();
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Activate();
        BringToFront();
    }

    // ---------- mula ----------

    private async Task MulaAsync()
    {
        Tema();
        try
        {
            await _ui.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(userDataFolder: Path.Combine(_stor.Folder, "webview-ui")));
            await _moeis.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(userDataFolder: Path.Combine(_stor.Folder, "webview-moeis")));
        }
        catch (Exception e)
        {
            MessageBox.Show(this, "Paparan tidak dapat dimulakan (" + e.GetType().Name + "). Pasang atau baiki Microsoft Edge WebView2 Runtime, kemudian buka semula aplikasi.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        var u = _ui.CoreWebView2;
        (u.Settings.AreDevToolsEnabled, u.Settings.AreDefaultContextMenusEnabled, u.Settings.IsStatusBarEnabled, u.Settings.AreBrowserAcceleratorKeysEnabled, u.Settings.IsZoomControlEnabled) = (false, false, false, false, false);
        u.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
        u.WebResourceRequested += LayanUi;
        u.NavigationStarting += (_, e) => e.Cancel = !e.Uri.StartsWith(AsalUi + "/", StringComparison.Ordinal);
        u.NewWindowRequested += (_, e) => e.Handled = true;
        u.WebMessageReceived += async (_, e) => { if (e.Source.StartsWith(AsalUi + "/", StringComparison.Ordinal)) await ArahanAsync(e.WebMessageAsJson); };
        u.Navigate(AsalUi + "/index.html");

        var m = _moeis.CoreWebView2;
        (m.Settings.IsWebMessageEnabled, m.Settings.IsPasswordAutosaveEnabled, m.Settings.IsGeneralAutofillEnabled, m.Settings.AreDevToolsEnabled) = (false, false, false, false);
        var pagar = new NavigationGuard([IdMeLoginEndpoints.IdMeOrigin, IdMeLoginEndpoints.MoeisOrigin, SimulatorMoeis.Asal]);
        m.NavigationStarting += (_, e) => e.Cancel = !AlamatMoeisDibenarkan(pagar, e.Uri);
        m.NewWindowRequested += (_, e) => { e.Handled = true; if (AlamatMoeisDibenarkan(pagar, e.Uri)) m.Navigate(e.Uri); };
        m.LaunchingExternalUriScheme += (_, e) => e.Cancel = true;
        m.DownloadStarting += (_, e) => e.Cancel = true;
        m.NavigationCompleted += async (_, _) => { if (_enjin.Gambaran.Enjin != KeadaanEnjin.Menyelaras && HosKehadiran(m.Source)) await _enjin.SemakSesiAsync(); };
        m.ProcessFailed += (_, e) => { if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited) m.Reload(); };

        await SambungAsync(_stor.BacaSambungan());
        if (_stor.AdaFailSambungan && _enjin.Sambungan is null)
            _enjin.Catat("gagal", "", "Sambungan tersimpan tidak dapat dibuka oleh akaun Windows ini. Jana kod API baharu di portal.");
    }

    internal static bool AlamatMoeisDibenarkan(NavigationGuard pagar, string uri) =>
        uri == "about:blank" || (Uri.TryCreate(uri, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps && !u.IsLoopback && pagar.IsAllowed(u));

    private static bool HosKehadiran(string alamat) => alamat.StartsWith(IdMeLoginEndpoints.MoeisOrigin + "/", StringComparison.Ordinal) || alamat.StartsWith(SimulatorMoeis.Asal + "/", StringComparison.Ordinal);

    private void LayanUi(object? s, CoreWebView2WebResourceRequestedEventArgs e)
    {
        var u = new Uri(e.Request.Uri);
        var nama = u.AbsolutePath.TrimStart('/');
        var env = _ui.CoreWebView2.Environment;
        // Semua permintaan dijawab di sini; paparan tidak pernah menyentuh rangkaian.
        e.Response = u.GetLeftPart(UriPartial.Authority) == AsalUi && SumberTerbenam.Ada(nama)
            ? env.CreateWebResourceResponse(new MemoryStream(SumberTerbenam.Bait(nama)), 200, "OK", "Content-Type: " + Path.GetExtension(nama) switch
            { ".html" => "text/html; charset=utf-8", ".css" => "text/css; charset=utf-8", ".js" => "text/javascript; charset=utf-8", _ => "image/png" } + "\r\nX-Content-Type-Options: nosniff")
            : env.CreateWebResourceResponse(null, 404, "Tiada", "");
    }

    private IPelayanSepadan BuatPortal(Sambungan s) =>
        s.Demo ? new PelayanBersimulator(_demo!, _sim!) : _sim is not null ? new PelayanBersimulator(new PelayanSepadan(_http, s), _sim) : new PelayanSepadan(_http, s);

    internal async Task SambungAsync(Sambungan? s)
    {
        if (s?.Demo == true) _demo ??= new PortalDemo(_stor.Folder);
        if (s?.Saluran == "ujian" && _sim is null) { _sim = new SimulatorMoeis(_stor.Folder); _sim.Pasang(_moeis.CoreWebView2); }
        await _enjin.PasangAsync(s);
        BukaMoeis();
    }

    private void BukaMoeis()
    {
        if (_enjin.Sambungan is { } s) _moeis.CoreWebView2?.Navigate(s.Saluran == "ujian" ? SimulatorMoeis.Url : IdMeLoginEndpoints.KehadiranUrl);
    }

    // ---------- arahan daripada paparan ----------

    private sealed record Arahan(string? Nama, string? Kod, string? Tema, int? SelangSaat, int? BacaSemulaMinit, bool? Autostart, bool? Hidup, double? X, double? Y, double? W, double? H, double? Skala)
    { [JsonPropertyName("arahan")] public string Jenis { get; init; } = ""; }

    private async Task ArahanAsync(string json)
    {
        try
        {
            var a = JsonSerializer.Deserialize<Arahan>(json, Json)!;
            switch (a.Jenis)
            {
                case "sedia": _uiSedia = true; HantarKeadaan(); break;
                case "sambung": await SambungKodAsync(a.Kod); break;
                case "demo" when BinaanSepadan.Ujian && _enjin.Sambungan is null: _stor.SimpanSambungan(PortalDemo.Sambungan); await SambungAsync(PortalDemo.Sambungan); break;
                case "putuskan": await PutuskanAsync(); break;
                case "mula": _enjin.Mula(); break;
                case "jeda": _enjin.Jeda(); break;
                case "selaras": _enjin.SelarasSekarang(); break;
                case "buka-moeis": if (_enjin.Gambaran.Enjin != KeadaanEnjin.Menyelaras) BukaMoeis(); break;
                case "semak-sesi": await _enjin.SemakSesiAsync(); break;
                case "tetapan": SimpanTetapan(a); break;
                case "susun": Susun(a); break;
                case "alat" when _sim is not null: Alat(a); break;
                case "kemas-kini" when !BinaanSepadan.Ujian: await KemasKiniAsync(); break;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException) { Kirim(new { jenis = "maklum", teks = "Tindakan tidak dapat diselesaikan (" + e.GetType().Name + ")." }); }
    }

    private async Task SambungKodAsync(string? kod)
    {
        try
        {
            var s = await PelayanSepadan.SambungAsync(_http, KodApi.Baca(kod), _stor, CancellationToken.None);
            await SambungAsync(s);
            _enjin.Catat("berjaya", "", "Bersambung dengan " + s.Sekolah + ".");
            Kirim(new { jenis = "maklum", teks = "Bersambung dengan " + s.Sekolah + "." });
        }
        catch (RalatSambungan e) { Kirim(new { jenis = "sambung", teks = e.Message }); }
    }

    private async Task PutuskanAsync()
    {
        await _enjin.PutuskanAsync();
        _sim?.Kosongkan();
        _demo?.Kosongkan();
        // Sesi MOEIS ialah milik sambungan ini; buang kuki supaya PC tidak kekal dilog masuk.
        await _moeis.CoreWebView2.Profile.ClearBrowsingDataAsync();
        _moeis.CoreWebView2.Navigate("about:blank");
        HantarKeadaan();
    }

    private void SimpanTetapan(Arahan a)
    {
        if (a.Autostart is bool m) { if (m) _autostart.Daftar(); else _autostart.Buang(); }
        var t = _stor.BacaTetapan();
        _stor.SimpanTetapan(t with { Tema = a.Tema is "terang" or "gelap" or "sistem" ? a.Tema : t.Tema, SelangSaat = a.SelangSaat ?? t.SelangSaat, BacaSemulaMinit = a.BacaSemulaMinit ?? t.BacaSemulaMinit });
        Tema();
        HantarKeadaan();
    }

    private void Susun(Arahan a)
    {
        if (a is { X: double x, Y: double y, W: double w, H: double h, Skala: double k })
        {
            _moeis.SetBounds((int)(x * k), (int)(y * k), (int)(w * k), (int)(h * k));
            _moeis.BringToFront();
        }
        else _moeis.SetBounds(-4000, 0, Math.Max(1100, _moeis.Width), Math.Max(800, _moeis.Height));
    }

    private void Alat(Arahan a)
    {
        if (a.Nama == "tamat") { _sim!.Sesi = false; BukaMoeis(); }
        if (_demo is null) return;
        if (a.Nama == "guru") { var k = _demo.GuruHantar(); Kirim(new { jenis = "maklum", teks = k.Length > 0 ? "Guru menghantar kehadiran " + k + "." : "Semua kelas masih dalam giliran." }); _enjin.Segarkan(); }
        if (a.Nama == "putus") { _demo.Terputus = a.Hidup == true; _enjin.Segarkan(); HantarKeadaan(); }
        if (a.Nama == "asal") { _demo.Kosongkan(); var sesi = _sim!.Sesi; _sim.Kosongkan(); _sim.Sesi = sesi; _enjin.Segarkan(); }
    }

    private async Task KemasKiniAsync()
    {
        void Beritahu(string t) => Kirim(new { jenis = "maklum", teks = t });
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            if (ManifestKemasKini.Baca(await SumberKemasKini.BacaManifestAsync(http), VersiAplikasi.Versi, out var sebab) is not { } t)
            { Beritahu(sebab == "sudah versi terkini" ? "Versi " + VersiAplikasi.Versi + " ialah versi terkini." : "Tiada kemas kini ditawarkan (" + sebab + ")."); return; }
            if (MessageBox.Show(this, "Kemas kini " + t.Versi + " tersedia. Muat turun dan pasang sekarang? Aplikasi dibuka semula selepas selesai. Tetapan dikekalkan.", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), BinaanSepadan.NamaFolder);
            Beritahu("Memuat turun kemas kini " + t.Versi + ".");
            var fail = await new MuatTurunKemasKini().MuatTurunAsync(t, Path.Combine(folder, "kemas-kini"));
            // update.ps1 membuka semula aplikasi hanya jika ia masih berjalan: hentikan enjin, kemudian biar skrip menutup tetingkap ini.
            await _enjin.TutupAsync();
            _tutupSebenar = true;
            if (PemasangKemasKini.Jalankan(folder, fail)) return;
            _tutupSebenar = false;
            await SambungAsync(_stor.BacaSambungan());
            Beritahu("Pemasangan tidak dapat dimulakan. Tiada fail diubah.");
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException) { Beritahu("Kemas kini tidak dapat dibaca atau disahkan. Tiada fail diubah."); }
    }

    // ---------- keadaan kepada paparan ----------

    private void Kirim(object o) { if (_uiSedia && !IsDisposed) _ui.CoreWebView2.PostWebMessageAsJson(JsonSerializer.Serialize(o, Json)); }

    private void HantarKeadaan()
    {
        Interlocked.Exchange(ref _tertunda, 0);
        var s = _enjin.Sambungan;
        var t = _stor.BacaTetapan();
        var g = _enjin.Gambaran;
        _menuEnjin.Text = _enjin.Hidup ? "Jeda" : "Mula";
        _menuEnjin.Enabled = s is not null;
        Kirim(new
        {
            jenis = "keadaan", g,
            sambungan = s is null ? null : new { s.Sekolah, s.Peranti, s.Saluran, s.Demo },
            tetapan = new { t.Tema, t.SelangSaat, t.BacaSemulaMinit, autostart = _autostart.Ada() },
            aktiviti = _enjin.Aktiviti,
            binaan = new { versi = VersiAplikasi.Versi, ujian = BinaanSepadan.Ujian, sebenar = BinaanSepadan.PenghantaranSebenar },
            simulator = s?.Saluran == "ujian", putus = _demo?.Terputus == true,
        });
    }

    // ---------- Windows ----------

    public Task<T> JalankanAsync<T>(Func<Task<T>> kerja)
    {
        if (!InvokeRequired) return kerja();
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        BeginInvoke(async () => { try { tcs.SetResult(await kerja()); } catch (Exception e) { tcs.SetException(e); } });
        return tcs.Task;
    }

    private void Kuasa(object s, PowerModeChangedEventArgs e) { if (e.Mode == PowerModes.Resume) _enjin.Segarkan(); }
    private void TemaWindows(object s, UserPreferenceChangedEventArgs e) { if (e.Category == UserPreferenceCategory.General && IsHandleCreated) BeginInvoke(Tema); }

    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr h, int ciri, ref int nilai, int saiz);

    private void Tema()
    {
        var pilih = _stor.BacaTetapan().Tema;
        var gelap = pilih == "gelap" || (pilih == "sistem" && Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) is 0);
        var warna = gelap ? Color.FromArgb(0x12, 0x20, 0x1c) : Color.FromArgb(0xee, 0xf5, 0xf1);
        BackColor = _ui.DefaultBackgroundColor = warna;
        int mod = gelap ? 1 : 0, bar = ColorTranslator.ToWin32(warna);
        DwmSetWindowAttribute(Handle, 20, ref mod, 4);
        DwmSetWindowAttribute(Handle, 35, ref bar, 4); // Windows 11; diabaikan pada Windows 10
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Butang X (UserClosing): ke dulang. WM_CLOSE daripada update.ps1 (TaskManagerClosing) dan penutupan Windows benar-benar menutup.
        if (!_tutupSebenar && e.CloseReason == CloseReason.UserClosing && Visible && _enjin.Sambungan is not null)
        {
            e.Cancel = true;
            Hide();
            if (!_beritahuDulang) { _beritahuDulang = true; _dulang.ShowBalloonTip(5000, "HADIR Desktop masih berjalan", "Klik ikon di sebelah jam untuk membukanya semula.", ToolTipIcon.Info); }
            return;
        }
        if (!_tutupSebenar && e.CloseReason == CloseReason.TaskManagerClosing)
        {
            // Beri kelas semasa peluang disahkan dan dilaporkan sebelum proses tamat.
            e.Cancel = true;
            _ = KeluarAsync();
            return;
        }
        base.OnFormClosing(e);
    }

    private async Task KeluarAsync()
    {
        _tutupSebenar = true;
        _dulang.Visible = false;
        Hide();
        await _enjin.TutupAsync();
        Close();
        Application.ExitThread();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SystemEvents.PowerModeChanged -= Kuasa;
            SystemEvents.UserPreferenceChanged -= TemaWindows;
            _dulang.Dispose();
            _enjin.Dispose();
            _http.Dispose();
        }
        base.Dispose(disposing);
    }
}
