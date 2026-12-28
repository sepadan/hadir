'use strict'
// Paparan sahaja. Semua keputusan, rangkaian dan storan berada dalam C#. Teks daripada portal dimasukkan melalui textContent.
const wv=window.chrome&&window.chrome.webview,$=s=>document.querySelector(s)
const arah=(arahan,x)=>wv&&wv.postMessage({arahan,...x})
const SVG='http://www.w3.org/2000/svg'
function el(nama,ciri,...anak){
  const n=document.createElement(nama)
  for(const [k,v] of Object.entries(ciri||{})){
    if(v==null||v===false)continue
    if(k==='klik')n.addEventListener('click',v);else if(k==='ubah')n.addEventListener('change',v);else if(k in n&&k!=='list')n[k]=v;else n.setAttribute(k,v)
  }
  n.append(...anak.flat().filter(a=>a!=null&&a!==false));return n
}
function ikon(nama){const s=document.createElementNS(SVG,'svg'),u=document.createElementNS(SVG,'use');u.setAttribute('href','#i-'+nama);s.setAttribute('aria-hidden','true');s.append(u);return s}
const butang=(teks,klik,o={})=>el('button',{type:'button',className:o.kelas,disabled:o.mati,klik},o.ikon&&ikon(o.ikon),teks)
const jam=s=>s?new Date(s).toLocaleTimeString('ms-MY',{hour:'2-digit',minute:'2-digit',hour12:false}):''
const bila=s=>{if(!s)return 'Belum ada';const d=new Date(s);return d.toDateString()===new Date().toDateString()?'Hari ini, '+jam(s):d.toLocaleDateString('ms-MY',{day:'numeric',month:'short'})+', '+jam(s)}

const API={belum:['off','Belum disambung'],menyambung:['off','Menyambung'],bersambung:['ok','Bersambung'],terputus:['warn','Terputus. Menyambung semula sendiri'],dibatalkan:['bad','Akses dibatalkan']}
const SESI={belum:['off','Belum disemak'],menyemak:['off','Menyemak sesi'],sedia:['ok','Sesi sedia'],tamat:['warn','Log masuk diperlukan']}
const MOEIS_TIADA='Perkhidmatan MOEIS tidak tersedia buat sementara waktu. Penyelarasan akan disambung semula secara automatik.'
const ENJIN={dijeda:['off','Dijeda','Enjin dijeda','Tiada kelas dibaca atau dihantar sehingga anda menekan Mula.'],
  menunggu:['ok','Berjalan','Semuanya berjalan','Enjin memeriksa portal dan MOEIS secara berkala.'],
  separa:['warn','Separa siap','Sebahagian kelas tertangguh','Enjin mencuba semula sendiri. Lihat sebabnya dalam Aktiviti.'],
  menyelaras:['ok','Menyelaras','Sedang menyelaras','Jangan tutup komputer. Tetingkap ini boleh ditutup.'],
  menungguInternet:['warn','Menunggu internet','Menunggu internet','Enjin menyambung semula sendiri. Tiada data hilang.'],
  menungguSesi:['warn','Menunggu log masuk','Log masuk MOEIS diperlukan','Enjin bersambung sendiri selepas anda log masuk.'],
  menungguMoeis:['warn','Menunggu MOEIS','MOEIS tidak tersedia',MOEIS_TIADA],
  dimatikanPortal:['off','Dimatikan di portal','Enjin dimatikan di portal','Owner menetapkan mod enjin di portal SePadan.'],
  disekat:['bad','Disekat','Enjin disekat','Penghantaran bagi sambungan ini tidak dibenarkan.']}
const STATUS={berjaya:['ok','betul','Selesai'],menunggu:['warn','aktiviti','Menunggu'],sedang_dihantar:['warn','selaras','Diproses'],tersimpan:['warn','amaran','Belum disahkan'],semakan_manual:['bad','gagal','Perlu semakan'],gagal:['bad','gagal','Gagal']}
const JENIS={berjaya:'betul',selaras:'selaras',info:'info',amaran:'amaran',semak:'amaran',gagal:'gagal'}
const sesi=g=>g.moeisTiada?['warn','Tidak tersedia']:SESI[g.sesi]
const cubaLagi=g=>g.moeisCuba?' Cubaan seterusnya selepas '+jam(g.moeisCuba)+'.':''
const HALAMAN={
  utama:['Utama','utama',['Portal SePadan menghantar kehadiran kepada PC ini. PC ini menyimpannya dalam MOEIS dan melaporkan hasilnya.','Jika seseorang menandakan murid terus dalam MOEIS, rekod SePadan mengikut MOEIS.','Mula menghidupkan enjin. Jeda menghentikannya selepas kelas semasa selamat. Selaras sekarang memeriksa semua kelas tanpa menunggu.']],
  penyelarasan:['Penyelarasan','selaras',['Setiap kelas yang diisi hari ini disenaraikan di sini.','Selesai bermaksud halaman MOEIS dimuat semula dan didapati sama.','Belum disahkan bermaksud Simpan sudah ditekan tetapi hasilnya belum dapat dilihat. PC tidak menyimpan kali kedua.','Perlu semakan bermaksud PC tidak pasti dan tidak mengubah apa-apa. Pengurus menyelesaikannya di portal.']],
  moeis:['MOEIS','moeis',['Log masuk pada halaman rasmi yang dipaparkan. Kata laluan, OTP dan sesi kekal pada PC ini dan tidak dihantar ke SePadan.','Akaun idMe disimpan pada PC ini sahaja, disulitkan oleh Windows. Apabila Log masuk automatik dihidupkan, aplikasi log masuk sendiri jika sesi tamat dan ada kelas menunggu.','Matikan suis itu untuk berhenti. Kelas kekal dalam giliran sehingga anda log masuk sendiri.','Jika idMe meminta OTP atau menolak kata laluan, enjin berhenti dan meminta anda log masuk.','MOEIS ditutup pada waktu tertentu. Tugasan kekal dalam giliran dan aplikasi mencuba semula setiap 2 hingga 15 minit.']],
  aktiviti:['Aktiviti','aktiviti',['Sejarah sejak aplikasi dibuka. Nama murid tidak direkodkan.']],
  tetapan:['Tetapan','tetapan',['Kod API dijana di portal: HADIR, Sambungan Desktop, Jana kod API. Kod digunakan sekali sahaja dan tamat selepas 15 minit.','Menutup tetingkap tidak menghentikan enjin. Ia terus berjalan pada ikon di sebelah jam Windows.']]
}
let tekan=false,k=null,papar='utama',tapis='semua',terakhir='',sibuk=false,ralat=''

function kira(){
  const g=k.g,n=s=>g.kelas.filter(t=>t.tarikhIso===(g.status&&g.status.hariIni)&&s.includes(t.status)).length
  return {jumlah:g.status?g.status.kelas:0,belum:g.status?Math.max(0,g.status.kelas-g.status.diisi):0,selesai:n(['berjaya']),menunggu:n(['menunggu','sedang_dihantar','tersimpan']),gagal:n(['gagal','semakan_manual'])}
}
const cip=([warna,i,teks],kini)=>el('span',{className:'cip '+warna+(kini?' kini':'')},ikon(kini?'selaras':i),teks)
const nod=(i,nama,[warna,teks])=>el('div',{className:'nod '+warna},ikon(i),el('div',{},el('b',{},nama),el('span',{},teks)))
const senaraiAktiviti=a=>el('ul',{className:'senarai'},a.map(x=>el('li',{className:x.jenis},ikon(JENIS[x.jenis]||'info'),el('div',{},x.kelas&&el('b',{},x.kelas+'. '),x.teks),el('time',{dateTime:x.masa},jam(x.masa)))))

function sambungan(){
  const kotak=el('textarea',{id:'kod',spellcheck:false,autocomplete:'off',placeholder:'HS1.'}),r=el('p',{className:'ralat',role:'alert'},ralat)
  return el('div',{className:'kad sambung'},
    el('div',{},el('h2',{},'Sambung ke SePadan'),el('p',{className:'redup',style:'margin-bottom:14px'},'Tampal kod API daripada portal. Alamat portal sudah ada dalam kod.'),
      el('label',{htmlFor:'kod'},'Kod API'),kotak,
      el('div',{className:'butang'},butang(sibuk?'Menyambung':'Sambung',()=>{const v=kotak.value;if(!v.trim()){ralat='Tampal kod API dahulu.';lukis(true);return}sibuk=true;ralat='';arah('sambung',{kod:v});lukis(true)},{kelas:'utama',mati:sibuk}),
        k.binaan.ujian&&butang('Cuba dengan data rekaan',()=>arah('demo'),{mati:sibuk})),r),
    el('div',{},el('h3',{},'Dapatkan kod'),el('ol',{},...['Buka portal SePadan dan masuk ke HADIR.','Pilih Sambungan Desktop.','Tekan Jana kod API, kemudian Salin kod API.','Tampal di sini dalam masa 15 minit.'].map(t=>el('li',{},t)))))
}
const suis=(label,hidup,ubah,mati)=>el('input',{type:'checkbox',role:'switch',className:'suis',checked:hidup,disabled:mati,'aria-label':label,ubah(e){ubah(e.target.checked)}})
function barisIdme(padam){
  const i=k.idme,teks=!i.ada?'Isi akaun idMe dahulu untuk menggunakannya.':!i.auto?'Mati. Anda log masuk sendiri pada halaman MOEIS.':i.berjalan?'Sedang log masuk. Matikan untuk berhenti.':!i.cuba?'Berhenti kerana idMe memerlukan anda. Lihat sebabnya dalam Aktiviti.':'Hidup. Aplikasi log masuk sendiri apabila sesi tamat dan ada kelas menunggu.'
  return el('div',{className:'baris'},el('div',{},el('b',{},'Log masuk automatik'),el('span',{},teks)),
    el('div',{className:'butang tengah'},padam&&i.ada&&butang('Padam akaun',()=>sahkan('Padam akaun idMe?','Akaun dibuang daripada PC ini dan log masuk automatik dimatikan. Sesi MOEIS yang masih terbuka tidak ditutup.','Padam',()=>arah('padam-akaun')),{kelas:'bahaya'}),
      butang(i.ada?'Tukar akaun':'Isi akaun idMe',()=>arah('akaun-idme'),{kelas:i.ada?'':'utama'}),suis('Log masuk automatik',i.auto,v=>arah('idme-auto',{hidup:v}),!i.ada)))
}
const LUKIS={
  utama(){
    if(!k.sambungan)return [sambungan()]
    const g=k.g,e=ENJIN[g.enjin],n=kira(),hidup=!['dijeda'].includes(g.enjin),s=n.jumlah||1
    const teks=g.enjin==='menyelaras'&&g.kelasSemasa?'Kelas '+g.kelasSemasa+' sedang diproses. Tetingkap ini boleh ditutup.':g.enjin==='disekat'&&g.api==='dibatalkan'?'Akses PC ini dibatalkan. Jana kod API baharu di portal, kemudian sambung semula di Tetapan.':g.enjin==='disekat'&&k.sambungan.saluran==='sebenar'?'Penghantaran ke MOEIS sebenar belum diluluskan dalam binaan ini.':g.enjin==='menungguSesi'&&!k.simulator&&k.idme.cuba?'Log masuk automatik dicuba semula sendiri. Anda juga boleh log masuk sekarang.':(g.enjin==='separa'?g.tertangguh+' kelas belum selesai dalam penyelarasan terakhir. ':'')+e[3]+(g.enjin==='menungguMoeis'?cubaLagi(g):'')
    return [
      el('div',{className:'kad operasi'},el('div',{},el('h2',{},e[2]),el('p',{className:'redup'},teks)),
        el('div',{className:'butang'},g.enjin==='menungguSesi'&&butang('Log masuk MOEIS',()=>pergi('moeis'),{kelas:'utama',ikon:'moeis'}),
          hidup?butang('Jeda',()=>arah('jeda'),{ikon:'jeda'}):butang('Mula',()=>arah('mula'),{kelas:'utama',ikon:'mula'}),
          butang('Selaras sekarang',()=>arah('selaras'),{ikon:'selaras',mati:g.enjin==='menyelaras'||g.api==='dibatalkan'}))),
      el('div',{className:'kad laluan'},nod('portal','Portal SePadan',API[g.api]),el('div',{className:'tali'+(g.api==='bersambung'?' hidup':'')+(g.enjin==='menyelaras'?' gerak':'')}),
        nod('pc','Enjin PC ini',e),el('div',{className:'tali'+(g.sesi==='sedia'?' hidup':'')+(g.enjin==='menyelaras'?' gerak':'')}),nod('moeis',k.simulator?'MOEIS simulator':'MOEIS KPM',sesi(g))),
      el('div',{className:'kad'},el('div',{className:'kepala',style:'margin:0'},el('h2',{},'Kelas hari ini'),el('span',{className:'redup'},'Penyelarasan terakhir: '+bila(g.selarasTerakhir))),
        el('div',{className:'kira'},el('div',{},el('b',{},n.jumlah),el('span',{},'Jumlah kelas')),el('div',{className:'ok'},el('b',{},n.selesai),el('span',{},'Selesai')),el('div',{},el('b',{},n.menunggu),el('span',{},'Menunggu')),el('div',{className:n.gagal?'bad':''},el('b',{},n.gagal),el('span',{},'Gagal'))),
        el('div',{className:'bar',role:'img','aria-label':n.selesai+' daripada '+n.jumlah+' kelas selesai'},el('i',{className:'ok',style:'width:'+100*n.selesai/s+'%'}),el('i',{className:'warn',style:'width:'+100*n.menunggu/s+'%'}),el('i',{className:'bad',style:'width:'+100*n.gagal/s+'%'})),
        el('p',{className:'redup',style:'margin-top:10px'},n.belum?n.belum+' kelas belum diisi oleh guru.':n.jumlah?'Semua kelas sudah diisi oleh guru.':'',g.laporanTertangguh?' '+g.laporanTertangguh+' laporan menunggu internet.':'')),
      k.aktiviti.length>0&&el('div',{className:'kad'},el('div',{className:'kepala',style:'margin-bottom:4px'},el('h2',{},'Aktiviti terkini'),butang('Lihat semua',()=>pergi('aktiviti'))),senaraiAktiviti(k.aktiviti.slice(0,4)))]
  },
  penyelarasan(){
    if(!k.sambungan)return [sambungan()]
    const g=k.g,n=kira(),l=g.kelas.filter(t=>g.status&&t.tarikhIso===g.status.hariIni)
    return [el('div',{className:'kad'},el('div',{className:'kepala'},el('h2',{},n.selesai+' daripada '+n.jumlah+' kelas selesai'),butang('Selaras sekarang',()=>arah('selaras'),{ikon:'selaras',mati:g.enjin==='menyelaras'||g.api==='dibatalkan'})),
      l.length?el('table',{className:'jadual'},el('thead',{},el('tr',{},...['Kelas','Status','Catatan','Dikemas kini'].map(t=>el('th',{scope:'col'},t)))),
        el('tbody',{},...[...l].sort((a,b)=>a.kelas.localeCompare(b.kelas)).map(t=>el('tr',{},el('td',{},el('b',{},t.kelas)),el('td',{},cip(STATUS[t.status]||['off','info',t.status],t.kelas===g.kelasSemasa)),el('td',{className:'redup'},t.mesej),el('td',{},jam(t.dikemaskini))))))
        :el('p',{className:'redup'},'Belum ada kelas yang dihantar oleh portal hari ini. Kelas muncul di sini selepas guru menyimpan kehadiran.'))]
  },
  moeis(){
    const g=k.g
    if(!k.sambungan)return [sambungan()]
    return [el('div',{className:'kad'},el('div',{className:'operasi'},el('div',{},el('h2',{},g.moeisTiada?'MOEIS tidak tersedia':SESI[g.sesi][1]),el('p',{className:'redup'},g.moeisTiada?MOEIS_TIADA+cubaLagi(g):k.sambungan.demo?'Ini MOEIS rekaan. Anda boleh menandakan murid sendiri di bawah untuk menguji penyelarasan dua hala.':k.simulator?'Ini MOEIS rekaan. Tanda yang anda buat di sini tidak mengubah rekod kehadiran portal; kelas itu dihantar untuk semakan.':'Halaman rasmi KPM. Kata laluan dan sesi kekal pada PC ini.')),
      el('div',{className:'butang'},!k.simulator&&k.idme.auto&&g.sesi!=='sedia'&&!g.moeisTiada&&butang('Log masuk sekarang',()=>arah('masuk-auto'),{kelas:'utama',ikon:'moeis',mati:g.enjin==='menyelaras'||k.idme.berjalan}),butang('Buka semula halaman',()=>arah('buka-moeis'),{ikon:'selaras',mati:g.enjin==='menyelaras'}),butang('Semak sesi',()=>arah('semak-sesi'),{mati:g.enjin==='menyelaras'}))),
        !k.simulator&&el('div',{className:'idme'},barisIdme())),
      el('div',{className:'bingkai',id:'bingkai'},'Halaman MOEIS dipaparkan di sini.')]
  },
  aktiviti(){
    const a=k.aktiviti.filter(x=>tapis==='semua'||['gagal','amaran','semak'].includes(x.jenis)),t=(id,teks)=>el('button',{type:'button','aria-pressed':String(tapis===id),klik(){tapis=id;lukis(true)}},teks)
    return [el('div',{className:'kad'},el('div',{className:'kepala'},el('div',{className:'tapis'},t('semua','Semua'),t('ralat','Perlu perhatian'))),a.length?senaraiAktiviti(a):el('p',{className:'redup'},tapis==='semua'?'Belum ada aktiviti.':'Tiada perkara yang perlu perhatian.'))]
  },
  tetapan(){
    const t=k.tetapan,s=k.sambungan,baris=(tajuk,ket,...x)=>el('div',{className:'baris'},el('div',{},el('b',{},tajuk),ket&&el('span',{},ket)),el('div',{className:'butang'},...x))
    const pilih=(nilai,senarai,nama,label)=>el('select',{'aria-label':label,ubah(e){arah('tetapan',{[nama]:nama==='tema'?e.target.value:Number(e.target.value)})}},...senarai.map(([v,x])=>el('option',{value:v,selected:String(v)===String(nilai)},x)))
    return [s?el('div',{className:'kad'},el('h2',{},'API SePadan'),
        baris(s.sekolah,(s.demo?'Data rekaan dalam aplikasi':'Peranti: '+s.peranti)+'. Saluran '+(s.saluran==='sebenar'?'sebenar':'ujian')+'.',cip(API[k.g.api][0]==='ok'?['ok','betul',API[k.g.api][1]]:[API[k.g.api][0],'amaran',API[k.g.api][1]])),
        baris('Putuskan sambungan',s.demo?'Buang data rekaan daripada PC ini.':'Buang token daripada PC ini. Batalkan juga peranti ini di portal.',butang('Putuskan',()=>sahkan('Putuskan sambungan?','PC ini berhenti menghantar kehadiran. Kod API baharu diperlukan untuk menyambung semula.','Putuskan',()=>arah('putuskan')),{kelas:'bahaya'}))):sambungan(),
      s&&!k.simulator&&el('div',{className:'kad'},el('h2',{},'Akaun idMe'),barisIdme(true)),
      el('div',{className:'kad'},el('h2',{},'Aplikasi'),
        baris('Mula bersama Windows','Aplikasi dibuka pada ikon sebelah jam selepas log masuk Windows.',el('input',{type:'checkbox',role:'switch',className:'suis',checked:t.autostart,'aria-label':'Mula bersama Windows',ubah(e){arah('tetapan',{autostart:e.target.checked})}})),
        baris('Tema','',pilih(t.tema,[['sistem','Ikut Windows'],['terang','Cerah'],['gelap','Gelap']],'tema','Tema')),
        baris('Semak portal setiap','',pilih(t.selangSaat,[[30,'30 saat'],[60,'1 minit'],[180,'3 minit'],[300,'5 minit']],'selangSaat','Semak portal setiap')),
        baris('Baca semula kelas selesai setiap','Untuk mengikut perubahan manual dalam MOEIS.',pilih(t.bacaSemulaMinit,[[15,'15 minit'],[30,'30 minit'],[60,'1 jam']],'bacaSemulaMinit','Baca semula kelas selesai setiap'))),
      el('div',{className:'kad'},el('h2',{},'Kemas kini'),baris('Versi '+k.binaan.versi,k.binaan.ujian?'Binaan ujian tidak menerima kemas kini automatik.':'Kemas kini datang daripada portal SePadan dan disahkan sebelum dipasang. Tetapan dikekalkan.',!k.binaan.ujian&&butang('Semak kemas kini',()=>arah('kemas-kini'))),
        !k.binaan.ujian&&baris('Kemas kini automatik','Dipasang apabila enjin tidak menyelaras dan tetingkap ini tidak digunakan.',el('input',{type:'checkbox',role:'switch',className:'suis',checked:t.kemasKiniAuto,'aria-label':'Kemas kini automatik',ubah(e){arah('tetapan',{kemasKiniAuto:e.target.checked})}}))),
      k.simulator&&el('div',{className:'kad'},el('h2',{},'Alat ujian'),
        s&&s.demo&&baris('Guru menghantar kehadiran','Kelas baharu atau pembetulan muncul dalam giliran.',butang('Hantar',()=>arah('alat',{nama:'guru'}))),
        s&&s.demo&&baris('Internet terputus','Enjin menunggu dan bersambung semula sendiri.',el('input',{type:'checkbox',role:'switch',className:'suis',checked:k.putus,'aria-label':'Internet terputus',ubah(e){arah('alat',{nama:'putus',hidup:e.target.checked})}})),
        baris('MOEIS ditutup','Halaman kehadiran simulator memaparkan ralat. Enjin menunggu dan bersambung semula sendiri.',el('input',{type:'checkbox',role:'switch',className:'suis',checked:k.tutup,'aria-label':'MOEIS ditutup',ubah(e){arah('alat',{nama:'tutup',hidup:e.target.checked})}})),
        baris('Tamatkan sesi MOEIS simulator','Enjin berhenti sehingga anda log masuk semula.',butang('Tamatkan',()=>arah('alat',{nama:'tamat'}))),
        s&&s.demo&&baris('Mula semula data rekaan','Semua kelas kembali kepada keadaan asal.',butang('Mula semula',()=>arah('alat',{nama:'asal'}))))]
  }
}
function sahkan(tajuk,teks,ya,buat){
  const d=$('#sahkan');d.querySelector('h2').textContent=tajuk;d.querySelector('p').textContent=teks;d.querySelector('[value=ya]').textContent=ya
  d.onclose=()=>{susun();if(d.returnValue==='ya')buat()};d.returnValue='';d.showModal();susun()
}
function maklum(t){const m=$('#maklum');m.textContent=t;m.classList.add('papar');clearTimeout(maklum.t);maklum.t=setTimeout(()=>m.classList.remove('papar'),4500)}
// Kawalan MOEIS ialah tetingkap WebView2 kedua. Halaman ini hanya memberitahu di mana ia patut diletakkan.
function susun(){const b=$('#bingkai'),r=b&&!$('#sahkan').open&&b.getBoundingClientRect();arah('susun',r&&r.width>40&&r.height>40?{x:r.left+1,y:r.top+1,w:r.width-2,h:r.height-2,skala:devicePixelRatio}:{})}
function pergi(h){papar=h;ralat='';$('#bantuan').hidden=true;$('#tanya').setAttribute('aria-expanded','false');lukis(true,true);$('#isi').focus({preventScroll:true})}
function lukis(paksa,masuk){
  if(!k)return
  // Lukisan semula menggantikan butang: tangguh semasa penunjuk ditekan atau borang diisi supaya klik dan taipan tidak hilang.
  const f=document.activeElement,cap=JSON.stringify([papar,k])
  if(!paksa&&(cap===terakhir||tekan||(f&&['TEXTAREA','SELECT'].includes(f.tagName))))return
  terakhir=cap
  const fokus=f&&f.tagName==='BUTTON'?[f.closest('#nav')?'#nav':'#isi',f.textContent]:null
  const n=k.sambungan?kira().gagal:0,h=HALAMAN[papar]
  document.documentElement.dataset.tema=k.tetapan.tema==='sistem'?(matchMedia('(prefers-color-scheme:dark)').matches?'gelap':'terang'):k.tetapan.tema
  $('#versi').textContent=(k.binaan.ujian?'Binaan ujian ':'Versi ')+k.binaan.versi
  const j=$('#jalur');j.hidden=!k.simulator&&k.binaan.sebenar;j.textContent=k.simulator?'Mod ujian: kehadiran disimpan dalam MOEIS simulator sahaja.':'Penghantaran ke MOEIS sebenar dimatikan dalam binaan ini.'
  $('#nav nav').replaceChildren(...Object.entries(HALAMAN).map(([id,[nama,i]])=>el('button',{type:'button',title:nama,'aria-label':nama,'aria-current':id===papar?'page':null,klik:()=>pergi(id)},ikon(i),el('span',{},nama),id==='penyelarasan'&&n>0&&el('em',{},n))))
  $('#tajuk').textContent=h[0]
  const isi=$('#isi'),atas=masuk?0:isi.scrollTop
  isi.className=(masuk?'masuk ':'')+(papar==='moeis'&&k.sambungan?'moeis':'');isi.replaceChildren(...LUKIS[papar]().filter(Boolean));isi.scrollTop=atas;susun()
  if(fokus)[...document.querySelectorAll(fokus[0]+' button')].find(b=>b.textContent===fokus[1])?.focus({preventScroll:true})
}
$('#tanya').onclick=()=>{const b=$('#bantuan');b.hidden=!b.hidden;$('#tanya').setAttribute('aria-expanded',String(!b.hidden));if(!b.hidden){b.replaceChildren(el('h2',{},'Tentang halaman ini'),...HALAMAN[papar][2].map(t=>el('p',{},t)));b.focus()}susun()}
addEventListener('resize',susun)
addEventListener('pointerdown',()=>{tekan=true},true)
for(const j of ['pointerup','pointercancel','blur'])addEventListener(j,()=>{if(tekan)setTimeout(()=>{tekan=false;lukis()},0)},true)
addEventListener('focusout',e=>{if(['TEXTAREA','SELECT'].includes(e.target.tagName))setTimeout(lukis,0)})
$('#isi').addEventListener('animationend',susun)
matchMedia('(prefers-color-scheme:dark)').addEventListener('change',()=>lukis(true))
if(wv)wv.addEventListener('message',e=>{
  const m=e.data
  if(m.jenis==='keadaan'){const baru=k&&!k.sambungan&&m.sambungan;k=m;if(baru){sibuk=false;ralat='';papar='utama'}lukis(!!baru,!!baru)}
  else if(m.jenis==='sambung'){sibuk=false;ralat=m.teks||'';lukis(true)}
  else if(m.jenis==='maklum')maklum(m.teks)
  else if(m.jenis==='pergi')pergi(m.halaman)
})
arah('sedia')
