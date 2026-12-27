namespace HadirDesktop.Sepadan;

public enum HasilPusingan { Siap, DimatikanPortal, SaluranDisekat, SesiTamat, Dijeda, MoeisTiada }

/// <param name="SesiSah">Bukti sesi MOEIS daripada pusingan ini: true atau false hanya jika halaman disemak; null jika tidak.</param>
public sealed record Ringkasan(HasilPusingan Hasil, StatusPeranti Status, IReadOnlyList<Tugasan> Senarai, bool? SesiSah = null);

/// <summary>
/// Enjin kontrak 2 (P63: MOEIS sumber utama). Pelayan memadankan nama dan memutuskan; enjin membaca halaman, menyemaknya tiga kali,
/// menulis tepat baris yang diberi, memuat semula dan melaporkan apa yang benar-benar dilihat.
/// Peraturan yang tidak boleh dilanggar:
/// - tiada Simpan tanpa `teruskan:true` bagi tuntutan ini dan halaman yang masih sama;
/// - selepas butang Simpan ditekan, tugasan TIDAK dilepaskan; hanya `berjaya` atau `tersimpan` dilaporkan;
/// - laporan ditulis ke cakera sebelum dihantar, jadi internet terputus atau PC mati tidak menyebabkan hantaran kedua.
/// </summary>
public sealed class EnjinSepadan
{
    /// <summary>Had umur bacaan sebelum dihantar (kontrak 3b).</summary>
    public static readonly TimeSpan HadBacaan = TimeSpan.FromSeconds(10);
    /// <summary>Susulan serta-merta apabila halaman berubah semasa RPC. Di bawah had tiga cubaan pelayan.</summary>
    public const int HadSusulan = 2;

    private readonly IPelayanSepadan _portal;
    private readonly IHalamanMoeis _halaman;
    private readonly StorSepadan _stor;
    private readonly string _saluran;
    private readonly Action<string, string, string> _catat;
    private readonly Action<string?> _kelasSemasa;
    private readonly TimeProvider _masa;
    private readonly Func<bool> _dijeda;
    private readonly Func<TimeSpan, Task> _tunggu;
    private readonly bool _sebenarDibuka;
    private readonly HashSet<string> _disahkanDicuba = new();
    private readonly Dictionary<string, DateTimeOffset> _dibaca = new();

    /// <param name="catat">(jenis, kelas, teks). Tiada nama murid.</param>
    public EnjinSepadan(IPelayanSepadan portal, IHalamanMoeis halaman, StorSepadan stor, string saluran, Action<string, string, string> catat,
        Action<string?>? kelasSemasa = null, Func<bool>? dijeda = null, TimeProvider? masa = null, Func<TimeSpan, Task>? tunggu = null,
        bool sebenarDibuka = BinaanSepadan.PenghantaranSebenar)
    {
        (_portal, _halaman, _stor, _saluran, _catat) = (portal, halaman, stor, saluran, catat);
        _kelasSemasa = kelasSemasa ?? (_ => { });
        _dijeda = dijeda ?? (() => false);
        _masa = masa ?? TimeProvider.System;
        _tunggu = tunggu ?? Task.Delay;
        _sebenarDibuka = sebenarDibuka;
    }

    /// <summary>Saluran ujian hanya ke simulator. Saluran sebenar hanya ke MOEIS KPM dan hanya dalam binaan yang diluluskan Owner.</summary>
    public static bool SasaranDibenarkan(string saluran, bool simulator, bool sebenarDibuka) =>
        saluran == "ujian" ? simulator : saluran == "sebenar" && !simulator && sebenarDibuka;

    private bool Dibenarkan => SasaranDibenarkan(_saluran, _halaman.Simulator, _sebenarDibuka);

    /// <exception cref="RalatTalian"/><exception cref="RalatDitolak"/>
    public async Task<Ringkasan> PusinganAsync(TimeSpan selangBaca, CancellationToken ct)
    {
        await HantarTertangguhAsync(ct);
        var status = await _portal.StatusAsync(ct);
        if (!status.Aktif) return new(HasilPusingan.DimatikanPortal, status, []);
        var senarai = await _portal.SenaraiAsync(ct);
        if (!Dibenarkan) return new(HasilPusingan.SaluranDisekat, status, senarai);

        var hasil = HasilPusingan.Siap;
        bool? sesi = null;
        try
        {
            var kerja = senarai.Where(t => t.TarikhIso == status.HariIni).ToList();
            var perlu = kerja.Where(t => t.Status is "menunggu" or "sedang_dihantar" ||
                (t.Status == "tersimpan" && !_disahkanDicuba.Contains(t.Id + "#" + t.Versi + "#" + t.Dikemaskini))).ToList();
            var ulang = kerja.Where(t => t.Status == "berjaya" && _masa.GetUtcNow() - _dibaca.GetValueOrDefault(t.Id + "#" + t.Versi) >= selangBaca).ToList();
            // Tiada kerja: sesi tetap disemak supaya paparan tidak mendakwa sesi yang sudah tamat. Tiada log masuk automatik.
            if (perlu.Count + ulang.Count > 0 && !await _halaman.SesiSahAsync(ct) && !await _halaman.MasukAsync(ct))
            {
                // Log masuk diperlukan, atau MOEIS sendiri tidak memberi halaman kehadiran (ralat pelayan, talian).
                sesi = await SesiAsync(ct);
                hasil = sesi == false ? HasilPusingan.SesiTamat : HasilPusingan.MoeisTiada;
            }
            else
            {
                foreach (var t in perlu.Concat(ulang))
                {
                    if (_dijeda()) { hasil = HasilPusingan.Dijeda; break; }
                    ct.ThrowIfCancellationRequested();
                    _kelasSemasa(t.Kelas);
                    if (t.Status == "tersimpan") await SahkanTersimpanAsync(t, ct);
                    else if (t.Status == "berjaya") { if (await UlangBacaAsync(t, ct)) await SusulAsync(t.Id, status.HariIni, ct); }
                    else if (await HantarAsync(t, ct)) await SusulAsync(t.Id, status.HariIni, ct);
                }
            }
            if (hasil is not (HasilPusingan.SesiTamat or HasilPusingan.MoeisTiada)) sesi = await SesiAsync(ct);
        }
        catch (RalatSesiTamat) { hasil = HasilPusingan.SesiTamat; }
        finally { _kelasSemasa(null); }
        return new(hasil, status, await _portal.SenaraiAsync(ct), hasil == HasilPusingan.SesiTamat ? false : sesi);
    }

    /// <summary>Umur bukti sesi yang masih diterima semasa enjin menunggu.</summary>
    public static readonly TimeSpan UsiaSesi = TimeSpan.FromMinutes(5);

    private async Task<bool?> SesiAsync(CancellationToken ct)
    {
        try { return await _halaman.BuktiSesiAsync(UsiaSesi, ct); }
        catch (Exception e) when (e is not (OperationCanceledException or RalatSesiTamat)) { return null; }
    }

    /// <summary>true: halaman berubah semasa RPC `diselaras`, jadi tugasan ini perlu disusuli serta-merta.</summary>
    private async Task<bool> HantarAsync(Tugasan t, CancellationToken ct)
    {
        var k = await _portal.KlaimAsync(t.Id, false, ct);
        if (k is null) { _catat("info", t.Kelas, "Dilangkau: sedang dikendalikan oleh PC lain atau senarai murid belum lengkap."); return false; }
        if (k.Kelas != t.Kelas || k.TarikhIso != t.TarikhIso || (k.Murid.Count == 0) != k.SemuaHadir || k.Murid.Any(m => m.Kategori.Length == 0 || m.Sebab.Length == 0))
        { await LepasAsync(k, "konfigurasi", "Tugasan dari portal tidak lengkap. Tiada apa-apa disimpan."); return false; }

        var kod = "halaman-tidak-sedia";
        KeadaanHalaman? asal, jangkaan = null;
        Rancangan r;
        HasilSimpan simpan;
        try
        {
            (asal, var buka) = await BacaSegarAsync(k.Kelas, k.TarikhIso, ct);
            if (buka == HasilBuka.KelasTiada) { await LepasAsync(k, "kelas-tidak-dipilih", "Kelas ini tidak ditemui dalam MOEIS."); return false; }
            if (asal is null) { await LepasAsync(k, kod, "Halaman MOEIS belum sedia. Dicuba semula nanti."); return false; }
            // Semakan 1/3: bacaan lapuk tidak boleh dihantar kerana portal boleh merekodnya sebagai kehadiran.
            if (!asal.SamaDengan(await _halaman.BacaAsync(ct))) { await BerubahAsync(k); return false; }
            if (_dijeda()) { await LepasAsync(k, "lapuk", "Dijeda sebelum menyimpan."); return false; }
            kod = "lapuk";
            r = await _portal.PerbaharuiAsync(k.Id, k.Ruj, asal.UntukPortal(k.Kelas, k.TarikhIso), ct);
            // Semakan 2/3: sebelum menyentuh halaman atau melapor berjaya.
            var sama = asal.SamaDengan(await _halaman.BacaAsync(ct));
            switch (r)
            {
                case { Teruskan: false, Sebab: "sepadan" }:
                    if (!sama) { await BerubahAsync(k); return false; }
                    break; // dilaporkan di luar blok ini: laporan yang gagal dihantar tidak boleh diikuti Lepas
                case { Teruskan: false, Sebab: "diselaras" }:
                    _catat("selaras", k.Kelas, "Rekod SePadan dikemas kini mengikut tanda dalam MOEIS.");
                    return !sama;
                case { Teruskan: false, Sebab: "semak" }:
                    _catat("semak", k.Kelas, "Perlu semakan pengurus. Lihat sebabnya di portal.");
                    return false;
                case { Teruskan: false, Sebab: "bacaan" }:
                    await LepasAsync(k, "halaman-tidak-sedia", "Portal tidak menerima bacaan halaman. Dicuba semula nanti.");
                    return false;
                case { Teruskan: false }:
                    await LepasAsync(k, "lapuk", "Kehadiran berubah di portal. Dibaca semula nanti.");
                    return false;
            }
            if (r.Teruskan)
            {
                var tulis = r.Tulis ?? [];
                var buang = r.Buang ?? [];
                jangkaan = asal.Selepas(tulis, buang);
                if (!sama || jangkaan is null) { await BerubahAsync(k); return false; }
                if (tulis.Count + buang.Count > 0 && !await _halaman.UbahAsync(asal, tulis, buang, ct))
                { await BerubahAsync(k, "Borang MOEIS tidak dapat diisi. Tiada apa-apa disimpan."); return false; }
                if (_dijeda() || !Dibenarkan) { await BuangBorangAsync(k); await LepasAsync(k, "lapuk", "Dijeda sebelum menyimpan."); return false; }
                ct.ThrowIfCancellationRequested();
                // Semakan 3/3 dijalankan oleh SimpanAsync dalam skrip yang sama dengan klik. Selepas ini tiada pembatalan.
            }
        }
        catch (Exception e)
        {
            // Butang Simpan belum ditekan dalam semua laluan di atas.
            await LepasAsync(k, kod, e is RalatSesiTamat ? "Sesi MOEIS tamat sebelum menyimpan." : e is OperationCanceledException ? "Dihentikan sebelum menyimpan." : "Terganggu sebelum menyimpan. Tiada apa-apa disimpan.");
            if (e is RalatSesiTamat or RalatTalian or OperationCanceledException) throw;
            return false;
        }

        if (jangkaan is null)
        {
            _dibaca[k.Id + "#" + t.Versi] = _masa.GetUtcNow();
            await LaporAsync(k, "berjaya", "Sudah sama dalam MOEIS.", asal.Baris.Count, []);
            return false;
        }

        try { simpan = await _halaman.SimpanAsync(jangkaan, CancellationToken.None); }
        catch { simpan = HasilSimpan.TidakPasti; }
        if (simpan == HasilSimpan.Berubah) { await BerubahAsync(k); return false; }
        if (simpan == HasilSimpan.TidakDitekan) { await BerubahAsync(k, "Dialog simpan MOEIS tidak muncul. Tiada apa-apa disimpan."); return false; }

        var (sah, bil, sesiTamat) = await SahkanAsync(k);
        if (sah)
        {
            await LaporAsync(k, "berjaya", "Disimpan dan disahkan selepas muat semula.", bil, (r.Tulis ?? []).Select(x => x.Ruj).ToArray());
            _dibaca[k.Id + "#" + t.Versi] = _masa.GetUtcNow();
        }
        else await LaporAsync(k, "tersimpan", "Disimpan, tetapi belum dapat disahkan selepas muat semula.", null, []);
        if (sesiTamat) throw new RalatSesiTamat();
        return false;
    }

    /// <summary>Buka dan baca. Bacaan yang mengambil masa terlalu lama (termasuk PC tidur) dibuang dan diulang sekali.</summary>
    private async Task<(KeadaanHalaman?, HasilBuka)> BacaSegarAsync(string kelas, string tarikh, CancellationToken ct)
    {
        for (var i = 0; i < 2; i++)
        {
            var buka = await _halaman.BukaAsync(kelas, tarikh, ct);
            if (buka != HasilBuka.Sedia) return (null, buka);
            var mula = _masa.GetUtcNow();
            var h = await _halaman.BacaAsync(ct);
            if (h is not { Lengkap: true } || h.Baris.Count == 0) return (null, HasilBuka.TidakSedia);
            // Pengguna boleh menukar tahun, kelas atau tarikh selepas BukaAsync: sasaran disemak pada bacaan yang akan digunakan.
            if (!h.SasaranSama(_halaman.Dibuka) || !h.Untuk(kelas, tarikh)) return (null, HasilBuka.TidakSedia);
            if (_masa.GetUtcNow() - mula <= HadBacaan) return (h, HasilBuka.Sedia);
        }
        return (null, HasilBuka.TidakSedia);
    }

    private async Task<(bool Sah, int? Bil, bool SesiTamat)> SahkanAsync(Tuntutan k)
    {
        for (var i = 0; i < 2; i++)
        {
            try
            {
                var (h, _) = await BacaSegarAsync(k.Kelas, k.TarikhIso, CancellationToken.None);
                if (h is not null) return (h.Disahkan && SamaTepat(h, k.Murid), h.Baris.Count, false);
            }
            catch (RalatSesiTamat) { return (false, null, true); }
            catch { /* cuba sekali lagi; kemudian tersimpan */ }
            await _tunggu(TimeSpan.FromSeconds(3));
        }
        return (false, null, false);
    }

    /// <summary>Semua tanda pada halaman sama tepat dengan senarai tuntutan: tiada kurang, tiada lebih.</summary>
    internal static bool SamaTepat(KeadaanHalaman h, IReadOnlyList<TandaMurid> murid)
    {
        static string Rata(string s) => string.Join(' ', s.ToUpperInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        static string Kunci(string nama, string kategori, string sebab) => PadananNama.Norm(nama) + "|" + Rata(kategori) + "|" + Rata(sebab);
        return h.Baris.Where(b => b.Kategori.Length > 0).Select(b => Kunci(b.Nama, b.Kategori, b.Sebab)).Order(StringComparer.Ordinal)
            .SequenceEqual(murid.Select(m => Kunci(m.Nama, m.Kategori, m.Sebab)).Order(StringComparer.Ordinal));
    }

    private async Task<bool> UlangBacaAsync(Tugasan t, CancellationToken ct)
    {
        var (asal, _) = await BacaSegarAsync(t.Kelas, t.TarikhIso, ct);
        if (asal is null || !asal.SamaDengan(await _halaman.BacaAsync(ct))) { _catat("info", t.Kelas, "Halaman MOEIS berubah atau belum sedia semasa semakan. Dibaca semula nanti."); return false; }
        var hasil = await _portal.BacaAsync(t.Id, t.Versi, asal.UntukPortal(t.Kelas, t.TarikhIso), ct);
        if (hasil is "sepadan" or "diselaras" or "semak") _dibaca[t.Id + "#" + t.Versi] = _masa.GetUtcNow();
        if (hasil == "diselaras") _catat("selaras", t.Kelas, "Perubahan manual dalam MOEIS diikuti oleh SePadan.");
        if (hasil == "semak") _catat("semak", t.Kelas, "Perlu semakan pengurus. Lihat sebabnya di portal.");
        return hasil == "diselaras" && !asal.SamaDengan(await _halaman.BacaAsync(ct));
    }

    private async Task SusulAsync(string id, string hari, CancellationToken ct)
    {
        for (var i = 0; i < HadSusulan; i++)
        {
            var t = (await _portal.SenaraiAsync(ct)).FirstOrDefault(x => x.Id == id && x.TarikhIso == hari);
            var lagi = t?.Status switch { "menunggu" => await HantarAsync(t, ct), "berjaya" => await UlangBacaAsync(t, ct), _ => false };
            if (!lagi) return;
        }
    }

    /// <summary>Kelas yang pernah disimpan tetapi belum disahkan: BACA sahaja. Tidak pernah menyimpan semula.</summary>
    private async Task SahkanTersimpanAsync(Tugasan t, CancellationToken ct)
    {
        var k = await _portal.KlaimAsync(t.Id, true, ct);
        if (k is null) return;
        var (sah, bil, sesiTamat) = await SahkanAsync(k);
        if (sah) await LaporAsync(k, "berjaya", "Simpanan terdahulu disahkan.", bil, []);
        else
        {
            await LepasAsync(k, "halaman-tidak-sedia", "Simpanan terdahulu masih belum dapat disahkan. Semak kelas ini dalam MOEIS.");
            if (sesiTamat) throw new RalatSesiTamat();
            var kini = (await _portal.SenaraiAsync(ct)).FirstOrDefault(x => x.Id == t.Id);
            if (kini is not null) _disahkanDicuba.Add(kini.Id + "#" + kini.Versi + "#" + kini.Dikemaskini);
        }
    }

    private async Task BerubahAsync(Tuntutan k, string teks = "Halaman MOEIS berubah semasa PC bekerja. Tiada apa-apa disimpan.")
    {
        await BuangBorangAsync(k);
        await LepasAsync(k, "halaman-berubah", teks);
    }

    private async Task BuangBorangAsync(Tuntutan k)
    {
        try { await _halaman.BukaAsync(k.Kelas, k.TarikhIso, CancellationToken.None); }
        catch { /* halaman dimuat semula pada pusingan berikutnya juga */ }
    }

    private async Task LepasAsync(Tuntutan k, string kod, string teks)
    {
        _catat(kod is "halaman-berubah" or "kelas-tidak-dipilih" ? "gagal" : "info", k.Kelas, teks);
        try { await _portal.LepasAsync(k.Id, k.Ruj, kod, CancellationToken.None); }
        catch (Exception e) when (e is RalatTalian or RalatDitolak) { /* PC sama boleh menuntut semula; pajakan luput selepas 15 minit */ }
    }

    private async Task LaporAsync(Tuntutan k, string keputusan, string teks, int? bil, string[] ditulis)
    {
        var l = new LaporanTertangguh(k.Id, keputusan, teks, bil, k.Ruj, ditulis, k.TarikhIso);
        _stor.SimpanLaporan([.. _stor.BacaLaporan().Where(x => x.Id != l.Id), l]);
        _catat(keputusan == "berjaya" ? "berjaya" : "amaran", k.Kelas, teks);
        for (var i = 1; ; i++)
        {
            try { await HantarLaporanAsync(l, CancellationToken.None); return; }
            catch (RalatTalian) when (i < 3) { await _tunggu(TimeSpan.FromSeconds(2 * i)); }
            catch (RalatTalian) { _catat("amaran", k.Kelas, "Laporan belum sampai ke portal. Dihantar semula apabila internet kembali."); throw; }
        }
    }

    private async Task HantarTertangguhAsync(CancellationToken ct)
    {
        foreach (var l in _stor.BacaLaporan()) await HantarLaporanAsync(l, ct);
    }

    private async Task HantarLaporanAsync(LaporanTertangguh l, CancellationToken ct)
    {
        try { await _portal.SelesaiAsync(l, ct); }
        // Ditolak: tuntutan sudah diambil alih atau tarikh berlalu. Portal menyimpan keadaan sebenar; laporan ini tidak lagi berguna.
        catch (RalatDitolak e) when (!e.AksesDitolak) { _catat("amaran", "", "Portal menolak laporan lama. Semak status kelas di portal."); }
        _stor.SimpanLaporan(_stor.BacaLaporan().Where(x => x.Tuntutan != l.Tuntutan).ToArray());
    }
}
