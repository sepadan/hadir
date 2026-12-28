namespace HadirDesktop.Sepadan;

/// <summary>
/// Log masuk idMe automatik daripada enjin 1.0.25: aliran <see cref="IdMeLoginFlow"/>, akaun DPAPI dan suis yang sama, jadi akaun yang
/// sudah disimpan terus digunakan. Kredensial hanya ditaip pada halaman rasmi idMe dan tidak pernah sampai ke portal, paparan atau log.
/// Berhenti pada OTP/CAPTCHA, frasa keselamatan yang tidak padan dan selepas dua penolakan kata laluan.
/// </summary>
public sealed class LogMasukMoeis
{
    public const int HadPenolakan = 2;
    private readonly IKredensialIdMeStore _akaun;
    private readonly IIdMeLoginSettingsStore _tetapan;
    private readonly IIdMeLoginDom _dom;
    private readonly IMarshalUi _ui;
    private readonly Action<string, string> _catat;
    private readonly SemaphoreSlim _satu = new(1, 1);
    private volatile bool _perluManusia;
    private readonly TimeProvider _masa;
    /// <summary>Sela selepas log masuk gagal bagi sebab sementara, supaya idMe tidak diminta setiap minit.</summary>
    internal static readonly TimeSpan[] Selang = [TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(15), TimeSpan.FromMinutes(30)];
    private int _gagal;
    private long _gagalPada;
    private CancellationTokenSource _henti = new();

    public IdMeLoginManager Pengurus { get; }
    /// <summary>Aliran sedang mengawal halaman; navigasinya bukan tindakan pengguna.</summary>
    public bool Berjalan => _satu.CurrentCount == 0;
    public bool Automatik => _tetapan.Baca().LoginAuto && _akaun.Ada();
    public bool PerluManusia => _perluManusia;
    /// <summary>Aplikasi akan mencuba lagi sendiri; pengguna tidak perlu log masuk.</summary>
    public bool AkanCuba => Automatik && !_perluManusia;
    private bool Menunggu => _gagal > 0 && _masa.GetElapsedTime(_gagalPada) < Selang[Math.Min(_gagal, Selang.Length) - 1];

    /// <param name="catat">(jenis, teks) untuk Aktiviti. Tiada nilai kredensial.</param>
    public LogMasukMoeis(IKredensialIdMeStore akaun, IIdMeLoginSettingsStore tetapan, PenolakanKredensialStateStore penolakan, IIdMeLoginDom dom, IMarshalUi ui, Action<string, string> catat, TimeProvider? masa = null)
    {
        _masa = masa ?? TimeProvider.System;
        (_akaun, _tetapan, _dom, _ui, _catat) = (akaun, tetapan, dom, ui, catat);
        Pengurus = new IdMeLoginManager(akaun.Ada, () => IdMeLoginFlow.JalankanAsync(dom, akaun.Baca(), tetapan.Baca().BenarkanTerusTanpaFrasa, _henti.Token),
            new PenjagaPenolakanKredensial(penolakan.Baca, penolakan.Tulis, () => HadPenolakan));
    }

    /// <summary>Paling banyak satu cubaan bagi satu pusingan enjin. Kegagalan sementara dicuba semula mengikut <see cref="Selang"/>.</summary>
    public async Task<bool> CubaAsync()
    {
        if (_perluManusia || !Automatik || Menunggu || !await _satu.WaitAsync(0)) return false;
        try
        {
            _henti = new();
            var henti = _henti.Token;
            if (!Automatik) return false; // suis dimatikan sebelum token baharu ini wujud
            _catat("info", "Log masuk MOEIS automatik.");
            // Adaptor lama menyentuh CoreWebView2 terus, jadi keseluruhan aliran berjalan pada benang UI.
            var h = await _ui.JalankanAsync(Pengurus.CubaSekaliAsync);
            if (h.Kelas == IdMeLoginSafety.KelasLogin.Berjaya) { _gagal = 0; return true; }
            if (henti.IsCancellationRequested && h.Kelas == IdMeLoginSafety.KelasLogin.Transient) return false; // dimatikan oleh pengguna
            _gagal++;
            _gagalPada = _masa.GetTimestamp();
            _perluManusia = h.Kelas == IdMeLoginSafety.KelasLogin.PerluManusia;
            _catat("amaran", h.Status switch
            {
                "kredensial-ditolak" => "idMe menolak kata laluan atau No. KP yang disimpan. Semak Akaun idMe.",
                "disekat-penolakan" => "Log masuk automatik dihentikan selepas dua penolakan. Semak Akaun idMe, kemudian tekan Cuba lagi.",
                "kunci-tidak-padan" => "Frasa keselamatan idMe tidak sama dengan yang disimpan. Tiada kata laluan ditaip. Log masuk sendiri.",
                "kunci-tiada" => "Frasa keselamatan idMe tidak dapat dibaca. Log masuk sendiri.",
                "perlu-manusia" => "idMe meminta OTP atau CAPTCHA. Log masuk sendiri.",
                "tiada-kredensial" => "Akaun idMe tidak lengkap. Lengkapkan dalam Akaun idMe.",
                "handoff-moeis-gagal" => "Log masuk idMe berjaya, tetapi halaman kehadiran MOEIS belum dapat dibuka. Dicuba semula nanti.",
                _ => "Log masuk MOEIS belum berjaya (" + h.Status + "). Dicuba semula nanti.",
            });
            return false;
        }
        finally { _satu.Release(); }
    }

    /// <summary>Suis pengguna. Mematikannya turut menghentikan cubaan yang sedang berjalan sebelum langkah seterusnya.</summary>
    public void Hidupkan(bool hidup)
    {
        var t = _tetapan.Baca();
        if (t.LoginAuto == hidup) return;
        t.LoginAuto = hidup;
        _tetapan.Simpan(t);
        if (hidup) Benarkan(); else _henti.Cancel();
        _catat("info", hidup ? "Log masuk automatik dihidupkan." : "Log masuk automatik dimatikan. Log masuk sendiri apabila sesi MOEIS tamat.");
    }

    /// <summary>Buang akaun daripada PC ini. Suis turut dimatikan supaya akaun baharu tidak digunakan tanpa pilihan pengguna.</summary>
    public void PadamAkaun() { Hidupkan(false); _akaun.Padam(); }

    /// <summary>Selepas pengguna log masuk sendiri di idMe: buka aplikasi MOEIS untuknya.</summary>
    public async Task<bool> TeruskanAsync()
    {
        if (!await _satu.WaitAsync(0)) return false;
        try { return await _ui.JalankanAsync(() => IdMeLoginFlow.HandoffSahajaAsync(_dom)); }
        catch { return false; }
        finally { _satu.Release(); }
    }

    /// <summary>Sesi sah semula, akaun ditukar atau pengguna menekan Cuba lagi.</summary>
    public void Benarkan() { _perluManusia = false; Segera(); }

    /// <summary>PC baru bangun daripada tidur: jangan tunggu baki sela.</summary>
    public void Segera() => _gagal = 0;
}
