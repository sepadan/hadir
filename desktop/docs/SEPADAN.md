# HADIR Desktop 2.1 · SePadan

Portal SePadan ↔ API ↔ HADIR Desktop ↔ enjin MOEIS ↔ MOEIS KPM. Tiada Apps Script dalam laluan ini. Kontrak: `docs/2A5-DESKTOP-SEPADAN.md` (3b dan 3c) dalam `sepadan/platform`.

**Penghantaran ke MOEIS sebenar (P65, kelulusan Owner 27 Disember 2026).** Binaan biasa boleh menghantar, tetapi hanya selepas Owner memilih mod Sebenar di portal, menjana kod API saluran Sebenar, dan pengguna menekan Mula. Binaan ujian (`HADIRUjian`) kekal pada simulator.

## Fail (`HadirDesktop/`)

| Fail | Tugas |
|---|---|
| `Sepadan/BinaanSepadan.cs` | Ciri binaan: penghantaran sebenar, binaan ujian, folder data |
| `Sepadan/KodApi.cs` | Kod `HS1` dan alamat portal yang dibenam |
| `Sepadan/StorSepadan.cs` | Sambungan dan laporan tertangguh (DPAPI), tetapan |
| `Sepadan/PelayanSepadan.cs` | Klien API kontrak 2 |
| `Sepadan/EnjinSepadan.cs` | Satu pusingan: tuntut, baca, semak tiga kali, simpan, sahkan, lapor |
| `Sepadan/PengawalEnjin.cs` | Mula, jeda, selaras sekarang, undur, sambung semula |
| `Sepadan/HalamanMoeis*.cs` | Sempadan halaman dan pelaksanaan WebView2 (selektor daripada enjin 1.0.25) |
| `Sepadan/LogMasukMoeis.cs` | Log masuk idMe automatik: aliran, akaun DPAPI dan suis 1.0.25 |
| `Sepadan/KemasKiniSepadan.cs` | Kemas kini daripada portal, pengesahan 1.0.25 |
| `Sepadan/SimulatorMoeis.cs`, `PortalDemo.cs`, `DataRekaan.cs` | MOEIS dan portal rekaan dalam aplikasi |
| `Sepadan/TetingkapSepadan.cs`, `Antaramuka/` | Tetingkap, dulang dan paparan |

## Peraturan enjin

- Halaman dibandingkan sebelum bacaan dihantar, selepas balasan, dan dalam skrip yang sama dengan klik Simpan & Sahkan.
- Tahun, kelas dan tarikh disemak pada setiap bacaan yang digunakan, terhadap tugasan dan terhadap halaman yang baru dibuka. Jika berbeza, tiada panggilan, klik atau laporan berjaya.
- Selepas klik, tugasan tidak dilepaskan. Halaman dimuat semula; hanya padanan tepat dengan lencana TELAH DISAHKAN dilapor `berjaya`. Selain itu `tersimpan`, yang kemudian dibaca sahaja dan tidak disimpan semula.
- Laporan ditulis ke cakera (DPAPI) sebelum dihantar, dan dihantar semula sebelum kerja lain.
- Saluran `ujian` hanya ke simulator. Saluran `sebenar` hanya ke MOEIS KPM dalam binaan yang diluluskan.
- Simulator dan portal demo (`RuangUjian`) wujud hanya semasa sambungan `ujian`. Datanya dipadam dan pengendalinya dilepaskan apabila sambungan diputuskan atau ditukar kepada `sebenar`.
- Bacaan ulangan bagi kelas yang tidak lagi TELAH DISAHKAN menjadi semakan pengurus. PC tidak mengesahkannya semula sendiri.
- Status "Sesi sedia" memerlukan bukti daripada pelayan MOEIS yang berusia paling lama lima minit. Jika halaman lebih lama, alamat yang sama diminta di latar tanpa memuat semula halaman. Setiap semakan baharu membatalkan bukti lama dahulu, jadi jawapan tamat atau tidak pasti tidak boleh ditukar semula kepada "Sesi sedia" oleh bukti terdahulu atau masa halaman dimuat. Tanpa bukti, status ialah "Belum disemak".
- Halaman ralat MOEIS bukan sesi tamat. Enjin memaparkan "Perkhidmatan MOEIS tidak tersedia buat sementara waktu", tidak log masuk semula dan tidak menuntut kelas. MOEIS dicuba lagi selepas 2, 5, 10, kemudian setiap 15 minit; portal tetap disemak pada selang biasa. **Selaras sekarang**, internet yang kembali atau PC yang bangun mencuba serta-merta.
- MOEIS ditutup di tengah pusingan menghentikan pusingan itu. Sebelum Simpan, tuntutan dilepaskan tanpa dikira sebagai cubaan gagal. Selepas Simpan, kelas dilapor `tersimpan` dan dibaca sahaja apabila MOEIS kembali. Masa penyelarasan terakhir tidak berubah.
- Jika sesi sah tetapi ada kelas yang belum selesai dibaca, disimpan atau disahkan, status ialah **Separa** dengan bilangan kelas. Setiap kelas dianggap tertangguh sehingga terbukti selesai.
- Kelas yang sudah disimpan tetapi belum disahkan dibaca semula selepas 2, 5, 10, kemudian setiap 15 minit. Ia tidak disimpan semula. Sela ini ialah sela **minimum**: bacaan berlaku pada semakan portal pertama selepas sela itu cukup, jadi ia boleh lewat sehingga satu selang semakan portal (lalai 60 saat). Dengan selang lima minit, bacaan berlaku pada minit 5, 10, 15, 25, 40 dan 55.
- Aktiviti tidak mengandungi nama murid, token atau mesej ralat mentah.

## Log masuk idMe

- Dicuba hanya apabila ada kelas menunggu, sesi tamat, **Akaun idMe** diisi dan log masuk automatik dihidupkan. Akaun yang disimpan oleh 1.0.25 terus digunakan.
- Kegagalan sementara dicuba semula selepas 2, 5, 15, kemudian setiap 30 minit. Pengguna tidak dipanggil selagi aplikasi masih boleh mencuba sendiri.
- Suis **Log masuk automatik** berada pada halaman **MOEIS** dan **Tetapan**. Mematikannya turut menghentikan cubaan yang sedang berjalan, kecuali borang sudah dihantar. Kelas kekal dalam giliran sehingga pengguna log masuk sendiri.
- Kata laluan diisi dalam borang Windows (`AkaunIdMeDialog`), bukan paparan web. Nilai tersimpan tidak dibaca semula ke dalam borang.
- Berhenti pada OTP, CAPTCHA atau frasa keselamatan yang tidak padan, dan selepas dua penolakan kata laluan.
- Selepas log masuk sendiri, aplikasi membuka MOEIS daripada papan pemuka idMe.

## Kemas kini daripada portal

- `<portal>/hadir-desktop/latest.json` disemak setiap enam jam. Portal ialah portal tersambung, atau `https://sepadan.cc`. Fail dimuat turun daripada keluaran GitHub dan disahkan dengan saiz dan SHA256.
- Dipasang apabila enjin tidak menyelaras dan tetingkap tidak digunakan. Setiap versi dicuba secara automatik sekali. Jika exe baharu tidak dapat dijalankan, `update.ps1` memulihkan versi lama.
- Keluaran baharu: `publish.ps1`, `installer/bina-pemasang.ps1`, terbitkan keluaran `desktop-v<versi>` dengan `--latest=false`, kemudian kemas kini `src/hadirDesktop.ts` dalam `sepadan/platform` dan terbitkan portal.
- `kemas-kini/latest.json` ialah saluran 1.0.x. Jangan ubah tanpa arahan Owner: ia mengemas kini PC sistem lama.

## Mula bersama Windows

Sambungan pertama ke SePadan mendaftarkan aplikasi dalam `HKCU\...\Run` dengan `--dulang`, sekali sahaja. Selepas itu pilihan pengguna dalam Tetapan tidak ditimpa oleh kemas kini atau pemasangan semula. `setup.ps1` tidak lagi bertanya.

## Pemasangan lama

- Data SePadan berada dalam `%LOCALAPPDATA%\HadirDesktop\sepadan`. Fail 1.0.x tidak dibaca, diubah atau dipadam.
- PC yang mempunyai sistem lama kekal pada paparan lama selepas kemas kini. SePadan dibuka dengan `--sepadan`, atau secara lalai selepas PC disambungkan. Pemasangan baharu terus membuka SePadan.
- Pemasangan melalui zip portal membuka SePadan dan mengingat pilihan itu.

## Binaan ujian

`powershell -NoProfile -ExecutionPolicy Bypass -File desktop/installer/bina-ujian.ps1` menghasilkan `desktop/dist/HadirDesktop-Ujian-<versi>.zip`. Ia dipasang dalam `%LOCALAPPDATA%\HadirDesktop-Ujian` dan boleh berjalan bersebelahan HADIR sedia ada.

## Ujian

`dotnet test desktop/HadirDesktop.sln`. Tetapkan `HADIR_PLATFORM` kepada folder repo `sepadan/platform` untuk menjalankan ujian terhadap Worker portal sebenar (D1 dalam memori); tanpanya dua ujian itu dilangkau. `HADIR_TANGKAP=<folder>` menyimpan tangkap layar.

Belum diuji: MOEIS KPM sebenar melalui enjin kontrak 2, termasuk bacaan kelas (halaman kehadiran MOEIS membalas Error 500 semasa ujian baca sahaja pada 28 Disember 2026), portal yang diterbitkan, Windows 10, dan simpanan serentak daripada komputer lain.

## Paparan

| | |
|---|---|
| ![Utama](sepadan/utama.png) | ![Mod gelap](sepadan/utama-gelap.png) |
| ![Sambung](sepadan/sambung.png) | ![Sesi tamat](sepadan/sesi-tamat.png) |
| ![Penyelarasan](sepadan/penyelarasan.png) | ![MOEIS](sepadan/moeis.png) |
| ![Aktiviti](sepadan/aktiviti.png) | ![Tetapan](sepadan/tetapan.png) |

![Tetingkap sempit](sepadan/utama-sempit.png)
