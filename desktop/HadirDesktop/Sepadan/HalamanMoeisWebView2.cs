using System.Text.Json;
using Microsoft.Web.WebView2.Core;

namespace HadirDesktop.Sepadan;

/// <summary>Masa menunggu halaman. Nilai Kpm sama dengan enjin 1.0.25 yang telah digunakan dengan MOEIS sebenar.</summary>
public sealed record MasaHalaman(int MuatMs, int SelepasPilihMs, int AjaxMs, int HadMs, int PollMs)
{
    public static readonly MasaHalaman Kpm = new(4000, 2500, 1500, 15000, 250);
    public static readonly MasaHalaman Simulator = new(150, 60, 60, 5000, 40);
}

/// <summary>
/// Halaman kehadiran MOEIS dalam WebView2. Menggunakan semula selektor <see cref="SkripMoeis"/>, padanan <see cref="PadananDropdown"/>,
/// <see cref="KelasTahunMoeis"/> dan navigasi <see cref="PengendaliMuat"/> daripada enjin lama. Baris dirujuk melalui nombor baris dan ID
/// daripada bacaan asal; nama tidak dipadankan di sini.
/// </summary>
public sealed class HalamanMoeisWebView2 : IHalamanMoeis
{
    private readonly Func<CoreWebView2?> _wv;
    private readonly IMarshalUi _ui;
    private readonly IPelayarMuat _pelayar;
    private readonly MasaHalaman _m;
    private readonly string _url;
    public bool Simulator { get; }

    private readonly Func<Task<bool>>? _masuk;
    private int _semakan;

    public HalamanMoeisWebView2(Func<CoreWebView2?> wv, IMarshalUi ui, bool simulator, Func<Task<bool>>? masuk = null)
    {
        _masuk = simulator ? null : masuk;
        (_wv, _ui, Simulator) = (wv, ui, simulator);
        _m = simulator ? MasaHalaman.Simulator : MasaHalaman.Kpm;
        _url = simulator ? SimulatorMoeis.Url : IdMeLoginEndpoints.KehadiranUrl;
        _pelayar = new PelayarMuatCoreWebView2(wv, ui, 20000);
    }

    // ---------- skrip ----------

    private static string Lit(string s) => JsonSerializer.Serialize(s);

    /// <summary>Satu fungsi membaca keseluruhan halaman. Digunakan untuk bacaan dan ketiga-tiga semakan supaya ukurannya sama.</summary>
    private static readonly string JsHalaman = """
        function rata(s){return String(s||'').toUpperCase().replace(/\s+/g,' ').trim();}
        function teks(el){if(!el||!el.options)return '';var o=el.options[el.selectedIndex];return o&&o.value!==''?rata(o.textContent):'';}
        function kod(el){if(!el||!el.options)return '';var o=el.options[el.selectedIndex];if(!o||o.value==='')return '';
          var v=rata(o.value);if(/^[A-Z]$/.test(v))return v;var m=/^([A-Z])\s*[-.:)]/.exec(rata(o.textContent));return m?m[1]:'';}
        function halaman(){
          var cb=Array.prototype.slice.call(document.querySelectorAll('__MURID__')),id={},ok=cb.length>0;
          var baris=cb.map(function(c){
            var tr=c.closest('tr'),td=tr&&tr.querySelector('__SEL__'),b={id:String(c.getAttribute('data-idpelajar')||''),nama:rata(c.getAttribute('data-namapelajar')),kategori:'',sebab:''};
            if(!c.checked){b.kategori=kod(td&&td.querySelector('__KAT__'));b.sebab=teks(td&&td.querySelector('__SEB__'));if(!b.kategori||!b.sebab)ok=false;}
            if(!/^[A-Za-z0-9_-]+$/.test(b.id)||!b.nama||id[b.id])ok=false;id[b.id]=1;return b;});
          try{if(window.jQuery&&jQuery.fn.dataTable)jQuery('#kehadiran table').each(function(){if(jQuery.fn.dataTable.isDataTable(this)){
            var i=jQuery(this).DataTable().page.info();if(i.recordsTotal!==cb.length)ok=false;}});}catch(e){ok=false;}
          var t=document.querySelector('__TARIKH__'),l=document.querySelector('#statusBadge');
          return {tahun:teks(document.querySelector('#txtThnting')),kelas:teks(document.querySelector('#txtNamakelas')),tarikh:t?String(t.value||''):'',
            lengkap:ok,disahkan:!!l&&(l.textContent||'').indexOf('TELAH DISAHKAN')>=0,baris:baris};
        }
        """.Replace("__MURID__", SkripMoeis.SelektorSenaraiMurid).Replace("__SEL__", SkripMoeis.SelektorSelSebab)
        .Replace("__KAT__", SkripMoeis.SelektorKategori).Replace("__SEB__", SkripMoeis.SelektorSebab).Replace("__TARIKH__", SkripMoeis.SelektorTarikh);

    internal static string SkripBaca => "(function(){" + JsHalaman + "return JSON.stringify(halaman());})()";

    /// <summary>
    /// Semakan 3/3 dan klik dalam satu skrip segerak: tiada peristiwa halaman boleh berlaku di antaranya. Lencana tidak dibandingkan kerana
    /// MOEIS boleh menukarnya apabila borang diubah.
    /// </summary>
    internal static string SkripSemakSimpan(KeadaanHalaman j) =>
        "(function(){" + JsHalaman + """
        function nampak(el){var g=getComputedStyle(el),r=el.getBoundingClientRect();return g.display!=='none'&&g.visibility!=='hidden'&&r.width>0&&r.height>0;}
        function cap(h){return JSON.stringify([h.tahun,h.kelas,h.tarikh,h.lengkap,h.baris.map(function(b){return [b.id,b.nama,b.kategori,b.sebab];})]);}
        """ + "if(cap(halaman())!==cap(" + JsonSerializer.Serialize(j, Json) + "))return 'berubah';" +
        "var d=Array.prototype.filter.call(document.querySelectorAll('" + SkripMoeis.SelektorDialog + "'),nampak);" +
        "for(var i=0;i<d.length;i++){var b=d[i].querySelector('button.simpansah');if(b&&!b.disabled){b.click();return 'ditekan';}}return 'tiada';})()";

    /// <summary>Tick atau nyahtick baris nombor `n` hanya jika ID barisnya masih sama.</summary>
    internal static string SkripHadir(int n, string id, bool hadir) =>
        "(function(){var c=document.querySelectorAll('" + SkripMoeis.SelektorSenaraiMurid + "')[" + n + "];" +
        "if(!c||c.getAttribute('data-idpelajar')!==" + Lit(id) + ")return false;" +
        "if(c.checked!==" + (hadir ? "true" : "false") + ")c.click();return c.checked===" + (hadir ? "true" : "false") + ";})()";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private Task<string?> Skrip(string js) => _ui.JalankanAsync<string?>(async () =>
    {
        try { return _wv() is { } wv ? await wv.ExecuteScriptAsync(js) : null; }
        catch { return null; }
    });

    private async Task<bool> Benar(string js) => await Skrip(js) == "true";

    private async Task<string?> Teks(string js)
    {
        try { return JsonSerializer.Deserialize<string?>(await Skrip(js) ?? "null"); } catch { return null; }
    }

    private async Task<bool> Tunggu(Func<Task<bool>> syarat, CancellationToken ct)
    {
        var mula = Environment.TickCount64;
        while (!await syarat())
        {
            if (Environment.TickCount64 - mula >= _m.HadMs) return false;
            await Task.Delay(_m.PollMs, ct);
        }
        return true;
    }

    private async Task<IReadOnlyList<PilihanDropdown>> Pilihan(string js)
    {
        try { return JsonSerializer.Deserialize<PilihanDropdown[]>(await Teks(js) ?? "[]", Json) ?? []; } catch { return []; }
    }

    // ---------- sesi ----------

    private async Task<Uri?> Alamat() => Uri.TryCreate(await Teks("String(location.href)"), UriKind.Absolute, out var u) ? u : null;
    private bool HosKehadiran(Uri? u) => u is not null && u.Host == new Uri(_url).Host;

    public async Task<bool> SesiSahAsync(CancellationToken ct)
    {
        var u = await Alamat();
        // Pengguna sedang log masuk di idMe: jangan alihkan halaman itu.
        if (!Simulator && u?.Host == new Uri(IdMeLoginEndpoints.IdMeOrigin).Host) return false;
        if (!HosKehadiran(u) || !await Benar(AdaTab)) await Navigasi();
        return HosKehadiran(await Alamat()) && await Benar(AdaTab);
    }

    /// <summary>
    /// Halaman yang sudah lama terbuka kekal kelihatan sah walaupun pelayan telah menamatkan sesi. Selepas <paramref name="usia"/>, alamat yang
    /// sama diminta di latar dengan kuki halaman itu; borang yang sedang dibuka pengguna tidak disentuh.
    /// Setiap permintaan membatalkan bukti lama dahulu (__hadirSah=0, yang turut mengatasi masa halaman dimuat), jadi hanya jawapan sah yang
    /// baharu memulihkannya. Jawapan lewat daripada permintaan terdahulu diabaikan.
    /// </summary>
    public async Task<bool?> BuktiSesiAsync(TimeSpan usia, CancellationToken ct)
    {
        var u = await Alamat();
        if (!Simulator && u?.Host == new Uri(IdMeLoginEndpoints.IdMeOrigin).Host) return false;
        if (!HosKehadiran(u) || await Teks("document.readyState") != "complete") return null;
        // Halaman ralat MOEIS (Error 500 dilihat dengan kod HTTP 200) bukan bukti sesi tamat; hanya halaman log masuk ialah bukti.
        if (!await Benar(AdaTab)) return await Benar("!!document.querySelector('input[type=password],button#masuk')") ? false : null;
        if (await Benar("Date.now()-(window.__hadirSah===undefined?performance.timeOrigin:window.__hadirSah)<=" + (long)usia.TotalMilliseconds)) return true;
        var n = ++_semakan;
        await Skrip("""
            (function(){window.__hadirSah=0;window.__hadirN=__N__;window.__hadirSesi='';var c=new AbortController();setTimeout(function(){c.abort();},10000);
            fetch(location.href,{credentials:'include',redirect:'manual',cache:'no-store',signal:c.signal}).then(function(r){
              if(r.type==='opaqueredirect'||r.status===401||r.status===403)return 'tamat';
              if(!r.ok)return 'tidak-pasti';
              return r.text().then(function(t){var d=new DOMParser().parseFromString(t,'text/html');
                if(d.querySelector(__TAB__))return 'sah';
                return d.querySelector('input[type=password],button#masuk')?'tamat':'tidak-pasti';});
            }).catch(function(){return 'tidak-pasti';}).then(function(k){
              if(window.__hadirN!==__N__)return;if(k==='sah')window.__hadirSah=Date.now();window.__hadirSesi=k;});})()
            """.Replace("__TAB__", Lit(SkripMoeis.SelektorTabHarian)).Replace("__N__", n.ToString()));
        string? k = null;
        await Tunggu(async () => (k = await Teks("window.__hadirN===" + n + "?window.__hadirSesi:'tidak-pasti'")) is not "", ct);
        return k switch { "sah" => true, "tamat" => false, _ => null };
    }

    public async Task<bool> MasukAsync(CancellationToken ct) => _masuk is not null && await _masuk() && await SesiSahAsync(ct);

    private static string AdaTab => "!!document.querySelector(" + Lit(SkripMoeis.SelektorTabHarian) + ")";

    private async Task<HasilMuat> Navigasi()
    {
        var h = await PengendaliMuat.TungguNavigasiSelesaiAsync(_pelayar, () => _pelayar.MulaNavigasiAsync(_url));
        if (h == HasilMuat.Selesai) await Task.Delay(_m.AjaxMs);
        return h;
    }

    // ---------- baca ----------

    public KeadaanHalaman? Dibuka { get; private set; }

    public async Task<HasilBuka> BukaAsync(string kelas, string tarikhIso, CancellationToken ct)
    {
        Dibuka = null;
        if (KelasTahunMoeis.Terbitkan(kelas) is not { Ok: true } sasaran) return HasilBuka.KelasTiada;
        if (PenghantaranMoeisFlow.FormatTarikhPaparan(tarikhIso) is not { } tarikh) return HasilBuka.TidakSedia;
        if (await Navigasi() != HasilMuat.Selesai) return HasilBuka.TidakSedia;
        if (!HosKehadiran(await Alamat()) || !await Benar(AdaTab))
            return await BuktiSesiAsync(TimeSpan.Zero, ct) == false ? throw new RalatSesiTamat() : HasilBuka.TidakSedia;
        if (!await Benar(SkripMoeis.KlikTabHarian()) || !await Tunggu(() => Benar(SkripMoeis.KemaskiniKelihatan()), ct)) return HasilBuka.TidakSedia;
        if (await Teks(SkripMoeis.BacaTarikh()) != tarikh)
        {
            await Skrip(SkripMoeis.TetapkanTarikh(tarikh));
            await Task.Delay(_m.MuatMs, ct);
        }
        foreach (var (sel, label) in new[] { (PenghantaranMoeisFlow.SelektorTahun, sasaran.Tahun), (PenghantaranMoeisFlow.SelektorKelas, sasaran.Kelas) })
        {
            var pilihan = await Pilihan(SkripMoeis.BacaPilihan(sel));
            if (pilihan.Count(p => p.Nilai.Length > 0) == 0) return HasilBuka.TidakSedia;
            if (PadananDropdown.Pilih(pilihan, label) is not { Ok: true } p) return HasilBuka.KelasTiada;
            if (!await Benar(SkripMoeis.TetapkanPilihan(sel, p.Nilai))) return HasilBuka.TidakSedia;
            await Task.Delay(_m.MuatMs, ct);
        }
        // Senarai mesti tenang: dua bacaan berturut-turut yang lengkap dan sama, bagi kelas dan tarikh yang diminta.
        KeadaanHalaman? lepas = null;
        var tenang = await Tunggu(async () =>
        {
            var h = await BacaAsync(ct);
            var ok = h is { Lengkap: true } && h.SamaDengan(lepas);
            lepas = h;
            if (!ok) await Task.Delay(_m.PollMs, ct);
            return ok;
        }, ct);
        // Kelas dan tarikh dibaca semula daripada pemilih halaman, bukan disalin daripada tugasan.
        if (!tenang || !lepas!.Untuk(kelas, tarikhIso)) return HasilBuka.TidakSedia;
        Dibuka = lepas;
        return HasilBuka.Sedia;
    }

    public async Task<KeadaanHalaman?> BacaAsync(CancellationToken ct)
    {
        try { return JsonSerializer.Deserialize<KeadaanHalaman>(await Teks(SkripBaca) ?? "null", Json); } catch { return null; }
    }

    // ---------- tulis ----------

    public async Task<bool> UbahAsync(KeadaanHalaman asal, IReadOnlyList<Tulisan> tulis, IReadOnlyList<int> buang, CancellationToken ct)
    {
        foreach (var n in buang) if (!await Benar(SkripHadir(n, asal.Baris[n].Id, true))) return false;
        foreach (var t in tulis)
        {
            var id = asal.Baris[t.Baris].Id;
            if (!SkripMoeis.IdSelamat(id) || !await Benar(SkripHadir(t.Baris, id, false))) return false;
            if (!await Tunggu(() => Benar(SkripMoeis.PemilihSebabAda(id)), ct)) return false;
            if (!await Pilih(id, SkripMoeis.SelektorKategori, t.Kategori, ct)) return false;
            await Task.Delay(_m.SelepasPilihMs, ct);
            if (!await Pilih(id, SkripMoeis.SelektorSebab, t.Sebab, ct)) return false;
        }
        return true;
    }

    private async Task<bool> Pilih(string id, string sel, string label, CancellationToken ct)
    {
        KeputusanPadanan? p = null;
        return await Tunggu(async () => (p = PadananDropdown.Pilih(await Pilihan(SkripMoeis.BacaPilihanBaris(id, sel)), label)).Ok, ct)
            && await Benar(SkripMoeis.TetapkanPilihanBaris(id, sel, p!.Nilai));
    }

    public async Task<HasilSimpan> SimpanAsync(KeadaanHalaman jangkaan, CancellationToken ct)
    {
        if (!await Benar(SkripMoeis.TekanKemaskini()) || !await Tunggu(() => Benar(SkripMoeis.DialogSimpanKelihatan()), ct)) return HasilSimpan.TidakDitekan;
        // Dialog MOEIS dianimasikan: beri masa ia sedia. Halaman tetap disemak semula dalam skrip yang sama dengan klik.
        await Task.Delay(_m.AjaxMs, CancellationToken.None);
        var h = await Skrip(SkripSemakSimpan(jangkaan));
        if (h == "\"berubah\"") return HasilSimpan.Berubah;
        if (h == "\"tiada\"") return HasilSimpan.TidakDitekan;
        // Balasan skrip hilang: klik mungkin berlaku.
        return await Tunggu(() => Benar(SkripMoeis.DialogBerjayaKelihatan()), ct) ? HasilSimpan.Disimpan : HasilSimpan.TidakPasti;
    }
}
