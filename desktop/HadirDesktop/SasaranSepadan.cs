using System;
using System.Collections.Generic;
using System.Linq;

namespace HadirDesktop;

/// <summary>
/// P45 · Pangkalan enjin SePadan untuk HADIR Desktop. Kod HS1 mengekod
/// [endpoint, rahsia64hex]; endpoint mesti tepat pada satu origin SePadan yang
/// dibenam dalam keluaran dan laluan /api/v1/hadir-enjin. Corak hos atau https
/// semata-mata bukan kepercayaan.
///
/// Senarai origin dibenam: staging untuk ujian. Origin production hanya
/// ditambah selepas kelulusan Owner (P37 D04 / P43); jangan brek senarai ini
/// daripada input pengguna atau fail tetapan.
/// </summary>
public static class SasaranSepadan
{
    public const string LaluanEnjin = "/api/v1/hadir-enjin";

    /// <summary>
    /// Origin SePadan yang dibenam dalam binaan ini. Binaan biasa: staging sahaja.
    /// Binaan ujian setempat (HADIRLocalTest=true → HADIR_LOCAL_TEST) menambah
    /// https://localhost:8787 untuk wrangler dev --local-protocol https.
    /// Staging dan production SePadan tetap menolak origin setempat (SEPADAN_ENV).
    /// </summary>
#if HADIR_LOCAL_TEST
    public static readonly string[] OriginDibenarkan =
    {
        "https://sepadan-staging.sekolah-3458-cm1.workers.dev",
        "https://localhost:8787",
    };
#else
    public static readonly string[] OriginDibenarkan =
    {
        "https://sepadan-staging.sekolah-3458-cm1.workers.dev",
    };
#endif

    public static bool SahkanEndpoint(string? nilai) => SahkanEndpoint(nilai, OriginDibenarkan);

    /// <summary>
    /// PURE validation: https, tiada userinfo/port/query/fragment, laluan tepat
    /// /api/v1/hadir-enjin, dan origin dalam senarai dibenarkan. Perbandingan
    /// rentetan asal mengelakkan normalisasi Uri menerima bentuk lain.
    /// </summary>
    public static bool SahkanEndpoint(string? nilai, IEnumerable<string> originDibenarkan)
    {
        if (string.IsNullOrWhiteSpace(nilai)) return false;
        if (!Uri.TryCreate(nilai, UriKind.Absolute, out var u)) return false;
        if (u.Scheme != Uri.UriSchemeHttps) return false;
        if (!string.IsNullOrEmpty(u.UserInfo)) return false;
        if (u.Query.Length != 0 || u.Fragment.Length != 0) return false;
        if (u.AbsolutePath != LaluanEnjin) return false;
        var origin = u.GetLeftPart(UriPartial.Authority);
        if (!originDibenarkan.Any(o => string.Equals((o ?? "").TrimEnd('/'), origin, StringComparison.OrdinalIgnoreCase))) return false;
        // P45 · C42 · Port bukan lalai ditolak, kecuali tepat https://localhost:8787 dan hanya dalam binaan
        // ujian setempat (HADIR_LOCAL_TEST). Binaan biasa menolak pengecualian ini walaupun senarai diberi.
        if (!u.IsDefaultPort)
        {
#if HADIR_LOCAL_TEST
            if (!string.Equals(origin, "https://localhost:8787", StringComparison.OrdinalIgnoreCase)) return false;
#else
            return false;
#endif
        }
        return string.Equals(nilai, origin + LaluanEnjin, StringComparison.Ordinal);
    }
}
