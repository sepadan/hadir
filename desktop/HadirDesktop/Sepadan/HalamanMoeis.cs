namespace HadirDesktop.Sepadan;

/// <summary>Satu baris murid pada halaman MOEIS. Id ialah ID baris MOEIS dan tidak pernah meninggalkan PC.</summary>
public sealed record BarisHalaman(string Id, string Nama, string Kategori, string Sebab)
{
    public override string ToString() => "BarisHalaman (dirahsiakan)";
}

/// <summary>
/// Keseluruhan halaman kelas daripada SATU bacaan skrip. Lengkap hanya jika setiap baris telah dimuat dan setiap murid
/// tidak hadir mempunyai kategori dan sebab. Tidak dilog atau disimpan.
/// </summary>
public sealed record KeadaanHalaman(string Tahun, string Kelas, string Tarikh, bool Lengkap, bool Disahkan, IReadOnlyList<BarisHalaman> Baris)
{
    public bool SamaDengan(KeadaanHalaman? lain) => lain is not null && Tahun == lain.Tahun && Kelas == lain.Kelas && Tarikh == lain.Tarikh &&
        Lengkap == lain.Lengkap && Disahkan == lain.Disahkan && Baris.SequenceEqual(lain.Baris);

    public bool SasaranSama(KeadaanHalaman? lain) => lain is not null && Tahun == lain.Tahun && Kelas == lain.Kelas && Tarikh == lain.Tarikh;

    /// <summary>Tahun, kelas dan tarikh yang dibaca daripada pemilih halaman ini ialah kelas dan tarikh tugasan.</summary>
    public bool Untuk(string kelas, string tarikhIso) =>
        KelasTahunMoeis.Terbitkan(kelas) is { Ok: true } s && PadananDropdown.Padan("", Tahun, s.Tahun) && PadananDropdown.Padan("", Kelas, s.Kelas) &&
        PenghantaranMoeisFlow.FormatTarikhPaparan(tarikhIso) is { } t && Tarikh == t;

    /// <summary>Label tugasan hanya diberi kepada bacaan yang memang daripada kelas dan tarikh itu.</summary>
    public Bacaan UntukPortal(string kelas, string tarikhIso) => Untuk(kelas, tarikhIso)
        ? new(kelas, tarikhIso, Lengkap, Disahkan, Baris.Select(b => new BarisBacaan(b.Nama, b.Kategori, b.Sebab)).ToArray())
        : throw new InvalidOperationException("Bacaan bukan daripada kelas dan tarikh tugasan.");

    /// <summary>Keadaan asal ditambah TEPAT tulis dan buang. Null jika rancangan menunjuk baris yang tiada.</summary>
    public KeadaanHalaman? Selepas(IReadOnlyList<Tulisan> tulis, IReadOnlyList<int> buang)
    {
        var baris = Baris.ToArray();
        var disentuh = new HashSet<int>();
        foreach (var i in buang)
        {
            if (i < 0 || i >= baris.Length || !disentuh.Add(i) || baris[i].Kategori.Length == 0) return null;
            baris[i] = baris[i] with { Kategori = "", Sebab = "" };
        }
        foreach (var t in tulis)
        {
            if (t.Baris < 0 || t.Baris >= baris.Length || !disentuh.Add(t.Baris) || t.Kategori.Length == 0 || t.Sebab.Length == 0) return null;
            baris[t.Baris] = baris[t.Baris] with { Kategori = t.Kategori, Sebab = t.Sebab };
        }
        return this with { Baris = baris };
    }
}

public enum HasilBuka { Sedia, TidakSedia, KelasTiada }

public enum HasilSimpan
{
    /// <summary>Butang ditekan dan MOEIS memaparkan "Berjaya.".</summary>
    Disimpan,
    /// <summary>Semakan 3 gagal: butang TIDAK ditekan.</summary>
    Berubah,
    /// <summary>Dialog tiada: butang TIDAK ditekan.</summary>
    TidakDitekan,
    /// <summary>Butang ditekan tetapi kejayaan tidak dipaparkan.</summary>
    TidakPasti,
}

public sealed class RalatSesiTamat() : Exception("Sesi MOEIS tamat.");

/// <summary>MOEIS tidak memberi halaman kehadiran (ditutup, ralat pelayan atau terlalu lambat) dan tiada bukti sesi tamat.</summary>
public sealed class RalatMoeisTiada() : Exception("Perkhidmatan MOEIS tidak tersedia.");

/// <summary>Sempadan antara enjin dengan halaman MOEIS. Enjin tidak mengetahui selektor; halaman tidak membuat keputusan.</summary>
public interface IHalamanMoeis
{
    /// <summary>true bagi MOEIS simulator; false bagi MOEIS KPM.</summary>
    bool Simulator { get; }
    Task<bool> SesiSahAsync(CancellationToken ct);
    /// <summary>Log masuk automatik jika pengguna menghidupkannya. Dipanggil hanya apabila ada kelas perlu diproses.</summary>
    Task<bool> MasukAsync(CancellationToken ct) => Task.FromResult(false);
    /// <summary>Muat semula halaman, kemudian pilih tarikh dan kelas. Borang yang belum disimpan dibuang.</summary>
    /// <exception cref="RalatSesiTamat"/>
    Task<HasilBuka> BukaAsync(string kelas, string tarikhIso, CancellationToken ct);
    /// <summary>
    /// Bukti sesi tanpa memuat semula atau mengalihkan halaman. true: pelayan MOEIS memberi halaman kehadiran dalam tempoh <paramref name="usia"/>;
    /// false: log masuk diperlukan; null: tidak dapat dipastikan.
    /// </summary>
    Task<bool?> BuktiSesiAsync(TimeSpan usia, CancellationToken ct);
    /// <summary>Halaman yang disahkan oleh BukaAsync terakhir; null jika ia tidak memulangkan Sedia.</summary>
    KeadaanHalaman? Dibuka { get; }
    /// <summary>Baca halaman yang sedang dipaparkan tanpa memuatkannya semula.</summary>
    Task<KeadaanHalaman?> BacaAsync(CancellationToken ct);
    /// <summary>Ubah tepat baris yang diberi dalam borang. Tiada simpanan.</summary>
    Task<bool> UbahAsync(KeadaanHalaman asal, IReadOnlyList<Tulisan> tulis, IReadOnlyList<int> buang, CancellationToken ct);
    /// <summary>Buka dialog, kemudian banding halaman dengan jangkaan dan tekan Simpan &amp; Sahkan dalam satu skrip.</summary>
    Task<HasilSimpan> SimpanAsync(KeadaanHalaman jangkaan, CancellationToken ct);
}
