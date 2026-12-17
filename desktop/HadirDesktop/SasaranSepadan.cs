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

    /// <summary>Origin SePadan yang dibenam dalam binaan ini (ujian staging).</summary>
    public static readonly string[] OriginDibenarkan =
    {
        "https://sepadan-staging.sekolah-3458-cm1.workers.dev",
    };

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
        if (!string.IsNullOrEmpty(u.UserInfo) || !u.IsDefaultPort) return false;
        if (u.Query.Length != 0 || u.Fragment.Length != 0) return false;
        if (u.AbsolutePath != LaluanEnjin) return false;
        var origin = u.GetLeftPart(UriPartial.Authority);
        if (!originDibenarkan.Any(o => string.Equals((o ?? "").TrimEnd('/'), origin, StringComparison.OrdinalIgnoreCase))) return false;
        return string.Equals(nilai, origin + LaluanEnjin, StringComparison.Ordinal);
    }
}
