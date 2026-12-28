using System.Text.Json;
using HadirDesktop.Sepadan;

namespace HadirDesktop.Tests;

/// <summary>Halaman MOEIS dalam ingatan dengan cangkuk untuk mengubahnya pada saat yang tepat.</summary>
internal sealed class HalamanPalsu : IHalamanMoeis
{
    public sealed class Helaian { public List<BarisHalaman> Baris = []; public bool Disahkan; public int Simpanan; }
    public readonly Dictionary<string, Helaian> Kelas = new();
    public bool Simulator { get; set; } = true;
    public bool Sesi = true, SesiRalat;
    /// <summary>MOEIS membalas halaman ralat: bukan halaman kehadiran dan bukan log masuk.</summary>
    public bool PelayanRosak;
    public HasilSimpan? PaksaHasil;      // hasil dilaporkan selepas simpanan benar-benar berlaku
    public Action? SebelumSimpan, SelepasSimpan, SebelumBaca;
    public Func<bool>? BukaGagal, UbahGagal;
    /// <summary>Log masuk automatik; null = tidak dihidupkan.</summary>
    public Func<bool>? Masuk;
    public int MasukDipanggil;
    public Task<bool> MasukAsync(CancellationToken ct) { MasukDipanggil++; return Task.FromResult(Masuk?.Invoke() == true); }
    public int Buka, Ubah;
    public Action? SelepasBuka;
    public KeadaanHalaman? Dibuka { get; private set; }
    /// <summary>Pemilih halaman seperti yang dipaparkan. Ujian boleh menukarnya seperti pengguna.</summary>
    public string Tahun = "", NamaKelas = "", Tarikh = "";
    private string _kelas = "";
    private List<BarisHalaman> _borang = [];

    public Helaian Tambah(string kelas, params string[] nama) =>
        Kelas[kelas] = new() { Baris = nama.Select((n, i) => new BarisHalaman("m" + i, n, "", "")).ToList() };
    public void Manual(string kelas, int i, string kategori, string sebab)
    {
        Kelas[kelas].Baris[i] = Kelas[kelas].Baris[i] with { Kategori = kategori, Sebab = sebab };
        if (kelas == _kelas) _borang[i] = _borang[i] with { Kategori = kategori, Sebab = sebab };
    }
    /// <summary>Jawapan pelayan apabila halaman yang terbuka sudah lama; null = sama seperti Sesi.</summary>
    public bool? SesiPelayan;
    public Task<bool?> BuktiSesiAsync(TimeSpan usia, CancellationToken ct) => SesiRalat ? throw new InvalidOperationException("halaman") : Task.FromResult<bool?>(PelayanRosak ? null : SesiPelayan ?? Sesi);
    public Action? SemakSesi;
    public Task<bool> SesiSahAsync(CancellationToken ct)
    {
        SemakSesi?.Invoke();
        return SesiRalat ? throw new InvalidOperationException("halaman") : Task.FromResult(Sesi && !PelayanRosak);
    }
    public Task<HasilBuka> BukaAsync(string kelas, string tarikh, CancellationToken ct)
    {
        Buka++;
        Dibuka = null;
        if (!Sesi) throw new RalatSesiTamat();
        if (PelayanRosak) return Task.FromResult(HasilBuka.TidakSedia);
        if (BukaGagal?.Invoke() == true) return Task.FromResult(HasilBuka.TidakSedia);
        if (!Kelas.TryGetValue(kelas, out var h)) return Task.FromResult(HasilBuka.KelasTiada);
        var s = KelasTahunMoeis.Terbitkan(kelas);
        (_kelas, Tahun, NamaKelas, Tarikh, _borang) = (kelas, s.Tahun, s.Kelas, PenghantaranMoeisFlow.FormatTarikhPaparan(tarikh)!, [.. h.Baris]);
        Dibuka = Baca();
        SelepasBuka?.Invoke();
        return Task.FromResult(HasilBuka.Sedia);
    }
    public Task<KeadaanHalaman?> BacaAsync(CancellationToken ct)
    {
        SebelumBaca?.Invoke();
        return Task.FromResult<KeadaanHalaman?>(Baca());
    }
    private KeadaanHalaman Baca() => new(Tahun, NamaKelas, Tarikh, true, Kelas[_kelas].Disahkan, [.. _borang]);
    public Task<bool> UbahAsync(KeadaanHalaman asal, IReadOnlyList<Tulisan> tulis, IReadOnlyList<int> buang, CancellationToken ct)
    {
        Ubah++;
        if (UbahGagal?.Invoke() == true) return Task.FromResult(false);
        foreach (var i in buang) _borang[i] = _borang[i] with { Kategori = "", Sebab = "" };
        foreach (var t in tulis) _borang[t.Baris] = _borang[t.Baris] with { Kategori = t.Kategori, Sebab = t.Sebab };
        return Task.FromResult(true);
    }
    public Task<HasilSimpan> SimpanAsync(KeadaanHalaman j, CancellationToken ct)
    {
        SebelumSimpan?.Invoke();
        if (!Baca().SasaranSama(j) || !_borang.SequenceEqual(j.Baris)) return Task.FromResult(HasilSimpan.Berubah);
        var h = Kelas[_kelas];
        (h.Baris, h.Disahkan) = ([.. _borang], true);
        h.Simpanan++;
        SelepasSimpan?.Invoke();
        return Task.FromResult(PaksaHasil ?? HasilSimpan.Disimpan);
    }
}

/// <summary>Meneruskan ke portal lain dengan cangkuk sebelum dan selepas setiap kaedah.</summary>
internal sealed class PortalBercangkuk(IPelayanSepadan p) : IPelayanSepadan
{
    public readonly List<string> Panggilan = [];
    public Action<string>? Sebelum, Selepas;
    /// <summary>Senarai mengandungi kelas ini sahaja.</summary>
    public string? Hanya;
    /// <summary>Ubah tugasan yang disenaraikan, seperti keputusan pengurus di portal.</summary>
    public Func<Tugasan, Tugasan>? Ganti;
    private async Task<T> Lalu<T>(string n, Func<Task<T>> f) { Panggilan.Add(n); Sebelum?.Invoke(n); var h = await f(); Selepas?.Invoke(n); return h; }
    public Task<StatusPeranti> StatusAsync(CancellationToken ct) => Lalu("status", () => p.StatusAsync(ct));
    public Task<IReadOnlyList<Tugasan>> SenaraiAsync(CancellationToken ct) => Lalu<IReadOnlyList<Tugasan>>("senarai", async () => [.. (await p.SenaraiAsync(ct)).Where(t => Hanya is null || t.Kelas == Hanya).Select(t => Ganti?.Invoke(t) ?? t)]);
    public Task<Tuntutan?> KlaimAsync(string id, bool v, CancellationToken ct) => Lalu("klaim", () => p.KlaimAsync(id, v, ct));
    public Task<Rancangan> PerbaharuiAsync(string id, string t, Bacaan b, CancellationToken ct) => Lalu("perbaharui", () => p.PerbaharuiAsync(id, t, b, ct));
    public Task<string> BacaAsync(string id, int v, Bacaan b, CancellationToken ct) => Lalu("baca", () => p.BacaAsync(id, v, b, ct));
    public Task LepasAsync(string id, string t, string kod, CancellationToken ct) => Lalu("lepas:" + kod, async () => { await p.LepasAsync(id, t, kod, ct); return 0; });
    public Task SelesaiAsync(LaporanTertangguh l, CancellationToken ct) => Lalu("selesai:" + l.Keputusan, async () => { await p.SelesaiAsync(l, ct); return 0; });
}

internal sealed class FolderSementara : IDisposable
{
    public string Laluan { get; } = Path.Combine(Path.GetTempPath(), "hadir-ujian-" + Guid.NewGuid().ToString("N"));
    public FolderSementara() => Directory.CreateDirectory(Laluan);
    public void Dispose() { try { Directory.Delete(Laluan, true); } catch { /* WebView2 mungkin masih memegang fail */ } }
}
