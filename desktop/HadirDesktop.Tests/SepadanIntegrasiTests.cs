using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using HadirDesktop.Sepadan;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Xunit;

namespace HadirDesktop.Tests;

/// <summary>Ujian yang memerlukan repo sepadan/platform dan Node: tetapkan HADIR_PLATFORM kepada folder repo itu.</summary>
public sealed class FactPlatformAttribute : FactAttribute
{
    public FactPlatformAttribute() { if (Environment.GetEnvironmentVariable("HADIR_PLATFORM") is null) Skip = "HADIR_PLATFORM tidak ditetapkan."; }
}

/// <summary>Portal SePadan SEBENAR (Worker + D1 dalam memori) pada 127.0.0.1 dengan data rekaan.</summary>
internal sealed class PortalNode : IDisposable
{
    private readonly Process _p;
    private readonly HttpClient _kawal = new();
    private readonly string _asas;
    public bool Terputus;
    public HttpClient Http { get; }

    public PortalNode()
    {
        _p = Process.Start(new ProcessStartInfo("node", "tools/pelayan-desktop.mjs") { WorkingDirectory = Environment.GetEnvironmentVariable("HADIR_PLATFORM"), RedirectStandardInput = true, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true })!;
        string? b;
        while ((b = _p.StandardOutput.ReadLine()) is not null && !b.StartsWith("SEDIA")) { }
        _asas = "http://127.0.0.1:" + b!.Split(' ')[1];
        Http = new HttpClient(new Alih(this));
    }
    /// <summary>Alamat staging yang dibenam dialihkan ke pelayan setempat; tiada permintaan keluar dari PC.</summary>
    private sealed class Alih(PortalNode n) : DelegatingHandler(new SocketsHttpHandler())
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            if (n.Terputus) throw new HttpRequestException("terputus");
            r.RequestUri = new Uri(n._asas + r.RequestUri!.PathAndQuery);
            return base.SendAsync(r, ct);
        }
    }
    public async Task<JsonElement> Kawal(object o)
    {
        var r = await _kawal.PostAsync(_asas + "/kawal", new StringContent(JsonSerializer.Serialize(o), Encoding.UTF8, "application/json"));
        var t = await r.Content.ReadAsStringAsync();
        Assert.True(r.IsSuccessStatusCode, t);
        return JsonDocument.Parse(t).RootElement;
    }
    public Task<JsonElement> Guru(params object[][] tanda) => Kawal(new { op = "guru", tanda });
    public async Task<string> Kod(string saluran = "ujian") => (await Kawal(new { op = "kod", saluran })).GetProperty("kod").GetString()!;
    public async Task<string> Rekod() => (await Kawal(new { op = "lihat" })).GetProperty("tanda").GetRawText();
    public static string[] Murid => Enumerable.Range(1, 30).Select(n => "MURID REKAAN " + (char)(65 + (n - 1) % 26) + (n > 26 ? "A" : "B")).Order(StringComparer.Ordinal).ToArray();
    public void Dispose() { _p.StandardInput.Close(); if (!_p.WaitForExit(5000)) _p.Kill(); Http.Dispose(); _kawal.Dispose(); }
}

public class SepadanIntegrasiTests
{
    private const string Kelas = "2 BIJAK";

    [FactPlatform]
    public async Task PortalSebenar_KitaranPenuh()
    {
        using var portal = new PortalNode();
        using var f = new FolderSementara();
        var stor = new StorSepadan(f.Laluan);
        // Saluran "sebenar" dalam pangkalan data rekaan, dengan halaman palsu: saluran ujian tidak pernah mengubah rekod daripada simulator.
        await portal.Kawal(new { op = "mod", mod = "sebenar" });
        var kod = await portal.Kod("sebenar");
        var s = await PelayanSepadan.SambungAsync(portal.Http, KodApi.Baca(kod), stor, default);
        Assert.Equal(("SK Paya Redan", "JBA5054", "sebenar"), (s.Sekolah, s.KodSekolah, s.Saluran));
        await Assert.ThrowsAsync<RalatSambungan>(() => PelayanSepadan.SambungAsync(portal.Http, KodApi.Baca(kod), new StorSepadan(f.Laluan + "-2"), default)); // sekali guna
        Assert.Equal(s, stor.BacaSambungan());

        var h = new HalamanPalsu { Simulator = false };
        var kelas = h.Tambah(Kelas, PortalNode.Murid);
        var catatan = new List<string>();
        EnjinSepadan Enjin() => new(new PelayanSepadan(portal.Http, s), h, stor, "sebenar", (j, k, t) => catatan.Add(j + "|" + t), tunggu: _ => Task.CompletedTask, sebenarDibuka: true);
        async Task<string> Pusing(EnjinSepadan e, bool paksa = false) => (await e.PusinganAsync(paksa ? TimeSpan.Zero : TimeSpan.FromHours(1), default)).Senarai.Single().Status;
        var enjin = Enjin();

        // Portal ke MOEIS.
        await portal.Guru([0, "D", "DEMAM"]);
        Assert.Equal("berjaya", await Pusing(enjin));
        Assert.Equal((1, true, "DEMAM"), (kelas.Simpanan, kelas.Disahkan, kelas.Baris[0].Sebab));

        // Tanda manual MOEIS menang: rekod portal diselaraskan, tiada simpanan.
        h.Manual(Kelas, 4, "B", "WAKIL SEKOLAH");
        await Pusing(enjin, true);
        Assert.True(catatan.Last().StartsWith("selaras|"), string.Join(" / ", catatan));
        Assert.Contains("\"MURID REKAAN CA\",\"B\",\"WAKIL SEKOLAH\"", await portal.Rekod());
        Assert.Equal(1, kelas.Simpanan);

        // Pembetulan guru: tanda milik SePadan dibuang, tanda baharu ditulis, tanda manual kekal.
        await portal.Guru([2, "D", "SAKIT MATA"], [4, "B", "WAKIL SEKOLAH"]);
        Assert.Equal("berjaya", await Pusing(enjin));
        Assert.Equal(("", "SAKIT MATA", "WAKIL SEKOLAH", 2), (kelas.Baris[0].Kategori, kelas.Baris[2].Sebab, kelas.Baris[4].Sebab, kelas.Simpanan));

        // Internet terputus sejurus selepas Simpan, aplikasi dibuka semula: dilapor tanpa simpanan kedua.
        await portal.Guru([2, "D", "SAKIT MATA"], [4, "B", "WAKIL SEKOLAH"], [6, "D", "DEMAM"]);
        h.SelepasSimpan = () => portal.Terputus = true;
        await Assert.ThrowsAsync<RalatTalian>(() => Pusing(enjin));
        h.SelepasSimpan = null; portal.Terputus = false;
        enjin = Enjin();
        Assert.Equal("berjaya", await Pusing(enjin));
        Assert.Equal(3, kelas.Simpanan);

        // Mod mati, kemudian batal.
        var p = new PelayanSepadan(portal.Http, s);
        await portal.Kawal(new { op = "mod", mod = "mati" });
        Assert.False((await p.StatusAsync(default)).Aktif);
        Assert.Equal(HasilPusingan.DimatikanPortal, (await enjin.PusinganAsync(TimeSpan.Zero, default)).Hasil);
        await portal.Kawal(new { op = "mod", mod = "sebenar" });
        await portal.Kawal(new { op = "batal", peranti = s.IdPeranti });
        Assert.True((await Assert.ThrowsAsync<RalatDitolak>(() => p.StatusAsync(default))).AksesDitolak);
    }

    [FactPlatform]
    public async Task PortalSebenar_SemuaHadir_DisahkanSekali()
    {
        using var portal = new PortalNode();
        using var f = new FolderSementara();
        var stor = new StorSepadan(f.Laluan);
        var s = await PelayanSepadan.SambungAsync(portal.Http, KodApi.Baca(await portal.Kod()), stor, default);
        var h = new HalamanPalsu();
        var kelas = h.Tambah(Kelas, PortalNode.Murid);
        await portal.Guru();
        var e = new EnjinSepadan(new PelayanSepadan(portal.Http, s), h, stor, "ujian", (_, _, _) => { });
        Assert.Equal("berjaya", (await e.PusinganAsync(TimeSpan.Zero, default)).Senarai.Single().Status);
        Assert.Equal((1, true), (kelas.Simpanan, kelas.Disahkan));
        await e.PusinganAsync(TimeSpan.Zero, default);
        Assert.Equal(1, kelas.Simpanan);
        // Tanda manual dalam simulator: rekod kehadiran tidak diubah; pengurus menyemak.
        h.Manual(Kelas, 4, "B", "WAKIL SEKOLAH");
        Assert.Equal("semakan_manual", (await e.PusinganAsync(TimeSpan.Zero, default)).Senarai.Single().Status);
        Assert.Equal("[]", await portal.Rekod());
    }

    // ---------- WebView2 sebenar dengan halaman simulator ----------

    internal static Task Sta(Func<Task> kerja)
    {
        var tcs = new TaskCompletionSource();
        var t = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            SynchronizationContext.Current!.Post(async _ =>
            {
                try { await kerja(); tcs.SetResult(); } catch (Exception e) { tcs.SetException(e); } finally { Application.ExitThread(); }
            }, null);
            Application.Run();
        }) { IsBackground = true };
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        return tcs.Task;
    }

    private sealed class Ui(Control c) : IMarshalUi
    {
        public Task<T> JalankanAsync<T>(Func<Task<T>> kerja)
        {
            if (!c.InvokeRequired) return kerja();
            var tcs = new TaskCompletionSource<T>();
            c.BeginInvoke(async () => { try { tcs.SetResult(await kerja()); } catch (Exception e) { tcs.SetException(e); } });
            return tcs.Task;
        }
    }

    [Fact]
    public Task WebView2_Simulator_TulisBuangSemakDanSesi() => Sta(async () =>
    {
        using var f = new FolderSementara();
        using var borang = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new(-5000, 0), Size = new(1100, 800) };
        var wv = new WebView2 { Dock = DockStyle.Fill };
        borang.Controls.Add(wv);
        borang.Show();
        await wv.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(userDataFolder: Path.Combine(f.Laluan, "wv")));
        var sim = new SimulatorMoeis();
        var lepas = sim.Pasang(wv.CoreWebView2);
        var h = new HalamanMoeisWebView2(() => wv.CoreWebView2, new Ui(borang), true);
        var hari = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).ToString("yyyy-MM-dd");

        Assert.False(await h.SesiSahAsync(default));
        await Assert.ThrowsAsync<RalatSesiTamat>(() => h.BukaAsync("1 BIJAK", hari, default));
        sim.Sesi = true;
        Assert.True(await h.SesiSahAsync(default));
        Assert.Equal(HasilBuka.KelasTiada, await h.BukaAsync("1 TIADA", hari, default));
        Assert.Equal(HasilBuka.Sedia, await h.BukaAsync("1 BIJAK", hari, default));
        var a = (await h.BacaAsync(default))!;
        Assert.Equal((12, true, false), (a.Baris.Count, a.Lengkap, a.Disahkan));

        // Tulis dua baris, simpan, muat semula, baca balik.
        Tulisan[] tulis = [new(1, "D", "DEMAM", "x"), new(3, "J", "BALIK KAMPUNG", "y")];
        Assert.True(await h.UbahAsync(a, tulis, [], default));
        Assert.Equal(HasilSimpan.Disimpan, await h.SimpanAsync(a.Selepas(tulis, [])!, default));
        Assert.Equal(HasilBuka.Sedia, await h.BukaAsync("1 BIJAK", hari, default));
        var b = (await h.BacaAsync(default))!;
        Assert.True(b.Disahkan);
        Assert.Equal(("D", "DEMAM", "J", "BALIK KAMPUNG"), (b.Baris[1].Kategori, b.Baris[1].Sebab, b.Baris[3].Kategori, b.Baris[3].Sebab));

        // Buang satu; tukar satu.
        tulis = [new(1, "D", "SAKIT MATA", "x")];
        Assert.True(await h.UbahAsync(b, tulis, [3], default));
        Assert.Equal(HasilSimpan.Disimpan, await h.SimpanAsync(b.Selepas(tulis, [3])!, default));
        Assert.Equal(["SAKIT MATA"], sim.Lihat("1 BIJAK", hari).Tanda.Values.Select(v => v[1]));

        // Halaman berubah selepas diisi: skrip yang sama dengan klik menolaknya.
        await h.BukaAsync("1 BIJAK", hari, default);
        var c = (await h.BacaAsync(default))!;
        tulis = [new(5, "D", "DEMAM", "x")];
        Assert.True(await h.UbahAsync(c, tulis, [], default));
        await wv.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.case-hadir')[7].click()");
        Assert.False((await h.BacaAsync(default))!.Lengkap); // tanda tanpa sebab
        Assert.Equal(HasilSimpan.Berubah, await h.SimpanAsync(c.Selepas(tulis, [])!, default));
        Assert.Equal(2, sim.Lihat("1 BIJAK", hari).Simpanan);

        // Enjin penuh atas WebView2: portal demo, empat kelas.
        var demo = new PortalDemo();
        var e = new EnjinSepadan(new PelayanBersimulator(demo, sim), h, new StorSepadan(f.Laluan), "ujian", (_, _, _) => { });
        var r = await e.PusinganAsync(TimeSpan.Zero, default);
        for (var i = 0; i < 3 && r.Senarai.Any(t => t.Status != "berjaya"); i++) r = await e.PusinganAsync(TimeSpan.FromHours(1), default);
        Assert.All(r.Senarai, t => Assert.Equal("berjaya", t.Status));
        sim.TandaManual("4 BIJAK", hari, 0, "D", "DEMAM");
        await e.PusinganAsync(TimeSpan.Zero, default);
        Assert.Contains((await demo.SenaraiAsync(default)), t => t.Kelas == "4 BIJAK" && t.Mesej.Contains("mengikut MOEIS"));

        // Pengguna menukar tarikh pada halaman sebenar sejurus selepas ia dibuka: bacaan itu tidak dihantar atau disimpan.
        var demo2 = new PortalDemo();
        var sim2 = sim.Lihat("2 BIJAK", hari).Simpanan;
        var portal = new PortalBercangkuk(demo2);
        var tukar = new HalamanDitukar(h, () => wv.CoreWebView2.ExecuteScriptAsync("(function(){var t=document.querySelector('#tkh_HH');t.value='01/01/2020';t.onchange();})()"));
        await new EnjinSepadan(portal, tukar, new StorSepadan(f.Laluan), "ujian", (_, _, _) => { }).PusinganAsync(TimeSpan.Zero, default);
        Assert.Contains("lepas:halaman-tidak-sedia", portal.Panggilan);
        Assert.DoesNotContain(portal.Panggilan, p => p == "perbaharui" || p.StartsWith("selesai"));
        Assert.Equal(sim2, sim.Lihat("2 BIJAK", hari).Simpanan);

        // Pelayan menamatkan sesi, tetapi halaman lama masih terbuka: bukti lama tidak diterima dan halaman pengguna tidak dimuat semula.
        await wv.CoreWebView2.ExecuteScriptAsync("window.penanda=1");
        Assert.True(await h.BuktiSesiAsync(TimeSpan.Zero, default));
        sim.Sesi = false;
        Assert.True(await h.SesiSahAsync(default)); // halaman sahaja tidak cukup sebagai bukti
        Assert.True(await h.BuktiSesiAsync(TimeSpan.FromHours(1), default));
        Assert.False(await h.BuktiSesiAsync(TimeSpan.Zero, default));
        // Codex P2: selepas pelayan menjawab tamat, bukti lama yang masih dalam had lima minit tidak memulihkan Sedia pada halaman yang sama.
        var lima = TimeSpan.FromMinutes(5);
        Task Js(string js) => wv.CoreWebView2.ExecuteScriptAsync(js);
        Assert.False(await h.BuktiSesiAsync(lima, default));
        sim.Sesi = true; // log masuk semula: semakan baharu ke pelayan memulihkannya
        Assert.True(await h.BuktiSesiAsync(lima, default));
        await Js("window.fetchAsal=window.fetch;window.panggilan=0");
        foreach (var (jawapan, jangkaan) in new (string, bool?)[]
        {
            ("Promise.resolve(new Response('',{status:401}))", false), ("Promise.resolve(new Response('',{status:500}))", null),
            ("Promise.resolve(new Response('<p>lain</p>'))", null), ("Promise.reject(new Error('talian'))", null),
        })
        {
            await Js("window.fetch=function(){window.panggilan++;return " + jawapan + ";}");
            Assert.Equal(jangkaan, await h.BuktiSesiAsync(TimeSpan.Zero, default));
            Assert.Equal(jangkaan, await h.BuktiSesiAsync(lima, default));
            await Js("window.fetch=window.fetchAsal");
            Assert.True(await h.BuktiSesiAsync(lima, default));
        }
        Assert.Equal("8", await wv.CoreWebView2.ExecuteScriptAsync("window.panggilan"));

        // Masa halaman dimuat juga bukan bukti selepas semakan pertama pada halaman itu gagal.
        await h.BukaAsync("1 BIJAK", hari, default);
        Assert.Equal("true", await wv.CoreWebView2.ExecuteScriptAsync("window.__hadirSah===undefined"));
        Assert.True(await h.BuktiSesiAsync(lima, default));
        await Js("window.penanda=1;window.fetchAsal=window.fetch;window.fetch=function(){return Promise.reject(new Error('talian'));}");
        Assert.Null(await h.BuktiSesiAsync(TimeSpan.Zero, default));
        Assert.Null(await h.BuktiSesiAsync(lima, default));

        // Jawapan sah yang lewat daripada semakan terdahulu tidak mengatasi jawapan tamat yang terkini.
        await Js("window.fetch=function(){return new Promise(function(r){window.lewat=function(){r(new Response('<div id=x></div>'+document.documentElement.outerHTML));};});}");
        Assert.NotEqual(true, await h.BuktiSesiAsync(TimeSpan.Zero, default));
        await Js("window.fetch=function(){return Promise.resolve(new Response('',{status:401}));}");
        Assert.False(await h.BuktiSesiAsync(TimeSpan.Zero, default));
        await Js("window.lewat()");
        await Task.Delay(300);
        Assert.False(await h.BuktiSesiAsync(lima, default));

        // Log masuk semula melalui halaman baharu.
        Assert.Equal(HasilBuka.Sedia, await h.BukaAsync("1 BIJAK", hari, default));
        Assert.True(await h.BuktiSesiAsync(lima, default));
        await Js("window.penanda=1");
        sim.Sesi = false;
        Assert.False(await h.BuktiSesiAsync(TimeSpan.Zero, default));
        Assert.Equal("1", await wv.CoreWebView2.ExecuteScriptAsync("window.penanda"));

        // Halaman ralat pelayan (Error 500 dengan kod HTTP 200, seperti MOEIS sebenar) bukan sesi tamat; halaman log masuk ialah sesi tamat.
        var rosak = true;
        void Ralat(object? _, CoreWebView2WebResourceRequestedEventArgs x)
        {
            if (rosak) x.Response = wv.CoreWebView2.Environment.CreateWebResourceResponse(new MemoryStream("<h1>Error 500 - Internal Server Error.</h1>"u8.ToArray()), 200, "OK", "Content-Type: text/html");
        }
        sim.Sesi = true;
        await h.BukaAsync("1 BIJAK", hari, default);
        wv.CoreWebView2.WebResourceRequested += Ralat;
        Assert.Null(await h.BuktiSesiAsync(TimeSpan.Zero, default)); // halaman lama masih terbuka
        Assert.Equal(HasilBuka.TidakSedia, await h.BukaAsync("1 BIJAK", hari, default));
        Assert.False(await h.SesiSahAsync(default));
        Assert.Null(await h.BuktiSesiAsync(lima, default));
        rosak = sim.Sesi = false;
        await Assert.ThrowsAsync<RalatSesiTamat>(() => h.BukaAsync("1 BIJAK", hari, default));
        Assert.False(await h.BuktiSesiAsync(lima, default));
        wv.CoreWebView2.WebResourceRequested -= Ralat;

        // Pengendali dilepaskan: simulator tidak lagi melayan halaman dalam WebView ini.
        lepas();
        var selesai = new TaskCompletionSource<bool>();
        wv.CoreWebView2.NavigationCompleted += (_, x) => selesai.TrySetResult(x.IsSuccess);
        wv.CoreWebView2.Navigate(SimulatorMoeis.Url);
        Assert.False(await selesai.Task);
        Assert.NotEqual(true, await h.BuktiSesiAsync(TimeSpan.Zero, default));
    });

    /// <summary>Halaman sebenar dengan perubahan pengguna sejurus selepas BukaAsync.</summary>
    private sealed class HalamanDitukar(IHalamanMoeis h, Func<Task> ubah) : IHalamanMoeis
    {
        public bool Simulator => h.Simulator;
        public KeadaanHalaman? Dibuka => h.Dibuka;
        public Task<bool> SesiSahAsync(CancellationToken ct) => h.SesiSahAsync(ct);
        public Task<bool?> BuktiSesiAsync(TimeSpan u, CancellationToken ct) => h.BuktiSesiAsync(u, ct);
        public async Task<HasilBuka> BukaAsync(string k, string t, CancellationToken ct) { var r = await h.BukaAsync(k, t, ct); await ubah(); return r; }
        public Task<KeadaanHalaman?> BacaAsync(CancellationToken ct) => h.BacaAsync(ct);
        public Task<bool> UbahAsync(KeadaanHalaman a, IReadOnlyList<Tulisan> t, IReadOnlyList<int> b, CancellationToken ct) => h.UbahAsync(a, t, b, ct);
        public Task<HasilSimpan> SimpanAsync(KeadaanHalaman j, CancellationToken ct) => h.SimpanAsync(j, ct);
    }

    [Fact]
    public async Task Simulator_TidakMenjawabTanpaSesi_DanTidakMenyimpanNamaTerang()
    {
        using var f = new FolderSementara();
        var sim = new SimulatorMoeis(f.Laluan);
        Assert.Equal(401, sim.Jawab("GET", new Uri(SimulatorMoeis.Asal + "/data"), "").Kod);
        sim.Pastikan("1 BIJAK", ["NAMA UJIAN KHAS"]);
        Assert.DoesNotContain("NAMA UJIAN", Encoding.UTF8.GetString(await File.ReadAllBytesAsync(Path.Combine(f.Laluan, "simulator.dat"))));
    }

    // ---------- keseluruhan aplikasi + tangkap layar ----------

    [Fact]
    public Task Aplikasi_DemoDariKosongHinggaSelesai() => Sta(async () =>
    {
        var folderTangkap = Environment.GetEnvironmentVariable("HADIR_TANGKAP");
        using var f = new FolderSementara();
        var stor = new StorSepadan(f.Laluan);
        stor.SimpanTetapan(new() { Tema = "terang" });
        var run = new RunPalsu();
        run.Tulis(BinaanSepadan.NamaFolder, "\"C:\\lama\\HadirDesktop.exe\""); // entri 1.0.x tanpa --dulang
        var (akaun, idme) = (new SepadanMasukKemasTests.Akaun(), new SepadanMasukKemasTests.Tetapan(true)); // tidak menyentuh akaun idMe pada PC ini
        using var t = new TetingkapSepadan(stor, run: run, akaun: akaun, tetapanIdMe: idme) { StartPosition = FormStartPosition.Manual, Location = new(-6000, 0), ShowInTaskbar = false };
        // Ikon dulang disembunyikan: belon ujian tidak boleh muncul sebagai notifikasi Windows pada PC pembangun.
        var dulang = (NotifyIcon)typeof(TetingkapSepadan).GetField("_dulang", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(t)!;
        dulang.Visible = false;
        t.Tunjuk();
        async Task Tunggu(Func<Task<bool>> s, string apa) { for (var i = 0; i < 600; i++) { if (await s()) return; await Task.Delay(100); } Assert.Fail("Tamat masa: " + apa); }
        async Task<string> Js(string js) => t.PaparanUi.CoreWebView2 is { } w ? JsonSerializer.Deserialize<string?>(await w.ExecuteScriptAsync("String(" + js + ")")) ?? "" : "";
        Task Klik(string teks) => Js("[...document.querySelectorAll('button')].find(b=>b.textContent.trim()===" + JsonSerializer.Serialize(teks) + ")?.click()");
        async Task Tangkap(string nama)
        {
            Assert.Equal("true", await Js("document.documentElement.scrollWidth<=innerWidth&&document.querySelector('#isi').scrollWidth<=document.querySelector('#isi').clientWidth+1"));
            if (folderTangkap is null) return;
            await Task.Delay(500);
            using var g = await Gambar(t.PaparanUi);
            var m = t.PaparanMoeis;
            if (m.Left >= 0) { using var gm = await Gambar(m); using var gr = System.Drawing.Graphics.FromImage(g); gr.DrawImage(gm, m.Bounds); }
            g.Save(Path.Combine(folderTangkap, nama + ".png"));
        }
        await Tunggu(async () => (await Js("document.body.innerText")).Contains("Sambung ke SePadan"), "paparan pertama");
        await Tangkap("01-sambung");
        await Js("(document.querySelector('#kod').value='HS1.salah',[...document.querySelectorAll('button')].find(b=>b.textContent==='Sambung').click())");
        await Tunggu(async () => (await Js("document.querySelector('.ralat').textContent")).Contains("Kod API tidak sah"), "ralat kod");

        stor.SimpanSambungan(PortalDemo.Sambungan);
        await t.SambungAsync(PortalDemo.Sambungan);
        await Tunggu(async () => (await Js("document.body.innerText")).Contains("Kelas hari ini"), "papan pemuka");
        await Tangkap("02-utama-dijeda");
        // Sambungan pertama menghidupkan Mula bersama Windows ke dulang; pilihan pengguna selepas itu tidak ditimpa.
        Assert.EndsWith("\" --dulang", run.Baca(BinaanSepadan.NamaFolder));
        Assert.DoesNotContain("lama", run.Baca(BinaanSepadan.NamaFolder));
        await Js("arah('tetapan',{autostart:false})");
        await Tunggu(() => Task.FromResult(run.Baca(BinaanSepadan.NamaFolder) is null), "autostart dimatikan");
        await t.SambungAsync(PortalDemo.Sambungan);
        Assert.Null(run.Baca(BinaanSepadan.NamaFolder));
        // Keadaan berubah semasa butang ditekan: butang yang sama mesti kekal sehingga penunjuk dilepaskan.
        await Js("(window.b=[...document.querySelectorAll('button')].find(b=>b.textContent==='Mula'),b.dispatchEvent(new PointerEvent('pointerdown',{bubbles:true})))");
        t.Enjin.Catat("info", "", "Perubahan semasa menekan.");
        await Task.Delay(300);
        Assert.Equal("true", await Js("window.b.isConnected"));
        await Js("window.b.dispatchEvent(new PointerEvent('pointerup',{bubbles:true}))");
        await Tunggu(async () => (await Js("document.body.innerText")).Contains("Perubahan semasa menekan"), "lukis selepas dilepaskan");
        await Klik("Mula");
        await Tunggu(async () => (await Js("document.body.innerText")).Contains("Log masuk MOEIS diperlukan"), "menunggu sesi");
        await Tangkap("03-sesi-tamat");
        await Js("pergi('moeis')");
        await Tunggu(() => Task.FromResult(t.PaparanMoeis.Left >= 0), "halaman MOEIS dipaparkan");
        await Tangkap("04-moeis");
        await t.PaparanMoeis.CoreWebView2.ExecuteScriptAsync("document.getElementById('masuk').click()");
        await Tunggu(() => Task.FromResult(t.Enjin.Gambaran.Kelas.Count(k => k.Status == "berjaya") == 4), "empat kelas selesai");
        await Js("pergi('utama')");
        await Tangkap("05-utama-selesai");
        // Pusingan separa: dashboard tidak mendakwa semuanya berjalan.
        var separa = await Js("(()=>{const a=k;k={...k,g:{...k.g,enjin:'separa',tertangguh:2}};lukis(true);const t=document.querySelector('#isi').innerText;k=a;return t})()");
        Assert.Contains("Sebahagian kelas tertangguh", separa);
        Assert.Contains("2 kelas belum selesai", separa);
        Assert.DoesNotContain("Semuanya berjalan", separa);
        await Js("lukis(true)");
        // MOEIS ditutup: teks yang diminta Owner, halaman tidak dimuat semula tanpa henti, kemudian pulih sendiri.
        var muat = 0;
        t.PaparanMoeis.CoreWebView2.NavigationStarting += (_, _) => muat++;
        t.Ruang.Sim!.Tutup = true;
        t.Enjin.SelarasSekarang();
        await Tunggu(async () => (await Js("document.body.innerText")).Contains(PengawalEnjin.TeksMoeisTiada), "MOEIS ditutup");
        await Task.Delay(4000);
        Assert.InRange(muat, 1, 4);
        Assert.Equal(KeadaanEnjin.MenungguMoeis, t.Enjin.Gambaran.Enjin);
        await Tangkap("13-moeis-tutup");
        t.Ruang.Sim!.Tutup = false;
        t.Enjin.Segarkan();
        await Tunggu(async () => t.Enjin.Gambaran.Sesi == KeadaanSesi.Sedia && !(await Js("document.querySelector('#isi').innerText")).Contains("Menunggu MOEIS"), "MOEIS pulih");
        await Js("document.querySelector('#tanya').click()");
        await Tangkap("06-bantuan");
        await Js("pergi('penyelarasan')"); await Tangkap("07-penyelarasan");
        await Js("pergi('aktiviti')"); await Tangkap("08-aktiviti");
        await Js("pergi('tetapan')"); await Tangkap("09-tetapan");
        stor.SimpanTetapan(stor.BacaTetapan() with { Tema = "gelap" });
        t.Enjin.Catat("info", "", "Tema ditukar.");
        // Suis log masuk automatik seperti pada saluran sebenar: hidup, sedang berjalan, mati dan tanpa akaun.
        // Lukisan dibalut supaya kemas kini keadaan yang tiba di tengah ujian tidak mengembalikan paparan simulator.
        await Js("(window.asal=lukis,window.ganti=null,lukis=(a,b)=>{k={...k,simulator:false,idme:window.ganti||k.idme,g:{...k.g,sesi:'tamat',enjin:'menungguSesi'}};asal(a,b)},1)");
        Task Sebenar(string idmeJs) => Js("(window.ganti=" + idmeJs + ",lukis(true),1)");
        const string suis = "document.querySelector('[aria-label=\"Log masuk automatik\"]')";
        await Js("pergi('moeis')");
        await Sebenar("{ada:true,auto:true,cuba:true,berjalan:true}");
        Assert.Contains("Matikan untuk berhenti", await Js("document.querySelector('#isi').innerText"));
        Assert.Equal("true", await Js("[...document.querySelectorAll('button')].find(b=>b.textContent==='Log masuk sekarang').disabled"));
        await Sebenar("{ada:true,auto:true,cuba:true,berjalan:false}");
        await Tangkap("14-moeis-auto-hidup");
        await Sebenar("null");
        await Js(suis + ".click()");
        await Tunggu(() => Task.FromResult(!idme.T.LoginAuto), "suis mematikan log masuk automatik");
        Assert.True(akaun.Ada());
        await Tunggu(async () => await Js("k.idme.auto") == "false", "keadaan mati sampai ke paparan");
        await Sebenar("null");
        Assert.DoesNotContain("Log masuk sekarang", await Js("document.querySelector('#isi').innerText"));
        await Tangkap("15-moeis-auto-mati");
        await Js("pergi('tetapan')");
        await Sebenar("null");
        await Tangkap("16-tetapan-idme");
        await Js(suis + ".click()");
        await Tunggu(() => Task.FromResult(idme.T.LoginAuto), "suis menghidupkan semula");
        await Tunggu(async () => await Js("k.idme.auto") == "true", "keadaan hidup sampai ke paparan");
        await Sebenar("null");
        await Klik("Padam akaun");
        Assert.True(akaun.Ada()); // menunggu pengesahan
        await Js("document.querySelector('#sahkan [value=ya]').click()");
        await Tunggu(() => Task.FromResult(!akaun.Ada() && !idme.T.LoginAuto), "akaun dipadam dan suis dimatikan");
        await Tunggu(async () => await Js("k.idme.ada") == "false", "tiada akaun sampai ke paparan");
        await Js("pergi('moeis')");
        await Sebenar("null");
        Assert.Equal("true", await Js(suis + ".disabled"));
        await Tangkap("17-moeis-tiada-akaun");
        await Js("(lukis=window.asal,1)");
        t.Enjin.Catat("info", "", "Kembali kepada simulator.");
        await Js("pergi('utama')"); await Tunggu(async () => await Js("document.documentElement.dataset.tema") == "gelap", "tema gelap");
        await Tangkap("10-utama-gelap");
        await Js("pergi('penyelarasan')"); await Tangkap("11-penyelarasan-gelap");
        t.ClientSize = t.LogicalToDeviceUnits(new System.Drawing.Size(500, 700));
        foreach (var p in new[] { "utama", "penyelarasan", "moeis", "aktiviti", "tetapan" }) { await Js("pergi('" + p + "')"); await Task.Delay(300); await Tangkap("12-kecil-" + p); }
        await Js("pergi('moeis')"); await Js("(k={...k,simulator:false,idme:{ada:true,auto:true,cuba:true},g:{...k.g,sesi:'tamat'}},lukis(true),1)"); await Tangkap("18-kecil-moeis-auto");
        Assert.Equal("", await Js("[...document.querySelectorAll('button')].filter(b=>!b.closest('dialog')&&!(b.textContent.trim()||b.getAttribute('aria-label'))).map(b=>b.outerHTML).join()"));
        // Putus sambungan melepaskan simulator dan memadam datanya.
        Assert.NotNull(t.Ruang.Sim);
        await t.SambungAsync(null);
        Assert.Null(t.Ruang.Sim);
        Assert.False(File.Exists(Path.Combine(f.Laluan, "simulator.dat")));
        Assert.Equal(PortalDemo.Sambungan, stor.BacaSambungan());
    });

    private sealed class RunPalsu : IRegistryRunKey
    {
        private readonly Dictionary<string, string> _n = new();
        public string? Baca(string nama) => _n.GetValueOrDefault(nama);
        public void Tulis(string nama, string nilai) => _n[nama] = nilai;
        public void Padam(string nama) => _n.Remove(nama);
    }

    private static async Task<System.Drawing.Bitmap> Gambar(WebView2 w)
    {
        using var m = new MemoryStream();
        await w.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png, m);
        return new System.Drawing.Bitmap(m);
    }
}
