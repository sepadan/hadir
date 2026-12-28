namespace HadirDesktop.Sepadan;

/// <summary>Separa: sesi sah tetapi sekurang-kurangnya satu kelas belum selesai dibaca, disimpan atau disahkan.</summary>
public enum HasilPusingan { Siap, Separa, DimatikanPortal, SaluranDisekat, SesiTamat, Dijeda, MoeisTiada }

/// <param name="Tertangguh">Bilangan kelas yang belum selesai, termasuk simpanan yang menunggu masa untuk disahkan semula.</param>
/// <param name="SesiSah">Bukti sesi MOEIS daripada pusingan ini: true atau false hanya jika halaman disemak; null jika tidak.</param>
public sealed record Ringkasan(HasilPusingan Hasil, StatusPeranti Status, IReadOnlyList<Tugasan> Senarai, bool? SesiSah = null, int Tertangguh = 0);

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
    /// <summary>Sela sebelum kelas `tersimpan` yang gagal disahkan dibaca semula.</summary>
    internal static readonly TimeSpan[] SelangSahkan = [TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(15)];
    private readonly Dictionary<string, (int Kali, long Pada)> _gagalSahkan = new();
    private readonly Dictionary<string, DateTimeOffset> _dibaca = new();
    // Pusingan semasa sahaja.
    // Benar sehingga kelas semasa terbukti selesai: laluan keluar yang baharu tidak boleh didakwa lengkap.
    private bool _tangguh;
    private Exception? _henti;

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

    /// <param name="sentuhMoeis">false semasa menunggu MOEIS dibuka semula: laporan tertangguh dan status portal sahaja.</param>
    /// <exception cref="RalatTalian"/><exception cref="RalatDitolak"/>
    public async Task<Ringkasan> PusinganAsync(TimeSpan selangBaca, CancellationToken ct, bool sentuhMoeis = true)
    {
        await HantarTertangguhAsync(ct);
        var status = await _portal.StatusAsync(ct);
        if (!status.Aktif) return new(HasilPusingan.DimatikanPortal, status, []);
        var senarai = await _portal.SenaraiAsync(ct);
        if (!Dibenarkan) return new(HasilPusingan.SaluranDisekat, status, senarai);
        if (!sentuhMoeis) return new(HasilPusingan.MoeisTiada, status, senarai);
        _henti = null;
        var tertangguh = 0;

        var hasil = HasilPusingan.Siap;
        bool? sesi = null;
        try
        {
            var kerja = senarai.Where(t => t.TarikhIso == status.HariIni).ToList();
            // Belum disahkan dan belum tiba masa dibaca semula: tidak disentuh, tetapi tetap dikira belum selesai.
            var tunda = kerja.Where(t => t.Status == "tersimpan" && selangBaca > TimeSpan.Zero && !MasaSahkan(t.Id)).ToList();
            tertangguh = tunda.Count;
            var perlu = kerja.Where(t => t.Status is "menunggu" or "sedang_dihantar" or "tersimpan").Except(tunda).ToList();
            var ulang = kerja.Where(t => t.Status == "berjaya" && _masa.GetUtcNow() - _dibaca.GetValueOrDefault(t.Id + "#" + t.Versi) >= selangBaca).ToList();
            var ada = perlu.Count + ulang.Count > 0;
            if (ada && !await _halaman.SesiSahAsync(ct))
            {
                // Log masuk hanya dengan bukti bahawa ia diperlukan. Jika MOEIS ditutup, log masuk semula tidak membantu.
                var bukti = await SesiAsync(UsiaSesi, ct);
                if (bukti is null) throw new RalatMoeisTiada();
                if (bukti == false && !await _halaman.MasukAsync(ct)) await PastikanSesiAsync(UsiaSesi, ct);
            }
            foreach (var t in perlu.Concat(ulang))
            {
                if (_dijeda()) { hasil = HasilPusingan.Dijeda; break; }
                ct.ThrowIfCancellationRequested();
                _kelasSemasa(t.Kelas);
                _tangguh = true;
                if (t.Status == "tersimpan") await SahkanTersimpanAsync(t, ct);
                else if (t.Status == "berjaya") { if (await UlangBacaAsync(t, ct)) await SusulAsync(t.Id, status.HariIni, ct); }
                else if (await HantarAsync(t, ct)) await SusulAsync(t.Id, status.HariIni, ct);
                if (_henti is not null) throw _henti;
                if (_tangguh) tertangguh++;
            }
            sesi = await SesiAsync(UsiaSesi, ct);
            // Tiada kerja: halaman ralat yang masih terbuka dimuat semula supaya PC tahu MOEIS sudah dibuka. Tiada log masuk automatik.
            if (!ada && sesi is null)
            {
                try { await _halaman.SesiSahAsync(ct); } catch (Exception e) when (e is not OperationCanceledException) { }
                if ((sesi = await SesiAsync(UsiaSesi, ct)) is null) hasil = HasilPusingan.MoeisTiada;
            }
            if (hasil == HasilPusingan.Siap && tertangguh > 0) hasil = HasilPusingan.Separa;
        }
        catch (RalatSesiTamat) { hasil = HasilPusingan.SesiTamat; }
        catch (RalatMoeisTiada) { hasil = HasilPusingan.MoeisTiada; }
        finally { _kelasSemasa(null); }
        return new(hasil, status, await _portal.SenaraiAsync(ct), hasil == HasilPusingan.SesiTamat ? false : sesi, hasil == HasilPusingan.Separa ? tertangguh : 0);
    }

    private bool MasaSahkan(string id) => !_gagalSahkan.TryGetValue(id, out var g) ||
        _masa.GetElapsedTime(g.Pada) >= SelangSahkan[Math.Min(g.Kali, SelangSahkan.Length) - 1];

    /// <summary>Umur bukti sesi yang masih diterima semasa enjin menunggu.</summary>
    public static readonly TimeSpan UsiaSesi = TimeSpan.FromMinutes(5);

    private async Task<bool?> SesiAsync(TimeSpan usia, CancellationToken ct)
    {
        try { return await _halaman.BuktiSesiAsync(usia, ct); }
        catch (Exception e) when (e is not (OperationCanceledException or RalatSesiTamat)) { return null; }
    }

    /// <exception cref="RalatSesiTamat"/><exception cref="RalatMoeisTiada"/>
    private async Task PastikanSesiAsync(TimeSpan usia, CancellationToken ct)
    {
        var bukti = await SesiAsync(usia, ct);
        if (bukti is null) throw new RalatMoeisTiada();
        if (bukti == false) throw new RalatSesiTamat();
    }

    /// <summary>
    /// Kelas tidak dapat dibuka: tanya pelayan sekarang. MOEIS yang ditutup di tengah pusingan menghentikan pusingan; kelas lain tidak dicuba
    /// satu demi satu. Jika sesi masih sah, hanya kelas ini ditangguhkan.
    /// </summary>
    private async Task<(KeadaanHalaman?, HasilBuka)> TidakSediaAsync(CancellationToken ct)
    {
        await PastikanSesiAsync(TimeSpan.Zero, ct);
        return (null, HasilBuka.TidakSedia);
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
                    return _tangguh = !sama;
                case { Teruskan: false, Sebab: "semak" }:
                    _tangguh = false; // keputusan pengurus; tiada kerja lagi untuk PC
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
            await LepasAsync(k, kod, e is RalatSesiTamat ? "Sesi MOEIS tamat sebelum menyimpan." : e is RalatMoeisTiada ? TeksTiada : e is OperationCanceledException ? "Dihentikan sebelum menyimpan." : "Terganggu sebelum menyimpan. Tiada apa-apa disimpan.");
            if (e is RalatSesiTamat or RalatMoeisTiada or RalatTalian or OperationCanceledException) throw;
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

        var (sah, bil, henti) = await SahkanAsync(k);
        if (sah)
        {
            await LaporAsync(k, "berjaya", "Disimpan dan disahkan selepas muat semula.", bil, (r.Tulis ?? []).Select(x => x.Ruj).ToArray());
            _dibaca[k.Id + "#" + t.Versi] = _masa.GetUtcNow();
        }
        else { _gagalSahkan.Remove(k.Id); await LaporAsync(k, "tersimpan", "Disimpan, tetapi belum dapat disahkan selepas muat semula.", null, []); }
        if (henti is not null) throw henti;
        return false;
    }

    /// <summary>Buka dan baca. Bacaan yang mengambil masa terlalu lama (termasuk PC tidur) dibuang dan diulang sekali.</summary>
    private async Task<(KeadaanHalaman?, HasilBuka)> BacaSegarAsync(string kelas, string tarikh, CancellationToken ct)
    {
        for (var i = 0; i < 2; i++)
        {
            var buka = await _halaman.BukaAsync(kelas, tarikh, ct);
            if (buka == HasilBuka.TidakSedia) return await TidakSediaAsync(ct);
            if (buka != HasilBuka.Sedia) return (null, buka);
            var mula = _masa.GetUtcNow();
            var h = await _halaman.BacaAsync(ct);
            if (h is not { Lengkap: true } || h.Baris.Count == 0) return await TidakSediaAsync(ct);
            // Pengguna boleh menukar tahun, kelas atau tarikh selepas BukaAsync: sasaran disemak pada bacaan yang akan digunakan.
            if (!h.SasaranSama(_halaman.Dibuka) || !h.Untuk(kelas, tarikh)) return (null, HasilBuka.TidakSedia);
            if (_masa.GetUtcNow() - mula <= HadBacaan) return (h, HasilBuka.Sedia);
        }
        return (null, HasilBuka.TidakSedia);
    }

    /// <returns>Henti: sesi tamat atau MOEIS tidak tersedia, dilontar oleh pemanggil selepas keputusan kelas ini dilaporkan.</returns>
    private async Task<(bool Sah, int? Bil, Exception? Henti)> SahkanAsync(Tuntutan k)
    {
        Exception? henti = null;
        for (var i = 0; i < 2; i++)
        {
            henti = null;
            try
            {
                var (h, _) = await BacaSegarAsync(k.Kelas, k.TarikhIso, CancellationToken.None);
                if (h is not null) return (h.Disahkan && SamaTepat(h, k.Murid), h.Baris.Count, null);
            }
            catch (RalatSesiTamat e) { return (false, null, e); }
            catch (RalatMoeisTiada e) { henti = e; }
            catch { /* cuba sekali lagi; kemudian tersimpan */ }
            await _tunggu(TimeSpan.FromSeconds(3));
        }
        return (false, null, henti);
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
        if (hasil is "sepadan" or "diselaras" or "semak") { _tangguh = false; _dibaca[t.Id + "#" + t.Versi] = _masa.GetUtcNow(); }
        if (hasil == "diselaras") _catat("selaras", t.Kelas, "Perubahan manual dalam MOEIS diikuti oleh SePadan.");
        if (hasil == "semak") _catat("semak", t.Kelas, "Perlu semakan pengurus. Lihat sebabnya di portal.");
        if (hasil != "diselaras") return false;
        return _tangguh = !asal.SamaDengan(await _halaman.BacaAsync(ct));
    }

    private async Task SusulAsync(string id, string hari, CancellationToken ct)
    {
        for (var i = 0; i < HadSusulan; i++)
        {
            var t = (await _portal.SenaraiAsync(ct)).FirstOrDefault(x => x.Id == id && x.TarikhIso == hari);
            if (t?.Status is "semakan_manual" or "gagal") _tangguh = false;
            var lagi = t?.Status switch { "menunggu" => await HantarAsync(t, ct), "berjaya" => await UlangBacaAsync(t, ct), _ => false };
            if (!lagi) return;
        }
    }

    /// <summary>Kelas yang pernah disimpan tetapi belum disahkan: BACA sahaja. Tidak pernah menyimpan semula.</summary>
    private async Task SahkanTersimpanAsync(Tugasan t, CancellationToken ct)
    {
        var k = await _portal.KlaimAsync(t.Id, true, ct);
        if (k is null) return;
        var (sah, bil, henti) = await SahkanAsync(k);
        if (sah) await LaporAsync(k, "berjaya", "Simpanan terdahulu disahkan.", bil, []);
        else
        {
            await LepasAsync(k, "halaman-tidak-sedia", "Simpanan terdahulu masih belum dapat disahkan. Semak kelas ini dalam MOEIS.");
            // Belum benar-benar disemak: kelas ini dicuba lagi apabila MOEIS kembali.
            if (henti is not null) throw henti;
            _gagalSahkan[t.Id] = (_gagalSahkan.GetValueOrDefault(t.Id).Kali + 1, _masa.GetTimestamp());
        }
    }

    private async Task BerubahAsync(Tuntutan k, string teks = "Halaman MOEIS berubah semasa PC bekerja. Tiada apa-apa disimpan.")
    {
        // Borang gagal kerana MOEIS terputus bukan cubaan kelas ini: `lapuk` tidak dikira dan mengesahkan Simpan tidak ditekan.
        _henti = await BuangBorangAsync(k);
        if (_henti is null) await LepasAsync(k, "halaman-berubah", teks);
        else await LepasAsync(k, "lapuk", _henti is RalatMoeisTiada ? TeksTiada : "Sesi MOEIS tamat sebelum menyimpan.");
    }

    private const string TeksTiada = "Perkhidmatan MOEIS terganggu sebelum menyimpan. Kelas ini disambung semula nanti.";

    /// <returns>Sebab untuk menghentikan pusingan, jika halaman tidak dapat dimuat semula.</returns>
    private async Task<Exception?> BuangBorangAsync(Tuntutan k)
    {
        try
        {
            if (await _halaman.BukaAsync(k.Kelas, k.TarikhIso, CancellationToken.None) == HasilBuka.TidakSedia) await PastikanSesiAsync(TimeSpan.Zero, CancellationToken.None);
        }
        catch (Exception e) when (e is RalatSesiTamat or RalatMoeisTiada) { return e; }
        catch { /* halaman dimuat semula pada pusingan berikutnya juga */ }
        return null;
    }

    private async Task LepasAsync(Tuntutan k, string kod, string teks)
    {
        _catat(kod is "halaman-berubah" or "kelas-tidak-dipilih" ? "gagal" : "info", k.Kelas, teks);
        try { await _portal.LepasAsync(k.Id, k.Ruj, kod, CancellationToken.None); }
        catch (Exception e) when (e is RalatTalian or RalatDitolak) { /* PC sama boleh menuntut semula; pajakan luput selepas 15 minit */ }
    }

    private async Task LaporAsync(Tuntutan k, string keputusan, string teks, int? bil, string[] ditulis)
    {
        _tangguh = keputusan != "berjaya";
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
