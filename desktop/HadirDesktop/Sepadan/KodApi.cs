using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace HadirDesktop.Sepadan;

/// <summary>
/// Alamat enjin SePadan yang dipercayai. Dibenam dalam binaan; pengguna tidak menaip URL dan kod dengan alamat lain ditolak.
/// </summary>
public static class SasaranSepadan
{
    public const string LaluanEnjin = "/api/v1/hadir-enjin";
    public const string Setempat = "https://localhost:8787";

    public const string Production = "https://sepadan.cc";

    public static readonly string[] Origin =
    {
        Production,
        "https://sepadan-staging.sekolah-3458-cm1.workers.dev",
#if HADIR_LOCAL_TEST
        Setempat,
#endif
    };

    /// <summary>Portal yang mengumumkan kemas kini kepada PC ini: portal tersambung, atau production jika belum tersambung.</summary>
    public static string Portal(string? endpoint) => Origin.FirstOrDefault(o => endpoint == o + LaluanEnjin) ?? Production;

    public static bool Sah(string? endpoint) => Origin.Any(o => string.Equals(endpoint, o + LaluanEnjin, StringComparison.Ordinal));
}

/// <summary>Kod API sekali guna: HS1.&lt;base64url([endpoint, rahsia64hex])&gt;. Kandungannya tidak pernah dipapar atau dilog.</summary>
public sealed class KodApi
{
    public string Endpoint { get; }
    internal string Kod { get; }
    private KodApi(string endpoint, string kod) { Endpoint = endpoint; Kod = kod; }
    public override string ToString() => "Kod API (dirahsiakan)";

    public static KodApi Baca(string? teks, Func<string?, bool>? sah = null)
    {
        const string tidakSah = "Kod API tidak sah. Salin kod penuh daripada portal SePadan, kemudian tampal semula.";
        var kod = Regex.Replace(teks is { Length: <= 8192 } ? teks : "", @"\s", "");
        if (kod.StartsWith("HC1.", StringComparison.Ordinal))
            throw new RalatSambungan("Kod ini untuk sistem HADIR lama. Jana kod API baharu di portal SePadan.");
        if (kod.Length > 2048 || !Regex.IsMatch(kod, @"\AHS1\.[A-Za-z0-9_-]+\z")) throw new RalatSambungan(tidakSah);
        string endpoint;
        try
        {
            var b = kod[4..];
            var bait = Convert.FromBase64String(b.Replace('-', '+').Replace('_', '/') + new string('=', (4 - b.Length % 4) % 4));
            using var doc = JsonDocument.Parse(new UTF8Encoding(false, true).GetString(bait));
            var a = doc.RootElement;
            if (a.ValueKind != JsonValueKind.Array || a.GetArrayLength() != 2 ||
                !Regex.IsMatch(a[1].GetString() ?? "", @"\A[a-f0-9]{64}\z")) throw new RalatSambungan(tidakSah);
            endpoint = a[0].GetString() ?? "";
        }
        catch (RalatSambungan) { throw; }
        catch { throw new RalatSambungan(tidakSah); }
        if (!(sah ?? SasaranSepadan.Sah)(endpoint))
            throw new RalatSambungan("Kod ini bukan daripada portal SePadan yang dibenarkan untuk aplikasi ini.");
        return new KodApi(endpoint, kod);
    }

    public static string? IdPeranti(string? token)
    {
        var m = Regex.Match(token ?? "", @"\AHD1\.([a-f0-9]{32})\.[a-f0-9]{64}\z");
        return m.Success ? m.Groups[1].Value : null;
    }
}

/// <summary>Ralat yang selamat dipaparkan kepada pengguna.</summary>
public sealed class RalatSambungan(string mesej) : Exception(mesej);
