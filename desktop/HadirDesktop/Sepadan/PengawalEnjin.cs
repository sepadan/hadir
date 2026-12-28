using System.Net.NetworkInformation;

namespace HadirDesktop.Sepadan;

public enum KeadaanApi { Belum, Menyambung, Bersambung, Terputus, Dibatalkan }
public enum KeadaanSesi { Belum, Menyemak, Sedia, Tamat }
public enum KeadaanEnjin { Dijeda, Menunggu, Menyelaras, MenungguInternet, MenungguSesi, DimatikanPortal, Disekat, MenungguMoeis, Separa }

public sealed record Aktiviti(DateTimeOffset Masa, string Jenis, string Kelas, string Teks);

/// <summary>Gambaran penuh untuk paparan. Tiada token, kod, nama murid atau maklumat log masuk.</summary>
public sealed record Gambaran(KeadaanApi Api, KeadaanSesi Sesi, KeadaanEnjin Enjin, string? KelasSemasa, StatusPeranti? Status,
    IReadOnlyList<Tugasan> Kelas, DateTimeOffset? SelarasTerakhir, DateTimeOffset? CubaSemula, int LaporanTertangguh,
    bool MoeisTiada = false, DateTimeOffset? MoeisCuba = null, int Tertangguh = 0);

/// <summary>Menjalankan pusingan satu demi satu: mula, jeda, selaras sekarang, undur apabila internet terputus dan sambung semula sendiri.</summary>
public sealed class PengawalEnjin : IDisposable
{
    private readonly StorSepadan _stor;
    private readonly Func<Sambungan, IPelayanSepadan> _portal;
    private readonly Func<Sambungan, IHalamanMoeis> _halaman;
    private readonly TimeProvider _masa;
    private readonly bool _sebenarDibuka;
    private readonly object _kunci = new();
    private readonly List<Aktiviti> _aktiviti = new();
    private readonly SemaphoreSlim _bangun = new(0, 1);
    private readonly SemaphoreSlim _satu = new(1, 1);
    private CancellationTokenSource? _gelung;
    private EnjinSepadan? _enjin;
    private IHalamanMoeis? _halamanAktif;
    private volatile bool _hidup;
    private volatile bool _paksaBaca;
    private bool _maklumSesi, _maklumMoeis;
    private int _gagalTalian;
    private readonly Func<bool> _masukSendiri;
    /// <summary>Sela sebelum MOEIS dibuka semula selepas ia didapati tidak tersedia. Portal tetap disemak pada selang biasa.</summary>
    internal static readonly TimeSpan[] SelangMoeis = [TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(15)];
    private int _gagalMoeis;
    // Jam berjalan, bukan jam dinding: pembetulan masa Windows tidak memanjangkan penantian.
    private long _moeisGagalPada;
    private volatile bool _moeisSekarang = true;
    private TimeSpan BakiMoeis => _gagalMoeis == 0 ? TimeSpan.Zero : SelangMoeis[Math.Min(_gagalMoeis, SelangMoeis.Length) - 1] - _masa.GetElapsedTime(_moeisGagalPada);
    /// <summary>Ujian sahaja: pengganti semua penantian, supaya gelung penuh dan pengesahan berjalan dengan jam maya.</summary>
    internal Func<TimeSpan, CancellationToken, Task>? Tunggu;
    private Gambaran _g = new(KeadaanApi.Belum, KeadaanSesi.Belum, KeadaanEnjin.Dijeda, null, null, [], null, null, 0);

    public event Action? Berubah;
    /// <summary>(tajuk, teks) untuk notifikasi dulang.</summary>
    public event Action<string, string>? Makluman;

    public PengawalEnjin(StorSepadan stor, Func<Sambungan, IPelayanSepadan> portal, Func<Sambungan, IHalamanMoeis> halaman, TimeProvider? masa = null,
        bool sebenarDibuka = BinaanSepadan.PenghantaranSebenar, Func<bool>? masukSendiri = null)
    {
        _masukSendiri = masukSendiri ?? (() => false);
        (_stor, _portal, _halaman, _masa, _sebenarDibuka) = (stor, portal, halaman, masa ?? TimeProvider.System, sebenarDibuka);
        NetworkChange.NetworkAvailabilityChanged += RangkaianBerubah;
    }

    public Gambaran Gambaran { get { lock (_kunci) return _g; } }
    public IReadOnlyList<Aktiviti> Aktiviti { get { lock (_kunci) return _aktiviti.ToArray(); } }
    public Sambungan? Sambungan { get; private set; }
    public bool Hidup => _hidup;

    private void RangkaianBerubah(object? s, NetworkAvailabilityEventArgs e) { if (e.IsAvailable) Segarkan(); }
    private void Bangunkan() { try { _bangun.Release(); } catch (SemaphoreFullException) { } }

    private void Tukar(Func<Gambaran, Gambaran> f)
    {
        lock (_kunci) { var b = f(_g); if (b == _g) return; _g = b; }
        Berubah?.Invoke();
    }

    public void Catat(string jenis, string kelas, string teks)
    {
        lock (_kunci)
        {
            // Mesej sama berturut-turut (contohnya internet terputus setiap minit) tidak memenuhkan sejarah.
            if (_aktiviti.Count > 0 && _aktiviti[0] is var a && a.Jenis == jenis && a.Kelas == kelas && a.Teks == teks) _aktiviti[0] = a with { Masa = _masa.GetLocalNow() };
            else _aktiviti.Insert(0, new(_masa.GetLocalNow(), jenis, kelas, teks));
            if (_aktiviti.Count > 300) _aktiviti.RemoveAt(300);
        }
        Berubah?.Invoke();
    }

    /// <summary>Dipanggil semasa aplikasi dibuka dan selepas kod API diterima.</summary>
    public async Task PasangAsync(Sambungan? s)
    {
        await PutusGelungAsync();
        Sambungan = s;
        _enjin = null;
        _halamanAktif = null;
        _gagalTalian = 0;
        _maklumSesi = _maklumMoeis = false;
        (_gagalMoeis, _moeisSekarang) = (0, true);
        if (s is null)
        {
            _hidup = false;
            Tukar(_ => new(KeadaanApi.Belum, KeadaanSesi.Belum, KeadaanEnjin.Dijeda, null, null, [], null, null, 0));
            return;
        }
        _halamanAktif = _halaman(s);
        _enjin = new EnjinSepadan(_portal(s), _halamanAktif, _stor, s.Saluran, Catat, k => Tukar(g => g with { KelasSemasa = k }), () => !_hidup, _masa, t => Tunggu?.Invoke(t, CancellationToken.None) ?? Task.Delay(t), sebenarDibuka: _sebenarDibuka);
        _hidup = _stor.BacaTetapan().EnjinHidup;
        Tukar(_ => new(KeadaanApi.Menyambung, KeadaanSesi.Belum, _hidup ? KeadaanEnjin.Menunggu : KeadaanEnjin.Dijeda, null, null, [], null, null, _stor.BacaLaporan().Count));
        _gelung = new CancellationTokenSource();
        _ = GelungAsync(_gelung.Token);
    }

    public void Mula()
    {
        if (Sambungan is null) return;
        _hidup = true;
        _stor.SimpanTetapan(_stor.BacaTetapan() with { EnjinHidup = true });
        _moeisSekarang = true;
        Catat("info", "", "Enjin dimulakan.");
        Tukar(g => g with { Enjin = KeadaanEnjin.Menunggu });
        Bangunkan();
    }

    /// <summary>Kelas yang butang Simpannya sudah ditekan tetap disahkan dan dilaporkan; kelas lain berhenti serta-merta.</summary>
    public void Jeda()
    {
        _hidup = false;
        _stor.SimpanTetapan(_stor.BacaTetapan() with { EnjinHidup = false });
        Catat("info", "", "Enjin dijeda.");
        Tukar(g => g with { Enjin = KeadaanEnjin.Dijeda });
    }

    /// <summary>Selaras semua kelas sekarang, termasuk membaca semula kelas yang sudah selesai. Memulakan enjin jika dijeda.</summary>
    public void SelarasSekarang()
    {
        if (Sambungan is null) return;
        _paksaBaca = true;
        if (!_hidup) Mula(); else Segarkan();
    }

    /// <summary>Jalankan pusingan seterusnya sekarang, termasuk mencuba MOEIS semula, tanpa mengubah Mula atau Jeda.</summary>
    public void Segarkan() { _moeisSekarang = true; Bangunkan(); }

    /// <summary>Dipanggil selepas pengguna selesai log masuk atau membuka halaman MOEIS.</summary>
    public async Task SemakSesiAsync()
    {
        if (_halamanAktif is not { } h) return;
        var lama = Gambaran.Sesi;
        if (!await _satu.WaitAsync(0)) return; // enjin sedang menggunakan halaman dan akan melaporkan sesi sendiri
        try { Tukar(g => g with { Sesi = KeadaanSesi.Menyemak }); 
            await h.SesiSahAsync(CancellationToken.None); // buka halaman kehadiran jika perlu
            var sah = await h.BuktiSesiAsync(TimeSpan.FromSeconds(10), CancellationToken.None);
            if (sah is { } s) SetSesi(s); else Tukar(g => g with { Sesi = KeadaanSesi.Belum, MoeisTiada = true });
        }
        // Semakan gagal bukan bukti: Sedia yang lama tidak dipulihkan.
        catch { Tukar(g => g with { Sesi = lama == KeadaanSesi.Tamat ? lama : KeadaanSesi.Belum }); }
        finally { _satu.Release(); }
        if (Gambaran.Sesi == KeadaanSesi.Sedia && lama != KeadaanSesi.Sedia) { Catat("info", "", "Sesi MOEIS sedia."); Segarkan(); }
    }

    private void SetSesi(bool sah)
    {
        if (sah) _maklumSesi = false;
        Tukar(g => g with { Sesi = sah ? KeadaanSesi.Sedia : KeadaanSesi.Tamat, MoeisTiada = false });
    }

    private async Task GelungAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TimeSpan tunggu;
            try
            {
                await _satu.WaitAsync(ct);
                try { tunggu = await SekaliAsync(ct); }
                finally { _satu.Release(); }
                Tukar(g => g with { CubaSemula = _masa.GetLocalNow() + tunggu });
                await (Tunggu?.Invoke(tunggu, ct) ?? _bangun.WaitAsync(tunggu, ct));
            }
            catch (OperationCanceledException) { return; }
        }
    }

    /// <summary>Satu pusingan. Enjin dijeda: status portal sahaja dibaca; halaman MOEIS tidak disentuh.</summary>
    internal async Task<TimeSpan> SekaliAsync(CancellationToken ct)
    {
        var t = _stor.BacaTetapan();
        var biasa = TimeSpan.FromSeconds(Math.Clamp(t.SelangSaat, 30, 900));
        try
        {
            if (!_hidup)
            {
                var p = _portal(Sambungan!);
                var st = await p.StatusAsync(ct);
                var ls = st.Aktif ? await p.SenaraiAsync(ct) : [];
                TalianPulih();
                Tukar(g => g with { Api = KeadaanApi.Bersambung, Status = st, Kelas = ls, Enjin = _hidup ? g.Enjin : KeadaanEnjin.Dijeda });
                return biasa;
            }
            var paksa = _paksaBaca;
            _paksaBaca = false;
            var sentuh = _moeisSekarang || BakiMoeis <= TimeSpan.Zero;
            _moeisSekarang = false;
            if (sentuh) Tukar(g => g with { Enjin = KeadaanEnjin.Menyelaras });
            var r = await _enjin!.PusinganAsync(paksa ? TimeSpan.Zero : TimeSpan.FromMinutes(Math.Clamp(t.BacaSemulaMinit, 5, 240)), ct, sentuh);
            TalianPulih();
            // Paparan sesi berubah hanya dengan bukti daripada pusingan ini.
            if (r.SesiSah is { } sah) SetSesi(sah);
            else Tukar(g => g.Sesi == KeadaanSesi.Sedia ? g with { Sesi = KeadaanSesi.Belum } : g);
            // Semasa log masuk automatik masih akan dicuba, pengguna tidak dipanggil.
            if (r.Hasil == HasilPusingan.SesiTamat && !_maklumSesi && !_masukSendiri())
            {
                _maklumSesi = true;
                Catat("amaran", "", "Sesi MOEIS tamat. Enjin menunggu log masuk semula.");
                Makluman?.Invoke("Log masuk MOEIS diperlukan", "Sesi MOEIS tamat. Buka HADIR Desktop dan log masuk semula.");
            }
            var tiada = r.Hasil == HasilPusingan.MoeisTiada;
            if (tiada && sentuh)
            {
                _gagalMoeis++;
                _moeisGagalPada = _masa.GetTimestamp();
                var cuba = _masa.GetLocalNow() + SelangMoeis[Math.Min(_gagalMoeis, SelangMoeis.Length) - 1];
                Tukar(g => g with { MoeisCuba = cuba });
                if (!_maklumMoeis) Catat("amaran", "", TeksMoeisTiada);
                _maklumMoeis = true;
            }
            else if (r.Hasil is HasilPusingan.Siap or HasilPusingan.Separa)
            {
                if (_maklumMoeis) Catat("info", "", "MOEIS tersedia semula. Penyelarasan disambung.");
                (_gagalMoeis, _maklumMoeis) = (0, false);
            }
            Tukar(g => g with
            {
                Api = KeadaanApi.Bersambung, Status = r.Status, Kelas = r.Senarai, LaporanTertangguh = _stor.BacaLaporan().Count,
                MoeisTiada = tiada, MoeisCuba = tiada ? g.MoeisCuba : null, Tertangguh = r.Tertangguh,
                SelarasTerakhir = r.Hasil == HasilPusingan.Siap ? _masa.GetLocalNow() : g.SelarasTerakhir,
                Enjin = !_hidup ? KeadaanEnjin.Dijeda : r.Hasil switch
                {
                    HasilPusingan.SesiTamat => KeadaanEnjin.MenungguSesi,
                    HasilPusingan.DimatikanPortal => KeadaanEnjin.DimatikanPortal,
                    HasilPusingan.SaluranDisekat => KeadaanEnjin.Disekat,
                    HasilPusingan.Dijeda => KeadaanEnjin.Dijeda,
                    HasilPusingan.MoeisTiada => KeadaanEnjin.MenungguMoeis,
                    HasilPusingan.Separa => KeadaanEnjin.Separa,
                    _ => KeadaanEnjin.Menunggu,
                },
            });
            // MOEIS dicuba pada masa yang dipaparkan, walaupun portal disemak lebih jarang daripada itu.
            return tiada && BakiMoeis is var baki && baki < biasa ? (baki > TimeSpan.FromSeconds(1) ? baki : TimeSpan.FromSeconds(1)) : biasa;
        }
        catch (RalatTalian)
        {
            if (_gagalTalian++ == 0) Catat("amaran", "", "Portal tidak dapat dihubungi. Enjin menyambung semula sendiri.");
            Tukar(g => g with { Api = KeadaanApi.Terputus, Enjin = _hidup ? KeadaanEnjin.MenungguInternet : KeadaanEnjin.Dijeda, LaporanTertangguh = _stor.BacaLaporan().Count });
            return TimeSpan.FromSeconds(Math.Min(300, 5 * Math.Pow(2, Math.Min(_gagalTalian - 1, 6))));
        }
        catch (RalatDitolak e) when (e.AksesDitolak)
        {
            // Mod mati dilaporkan melalui StatusAsync; penolakan di sini bermaksud peranti dibatalkan (atau mod baru sahaja ditukar).
            if (await MasihSahAsync(ct)) return TimeSpan.FromSeconds(5);
            if (Gambaran.Api != KeadaanApi.Dibatalkan)
            {
                Catat("gagal", "", "Akses peranti ini dibatalkan di portal. Jana kod API baharu untuk menyambung semula.");
                Makluman?.Invoke("Sambungan dibatalkan", "Akses PC ini dibatalkan di portal SePadan.");
            }
            Tukar(g => g with { Api = KeadaanApi.Dibatalkan, Enjin = KeadaanEnjin.Disekat, Kelas = [] });
            return TimeSpan.FromMinutes(5);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            Catat("gagal", "", "Pusingan terganggu (" + (e is RalatDitolak ? "portal menolak permintaan" : e.GetType().Name) + "). Dicuba semula.");
            Tukar(g => g with { Enjin = _hidup ? KeadaanEnjin.Menunggu : KeadaanEnjin.Dijeda });
            return biasa;
        }
    }

    public const string TeksMoeisTiada = "Perkhidmatan MOEIS tidak tersedia buat sementara waktu. Penyelarasan akan disambung semula secara automatik.";

    private async Task<bool> MasihSahAsync(CancellationToken ct)
    {
        try { await _portal(Sambungan!).StatusAsync(ct); return true; }
        catch (RalatDitolak) { return false; }
        catch (RalatTalian) { return true; }
    }

    private void TalianPulih()
    {
        if (_gagalTalian > 0) Catat("info", "", "Sambungan portal pulih.");
        _gagalTalian = 0;
    }

    public async Task PutuskanAsync()
    {
        await PasangAsync(null);
        _stor.PadamSambungan();
        _stor.SimpanTetapan(_stor.BacaTetapan() with { EnjinHidup = false });
        Catat("info", "", "Sambungan dibuang daripada PC ini.");
    }

    private async Task PutusGelungAsync()
    {
        _gelung?.Cancel();
        _gelung = null;
        // Tunggu kelas semasa selesai disahkan dan dilaporkan.
        if (await _satu.WaitAsync(TimeSpan.FromSeconds(60))) _satu.Release();
    }

    /// <summary>Tutup aplikasi: tetapan EnjinHidup dikekalkan supaya enjin bersambung semula apabila dibuka.</summary>
    public Task TutupAsync() { _hidup = false; return PutusGelungAsync(); }

    public void Dispose()
    {
        NetworkChange.NetworkAvailabilityChanged -= RangkaianBerubah;
        _gelung?.Cancel();
    }
}
