using System.IO;
using System.Net.Http;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Kemas kini daripada portal SePadan. Portal mengumumkan versi, alamat keluaran dan SHA256; pembacaan, muat turun dan pengesahan
/// menggunakan semula <see cref="ManifestKemasKini"/> dan <see cref="MuatTurunKemasKini"/> daripada 1.0.25.
/// </summary>
public sealed class KemasKiniSepadan(HttpClient http, StorSepadan stor, string folder, string versi)
{
    public const string Laluan = "/hadir-desktop/latest.json";

    public async Task<(TawaranKemasKini? Tawaran, string Sebab)> SemakAsync(string? endpoint, CancellationToken ct = default)
    {
        var t = ManifestKemasKini.Baca(await SumberKemasKini.BacaManifestAsync(http, ct, SasaranSepadan.Portal(endpoint) + Laluan), versi, out var sebab);
        return (t, sebab);
    }

    /// <summary>Setiap versi dipasang secara automatik sekali sahaja. Jika pemasangan gagal, aplikasi tidak berulang kali ditutup.</summary>
    public bool BolehAutomatik(TawaranKemasKini t) => stor.BacaTetapan() is { KemasKiniAuto: true } s && s.KemasKiniDicuba != t.Versi;

    /// <summary>Fail yang dipulangkan sudah disahkan saiz dan SHA256.</summary>
    public Task<string> SediakanAsync(TawaranKemasKini t, CancellationToken ct = default)
    {
        var f = Path.Combine(folder, "kemas-kini");
        if (Directory.Exists(f))
            foreach (var lama in Directory.GetFiles(f, "HadirDesktop-*.exe*")) try { File.Delete(lama); } catch (IOException) { }
        return new MuatTurunKemasKini(http).MuatTurunAsync(t, f, ct);
    }

    /// <summary>Skrip pemasangan daripada exe ini, supaya PC yang tiada skrip atau mempunyai skrip lama tetap boleh dikemas kini.</summary>
    public void SediakanSkrip()
    {
        foreach (var n in new[] { PerintahKemasKini.NamaSkrip, "hentikan-hadir.ps1" }) File.WriteAllBytes(Path.Combine(folder, n), SumberTerbenam.Skrip(n));
    }

    public void Tanda(TawaranKemasKini t, bool dulang) => stor.SimpanTetapan(stor.BacaTetapan() with { KemasKiniDicuba = t.Versi, MulaDulang = dulang });
}
