using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using HadirDesktop.Sepadan;
using Xunit;

namespace HadirDesktop.Tests;

public sealed class SepadanMasukKemasTests : IDisposable
{
    private readonly string _f = Path.Combine(Path.GetTempPath(), "sepadan-mk-" + Guid.NewGuid().ToString("N"));
    public SepadanMasukKemasTests() => Directory.CreateDirectory(_f);
    public void Dispose() => Directory.Delete(_f, true);

    private sealed class Akaun : IKredensialIdMeStore
    {
        public KredensialIdMe? K = new() { Pengguna = "REKAAN", KataLaluan = "RAHSIA-REKAAN", KunciKeselamatan = "BUNGA RAYA" };
        public void Simpan(string a, string b, string c) => throw new NotSupportedException();
        public KredensialIdMe? Baca() => K;
        public bool Ada() => K is not null;
        public void Padam() => K = null;
        public KredensialStatus Status() => new() { Ada = Ada() };
    }
    private sealed class Tetapan(bool auto) : IIdMeLoginSettingsStore
    {
        public IdMeLoginTetapan Baca() => new() { LoginAuto = auto };
        public void Simpan(IdMeLoginTetapan t) => throw new NotSupportedException();
    }
    private readonly List<string> _catat = [];
    private sealed class Jam : TimeProvider
    {
        public TimeSpan Lalu;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Lalu.Ticks;
    }
    private LogMasukMoeis Buat(PalsuIdMeLoginDom dom, bool auto = true, TimeProvider? masa = null) =>
        new(new Akaun(), new Tetapan(auto), new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json")), dom, MarshalUiTerus.Contoh, (_, t) => _catat.Add(t), masa);

    [Fact]
    public async Task LogMasuk_HanyaApabilaDihidupkan_DanTidakMencatatRahsia()
    {
        var mati = new PalsuIdMeLoginDom();
        Assert.False(await Buat(mati, false).CubaAsync());
        Assert.Equal(0, mati.IsiPenggunaDipanggil);
        var dom = new PalsuIdMeLoginDom();
        Assert.True(await Buat(dom).CubaAsync());
        Assert.Equal(1, dom.IsiPenggunaDipanggil);
        Assert.DoesNotContain(_catat, t => t.Contains("REKAAN"));
    }

    [Fact]
    public async Task LogMasuk_BerhentiPadaCaptcha_SehinggaDibenarkan()
    {
        var dom = new PalsuIdMeLoginDom { CaptchaAwal = new(true) };
        var m = Buat(dom);
        Assert.False(await m.CubaAsync());
        Assert.True(m.PerluManusia);
        var n = dom.NavigasiDipanggil;
        Assert.False(await m.CubaAsync());
        Assert.Equal(n, dom.NavigasiDipanggil);
        dom.CaptchaAwal = new(false);
        m.Benarkan();
        Assert.True(await m.CubaAsync());
    }

    [Fact]
    public async Task LogMasuk_BerhentiSelepasDuaPenolakan_WalaupunDibukaSemula()
    {
        var dom = new PalsuIdMeLoginDom { Sesi = new("kredensial-ditolak", "idme.moe.gov.my", "") };
        for (var i = 0; i < 5; i++) { var m = Buat(dom); await m.CubaAsync(); }
        Assert.Equal(LogMasukMoeis.HadPenolakan, dom.IsiPenggunaDipanggil);
    }

    [Fact]
    public async Task LogMasuk_GagalSementara_MenungguSela_BukanSetiapPusingan()
    {
        var dom = new PalsuIdMeLoginDom { Lanjut = new(false, "belum-sedia") };
        var jam = new Jam();
        var m = Buat(dom, masa: jam);
        Assert.False(await m.CubaAsync());
        Assert.True(m.AkanCuba);
        foreach (var s in LogMasukMoeis.Selang)
        {
            var n = dom.NavigasiDipanggil;
            jam.Lalu += s - TimeSpan.FromSeconds(1);
            Assert.False(await m.CubaAsync());
            Assert.Equal(n, dom.NavigasiDipanggil);
            jam.Lalu += TimeSpan.FromSeconds(1);
            Assert.False(await m.CubaAsync());
            Assert.True(dom.NavigasiDipanggil > n);
        }
        dom.Lanjut = new(true);
        Assert.False(await m.CubaAsync());
        m.Segera(); // PC bangun daripada tidur
        Assert.True(await m.CubaAsync());
    }

    // ---------- kemas kini ----------

    private sealed class Pelayan(string manifest, byte[] exe) : HttpMessageHandler
    {
        public readonly List<string> Alamat = [];
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            Alamat.Add(r.RequestUri!.ToString());
            HttpContent c = r.RequestUri.AbsolutePath == KemasKiniSepadan.Laluan ? new StringContent(manifest) : new ByteArrayContent(exe);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = c, RequestMessage = r });
        }
    }
    private static string Manifest(byte[] exe, string versi = "9.0.0", string hos = "github.com") =>
        $"{{\"versi\":\"{versi}\",\"url\":\"https://{hos}/sepadan/hadir/x.exe\",\"sha256\":\"{Convert.ToHexString(SHA256.HashData(exe))}\",\"saizBait\":{exe.Length}}}";

    [Fact]
    public async Task KemasKini_DariPortal_DisahkanDanAutomatikSekaliSahaja()
    {
        var exe = Encoding.ASCII.GetBytes("exe rekaan");
        var p = new Pelayan(Manifest(exe), exe);
        var stor = new StorSepadan(_f);
        var k = new KemasKiniSepadan(new HttpClient(p), stor, _f, "2.1.0");
        var (t, _) = await k.SemakAsync(null);
        await k.SemakAsync(SasaranSepadan.Origin[1] + SasaranSepadan.LaluanEnjin);
        await k.SemakAsync("https://jahat.example/api/v1/hadir-enjin");
        Assert.Equal(["https://sepadan.cc" + KemasKiniSepadan.Laluan, SasaranSepadan.Origin[1] + KemasKiniSepadan.Laluan, "https://sepadan.cc" + KemasKiniSepadan.Laluan], p.Alamat);
        Assert.True(k.BolehAutomatik(t!));
        Assert.Equal(exe, File.ReadAllBytes(await k.SediakanAsync(t!)));
        File.WriteAllText(Path.Combine(_f, "update.ps1"), "lama");
        k.SediakanSkrip();
        Assert.Contains("Exe baharu tidak dapat dijalankan", File.ReadAllText(Path.Combine(_f, "update.ps1")));
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, File.ReadAllBytes(Path.Combine(_f, "hentikan-hadir.ps1"))[..3]);
        k.Tanda(t!, dulang: true);
        Assert.False(k.BolehAutomatik(t!));
        Assert.True(stor.BacaTetapan().MulaDulang);
        stor.SimpanTetapan(stor.BacaTetapan() with { KemasKiniDicuba = "", KemasKiniAuto = false });
        Assert.False(k.BolehAutomatik(t!));
    }

    [Fact]
    public async Task KemasKini_MenolakFailDiubah_HosLain_DanVersiLama()
    {
        var exe = Encoding.ASCII.GetBytes("exe rekaan");
        KemasKiniSepadan K(string m, byte[] b) => new(new HttpClient(new Pelayan(m, b)), new StorSepadan(_f), _f, "2.1.0");
        var ubah = K(Manifest(exe), Encoding.ASCII.GetBytes("exe jahat!"));
        var (t, _) = await ubah.SemakAsync(null);
        await Assert.ThrowsAnyAsync<Exception>(() => ubah.SediakanAsync(t!));
        Assert.Null((await K(Manifest(exe, hos: "jahat.example"), exe).SemakAsync(null)).Tawaran);
        Assert.Null((await K(Manifest(exe, "2.1.0"), exe).SemakAsync(null)).Tawaran);
        Assert.Null((await K(Manifest(exe, "1.0.25"), exe).SemakAsync(null)).Tawaran);
    }
}
