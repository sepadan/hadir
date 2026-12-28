using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace HadirDesktop.Sepadan;

public sealed record Sambungan(string Endpoint, string Token, string Sekolah, string KodSekolah, string Peranti, string Saluran)
{
    public bool Demo { get; init; }
    public string IdPeranti => KodApi.IdPeranti(Token) ?? "";
    public override string ToString() => "Sambungan " + Sekolah + " (token dirahsiakan)";
}

/// <summary>Laporan Selesai yang belum sampai ke portal. ID dan rujukan sahaja; tiada nama murid.</summary>
public sealed record LaporanTertangguh(string Id, string Keputusan, string Mesej, int? Bil, string Tuntutan, string[] Ditulis, string TarikhIso);

public sealed record TetapanSepadan
{
    /// <summary>terang, gelap atau sistem.</summary>
    public string Tema { get; init; } = "sistem";
    /// <summary>Enjin berjalan semasa aplikasi ditutup: sambung semula apabila dibuka.</summary>
    public bool EnjinHidup { get; init; }
    public int SelangSaat { get; init; } = 60;
    public int BacaSemulaMinit { get; init; } = 30;
    public bool KemasKiniAuto { get; init; } = true;
    /// <summary>Versi terakhir yang dipasang secara automatik.</summary>
    public string KemasKiniDicuba { get; init; } = "";
    /// <summary>Sekali sahaja: selepas kemas kini automatik, buka semula di sebelah jam jika tetingkap memang tertutup.</summary>
    public bool MulaDulang { get; init; }
    /// <summary>PC ini dipasang daripada portal SePadan; jangan kembali ke paparan 1.0.x.</summary>
    public bool SepadanDipilih { get; init; }
    /// <summary>Mula bersama Windows sudah dihidupkan sekali oleh aplikasi atau ditukar oleh pengguna; pilihan pengguna tidak ditimpa.</summary>
    public bool AutostartDitetapkan { get; init; }
}

/// <summary>
/// Fail SePadan dalam %LOCALAPPDATA%\&lt;folder&gt;\sepadan\. Berasingan daripada fail sistem lama, yang tidak dibaca, diubah atau dipadam.
/// Sambungan dan laporan disulitkan dengan DPAPI pengguna Windows semasa.
/// </summary>
public sealed class StorSepadan
{
    private static readonly byte[] Entropi = Encoding.UTF8.GetBytes("HADIR-desktop-sepadan-v1");
    private readonly string _folder;
    private readonly object _kunci = new();

    public StorSepadan(string? folder = null) => _folder = folder ?? BinaanSepadan.FolderData();
    public string Folder => _folder;
    private string FailSambungan => Path.Combine(_folder, "sambungan.dat");
    private string FailLaporan => Path.Combine(_folder, "laporan.dat");
    private string FailTetapan => Path.Combine(_folder, "tetapan.json");

    public bool AdaFailSambungan => File.Exists(FailSambungan);

    public Sambungan? BacaSambungan()
    {
        var s = BacaSulit<Sambungan>(FailSambungan);
        return s is not null && KodApi.IdPeranti(s.Token) is not null ? s : null;
    }

    public void SimpanSambungan(Sambungan s)
    {
        TulisSulit(FailSambungan, s);
        // Baca semula: sambungan yang tidak dapat dibuka selepas mula semula bukan sambungan.
        if (BacaSambungan() != s) throw new IOException("Sambungan tidak dapat disahkan selepas disimpan.");
    }

    /// <summary>Dipanggil sebelum kod sekali guna ditebus: storan mesti berfungsi dahulu.</summary>
    public void UjiTulis()
    {
        var uji = Path.Combine(_folder, "uji.dat");
        TulisSulit(uji, "uji");
        var ok = BacaSulit<string>(uji) == "uji";
        File.Delete(uji);
        if (!ok) throw new IOException("DPAPI tidak berfungsi.");
    }

    public void PadamSambungan()
    {
        lock (_kunci) { File.Delete(FailSambungan); File.Delete(FailLaporan); }
    }

    public IReadOnlyList<LaporanTertangguh> BacaLaporan() => BacaSulit<LaporanTertangguh[]>(FailLaporan) ?? [];

    public void SimpanLaporan(IReadOnlyList<LaporanTertangguh> senarai)
    {
        if (senarai.Count == 0) { lock (_kunci) if (File.Exists(FailLaporan)) File.Delete(FailLaporan); }
        else TulisSulit(FailLaporan, senarai.ToArray());
    }

    public TetapanSepadan BacaTetapan()
    {
        try { return JsonSerializer.Deserialize<TetapanSepadan>(File.ReadAllText(FailTetapan)) ?? new(); }
        catch { return new(); }
    }

    public void SimpanTetapan(TetapanSepadan t) => Tulis(FailTetapan, JsonSerializer.SerializeToUtf8Bytes(t));

    private T? BacaSulit<T>(string fail) where T : class
    {
        try
        {
            byte[] bait;
            lock (_kunci) { if (!File.Exists(fail)) return null; bait = File.ReadAllBytes(fail); }
            return JsonSerializer.Deserialize<T>(ProtectedData.Unprotect(bait, Entropi, DataProtectionScope.CurrentUser));
        }
        catch { return null; }
    }

    private void TulisSulit<T>(string fail, T nilai) =>
        Tulis(fail, ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(nilai), Entropi, DataProtectionScope.CurrentUser));

    // Fail sementara kemudian ganti: elektrik terputus tidak meninggalkan fail separuh tulis.
    private void Tulis(string fail, byte[] bait)
    {
        lock (_kunci)
        {
            Directory.CreateDirectory(_folder);
            var sementara = fail + ".baharu";
            using (var f = new FileStream(sementara, FileMode.Create, FileAccess.Write, FileShare.None)) { f.Write(bait); f.Flush(true); }
            File.Move(sementara, fail, overwrite: true);
        }
    }
}
