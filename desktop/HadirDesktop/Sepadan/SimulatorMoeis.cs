using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;

namespace HadirDesktop.Sepadan;

/// <summary>
/// MOEIS rekaan dalam aplikasi: halaman dengan selektor yang sama seperti MOEIS KPM, dilayan daripada ingatan. Tiada permintaan rangkaian.
/// Saluran ujian daripada portal boleh membawa nama murid, jadi storan disulitkan dengan DPAPI.
/// </summary>
public sealed class SimulatorMoeis
{
    public const string Asal = "https://moeis-simulator.hadir.invalid";
    public const string Url = Asal + "/kehadiran";

    public sealed class Helaian { public Dictionary<string, string[]> Tanda { get; set; } = new(); public bool Disahkan { get; set; } public int Simpanan { get; set; } }
    public sealed class Data
    {
        public bool Sesi { get; set; }
        public Dictionary<string, List<string>> Kelas { get; set; } = new();
        public Dictionary<string, Helaian> Helaian { get; set; } = new();
    }

    private static readonly byte[] Entropi = Encoding.UTF8.GetBytes("HADIR-desktop-simulator-v1");
    private readonly string? _fail;
    private readonly object _kunci = new();
    private Data _d;

    public SimulatorMoeis(string? folder = null)
    {
        _fail = folder is null ? null : Path.Combine(folder, "simulator.dat");
        try { _d = _fail is not null && File.Exists(_fail) ? JsonSerializer.Deserialize<Data>(ProtectedData.Unprotect(File.ReadAllBytes(_fail), Entropi, DataProtectionScope.CurrentUser))! : new(); }
        catch { _d = new(); }
    }

    /// <summary>MOEIS ditutup: halaman ralat dengan kod HTTP 200, seperti MOEIS sebenar pada 28 Disember 2026.</summary>
    public volatile bool Tutup;
    public bool Sesi { get { lock (_kunci) return _d.Sesi; } set { lock (_kunci) { _d.Sesi = value; Simpan(); } } }
    public void Kosongkan() { lock (_kunci) { _d = new(); if (_fail is not null) File.Delete(_fail); } }

    /// <summary>Pastikan kelas wujud dan mengandungi nama ini (murid daripada tugasan portal ujian).</summary>
    public void Pastikan(string kelas, IEnumerable<string> nama)
    {
        lock (_kunci)
        {
            if (!_d.Kelas.TryGetValue(kelas, out var l)) _d.Kelas[kelas] = l = [.. DataRekaan.Murid(kelas)];
            foreach (var n in nama) if (!l.Any(x => PadananNama.Norm(x) == PadananNama.Norm(n))) l.Add(n);
            Simpan();
        }
    }

    public Helaian Lihat(string kelas, string tarikhIso)
    {
        lock (_kunci) return _d.Helaian.TryGetValue(kelas + "|" + tarikhIso, out var h) ? h : _d.Helaian[kelas + "|" + tarikhIso] = new();
    }

    /// <summary>Tanda manual oleh pengguna lain di MOEIS (id baris = m + nombor). null membuang tanda.</summary>
    public void TandaManual(string kelas, string tarikhIso, int baris, string? kategori, string sebab = "")
    {
        lock (_kunci)
        {
            Pastikan(kelas, []);
            var h = Lihat(kelas, tarikhIso);
            if (kategori is null) h.Tanda.Remove("m" + baris); else h.Tanda["m" + baris] = [kategori, sebab];
            Simpan();
        }
    }

    private void Simpan()
    {
        if (_fail is null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(_fail)!);
        File.WriteAllBytes(_fail, ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(_d), Entropi, DataProtectionScope.CurrentUser));
    }

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private sealed record PermintaanSimpan(string Kelas, string Tarikh, Dictionary<string, string[]> Tanda, bool Sahkan);

    public (int Kod, string Jenis, string Badan) Jawab(string kaedah, Uri u, string badan)
    {
        lock (_kunci)
        {
            var laluan = u.AbsolutePath;
            if (Tutup) return laluan == "/kehadiran" ? (200, "text/html; charset=utf-8", "<title>MOEIS</title><h1>500</h1><p>Error 500 - Internal Server Error.</p>") : (500, "application/json", "null");
            if (laluan == "/kehadiran") return (200, "text/html; charset=utf-8", SumberTerbenam.Teks(_d.Sesi ? "simulator.html" : "simulator-masuk.html"));
            if (laluan == "/masuk" && kaedah == "POST") { Sesi = true; return (200, "application/json", "true"); }
            if (!_d.Sesi) return (401, "application/json", "null");
            if (laluan == "/data")
            {
                foreach (var k in DataRekaan.Kelas) if (!_d.Kelas.ContainsKey(k)) Pastikan(k, []);
                var h = _d.Helaian.ToDictionary(x => x.Key, x => new { x.Value.Tanda, x.Value.Disahkan });
                return (200, "application/json", JsonSerializer.Serialize(new { kelas = _d.Kelas, helaian = h, katalog = DataRekaan.Katalog.Select(k => new { k.Kategori, k.Label, k.Sebab }) }, Json));
            }
            if (laluan == "/simpan" && kaedah == "POST" && JsonSerializer.Deserialize<PermintaanSimpan>(badan, Json) is { } p && _d.Kelas.ContainsKey(p.Kelas))
            {
                var h = Lihat(p.Kelas, p.Tarikh);
                (h.Tanda, h.Disahkan) = (p.Tanda, p.Sahkan);
                h.Simpanan++;
                Simpan();
                return (200, "application/json", "true");
            }
            return (404, "text/plain", "");
        }
    }

    /// <summary>Layan halaman simulator dalam WebView ini. Panggil hasilnya untuk melepaskan pengendali.</summary>
    public Action Pasang(CoreWebView2 wv)
    {
        void Layan(object? _, CoreWebView2WebResourceRequestedEventArgs e)
        {
            if (!e.Request.Uri.StartsWith(Asal + "/", StringComparison.Ordinal)) return;
            var badan = "";
            if (e.Request.Content is { } c) using (var r = new StreamReader(c, Encoding.UTF8)) badan = r.ReadToEnd();
            var (kod, jenis, isi) = Jawab(e.Request.Method, new Uri(e.Request.Uri), badan);
            e.Response = wv.Environment.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes(isi)), kod, kod == 200 ? "OK" : "Ralat", "Content-Type: " + jenis + "\r\nCache-Control: no-store");
        }
        wv.AddWebResourceRequestedFilter(Asal + "/*", CoreWebView2WebResourceContext.All);
        wv.WebResourceRequested += Layan;
        return () =>
        {
            wv.WebResourceRequested -= Layan;
            wv.RemoveWebResourceRequestedFilter(Asal + "/*", CoreWebView2WebResourceContext.All);
        };
    }
}

/// <summary>Portal saluran ujian: murid dalam tuntutan ditambah ke simulator supaya halamannya mempunyai kelas yang sama.</summary>
public sealed class PelayanBersimulator(IPelayanSepadan dalam, SimulatorMoeis sim) : IPelayanSepadan
{
    public Task<StatusPeranti> StatusAsync(CancellationToken ct) => dalam.StatusAsync(ct);
    public Task<IReadOnlyList<Tugasan>> SenaraiAsync(CancellationToken ct) => dalam.SenaraiAsync(ct);
    public async Task<Tuntutan?> KlaimAsync(string id, bool sahkanSahaja, CancellationToken ct)
    {
        var k = await dalam.KlaimAsync(id, sahkanSahaja, ct);
        if (k is not null) sim.Pastikan(k.Kelas, k.Murid.Select(m => m.Nama));
        return k;
    }
    public Task<Rancangan> PerbaharuiAsync(string id, string t, Bacaan b, CancellationToken ct) => dalam.PerbaharuiAsync(id, t, b, ct);
    public Task<string> BacaAsync(string id, int v, Bacaan b, CancellationToken ct) => dalam.BacaAsync(id, v, b, ct);
    public Task LepasAsync(string id, string t, string kod, CancellationToken ct) => dalam.LepasAsync(id, t, kod, ct);
    public Task SelesaiAsync(LaporanTertangguh l, CancellationToken ct) => dalam.SelesaiAsync(l, ct);
}

/// <summary>
/// Simulator dan portal demo wujud hanya semasa sambungan saluran ujian. Sambungan sebenar tidak pernah melalui simulator, jadi nama murid
/// sebenar tidak boleh tersalin ke dalamnya.
/// </summary>
public sealed class RuangUjian(string folder)
{
    private Action? _lepas;
    public SimulatorMoeis? Sim { get; private set; }
    public PortalDemo? Demo { get; private set; }

    public void Sediakan(Sambungan s, CoreWebView2? wv)
    {
        if (s.Saluran != "ujian") return;
        if (s.Demo) Demo ??= new PortalDemo(folder);
        if (Sim is not null) return;
        Sim = new SimulatorMoeis(folder);
        if (wv is not null) _lepas = Sim.Pasang(wv);
    }

    public IPelayanSepadan Portal(Sambungan s, HttpClient http) =>
        s.Saluran != "ujian" ? new PelayanSepadan(http, s) : new PelayanBersimulator(s.Demo ? Demo! : new PelayanSepadan(http, s), Sim!);

    /// <summary>Padam data simulator dan demo, dan lepaskan pengendali halaman.</summary>
    public void Lepas()
    {
        _lepas?.Invoke();
        _lepas = null;
        Sim?.Kosongkan();
        Demo?.Kosongkan();
        (Sim, Demo) = (null, null);
    }
}

public static class SumberTerbenam
{
    public static byte[] Bait(string nama) => Baca("ui/" + nama);
    public static byte[] Skrip(string nama) => Baca("skrip/" + nama);
    private static byte[] Baca(string nama)
    {
        using var s = typeof(SumberTerbenam).Assembly.GetManifestResourceStream(nama) ?? throw new FileNotFoundException(nama);
        using var m = new MemoryStream();
        s.CopyTo(m);
        return m.ToArray();
    }
    public static bool Ada(string nama) => typeof(SumberTerbenam).Assembly.GetManifestResourceInfo("ui/" + nama) is not null;
    public static string Teks(string nama) => Encoding.UTF8.GetString(Bait(nama));
}
