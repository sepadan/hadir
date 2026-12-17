using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HadirDesktop;
using Xunit;

namespace HadirDesktop.Tests;

/// <summary>
/// P45 · 2A.5c · Sokongan HS1 SePadan dalam HADIR Desktop: kod, kepercayaan
/// origin, gantian PC, rujukan tuntutan dan putus sambungan. Semua data rekaan;
/// tiada rangkaian, tiada MOEIS, tiada peranti Windows sebenar.
/// </summary>
public class SePadanSambunganTests
{
    private const string Origin = "https://sepadan-staging.sekolah-3458-cm1.workers.dev";
    private const string Url = Origin + "/api/v1/hadir-enjin";
    private const string UrlGas = "https://script.google.com/macros/s/SYNTHETIC_DEPLOYMENT/exec";
    private const string Rahsia = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
    private const string Tuntutan = "0123456789abcdef0123456789abcdef";

    private static string Kod(string jenis, string url, string? rahsia = null)
    {
        var json = JsonSerializer.Serialize(new[] { url, rahsia ?? Rahsia });
        return jenis + "." + Convert.ToBase64String(Encoding.UTF8.GetBytes(json)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
    private static string Hs1(string url = Url, string? rahsia = null) => Kod("HS1", url, rahsia);

    private sealed class FakeHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct) => send(r);
    }
    private static HttpResponseMessage Ok(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };

    [Fact]
    public void Hs1_Decodes_SePadan_Endpoint_AndHidesCode()
    {
        var kod = KodSambungan.Baca(Hs1());
        Assert.Equal(Url, kod.ApiUrl);
        Assert.Equal(JenisKodSambungan.SePadan, kod.Jenis);
        Assert.DoesNotContain(Rahsia, kod.ToString());
        // Ruang putih tampalan diabaikan.
        Assert.Equal(Url, KodSambungan.Baca("  " + Hs1() + "\n").ApiUrl);
    }

    [Theory]
    [InlineData("https://evil.test/api/v1/hadir-enjin")]
    [InlineData("http://sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-enjin")]
    [InlineData("https://sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-enjin?x=1")]
    [InlineData("https://sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-enjin#x")]
    [InlineData("https://sepadan-staging.sekolah-3458-cm1.workers.dev:443/api/v1/hadir-enjin")]
    [InlineData("https://sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-enjin/")]
    [InlineData("https://sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-lain")]
    [InlineData("https://u@sepadan-staging.sekolah-3458-cm1.workers.dev/api/v1/hadir-enjin")]
    [InlineData("https://script.google.com/macros/s/SYNTHETIC_DEPLOYMENT/exec")]
    public void Hs1_RejectsUntrustedOrMalformedEndpoint(string url)
        => Assert.Throws<InvalidOperationException>(() => KodSambungan.Baca(Hs1(url)));

    [Fact]
    public void Hc1_StillRejectsSePadanEndpoint_AndHs1RejectsBadSecret()
    {
        Assert.Throws<InvalidOperationException>(() => KodSambungan.Baca(Kod("HC1", Url)));
        Assert.Throws<InvalidOperationException>(() => KodSambungan.Baca(Hs1(Url, new string('Z', 64))));
        var hc1 = KodSambungan.Baca(Kod("HC1", UrlGas));
        Assert.Equal(JenisKodSambungan.AppsScript, hc1.Jenis);
    }

    [Fact]
    public void Trust_AcceptsEmbeddedSePadanOrigin_AndRejectsOthers()
    {
        Assert.True(SambunganDesktopClient.SasaranDipercayai(Url, null, Array.Empty<string>()));
        Assert.False(SambunganDesktopClient.SasaranDipercayai("https://evil.test/api/v1/hadir-enjin", null, Array.Empty<string>()));
        Assert.False(SambunganDesktopClient.SasaranDipercayai(Url + "?x=1", null, Array.Empty<string>()));
    }

    private static string NewDir() { var d = Path.Combine(Path.GetTempPath(), "hadir-sepadan-test-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); return d; }

    [Fact]
    public async Task Hs1_Pairing_NewPc_SendsReplaceFalse_AndPersistsDpapiToken()
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            var id = new string('b', 32); var token = "HD1." + id + "." + new string('c', 64);
            string? body = null;
            using var http = new HttpClient(new FakeHandler(async r =>
            {
                Assert.Equal(Url, r.RequestUri!.AbsoluteUri);
                body = await r.Content!.ReadAsStringAsync();
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { idPeranti = id, tokenPeranti = token } }));
            }));
            var client = new SambunganDesktopClient(http, new[] { Url }, (_, _) => Task.FromResult(false));
            var got = await client.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan());
            Assert.Equal(id, got);
            Assert.Equal(token, store.Baca()!.RahsiaEnjin);
            Assert.Equal(Url, store.Baca()!.ApiUrl);
            using var doc = JsonDocument.Parse(body!);
            Assert.Equal("moeisSambungTukar", doc.RootElement.GetProperty("kaedah").GetString());
            var args = doc.RootElement.GetProperty("argumen");
            Assert.Equal(3, args.GetArrayLength());
            Assert.Equal(JsonValueKind.False, args[1].ValueKind);
            Assert.Equal(JsonValueKind.Null, args[2].ValueKind);
            Assert.DoesNotContain(token, File.ReadAllText(Path.Combine(dir, "tetapan.json")));
            Assert.False(File.ReadAllBytes(Path.Combine(dir, "rahsia.dat")).AsSpan().IndexOf(Encoding.UTF8.GetBytes(token)) >= 0);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public async Task Hs1_Pairing_ExistingSameEndpoint_SendsReplaceWithOldId()
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            var oldId = new string('d', 32); var oldToken = "HD1." + oldId + "." + new string('e', 64);
            store.Simpan(Url, oldToken);
            var newId = new string('f', 32); var newToken = "HD1." + newId + "." + new string('1', 64);
            string? body = null;
            using var http = new HttpClient(new FakeHandler(async r =>
            {
                body = await r.Content!.ReadAsStringAsync();
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { idPeranti = newId, tokenPeranti = newToken } }));
            }));
            var client = new SambunganDesktopClient(http, new[] { Url }, (_, _) => Task.FromResult(false));
            var got = await client.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan());
            Assert.Equal(newId, got);
            Assert.Equal(newToken, store.Baca()!.RahsiaEnjin);
            using var doc = JsonDocument.Parse(body!);
            var args = doc.RootElement.GetProperty("argumen");
            Assert.Equal(JsonValueKind.True, args[1].ValueKind);
            Assert.Equal(oldId, args[2].GetString());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public async Task Hs1_Pairing_ExistingAppsScriptConfig_IsNewSePadanRegistration_NotReplacement()
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            store.Simpan(UrlGas, "synthetic-legacy");
            var id = new string('2', 32); var token = "HD1." + id + "." + new string('3', 64);
            string? body = null;
            using var http = new HttpClient(new FakeHandler(async r =>
            {
                body = await r.Content!.ReadAsStringAsync();
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { idPeranti = id, tokenPeranti = token } }));
            }));
            var client = new SambunganDesktopClient(http, new[] { UrlGas }, (_, _) => Task.FromResult(false));
            var got = await client.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan());
            Assert.Equal(id, got);
            using var doc = JsonDocument.Parse(body!);
            var args = doc.RootElement.GetProperty("argumen");
            Assert.Equal(JsonValueKind.False, args[1].ValueKind);
            Assert.Equal(JsonValueKind.Null, args[2].ValueKind);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Theory]
    [InlineData("[SAMBUNG_GANTI] Penggantian peranti tidak dibenarkan oleh kod ini.", "Kod Ganti PC tidak sepadan")]
    [InlineData("[SAMBUNG_TIDAK_SAH] Kod sambungan tidak sah, telah digunakan atau luput.", "tidak sah, telah digunakan atau luput")]
    public async Task Hs1_PairingRejection_MapsToFriendlyMessage_AndKeepsStore(string ralat, string expected)
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            using var http = new HttpClient(new FakeHandler(_ => Task.FromResult(
                Ok(JsonSerializer.Serialize(new { ok = false, ralat })))));
            var client = new SambunganDesktopClient(http, new[] { Url }, (_, _) => Task.FromResult(false));
            var e = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                client.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan()));
            Assert.Contains(expected, e.Message);
            Assert.Null(store.Baca());
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void BacaKlaim_ReadsValidTuntutan_AndRejectsMalformed()
    {
        var ok = HadirBackendClient.BacaKlaim(JsonSerializer.Serialize(new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
            kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true, tuntutan = Tuntutan }));
        Assert.NotNull(ok); Assert.Equal(Tuntutan, ok!.Tuntutan);
        // Backend legasi tanpa tuntutan masih diterima.
        var legacy = HadirBackendClient.BacaKlaim(JsonSerializer.Serialize(new { id = "job-1", kelas = "2 BIJAK", murid = Array.Empty<object>() }));
        Assert.Null(legacy!.Tuntutan);
        Assert.Throws<HadirBackendException>(() => HadirBackendClient.BacaKlaim(JsonSerializer.Serialize(new { id = "job-1", tuntutan = "bukan-hex" })));
    }

    [Fact]
    public async Task SePadanClient_LepasAndSelesai_SendTuntutanInContractOrder()
    {
        var token = "HD1." + new string('4', 32) + "." + new string('5', 64);
        var pcId = new string('4', 32);
        var bodies = new List<string>();
        using var http = new HttpClient(new FakeHandler(async r =>
        {
            var body = await r.Content!.ReadAsStringAsync();
            bodies.Add(body);
            if (body.Contains("\"moeisJobKlaim\""))
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
                    kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true, tuntutan = Tuntutan } }));
            return Ok("{\"ok\":true,\"hasil\":null}");
        }));
        var client = new HadirBackendClient(http, Url, token);
        var klaim = await client.KlaimAsync("job-1", pcId, ModKlaim.Biasa);
        Assert.Equal(Tuntutan, klaim!.Tuntutan);
        await client.LepasAsync("job-1", pcId, klaim.Tuntutan);
        await client.SelesaiAsync("job-1", "berjaya", "Disahkan", 30, pcId, klaim.Tuntutan);

        using var lepas = JsonDocument.Parse(bodies[1]);
        var la = lepas.RootElement.GetProperty("argumen");
        Assert.Equal(4, la.GetArrayLength());
        Assert.Equal("job-1", la[0].GetString()); Assert.Equal(pcId, la[1].GetString());
        Assert.Equal(Tuntutan, la[2].GetString()); Assert.Equal(token, la[3].GetString());

        using var selesai = JsonDocument.Parse(bodies[2]);
        var sa = selesai.RootElement.GetProperty("argumen");
        Assert.Equal(7, sa.GetArrayLength());
        Assert.Equal("job-1", sa[0].GetString()); Assert.Equal("berjaya", sa[1].GetString());
        Assert.Equal(pcId, sa[4].GetString()); Assert.Equal(Tuntutan, sa[5].GetString()); Assert.Equal(token, sa[6].GetString());
    }

    [Fact]
    public async Task SePadanClient_MissingTuntutan_FailsClosedWithoutHttp()
    {
        var token = "HD1." + new string('6', 32) + "." + new string('7', 64);
        int calls = 0;
        using var http = new HttpClient(new FakeHandler(_ => { calls++; return Task.FromResult(Ok("{\"ok\":true,\"hasil\":null}")); }));
        var client = new HadirBackendClient(http, Url, token);
        await Assert.ThrowsAsync<HadirBackendException>(() => client.LepasAsync("job-1", "pc-1"));
        await Assert.ThrowsAsync<HadirBackendException>(() => client.SelesaiAsync("job-1", "berjaya", "OK", 30, "pc-1", "bukan-hex"));
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task LegacyAppsScriptClient_StillSendsOldArgumentShapes()
    {
        var token = "HD1." + new string('8', 32) + "." + new string('9', 64);
        var bodies = new List<string>();
        using var http = new HttpClient(new FakeHandler(async r =>
        {
            bodies.Add(await r.Content!.ReadAsStringAsync());
            return Ok("{\"ok\":true,\"hasil\":null}");
        }));
        var client = new HadirBackendClient(http, UrlGas, token);
        await client.LepasAsync("job-1", "pc-1");
        await client.SelesaiAsync("job-1", "berjaya", "OK", 30, "pc-1");
        using var lepas = JsonDocument.Parse(bodies[0]);
        Assert.Equal(3, lepas.RootElement.GetProperty("argumen").GetArrayLength());
        using var selesai = JsonDocument.Parse(bodies[1]);
        Assert.Equal(6, selesai.RootElement.GetProperty("argumen").GetArrayLength());
    }

    [Fact]
    public void Disconnect_ClearsBackendSecrets_PreservesOtherSettings_AndAllowsRePair()
    {
        var dir = NewDir();
        try
        {
            var token = "HD1." + new string('a', 32) + "." + new string('b', 64);
            File.WriteAllText(Path.Combine(dir, "tetapan.json"), JsonSerializer.Serialize(new { apiUrl = Url, lain = true }));
            File.WriteAllBytes(Path.Combine(dir, "rahsia.dat"), ProtectedData.Protect(
                Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { rahsiaEnjin = token, klien = new[] { new { id = "pasangan" } } })),
                null, DataProtectionScope.CurrentUser));
            File.WriteAllText(Path.Combine(dir, "kredensial.dat"), "synthetic-idme-untouched");
            var store = new DpapiRahsiaEnjinStore(dir);
            Assert.NotNull(store.Baca()); Assert.True(store.Status().Sedia);

            store.PutuskanSambungan();

            Assert.Null(store.Baca());
            Assert.False(store.Status().Sedia);
            Assert.Null(store.BacaApiUrlUntukPaparan());
            using (var d = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "tetapan.json"))))
            {
                Assert.False(d.RootElement.TryGetProperty("apiUrl", out _));
                Assert.True(d.RootElement.GetProperty("lain").GetBoolean());
            }
            var polos = Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Path.Combine(dir, "rahsia.dat")), null, DataProtectionScope.CurrentUser));
            using (var d = JsonDocument.Parse(polos))
            {
                Assert.False(d.RootElement.TryGetProperty("rahsiaEnjin", out _));
                Assert.Equal("pasangan", d.RootElement.GetProperty("klien")[0].GetProperty("id").GetString());
            }
            Assert.Equal("synthetic-idme-untouched", File.ReadAllText(Path.Combine(dir, "kredensial.dat")));

            // Selepas putus, sambungan baharu boleh disimpan semula (fail lain dikekalkan).
            store.Simpan(Url, token);
            Assert.Equal(token, store.Baca()!.RahsiaEnjin);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Theory]
    [InlineData("{\"id\":\"job-1\",\"kelas\":\"2 BIJAK\",\"murid\":[]}")]
    [InlineData("{\"id\":\"job-1\",\"kelas\":\"2 BIJAK\",\"murid\":[],\"tuntutan\":null}")]
    [InlineData("{\"id\":\"job-1\",\"kelas\":\"2 BIJAK\",\"murid\":[],\"tuntutan\":\"\"}")]
    public async Task C41_SePadanClaim_WithoutValidTuntutan_RejectedBeforePortal(string hasilJson)
    {
        var token = "HD1." + new string('a', 32) + "." + new string('b', 64);
        int calls = 0;
        using var http = new HttpClient(new FakeHandler(async r =>
        {
            calls++;
            return Ok(JsonSerializer.Serialize(new { ok = true, hasil = JsonDocument.Parse(hasilJson).RootElement.Clone() }));
        }));
        var client = new HadirBackendClient(http, Url, token);
        var e = await Assert.ThrowsAsync<HadirBackendException>(() => client.KlaimAsync("job-1", new string('a', 32), ModKlaim.Biasa));
        Assert.Contains("tuntutan", e.Message);
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task C41_CycleWithMissingTuntutan_MakesZeroPortalCalls()
    {
        var token = "HD1." + new string('a', 32) + "." + new string('b', 64);
        var pcId = new string('a', 32);
        var handler = new FakeHandler(async r =>
        {
            var body = await r.Content!.ReadAsStringAsync();
            if (body.Contains("\"moeisJobSenarai\""))
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new[] { new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
                    status = "menunggu", mesej = "", kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true } } }));
            if (body.Contains("\"moeisJobKlaim\""))
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
                    kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true } }));
            return Ok("{\"ok\":true,\"hasil\":null}");
        });
        using var http = new HttpClient(handler);
        var client = new HadirBackendClient(http, Url, token);
        var portal = new PortalPalsu();
        var aliran = new AliranPenghantaranMoeis(new BackendKerjaPenuhSource(client), portal,
            dihidupkan: () => true, jam: () => new DateTime(2026, 12, 17, 10, 0, 0), backend: client, pemilik: () => pcId);
        var hasil = await aliran.JalankanAsync();
        Assert.Equal(0, portal.Calls);
        Assert.Equal(0, hasil.BilDicuba);
    }

    [Fact]
    public async Task C41_LegacyAppsScriptClaim_WithoutTuntutan_StillAccepted()
    {
        var token = "HD1." + new string('c', 32) + "." + new string('d', 64);
        using var http = new HttpClient(new FakeHandler(_ => Task.FromResult(
            Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { id = "job-1", kelas = "2 BIJAK", kelasMoeisId = "", murid = Array.Empty<object>() } })))));
        var client = new HadirBackendClient(http, UrlGas, token);
        var claim = await client.KlaimAsync("job-1", new string('c', 32), ModKlaim.Biasa);
        Assert.NotNull(claim); Assert.Null(claim!.Tuntutan);
    }

    [Fact]
    public async Task C41_SePadanClaim_NullMeansNoWork_StillAccepted()
    {
        var token = "HD1." + new string('e', 32) + "." + new string('f', 64);
        using var http = new HttpClient(new FakeHandler(_ => Task.FromResult(Ok("{\"ok\":true,\"hasil\":null}"))));
        var client = new HadirBackendClient(http, Url, token);
        Assert.Null(await client.KlaimAsync("job-1", new string('e', 32), ModKlaim.Biasa));
    }

    [Fact]
    public async Task C42_AfterDisconnectOrLostStore_NextPairingRegistersAsNewPc()
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            var oldToken = "HD1." + new string('1', 32) + "." + new string('2', 64);
            store.Simpan(Url, oldToken);
            store.PutuskanSambungan();
            Assert.Null(store.Baca());
            var id = new string('3', 32); var token = "HD1." + id + "." + new string('4', 64);
            string? body = null;
            using var http = new HttpClient(new FakeHandler(async r =>
            {
                body = await r.Content!.ReadAsStringAsync();
                return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { idPeranti = id, tokenPeranti = token } }));
            }));
            var client = new SambunganDesktopClient(http, new[] { Url }, (_, _) => Task.FromResult(false));
            Assert.Equal(id, await client.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan()));
            using var doc = JsonDocument.Parse(body!);
            var args = doc.RootElement.GetProperty("argumen");
            Assert.Equal(JsonValueKind.False, args[1].ValueKind);
            Assert.Equal(JsonValueKind.Null, args[2].ValueKind);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void C42_LocalHttpsTestOrigin_OnlyInLocalTestBuild()
    {
        const string local = "https://localhost:8787/api/v1/hadir-enjin";
        // Staging sentiasa diterima oleh binaan biasa dan binaan ujian.
        Assert.True(SasaranSepadan.SahkanEndpoint(Url));
#if HADIR_LOCAL_TEST
        Assert.True(SasaranSepadan.SahkanEndpoint(local));
        Assert.True(SasaranSepadan.SahkanEndpoint(local, new[] { "https://localhost:8787" }));
        Assert.True(SambunganDesktopClient.SasaranDipercayai(local, null, Array.Empty<string>()));
#else
        Assert.False(SasaranSepadan.SahkanEndpoint(local));
        // Walaupun senarai diberi secara eksplisit, binaan biasa tetap menolak port 8787.
        Assert.False(SasaranSepadan.SahkanEndpoint(local, new[] { "https://localhost:8787" }));
        Assert.Throws<InvalidOperationException>(() => KodSambungan.Baca(Kod("HS1", local)));
#endif
    }

    [Fact]
    public void C42_PortException_IsLimitedToExactLocalTestOrigin()
    {
        // Pengecualian port tidak boleh membuka hos, port, skema atau laluan lain.
        string[] allowLocal = { "https://localhost:8787" };
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8788/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("http://localhost:8787/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8787/lain", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8787/api/v1/hadir-enjin?x=1", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://user@localhost:8787/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8787.evil.example/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://127.0.0.1:8787/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8787/api/v1/hadir-enjin/", allowLocal));
#if HADIR_LOCAL_TEST
        Assert.True(SasaranSepadan.SahkanEndpoint("https://localhost:8787/api/v1/hadir-enjin", allowLocal));
        Assert.False(SasaranSepadan.SahkanEndpoint("https://192.168.1.10:8787/api/v1/hadir-enjin", allowLocal));
#else
        Assert.False(SasaranSepadan.SahkanEndpoint("https://localhost:8787/api/v1/hadir-enjin", allowLocal));
#endif
    }

    [Fact]
    public async Task C42_EndToEnd_PairListClaimReport_WithMockMoeis()
    {
        var dir = NewDir();
        try
        {
            var store = new DpapiRahsiaEnjinStore(dir);
            var id = new string('5', 32); var token = "HD1." + id + "." + new string('6', 64);
            string? selesaiBody = null;
            using var http = new HttpClient(new FakeHandler(async r =>
            {
                var body = await r.Content!.ReadAsStringAsync();
                if (body.Contains("\"moeisSambungTukar\""))
                    return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { idPeranti = id, tokenPeranti = token } }));
                if (body.Contains("\"moeisJobSenarai\""))
                    return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new[] { new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
                        status = "menunggu", mesej = "", kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true } } }));
                if (body.Contains("\"moeisJobKlaim\""))
                    return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { id = "job-1", kelas = "2 BIJAK", tarikhIso = "2026-12-17",
                        kelasMoeisId = "", murid = Array.Empty<object>(), semuaHadir = true, tuntutan = Tuntutan } }));
                if (body.Contains("\"moeisJobSelesai\""))
                {
                    selesaiBody = body;
                    return Ok(JsonSerializer.Serialize(new { ok = true, hasil = new { id = "job-1", status = "berjaya", dibinaSemula = false } }));
                }
                return Ok("{\"ok\":true,\"hasil\":null}");
            }));
            var pairClient = new SambunganDesktopClient(http, new[] { Url }, (_, _) => Task.FromResult(false));
            var pid = await pairClient.SambungAsync(Hs1(), store, sahkanPenggantian: true, capDiluluskan: store.CapSimpanan());
            var cfg = store.Baca()!;
            var client = new HadirBackendClient(http, cfg.ApiUrl, cfg.RahsiaEnjin);
            var list = await client.SenaraiAsync();
            Assert.Single(list);
            var claim = await client.KlaimAsync("job-1", pid, ModKlaim.Biasa);
            Assert.Equal(Tuntutan, claim!.Tuntutan);
            await client.SelesaiAsync("job-1", "berjaya", "MOEIS rekaan disahkan", 30, pid, claim.Tuntutan);
            Assert.NotNull(selesaiBody);
            using var doc = JsonDocument.Parse(selesaiBody!);
            var args = doc.RootElement.GetProperty("argumen");
            Assert.Equal(7, args.GetArrayLength());
            Assert.Equal(Tuntutan, args[5].GetString());
            Assert.Equal(pid, args[4].GetString());
            Assert.Equal(token, args[6].GetString());
        }
        finally { Directory.Delete(dir, true); }
    }

    private sealed class PortalPalsu : IPenghantaranMoeis
    {
        public int Calls;
        public Task<HasilPenghantaran> HantarAsync(TugasanPenghantaran tugasan, CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(new HasilPenghantaran { Status = "disahkan", Berjaya = true, Kelas = tugasan.Kelas, TarikhIso = tugasan.TarikhIso });
        }
    }

    [Fact]
    public void SettingsDialog_OffersDisconnect_AndMentionsHs1()
    {
        var root = new DirectoryInfo(Environment.CurrentDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "apps-script", "HadirWeb.gs"))) root = root.Parent;
        Assert.NotNull(root);
        var text = File.ReadAllText(Path.Combine(root!.FullName, "desktop", "HadirDesktop", "EngineSettingsDialog.cs"));
        Assert.Contains("Putuskan sambungan PC ini", text);
        Assert.Contains("HS1", text);
        Assert.Contains("Ganti PC hanya untuk pemasangan yang masih mempunyai token", text);
        Assert.Contains("Jika PC hilang", text);
    }
}
