using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HadirDesktop.Sepadan;

// ---------- Kontrak 2 (platform: docs/2A5-DESKTOP-SEPADAN.md, 3 dan 3b) ----------

public sealed record StatusPeranti(string Sekolah, string KodSekolah, string Peranti, string Saluran, string Mod, bool Aktif,
    string DariTarikh, string HariIni, int Kelas, int Diisi);

public sealed record Tugasan(string Id, int Versi, string TarikhIso, string Kelas, string Status, string Mesej, string Dikemaskini);

public sealed record TandaMurid(string Nama, string Kategori, string Sebab, string Ruj)
{
    public override string ToString() => "TandaMurid (dirahsiakan)";
}

public sealed record Tuntutan(string Id, string TarikhIso, string Kelas, IReadOnlyList<TandaMurid> Murid, bool SemuaHadir,
    [property: JsonPropertyName("tuntutan")] string Ruj);

public sealed record BarisBacaan(string Nama, string Kategori, string Sebab);

/// <summary>Disahkan: lencana MOEIS "TELAH DISAHKAN". Pelayan meminta Simpan &amp; Sahkan jika tanda sudah sama tetapi belum disahkan.</summary>
public sealed record Bacaan(string Kelas, string TarikhIso, bool Lengkap, bool Disahkan, IReadOnlyList<BarisBacaan> Senarai);

public sealed record Tulisan(int Baris, string Kategori, string Sebab, string Ruj);

public sealed record Rancangan(bool Teruskan, string? Sebab, IReadOnlyList<Tulisan>? Tulis, IReadOnlyList<int>? Buang);

public interface IPelayanSepadan
{
    Task<StatusPeranti> StatusAsync(CancellationToken ct);
    Task<IReadOnlyList<Tugasan>> SenaraiAsync(CancellationToken ct);
    /// <param name="sahkanSahaja">Tuntut kelas "tersimpan" untuk disahkan; tiada tulisan dibenarkan.</param>
    Task<Tuntutan?> KlaimAsync(string id, bool sahkanSahaja, CancellationToken ct);
    Task<Rancangan> PerbaharuiAsync(string id, string tuntutan, Bacaan bacaan, CancellationToken ct);
    Task<string> BacaAsync(string id, int versi, Bacaan bacaan, CancellationToken ct);
    Task LepasAsync(string id, string tuntutan, string kod, CancellationToken ct);
    Task SelesaiAsync(LaporanTertangguh laporan, CancellationToken ct);
}

/// <summary>Internet, pelayan 5xx, tamat masa atau balasan rosak. Hasil di pelayan TIDAK diketahui.</summary>
public sealed class RalatTalian(string mesej, Exception? punca = null) : Exception(mesej, punca);

/// <summary>Pelayan menjawab dan menolak permintaan.</summary>
public sealed class RalatDitolak(string mesej) : Exception(mesej)
{
    public const string Akses = "Akses enjin MOEIS ditolak.";
    public bool AksesDitolak => Message == Akses;
}

public sealed class PelayanSepadan : IPelayanSepadan
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private const int HadBalasan = 2 * 1024 * 1024;
    private readonly HttpClient _http;
    private readonly Sambungan _s;

    public PelayanSepadan(HttpClient http, Sambungan s) { _http = http; _s = s; }

    /// <summary>Tiada kuki dan tiada pengalihan: token hanya dihantar ke alamat yang dibenam.</summary>
    public static HttpClient BuatHttp() =>
        new(new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5) }) { Timeout = TimeSpan.FromSeconds(30) };

    public Task<StatusPeranti> StatusAsync(CancellationToken ct) => Wajib<StatusPeranti>("moeisPerantiStatus", ct);
    public async Task<IReadOnlyList<Tugasan>> SenaraiAsync(CancellationToken ct) => await Wajib<Tugasan[]>("moeisJobSenarai", ct, "");
    public Task<Tuntutan?> KlaimAsync(string id, bool sahkanSahaja, CancellationToken ct) =>
        Panggil<Tuntutan>("moeisJobKlaim", ct, id, _s.IdPeranti, sahkanSahaja ? "verifikasi" : (object)false, 2);
    public Task<Rancangan> PerbaharuiAsync(string id, string tuntutan, Bacaan b, CancellationToken ct) =>
        Wajib<Rancangan>("moeisJobPerbaharui", ct, id, _s.IdPeranti, tuntutan, b);
    public async Task<string> BacaAsync(string id, int versi, Bacaan b, CancellationToken ct) =>
        (await Wajib<JsonElement>("moeisJobBaca", ct, id, _s.IdPeranti, versi, b)).GetProperty("keputusan").GetString() ?? "";
    public Task LepasAsync(string id, string tuntutan, string kod, CancellationToken ct) =>
        Panggil<object>("moeisJobLepas", ct, id, _s.IdPeranti, tuntutan, kod);
    public Task SelesaiAsync(LaporanTertangguh l, CancellationToken ct) =>
        Panggil<object>("moeisJobSelesai", ct, l.Id, l.Keputusan, l.Mesej, l.Bil is int n ? n : (object)"", _s.IdPeranti, l.Tuntutan, l.Ditulis);

    private async Task<T> Wajib<T>(string kaedah, CancellationToken ct, params object?[] argumen) =>
        await Panggil<T>(kaedah, ct, argumen) ?? throw new RalatTalian("Balasan portal kosong.");

    private Task<T?> Panggil<T>(string kaedah, CancellationToken ct, params object?[] argumen) =>
        HantarAsync<T>(_http, _s.Endpoint, kaedah, [.. argumen, _s.Token], ct);

    /// <summary>
    /// Tukar kod API sekali guna kepada token peranti, sahkan nama sekolah dan simpan dengan DPAPI.
    /// </summary>
    public static async Task<Sambungan> SambungAsync(HttpClient http, KodApi kod, StorSepadan stor, CancellationToken ct)
    {
        try { stor.UjiTulis(); }
        catch { throw new RalatSambungan("PC ini tidak dapat menyimpan sambungan dengan selamat. Kod belum digunakan. Semak ruang cakera dan akaun Windows."); }
        var lama = stor.BacaSambungan();
        var idLama = lama is { Demo: false } && lama.Endpoint == kod.Endpoint ? lama.IdPeranti : "";
        JsonElement h;
        try { h = await HantarAsync<JsonElement>(http, kod.Endpoint, "moeisSambungTukar", [kod.Kod, idLama.Length > 0, idLama], ct); }
        catch (RalatDitolak e) { throw new RalatSambungan(MesejSambungan(e.Message)); }
        catch (RalatTalian) { throw new RalatSambungan("Portal tidak dapat dihubungi. Semak internet dan cuba lagi. Jika kod ditolak selepas ini, jana kod baharu."); }
        string Teks(string n) => h.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString()! : "";
        var s = new Sambungan(kod.Endpoint, Teks("tokenPeranti"), Teks("sekolah"), Teks("kodSekolah"), Teks("peranti"), Teks("saluran"));
        if (s.IdPeranti.Length == 0 || s.IdPeranti != Teks("idPeranti") || s.Sekolah.Length == 0)
            throw new RalatSambungan("Portal tidak mengesahkan nama sekolah. Sambungan tidak disimpan. Batalkan peranti ini di portal dan jana kod baharu.");
        try { stor.SimpanSambungan(s); }
        catch { throw new RalatSambungan("Sambungan tidak dapat disimpan pada PC ini. Batalkan peranti ini di portal dan jana kod baharu."); }
        return s;
    }

    internal static string MesejSambungan(string ralat) =>
        ralat.StartsWith("[SAMBUNG_HAD]", StringComparison.Ordinal) ? "Terlalu banyak cubaan. Tunggu seminit, kemudian cuba lagi."
        : ralat.StartsWith("[SAMBUNG_PENUH]", StringComparison.Ordinal) ? "Bilangan peranti sudah penuh. Batalkan peranti yang tidak digunakan di portal."
        : ralat.StartsWith("[SAMBUNG_GANTI]", StringComparison.Ordinal) ? "PC ini sudah tersambung. Di portal, jana kod untuk menggantikan peranti ini, atau putuskan sambungan dahulu."
        : ralat.StartsWith("[SAMBUNG_", StringComparison.Ordinal) ? "Kod API tidak sah, sudah digunakan atau tamat tempoh 15 minit. Jana kod baharu di portal."
        : "Portal menolak sambungan. Pastikan mod enjin di portal sudah dihidupkan, kemudian jana kod baharu.";

    private static async Task<T?> HantarAsync<T>(HttpClient http, string endpoint, string kaedah, object?[] argumen, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, endpoint)
            { Content = new StringContent(JsonSerializer.Serialize(new { mode = "hadir", kaedah, argumen }, Json), Encoding.UTF8, "text/plain") };
            req.Headers.TryAddWithoutValidation("User-Agent", "HADIR-Desktop/" + VersiAplikasi.Versi);
            using var res = await http.SendAsync(req, HttpCompletionOption.ResponseContentRead, ct).ConfigureAwait(false);
            if ((int)res.StatusCode != 200) throw new RalatTalian("Portal membalas HTTP " + (int)res.StatusCode + ".");
            var bait = await res.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
            if (bait.Length > HadBalasan) throw new RalatTalian("Balasan portal terlalu besar.");
            using var doc = JsonDocument.Parse(bait);
            var r = doc.RootElement;
            if (r.GetProperty("ok").ValueKind != JsonValueKind.True) throw new RalatDitolak(r.GetProperty("ralat").GetString() ?? "");
            var h = r.GetProperty("hasil");
            return h.ValueKind == JsonValueKind.Null ? default : h.Clone().Deserialize<T>(Json);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception e) when (e is not (RalatTalian or RalatDitolak))
        {
            // Jenis sahaja: mesej asal boleh mengandungi alamat atau kandungan.
            throw new RalatTalian("Portal tidak dapat dihubungi (" + e.GetType().Name + ").", e);
        }
    }
}
