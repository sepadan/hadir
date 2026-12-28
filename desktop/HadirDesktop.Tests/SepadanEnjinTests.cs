using System.Net;
using System.Text;
using System.Text.Json;
using HadirDesktop.Sepadan;
using Xunit;

namespace HadirDesktop.Tests;

public class SepadanEnjinTests
{
    /// <summary>Portal demo sebagai pelayan kontrak 2 ringkas, halaman palsu dan storan sementara sebenar (DPAPI).</summary>
    private sealed class Dunia : IDisposable
    {
        public readonly FolderSementara Folder = new();
        public readonly PortalDemo Demo = new();
        public readonly PortalBercangkuk Portal;
        public readonly HalamanPalsu Halaman = new();
        public readonly StorSepadan Stor;
        public readonly List<string> Catatan = [];
        public bool Dijeda;
        public EnjinSepadan Enjin;
        public Dunia()
        {
            Portal = new(Demo);
            Stor = new(Folder.Laluan);
            foreach (var k in DataRekaan.Kelas) Halaman.Tambah(k, DataRekaan.Murid(k));
            Enjin = Baharu();
        }
        public EnjinSepadan Baharu(string saluran = "ujian", bool sebenar = false) => new(Portal, Halaman, Stor, saluran, (j, k, t) => Catatan.Add(j + "|" + k + "|" + t),
            dijeda: () => Dijeda, tunggu: _ => Task.CompletedTask, sebenarDibuka: sebenar);
        public async Task<Ringkasan> Pusing(TimeSpan? selang = null) => await Enjin.PusinganAsync(selang ?? TimeSpan.FromHours(1), default);
        public async Task<string> Status(string k) => (await Demo.SenaraiAsync(default)).Single(t => t.Kelas == k).Status;
        public HalamanPalsu.Helaian H(string k) => Halaman.Kelas[k];
        public void Dispose() => Folder.Dispose();
    }
    private const string K1 = "1 BIJAK", K2 = "2 BIJAK", K3 = "3 BIJAK";

    [Fact]
    public async Task HantarSemua_DisimpanSekali_SemuaHadirPunDisahkan_PusinganKeduaTidakMenyimpan()
    {
        using var d = new Dunia();
        var r = await d.Pusing();
        Assert.Equal(HasilPusingan.Siap, r.Hasil);
        Assert.Equal(4, r.Senarai.Count);
        Assert.All(r.Senarai, t => Assert.Equal("berjaya", t.Status));
        Assert.Equal(("D", "DEMAM"), (d.H(K1).Baris[1].Kategori, d.H(K1).Baris[1].Sebab));
        Assert.True(d.H(K2).Disahkan); // semua hadir
        await d.Pusing(TimeSpan.Zero);
        Assert.All(new[] { K1, K2, K3 }, k => Assert.Equal(1, d.H(k).Simpanan));
        Assert.DoesNotContain(d.Catatan, c => DataRekaan.Kelas.SelectMany(DataRekaan.Murid).Any(c.Contains));
    }

    [Fact]
    public async Task TandaManualMoeis_DiikutiRekod_TidakDitimpa_SebelumDanSelepasSelesai()
    {
        using var d = new Dunia();
        d.Halaman.Manual(K1, 1, "B", "WAKIL SEKOLAH"); // berbeza daripada DEMAM dalam SePadan
        await d.Pusing(); await d.Pusing();
        Assert.Equal("WAKIL SEKOLAH", d.H(K1).Baris[1].Sebab);
        Assert.Equal("berjaya", await d.Status(K1));
        d.Halaman.Manual(K2, 5, "D", "DEMAM"); // selepas selesai
        await d.Pusing(TimeSpan.Zero);
        Assert.Contains(d.Catatan, c => c.StartsWith("selaras|" + K2));
        Assert.Equal(1, d.H(K2).Simpanan);
    }

    [Fact]
    public async Task HalamanBerubah_SebelumRpc_SelepasRpc_DanSejurusSebelumSimpan_TidakPernahDisimpan()
    {
        foreach (var saat in new[] { "sebelum-rpc", "selepas-rpc", "sebelum-simpan" })
        {
            using var d = new Dunia();
            var sekali = false;
            var disentuh = 0;
            d.Portal.Sebelum = n => { if (n == "lepas:halaman-berubah") disentuh = d.Halaman.Ubah; };
            void Ubah() { if (sekali) return; sekali = true; d.Halaman.Manual(K1, 8, "J", "BALIK KAMPUNG"); }
            var baca = 0;
            if (saat == "sebelum-rpc") d.Halaman.SebelumBaca = () => { if (++baca == 2) Ubah(); };
            if (saat == "selepas-rpc") d.Portal.Selepas = n => { if (n == "perbaharui") Ubah(); };
            if (saat == "sebelum-simpan") d.Halaman.SebelumSimpan = Ubah;
            await d.Pusing();
            Assert.Contains("lepas:halaman-berubah", d.Portal.Panggilan);
            // Bacaan lapuk tidak dihantar; halaman lapuk tidak disentuh.
            Assert.Equal(saat != "sebelum-rpc", d.Portal.Panggilan.TakeWhile(p => p != "lepas:halaman-berubah").Contains("perbaharui"));
            Assert.Equal(saat == "sebelum-simpan" ? 1 : 0, disentuh);
            Assert.Equal(0, d.H(K1).Simpanan);
            Assert.Equal("menunggu", await d.Status(K1));
            await d.Pusing(); await d.Pusing();
            Assert.Equal("berjaya", await d.Status(K1));
            Assert.Equal("BALIK KAMPUNG", d.H(K1).Baris[8].Sebab);
        }
    }

    [Fact]
    public async Task SimpanTidakPasti_DisahkanMelaluiMuatSemula_AtauTersimpan_TanpaSimpanKedua()
    {
        using var d = new Dunia();
        d.Halaman.PaksaHasil = HasilSimpan.TidakPasti;
        await d.Pusing();
        Assert.Equal("berjaya", await d.Status(K1));

        using var e = new Dunia();
        var gagal = false;
        e.Halaman.SelepasSimpan = () => gagal = true;
        e.Halaman.BukaGagal = () => gagal;
        await e.Pusing();
        Assert.Equal("tersimpan", await e.Status(K1));
        Assert.DoesNotContain(e.Portal.Panggilan.SkipWhile(p => p != "selesai:tersimpan").Take(1), p => p.StartsWith("lepas"));
        gagal = false;
        e.Halaman.SelepasSimpan = null;
        await e.Pusing();
        Assert.Equal("berjaya", await e.Status(K1));
        Assert.Equal(1, e.H(K1).Simpanan);
    }

    [Theory]
    [InlineData(true)]   // MOEIS memaparkan Berjaya tetapi tanda tidak tersimpan
    [InlineData(false)]  // tanda ada tetapi belum disahkan
    public async Task MuatSemulaBerbeza_TidakPernahDilaporBerjaya(bool tandaHilang)
    {
        using var d = new Dunia();
        d.Halaman.SelepasSimpan = () =>
        {
            if (tandaHilang) d.H(K1).Baris[1] = d.H(K1).Baris[1] with { Kategori = "", Sebab = "" }; else d.H(K1).Disahkan = false;
        };
        await d.Pusing();
        Assert.Equal("tersimpan", await d.Status(K1));
        await d.Pusing(); await d.Pusing();
        Assert.Equal(("tersimpan", 1), (await d.Status(K1), d.H(K1).Simpanan));
        Assert.Equal(1, d.Portal.Panggilan.Count(p => p == "lepas:halaman-tidak-sedia")); // tidak disemak tanpa henti
    }

    [Fact]
    public async Task InternetTerputusSelepasSimpan_LaporanDisimpan_DihantarSemulaOlehAplikasiBaharu_TanpaSimpanKedua()
    {
        using var d = new Dunia();
        d.Halaman.SelepasSimpan = () => d.Demo.Terputus = true;
        await Assert.ThrowsAsync<RalatTalian>(() => d.Pusing());
        Assert.Single(d.Stor.BacaLaporan());
        Assert.DoesNotContain(d.Portal.Panggilan, p => p.StartsWith("lepas"));
        await Assert.ThrowsAsync<RalatTalian>(() => d.Pusing());
        d.Halaman.SelepasSimpan = null;
        d.Demo.Terputus = false;
        d.Enjin = d.Baharu(); // aplikasi ditutup dan dibuka semula
        d.Portal.Panggilan.Clear();
        await d.Pusing();
        Assert.Equal("selesai:berjaya", d.Portal.Panggilan[0]); // laporan lama dahulu
        Assert.Empty(d.Stor.BacaLaporan());
        Assert.Equal("berjaya", await d.Status(K1));
        Assert.Equal(1, d.H(K1).Simpanan);
    }

    [Fact]
    public async Task AplikasiMatiSelepasSimpanSebelumLapor_TuntutSemulaMembacaSahaja()
    {
        using var d = new Dunia();
        d.Halaman.SelepasSimpan = () => throw new InvalidOperationException("mati");
        d.Portal.Sebelum = n => { if (n.StartsWith("selesai")) throw new RalatTalian("mati"); };
        await Assert.ThrowsAsync<RalatTalian>(() => d.Pusing());
        d.Stor.SimpanLaporan([]); // laporan tidak sempat ditulis
        d.Halaman.SelepasSimpan = null; d.Portal.Sebelum = null;
        d.Enjin = d.Baharu();
        await d.Pusing();
        Assert.Equal("berjaya", await d.Status(K1));
        Assert.Equal(1, d.H(K1).Simpanan);
    }

    [Fact]
    public async Task SesiTamat_TiadaTuntutan_DanTamatDiTengahTidakMenyimpan()
    {
        using var d = new Dunia();
        d.Halaman.Sesi = false;
        Assert.Equal(HasilPusingan.SesiTamat, (await d.Pusing()).Hasil);
        Assert.DoesNotContain("klaim", d.Portal.Panggilan);
        d.Halaman.Sesi = true;
        d.Portal.Selepas = n => { if (n == "klaim") d.Halaman.Sesi = false; };
        Assert.Equal(HasilPusingan.SesiTamat, (await d.Pusing()).Hasil);
        Assert.Equal("menunggu", await d.Status(K1));
        Assert.Equal(0, d.H(K1).Simpanan);
        d.Portal.Selepas = null; d.Halaman.Sesi = true;
        Assert.Equal(HasilPusingan.Siap, (await d.Pusing()).Hasil);
        Assert.Equal("berjaya", await d.Status(K1));
    }

    [Fact]
    public async Task SesiTamatSelepasSimpan_DilaporTersimpan_DisahkanSelepasLogMasuk()
    {
        using var d = new Dunia();
        d.Halaman.SelepasSimpan = () => d.Halaman.Sesi = false;
        Assert.Equal(HasilPusingan.SesiTamat, (await d.Pusing()).Hasil);
        Assert.Equal("tersimpan", await d.Status(K1));
        d.Halaman.Sesi = true; d.Halaman.SelepasSimpan = null;
        await d.Pusing();
        Assert.Equal("berjaya", await d.Status(K1));
        Assert.Equal(1, d.H(K1).Simpanan);
    }

    [Fact]
    public async Task KegagalanSepara_SatuKelasTiada_KelasLainTetapSiap()
    {
        using var d = new Dunia();
        d.Halaman.Kelas.Remove(K2);
        await d.Pusing();
        Assert.Contains("lepas:kelas-tidak-dipilih", d.Portal.Panggilan);
        Assert.Equal(("berjaya", "berjaya"), (await d.Status(K1), await d.Status(K3)));
    }

    [Fact]
    public async Task JedaSebelumSimpan_DilepaskanTanpaSimpan()
    {
        using var d = new Dunia();
        d.Portal.Selepas = n => { if (n == "perbaharui") d.Dijeda = true; };
        Assert.Equal(HasilPusingan.Dijeda, (await d.Pusing()).Hasil);
        Assert.Equal("menunggu", await d.Status(K1));
        Assert.All(d.Halaman.Kelas.Values, h => Assert.Equal(0, h.Simpanan));
    }

    [Theory]
    [InlineData("sebenar", false, false)]  // MOEIS KPM tanpa kelulusan Owner
    [InlineData("ujian", false, true)]     // data ujian tidak boleh ke MOEIS KPM
    [InlineData("sebenar", true, true)]    // data sebenar tidak boleh ke simulator
    [InlineData("lain", true, true)]
    public async Task SaluranTidakDibenarkan_TiadaTuntutanAtauHalaman(string saluran, bool simulator, bool dibuka)
    {
        using var d = new Dunia();
        d.Halaman.Simulator = simulator;
        d.Enjin = d.Baharu(saluran, dibuka);
        Assert.Equal(HasilPusingan.SaluranDisekat, (await d.Pusing()).Hasil);
        Assert.DoesNotContain("klaim", d.Portal.Panggilan);
        Assert.Equal(0, d.Halaman.Buka);
    }

    // ---------- Codex P1: kelas dan tarikh pada bacaan yang digunakan ----------

    [Theory]
    [InlineData("tarikh")] [InlineData("tahun")] [InlineData("kelas")] [InlineData("kelas-awalan")]
    public async Task SasaranDitukarSelepasBuka_SemuaHadir_TiadaRpcTulisanAtauBerjaya(string apa)
    {
        using var d = new Dunia();
        void Tukar()
        {
            if (apa == "tarikh") d.Halaman.Tarikh = "01/01/2020";
            if (apa == "tahun") d.Halaman.Tahun = "TAHUN ENAM";
            if (apa == "kelas") d.Halaman.NamaKelas = "CERDIK";
            if (apa == "kelas-awalan") d.Halaman.NamaKelas = "BIJAK DUA"; // peraturan awalan dropdown menerima nama ini
        }
        d.Halaman.SelepasBuka = Tukar;
        foreach (var h in d.Halaman.Kelas.Values) h.Disahkan = true; // halaman lain kelihatan sah dan semua hadir
        await d.Pusing();
        Assert.Contains("klaim", d.Portal.Panggilan);
        Assert.DoesNotContain(d.Portal.Panggilan, p => p == "perbaharui" || p.StartsWith("selesai"));
        Assert.Equal(0, d.Halaman.Ubah);
        Assert.All(d.Halaman.Kelas.Values, h => Assert.Equal(0, h.Simpanan));
        Assert.Equal("menunggu", await d.Status(K2)); // K2 semua hadir
        d.Halaman.SelepasBuka = null;
        await d.Pusing();
        Assert.Equal("berjaya", await d.Status(K2));

        // Bacaan ulangan daripada sasaran lain tidak dihantar.
        d.Halaman.SelepasBuka = Tukar;
        d.Portal.Panggilan.Clear();
        await d.Pusing(TimeSpan.Zero);
        Assert.DoesNotContain("baca", d.Portal.Panggilan);
    }

    [Theory]
    [InlineData("selepas-rpc")] [InlineData("sebelum-simpan")]
    public async Task TarikhDitukarSelepasBacaan_TidakDisimpan(string saat)
    {
        using var d = new Dunia();
        void Tukar() => d.Halaman.Tarikh = "01/01/2020";
        if (saat == "selepas-rpc") d.Portal.Selepas = n => { if (n == "perbaharui") Tukar(); }; else d.Halaman.SebelumSimpan = Tukar;
        await d.Pusing();
        Assert.All(d.Halaman.Kelas.Values, h => Assert.Equal(0, h.Simpanan));
        Assert.DoesNotContain(d.Portal.Panggilan, p => p.StartsWith("selesai"));
        Assert.Contains("lepas:halaman-berubah", d.Portal.Panggilan);
    }

    [Fact]
    public async Task TarikhDitukarSemasaPengesahan_TidakDilaporBerjaya()
    {
        using var d = new Dunia();
        d.Halaman.SelepasSimpan = () => d.Halaman.SelepasBuka = () => d.Halaman.Tarikh = "01/01/2020";
        await d.Pusing();
        Assert.Equal(("tersimpan", 1), (await d.Status(K1), d.H(K1).Simpanan));
        Assert.DoesNotContain("selesai:berjaya", d.Portal.Panggilan);
    }

    [Fact]
    public void UntukPortal_MenolakLabelYangBukanDaripadaHalaman()
    {
        var h = new KeadaanHalaman("TAHUN DUA", "BIJAK", "28/12/2026", true, true, [new("a", "A", "", "")]);
        Assert.Equal("2026-12-28", h.UntukPortal("2 BIJAK", "2026-12-28").TarikhIso);
        foreach (var (k, t) in new[] { ("2 BIJAK", "2026-12-27"), ("3 BIJAK", "2026-12-28"), ("2 CERDIK", "2026-12-28") })
            Assert.Throws<InvalidOperationException>(() => h.UntukPortal(k, t));
    }

    [Fact]
    public async Task LencanaHilangSelepasSelesai_MintaSemakan_TanpaSimpanSemula()
    {
        using var d = new Dunia();
        await d.Pusing();
        d.H(K2).Disahkan = false;
        await d.Pusing(TimeSpan.Zero); await d.Pusing(TimeSpan.Zero);
        Assert.Equal(("semakan_manual", 1), (await d.Status(K2), d.H(K2).Simpanan));
    }

    // ---------- Codex P2: simulator hanya untuk saluran ujian ----------

    [Fact]
    public async Task TukarSaluran_NamaSebenarTidakMasukSimulator_KeduaDuaArah()
    {
        using var f = new FolderSementara();
        var fail = Path.Combine(f.Laluan, "simulator.dat");
        var nama = "";
        using var http = new HttpClient(new Http((_, _) => Balas(new { ok = true, hasil = new { id = "t", tarikhIso = "2026-12-28", kelas = "2 BIJAK", semuaHadir = false, tuntutan = new string('d', 32),
            murid = new[] { new { nama, kategori = "D", sebab = "DEMAM", ruj = new string('e', 16) } } } })));
        Sambungan S(string saluran) => new(Alamat, Token, "S", "K", "P", saluran);
        var r = new RuangUjian(f.Laluan);
        bool Ada(string n) => r.Sim!.Jawab("GET", new Uri(SimulatorMoeis.Asal + "/data"), "").Badan.Contains(n);

        r.Sediakan(S("ujian"), null);
        r.Sim!.Sesi = true;
        nama = "NAMA UJIAN";
        Assert.NotNull(await r.Portal(S("ujian"), http).KlaimAsync("t", false, default));
        Assert.True(Ada("NAMA UJIAN"));

        // Walaupun simulator masih wujud, portal sebenar tidak dibalut.
        nama = "NAMA SEBENAR";
        r.Sediakan(S("sebenar"), null);
        var sebenar = r.Portal(S("sebenar"), http);
        Assert.Equal("NAMA SEBENAR", (await sebenar.KlaimAsync("t", false, default))!.Murid.Single().Nama);
        Assert.IsType<PelayanSepadan>(sebenar);
        Assert.False(Ada("NAMA SEBENAR"));
        r.Lepas();
        Assert.Null(r.Sim);
        Assert.False(File.Exists(fail));
        await r.Portal(S("sebenar"), http).KlaimAsync("t", false, default);
        Assert.False(File.Exists(fail));

        // Kembali ke ujian: simulator baharu, tanpa nama daripada sambungan terdahulu.
        nama = "NAMA UJIAN DUA";
        r.Sediakan(S("ujian"), null);
        r.Sim!.Sesi = true;
        await r.Portal(S("ujian"), http).KlaimAsync("t", false, default);
        Assert.Equal((true, false, false), (Ada("NAMA UJIAN DUA"), Ada("\"NAMA UJIAN\""), Ada("NAMA SEBENAR")));
    }

    // ---------- Codex P2: status sesi memerlukan bukti ----------

    [Fact]
    public async Task Sesi_TiadaTugasan_LogKeluarDipaparTamat_DanSediaHanyaDenganBukti()
    {
        using var d = new Dunia();
        d.Stor.SimpanTetapan(new() { EnjinHidup = true });
        using var p = new PengawalEnjin(d.Stor, _ => d.Portal, _ => d.Halaman);
        var makluman = 0;
        p.Makluman += (_, _) => makluman++;
        async Task Tunggu(Func<bool> f) { for (var i = 0; i < 400 && !f(); i++) await Task.Delay(25); Assert.True(f()); }
        await p.PasangAsync(PortalDemo.Sambungan);
        await Tunggu(() => p.Gambaran.CubaSemula is not null && p.Gambaran.Kelas.All(k => k.Status == "berjaya"));
        await p.TutupAsync();
        p.Mula(); // gelung sudah berhenti; pusingan dijalankan satu demi satu di bawah
        await p.SekaliAsync(default);
        Assert.Equal(KeadaanSesi.Sedia, p.Gambaran.Sesi);
        var buka = d.Halaman.Buka;

        // Halaman masih terbuka tetapi pelayan sudah menamatkan sesi; butang Semak sesi memberi jawapan yang sama.
        d.Halaman.SesiPelayan = false;
        await p.SekaliAsync(default);
        Assert.Equal(KeadaanSesi.Tamat, p.Gambaran.Sesi);
        d.Halaman.SesiPelayan = null;
        await p.SemakSesiAsync();
        Assert.Equal(KeadaanSesi.Sedia, p.Gambaran.Sesi);
        d.Halaman.SesiPelayan = false;
        await p.SemakSesiAsync();
        Assert.Equal(KeadaanSesi.Tamat, p.Gambaran.Sesi);
        // Bukti tidak dapat diperoleh: Sedia tidak dikekalkan.
        d.Halaman.SesiPelayan = null;
        await p.SekaliAsync(default);
        d.Halaman.SesiRalat = true;
        await p.SekaliAsync(default);
        Assert.Equal(KeadaanSesi.Belum, p.Gambaran.Sesi);
        d.Halaman.SesiRalat = false;
        p.Segarkan(); // tanpa ini PC menunggu sela MOEIS
        await p.SekaliAsync(default);
        // Semakan manual yang gagal tidak memulihkan Sedia yang lama.
        Assert.Equal(KeadaanSesi.Sedia, p.Gambaran.Sesi);
        d.Halaman.SesiRalat = true;
        await p.SemakSesiAsync();
        Assert.Equal(KeadaanSesi.Belum, p.Gambaran.Sesi);
        d.Halaman.SesiRalat = false;
        await p.SekaliAsync(default);

        d.Halaman.Sesi = false; // log keluar, tiada tugasan
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanSesi.Tamat, KeadaanEnjin.Menunggu), (p.Gambaran.Sesi, p.Gambaran.Enjin));
        await p.SekaliAsync(default); // dahulu ditukar kembali kepada Sedia di sini
        Assert.Equal(KeadaanSesi.Tamat, p.Gambaran.Sesi);
        Assert.Equal((buka, 0), (d.Halaman.Buka, makluman)); // tiada kelas menunggu: tiada halaman dibuka atau gangguan

        d.Demo.GuruHantar(); // kini ada kerja: pengguna diberitahu sekali sahaja
        await p.SekaliAsync(default); await p.SekaliAsync(default);
        Assert.Equal((KeadaanSesi.Tamat, KeadaanEnjin.MenungguSesi, 1), (p.Gambaran.Sesi, p.Gambaran.Enjin, makluman));

        d.Halaman.Sesi = true;
        await p.SekaliAsync(default);
        Assert.Equal(KeadaanSesi.Sedia, p.Gambaran.Sesi);
        // Tiada bukti baharu (portal dimatikan atau halaman gagal dibaca): status terakhir tidak ditukar kepada Sedia.
        d.Halaman.Sesi = false;
        await p.SekaliAsync(default);
        d.Halaman.SesiRalat = true;
        await p.SekaliAsync(default);
        Assert.Equal(KeadaanSesi.Tamat, p.Gambaran.Sesi);
    }

    /// <summary>Dilihat pada MOEIS sebenar 28 Disember 2026: sesi sah, tetapi halaman kehadiran ialah Error 500.</summary>
    [Fact]
    public async Task MoeisRosak_BukanSesiTamat_TiadaTuntutan_PulihSendiri()
    {
        using var d = new Dunia();
        d.Stor.SimpanTetapan(new() { EnjinHidup = true });
        d.Halaman.PelayanRosak = true;
        using var p = new PengawalEnjin(d.Stor, _ => d.Portal, _ => d.Halaman);
        var makluman = 0;
        p.Makluman += (_, _) => makluman++;
        await p.PasangAsync(PortalDemo.Sambungan);
        for (var i = 0; i < 400 && p.Gambaran.CubaSemula is null; i++) await Task.Delay(25);
        await p.TutupAsync();
        p.Mula();
        await p.SekaliAsync(default); await p.SekaliAsync(default);
        Assert.Equal((KeadaanSesi.Belum, KeadaanEnjin.MenungguMoeis, 0), (p.Gambaran.Sesi, p.Gambaran.Enjin, makluman));
        Assert.True(p.Gambaran.MoeisTiada);
        Assert.Equal(0, d.Halaman.MasukDipanggil); // log masuk semula tidak membantu apabila MOEIS ditutup
        Assert.Single(p.Aktiviti, a => a.Teks == PengawalEnjin.TeksMoeisTiada);
        Assert.DoesNotContain(p.Aktiviti, a => a.Teks.StartsWith("Sesi MOEIS tamat"));
        Assert.DoesNotContain("klaim", d.Portal.Panggilan);
        await p.SemakSesiAsync();
        Assert.Equal(KeadaanSesi.Belum, p.Gambaran.Sesi);
        d.Halaman.PelayanRosak = false;
        p.Segarkan();
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanSesi.Sedia, "berjaya"), (p.Gambaran.Sesi, await d.Status(K1)));
    }

    private sealed class Jam : TimeProvider
    {
        public TimeSpan Lalu;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => Lalu.Ticks;
        public override DateTimeOffset GetUtcNow() => new DateTimeOffset(2026, 12, 28, 0, 0, 0, TimeSpan.Zero) + Lalu;
    }

    /// <summary>Pengawal yang gelungnya sudah dihentikan: pusingan dijalankan satu demi satu oleh ujian.</summary>
    private static async Task<PengawalEnjin> BuatPengawal(Dunia d, Jam jam, Func<bool>? masukSendiri = null)
    {
        d.Demo.Terputus = true;
        d.Stor.SimpanTetapan(new() { EnjinHidup = true });
        var p = new PengawalEnjin(d.Stor, _ => d.Portal, _ => d.Halaman, jam, masukSendiri: masukSendiri);
        await p.PasangAsync(PortalDemo.Sambungan);
        for (var i = 0; i < 400 && p.Gambaran.CubaSemula is null; i++) await Task.Delay(25);
        await p.TutupAsync();
        d.Demo.Terputus = false;
        p.Mula();
        d.Portal.Panggilan.Clear();
        return p;
    }

    /// <summary>Codex 28 Disember: tab kehadiran lama masih kelihatan, kemudian MOEIS ditutup di tengah pusingan.</summary>
    [Theory]
    [InlineData("buka-pertama", 0, "lepas:halaman-tidak-sedia")] [InlineData("buka-kedua", 1, "lepas:halaman-tidak-sedia")]
    [InlineData("isi-borang", 0, "lepas:lapuk")] [InlineData("selepas-simpan", 0, "selesai:tersimpan")]
    public async Task MoeisDitutup_TengahPusingan_BerhentiSerta_TiadaTugasanHilang_SimpanSekali(string saat, int siap, string akhir)
    {
        using var d = new Dunia();
        var jam = new Jam();
        using var p = await BuatPengawal(d, jam);
        bool Tutup() => d.Halaman.PelayanRosak = true;
        if (saat == "buka-pertama") d.Halaman.BukaGagal = Tutup;
        if (saat == "buka-kedua") d.Halaman.BukaGagal = () => d.Halaman.Kelas.Values.Any(h => h.Disahkan) && d.Portal.Panggilan.Count(x => x == "klaim") == 2 && Tutup();
        if (saat == "isi-borang") d.Halaman.UbahGagal = Tutup;
        if (saat == "selepas-simpan") d.Halaman.SelepasSimpan = () => Tutup();
        await p.SekaliAsync(default);
        var g = p.Gambaran;
        Assert.Equal((KeadaanEnjin.MenungguMoeis, true, (DateTimeOffset?)null), (g.Enjin, g.MoeisTiada, g.SelarasTerakhir));
        Assert.NotEqual(KeadaanSesi.Sedia, g.Sesi);
        Assert.NotNull(g.MoeisCuba);
        Assert.Equal(siap + 1, d.Portal.Panggilan.Count(x => x == "klaim")); // kelas lain tidak dicuba satu demi satu
        Assert.Contains(akhir, d.Portal.Panggilan);
        Assert.Equal(siap, d.Portal.Panggilan.Count(x => x == "selesai:berjaya"));
        Assert.Equal(saat == "selepas-simpan" ? 1 : 0, g.Kelas.Count(k => k.Status == "tersimpan"));
        Assert.Equal(4 - siap - (saat == "selepas-simpan" ? 1 : 0), g.Kelas.Count(k => k.Status == "menunggu"));

        (d.Halaman.PelayanRosak, d.Halaman.BukaGagal, d.Halaman.UbahGagal, d.Halaman.SelepasSimpan) = (false, null, null, null);
        jam.Lalu += PengawalEnjin.SelangMoeis[0];
        await p.SekaliAsync(default);
        g = p.Gambaran;
        Assert.Equal((KeadaanEnjin.Menunggu, KeadaanSesi.Sedia, false), (g.Enjin, g.Sesi, g.MoeisTiada));
        Assert.NotNull(g.SelarasTerakhir);
        Assert.All(g.Kelas, k => Assert.Equal("berjaya", k.Status));
        Assert.All(g.Kelas, k => Assert.Equal(1, d.H(k.Kelas).Simpanan));
        Assert.Contains(p.Aktiviti, a => a.Teks.StartsWith("MOEIS tersedia semula"));
    }

    [Fact]
    public async Task MoeisDitutup_SelaMeningkat_PortalTetapDisemak_TiadaLogMasuk_ButangMencubaSegera()
    {
        using var d = new Dunia();
        var jam = new Jam();
        using var p = await BuatPengawal(d, jam);
        d.Halaman.Masuk = () => true;
        d.Halaman.PelayanRosak = true;
        var semak = 0;
        d.Halaman.SemakSesi = () => semak++;
        await p.SekaliAsync(default);
        Assert.Equal(1, semak);
        foreach (var s in PengawalEnjin.SelangMoeis.Append(PengawalEnjin.SelangMoeis[^1]))
        {
            jam.Lalu += s - TimeSpan.FromSeconds(1);
            var (n, portal) = (semak, d.Portal.Panggilan.Count(x => x == "senarai"));
            await p.SekaliAsync(default);
            Assert.Equal((n, KeadaanEnjin.MenungguMoeis), (semak, p.Gambaran.Enjin));
            Assert.True(d.Portal.Panggilan.Count(x => x == "senarai") > portal);
            jam.Lalu += TimeSpan.FromSeconds(1);
            await p.SekaliAsync(default);
            Assert.Equal(n + 1, semak);
        }
        p.SelarasSekarang();
        var m = semak;
        await p.SekaliAsync(default);
        Assert.Equal((m + 1, 0), (semak, d.Halaman.MasukDipanggil));
        Assert.DoesNotContain("klaim", d.Portal.Panggilan);
        Assert.Single(p.Aktiviti, a => a.Teks == PengawalEnjin.TeksMoeisTiada);
    }

    /// <summary>Satu kelas sahaja yang gagal dibuka sedangkan sesi sah: kelas lain diteruskan, dan pusingan tidak didakwa lengkap.</summary>
    [Fact]
    public async Task SatuKelasTidakDibuka_KelasLainDiteruskan_BukanMoeisDitutup()
    {
        using var d = new Dunia();
        using var p = await BuatPengawal(d, new Jam());
        var n = 0;
        d.Halaman.BukaGagal = () => ++n == 1;
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.Separa, 1, false, (DateTimeOffset?)null), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, p.Gambaran.MoeisTiada, p.Gambaran.SelarasTerakhir));
        Assert.Equal(3, p.Gambaran.Kelas.Count(k => k.Status == "berjaya"));
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.Menunggu, 0), (p.Gambaran.Enjin, p.Gambaran.Tertangguh));
        Assert.NotNull(p.Gambaran.SelarasTerakhir);
        Assert.All(p.Gambaran.Kelas, k => Assert.Equal("berjaya", k.Status));
    }

    /// <summary>Setiap laluan keluar tanpa hasil ialah pusingan separa, untuk penghantaran baharu dan ulang baca, walaupun hanya satu kelas ada.</summary>
    [Theory]
    [InlineData("tidak-dibuka", false)] [InlineData("kelas-tiada", false)] [InlineData("sasaran-berubah", false)] [InlineData("bacaan-lambat", false)] [InlineData("halaman-berubah", false)]
    [InlineData("tidak-dibuka", true)] [InlineData("kelas-tiada", true)] [InlineData("sasaran-berubah", true)] [InlineData("bacaan-lambat", true)] [InlineData("halaman-berubah", true)]
    public async Task BacaanGagal_SesiSah_SatuKelasSahaja_PusinganSepara_PulihSelepasBerjaya(string sebab, bool ulang)
    {
        using var d = new Dunia();
        var jam = new Jam();
        using var p = await BuatPengawal(d, jam);
        await p.SekaliAsync(default);
        var siap = p.Gambaran.SelarasTerakhir;
        Assert.NotNull(siap);
        d.Portal.Hanya = K1;
        if (ulang) p.SelarasSekarang(); else { while (d.Demo.GuruHantar() != K1) { } } // kelas kosong diisi dahulu; semuanya di luar Hanya
        var h = d.H(K1);
        var simpanan = h.Simpanan;
        var n = 0;
        switch (sebab)
        {
            case "tidak-dibuka": d.Halaman.BukaGagal = () => true; break;
            case "kelas-tiada": d.Halaman.Kelas.Remove(K1); break;
            case "sasaran-berubah": d.Halaman.SelepasBuka = () => d.Halaman.NamaKelas = "LAIN"; break;
            case "bacaan-lambat": d.Halaman.SebelumBaca = () => jam.Lalu += EnjinSepadan.HadBacaan + TimeSpan.FromSeconds(1); break;
            case "halaman-berubah": d.Halaman.SebelumBaca = () => { if (++n == 2) d.Halaman.Tahun = "LAIN"; }; break;
        }
        jam.Lalu += TimeSpan.FromMinutes(1);
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.Separa, 1, false, siap), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, p.Gambaran.MoeisTiada, p.Gambaran.SelarasTerakhir));
        Assert.Equal(simpanan, h.Simpanan);
        (d.Halaman.BukaGagal, d.Halaman.SelepasBuka, d.Halaman.SebelumBaca, d.Halaman.Kelas[K1]) = (null, null, null, h);
        if (ulang) p.SelarasSekarang();
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.Menunggu, 0), (p.Gambaran.Enjin, p.Gambaran.Tertangguh));
        Assert.True(p.Gambaran.SelarasTerakhir > siap);
    }

    /// <summary>Simpan sudah ditekan tetapi muat semula gagal sedangkan sesi sah: belum disahkan, jadi pusingan belum lengkap.</summary>
    [Fact]
    public async Task TersimpanBelumDisahkan_PusinganSepara()
    {
        using var d = new Dunia();
        using var p = await BuatPengawal(d, new Jam());
        d.Portal.Hanya = K1;
        d.Halaman.SelepasSimpan = () => d.Halaman.BukaGagal = () => true;
        await p.SekaliAsync(default);
        Assert.Equal("tersimpan", await d.Status(K1));
        Assert.Equal((KeadaanEnjin.Separa, 1, (DateTimeOffset?)null), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, p.Gambaran.SelarasTerakhir));
    }

    /// <summary>
    /// Dapatan Codex pada 2.1.4: kelas yang disimpan tetapi belum disahkan kekal Separa pada setiap pusingan, dibaca semula dengan sela
    /// 2, 5, 10, kemudian 15 minit, dan tidak pernah disimpan sekali lagi.
    /// </summary>
    [Theory]
    [InlineData(true, "sah")] [InlineData(true, "pengurus")]    // halaman tidak dapat dibuka
    [InlineData(false, "sah")] [InlineData(false, "pengurus")]  // halaman dibaca tetapi belum bertanda sah
    public async Task TersimpanBelumDisahkan_KekalSepara_BacaSahajaDenganSela_SehinggaDisahkanAtauDiserah(bool tidakDibuka, string pulih)
    {
        using var d = new Dunia();
        var jam = new Jam();
        using var p = await BuatPengawal(d, jam);
        p.Tunggu = (_, _) => Task.CompletedTask;
        await p.SekaliAsync(default);
        var siap = p.Gambaran.SelarasTerakhir;
        Assert.NotNull(siap);
        d.Portal.Hanya = K1;
        while (d.Demo.GuruHantar() != K1) { }
        var h = d.H(K1);
        var asal = h.Simpanan;
        d.Halaman.SelepasSimpan = () => { if (tidakDibuka) d.Halaman.BukaGagal = () => true; else h.Disahkan = false; };
        List<double> cuba = [];
        d.Portal.Sebelum = n => { if (n == "lepas:halaman-tidak-sedia") cuba.Add(jam.Lalu.TotalMinutes); };
        void Separa() => Assert.Equal((KeadaanEnjin.Separa, 1, siap, asal + 1), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, p.Gambaran.SelarasTerakhir, h.Simpanan));
        for (; jam.Lalu < TimeSpan.FromMinutes(50); jam.Lalu += TimeSpan.FromMinutes(1))
        {
            await p.SekaliAsync(default);
            Separa();
            Assert.Equal("tersimpan", await d.Status(K1));
        }
        Assert.Equal([1, 3, 8, 18, 33, 48], cuba);
        p.SelarasSekarang(); // permintaan pengguna: baca sekarang, masih tanpa Simpan
        await p.SekaliAsync(default);
        Separa();
        Assert.Equal(7, cuba.Count);

        if (pulih == "pengurus") d.Portal.Ganti = t => t with { Status = "semakan_manual" };
        else (d.Halaman.BukaGagal, h.Disahkan) = (null, true);
        jam.Lalu += TimeSpan.FromMinutes(15);
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.Menunggu, 0, asal + 1), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, h.Simpanan));
        Assert.True(p.Gambaran.SelarasTerakhir > siap);
        Assert.Equal(pulih == "sah" ? "berjaya" : "tersimpan", await d.Status(K1));
    }

    /// <summary>Aplikasi dibuka semula sebelum simpanan disahkan: masih Separa, masih baca sahaja.</summary>
    [Fact]
    public async Task TersimpanBelumDisahkan_AplikasiDibukaSemula_KekalSepara_TanpaSimpanKedua()
    {
        using var d = new Dunia();
        d.Portal.Hanya = K1;
        d.Halaman.SelepasSimpan = () => d.Halaman.BukaGagal = () => true;
        for (var i = 0; i < 2; i++)
        {
            using var p = await BuatPengawal(d, new Jam());
            p.Tunggu = (_, _) => Task.CompletedTask;
            for (var n = 0; n < 3; n++)
            {
                await p.SekaliAsync(default);
                Assert.Equal((KeadaanEnjin.Separa, 1, (DateTimeOffset?)null, 1), (p.Gambaran.Enjin, p.Gambaran.Tertangguh, p.Gambaran.SelarasTerakhir, d.H(K1).Simpanan));
            }
        }
    }

    /// <summary>Gelung sebenar dengan jam maya: portal setiap 5 minit tidak melewatkan cubaan MOEIS yang dipaparkan.</summary>
    [Fact]
    public async Task GelungPenuh_MoeisDicubaTepatPadaMasaDipaparkan_WalaupunSelaPortalLebihPanjang()
    {
        using var d = new Dunia();
        var jam = new Jam();
        d.Stor.SimpanTetapan(new() { EnjinHidup = true, SelangSaat = 300 });
        d.Halaman.PelayanRosak = true;
        List<double> cuba = [], papar = [], sela = [];
        d.Halaman.SemakSesi = () => cuba.Add(jam.Lalu.TotalMinutes);
        using var p = new PengawalEnjin(d.Stor, _ => d.Portal, _ => d.Halaman, jam);
        var siap = new TaskCompletionSource();
        p.Tunggu = async (t, ct) =>
        {
            sela.Add(t.TotalMinutes);
            var m = p.Gambaran.MoeisCuba is { } c ? (c - jam.GetUtcNow() + jam.Lalu).TotalMinutes : -1;
            if (papar.Count == 0 || papar[^1] != m) papar.Add(m);
            if (jam.Lalu >= TimeSpan.FromMinutes(47) || sela.Count > 100) { siap.TrySetResult(); await Task.Delay(Timeout.Infinite, ct); }
            jam.Lalu += t;
        };
        await p.PasangAsync(PortalDemo.Sambungan);
        await siap.Task.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Equal([0, 2, 7, 17, 32, 47], cuba);
        Assert.Equal([2, 7, 17, 32, 47, 62], papar);
        Assert.All(sela, x => Assert.InRange(x, 0, 5)); // portal tidak disemak lebih jarang daripada tetapan
        await p.TutupAsync();
    }

    /// <summary>Sela pengesahan ialah minimum: dengan portal setiap 5 minit, simpanan dibaca semula pada pusingan pertama selepas selanya cukup.</summary>
    [Fact]
    public async Task GelungPenuh_TersimpanDibacaPadaPusinganSelepasSelaMinimum_PortalLimaMinit()
    {
        using var d = new Dunia();
        var jam = new Jam();
        d.Stor.SimpanTetapan(new() { EnjinHidup = true, SelangSaat = 300 });
        d.Portal.Hanya = K1;
        d.Halaman.SelepasSimpan = () => d.Halaman.BukaGagal = () => true;
        List<double> cuba = [];
        d.Portal.Sebelum = n => { if (n == "lepas:halaman-tidak-sedia") cuba.Add(jam.Lalu.TotalMinutes); };
        using var p = new PengawalEnjin(d.Stor, _ => d.Portal, _ => d.Halaman, jam);
        var siap = new TaskCompletionSource();
        p.Tunggu = async (t, ct) =>
        {
            if (t < TimeSpan.FromSeconds(30)) return; // penantian dalam pengesahan, bukan antara pusingan
            if (jam.Lalu >= TimeSpan.FromMinutes(55)) { siap.TrySetResult(); await Task.Delay(Timeout.Infinite, ct); }
            Assert.Equal(KeadaanEnjin.Separa, p.Gambaran.Enjin);
            jam.Lalu += t;
        };
        await p.PasangAsync(PortalDemo.Sambungan);
        await siap.Task.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Equal([5, 10, 15, 25, 40, 55], cuba);
        Assert.Equal(1, d.H(K1).Simpanan);
        await p.TutupAsync();
    }

    /// <summary>Selepas PC dihidupkan: sesi tamat, log masuk sendiri, dan pengguna dipanggil hanya apabila aplikasi tidak lagi boleh mencuba.</summary>
    [Fact]
    public async Task SesiTamat_LogMasukSendiri_PenggunaDipanggilHanyaJikaPerlu()
    {
        using var d = new Dunia();
        var boleh = true;
        using var p = await BuatPengawal(d, new Jam(), () => boleh);
        var makluman = 0;
        p.Makluman += (_, _) => makluman++;
        d.Halaman.Sesi = false;
        await p.SekaliAsync(default);
        Assert.Equal((KeadaanEnjin.MenungguSesi, 0, 1), (p.Gambaran.Enjin, makluman, d.Halaman.MasukDipanggil));
        boleh = false;
        await p.SekaliAsync(default);
        Assert.Equal(1, makluman);
        d.Halaman.Masuk = () => d.Halaman.Sesi = true;
        await p.SekaliAsync(default);
        Assert.All(p.Gambaran.Kelas, k => Assert.Equal("berjaya", k.Status));
    }

    [Fact]
    public void HanyaBinaanBiasa_MembukaPenghantaranSebenar() => Assert.Equal(!BinaanSepadan.Ujian, BinaanSepadan.PenghantaranSebenar);

    [Fact]
    public void Selepas_MenolakBarisLuarJulat_Berganda_DanBuangTandaKosong()
    {
        var h = new KeadaanHalaman("T", "K", "x", true, false, [new("a", "A", "D", "DEMAM"), new("b", "B", "", "")]);
        Assert.NotNull(h.Selepas([new(1, "D", "DEMAM", "r")], [0]));
        Assert.Null(h.Selepas([new(2, "D", "DEMAM", "r")], []));
        Assert.Null(h.Selepas([new(0, "D", "DEMAM", "r")], [0]));
        Assert.Null(h.Selepas([], [1]));
        Assert.Null(h.Selepas([new(1, "D", "", "r")], []));
    }

    // ---------- sambungan ----------

    private const string Alamat = "https://portal.rekaan.invalid/api/v1/hadir-enjin";
    private static string BuatKod(string alamat, string? rahsia = null) =>
        "HS1." + Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(new[] { alamat, rahsia ?? new string('a', 64) })).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    [Fact]
    public void KodApi_MenerimaRuangDanBarisBaharu_MenolakAlamatLain_KodLama_DanTidakMembocorkanKod()
    {
        var sah = BuatKod(SasaranSepadan.Origin[0] + SasaranSepadan.LaluanEnjin);
        var k = KodApi.Baca("  " + sah.Insert(20, "\r\n ") + "\n");
        Assert.Equal(sah, k.Kod);
        Assert.DoesNotContain(sah, k.ToString());
        foreach (var buruk in new[] { null, "", "HS1.", "HS1.@@", BuatKod("https://jahat.example/api/v1/hadir-enjin"), BuatKod(SasaranSepadan.Origin[0]), BuatKod(SasaranSepadan.Setempat + SasaranSepadan.LaluanEnjin), sah[..^9] })
            Assert.Throws<RalatSambungan>(() => KodApi.Baca(buruk));
        Assert.Contains("sistem HADIR lama", Assert.Throws<RalatSambungan>(() => KodApi.Baca("HC1.abc")).Message);
    }

    private sealed class Http(Func<HttpRequestMessage, string, HttpResponseMessage> f) : HttpMessageHandler
    {
        public readonly List<string> Badan = [];
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct) { var b = await r.Content!.ReadAsStringAsync(ct); Badan.Add(b); return f(r, b); }
    }
    private static HttpResponseMessage Balas(object o, int kod = 200) => new((HttpStatusCode)kod) { Content = new StringContent(JsonSerializer.Serialize(o), Encoding.UTF8, "application/json") };
    private static readonly string Token = "HD1." + new string('b', 32) + "." + new string('c', 64);

    [Fact]
    public async Task Sambung_MengesahkanSekolah_MenyimpanDenganDpapi_DanTokenTiadaDalamFail()
    {
        using var f = new FolderSementara();
        var stor = new StorSepadan(f.Laluan);
        using var http = new HttpClient(new Http((_, _) => Balas(new { ok = true, hasil = new { idPeranti = new string('b', 32), tokenPeranti = Token, sekolah = "SK Rekaan", kodSekolah = "X", peranti = "PC 1", saluran = "ujian" } })));
        var s = await PelayanSepadan.SambungAsync(http, KodApi.Baca(BuatKod(Alamat), _ => true), stor, default);
        Assert.Equal("SK Rekaan", s.Sekolah);
        Assert.Equal(s, new StorSepadan(f.Laluan).BacaSambungan());
        Assert.DoesNotContain(new string('c', 20), Encoding.Latin1.GetString(File.ReadAllBytes(Path.Combine(f.Laluan, "sambungan.dat"))));
        Assert.DoesNotContain(Token, s.ToString());
        stor.PadamSambungan();
        Assert.Null(stor.BacaSambungan());
    }

    [Fact]
    public async Task Sambung_TanpaNamaSekolah_AtauDitolak_TidakDisimpan()
    {
        using var f = new FolderSementara();
        var stor = new StorSepadan(f.Laluan);
        foreach (var hasil in new object[] { new { ok = true, hasil = new { idPeranti = new string('b', 32), tokenPeranti = Token } }, new { ok = false, ralat = "[SAMBUNG_KOD] x" } })
        {
            using var http = new HttpClient(new Http((_, _) => Balas(hasil)));
            await Assert.ThrowsAsync<RalatSambungan>(() => PelayanSepadan.SambungAsync(http, KodApi.Baca(BuatKod(Alamat), _ => true), stor, default));
            Assert.False(stor.AdaFailSambungan);
        }
    }

    [Fact]
    public async Task Pelayan_503IalahRalatTalian_PenolakanIalahRalatDitolak_BentukPanggilanIkutKontrak()
    {
        var h = new Http((_, b) => b.Contains("Senarai") ? Balas(new { ok = false, ralat = "x" }, 503) : b.Contains("Klaim") ? Balas(new { ok = true, hasil = (object?)null }) : Balas(new { ok = false, ralat = RalatDitolak.Akses }));
        using var http = new HttpClient(h);
        var p = new PelayanSepadan(http, new(Alamat, Token, "S", "K", "P", "ujian"));
        await Assert.ThrowsAsync<RalatTalian>(() => p.SenaraiAsync(default));
        Assert.True((await Assert.ThrowsAsync<RalatDitolak>(() => p.StatusAsync(default))).AksesDitolak);
        Assert.Null(await p.KlaimAsync("t1", true, default));
        Assert.Equal("{\"mode\":\"hadir\",\"kaedah\":\"moeisJobKlaim\",\"argumen\":[\"t1\",\"" + new string('b', 32) + "\",\"verifikasi\",2,\"" + Token + "\"]}", h.Badan[^1]);
    }

    // ---------- pengawal ----------

    [Fact]
    public async Task Pengawal_MulaDikekalkanSelepasDibukaSemula_JedaTidakMenyentuhHalaman_BatalDikesan()
    {
        using var d = new Dunia();
        var s = PortalDemo.Sambungan;
        PengawalEnjin Buat() => new(d.Stor, _ => d.Portal, _ => d.Halaman);
        async Task Tunggu(Func<bool> f) { for (var i = 0; i < 400 && !f(); i++) await Task.Delay(25); Assert.True(f()); }
        using (var a = Buat())
        {
            await a.PasangAsync(s);
            await Tunggu(() => a.Gambaran.Api == KeadaanApi.Bersambung);
            Assert.Equal(KeadaanEnjin.Dijeda, a.Gambaran.Enjin);
            Assert.Equal(0, d.Halaman.Buka);
            a.Mula();
            await Tunggu(() => a.Gambaran.SelarasTerakhir is not null);
            await a.TutupAsync();
        }
        Assert.True(d.Stor.BacaTetapan().EnjinHidup);
        using var b = Buat();
        await b.PasangAsync(s);
        await Tunggu(() => b.Gambaran.SelarasTerakhir is not null);
        Assert.Equal(KeadaanSesi.Sedia, b.Gambaran.Sesi);
        d.Demo.Terputus = true; b.Segarkan();
        await Tunggu(() => b.Gambaran.Enjin == KeadaanEnjin.MenungguInternet);
        d.Demo.Terputus = false; b.Segarkan();
        await Tunggu(() => b.Gambaran.Api == KeadaanApi.Bersambung);
        d.Portal.Sebelum = _ => throw new RalatDitolak(RalatDitolak.Akses); b.Segarkan();
        await Tunggu(() => b.Gambaran.Api == KeadaanApi.Dibatalkan);
        Assert.All(new[] { K1, K2, K3 }, k => Assert.Equal(1, d.H(k).Simpanan));
        await b.TutupAsync();
    }

    [Theory]
    [InlineData(false, true, false)]   // sistem lama kekal selepas kemas kini
    [InlineData(true, true, true)]
    [InlineData(false, false, true)]   // pemasangan baharu
    public void KemasKini_MengekalkanPenggunaLama(bool sambungan, bool lama, bool jangka)
    {
        Assert.Equal(jangka, Program.PilihSepadan([], sambungan, lama));
        Assert.True(Program.PilihSepadan(["--sepadan"], sambungan, lama));
    }
}
