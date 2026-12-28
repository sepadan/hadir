# HADIR Desktop — Progress (iteration 2 / Phase 1 hardening)

## 2.1.7 (keluaran draf, menggantikan 2.1.6) — 28 Disember 2026

- Dapatan Codex pada 2.1.6: suis yang dimatikan semasa IC diisi atau frasa dibaca masih membenarkan satu langkah lagi. Pembatalan kini turut disemak sebelum meneruskan ke halaman pengesahan dan sebelum kotak frasa ditanda.
- Dua sela lain ditutup: suis dimatikan sebaik sebelum cubaan bermula, dan pembatalan sebelum halaman idMe dibuka.
- Ujian menahan setiap operasi halaman, mematikan suis, kemudian memastikan tiada langkah baharu. Penolakan selepas borang dihantar tetap dikira.

## 2.1.6 (draf, digantikan) — 28 Disember 2026

- Maklum balas Owner: dialog **Akaun idMe** lama memotong tulisan, dan pilihan mematikan log masuk automatik tidak dapat dikenali.
- Suis **Log masuk automatik** kini berada pada halaman **MOEIS** dan **Tetapan**. Ia berkuat kuasa serta-merta dan menghentikan cubaan yang sedang berjalan sebelum langkah seterusnya. Selepas **Daftar Masuk** ditekan, hasilnya tetap dibaca supaya penolakan dikira.
- Borang akaun baharu mempunyai tiga medan dan pilihan frasa sahaja. Pilihan 1.0.x (hantar automatik, masa aktif, had penolakan) dibuang daripada borang kerana 2.x tidak menggunakannya; nilainya dalam `idme-login.json` dikekalkan.
- **Padam akaun** meminta pengesahan dan mematikan suis.

## 2.1.5 (draf, digantikan) — 28 Disember 2026

- Dapatan Codex pada 2.1.4: kelas yang sudah disimpan tetapi gagal disahkan dua kali dilangkau, lalu pusingan ketiga dipaparkan sebagai siap. Kini ia kekal **Separa** sehingga disahkan atau diserah kepada pengurus.
- Kelas itu dibaca semula selepas 2, 5, 10, kemudian setiap 15 minit, atau serta-merta melalui **Selaras sekarang**. Simpan tidak ditekan lagi.
- `dotnet test`: 1309 lulus, dua larian penuh berturut-turut. Ujian baharu gagal pada kod 2.1.4.
- Pemasangan dan kemas kini automatik tidak diulang; kodnya tidak berubah sejak 2.1.3.

## 2.1.4 (draf, digantikan) — 28 Disember 2026

- Dapatan Codex pada 2.1.3: pusingan yang belum menyelesaikan semua kelas kini dipaparkan sebagai "Sebahagian kelas tertangguh" dengan bilangannya. Masa penyelarasan terakhir tidak bergerak.
- MOEIS dicuba semula pada masa yang dipaparkan walaupun portal disemak setiap 5 minit.
- `BACA-SAYA.md` meminta semakan SHA-256 sebelum mengekstrak dan berhenti jika fail atau penerbit tidak dapat disahkan.
- `dotnet test`: 1304 lulus dalam empat larian penuh berturut-turut. Dua larian sebelumnya masing-masing gagal pada satu ujian susun atur panel 1.0.x (`PanelFungsiTests`, `ButangAutohadirTests`); punca belum ditemui.
- Pemasangan dan kemas kini automatik tidak diulang; kodnya tidak berubah sejak 2.1.3.

## 2.1.3 (draf, digantikan) — 28 Disember 2026

- MOEIS ditutup: mesej yang diminta Owner, sela cubaan 2 hingga 15 minit, tiada log masuk berulang, tiada tugasan hilang.
- Gangguan di tengah pusingan (senario tambahan Codex) menghentikan pusingan dan tidak lagi mengemas kini masa penyelarasan terakhir.
- Mula bersama Windows dihidupkan sekali selepas sambungan pertama; pilihan pengguna dikekalkan.
- Semakan kemas kini yang gagal dicuba semula selepas 15 minit, bukan enam jam.
- Ujian baca sahaja diulang 9:13 dan 9:46 pagi: log masuk dan dashboard berjaya, halaman kehadiran masih Error 500.
- `dotnet test`: 1292 lulus, dua larian berturut-turut.
- `PASANG.cmd` daripada zip 2.1.3 diuji dalam folder terasing (exe salinan ujian): pemasangan baharu, naik taraf 1.0.25 dan pasang semula semasa aplikasi hidup. Kemas kini automatik 2.1.2 ke 2.1.3 berjaya; exe rosak memulihkan 2.1.2. Data dan tetapan kekal.

## 2.1.2 (draf, digantikan) — 28 Disember 2026

- Baki P2 Codex: semakan sesi yang tamat atau tidak pasti membatalkan bukti lama, termasuk masa halaman dimuat. Semakan manual yang gagal tidak memulihkan "Sesi sedia".
- Ujian baca sahaja pada MOEIS sebenar: log masuk idMe dan SSO ke dashboard MOEIS berjaya, tetapi halaman kehadiran membalas Error 500 dengan kod HTTP 200. Tiada kelas dibaca dan tiada data dihantar.
- Pembetulan daripada ujian itu: ralat pelayan MOEIS tidak lagi dilabel sesi tamat.
- `dotnet test`: 1284 lulus, dua larian berturut-turut.

## 2.1.1 (draf, digantikan) — 28 Disember 2026

- Tiga dapatan Codex pada 2.1.0 dibetulkan: sasaran kelas dan tarikh pada bacaan sebenar, data sebenar dalam simulator, dan sesi tamat yang dipaparkan sebagai sedia.
- Bacaan ulangan yang kehilangan TELAH DISAHKAN kini menjadi semakan pengurus (pembetulan di portal).
- `dotnet test`: 1283 lulus, dua larian berturut-turut.

## 2.1.0 (keluaran draf) — 28 Disember 2026

- Penghantaran MOEIS sebenar dibuka dalam binaan biasa (P65), log masuk idMe automatik daripada 1.0.25, dan kemas kini automatik daripada portal.
- `dotnet test`: 1272 lulus. Kemas kini automatik diuji hujung ke hujung dengan salinan terasing: berjaya dengan tetapan kekal, dan exe rosak dipulihkan.

## 2.0.0 (binaan ujian, belum diedarkan) — 27 Disember 2026

- Sambungan SePadan melalui satu kod API, enjin MOEIS kontrak 2 dan paparan baharu. Lihat `docs/SEPADAN.md`.
- Penghantaran MOEIS sebenar dimatikan semasa binaan. PC dengan sistem lama kekal pada paparan lama.
- `dotnet test`: 1267 lulus, dua larian berturut-turut.

## 1.0.22 — 19 Oktober 2026

- Membuka Tetapan/Akaun idMe tidak lagi mengecilkan tetingkap utama yang dimaksimumkan.
- Label navigasi anjal tidak lagi meminta lebar teks penuh; ruang butang Autohadir dilindungi.
- Margin krip diselaraskan semasa maximize/restore.
- Dua larian suite dotnet disahkan lulus; ujian meliputi keadaan tetingkap dan susun atur 1920 px dengan font diskala.
- Tiada perubahan data kehadiran, kredensial, PWA atau Apps Script.

## 1.0.21 (ujian tambahan; tiada perubahan binary) — Ujian Penghantaran PDPR (Pembelajaran di Rumah) ke MOEIS (2026-10-08)

**Matlamat & Semantik.**
Mengikut semantik MOEIS pengguna, Kategori A (`PEMBELAJARAN DI RUMAH`, kod `A1`) dikira HADIR dalam sistem sekolah, tetapi maklumat ketidakhadiran fizikal dan sebab PDPR KEKAL mesti dihantar ke MOEIS:
1. Kotak semak kehadiran fizikal portal MOEIS (`case-hadir`) dinyahsemak bagi membolehkan pemilihan Kategori A dan Sebab A1 (PEMBELAJARAN DI RUMAH).
2. Kelas semua-PDPR (atau campuran hadir fizikal dan PDPR tanpa murid tidak hadir biasa):
   - Dikira 0 tidak hadir dalam sistem sekolah (`tidakHadir: 0`).
   - TIDAK diringkaskan kepada pintasan semua-hadir kosong (`[]`), sebaliknya membina tugasan membawa murid PDPR (`SemuaHadir = false`).
3. Pengesahan baca semula mengesahkan pemilihan Kategori A dan Sebab A1 serta status `Hadir = false` di peringkat DOM portal.

**Ujian Baharu (`desktop/HadirDesktop.Tests/PenghantaranPdprTests.cs`):**
- `BinaTugasan_KelasSemuaPdpr_BukanPintasanSemuaHadir`: Mengesahkan tugasan kelas semua-PDPR tidak menjadi pintasan `SemuaHadir = true`, dan senarai `TidakHadir` membawa murid PDPR bersama Kategori "A" dan Sebab "PEMBELAJARAN DI RUMAH".
- `PenghantaranPdpr_HantarDanSahkanBerjaya`: Mengesahkan aliran penuh penghantaran bagi seorang murid PDPR (menyahsemak kotak hadir fizikal, menetapkan Kategori A dan Sebab A1, simpan & sahkan, disahkan berjaya pada baca semula).
- `PenghantaranCampuran_SakitDanPdpr_Berjaya`: Mengesahkan penghantaran campuran (1 SAKIT DEMAM, 1 PDPR, 1 Hadir biasa) mengisi kedua-dua murid secara tepat dan melepasi pengesahan baca semula.

**Hasil Ujian:**
- `dotnet test desktop/HadirDesktop.sln`: 1159 lulus / 0 gagal (naik daripada 1156; +3 ujian unit).

## 1.0.21 — Jaminan struktural: butang Autohadir kekal kelihatan dalam bar status (2026-10-06)

**Punca & Matlamat.** Pada pemasangan sebenar 1.0.20 di PC pemilik (18:35, luar waktu aktif), bar status terpotong selepas pemisah kedua (butang Autohadir, label Kitaran dan nav hilang). Punca: teks Kitaran luar waktu aktif (536 px) + Backend langsung (244 px) menjadikan jumlah tetap langsung 1162 px > 1082 px lebar bar status, menyebabkan WinForms menggugurkan lukisan item terkeluar. Ujian lama terlalu lemah kerana hanya mengukur teks pendek.

**Reka bentuk & Pembetulan.**
1. **Jaminan struktural lebar label:** Memperkenalkan kelas `LabelStatusTerhad` (subkelas `ToolStripStatusLabel`) yang menghormati had lebar dalam `GetPreferredSize` apabila `AutoSize=false`.
   - Had maksimum: Keadaan (`_stateLabel`) 230 px, Backend (`_backendLabel`) 260 px, Kitaran (`_kitaranLabel`) 230 px.
   - Pada tetingkap lalai (1100x750, DisplayRectangle ~1082 px), jumlah tetap terhad + butang (84 px) + krip (18 px) + padding + margin = ~988–1012 px <= 1050 px, meninggalkan simpanan >= 30 px (didapati ~70–100 px) untuk `_navLabel` (Spring).
2. **Ringkaskan mesej luar waktu aktif:** Teks paparan diringkaskan kepada `Kitaran: mati (luar 06:30–17:00)` (~180 px, muat kemas tanpa terpotong). Ayat penuh asal disimpan dalam `ToolTipText`: `Kitaran: mati — di luar waktu aktif (06:30–17:00, Isnin–Jumaat) — disambung sendiri dalam waktu itu`.
3. **ToolTip lengkap bagi setiap label:** Setiap label status tetap (`_stateLabel`, `_backendLabel`, `_kitaranLabel`) dan butang Autohadir mempunyai `ToolTipText` bermakna supaya teks penuh sentiasa boleh dibaca walaupun terpotong kemas.
4. **Butang Autohadir:** Kekal item TERAKHIR, 84 px, `Overflow=Never`, margin krip 18 px.
5. **Ujian senario terburuk diperkukuh:** Menetapkan string panjang maksimum (536 px kitaran, backend penuh) sebelum pengukuran dan mengesahkan jaminan struktural, bounds butang, dan kehadiran ToolTipText tidak kosong.

**Bahagian A: Warna status Kredensial idMe (`IdMeSettingsDialog`)**
- Membezakan status simpanan kredensial secara visual:
  - `Kredensial: ada (pengguna …)` -> `Color.SeaGreen` (hijau).
  - `Kredensial: tiada (belum disimpan pada PC ini).` -> `Color.Firebrick` (merah).
  - `Tetapan disimpan. Kredensial TIDAK disimpan …` -> `Color.Firebrick` (merah).
  - `Kredensial: ROSAK …` -> `Color.Firebrick` (merah).
  - Mesej simpanan berjaya -> `Color.SeaGreen` (hijau).
- Menambah sifat `public Color WarnaStatus => _lblStatus.ForeColor;` untuk ujian unit tanpa menyentuh DPAPI/kredensial sebenar (`IdMeSettingsDialogWarnaStatusTests.cs`, 5 ujian lulus).

**Bahagian B: Penghantaran MOEIS bagi kelas semua-hadir**
1. **Apps Script (`HadirWeb.gs`):**
   - Mengubah `hadirMoeisJobBuatDiBawahLock_`: Simpan kelas semua-hadir kini mencipta atau menyegarkan job `menunggu` dengan senarai murid `[]`, bukan membatalkannya.
   - `hadirMoeisSahkanLengkap_` membenarkan senarai kosong apabila bendera `semuaHadir` benar.
   - `hadirBacaJobPeta_` memetakan senarai kosong kepada `bilTidakHadir = 0`.
   - `hadirMoeisJobSelesaiSah_` mengesahkan `bilTidakHadir === 0` dan `.every()` atas senarai kosong bernilai benar.
2. **Desktop (`KerjaPenuh.cs` & `PenghantaranMoeis.cs`):**
   - Menambah sokongan medan `BilHadir`, `BilMurid`, `SemuaHadir` dan sifat `MenegaskanSemuaHadir` pada `KerjaPenuh`.
   - `PembinaTugasanPenghantaran.DaripadaKerja` menerima senarai kosong HANYA jika `MenegaskanSemuaHadir` benar; menolak fail-closed jika data tidak lengkap/samar.
   - Aliran semua-hadir: Buka kelas, JANGAN ubah sebarang baris (tiada tanda, tiada pilihan sebab/kategori), tekan Kemaskini dan Simpan/Simpan & Sahkan.
   - Baca semula wajib mengesahkan `bilHadir == jumlahMurid` dan `bilTidakHadir == 0`. Gagal jujur jika MOEIS menunjukkan sebarang ketidakhadiran.
   - Mesej dilaporkan: `Semua hadir (N murid) — disahkan tanpa perubahan baris; hadir X/N.`
3. **Kad Web (`app.js`):** Memastikan kad bertukar `Selesai MOEIS` apabila job semua-hadir berjaya.
4. **Ujian Unit Baharu:**
   - `PenghantaranSemuaHadirTests.cs` (4 ujian: bina diterima bila lengkap, bina ditolak bila samar, aliran tidak menyentuh baris, pengesahan gagal jujur bila MOEIS tunjuk ketidakhadiran).

### Ujian
- `desktop/HadirDesktop.sln`: semua lulus / 0 gagal (dua larian berturut-turut).
- `tests/*.cjs`: 42 lulus / 0 gagal.

## 1.0.20 — Butang Autohadir kembali ke dalam bar status (2026-10-06)

**Punca & Matlamat.** Pemilik meminta butang "Autohadir" diletakkan terus ke dalam bar bawah (bar status) supaya kemas, tanpa butang terapung yang menindih paparan halaman ("masukkan dalam bar bawah tu biar kemas. sesuaikan saiz."). Pada 1.0.17 butang tidak kelihatan kerana kandungan tetap bar (1126 px) melebihi DisplayRectangle (1082 px).

**Reka bentuk & Pembetulan.**
1. `_autohadirButton` (ToolStripButton) menjadi item TERAKHIR `_statusStrip` selepas `_navLabel` (Spring). Kawalan terapung (`Button` anak borang, BringToFront, Anchor, listener Layout) dibuang sepenuhnya.
2. Penjimatan ruang melalui pemadatan format label (tanpa membuang maklumat):
   - `LabelBackend`: `Backend: konfigurasi tersedia (rahsia enjin + apiUrl sah)` (375 px) -> `Backend: sedia (rahsia + apiUrl sah)` (193 px) — jimat 182 px.
   - `LabelKitaran`: `Kitaran: seterusnya lebih kurang 16:30 (setiap 10 minit)` (369 px) -> `Kitaran: 16:30 · setiap 10 minit` (163 px) — jimat 206 px.
   - Teks penuh kedua-dua label disimpan dalam `ToolTipText` masing-masing (`_statusStrip.ShowItemToolTips = true`).
3. Butang kompak: ikon 16 px + teks "Autohadir" + padding kecil (84 px pilihan, ≤ 95 px); `Overflow = ToolStripItemOverflow.Never`.
4. Ruang krip: Margin kanan 20 px mengasingkan butang daripada `SizingGrip` (~18 px) di penjuru kanan bawah, memastikan `Bounds.Right <= DisplayRectangle.Width - grip`.
5. Lebar tetap keseluruhan pada saiz lalai (1100x750, klien 1084 px): 658 px (Keadaan ringkas) hingga 815 px (Keadaan panjang), memberi baki 254–411 px untuk `_navLabel` (Spring).
6. Menu dulang yang sama: instance tunggal `TrayHost.MenuDulang` dibuka ke atas diapit kawasan kerja skrin; togol klik kedua menutup menu.

### Ujian
1143 lulus / 0 gagal.
- Ujian kawalan ukuran baharu mengesahkan preferred size + grip + padding <= DisplayRectangle.Width pada saiz lalai 1100x750 dan pelbagai lebar (1280, 1920).
- Ujian keutamaan limpahan (`Overflow = Never`) pada lebar kecil (<1100).
- Ujian togol klik dan instance tunggal MenuDulang dikekalkan.

## 1.0.19 — Ikon dulang: salinan persendirian, bukan Bitmap dikongsi (2026-10-06)

**Bukti kegagalan** (10 larian penuh pada 1.0.18; 1 gagal):

```
Failed HadirDesktop.Tests.IkonDulangTests.SetiapIkon_BukanNull_16x16(fungsi: LoginIdMe) [2 ms]
System.InvalidOperationException : Object is currently in use elsewhere.
   at System.Drawing.Image.get_Width()
```

**Punca.** `IkonDulang.Untuk()` memulangkan SATU Bitmap dikongsi daripada
`Cache` untuk sepanjang hayat proses. xUnit menjalankan kelas ujian secara
selari, jadi satu benang membaca `Size` semasa benang lain menyentuh Bitmap yang
sama, dan GDI+ melontar ralat. Dalam aplikasi, mana-mana bacaan ikon di luar
benang UI boleh gagal dengan cara yang sama. `PenamaIkon_SamaDenganUntuk`
menegaskan perkongsian itu (`Assert.Same`).

**Pembetulan.**
- `IkonDulang.Untuk` masih melukis sekali (Bitmap induk dalam `Cache`, di bawah
  `Kunci`). Ia memulangkan salinan dalam yang dibuat di dalam kunci yang sama:
  bait piksel 32bppArgb disalin melalui `LockBits` + `Marshal.Copy`. Bitmap induk
  tidak pernah keluar dari kelas. `Image.Clone()` tidak dipakai kerana GDI+ boleh
  berkongsi data imej antara klon. Rupa tidak berubah kerana piksel disalin tepat.
  `Lukis()` tidak berubah.
- Pemilik melupuskan salinan mereka:
  - `TrayHost.Dispose` melupuskan menu, kemudian imej item. Ia kini idempoten.
  - `PanelFungsi.Dispose(bool)` melupuskan imej butang selepas `base.Dispose`.
  - `ButangAutohadir`: imej dilupuskan pada `Disposed` butang.
- Tiada kod aplikasi menyimpan atau melupuskan ikon milik pemilik lain.

### Ujian

1145 lulus / 0 gagal. Perubahan:
- `IkonDulangTests`:
  - `Assert.Same` diganti dengan `NotSame` + cap piksel SHA-256 yang sama.
  - Salinan sama tepat dengan `Lukis()` bagi setiap fungsi.
  - Melupuskan satu salinan tidak menjejaskan panggilan berikutnya.
  - 400 panggilan selari dengan 8 benang (baca `Width` + `DrawImage`) tanpa ralat.
  - Ketakserupaan antara fungsi masih disemak melalui cap piksel.
- `TrayHostSemuaFungsiTests` / `PanelFungsiTests` / `ButangAutohadirTests`:
  - Ikon disemak melalui kandungan, bukan identiti.
  - Setiap item/butang mempunyai instance sendiri.
  - Imej dilupuskan bersama dulang/panel, dan dulang boleh dilupuskan dua kali.
- `PanelFungsiRenderQaTests` melupuskan salinan yang dilukisnya.

## 1.0.18 — Butang Autohadir terapung (pembetulan 1.0.17) (2026-10-06)

**Punca.** Pada 1.0.17 `_autohadirButton` ialah item terakhir `_statusStrip`.
Pada saiz lalai 1100 px, bar status selebar 1082 px tetapi kandungan tetapnya
1126 px (refresh 144 + Keadaan 220 + Backend 375 + Kitaran 369 + 3 pemisah).
StatusStrip tidak melukis item yang terkeluar dari tepi kanan (tiada overflow
chevron), jadi `_navLabel` dan butang itu hilang. `Spring` pada `_navLabel` tidak
membantu kerana kandungan tetap sudah melebihi lebar.

**Bukti.** Probe dalam proses (`new MainForm()` + refleksi) menunjukkan 9 item
dengan butang bertanda `owner=strip`. Dalam aplikasi sebenar, UIAutomation hanya
melihat 6–7 anak StatusStrip, dan tangkapan piksel pada hujung kanan bar hanya
menunjukkan krip saiz.

**Pembetulan.**
- `ButangAutohadir.Pasang(borang, bar, tray)` membina `Button` terapung (Flat,
  Firebrick, teks putih tebal, ikon `SemuaFungsi`, `Anchor = Bottom|Right`,
  ToolTip). Butang ditambah ke `borang.Controls` dengan `BringToFront()` (di atas
  WebView2) dan diletakkan oleh fungsi TULEN `KedudukanButang`: bawah butang =
  `bar.Top`, kanan = klien − 8 px, tidak pernah negatif. Kedudukan dikira semula
  pada `Layout` borang dan apabila saiz/kedudukan bar atau butang berubah.
- Klik tidak berubah: menu `TrayHost.MenuDulang` yang sama, `KedudukanMenu`
  (ke atas, diapit WorkingArea), dan togol klik kedua (`BaruDitutupKlikLuar`).
- `MainForm`: `_autohadirButton` kini `Button`, dipasang selepas
  `Controls.Add(_statusStrip)`. `_statusStrip.Items` kembali kepada susunan
  1.0.16 (8 item).

**Pengesahan probe selepas pembetulan** (MainForm sebenar, klien 1084x711): bar
`top=688`, butang `{X=973,Y=654,W=103,H=34}` (bawah 688 = atas bar, kanan 1076 =
1084 − 8), dan indeks-z 0. Selepas saiz 600x500: bar 438, butang Y=404, X=473.
Probe ialah diagnostik sementara dan bukan sebahagian daripada suite ujian.

### Ujian

`ButangAutohadirTests` (23), contoh:
`dotnet test desktop/HadirDesktop.sln --filter "FullyQualifiedName~ButangAutohadir"`.
Borang ujian 1100x750 berbentuk MainForm, dengan bar status yang sengaja penuh,
dipasang melalui `Pasang` yang sama:

- Butang berada dalam `Controls` borang dan bukan item bar.
- Anchor Bawah|Kanan, indeks-z 0.
- `Bounds.Bottom == bar.Top`, rata kanan, dalam klien.
- Saiz 420x320 / 800x600 / 1100x750 / 1920x1040.
- Teks, ikon, gaya.
- Klik membuka menu yang SAMA (`SourceControl` = butang); klik kedua menutup.
- `KedudukanButang` tulen.
- Pengawal sumber: bar status 8 item tanpa Autohadir, `Pasang` selepas
  `Controls.Add(_statusStrip)`, dan tiada `new ContextMenuStrip` selain TrayHost.

Ujian lama yang mengandaikan butang dalam bar status telah diganti.

Tidak diuji secara automatik: rupa butang di atas WebView2 yang sedang memaparkan
portal, dan laluan tetikus sebenar untuk togol klik kedua.

## 1.0.17 — Butang "Autohadir" pada bar status (2026-10-06)

Permintaan pemilik: dalam aplikasi juga perlu ada butang, contohnya di hujung
kanan bawah, yang membuka menu sama seperti klik di dulang.

- `TrayHost.MenuDulang` mendedahkan `ContextMenuStrip` milik NotifyIcon (satu
  instance; tiada menu kedua). `TunjukMenu(Control, Point)` membuka menu itu
  secara togol (menutupnya jika sudah dipapar). `BaruDitutupKlikLuar()` merekod
  penutupan `AppClicked`: penapis menu WinForms menutup menu sebelum butang
  menerima klik, jadi tanpanya klik kedua akan membuka semula menu, bukan
  menutupnya.
- `ButangAutohadir.cs` (baharu): `Bina(tray)` membina `ToolStripButton`
  "Autohadir" (ikon `IkonDulang.SemuaFungsi`, `ImageAndText`, tip). Fungsi TULEN
  `KedudukanMenu(butangSkrin, saizMenu, kawasanKerja)` meletakkan menu di atas
  butang (sudut kanan-bawah menu = sudut kanan-atas butang), kemudian
  mengapitnya dalam `Screen.FromControl(bar).WorkingArea`.
- `MainForm.BuildLayout`: `_autohadirButton = ButangAutohadir.Bina(_tray)`
  ditambah SELEPAS `_navLabel` (Spring), jadi ia item terakhir dan paling kanan.

### Ujian

`ButangAutohadirTests` (+14), contoh:
`dotnet test desktop/HadirDesktop.sln --filter "FullyQualifiedName~ButangAutohadir"`.

- `MenuDulang` ialah instance yang membawa `ItemMenu`.
- `TunjukMenu` dua kali → dibuka kemudian ditutup.
- Butang: teks, ikon, gaya dan tip.
- `PerformClick` membuka menu yang SAMA (`SourceControl` = bar, bilangan item
  tidak berubah); klik kedua menutupnya.
- `KedudukanMenu`: di atas dan sejajar kanan, apitan kanan / bawah / atas /
  kiri, dan monitor kedua.
- Pengawal sumber MainForm: susunan penuh `_statusStrip.Items` dengan
  `_autohadirButton` sebagai item terakhir selepas `_navLabel`, dan tiada
  `new ContextMenuStrip` selain dalam TrayHost.

Tidak diuji secara automatik: laluan tetikus sebenar (MouseDown → penapis menu →
Click) untuk togol klik kedua, dan rupa menu pada skrin sebenar.

## 1.0.16 — Ikon menu dulang + panel "Semua fungsi" (2026-10-06)

Permintaan pemilik: butang dulang perlu ada UI, dan satu butang untuk melihat
semua butang lain.

### `IkonDulang.cs` (baharu)

- Ikon 16x16 dilukis dalam kod (System.Drawing). Tiada fail imej ditambah ke
  repo dan tiada fail ikon luar dibaca. Setiap ikon ialah petak bucu bulat
  berwarna dengan tepi lebih gelap, padding 1px dan glif putih antialias, jadi ia
  kelihatan pada menu terang dan gelap.
- `Untuk(FungsiDulang)` + penama (`Tunjuk()`, `Keluar()`, …) mengembalikan
  Bitmap tercache yang dikongsi. `Lukis()` melukis Bitmap baharu untuk ujian.

### `PanelFungsiBina.cs` (baharu) — fungsi TULEN

- `enum FungsiDulang` (satu nilai bagi setiap item dulang) dan `JenisFungsi`
  (`Perintah`, `Togol`, `PanelIni`).
- `Senarai()` mengembalikan empat kelompok (Paparan / Tetapan / Penghantaran /
  Sistem) yang mengandungi `ItemFungsi(Fungsi, Label, Penerangan, Jenis)`. Label
  diambil daripada `DemoLabel` sahaja, jadi teks panel sama dengan teks dulang.

### `TrayHost.cs`

- Item **Semua fungsi…** ditambah sebagai item kedua, selepas **Tunjuk**, dengan
  event `SemuaFungsiRequested`. Teks dan susunan item lain tidak berubah.
- Setiap item perintah dan togol mempunyai `Image` daripada `IkonDulang`. Baris
  status dan pemisah tidak berikon.
- `Laksana(FungsiDulang)` membangkitkan event perintah. Klik dulang dan butang
  panel menggunakan laluan yang sama.
- `KeadaanTogol` (nilai `null` jika togol tidak dipapar) dan `TetapkanTogol`
  menyelaraskan `Checked` tanpa menjalankan handler klik. Selepas itu nilai
  ditulis SEKALI melalui callback sedia ada (`autostart.Daftar/Buang` atau
  `hantarAutoTulis`). Nilai ditulis walaupun sama dengan nilai semasa, supaya
  stor tetap selaras jika tanda dulang sudah lapuk.
- `TeksStatus` mengembalikan teks baris status dulang (baca sahaja).

### `PanelFungsi.cs` (baharu)

- Tetingkap non-modal (`Show()`), 566 px lebar pada fon lalai; tingginya mengikut
  kandungan (TableLayoutPanel + GroupBox).
- Susun atur: setiap kelompok ialah grid dua lajur TETAP yang sama. Lebar
  lajur butang dikira daripada label terpanjang (`TextRenderer.MeasureText`) +
  ikon + ruang dalam butang (`KiraLebarButang`), jadi tiada label terpotong pada
  DPI/fon lain. Lajur penerangan ialah 260 px. Setiap baris mempunyai tinggi yang
  sama, iaitu penerangan tertinggi (diukur dengan Label yang sama, termasuk setiap
  keadaan togol) + margin (`KiraTinggiBaris`). Butang berlabuh kiri+kanan dan
  penerangan berlabuh kiri, jadi kedua-duanya ditengahkan menegak dan tepi kanan
  butang segaris merentasi kelompok. Butang perintah memanggil callback
  `laksana`. Togol (`CheckBox`, `Appearance.Button`) dibaca melalui `bacaTogol`
  dan ditulis melalui `tetapkanTogol`. `Segarkan()` tidak menulis apa-apa.
- Item `PanelIni` (**Semua fungsi…**) dipapar sebagai butang yang dilumpuhkan.
- Butang X (`UserClosing`), **Tutup** atau Esc memanggil `Hide()`. Penutupan lain
  dibenarkan.

### `MainForm.cs`

- `SemuaFungsiRequested` → `BukaPanelFungsi()` menggunakan satu instance:
  panel dicipta sekali, kemudian `Show()`/`BringToFront()`/`Activate()`. Panel
  disambungkan kepada `_tray.Laksana`, `_tray.KeadaanTogol`,
  `_tray.TetapkanTogol` dan `_tray.TeksStatus`.
- `LaporKeadaanPortal` menyegarkan panel jika ia sedang dipapar. Panel
  dilupuskan semasa aplikasi keluar.

### Ujian

1107 lulus / 0 gagal (sebelum ini 1058; **+49**):
`IkonDulangTests` (setiap ikon bukan null dan 16x16, dicache, setiap ikon
berbeza, padding 1px, cache kekal sah selepas dulang/panel dilupus),
`TrayHostSemuaFungsiTests` (item wujud selepas Tunjuk; klik membangkitkan
`SemuaFungsiRequested`; setiap item perintah/togol berikon; teks dan susunan
item lama kekal; `Laksana`, `TetapkanTogol`, `KeadaanTogol`, `TeksStatus`),
`PanelFungsiTests` (pembina tulen: liputan setiap label, tiada label berulang,
kelompok tidak kosong; panel dibina tanpa dipapar: butang ↔ callback, togol
dibaca/ditulis, tiada medan teks, lebar 440–620 px; susun atur: setiap butang
memuatkan teksnya, lajur dan baris seragam, tepi kanan segaris, tengah menegak
butang = tengah menegak penerangan, fon lebih besar → lajur/baris lebih besar).

Tidak diuji secara automatik: rupa menu dulang sebenar (tema terang/gelap Windows)
dan fokus/bawa-ke-hadapan pada desktop sebenar. Ikon dan panel dirender ke PNG
sementara di luar repo untuk semakan visual sahaja.

## 1.0.15 — Kitaran pintar (90 s) + tetingkap waktu aktif (2026-10-06)

Log menunjukkan kegagalan MOEIS sementara (cth `halaman-tidak-sedia`) hanya
dicuba semula oleh kitaran berikutnya, 10 minit kemudian. Satu kitaran memproses
semua tugasan hari itu satu demi satu (~30 s bagi setiap kelas yang berjaya), jadi
selang tetap 10 minit melambatkan pemulihan tanpa memberi apa-apa faedah.

### `KitaranAuto.cs` — fungsi TULEN baharu

- `SelangCepatSaat = 90`, `SelangBiasaSaat = SelangMinit * 60`.
- `SelangSaat(status, bilGagal, bilBelumSiap)`: selang pantas untuk `gagal` /
  `backend-sementara-gagal` / `laporan-gagal` / `enjin-luar-talian` /
  `tiada-pemilik`. Untuk `tiada-penghantaran` / `dihantar`, selang pantas hanya
  jika ada kiraan > 0. Status null, `dimatikan` atau tidak dikenali diberi selang
  biasa.
- `SelangSaat(HasilHantarKerja?)`: gagal = cubaan yang `!Berjaya`; belum siap =
  `BilDilangkau`; `null` (tiada pass) = selang biasa.
- `WaktuAktifLulus(kini, didayakan, mula, tamat, isninJumaat)`: ciri MATI
  sentiasa lulus. Masa yang bukan `HH:mm` ketat (ASCII, 00:00–23:59) atau
  mula == tamat tidak lulus (gagal tertutup). Tetingkap ialah `[mula, tamat)`,
  boleh merentasi tengah malam. Sabtu/Ahad ditentukan oleh hari kalendar `kini`.
- `MasaSah`, `SebabLuarWaktuAktif` (nilai masa yang tidak sah tidak dipaparkan
  semula).

### `LabelKitaran.cs`

`FaktaKitaran` menerima medan baharu `SelangSaat` (pilihan).
`JadualKitaran.TickSeterusnyaSaat` mengira jadual dalam saat, dan
`LabelKitaran.TeksSelang` memaparkan "setiap N minit" atau "setiap N saat". Label
memaparkan selang AKTIF pemasa, bukan pemalar.

### `MainForm.cs`

- `_hasilPenghantaranTerakhir` diisi daripada `hasilAliran` dalam
  `selepasLoginSah` dan dikosongkan pada permulaan setiap kitaran.
- `finally` dalam `JalankanKitaranAutoAsync` memanggil
  `TetapkanSelangKitaran(KitaranAuto.SelangSaat(_hasilPenghantaranTerakhir))`.
  Kaedah itu hanya menukar `Interval` apabila nilainya berubah. Jika pemasa
  hidup, `_asasJadualTick` turut dianjak kerana pemasa WinForms memulakan kiraan
  semula. Setiap laluan gate yang menolak kitaran memulihkan selang biasa.
- Gate waktu aktif terletak SELEPAS `KenaJalan` dan sebelum
  `_kitaranAutoSedangJalan = true`, dengan gaya yang sama seperti gate lain
  (`_gateTerakhirLulus = false`, sebab, label, `return`). Pemasa tidak dihentikan.
- `KemasKiniKitaranAuto` turut menilai waktu aktif untuk PAPARAN sahaja, supaya
  label betul sebaik dialog ditutup. Syarat mula/henti pemasa tidak berubah.
- Kitaran pertama (one-shot 45 s) tidak berubah.

### `IdMeLoginSettings.cs` / `IdMeSettingsDialog.cs`

- Medan JSON baharu `WaktuAktifDidayakan` (false), `WaktuAktifMula` ("06:30"),
  `WaktuAktifTamat` ("17:00") dan `WaktuAktifIsninJumaat` (true). Fail yang
  hilang atau rosak memberi lalai dengan ciri MATI. Medan lama kekal.
- Dialog menambah kotak semak "Hadkan masa aktif…", medan Mula/Tamat dan
  "Isnin–Jumaat sahaja". Medan hanya aktif apabila kotak semak ditanda. Masa yang
  tidak sah semasa kotak ditanda ditolak SEBELUM apa-apa ditulis. Teks rosak
  dalam medan semasa kotak tidak ditanda tidak menimpa nilai sah yang tersimpan.
  Simpanan menggunakan `IIdMeLoginSettingsStore` sedia ada, dan stor kredensial
  tidak disentuh.

### Tingkah laku sempadan (mengikut reka bentuk)

- Label "di luar waktu aktif" hanya berubah pada tick berikutnya selepas
  tetingkap dibuka (paling lama ~10 minit).
- Tugasan yang dilangkau secara kekal (contohnya klaim tanpa murid) mengekalkan
  selang 90 s. Setiap kitaran membuat klaim lalu melepaskannya, tetapi tiada
  tulisan MOEIS berlaku.

### Ujian

Bukti terhad kepada ujian unit dan pengawal sumber; aplikasi tidak dijalankan
pada PC sebenar dalam slice ini.


1058 lulus / 0 gagal (sebelum ini 954; **+104**):
`KitaranAutoTests` (selang mengikut setiap status, kiraan, dan `HasilHantarKerja`),
`WaktuAktifTests` (ciri mati/hidup, sempadan mula/tamat, lintas tengah malam,
hujung minggu, format tidak sah, mula == tamat), `WaktuAktifTetapanTests`
(round-trip, fail lama/rosak, medan lama kekal),
`IdMeSettingsDialogWaktuAktifTests` (muat/simpan/tolak/aktifkan medan), dan
`LabelKitaranTests` (90 saat / 10 minit, `TickSeterusnyaSaat`, pengawal sumber
bagi susunan gate dan selang dalam MainForm).

## Pepijat BLOK: tahun MOEIS tidak pernah diterbitkan daripada nama kelas (2026-09-23)

Bukti ujian hidup 12:13 (`dev-kitaran.log`):

```
langkah=PENGHANTARAN_MULA: kelas=1 BIJAK
langkah=PENGHANTARAN_TAMAT: kelas=1 BIJAK status=kelas-tidak-dipilih
sebab=kelas tidak dijumpai dalam senarai MOEIS: 1 BIJAK.
```

**Punca.** HADIR menyimpan SATU label ("PRASEKOLAH", "1 BIJAK", "6 BIJAK"),
tetapi halaman MOEIS memisahkannya kepada DUA dropdown: `#txtThnting` (tahun)
dan `#txtNamakelas` (nama kelas SAHAJA, cth "BIJAK", dan senarainya hanya terisi
selepas tahun dipilih). `PembinaTugasanPenghantaran` menetapkan `Tahun = null`
dan tiada kod yang menerbitkan tahun daripada nama kelas, jadi langkah tahun
dilangkau sepenuhnya dan langkah kelas memadankan seluruh "1 BIJAK" terhadap
senarai yang berbunyi "BIJAK" — tiada padanan, dan kegagalan itu betul (padanan
kabur memang tidak boleh meneka).

### `HadirDesktop/KelasTahunMoeis.cs` (baharu) — fungsi TULEN

`KelasTahunMoeis.Terbitkan(nama)` → `TerbitanKelasMoeis(Ok, Tahun, Kelas, Sebab)`:

- token pertama angka 1..6 → `TAHUN SATU` … `TAHUN ENAM`;
- token pertama bukan angka (cth `PRASEKOLAH`) → tahun = token itu;
- kelas = baki token selepas token tahun (`1 BIJAK` → `BIJAK`); tiada baki →
  kelas = nama penuh, supaya padanan kabur sedia ada yang menentukan
  (`PRASEKOLAH` padan awalan dengan `PRASEKOLAH BIJAK`);
- angka di luar 1..6, angka bercampur huruf (`1A`), kosong/ruang sahaja/null →
  `Ok=false` + sebab yang boleh dibaca pemilik. Tiada tekaan senyap.

Semua keluaran huruf besar, ruang berlebihan dikecilkan.

### `HadirDesktop/PenghantaranMoeis.cs` (diubah)

Dalam `SediakanHalamanAsync`, SEBELUM langkah tahun: bila `tugasan.Tahun` kosong,
tahun+kelas diterbitkan daripada nama kelas dan dipakai untuk kedua-dua dropdown.
Kerana fungsi itu tulen dan dipanggil dari `SediakanHalamanAsync`, laluan pertama
dan baca semula selepas muat semula sentiasa memilih nilai yang SAMA. Penerbitan
gagal = `kelas-tidak-dipilih` dengan sebab penerbitan (bukti `tahun-tidak-diterbit`)
sebelum mana-mana dropdown disentuh. `Tahun` yang diberi secara eksplisit MENANG
dan dipakai seperti adanya (`Kelas` pun kekal seperti diberi).

### Apa yang TIDAK diubah

- Pemilih DOM: TIADA perubahan langsung (`#txtThnting`, `#txtNamakelas`, dan
  semua pemilih lain kekal — kesemuanya baru disahkan terhadap DOM sebenar).
- Semakan sedia ada kekal semuanya: padanan tepat→awalan→ambigu-BERHENTI,
  pagar konflik, kategori/sebab wajib, baca balik sebelum simpan, dan baca
  semula wajib selepas simpan.
- `PembinaTugasanPenghantaran` masih `Tahun = null` (HADIR tiada medan tahun);
  penerbitan berlaku di satu tempat sahaja, dalam aliran.

### Ujian

```
dotnet build desktop/HadirDesktop.sln              # Build succeeded, 0 Error(s), 1 Warning(s)
dotnet test  desktop/HadirDesktop.sln --no-build   # Passed! 596 / Failed: 0
```

596 lulus / 0 gagal (sebelum ini 564; **+32**):

- `KelasTahunMoeisTests` (25) — jadual `[Theory]`: `1 BIJAK`, `2..6 BIJAK`,
  `3 CERDIK`, `PRASEKOLAH`, `PRASEKOLAH BIJAK`, `1 BIJAK CERIA`, huruf kecil,
  ruang/tab/baris baharu berlebihan; tolakan bersebab bagi `9 BIJAK`, `0 BIJAK`,
  `7`, `12 BIJAK`, `1A BIJAK`, kosong, ruang sahaja, null; sebab menyebut julat
  1–6; enam angka menghasilkan enam label tahun BERBEZA.
- `PenghantaranTahunKelasTests` (7) — aliran penuh terhadap fixture yang membawa
  senarai `#txtThnting` SEBENAR (102=PRASEKOLAH, 73=TAHUN SATU … 79=KELAS KHAS
  RENDAH) dan senarai kelas seperti MOEIS memaparkannya selepas tahun dipilih
  (1149831=BIJAK): `1 BIJAK` → tahun 73 + kelas 1149831 dan tahun dipilih SEBELUM
  kelas (regresi langsung bagi baris log hidup di atas); `6 BIJAK` → 78;
  `PRASEKOLAH` → 102 + kelas ikut padanan awalan; nama tidak dikenali = BERHENTI
  tanpa menyentuh mana-mana dropdown dan tanpa simpan; senarai tahun kosong =
  BERHENTI tanpa simpan; `Tahun` eksplisit dipakai seperti adanya; baca semula
  memilih tahun+kelas yang sama (2× setiap satu, 1 muat semula).
- Fixture `PenghantaranMoeisTests` (`Dom`/`DomMurid`) kini membawa dropdown tahun
  seperti halaman sebenar; tiada ujian sedia ada dibuang atau dilonggarkan.

Bukti ujian tidak lompong: dengan penerbitan dilumpuhkan (`if (false && …)`),
**5 daripada 7** ujian aliran baharu GAGAL (dua yang lain memang mesti kekal
lulus: `Tahun` eksplisit, dan nama tidak dikenali yang gagal atas sebab lain);
pembetulan dipulihkan dan `dotnet test` kembali 596/0.

Amaran `CS8619` pada `MainForm.cs:168` masih yang sama seperti pada HEAD (a2cd21a).

### Disahkan vs tidak disahkan

- DISAHKAN: build + 596 ujian terhadap DOM palsu dan fungsi tulen. Tiada WebView2
  sebenar, tiada portal, tiada backend, tiada kredensial.
- TIDAK DISAHKAN HIDUP: larian sebenar `HADIR_DEV_AUTO_KITARAN=1` selepas
  pembetulan ini belum dijalankan oleh manusia, jadi `PENGHANTARAN_TAMAT` yang
  melepasi peringkat pemilihan kelas pada MOEIS sebenar belum pernah dilihat.
- TIDAK DISAHKAN: sama ada `#txtNamakelas` benar-benar terisi semula secara
  automatik (AJAX) selepas tahun ditetapkan melalui skrip, dan berapa lama.
  Nilai tahun/kelas diambil daripada DOM sebenar yang dimuat turun, TETAPI
  penetapannya melalui `PilihNilaiDropdown` belum diperhatikan hidup; jika
  senarai kelas belum sempat terisi, kegagalannya SELAMAT
  (`kelas-tidak-dipilih`/`senarai-kosong`), bukan senyap.
- TIDAK DISAHKAN: nama kelas HADIR selain `PRASEKOLAH` / `1..6 <NAMA>` (cth
  kelas khas) — ia akan ditolak dengan sebab yang jelas, bukan diteka.

## Pepijat BLOK: penghantaran MOEIS di benang KOLAM, bukan benang UI (2026-09-23)

Bukti ujian hidup 11:59 (`dev-kitaran.log`):

```
langkah=PENGHANTARAN_MULA: kelas=1 BIJAK
langkah=PENGHANTARAN_TAMAT: kelas=1 BIJAK status=gagal
sebab=Ralat teknikal semasa penghantaran MOEIS:
      CoreWebView2 can only be accessed from the UI thread.
```

Log masuk berjaya PENUH (aplikasi sampai `.../pkhem/tabguru` dengan sesi sah);
penghantaran gagal dalam &lt;1 s. Jadi bukan rangkaian, bukan sesi, bukan pemilih
DOM.

**Punca (disahkan dengan membaca kod, bukan andaian).** `MainForm` memang
memanggil laluan penghantaran melalui `PadaUiAsync`, tetapi itu hanya menjamin
benang TITIK MASUK. `AliranPenghantaranMoeis` menunggu I/O backend sebenar
dengan `ConfigureAwait(false)` (`_sumber.SemakAsync`, `KlaimAsync`), jadi
SynchronizationContext UI digugurkan dan kesinambungan yang akhirnya memanggil
`_penghantar.HantarAsync` berjalan di benang kolam. `WebView2DomMoeis` pula
menyentuh `CoreWebView2` tanpa marshalling sendiri. Perhatian penting: yang
melontar bukan `ExecuteScriptAsync` (ia dibalut cuba/tangkap yang menelan), tetapi
`_getWebView()` — iaitu membaca harta `WebView2.CoreWebView2` — yang berada DI LUAR
`try` dan memang thread-affine. Itulah sebabnya kegagalan muncul sebagai
"ralat teknikal" serta-merta dan bukan sebagai gelung "halaman belum sedia".
Laluan log masuk selamat kerana rantaiannya tidak pernah menggugurkan konteks UI.

### `HadirDesktop/MarshalUi.cs` (baharu)

`IMarshalUi.JalankanAsync<T>(Func<Task<T>>)` — seam penghantar benang UI, plus
`MarshalUiTerus` (pass-through) untuk ujian/fixture sahaja.

### `HadirDesktop/PenghantaranMoeisWebView2.cs` (diubah)

- `WebView2DomMoeis(getWebView, ui, ...)` dan
  `PenghantaranMoeisWebView2(getWebView, ui)` — marshaller **WAJIB**, tiada lalai
  senyap (`ArgumentNullException`). Lalai di sini bermakna satu tapak binaan yang
  terlupa hanya akan gagal semasa ujian HIDUP.
- Hanya TIGA primitif menyentuh CoreWebView2 — `EvalRawAsync`
  (`ExecuteScriptAsync`), `NavigasiHarian` (`Navigate`), `MuatSemula` (`Reload`)
  — dan ketiga-tiganya kini dibalut dengan marshaller. Kesemua 21 kaedah
  `IDomMoeis` dibina di atas tiga primitif itu, jadi kaedah baharu kelak
  mewarisi jaminan benang secara automatik.
- `_getWebView()` sengaja kekal TIDAK ditelan: jika akses silang-benang berlaku
  lagi, ia mesti KELIHATAN sebagai ralat teknikal, bukan merosot menjadi
  "halaman belum sedia" yang dicuba semula tanpa henti.

### `HadirDesktop/MainForm.cs` (diubah)

Kelas bersarang `MarshalUiBorang` menghantar semula ke `PadaUiAsync` sedia ada —
peraturan benang kekal di SATU tempat — dan diberi kepada `_penghantarMoeis`.

### Apa yang TIDAK diubah

- `ConfigureAwait(false)` tidak dibuang di mana-mana. Membuangnya secara
  menyeluruh bermakna satu `await` baharu tanpanya akan menghidupkan semula
  pepijat yang sama, senyap; sempadan modul yang menyentuh WebView2 kini
  menjamin benangnya sendiri.
- Pemilih DOM: TIADA perubahan langsung (`#tkh_HH`, `#kehadiran`,
  `input.case-hadir[data-idpelajar]`, `td.sebabthadir`, `.selectkategori`,
  `select[name="sebabcuti[]"].selectsebab`, `#kemaskiniKehadiran`, `#txtThnting`,
  `#txtNamakelas`, `button.simpan` / `button.simpansah`).
- Suis lalai MATI, allowlist navigasi, pagar penolakan kredensial, fail-safe
  OTP/CAPTCHA, tiada taip kredensial — semua kekal.

### Ujian

```
dotnet build desktop/HadirDesktop.sln   # Build succeeded, 0 Error(s), 1 Warning(s)
dotnet test  desktop/HadirDesktop.sln   # Passed! 564 / Failed: 0
```

564 lulus / 0 gagal (sebelum ini 558; **+6**), semuanya dalam
`PenghantaranBenangUiTests` (baharu). Ujian menggunakan benang "UI" palsu (satu
benang + giliran + `SynchronizationContext` sendiri) dan stub
`Func<CoreWebView2?>` TERIKAT-BENANG yang melontar mesej yang SAMA seperti
WebView2 sebenar bila dibaca dari benang lain:

- sapuan REFLEKSI ke atas kesemua 21 kaedah `IDomMoeis`: dipanggil dari benang
  kolam, setiap satu tidak melontar DAN menambah kiraan marshaller (kaedah seam
  baharu kelak diuji secara automatik — satu sentuhan CoreWebView2 yang tidak
  dibalut tidak boleh menyelinap masuk);
- setiap sentuhan seam benar-benar berlaku pada id benang UI, bukan sekadar
  "marshaller dipanggil";
- marshaller WAJIB pada kedua-dua pembina;
- marshalling dilumpuhkan (`MarshalUiTerus`) → kesemua 21 kaedah melontar dengan
  mesej ujian hidup yang TEPAT;
- kitaran penuh `AliranPenghantaranMoeis` dimulakan dari benang UI dengan sumber
  yang benar-benar tak segerak: dengan marshaller, baris `PENGHANTARAN_TAMAT`
  tidak lagi menyebut benang UI; tanpa marshaller, baris ujian hidup terhasil
  semula perkataan demi perkataan.

Bukti ujian tidak lompong: dengan marshalling dilumpuhkan dalam pembina
`WebView2DomMoeis`, **3 daripada 6** ujian baharu GAGAL (tiga yang lain ialah
ujian negatif/pembina yang memang mesti kekal lulus); pembetulan dipulihkan dan
`dotnet test` kembali 564/0.

Amaran `CS8619` pada `MainForm.cs` masih yang sama seperti pada HEAD (72b1429) —
hanya nombor barisnya berubah.

### Disahkan vs tidak disahkan

- DISAHKAN: build + 564 ujian terhadap benang palsu dan stub. Tiada WebView2
  sebenar, tiada pelayar, tiada portal, tiada backend, tiada kredensial.
- TIDAK DISAHKAN HIDUP: larian sebenar `HADIR_DEV_AUTO_KITARAN=1` selepas
  pembetulan ini belum dijalankan oleh manusia, jadi kita belum melihat
  `PENGHANTARAN_TAMAT` melepasi peringkat benang pada MOEIS sebenar. Kegagalan
  seterusnya (jika ada) akan datang daripada halaman — pemilih, tarikh, dialog —
  dan itu ialah kelas pepijat yang BERBEZA.
- TIDAK DISAHKAN: `MainForm.MarshalUiBorang` sendiri tidak diuji oleh xUnit
  (WinForms), sama seperti `PadaUiAsync` yang dibungkusnya; ia hanya penghantar
  satu baris. Bentuk yang sama diuji melalui `MarshalUiPalsu`.

## Cuba semula baca backend + had masa 60 s + sebab kegagalan bertingkat (2026-09-23)

Bukti ujian hidup 10:43: kitaran dev berhenti pada langkah pertama —
`keadaan=enjin-luar-talian sebab=Senarai tugasan HADIR tidak dapat dibaca
daripada backend: Masa tamat semasa memanggil HADIR 'moeisJobSenarai'`.
Pengukuran di PC pemilik: POST /exec → 302 (~2.5 s), ikut Location → 200
(1.3–2.3 s); kadangkala panggilan badan sebenar (~15 KB) melebihi 20 s, dan
kadangkala balasan ialah halaman HTML 404 (gejala penyekatan Apps Script).
Dua kelemahan: had 20 s terlalu rapat, dan SATU kegagalan sementara
membatalkan seluruh kitaran di bawah label "enjin-luar-talian".

### `HadirDesktop/HadirBackendClient.cs` (diubah)

- `TamatMasaLalai` 20 s → **60 s**, kekal boleh ditetapkan setiap instan
  klien melalui `tamatMasa`. Parameter pilihan baharu: `jedaCubaSemula`,
  `tunggu` (penyuntik jeda — ujian tidak pernah menunggu masa sebenar), dan
  `cubaanBaca`.
- Jadual jeda eksponen `JedaCubaSemulaLalai = {2 s, 6 s, 15 s}`; dengan
  `CubaanBacaLalai = 3` hanya 2 s dan 6 s pernah dijanakan (rung 15 s sedia
  jika had percubaan dinaikkan, tanpa jatuh kepada jeda pendek).
- Pagar cuba-semula berganda: HANYA panggilan baca-tulen (`bacaTulen: true`,
  kini `moeisJobSenarai` sahaja) DAN kegagalan berlabel `Sementara`.
  Klaim/lepas/selesai kekal TEPAT satu percubaan walaupun kegagalan sementara.
- Taksonomi sebab berbeza dan jelas, tiada badan/bukan rahsia disalin:
  `backend sibuk (masa tamat)` (termasuk masa tamat semasa membaca badan),
  `backend balas bukan-JSON (status N)` (halaman HTML Apps Script — status
  sahaja), `backend ralat pelayan (status N)` (5xx), dan `backend tolak:
  <ralat>` (ok:false — KEKAL, tidak pernah dicuba semula).
  `HadirBackendException.Sementara` membawa penanda kelas kegagalan ini.
  Laluan enjin luar talian sebenar (HttpRequestException) kekal tidak
  direkod sebagai sementara — senarai tiga kelas di atas tertutup.

### `KerjaHariIni.cs` / `KerjaPenuh.cs` / `PortalLifecycle.cs` / `AliranPenghantaranMoeis.cs` (diubah)

- `PermintaanKerja.Sementara` dan `SenaraiKerjaPenuh.Sementara` (lalai false)
  membawa penanda kegagalan sementara kepada panggil.
- Keadaan portal baharu `BackendSementaraGagal` (label
  `backend-sementara-gagal`, Ayat + rawak Tooltip ≤63 aksara): kegagalan baca
  SEMENTARA tidak lagi dilabel `enjin-luar-talian`; sebab kitaran mengandungi
  frasa sebab klien + "(kegagalan sementara — boleh dicuba semula)".
  Jaminan aktiviti sifar kekal sama: tiada navigasi, tiada probe sesi, tiada
  log masuk; kitaran seterusnya bertanya semula.
- Laluan penghantaran: `StatusBackendSementara` (`backend-sementara-gagal`)
  untuk kegagalan baca sementara; `StatusEnjinLuarTalian` kekal untuk enjin
  benar-benar mati, penolakan, dan ralat tidak dijangka.

### Ujian

- `HadirBackendClientCubaSemulaTests` (baharu, 11 fakta) — HttpMessageHandler
  palsu, TIADA rangkaian: masa tamat → cuba semula → berjaya; HTML 404 →
  cuba semula; 5xx → cuba semula; maks 3 percubaan + jeda 2 s/6 s direkod
  tepat; tiga sebab berbeza/betul dan tiada rahsia/IC/badan dalam mesej;
  klaim/lepas/selesai TIDAK pernah dicuba semula (termasuk untuk masa
  tamat); pemalar 60 s / {2,6,15} / maks 3 percubaan.
- Kemas kini ujian sedia ada: laluan loopback membuktikan cuba-semula dengan
  HTML mentah 2× → JSON (3 percubaan); penolakan (ok:false) = 1 percubaan dan
  sebab "backend tolak"; ujian sumber/lifecycle/aliran untuk penanda sementara
  dan label baharu.
- Pembuktian ujian menangkap pepijat: `CubaanBacaLalai` ditukar 3→1 sementara
  → **7 ujian gagal** (kemudian dipulihkan; penuh hijau semula).
- `dotnet build desktop/HadirDesktop.sln`: 0 ralat (1 amaran CS8619 di
  MainForm.cs:162 — PRInsedia ada, disahkan dengan membina teras bersih);
  `dotnet test desktop/HadirDesktop.sln`: **558/558** (asas teras 543, +15).

### Belum disahkan (perlu ujian hidup)

- Larian sebenar terhadap Apps Script dengan 60 s × maks 3 percubaan baca
  (≈3 minit paling teruk bacaan tersekat berterusan) dan kesan penyekatan
  Apps Script yang sebenar terhadap panggilan baca berulang.
- Laluan loopback/`IkutTempatan`: penanda sementara kekal false di sana
  (kegagalan loopback masih `enjin-luar-talian` — sengaja, di luar skop).

## Alat PEMBANGUN: `HADIR_DEV_AUTO_KITARAN` — satu kitaran automatik + log (2026-09-23, lalai MATI)

Ujian hidup memerlukan klik menu dulang "Log masuk idMe (atas permintaan)"
setiap kali aplikasi dimulakan semula, dan hasil kitaran itu hanya wujud pada
bar status yang hilang sebaik kitaran seterusnya berjalan. Slice ini menutup
kedua-duanya — untuk PEMBANGUN sahaja.

### `HadirDesktop/DevAutoKitaran.cs` (baharu)

Semuanya TULEN kecuali satu penulis fail:

- `PatutAutoKitaran(string? nilai)` — keputusan env, corak pembacaan yang SAMA
  seperti `RealPortalDevMode.IsTruthy` (trim + tidak peka huruf besar/kecil).
  Truthy: `1`, `true`, `ya`, `yes`, `on`. **Segala yang lain — termasuk null
  (tidak ditetapkan), kosong, ruang sahaja, `0`, `false`, `tidak` — MATI.**
- `Cipta(bool, folderAsas?)` / `DariPersekitaran()` — kilang; `folderAsas`
  membolehkan ujian menulis ke folder sementara, bukan `%LOCALAPPDATA%` sebenar.
  MATI = `LaluanLog` ialah `null`, jadi `Tulis` menjadi no-op sepenuhnya (fail
  log tidak pernah dicipta dalam pengeluaran).
- `BarisKitaran(masa, keadaan, sebabKitaran, sebabPenghantaran)` dan
  `BarisLangkah(masa, mesej)` — masa ISO dengan offset; medan kosong menjadi
  `-`; `\r`/`\n` dalam mana-mana medan dikecilkan kepada ruang supaya satu
  kitaran benar-benar satu baris.
- `TulisKe(laluan, baris)` — append, cipta folder jika perlu, dan **gagal-
  tertutup**: `IOException`/`UnauthorizedAccessException`/`NotSupported`/
  `ArgumentException`/`SecurityException` ditelan. Log pembangun tidak boleh
  menjatuhkan aplikasi.

### Wayar dalam `MainForm.cs`

- `_devAutoKitaran = DevAutoKitaran.DariPersekitaran()` dalam pembina.
- `KitaranAutoDevAsync()` dipanggil pada PENGHUJUNG `MainForm_Load` — selepas
  `EnsureCoreWebView2Async`, selepas `NavigateToFixture()`, selepas
  `RefreshEngineStatusAsync()`. Ia memanggil `CubaLoginAutoAtasPermintaanAsync()`
  — laluan PENGELUARAN yang sama, jadi setiap penjaga kekal terpakai (opt-in
  `LoginAuto`, siasatan deman, pagar penolakan, allowlist navigasi). Pengawal
  `_devKitaranSudahJalan` menjadikannya sekali sahaja; tiada pemasa di mana-mana.
- Selepas kitaran tamat, satu baris ditulis: `LabelKeadaanPortal.Teks(
  _lifecycle.Keadaan)`, `_lifecycle.Sebab`, dan `_sebabPenghantaranTerakhir`
  (medan baharu yang diisi oleh lambda `selepasLoginSah` daripada
  `HasilHantarKerja.Sebab`).
- `log:` pada `AliranPenghantaranMoeis` diberi HANYA bila mod ini HIDUP
  (`_devAutoKitaran.Dihidupkan ? LogLangkahDev : null`) — dalam pengeluaran ia
  kekal `null` seperti sebelum ini.

### `AliranPenghantaranMoeis.cs` — langkah klaim/selesai kini dilaporkan

Callback `log` sudah wujud tetapi hanya melaporkan mula/tamat penghantaran.
Ditambah `KLAIM_OK`, `KLAIM_DITOLAK`, `KLAIM_RALAT` (nama jenis pengecualian
sahaja) dan `SELESAI_OK`. Setiap mesej membawa **id tugasan / nama kelas /
status sahaja** — tiada nama murid, tiada IC, tiada id pemilik, tiada rahsia
enjin, dan mesej adaptor TIDAK dilog pada laluan `selesai`.

### Sempadan yang DIKEKALKAN

- Env MATI atau tidak ditetapkan = tingkah laku pengeluaran tidak berubah
  langsung: tiada kitaran automatik, tiada callback log, tiada fail ditulis.
- Kitaran automatik bukan pintasan: ia tidak memintas `LoginAuto`, `HantarAuto`,
  pagar penolakan, atau allowlist navigasi. Pada PC pengeluaran dengan tetapan
  lalai ia menghasilkan SIFAR aktiviti portal, sama seperti klik dulang.
- Log hanya menerima teks keadaan/sebab yang memang dipaparkan pada UI.

### Ujian

```
dotnet build desktop/HadirDesktop.sln              # Build succeeded, 0 Error(s), 1 Warning(s)
dotnet test  desktop/HadirDesktop.sln --no-build   # Passed! 504 / Failed: 0
```

504 lulus / 0 gagal (sebelum ini 469; **+35**):

- `DevAutoKitaranTests` (31) — gating: 10 nilai truthy (termasuk huruf besar dan
  bersela) HIDUP; 11 nilai lain MATI (null/kosong/ruang/`0`/`false`/`tidak`/
  `no`/`off`/`11`/`truthy`/`1 ya`); MATI = tiada laluan log dan `Tulis` tidak
  mencipta folder pun; HIDUP = laluan dalam `HadirDesktop/dev-kitaran.log`;
  tulis mencipta folder dan MENAMBAH (dua baris berturutan dibaca kembali);
  laluan tidak sah/pemacu tiada/aksara haram/null/ruang dan laluan yang
  sebenarnya sebuah FOLDER tidak melontar; bentuk baris (ISO+offset, medan
  kosong → `-`, `\r\n` dikecilkan jadi satu baris).
- `KitaranPenghantaranTests` (+4) — jejak log tepat `KLAIM_OK →
  PENGHANTARAN_MULA → PENGHANTARAN_TAMAT → SELESAI_OK`; klaim ditolak dicatat
  tanpa sebarang langkah hantar; tiada nama murid dan tiada id pemilik dalam
  mana-mana baris log; callback null = aliran tetap berjalan seperti dahulu.

Bukti ujian tidak lompong: dengan `PatutAutoKitaran` dipaksa `true`,
**11 daripada 11** kes MATI GAGAL; pembetulan dipulihkan dan `dotnet test`
kembali 504/0.

Amaran `CS8619` pada `MainForm.cs` masih yang sama seperti pada HEAD (9bce2dd) —
hanya nombor barisnya berubah.

### Disahkan vs tidak disahkan

- DISAHKAN: build + 504 ujian, semuanya terhadap fungsi tulen dan fail
  sementara. Tiada portal sebenar, tiada backend sebenar, tiada kredensial.
- TIDAK DISAHKAN (langsung): `MainForm_Load` sendiri tidak diuji oleh xUnit
  (WinForms + WebView2) — hanya fungsi tulen yang menjadi sumber keputusannya.
  Larian hidup dengan `HADIR_DEV_AUTO_KITARAN=1` belum dijalankan oleh manusia
  dalam slice ini, jadi kandungan sebenar `dev-kitaran.log` daripada larian
  hidup belum pernah dilihat.

## Pepijat BLOK: langkah "pilih aplikasi" (handoff SSO idMe → MOEIS) hilang (2026-09-23)

Ujian hidup (`HADIR_DEV_REAL_PORTAL=1`) menunjukkan gelung tanpa henti:

```
/login
-> POST /daftarawam/semakanverification
-> /loginverification/$2y$10$...        (kredensial DITERIMA)
-> (15s) https://moeispel.moe.gov.my/sahsiah/kehadiran/pkhem/tabguru
-> https://idme.moe.gov.my/login        (MOEIS halau balik: tiada sesi SSO)
-> ulang 3 kali, tiada henti
```

**Punca.** `WebView2IdMeLoginDom.SahkanSesiSelepasLogin()` (langkah 12
`IdMeLoginFlow.JalankanAsync`) menavigasi TERUS ke
`IdMeLoginEndpoints.KehadiranUrl`. Log masuk idMe yang sah tidak memberi sesi
MOEIS: sesi itu hanya terbentuk apabila pautan aplikasi MOEIS pada
`idme.moe.gov.my/list_aplikasi` diikuti (pautan itu membawa token SSO sekali
guna `token_idms=...`). Enjin Node sudah memegang peraturan ini sejak awal
(`companion/src/moeis/aplikasi.mjs` + `push.mjs`), tetapi ia TIDAK PERNAH
diport ke shell desktop. Pemilik sistem menyatakan aliran betul dengan tepat:
"kena masuk idme dulu. login. lepastu pilih aplikasi."

### Pembetulan

**1. `SahkanSesiSelepasLogin()` tidak lagi menavigasi** (`IdMeLoginWebView2.cs`).
Ia kini hanya MENGAMATI halaman yang sedang dibuka dan mengklasifikasinya
dengan `IdMeLoginSafety.TentukanStatusSelepasHantar` yang sedia ada, dengan
tinjauan bersempadan (`_masaMuatMs` kemudian poll sehingga `_masaSediaMs`)
sehingga halaman menjadi muktamad (`sesi-sah` / `kredensial-ditolak`). Halaman
yang kekal tidak muktamad dilaporkan apa adanya — tidak pernah dinaik taraf
kepada "sah".

**2. `AplikasiIdMe.cs` (baharu) — port TULEN `companion/src/moeis/aplikasi.mjs`.**
`PautanMoeisSah(href)` menuntut HTTPS + hos **TEPAT** `moeispel.moe.gov.my` +
tiada userinfo + port lalai (lebih ketat sedikit daripada companion, sejajar
dengan `IdMeLoginSafety.SahkanHos`). `PilihPautanAplikasiMoeis` mengutamakan
label "Pengurusan Murid"/"MOEIS" tetapi label ialah KEUTAMAAN sahaja — hos
ialah KEBENARAN, jadi anchor penyerang berlabel "Pengurusan Murid" tidak boleh
dipilih. `HuraiSenarai` menghurai `[{teks,href}]` secara toleran: JSON rosak,
bukan-array atau entri tanpa href = senarai KOSONG, tidak pernah melontar,
tidak pernah meneka separuh.

**3. Dua kaedah handoff pada seam `IIdMeLoginDom`** — `SenaraiAplikasiIdMe()`
(navigasi ke `list_aplikasi`, baca anchor `teks`+`a.href` **yang diselesaikan**
supaya href relatif dimutlakkan oleh pelayar SEBELUM allowlist hos memutuskan)
dan `IkutPautanAplikasiMoeis(href)` (sahkan semula href, ikut, tunggu origin
`moeispel` benar-benar muncul, BARU buka halaman kehadiran).

**4. Langkah 13 EKSPLISIT dalam `IdMeLoginFlow`.** Apabila sesi dilaporkan sah
tetapi hos masih idMe (papan pemuka), flow menjalankan handoff dan kemudian
mengesahkan sesi SEKALI LAGI; ia hanya mengaku berjaya bila status `sesi-sah`
DAN hos `moeispel.moe.gov.my` (iaitu `#kehadiran` terbukti). Apa-apa kegagalan
handoff = `handoff-moeis-gagal`, `PerluManusia=false`,
`KlasifikasiHasilLogin` → **Transient**: dicuba semula tanpa had dengan
backoff, BUKAN strike terhadap penjaga penolakan kredensial, dan **tidak
pernah** dilaporkan sebagai sesi sah.

**5. Fail-safe CAPTCHA/OTP yang tidak boleh dicapai — dibaiki.**
`SemakCaptchaOtp()` menghurai hasil `ExecuteScriptAsync` terus sebagai objek
JSON, sedangkan skripnya memulangkan RENTETAN JS. `ExecuteScriptAsync`
memulangkan pengekodan JSON bagi hasil itu, jadi setiap halaman diklasifikasi
`JsonValueKind.String` dan fungsi ini sentiasa menjawab "tiada CAPTCHA" —
cabaran OTP/2FA sebenar tidak akan pernah menghentikan aliran. Kini ia melalui
`EvalStringAsync` (corak sama seperti pengamatan sesi). Ini di luar punca
pepijat blok, tetapi ia ialah sempadan keselamatan "tiada pintas OTP/2FA" yang
arahan slice ini menuntut dikekalkan.

### Sempadan keselamatan yang DIKEKALKAN

- Handoff ialah **navigasi sahaja**: tiada kredensial ditaip, tiada kotak semak
  ditanda, tiada borang dihantar (dibuktikan oleh ujian yang mengira panggilan
  `IsiPenggunaIdMe`/`IsiKataLaluanIdMe`/`TandakanKunciKeselamatan`/
  `HantarBorangLogMasuk` — tepat SATU setiap satu bagi seluruh cubaan).
- Semakan hos ketat sebelum menaip, peraturan frasa + kotak semak, dan fail-safe
  OTP/2FA kekal tidak berubah (yang terakhir kini benar-benar berfungsi).
- Adaptor mengesahkan semula href dalam `IkutPautanAplikasiMoeis` — ia tidak
  bergantung pada pemanggilnya sudah berbuat demikian.
- Href pautan MOEIS membawa token SSO: ia tidak pernah dilog, tidak pernah
  dipaparkan, tidak pernah disimpan (`KeputusanHandoff` membawa NAMA HOS sahaja).

### Ujian

```
dotnet build desktop/HadirDesktop.sln   # Build succeeded, 0 Error(s), 1 Warning(s)
dotnet test  desktop/HadirDesktop.sln   # Passed! 469 / Failed: 0
```

469 lulus / 0 gagal (sebelum ini 430; **+39**):

- `AplikasiIdMePemilihTests` (29) — URL senarai aplikasi sama seperti companion;
  hos tepat HTTPS diterima (termasuk huruf besar dan href bertoken); `http://`,
  subdomain-tipu `moeispel.moe.gov.my.evil.com`, substring dalam query, substring
  dalam laluan, awalan `xmoeispel...`, userinfo, port bukan lalai, hos idMe
  sendiri, href relatif, `javascript:`, kosong dan null DITOLAK; label
  diutamakan; tanpa label ambil pautan MOEIS pertama; label "Pengurusan Murid"
  pada hos penyerang TIDAK dipilih; JSON rosak/bukan-array/entri bukan-objek/
  tanpa href = senarai kosong.
- `HandoffAplikasiMoeisTests` (10) — papan pemuka idMe → handoff dijalankan TEPAT
  sekali dengan href MOEIS yang betul dan sesi disahkan SEMULA selepasnya;
  handoff tidak menaip apa-apa; sudah di MOEIS = SIFAR handoff; pautan tiada →
  `handoff-moeis-gagal` tanpa sebarang navigasi; handoff dilencongkan →
  transient; handoff "ok" tetapi `#kehadiran` tidak terbukti → transient;
  pengesahan semula yang kekal di papan pemuka idMe → transient (regresi
  langsung bagi gelung hidup); `KlasifikasiHasilLogin` mengesahkan Transient;
  mod tanpa frasa masih perlu handoff sebelum diakui berjaya; kredensial ditolak
  = SIFAR handoff.

Bukti ujian tidak lompong: dengan syarat langkah 13 dilumpuhkan (`if (false)`),
**6 daripada 10** ujian aliran GAGAL; pembetulan dipulihkan selepas itu dan
`dotnet test` kembali 469/0.

Amaran `CS8619` pada `MainForm.cs` masih yang sama seperti pada HEAD (bf31a19).

### Disahkan vs tidak disahkan

- DISAHKAN: build + 469 ujian, semuanya terhadap DOM palsu. Tiada portal sebenar
  disentuh, tiada kredensial sebenar ditaip, tiada token SSO sebenar wujud dalam
  mana-mana ujian.
- **TIDAK DISAHKAN HIDUP (perlu pemilik sahkan):** DOM sebenar
  `idme.moe.gov.my/list_aplikasi` belum pernah dibaca dari aplikasi ini. Pemilih
  (`a` anchors, label "Pengurusan Murid", hos `moeispel.moe.gov.my`) diambil
  daripada `companion/src/moeis/aplikasi.mjs` yang sudah digunakan enjin Node —
  BUKAN diterbit semula daripada halaman sebenar. Jika label atau struktur
  berbeza, kegagalan adalah SELAMAT (`handoff-moeis-gagal` sementara, tiada
  tuntutan sesi sah), bukan senyap. Larian hidup berulang untuk mengesahkan
  gelung benar-benar terputus belum dijalankan oleh manusia dalam slice ini.
- TIDAK DISAHKAN: sama ada `Navigate(href)` mencukupi berbanding klik sebenar
  pada anchor itu. Companion menggunakan `page.goto(pilih.href)` (navigasi) dan
  itulah corak yang diport di sini; jika MOEIS memeriksa `Referer`, langkah ini
  perlu ditukar kepada klik sebenar.

## Dua pepijat dari ujian hidup: penjaga navigasi + HantarAuto senyap (2026-09-23)

Kedua-duanya ditemui semasa ujian hidup, kedua-duanya senyap.

**1. Penjaga navigasi tidak dibina semasa mula** (`MainForm.cs`). Pembina
membina `new NavigationGuard(_realPortal.AllowedOrigins)` — senarai KOSONG dalam
mod biasa — dan `RebuildNavigationGuard()` hanya dipanggil selepas dialog "Akaun
idMe…" ditutup. Jadi PC sekolah yang restart dengan `LoginAuto` sudah tersimpan
HIDUP tidak dibenarkan navigasi ke origin idMe/MOEIS sampai seseorang membuka
dialog itu: auto-login tersekat tanpa sebarang mesej. Pembetulan:
`RebuildNavigationGuard()` dipanggil dalam pembina (sebelum sebarang navigasi
portal; `_idMeSettingsStore` ialah pengawal medan jadi ia sudah sedia), dan
pengiraan senarai origin diekstrak ke fungsi TULEN
`MainForm.OriginsNavigasi(realPortalEnabled, realPortalOrigins, loginAuto)` yang
kini menjadi satu-satunya sumber senarai itu. Tingkah laku "dialog ditutup →
bina semula" kekal.

**2. Dialog tetapan menetapkan semula `HantarAuto` kepada MATI** (
`IdMeSettingsDialog.Simpan()`). Ia membina `IdMeLoginTetapan` BAHARU dengan tiga
medan sahaja, jadi `HantarAuto` kembali `false` — opt-in penghantaran MOEIS
dimatikan SENYAP setiap kali pemilik menyimpan tetapan. Pembetulan: `Simpan()`
kini `Baca()` dahulu dan hanya mengubah medan yang dialog ini kawal (medan yang
tidak dipaparkan tidak boleh ditetapkan semula), DAN togol itu kini kelihatan di
tempat yang sama — kotak semak "Hantar ke MOEIS secara automatik selepas log
masuk (opt-in)" selepas `_chkTanpaFrasa`, diikat pada nilai tersimpan semasa
dialog dibuka dan ditulis semula semasa Simpan. `Simpan()` dijadikan awam dan
`KotakHantarAuto` didedahkan untuk ujian (corak sama seperti `TrayHost.ItemMenu`).

### Ujian

```
dotnet build desktop/HadirDesktop.sln              # Build succeeded, 0 Error(s)
dotnet test  desktop/HadirDesktop.sln --no-restore # Passed! 430 / Failed: 0 (3 larian)
```

430 lulus / 0 gagal (sebelum ini 418; **+12**):

- `OriginsNavigasiTests` (5) — mod biasa + `LoginAuto` HIDUP mengandungi origin
  idMe + MOEIS; MATI tidak mengandungi kedua-duanya; origin portal-sebenar
  sentiasa dikekalkan (HIDUP dan MATI); mod portal-sebenar MATI tidak menambah
  originnya; penjaga yang dibina dari senarai itu benar-benar membenarkan
  `/login` idMe hanya bila `LoginAuto` HIDUP.
- `IdMeSettingsDialogHantarAutoTests` (7) — stor tetapan fail sementara, stor
  kredensial palsu (tiada DPAPI, kotak "Simpan pada PC ini" tidak ditanda jadi
  kredensial tidak pernah ditulis): tersimpan HIDUP + kotak ditanda → kekal
  HIDUP; tersimpan HIDUP + kotak TIDAK DISENTUH → kotak menunjukkan HIDUP dan
  kekal HIDUP; kotak tidak ditanda → MATI; tersimpan MATI + ditanda → HIDUP;
  medan dialog lain (`LoginAuto`, `MaksPenolakanBerturut`) tetap disimpan; label
  opt-in dan kotak itu benar-benar dalam pokok kawalan dialog.

Bukti ujian tidak kosong: dengan `HantarAuto` dipaksa `false` semula dalam
`Simpan()`, 4 daripada ujian baharu GAGAL; pembetulan dipulihkan selepas itu.

Amaran `CS8619` pada `MainForm.cs` masih yang sama seperti pada HEAD (c38ed9c).

### Disahkan vs tidak disahkan

- DISAHKAN: build + 430 ujian (3 larian berturut, semuanya 430/0).
- TIDAK DISAHKAN (langsung): pembinaan penjaga dalam pembina `MainForm` sendiri
  tidak diuji oleh xUnit (WinForms; ia memerlukan pembina penuh yang membaca
  DPAPI) — hanya fungsi tulen yang kini menjadi sumbernya diuji. Restart PC
  sebenar dengan `LoginAuto` HIDUP belum dijalankan oleh manusia dalam slice ini.

## Togol dulang "Hantar ke MOEIS (automatik)" (2026-09-23, lalai MATI)

Penghantaran automatik kini milik pemilik, bukan medan kod. Sebelum ini
`MainForm._penghantaranDihidupkan` ialah `bool` yang tiada UI — sentiasa MATI dan
tiada cara menghidupkannya. Medan itu dibuang; jawapannya kini datang dari
tetapan tersimpan dan boleh ditogol dari menu dulang.

- `IdMeLoginSettings.cs` — `IdMeLoginTetapan.HantarAuto` (bool, lalai `false`),
  disimpan dalam JSON biasa yang SAMA (`idme-login.json`, bukan rahsia).
  Gagal-tertutup: fail hilang atau rosak dibaca sebagai MATI, tidak pernah HIDUP.
  Bebas daripada `LoginAuto` — log masuk dahulu, hantar hanya bila togol ini
  hidup; `LoginAuto` HIDUP + `HantarAuto` MATI bermakna log masuk tanpa sebarang
  tulisan ke MOEIS.
- `TrayHost.cs` — parameter pilihan `hantarAutoBaca` / `hantarAutoTulis`. Item
  `DemoLabel.TrayHantarAuto` hanya muncul apabila KEDUA-DUA callback diberi
  (pemanggil sedia ada/ujian tidak terjejas). Corak sama seperti togol autostart:
  `CheckOnClick`, `Checked` diset SEBELUM langgan `CheckedChanged` — membuka menu
  tidak pernah menulis tetapan, hanya klik pemilik yang menulis. TrayHost kekal
  tanpa pengetahuan tentang stor.
- `MainForm.cs` — `dihidupkan: () => _idMeSettingsStore.Baca().HantarAuto`
  (dibaca semula setiap kitaran, jadi togol berkuat kuasa serta-merta dan kekal
  merentas restart); `HantarAutoTetapkan` membaca semula tetapan, menukar satu
  medan sahaja, kemudian `Simpan` — jadi medan dialog "Akaun idMe" tidak hilang.

### Ujian

```
dotnet build desktop/HadirDesktop.sln              # Build succeeded, 0 Error(s)
dotnet test  desktop/HadirDesktop.sln --no-restore # Passed! 418 / Failed: 0
```

418 lulus / 0 gagal (sebelum ini 403; **+15**):

- `HantarAutoTetapanTests` (7) — lalai MATI, fail tiada/rosak → MATI, simpan→baca
  kekal merentas "restart" (stor baharu pada laluan sama), MATI disimpan semula
  dibaca MATI, `HantarAuto` bebas daripada `LoginAuto`, dan medan lain
  (`MaksPenolakanBerturut`) tidak hilang bila hanya `HantarAuto` ditukar.
- `TrayHostHantarAutoTests` (7) — item tiada tanpa callback dan tiada dengan satu
  callback sahaja; `Checked` mengikut nilai tersimpan; membina menu tidak pernah
  menulis; klik menulis `true`, klik semula menulis `false`; dari keadaan HIDUP
  klik pertama menulis `false`.
- `KitaranPenghantaranTests` (+1) — togol MATI = backend tidak pernah disentuh,
  togol HIDUP = tepat satu penghantaran.

Amaran `CS8619` pada `MainForm.cs` sudah wujud pada HEAD (451f1cb) — bukan
daripada slice ini (disahkan dengan build atas pokok kerja yang distash).

### Disahkan vs tidak disahkan

- DISAHKAN: build + 418 ujian, semuanya terhadap data palsu/fail sementara.
  Tiada backend sebenar, tiada MOEIS, tiada kredensial.
- TIDAK DISAHKAN (langsung): menu dulang sebenar tidak diklik oleh manusia dalam
  slice ini, dan menghidupkan togol pada PC sebenar (yang akan membenarkan
  penghantaran sebenar ke MOEIS) belum pernah dilakukan.

## Desktop talks DIRECTLY to the HADIR backend: KLAIM → HANTAR → SELESAI (2026-09-23, default OFF)

First step towards retiring the Node engine: the desktop app can now own a task
end to end against Apps Script itself — no companion in the middle. Built,
unit-tested against fakes, and NOT wired into `MainForm` (a normal run still
produces zero backend traffic).

### `HadirDesktop/HadirBackendClient.cs` (new)

Faithful port of `companion/src/klien-hadir.mjs`:

- POST `{mode:'hadir', kaedah, argumen}` with `Content-Type:
  text/plain;charset=utf-8` and a BROWSER `User-Agent` (mandatory — without it
  Apps Script answers `/exec` with a 404 redirect whose body is not JSON);
  reply is `{ok:true,hasil}` / `{ok:false,ralat}`.
- `moeisJobSenarai(['', rahsia])`, `moeisJobKlaim([id, pemilik, mod, rahsia])`,
  `moeisJobLepas([id, pemilik, rahsia])`,
  `moeisJobSelesai([id, keputusan, mesej, bilHadirSelepas, pemilik, rahsia])`.
- Retry policy ported exactly: ONLY the read (`senarai`) is retried (3
  attempts). Claim / release / complete are NEVER retried blindly.
- `ModKlaim { Biasa, CubaSemula, Verifikasi }` preserves all THREE wire values
  (`false` / `true` / `"verifikasi"`) — the `!!` trap called out in the
  reference file cannot occur.
- Student records are REBUILT from an allowlist (`id/nama/kategori/sebab`), so
  an `ic` on the backend record has nowhere to land.
- `BackendKerjaPenuhSource` exposes the backend list through the existing
  `IKerjaPenuhSource` seam; a failed read is `TidakPasti`, never an empty list.
- The engine secret only ever lives in the request body: never logged, never in
  an exception message, never in a URL.

### `HadirDesktop/RahsiaEnjinStore.cs` (new)

Reads the companion's OWN stored config so the desktop can take its place:

- `rahsia.dat` — DPAPI CurrentUser, NULL entropy (the SAME pattern already
  proven compatible by `KredensialIdMeStore`); only `rahsiaEnjin` is taken out
  of the decrypted `{rahsiaEnjin, klien:[...]}` blob.
- `tetapan.json` — `apiUrl`, validated by a faithful port of `sahkanApiUrl`
  (HTTPS, no userinfo, host must be `script.google.com` /
  `script.googleusercontent.com`) so a tampered settings file can never
  redirect the engine secret to another host.
- FAIL CLOSED everywhere: missing/corrupt file, empty secret, or invalid
  `apiUrl` → `null` → no submission. `Status()` returns BOOLEANS only.
- `PemilikTugasanStore` gives the claim owner id, STABLE across restarts
  (enrollment device id, else a persisted random local id). The backend lets
  the SAME owner re-claim its own `sedang_dihantar` task immediately while a
  different owner waits out a 15-minute lease, so a per-run id would strand
  this PC's own interrupted task.

### `HadirDesktop/AliranPenghantaranMoeis.cs` — the cycle

When an `IHadirBackendClient` + owner id are supplied (both optional; absent =
the previous pure-submission behaviour, unchanged):

1. CLAIM FIRST, always. A refused claim (`null`) means another engine holds the
   task: SKIPPED, never submitted. There is no path that submits unclaimed.
2. Build from the CLAIMED payload (re-read by the backend under its ScriptLock),
   not from the earlier list snapshot.
3. Submit. Only a CONFIRMED result (`Berjaya`, i.e. the post-save re-read proved
   every student) is reported `berjaya`.
4. `tersimpan` is reported as `tersimpan` and NOT released — releasing would
   queue an automatic re-submission of a write that may already be on MOEIS
   (same rule as `giliran.mjs`).
5. Any other failure releases the lease; a claimed task that cannot be built
   honestly is released too (never a stranded `sedang_dihantar`).
6. `selesai` is retried up to 3 times (idempotent status update — the reason
   giliran.mjs does it, after the real 18 Sep 2026 bug where a confirmed MOEIS
   write was recorded as failed only because Apps Script answered the report
   with a 404 HTML page). The MOEIS write itself is never repeated.
7. No stable owner id → `tiada-pemilik`: no claim, no submission.
8. `bilHadirSelepas` is sent as `''`, not `0`: this adapter proves each student
   individually but never reads MOEIS's own present-count, and an invented
   number is worse than none.

### Tests

```
dotnet build desktop/HadirDesktop.sln              # Build succeeded, 0 Error(s)
dotnet test  desktop/HadirDesktop.sln --no-restore # Passed! 376 / Failed: 0
```

376 passed / 0 failed (was 313; **+63**):

- `HadirBackendClientTests` (24) — real HTTP against an in-process
  `HttpListener` fake: wire shape/headers/UA, argument order per RPC,
  `'verifikasi'` stays a string, `senarai` retried 3×, claim/release/complete
  attempted EXACTLY once, `hasil:null` = refused claim (not an error), non-JSON
  body → `Balasan bukan JSON (status 404)` without echoing the body, `ic`
  dropped, secret never in path/query.
- `RahsiaEnjinStoreTests` (22) — DPAPI round-trip in an isolated temp dir,
  corrupt blob / missing file / empty secret / corrupt settings → `null`,
  `apiUrl` host allowlist, status never exposes a value, owner id stable across
  a simulated restart.
- `KitaranPenghantaranTests` (17) — ordered trace `senarai → klaim → hantar →
  selesai`; `selesai` only after a confirmed submission; failure → `lepas`;
  adapter throw → `lepas`; `tersimpan` → report without release; refused or
  throwing claim → zero submissions; empty list → zero claims; finished /
  not-today tasks → zero claims; report failure retried 3× without release;
  default OFF → backend never touched.

### Verified vs unverified

- VERIFIED: build + 376 tests, all against fakes. No real backend/Apps Script
  call, no real claim, no real submission, no real engine secret used.
- UNVERIFIED (live): the client has never spoken to the real HADIR deployment
  from this app; the DPAPI read of the real `rahsia.dat` was NOT exercised here
  (only synthetic blobs written by the test itself, in a temp dir).
- NOT DONE (deliberately out of this slice's scope): `MainForm` still builds
  `AliranPenghantaranMoeis` with the loopback `LoopbackKerjaPenuhSource` and NO
  backend client, so the app performs zero backend traffic. Wiring the store +
  client into `MainForm` is the next step.

## Demand seam wired to the engine + portal lifecycle states (2026-09-22, default OFF)

The placeholder demand seam is gone: the app now KNOWS whether HADIR has an
unfinished MOEIS task TODAY, and the embedded WebView2 is pointed at the portal
ONLY when that answer is provably yes. Same slice also exposes the portal state
in the tray and gives the rejection guard a visible "Cuba lagi".

### Demand probe (read-only)

- `HadirDesktop/KerjaHariIni.cs` (new) — `PermintaanKerja(AdaKerja,
  EnjinBolehDicapai, Sebab, BilanganKerja)` + `IKerjaHariIniSource` +
  `LoopbackKerjaHariIniSource`. Uses the SAME authenticated loopback path as
  `LoopbackEngineStatusSource`: `GET {base}/` and the nonce is taken from the
  302 `Location` through the SAME redirect allowlist
  (`TryGetNonceFromRedirect`; nonce never logged, never in a returned string),
  then `GET /api/kerja` with header `X-HADIR-Lokal: <nonce>` and **no Origin**
  — `/api/kerja` is not one of the companion's `/api/lokal/*` routes, so the
  loopback UI Origin is not an allowed Origin for it; the nonce header alone
  authorises it (companion/src/server.mjs). GET only — never mutates, never
  reads/writes the engine secret, never pairs.
- Counting rule: an entry counts only when its `status` is exactly one of
  `menunggu` / `sedang_dihantar` / `tersimpan` AND its `tarikhIso` (first 10
  chars, ordinal) equals the PC's local `yyyy-MM-dd` today.
- Honest failure taxonomy — three distinct answers, never a guess:
  * `AdaKerja=true` — at least one today job is unfinished;
  * `AdaKerja=false, EnjinBolehDicapai=true` — engine answered, nothing to send;
  * `EnjinBolehDicapai=false` — demand NOT established (engine not running,
  401/403 on handshake or list, non-201/4xx, unreadable body, timeout). This
  can never be read as "ada kerja" and never as a harmless "no work".
- The date comparison uses the PC's own date. A clock/timezone mismatch degrades
  to "no demand" (no portal activity) — documented, fail-safe direction only.

### Portal lifecycle (`HadirDesktop/PortalLifecycle.cs`, new)

`KeadaanPortal { Diam, AdaKerja, SedangLogin, PerluTindakanManusia,
EnjinLuarTalian }` decided by ONE ordered gate per cycle, single-flight:

1. owner opt-in (`LoginAuto`, default OFF) — off = `diam`, engine not even asked;
2. demand probe — unreachable/unreadable = `enjin-luar-talian`, zero portal
   activity; no unfinished task today = `diam`, zero portal activity (no
   navigation, no session probe, no login);
3. tripped rejection guard = `perlu-tindakan-manusia` BEFORE the portal is
   touched (nothing to gain by opening it);
4. only then: open the portal (`AdaKerja`) → `SedangLogin` → login manager
   (which owns the session pre-flight, the indefinite backoff retry, and the
   credential-rejection guard) → success = `AdaKerja` (work still waiting),
   `PerluManusia` = `perlu-tindakan-manusia`, transient = `AdaKerja` (retrying).

`LabelKeadaanPortal` maps the five states to text for the tray row, the tray
tooltip (truncated to the WinForms 63-char `NotifyIcon.Text` limit so a long
status line can never throw) and the status strip.

### Wiring

- `HadirDesktop/MainForm.cs` — `AdaKerjaMenungguAsync()` (the ONE demand seam,
  previously hardcoded `false`) now awaits the real loopback probe and returns
  true only for `EnjinBolehDicapai && AdaKerja`; the tray's "Log masuk idMe
  (atas permintaan)" runs ONE lifecycle cycle; `OpenPortalDemandAsync` navigates
  the embedded WebView2 to the MOEIS attendance URL only from the lifecycle and
  only when the navigation allowlist already permits it; the status strip shows
  the portal state; `CubaLagiPortalAsync` clears the guard and re-runs one
  cycle; the new `HttpClient` is disposed in `FormClosing`.
- `HadirDesktop/TrayHost.cs` — a disabled status row (`Keadaan portal: …`) plus
  a "Cuba lagi (kosongkan penolakan)" menu item; `SetPortalKeadaan` updates the
  row and the tooltip on state changes only (no polling, no timer anywhere).
- `HadirDesktop/IdMeLoginFlow.cs` — added
  `IdMeLoginDemand.CubaAutoDenganPermintaanAsync(bool adaKerja, ct)` so the
  already-probed demand is reused instead of probing the engine twice (the
  opt-in switch is still applied inside it).
- `HadirDesktop/EngineEndpoints.cs` — `KerjaPath = "/api/kerja"`.

### Bug found and fixed while testing (both single-flight owners)

A cycle whose awaits ALL complete synchronously finished inside the call itself,
so the `finally` that clears `_dalamPenerbangan` ran BEFORE the entry point had
stored the task — leaving a stale completed task that silently turned every
LATER cycle/attempt into a no-op. Fixed with `await Task.Yield()` before any
work in `PortalLifecycle.TerasAsync` and `IdMeLoginManager.TerasAsync`.
Regression test: `IdMeLoginManagerTests.DuaCubaanBerturutan_…`.

### Tests

`dotnet build desktop/HadirDesktop.sln` → **Build succeeded, 0 Warning(s),
0 Error(s)**. `dotnet test desktop/HadirDesktop.sln --no-restore` →
**249 passed / 0 failed** (was 189; +60). New: `PortalLifecycleTests` (23) —
empty queue = zero portal/login/session activity, one waiting task = exactly one
login attempt (and a session-valid pre-flight that submits nothing), engine
offline = `enjin-luar-talian` with zero activity, tripped guard = stop until
`Cuba lagi` (and 0 = never stop), single-flight, state labels/tooltip limits;
`KerjaHariIniSourceTests` (36) — pure counting rules (status + today only,
unexpected body = `null`, never zero) and real HTTP integration against an
in-process companion stand-in (paths called, nonce in the HEADER, NO Origin,
401/403, unreadable body, no engine, handshake failure, cancellation, nonce
never leaked, HTTP 500/`ok:false`/timeout → never "ada kerja").

### Review pass (MiMo, 2026-09-22) — fixes folded into this slice

Independent review of the same diff; findings fixed in-place and the counts
above reflect them:
- SEDARGAH — a silent `catch` on the demand-probe path could swallow a real
  failure; changed to a throwing path covered by a test.
- BLUEPRINT.md previously claimed a stale count (237); corrected to 249 with
  per-class counts re-measured via `dotnet test --list-tests`.
- RENDAH (cosmetic, reported only) — tray label `&` mnemonic; `FormClosing`
  hiding to tray keeps the cycle alive (intended design).
- Open owner decisions: navigation-allowlist strictness vs real-portal mode,
  and confirming that an unverifiable post-submit counts as "transient" (retry
  without a ceiling). Neither is a bug; both are owner policy.

### Verified vs unverified

- VERIFIED: build + 249 tests, all fakes; no engine, no idMe/MOEIS, no
  credential value, no pairing, no engine secret anywhere in this slice.
- UNVERIFIED (live): `GET /api/kerja` has never been exercised against the real
  companion engine from this app (the path/Origin rule is taken from
  server.mjs, and the parent confirmed the auth shape), and the portal-opening /
  login path has never been run end to end — `LoginAuto` stays OFF by default,
  so a normal run performs zero portal activity.

### Live test caught a real bug — demand seam auth was wrong (2026-09-22)

A live read-only probe against the REAL engine showed `/api/kerja` returns
**401 "Token tidak sah"** without a Bearer token — that route sits behind the
companion's Bearer-admin gate, not the nonce gate. The demand seam as first
committed would therefore never see work. Fixed: the companion now serves a
nonce-only read-only route `/api/lokal/kerja-hari-ini` (returns the same
`kerjaSenaraiDisensor` list, no engine secret), and the desktop source calls
it. Live-verified: `GET /api/lokal/kerja-hari-ini` → 200 with a sanitized
20-item list. Companion +4 tests (`kerja-hari-ini-lokal.test.mjs`).

## Shared idMe credential + demand-only auto-login in embedded WebView2 (2026-09-22, default OFF)

Owner goal: fully automatic — app stores the idMe password locally (DPAPI),
logs in automatically ONLY when there is unfinished attendance to submit, keeps
the portal in the tray with no separate Edge popup, zero portal/login activity
when the queue is empty.

### What was built (all default OFF, fixture-tested, no production writes)

- `HadirDesktop/KredensialIdMeStore.cs` — reads/writes the SAME `kredensial.dat`
  as the companion engine (DPAPI CurrentUser, null entropy, JSON
  `{pengguna,kataLaluan,kunciKeselamatan}`). No plaintext fallback.
- `HadirDesktop/IdMeLoginSafety.cs` — pure safety gates (HTTPS+exact-host check,
  phrase decision, session classification, narrow credential-rejection regex,
  OTP/CAPTCHA evidence set).
- `HadirDesktop/IdMeLoginFlow.cs` — pure staged flow (port of
  `jalankanLoginAutoTeras`) + `IdMeLoginManager` (single-flight, indefinite
  exponential-backoff retry for transient, the ONE rejection guard) +
  `IdMeLoginDemand` (demand-only trigger: waiting-HADIR-task is the only signal).
- `HadirDesktop/PenjagaPenolakanKredensial.cs` — consecutive CREDENTIAL-rejection
  guard (default 5, 0 = never stop, one-click "Cuba lagi"), app-owned JSON state.
- `HadirDesktop/IdMeLoginWebView2.cs` — production DOM bridge over
  `CoreWebView2.ExecuteScriptAsync` (types IC/password only after every gate;
  OTP/CAPTCHA fail-safe returns sanitized URL+element diagnostic). NOT live-verified.
- `HadirDesktop/IdMeSettingsDialog.cs` — "Akaun idMe" settings (masked entry,
  "Simpan pada PC ini", "Padam kredensial", status shows only masked user;
  rejection-guard N + "Cuba lagi").
- `HadirDesktop/IdMeLoginSettings.cs` — non-secret opt-in switches (LoginAuto OFF,
  BenarkanTerusTanpaFrasa OFF, MaksPenolakanBerturut = 5).
- `HadirDesktop/MainForm.cs` / `TrayHost.cs` / `DemoLabel.cs` — tray "Akaun idMe…"
  + "Cuba log masuk" wiring; navigation allowlist widens to idMe/MOEIS origins
  ONLY when the owner enables auto-login. No timer, no keepalive loop.

### Owner policy (final, supersedes the earlier 6/hour + 24/day ceiling)

- NO hourly/daily ceiling. Pre-flight/session checks never consume budget; only
  an actual credential submission counts.
- Only an EXPLICIT "wrong password / wrong IC" rejection advances the guard;
  everything else (network/timeout/host/page-not-ready/busy/ambiguous/session/
  server) retries INDEFINITELY with exponential backoff.
- Guard is owner-configurable (0 = never stop, default 5) + one-click "Cuba lagi".
- OTP/CAPTCHA still stops for the owner; security-phrase/checkbox is a normal step.

### DPAPI compatibility (verified WITHOUT printing the value)

A throwaway .NET 8 probe (`%LOCALAPPDATA%/Temp/hadir-dpapi-probe`, not in repo)
read the real companion blob via `ProtectedData.Unprotect(bytes, null,
CurrentUser)`: `boleh-nyahsulit=True`, `json-sah=True`, all 3 fields present,
masked user `8***`, `keputusan=SERASI`. The blob formats ARE compatible — the
owner does NOT need to re-type the password; the shared store works as-is.

### Tests

`dotnet test` (desktop): **189 passed / 0 failed** (was 99). New suites:
`KredensialIdMeStoreTests`, `IdMeLoginSafetyTests`, `PenjagaPenolakanKredensialTests`,
`IdMeLoginManagerTests` (pre-flight no-budget, transient backoff retry, rejection
guard at 5, "Cuba lagi"), `IdMeLoginFlowTests` (staged flow vs scripted fake DOM:
wrong-host no typing, phrase-mismatch abort, checkbox-fail no password,
OTP stop, success), `IdMeLoginDemandTests` (zero activity when queue empty).

### Not done (out of scope for this phase, parent gate pending)

- Real live idMe/MOEIS login (hard boundary: no production writes).
- Portal lifecycle (tray hide/close on idle) and auto-send — later phases.
- Waiting-task detection is a seam (`AdaKerjaMenungguAsync()` returns false until
  the auto-send phase wires the real HADIR-record watcher).
  *SUPERSEDED (later the same day)*: the seam is now wired to the real engine
  (`LoopbackKerjaHariIniSource`, `GET /api/kerja`) and the portal lifecycle owns
  the "open the portal only when there is work" decision — see the section at
  the top of this file.
- No commit yet — awaiting the parent gate.


## Real idMe login inside embedded WebView2 — LIVE observation (2026-09-22)

Decisive gate for replacing the Edge popup with an embedded portal: does the
REAL idMe login page render and drive inside the embedded WebView2? Proven LIVE
on this machine (read-only: navigation + DOM observation only, no credentials,
no submit), behind an explicit default-OFF dev flag.

### Code (default OFF, fixture default preserved)

- `HadirDesktop/RealPortalDevMode.cs` (new) — explicit dev mode gated by
  `HADIR_DEV_REAL_PORTAL=1` (truthy only). When OFF: `AllowedOrigins` is empty,
  so the NavigationGuard keeps the fixture/loopback-only allowlist exactly as
  before. When ON: allowlist widens to the single origin
  `https://idme.moe.gov.my` and the app navigates to the real `/login` page
  instead of the fixture.
- `HadirDesktop/RealPortalObservation.cs` (new) — pure URL sanitizer for the
  dev-only observation log: keeps `scheme://authority/path`, strips query and
  fragment, and collapses any non-http(s) scheme (`data:`, `javascript:`,
  `about:`) to its scheme name so embedded payloads never leak.
- `HadirDesktop/DevDebugTransport.cs` — `FromEnvironment` now also enables the
  SAME ephemeral loopback CDP transport (random port, isolated
  `webview2-dev-<port>` profile, port file) when `HADIR_DEV_REAL_PORTAL=1` is
  set, so the production Playwright adapter can attach in that mode. Normal
  mode (neither flag) still returns null — verified.
- `HadirDesktop/MainForm.cs` — real-portal mode navigates to
  `https://idme.moe.gov.my/login`; banner/title gain a REAL-PORTAL suffix; a
  sanitized observation log (`%LOCALAPPDATA%\HadirDesktop\real-portal-observations.log`)
  records every `navigation-starting` and `new-window-requested` decision.
  `NewWindowRequested` still always blocks OS popups (`e.Handled = true`).

### LIVE result (this machine, 2026-09-22, .NET SDK 8.0.407, Node 24.19.0)

Ran `HADIR_DEV_REAL_PORTAL=1` exe + `node observe-real-portal.mjs` (9/9 checks):

- **Page renders.** WebView2 reached `https://idme.moe.gov.my/login`, title
  `Sistem Pengurusan IDentiti (idMe)`, body shows the normal login UI
  (`Daftar Masuk`, `Daftar Baru`, `Lupa Kata Laluan`, announcement banner).
  Screenshot: `%LOCALAPPDATA%\HadirDesktop\real-portal-evidence\real-portal-*.png`.
- **Normal login form (two-step).** Initial `/login` page carries ONLY the IC
  field (`name="ic"`, placeholder `Nombor Kad Pengenalan / Passport`) plus a
  hidden CSRF `_token` (value never read). No password field yet — correct:
  idMe shows the password + security phrase only on `/loginverification` after
  the IC is submitted (which this harness never does). No CAPTCHA/OTP detected
  on the initial page.
- **No popups / SSO windows / external browser.** Zero `new-window-requested`
  events during load; NavigationGuard blocked nothing on the idMe flow. The
  observation log recorded only `navigation-starting allowed=True
  https://idme.moe.gov.my/login`.
- **Playwright `connectOverCDP` attaches and reads the DOM.** Title, URL,
  IC-field presence, "Daftar Masuk" presence, body text — all read back
  concretely over the ephemeral loopback CDP endpoint.
- **Fingerprint.** UA is plain desktop Edge `Edg/153.0.0.0` (no
  `WebView2`/`EdgA` marker), so no embedded-webview signal in the UA string.
  CDP bound loopback-only (0 processes with `--remote-debugging-address`).
- **Normal mode unaffected.** `verify-normal-mode.mjs` on a normal launch: 3/3
  pass — fixture default, 0 CDP, port file absent.

### Still UNPROVEN (must NOT be assumed)

- The full login + SSO redirect chain past the first `/login` page: nothing was
  submitted, so the `/loginverification` password/security-phrase step, any SSO
  redirect to other hosts, and any anti-bot/CAPTCHA challenge triggered ON
  SUBMIT were not observed. A real credential login inside the app requires a
  human — out of scope here by design.
- Cookie/session persistence tied to the isolated `webview2-dev-<port>` profile
  (never used a real credential, so nothing persisted).

### Tests

- `HadirDesktop.Tests/RealPortalDevModeTests.cs` (new) — flag gating, origin
  allowlist, default-OFF behavior.
- `HadirDesktop.Tests/RealPortalObservationTests.cs` (new) — URL sanitizer
  (query/fragment strip, non-http collapse, placeholders).
- `HadirDesktop.Tests/DevDebugTransportGatingTests.cs` (new) — no flags ⇒ null
  transport (no CDP).
- `dev-fixture/playwright/observe-real-portal.test.mjs` (new) — 6 pure tests.

```
dotnet build desktop/HadirDesktop.sln   # 0 warnings, 0 errors
dotnet test  desktop/HadirDesktop.sln   # Passed! 123 (was 99, +24)
node --test dev-fixture/playwright/observe-real-portal.test.mjs   # 6/6
```

## Genuine WebView2/CDP feasibility gate correction (2026-09-22)

The previous "Playwright↔WebView2 feasibility proven" entry below rested on a
vacuous checker: two of its assertions were a tautology (`x || true`) and a
regex over a hardcoded string, and it only read a marker DOM node/page title —
never the production MOEIS adapter. This iteration replaced the checker and
closed a real gap in the dev message bridge. See
`docs/PLAYWRIGHT-CDP-REPORT.md` ("What was fixed") for the full writeup.

Changes:

- `HadirDesktop/DevFixtureOrigin.cs` (new) — pure origin predicate; wired into
  `MainForm.CoreWebView2_WebMessageReceived` so the dev bridge only honours
  messages from the exact dev-fixture origin, never the real settings UI or a
  future SSO page. Unit-tested: `HadirDesktop.Tests/DevFixtureOriginTests.cs`
  (12 cases).
- `HadirDesktop/FixturePortalServer.cs` — dev fixture now serves 3 distinct
  MOEIS-like class-picker scenarios (`/dev/kelas/1..3`, plus `/dev` defaulting
  to scenario 1), mirroring `companion/tests/adaptor-playwright.test.mjs` /
  `pekerja-batch-adaptor-sebenar.test.mjs` fixture shape exactly, so the
  production adapter can be exercised against a served page.
- `dev-fixture/playwright/drive-fixture.mjs` — full rewrite: genuine
  owned-process/cmdline fingerprint (`semakFingerprintWebView2`, via
  `netstat`+`tasklist`+`Get-CimInstance`), real loopback-bind verification
  (`semakAlamatLoopback`, via `netstat -ano -p TCP`), exact dev-fixture origin
  matching (`adalahAsalFixtureDev`) with a negative test against the normal
  fixture origin, and driving the production
  `companion/src/moeis/adaptorPlaywright.mjs` (`pilihKelas`,
  `bacaRingkasanKelas`) against all 3 scenarios sequentially while the host
  window stays minimized, asserting the 3 reads are mutually distinct.
- `dev-fixture/playwright/drive-fixture.test.mjs` (new) — 19 pure-function
  unit tests for the 4 exported helpers above.
- `dev-fixture/playwright/verify-normal-mode.mjs` (new) — external proof that
  a normal-mode launch (no `HADIR_DEV_DEBUG`) never carries
  `--remote-debugging-port` on any `msedgewebview2.exe`, and that
  `devtools-port.txt` is absent or predates the launch.

### Results (this machine, 2026-09-22, .NET SDK 8.0.407, Node 24.19.0)

```
dotnet build   # 0 warnings, 0 errors
dotnet test    # Passed! Failed: 0, Passed: 47, Skipped: 0, Total: 47
```

`node drive-fixture.test.mjs` (pure unit tests, no app running):

```
ℹ tests 19
ℹ pass 19
ℹ fail 0
```

`HADIR_SHUTDOWN=1 node drive-fixture.mjs` (dev-debug exe running,
`HADIR_DEV_DEBUG=1`):

```
PASS  CDP endpoint reachable and reports a Browser string  -> browser=Edg/153.0.4234.48 product=undefined
PASS  Listener socket verified bound to loopback (netstat)  -> alamat=127.0.0.1
PASS  Owning PID for CDP port resolved via netstat  -> pid=27440
PASS  Owning process fingerprints as our isolated msedgewebview2.exe (image + dev profile + port in cmdline)  -> imej=msedgewebview2.exe devProfilePresent=true portInCmdline=true
PASS  WebView2 exposes at least one page over CDP  -> 1 page(s)
PASS  Located a page whose origin is the exact dev fixture (/dev)  -> http://127.0.0.1:50602/dev
PASS  Dev fixture landed on default scenario (kelas-1)  -> kelas-1
PASS  Fixture marker reads DEV-FIXTURE-OK  -> DEV-FIXTURE-OK
PASS  Host confirmed minimized (host-state echoed back)  -> host-state:Minimized
PASS  Navigated to /dev/kelas/1  -> http://127.0.0.1:50602/dev/kelas/1
PASS  Scenario marker matches /dev/kelas/1  -> kelas-1
PASS  pilihKelas('PRASEKOLAH') selects 'PRASEKOLAH BIJAK'  -> {"ok":true,"mentah":"PRASEKOLAH BIJAK","cara":"awalan","padan":"PRASEKOLAH BIJAK"}
PASS  bacaRingkasanKelas('PRASEKOLAH', 'PRASEKOLAH') reads 19/19  -> {"hadir":19,"jumlah":19,"status":"BELUM DIHANTAR","kelasPadan":"PRASEKOLAH BIJAK"}
PASS  Navigated to /dev/kelas/2  -> http://127.0.0.1:50602/dev/kelas/2
PASS  Scenario marker matches /dev/kelas/2  -> kelas-2
PASS  pilihKelas('TAHUN EMPAT') selects 'TAHUN EMPAT CERGAS'  -> {"ok":true,"mentah":"TAHUN EMPAT CERGAS","cara":"awalan","padan":"TAHUN EMPAT CERGAS"}
PASS  bacaRingkasanKelas('TAHUN EMPAT', 'TAHUN EMPAT') reads 25/28  -> {"hadir":25,"jumlah":28,"status":"BELUM DIHANTAR","kelasPadan":"TAHUN EMPAT CERGAS"}
PASS  Navigated to /dev/kelas/3  -> http://127.0.0.1:50602/dev/kelas/3
PASS  Scenario marker matches /dev/kelas/3  -> kelas-3
PASS  pilihKelas('TAHUN LIMA') selects 'TAHUN LIMA GEMILANG'  -> {"ok":true,"mentah":"TAHUN LIMA GEMILANG","cara":"awalan","padan":"TAHUN LIMA GEMILANG"}
PASS  bacaRingkasanKelas('TAHUN LIMA', 'TAHUN LIMA') reads 12/15  -> {"hadir":12,"jumlah":15,"status":"BELUM DIHANTAR","kelasPadan":"TAHUN LIMA GEMILANG"}
PASS  Each of the 3 scenario reads is DISTINCT (no state inheritance)  -> PRASEKOLAH BIJAK | TAHUN EMPAT CERGAS | TAHUN LIMA GEMILANG
PASS  Negative test: normal fixture origin (/) is REJECTED as a dev-fixture target  -> http://127.0.0.1:50602/
PASS  Returned to the dev fixture after the negative test  -> http://127.0.0.1:50602/dev
PASS  Self-test: wildcard/public binds are rejected by semakAlamatLoopback  -> 0.0.0.0:50601, 192.168.1.5:50601, [::]:50601
PASS  Self-test: loopback binds are accepted by semakAlamatLoopback  -> 127.0.0.1:50601, [::1]:50601
PASS  Host restored to Normal  -> host-state:Normal

--- summary ---
27/27 checks passed
Shutdown requested (dev-only).
PASS  No HadirDesktop.exe process remains after shutdown
PASS  No orphan msedgewebview2.exe with our dev profile remains

--- summary ---
29/29 checks passed
```

`node verify-normal-mode.mjs` (separate launch, no `HADIR_DEV_DEBUG`):

```
HADIR normal-mode CDP absence verification
PASS  HADIR_DEV_DEBUG is not set in this environment
PASS  No msedgewebview2.exe under the normal profile has --remote-debugging-port  -> normalProfileProcesses=6 withCdp=0
PASS  devtools-port.txt is absent or predates this normal-mode launch  -> mtime=2026-09-22T07:04:59.010Z ageMs=49945

--- summary ---
3/3 checks passed
```

Post-run scoped process check (PowerShell, filtered to processes whose
command line references `HadirDesktop`): 0 matching `msedgewebview2.exe`
processes remained after the normal-mode session was killed — the many other
`msedgewebview2.exe` processes observed on this machine belong to the user's
own unrelated browser/Edge usage and were left untouched.

### Limitations on this machine

- The intermediate FAIL observed while iterating (an earlier fixture markup
  bug — a duplicate `id="dev-senario"` element where a `<meta>` shadowed the
  intended `<span>`, so `textContent` read the empty meta) was caught and
  fixed by this same drive run before the final green pass above — left in as
  evidence the harness is not vacuous (it actually failed on a real bug).
- WebView2 idMe SSO remains genuinely unverified — this correction only
  strengthens the dev-fixture gate; it does not touch or attempt real
  idMe/MOEIS navigation (hard constraint).

## Implemented this iteration (2026-09-22)

- **Authenticated read-only status integration.** `LoopbackEngineStatusSource`
  now performs the real nonce handshake (`GET /` → `302 /?n=<nonce>`), reads the
  nonce from the `Location` header without following or logging it, validates
  the redirect stays on the **same loopback origin** (scheme+host+port), then
  calls `GET /api/lokal/status` with `X-HADIR-Lokal: <nonce>` + exact loopback
  `Origin`. Outcomes are classified distinctly: `Ok / Offline / Unauthorized /
  Timeout / Malformed` (never collapsed to one "not running").
- **Accurate model parsing.** `EngineStatusModel` parses the real nested shape —
  `rahsiaEnjinAda`/`adaRahsiaEnjin`, `giliran.aktif/modMula/sedangProses`,
  `autoMula.bermula`, `kalendar.bilangan/amaran`, `moeis.sesiAda`, `pasangan`
  count — tolerantly (missing fields default, malformed JSON → `Malformed`).
- **Settings opens the REAL engine settings.** The "Tetapan Tempatan" tray item
  now navigates the embedded WebView2 to the engine's protected loopback
  settings UI (`http://127.0.0.1:8747/`, nonce-gated by the companion) — no more
  unrelated fake dialog. Read-only from our side: we navigate, never write
  settings, never restart, never control the engine. A "Portal Fixture" button
  returns to the demo fixture; a status-strip dropdown switches the source
  (simulasi vs enjin sebenar).
- **Dev/test debug transport (opt-in).** `DevDebugTransport` enables
  `--remote-debugging-port` on a random loopback port + an isolated ephemeral
  `webview2-dev-<port>` profile **only** when `HADIR_DEV_DEBUG=1`. Normal mode
  never passes it (verified). See `docs/PLAYWRIGHT-CDP-REPORT.md`.
- **Playwright↔WebView2 feasibility proven.** Node Playwright
  `connectOverCDP` drove the embedded WebView2 dev fixture while the host window
  was minimized; graceful exit left no orphan `msedgewebview2.exe` processes.
  9/9 drive checks passed. WebView2 idMe SSO remains **UNVERIFIED**.

## Build / test commands and results (run from `desktop/`)

```
dotnet build   # 0 warnings, 0 errors
dotnet test    # 35 passed, 0 failed
```

Both run against .NET SDK 8.0.407 on Windows (2026-09-22).

## Live read-only status smoke (real engine, via the new adapter)

`dev-fixture/verify` console harness (references the built DLL, read-only):

```
dotnet run -c Debug   # prints booleans/counts only — never nonce/PII
```

Observed against the running companion (`127.0.0.1:8747`):
`kind=Ok ok=True versi=1.0.0 pc=Flex5 adaRahsiaEnjin=True giliranAktif=True
modMula=auto sedangProses=True autoMulaBermula=True kalendarBilangan=53
kalendarAmaran=False moeisSesiAda=True`. No PII, no secrets.

## Iteration 1 — DEMO desktop app (DONE)

---

## Implemented (iteration 1)

- `HadirDesktop.sln` with `HadirDesktop` (WinForms, `net8.0-windows`) and
  `HadirDesktop.Tests` (xUnit, `net8.0-windows`) projects.
- `Program.cs` — single-instance via named `Mutex`
  (`Global\HadirDesktop.SingleInstance`), second launch signals the first
  instance via a named `EventWaitHandle` and exits without opening a window.
- `SingleInstance.cs` — mutex + signal wrapper, disposable.
- `AppStateMachine.cs` — pure `Running` / `HiddenToTray` / `Exiting` state
  machine, no UI dependencies.
- `TrayHost.cs` — `NotifyIcon` + context menu (Tunjuk / Tetapan Tempatan /
  Keluar), one-time "still running" balloon tip.
- `MainForm.cs` — WinForms host: DEMO banner, embedded `WebView2` (dedicated
  user-data folder under `%LOCALAPPDATA%\HadirDesktop\webview2-demo`),
  status strip (app state, engine status + source label, manual refresh
  button, nav-blocked notice), close-to-tray wiring, minimal local settings
  dialog to switch the engine status source (fixture vs loopback).
- `EngineStatusModel.cs` — immutable record, tolerant `System.Text.Json`
  parsing of a representative `/api/status` shape; never throws on
  missing/malformed input.
- `IEngineStatusSource.cs` / `FixtureEngineStatusSource.cs` /
  `LoopbackEngineStatusSource.cs` — simulated default + best-effort,
  read-only, short-timeout loopback GET with no polling.
- `NavigationGuard.cs` — pure allowlist: any `127.0.0.1` / `localhost` /
  `::1` origin plus an explicit configured origin list; blocks everything
  else (external domains, `about:`/non-http(s) schemes, non-loopback IPs,
  `null`).
- `FixturePortalServer.cs` — `HttpListener` bound to `127.0.0.1` on an
  ephemeral port, serves one static "Portal Palsu (Fixture)" HTML page,
  disposed on app exit.
- `DemoLabel.cs` — single source of truth for all DEMO-mode labels (window
  title, banner, tray strings, source labels, fixture portal title).
- `docs/ARCHITECTURE.md`, `docs/PLAN.md` — multi-device design and phased plan.
- Test suite: `SingleInstanceTests`, `AppStateMachineTests`,
  `NavigationGuardTests`, `EngineStatusModelTests`,
  `FixtureEngineStatusSourceTests` — 21 tests total.

## Build / test commands and results (run from `desktop/`)

```
dotnet build
```
→ Build succeeded. 0 Warning(s), 0 Error(s).
Output: `desktop/HadirDesktop/bin/Debug/net8.0-windows/HadirDesktop.exe`

```
dotnet test
```
→ Passed! Failed: 0, Passed: 21, Skipped: 0, Total: 21.

Both commands were run against a clean checkout of `desktop/` on
2026-09-22, .NET SDK 8.0.407, on Windows.

## Runtime verification (performed 2026-09-22, after Claude delegation)

The exe was actually launched and exercised on a live desktop session (not just
`dotnet build`/`dotnet test`). Evidence captured:

- **Launch**: `HadirDesktop.exe` starts and stays resident (PID observed,
  ~56 MB — WebView2 process tree initialized, not a blank/stub).
- **Window title**: `HADIR Desktop — MOD DEMO` (visible in the title bar).
- **Embedded WebView2 renders the fixture portal**: accessibility-tree capture
  of the live window shows a `Document` node titled
  `Portal Palsu (Fixture) — bukan idMe/MOEIS sebenar`, with body text
  `AMARAN: bukan idMe/MOEIS sebenar — data rekaan untuk demo sahaja` and
  `Kehadiran simulasi: 0 rekod dihantar. Ini bukan sistem pengeluaran.` — the
  fixture page is genuinely rendered inside the WebView2 control, not blank.
- **Single instance**: a second `HadirDesktop.exe` launch exited immediately
  (exit code 0); `tasklist` shows exactly 1 `HadirDesktop.exe` process.
- **Close-X → tray**: clicking the window Close button kept the process alive
  (still resident afterward) — hide-to-tray semantics confirmed; real Exit is
  only via the tray menu (source-verified in `MainForm.MainForm_FormClosing`).
- **Navigation allowlist / DEMO isolation**: the DEMO build never loads the
  real idMe/MOEIS origin; only loopback + explicit fixture origin are allowed.

Screenshot (for the record, viewable by the parent if desired):
`C:\Users\seman\AppData\Local\hermes\cache\images\computer_use_5b3e0657d76c44d4a9e86eb8708c3a1c.png`

This closes the previously-flagged "interactive/visual verification not
performed" gap for the DEMO shell's core behaviors.

## Pending (not built in this iteration)

- Everything in Phase 2–4 of `docs/PLAN.md`: backend device registration,
  heartbeat, account-lease fencing, revision outbox autosend, admin
  roles/web remote status.
- Real idMe/MOEIS navigation and WebView2 SSO compatibility — intentionally
  unproven per constraint; see `docs/ARCHITECTURE.md`.
- Any engine control (start/stop/restart) — this iteration is read-only
  status only, by design (hard constraint 3 in the implementation brief).
- Persistent logging to `%LOCALAPPDATA%\HadirDesktop\logs\` — not wired up;
  no file logging was added (see "Deviations").
- Application icon — tray/window use `SystemIcons.Application` (stock icon);
  no custom HADIR icon was provided.

## Known blockers

- None for Phase 1's own scope. Build and tests are green on this machine,
  and runtime launch/single-instance/close-to-tray are verified (above).
- WebView2 Evergreen Runtime is required at runtime (installed,
  153.0.4234.48). Target PCs need the Evergreen Runtime (or Edge Stable),
  .NET 8 Desktop Runtime, and the built output — see `docs/PLAN.md`.

## Deviations from the brief

- **File logging not implemented**: the brief says "if convenient, or just
  `Trace`". No file sink was added under `%LOCALAPPDATA%\HadirDesktop\logs\`;
  the app relies on `System.Diagnostics.Trace` conventions if wired up later.
  Deliberate scope cut, not an oversight.
- **`SettingsDialog` is a nested private class inside `MainForm.cs`**,
  not a separate file — the brief's file list under `desktop/HadirDesktop/`
  does not name a settings-dialog file, and the "Tetapan Tempatan" menu item
  needed to do something real (toggle fixture vs. loopback status source)
  rather than being a dead stub.
- **Interactive/visual verification was performed after the initial automated
  pass** (see "Runtime verification" above); the original pass was
  `dotnet build`/`dotnet test` only. The state machine, navigation guard, and
  status parsing remain unit-tested; the WinForms wiring in
  `MainForm.cs`/`Program.cs`/`TrayHost.cs` is covered by the runtime check
  above rather than by xUnit (WinForms UI is not practical to unit-test).

## Multi-PC staged slice (device registry + leadership/fencing) (2026-09-22)

Implements the C# desktop side + the admin web section of the staged
"berbilang PC" (multi-PC) slice whose pure domain module
(`hadir-pc/kontrak.mjs`), JSON schema, client validator, and Apps Script
mirror already existed. Feature flag `HADIR_PELBAGAI_PC` stays OFF by
default; nothing here is deployed and no production engine is controlled.

New files:

- `desktop/HadirDesktop/DeviceRegistryModels.cs` — tolerant `System.Text.Json`
  DTOs for the shared contract shapes (`RekodPeranti`, `JawapanDegup`,
  `JawapanKlaim`, `StatusAwam`, `KodDaftar`) plus array parsers for
  `SenaraiPerantiAdmin` / `pcStatusAwam`, mirroring `EngineStatusModel`'s
  tolerant style (missing/wrong-typed fields fall back to null/defaults,
  never throw). No property ever carries the device secret/hash.
- `desktop/HadirDesktop/DeviceCapability.cs` — `PerantiKemampuan` enum
  (`TiadaSokongan` / `Dilumpuhkan` / `Tersedia`) + `PerantiKeadaanRangkaian`.
- `desktop/HadirDesktop/DeviceRegistrationClient.cs` — RPC client for the
  backend's multi-PC section (`pcDaftarPeranti`, `pcDegup`,
  `pcKlaimKepimpinan`, `pcSenaraiPerantiAdmin`, `pcStatusAwam`), same wire
  convention as `hadir-pc/klien-peranti.mjs` (`{mode:'hadir', kaedah,
  argumen}`, browser User-Agent). `ProbeKeupayaanAsync()` is the only call
  that is ever safe to invoke speculatively; every other method is a real
  RPC and none are called automatically. A `!ok` response containing
  "dilumpuhkan" throws a distinct `PerantiDilumpuhkanException`; unknown
  method / network failure during the probe reports `TiadaSokongan` — never
  fabricated success. No auto-retry on state-changing calls. The secret is
  passed straight into the request body and never logged.
- `desktop/HadirDesktop/DevicePanel.cs` — read-only "Pendaftaran PC" WinForms
  panel wired into `MainForm.cs` (bottom of the status area). Shows exactly
  one of "Tiada sokongan pelayan" / "Ciri dilumpuhkan" / "Tersedia", with a
  DEMO label. The probe only runs when the admin clicks the button — no
  automatic heartbeat/registration traffic. `MainForm.cs`'s backend URL
  (`DemoLabel.HadirBackendApiUrl`) is intentionally an empty string in this
  public repo (see root `CLAUDE.md` rule 2); the panel honestly reports
  "tiada sokongan pelayan" until a real deployment URL is configured.
- `desktop/HadirDesktop.Tests/DeviceRegistryModelsTests.cs` (17 tests) — valid
  shapes, missing fields, wrong types, malformed/non-array JSON; asserts no
  property on `RekodPeranti` ever exposes the secret hash.
- `desktop/HadirDesktop.Tests/DeviceRegistrationClientTests.cs` (7 tests) — a
  real in-process `FakeHadirBackend` (`HttpListener` on a loopback ephemeral
  port, dispatches on `kaedah`), asserting `Tersedia` on `ok:true`,
  `TiadaSokongan` on "Fungsi tidak dibenarkan." and on no server listening,
  `PerantiDilumpuhkanException` on "Ciri berbilang PC dilumpuhkan." (for
  `DegupAsync`/`KlaimKepimpinanAsync`), a generic exception for every other
  failure reason, successful `DaftarAsync` parsing, and that the device
  secret never appears in any recorded request path/query.
- `app.js` / `index.html` — minimal admin-only "Peranti PC" section: calls
  `pcStatusAwam` (public) always, and `pcSenaraiPerantiAdmin` per discovered
  `akaun` only when an admin token is present; renders opaque device
  ids/timestamps + a `kelaskanKeadaanPeranti`-style label
  (`tidak_diketahui`/`luar_talian`/`luput`/`aktif`, ported inline from
  `hadir-pc/kontrak.mjs`); shows "Peranti PC belum didayakan" when the
  backend doesn't yet know the RPC. No serial/account/PII/secret rendered,
  no "PC online" claim. Traffic only fires when the admin opens the pane
  (`bukaPane('devicePcPane')` → `muatPerantiPc()`), never on page load.

### Results (this machine, 2026-09-22, .NET SDK 8.0.407, Node 24.19.0)

```
dotnet test desktop/HadirDesktop.sln
# Passed! Failed: 0, Passed: 71, Skipped: 0, Total: 71
```

(71 = the 47 pre-existing tests + 24 new: 17 in `DeviceRegistryModelsTests`,
7 in `DeviceRegistrationClientTests`.)

```
node tests/hadir.test.cjs
# all 23 structural/behavioural checks pass (includes prior sessions' multi-PC backend section checks)
```

```
node --test hadir-pc/tests/*.test.mjs
# tests 33, pass 33, fail 0
```

### Honest limits (unchanged from the domain module's own notes)

- Apps Script cannot transactionally fence the physical portal browser: an
  old, still-active browser session must notice lost leadership and stop new
  writes on its own — the backend cannot force it to stop mid-request.
- A write already in flight when a lease is lost is uncertain, not rolled
  back — the reconciliation model is "read-first" (re-check the account
  generasi/leader before trusting a write succeeded), not a distributed
  transaction.
- No network-partition guarantees are made or implied anywhere in this slice.
- The desktop client's capability probe only proves "the backend answered
  `pcStatusAwam` with `ok:true` at this moment" — it is not a guarantee the
  feature stays enabled for any subsequent call.

### What is DESIGN-ONLY vs IMPLEMENTED (this slice)

IMPLEMENTED and test-covered (end-to-end, not probe-only):

- Admin UI in `app.js`/`index.html` (`Peranti PC` pane): real **Terbit Kod
  Daftar** (single-use, expiring) and **Nyahaktif** buttons, gated by
  `state.token`.
- Desktop enrollment + DPAPI + heartbeat: `DevicePanel`
  (real enrollment UI), `DpapiDeviceSecretStore` (DPAPI CurrentUser, no
  plaintext fallback), `HeartbeatLoop` (opt-in manual Start/Stop, serialized,
  bounded backoff, terminal stop on revoke), `HadirEndpointValidator`
  (Apps-Script-or-loopback only).
- Backend VM tests: `tests/hadir-pc-vm.test.cjs` (29 cases) against the ACTUAL
  `apps-script/HadirWeb.gs` in a Node VM (atomic single-use enrollment, lock
  before reread+consume, sanitized heartbeat, generation fencing on concurrent
  takeover, flag-OFF disables all writes, public status creates no sheets,
  admin RPC auth).

DESIGN-ONLY / not implemented (unchanged, honestly):

- Production deployment of `HADIR_PELBAGAI_PC=1` and a real
  `HadirBackendApiUrl` (both stay empty/OFF).
- Any AUTO-start heartbeat — the loop is always manually started (opt-in) and
  never auto-resumes across tray-hide or restart.
- Any dispatch of real attendance/engine work gated on leadership — leadership
  is REPORTED (Pemimpin/Sedia-standby), never acted upon, in this slice.
- Physical portal partition guarantees — see "Honest limits" above.

### Results (this machine, 2026-09-22, .NET SDK 8.0.407, Node 24.19.0)

```text
dotnet test HadirDesktop.Tests/HadirDesktop.Tests.csproj
# Passed: 99  Failed: 0  Skipped: 0  Total: 99   (was 71; +28 new)

node --test tests/hadir-pc-vm.test.cjs
# tests 29, pass 29, fail 0

node tests/hadir.test.cjs
# all checks pass (incl. +8 structural assertions for the new admin UI)

node --test hadir-pc/tests/*.test.mjs
# tests 33, pass 33, fail 0   (baseline unchanged)

# Debug exe:
#   desktop/HadirDesktop/bin/Debug/net8.0-windows/HadirDesktop.exe
```
