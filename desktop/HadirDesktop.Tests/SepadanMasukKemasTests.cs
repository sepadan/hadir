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

    internal sealed class Akaun : IKredensialIdMeStore
    {
        public KredensialIdMe? K = new() { Pengguna = "REKAAN", KataLaluan = "RAHSIA-REKAAN", KunciKeselamatan = "BUNGA RAYA" };
        public void Simpan(string a, string b, string c) => K = new() { Pengguna = a, KataLaluan = b, KunciKeselamatan = c };
        public KredensialIdMe? Baca() => K;
        public bool Ada() => K is not null;
        public void Padam() => K = null;
        public KredensialStatus Status() => new() { Ada = Ada(), PenggunaSamar = Ada() ? "8***" : "" };
    }
    internal sealed class Tetapan(bool auto) : IIdMeLoginSettingsStore
    {
        public IdMeLoginTetapan T = new() { LoginAuto = auto, HantarAuto = true, WaktuAktifMula = "07:15" };
        /// <summary>Berjalan sekali selepas nilai dibaca, untuk meniru suis yang ditukar di antara bacaan dan penggunaannya.</summary>
        public Action? SelepasBaca;
        public IdMeLoginTetapan Baca() { var t = T with { }; var a = SelepasBaca; SelepasBaca = null; a?.Invoke(); return t; }
        public void Simpan(IdMeLoginTetapan t) => T = t;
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
    public async Task LogMasuk_Dimatikan_BerhentiSertaMerta_TetapanLainDanAkaunKekal()
    {
        var (akaun, tetapan, dom) = (new Akaun(), new Tetapan(true), new PalsuIdMeLoginDom());
        LogMasukMoeis Baru() => new(akaun, tetapan, new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json")), dom, MarshalUiTerus.Contoh, (_, t) => _catat.Add(t));
        var m = Baru();
        m.Hidupkan(false);
        Assert.False(m.AkanCuba);
        Assert.False(await m.CubaAsync());
        Assert.False(await Baru().CubaAsync()); // aplikasi dibuka semula
        Assert.Equal(0, dom.NavigasiDipanggil);
        Assert.True(akaun.Ada());
        Assert.Equal((true, "07:15"), (tetapan.T.HantarAuto, tetapan.T.WaktuAktifMula));
        m.Hidupkan(true);
        Assert.True(await m.CubaAsync());
        m.PadamAkaun();
        Assert.Equal((false, false), (akaun.Ada(), tetapan.T.LoginAuto));
    }

    /// <summary>Suis dimatikan semasa halaman idMe sedang diisi: kata laluan tidak ditaip dan ia tidak dikira gagal.</summary>
    [Fact]
    public async Task LogMasuk_DimatikanDiTengahCubaan_TidakMenaipKataLaluan()
    {
        var dom = new PalsuIdMeLoginDom();
        var ui = new UiTertahan();
        var tetapan = new Tetapan(true);
        var m = new LogMasukMoeis(new Akaun(), tetapan, new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json")), dom, ui, (_, t) => _catat.Add(t));
        var cuba = m.CubaAsync();
        Assert.True(m.Berjalan);
        m.Hidupkan(false);
        ui.Lepas.SetResult();
        Assert.False(await cuba);
        Assert.Equal((0, 0, 0), (dom.IsiPenggunaDipanggil, dom.IsiKataLaluanDipanggil, dom.HantarDipanggil));
        Assert.DoesNotContain(_catat, t => t.Contains("belum berjaya"));
        m.Hidupkan(true);
        Assert.True(await m.CubaAsync()); // tiada sela gagal yang tertinggal
    }
    private sealed class UiTertahan : IMarshalUi
    {
        public readonly TaskCompletionSource Lepas = new();
        public async Task<T> JalankanAsync<T>(Func<Task<T>> kerja) { await Lepas.Task; return await kerja(); }
    }

    /// <summary>Setiap titik berhenti dalam aliran: selepas IC, selepas frasa, dan sebelum Daftar Masuk.</summary>
    [Theory]
    [InlineData(0, 0, 0, 0, 0)] [InlineData(1, 1, 0, 0, 0)] [InlineData(2, 1, 1, 0, 0)] [InlineData(3, 1, 1, 1, 0)]
    public async Task AliranIdMe_Dibatalkan_TidakMeneruskanLangkahBerikut(int langkah, int ic, int kotak, int kata, int hantar)
    {
        var dom = new PalsuIdMeLoginDom();
        using var c = new CancellationTokenSource();
        dom.SelepasLangkah = n => { if (n == langkah) c.Cancel(); };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IdMeLoginFlow.JalankanAsync(dom, new Akaun().K, false, c.Token));
        Assert.Equal((ic, kotak, kata, hantar), (dom.IsiPenggunaDipanggil, dom.TandakanDipanggil, dom.IsiKataLaluanDipanggil, dom.HantarDipanggil));
    }

    /// <summary>Suis dimatikan ketika operasi halaman masih menunggu: operasi itu tamat, tetapi tiada langkah baharu bermula.</summary>
    [Theory]
    [InlineData("ic", 1, 0, 0, 0, 0)] [InlineData("lanjut", 1, 1, 0, 0, 0)] [InlineData("frasa", 1, 1, 0, 0, 0)]
    [InlineData("kotak", 1, 1, 1, 0, 0)] [InlineData("kata", 1, 1, 1, 1, 0)]
    public async Task LogMasuk_DimatikanSemasaOperasiTertunda_TiadaLangkahBaharu(string operasi, int ic, int lanjut, int kotak, int kata, int hantar)
    {
        var (dom, mula, lepas) = Tertunda(operasi);
        var m = new LogMasukMoeis(new Akaun(), new Tetapan(true), new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json")), dom, MarshalUiTerus.Contoh, (_, t) => _catat.Add(t));
        var cuba = m.CubaAsync();
        await mula.Task.WaitAsync(TimeSpan.FromSeconds(10));
        m.Hidupkan(false);
        lepas.SetResult();
        Assert.False(await cuba);
        Assert.Equal((ic, lanjut, kotak, kata, hantar), (dom.IsiPenggunaDipanggil, dom.LanjutDipanggil, dom.TandakanDipanggil, dom.IsiKataLaluanDipanggil, dom.HantarDipanggil));
        Assert.Equal(0, dom.SahkanSesiDipanggil);
        Assert.DoesNotContain(_catat, t => t.Contains("belum berjaya"));
    }
    private static (PalsuIdMeLoginDom, TaskCompletionSource, TaskCompletionSource) Tertunda(string operasi)
    {
        var (mula, lepas) = (new TaskCompletionSource(), new TaskCompletionSource());
        return (new PalsuIdMeLoginDom { Tertunda = o => { if (o != operasi) return Task.CompletedTask; mula.SetResult(); return lepas.Task; } }, mula, lepas);
    }

    /// <summary>Borang sudah dihantar: penolakan tetap dibaca dan dikira walaupun suis dimatikan.</summary>
    [Fact]
    public async Task LogMasuk_DimatikanSemasaMenghantar_PenolakanTetapDikira()
    {
        var (dom, mula, lepas) = Tertunda("hantar");
        dom.Sesi = new("kredensial-ditolak", "idme.moe.gov.my", "");
        var stor = new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json"));
        var m = new LogMasukMoeis(new Akaun(), new Tetapan(true), stor, dom, MarshalUiTerus.Contoh, (_, t) => _catat.Add(t));
        var cuba = m.CubaAsync();
        await mula.Task.WaitAsync(TimeSpan.FromSeconds(10));
        m.Hidupkan(false);
        lepas.SetResult();
        Assert.False(await cuba);
        Assert.Equal((1, 1), (dom.HantarDipanggil, dom.SahkanSesiDipanggil));
        Assert.Contains(_catat, t => t.Contains("menolak kata laluan"));
        Assert.True(File.Exists(Path.Combine(_f, "tolak.json")));
    }

    /// <summary>Suis dimatikan tepat selepas ia dibaca hidup, sebelum cubaan bermula.</summary>
    [Fact]
    public async Task LogMasuk_DimatikanSebaikDibacaHidup_TidakMembukaIdMe()
    {
        var (tetapan, dom) = (new Tetapan(true), new PalsuIdMeLoginDom());
        var m = new LogMasukMoeis(new Akaun(), tetapan, new PenolakanKredensialStateStore(Path.Combine(_f, "tolak.json")), dom, MarshalUiTerus.Contoh, (_, t) => _catat.Add(t));
        tetapan.SelepasBaca = () => m.Hidupkan(false);
        Assert.False(await m.CubaAsync());
        Assert.Equal(0, dom.NavigasiDipanggil);
    }

    [Fact]
    public async Task AliranIdMe_SudahDibatalkan_TidakMembukaIdMe()
    {
        var dom = new PalsuIdMeLoginDom();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => IdMeLoginFlow.JalankanAsync(dom, new Akaun().K, false, new CancellationToken(true)));
        Assert.Equal(0, dom.NavigasiDipanggil);
    }

    // ---------- borang akaun ----------

    private static Task Sta(Action a)
    {
        var s = new TaskCompletionSource();
        var t = new Thread(() => { try { a(); s.SetResult(); } catch (Exception e) { s.SetException(e); } });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        return s.Task;
    }

    [Theory] [InlineData(true, true)] [InlineData(false, false)]
    public Task BorangAkaun_TulisanTidakTerpotong_DanSimpanMengikutPeraturan(bool gelap, bool ada) => Sta(() =>
    {
        var (akaun, tetapan) = (new Akaun(), new Tetapan(false));
        if (!ada) akaun.K = null;
        using var d = new AkaunIdMeDialog(akaun, tetapan, gelap) { StartPosition = System.Windows.Forms.FormStartPosition.Manual, Location = new(-6000, 0) };
        d.Show();
        System.Windows.Forms.Application.DoEvents();
        static IEnumerable<System.Windows.Forms.Control> Semua(System.Windows.Forms.Control c) => c.Controls.Cast<System.Windows.Forms.Control>().SelectMany(x => Semua(x).Prepend(x));
        foreach (var c in Semua(d).Where(c => c is System.Windows.Forms.Label or System.Windows.Forms.ButtonBase))
        {
            var perlu = c.GetPreferredSize(new(c.Width, 0));
            Assert.True(c.Width >= perlu.Width && c.Height >= perlu.Height, c.Text + " terpotong: " + c.Size + " perlu " + perlu);
            Assert.True(d.ClientRectangle.Contains(d.RectangleToClient(c.Parent!.RectangleToScreen(c.Bounds))), c.Text + " di luar borang " + d.ClientSize);
        }
        var tinggi = d.ClientSize.Height;
        d.Mesej.Text = new string('x', 30) + " " + new string('y', 60) + " " + new string('z', 60); // mesej panjang membesarkan borang
        System.Windows.Forms.Application.DoEvents();
        Assert.True(d.ClientSize.Height > tinggi && d.ClientRectangle.Contains(d.RectangleToClient(d.Simpan.Parent!.RectangleToScreen(d.Simpan.Bounds))));
        d.Mesej.Text = "";
        System.Windows.Forms.Application.DoEvents();
        Assert.Equal(tinggi, d.ClientSize.Height);
        if (Environment.GetEnvironmentVariable("HADIR_TANGKAP") is { } folder)
        { using var b = new System.Drawing.Bitmap(d.Width, d.Height); d.DrawToBitmap(b, new(0, 0, d.Width, d.Height)); b.Save(Path.Combine(folder, "akaun-" + (gelap ? "gelap" : "cerah") + ".png")); }

        d.TanpaFrasa.Checked = true;
        Assert.Equal(ada, d.SimpanAkaun()); // kosong: sah hanya jika akaun sudah ada
        Assert.Equal(ada, tetapan.T.BenarkanTerusTanpaFrasa);
        Assert.Equal(ada ? "REKAAN" : null, akaun.K?.Pengguna);
        d.Pengguna.Text = "BAHARU";
        Assert.False(d.SimpanAkaun());
        Assert.NotEqual("", d.Mesej.Text);
        (d.KataLaluan.Text, d.Frasa.Text) = ("K-REKAAN", "F-REKAAN");
        Assert.True(d.SimpanAkaun());
        Assert.Equal(("BAHARU", "K-REKAAN", "F-REKAAN"), (akaun.K!.Pengguna, akaun.K.KataLaluan, akaun.K.KunciKeselamatan));
        Assert.Equal(("", ""), (d.KataLaluan.Text, d.Frasa.Text));
        Assert.False(tetapan.T.LoginAuto); // menyimpan akaun tidak menghidupkan suis
    });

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
