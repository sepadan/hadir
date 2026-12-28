using System.IO;
using System.Text.Json;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Portal rekaan dalam aplikasi untuk mencuba keseluruhan aliran tanpa internet. Meniru kontrak 2 secara ringkas; pelayan sebenar
/// (platform: src/hadirMoeis.ts) kekal rujukan dan diuji berasingan. Data rekaan sahaja.
/// </summary>
public sealed class PortalDemo : IPelayanSepadan
{
    public sealed class Kelas
    {
        public string Nama { get; set; } = "";
        public Dictionary<string, string[]> Tanda { get; set; } = new();
        public Dictionary<string, string[]> Milik { get; set; } = new();
        public string Status { get; set; } = "";
        public string Mesej { get; set; } = "";
        public int Versi { get; set; }
        public string Tuntutan { get; set; } = "";
        public DateTimeOffset Kemas { get; set; }
    }
    private sealed class Data { public string Hari { get; set; } = ""; public List<Kelas> Kelas { get; set; } = []; }

    private readonly string? _fail;
    private readonly TimeProvider _masa;
    private readonly object _kunci = new();
    private Data _d = new();

    /// <summary>Alat ujian: meniru internet terputus.</summary>
    public bool Terputus { get; set; }

    public static Sambungan Sambungan => new("demo", "HD1." + new string('0', 32) + "." + new string('0', 64), "Sekolah Rekaan SePadan", "DEMO", "PC demo", "ujian") { Demo = true };

    public PortalDemo(string? folder = null, TimeProvider? masa = null)
    {
        _fail = folder is null ? null : Path.Combine(folder, "demo.json");
        _masa = masa ?? TimeProvider.System;
        try { if (_fail is not null && File.Exists(_fail)) _d = JsonSerializer.Deserialize<Data>(File.ReadAllText(_fail))!; } catch { _d = new(); }
        HariBaharu();
    }

    public string HariIni => _masa.GetUtcNow().ToOffset(TimeSpan.FromHours(8)).ToString("yyyy-MM-dd");

    private void HariBaharu()
    {
        if (_d.Hari == HariIni && _d.Kelas.Count > 0) return;
        _d = new() { Hari = HariIni, Kelas = DataRekaan.Kelas.Select(k => new Kelas { Nama = k }).ToList() };
        Isi(0, (1, "D", "DEMAM"), (4, "J", "BALIK KAMPUNG"));
        Isi(1);
        Isi(2, (0, "B", "WAKIL SEKOLAH"));
        Isi(3, (7, "D", "SAKIT MATA"), (9, "A", "PEMBELAJARAN DI RUMAH"));
    }

    private void Isi(int i, params (int Baris, string Kategori, string Sebab)[] tanda)
    {
        var k = _d.Kelas[i];
        k.Tanda = tanda.ToDictionary(t => DataRekaan.Murid(k.Nama)[t.Baris], t => new[] { t.Kategori, t.Sebab });
        k.Versi++;
        Tukar(k, "menunggu", "");
    }

    /// <summary>Alat ujian: guru mengisi kelas yang belum diisi atau membetulkan kelas pertama yang sudah selesai.</summary>
    public string GuruHantar()
    {
        lock (_kunci)
        {
            HariBaharu();
            var i = _d.Kelas.FindIndex(k => k.Status == "");
            if (i < 0) i = _d.Kelas.FindIndex(k => k.Status is "berjaya" or "semakan_manual" or "gagal");
            if (i < 0) return "";
            if (_d.Kelas[i].Tanda.Count == 1) Isi(i, (2, "D", "DEMAM"), (5, "N", "BANGUN LEWAT")); else Isi(i, (2, "D", "DEMAM"));
            return _d.Kelas[i].Nama;
        }
    }

    public void Kosongkan() { lock (_kunci) { _d = new(); HariBaharu(); } }

    private void Tukar(Kelas k, string status, string mesej)
    {
        (k.Status, k.Mesej, k.Kemas) = (status, mesej, _masa.GetUtcNow());
        if (status != "sedang_dihantar") k.Tuntutan = "";
        if (_fail is null) return;
        Directory.CreateDirectory(Path.GetDirectoryName(_fail)!);
        File.WriteAllText(_fail, JsonSerializer.Serialize(_d));
    }

    private Task<T> Buat<T>(Func<T> f) { if (Terputus) throw new RalatTalian("Demo: internet diputuskan."); lock (_kunci) { HariBaharu(); return Task.FromResult(f()); } }
    private Kelas Cari(string id) => _d.Kelas.FirstOrDefault(k => "demo-" + k.Nama == id) ?? throw new RalatDitolak("Tugasan tidak ditemui.");
    private Kelas Pegang(string id, string t) => Cari(id) is var k && k.Tuntutan == t && t.Length > 0 ? k : throw new RalatDitolak("Hanya pemilik tugasan boleh melepaskannya.");

    public Task<StatusPeranti> StatusAsync(CancellationToken ct) => Buat(() =>
        new StatusPeranti(Sambungan.Sekolah, "DEMO", "PC demo", "ujian", "ujian", true, "", HariIni, _d.Kelas.Count, _d.Kelas.Count(k => k.Status != "")));
    public Task<IReadOnlyList<Tugasan>> SenaraiAsync(CancellationToken ct) => Buat<IReadOnlyList<Tugasan>>(() =>
        _d.Kelas.Where(k => k.Status != "").Select(k => new Tugasan("demo-" + k.Nama, k.Versi, HariIni, k.Nama, k.Status, k.Mesej, k.Kemas.ToString("o"))).ToArray());
    public Task<Tuntutan?> KlaimAsync(string id, bool sahkanSahaja, CancellationToken ct) => Buat(() =>
    {
        var k = Cari(id);
        if (sahkanSahaja ? k.Status != "tersimpan" : k.Status is not ("menunggu" or "sedang_dihantar")) return null;
        if (!sahkanSahaja) Tukar(k, "sedang_dihantar", "");
        k.Tuntutan = Guid.NewGuid().ToString("N");
        return new Tuntutan(id, HariIni, k.Nama, k.Tanda.Select(t => new TandaMurid(t.Key, t.Value[0], t.Value[1], t.Key)).ToArray(), k.Tanda.Count == 0, k.Tuntutan);
    });

    private static bool Sama(string[]? a, string[]? b) => a is not null && b is not null && a.SequenceEqual(b);

    private (string? Sebab, List<Tulisan> Tulis, List<int> Buang) Banding(Kelas k, Bacaan b)
    {
        if (!b.Lengkap || b.Senarai.Count == 0 || b.Kelas != k.Nama || b.TarikhIso != HariIni) return ("bacaan", [], []);
        var (ikut, tulis, buang) = (new Dictionary<string, string[]>(), new List<Tulisan>(), new List<int>());
        for (var i = 0; i < b.Senarai.Count; i++)
        {
            var r = b.Senarai[i];
            var ada = r.Kategori.Length > 0 ? new[] { r.Kategori, r.Sebab } : null;
            var mahu = k.Tanda.GetValueOrDefault(r.Nama);
            if (ada is null ? mahu is null : Sama(ada, mahu)) continue;
            if (ada is null) { if (k.Milik.ContainsKey(r.Nama)) return ("semak", [], []); tulis.Add(new(i, mahu![0], mahu[1], r.Nama)); }
            else if (Sama(ada, k.Milik.GetValueOrDefault(r.Nama))) { if (mahu is null) buang.Add(i); else tulis.Add(new(i, mahu[0], mahu[1], r.Nama)); }
            else ikut[r.Nama] = ada;
        }
        if (ikut.Count == 0) return (null, tulis, buang);
        foreach (var (n, t) in ikut) k.Tanda[n] = t;
        k.Versi++;
        var siap = tulis.Count + buang.Count == 0 && b.Disahkan;
        Tukar(k, siap ? "berjaya" : "menunggu", "Rekod " + ikut.Count + " murid diselaraskan mengikut MOEIS.");
        return ("diselaras", [], []);
    }

    private const string TeksSemak = "Tanda tidak hadir yang pernah ada dalam MOEIS kini tiada. Semak dengan guru kelas.";
    public Task<Rancangan> PerbaharuiAsync(string id, string t, Bacaan b, CancellationToken ct) => Buat(() =>
    {
        var k = Pegang(id, t);
        var (sebab, tulis, buang) = Banding(k, b);
        if (sebab == "semak") Tukar(k, "semakan_manual", TeksSemak);
        if (sebab is not null) return new Rancangan(false, sebab, null, null);
        return tulis.Count + buang.Count == 0 && b.Disahkan ? new(false, "sepadan", null, null) : new Rancangan(true, null, tulis, buang);
    });
    public Task<string> BacaAsync(string id, int versi, Bacaan b, CancellationToken ct) => Buat(() =>
    {
        var k = Cari(id);
        if (k.Status != "berjaya" || k.Versi != versi) return "lapuk";
        var (sebab, _, _) = Banding(k, b);
        if (sebab == "semak") Tukar(k, "semakan_manual", TeksSemak);
        if (sebab is null or "diselaras" && !b.Disahkan) { Tukar(k, "semakan_manual", "Kelas ini tidak lagi bertanda TELAH DISAHKAN dalam MOEIS."); return "semak"; }
        return sebab ?? "sepadan";
    });
    public Task LepasAsync(string id, string t, string kod, CancellationToken ct) => Buat(() =>
    { var k = Pegang(id, t); if (k.Status == "sedang_dihantar") Tukar(k, "menunggu", ""); else k.Tuntutan = ""; return true; });
    public Task SelesaiAsync(LaporanTertangguh l, CancellationToken ct) => Buat(() =>
    {
        var k = Pegang(l.Id, l.Tuntutan);
        foreach (var n in l.Ditulis) k.Milik[n] = k.Tanda[n];
        foreach (var n in k.Milik.Keys.Except(k.Tanda.Keys).ToArray()) if (l.Keputusan == "berjaya") k.Milik.Remove(n);
        Tukar(k, l.Keputusan, l.Mesej);
        return true;
    });
}
