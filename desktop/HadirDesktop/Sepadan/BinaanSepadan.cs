using System.IO;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Ciri binaan yang ditetapkan semasa kompilasi. Tiada satu pun boleh ditukar melalui tetapan, fail atau portal.
/// </summary>
public static class BinaanSepadan
{
    /// <summary>
    /// Penghantaran ke MOEIS sebenar (kelulusan Owner 27 Disember 2026, P65). Binaan ujian kekal pada simulator.
    /// Penghantaran masih memerlukan Owner memilih mod Sebenar di portal dan kod API saluran Sebenar.
    /// </summary>
#if HADIR_PENGHANTARAN_SEBENAR
    public const bool PenghantaranSebenar = true;
#else
    public const bool PenghantaranSebenar = false;
#endif

    /// <summary>Binaan ujian Owner: folder, satu-tika dan mula-bersama-Windows berasingan daripada HADIR yang digunakan sekolah.</summary>
#if HADIR_UJIAN
    public const bool Ujian = true;
    public const string NamaFolder = "HadirDesktop-Ujian";
    public const string NamaPaparan = "HADIR Desktop (Ujian)";
#else
    public const bool Ujian = false;
    public const string NamaFolder = "HadirDesktop";
    public const string NamaPaparan = "HADIR Desktop";
#endif

    public static string FolderData(string? asas = null) => Path.Combine(
        asas ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), NamaFolder, "sepadan");
}
