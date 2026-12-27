# HADIR Desktop 2.0 · SePadan

Portal SePadan ↔ API ↔ HADIR Desktop ↔ enjin MOEIS ↔ MOEIS KPM. Tiada Apps Script dalam laluan ini. Kontrak: `docs/2A5-DESKTOP-SEPADAN.md` (3b dan 3c) dalam `sepadan/platform`.

**Penghantaran ke MOEIS sebenar dimatikan semasa binaan.** Hanya `/p:HADIRPenghantaranSebenar=true` membukanya, dan itu memerlukan kelulusan Owner. Tiada tetapan, fail atau arahan portal yang boleh menghidupkannya.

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
| `Sepadan/SimulatorMoeis.cs`, `PortalDemo.cs`, `DataRekaan.cs` | MOEIS dan portal rekaan dalam aplikasi |
| `Sepadan/TetingkapSepadan.cs`, `Antaramuka/` | Tetingkap, dulang dan paparan |

## Peraturan enjin

- Halaman dibandingkan sebelum bacaan dihantar, selepas balasan, dan dalam skrip yang sama dengan klik Simpan & Sahkan.
- Selepas klik, tugasan tidak dilepaskan. Halaman dimuat semula; hanya padanan tepat dengan lencana TELAH DISAHKAN dilapor `berjaya`. Selain itu `tersimpan`, yang kemudian dibaca sahaja dan tidak disimpan semula.
- Laporan ditulis ke cakera (DPAPI) sebelum dihantar, dan dihantar semula sebelum kerja lain.
- Saluran `ujian` hanya ke simulator. Saluran `sebenar` hanya ke MOEIS KPM dalam binaan yang diluluskan.
- Aktiviti tidak mengandungi nama murid, token atau mesej ralat mentah.

## Pemasangan lama

- Data SePadan berada dalam `%LOCALAPPDATA%\HadirDesktop\sepadan`. Fail 1.0.x tidak dibaca, diubah atau dipadam.
- PC yang mempunyai sistem lama kekal pada paparan lama selepas kemas kini. SePadan dibuka dengan `--sepadan`, atau secara lalai selepas PC disambungkan. Pemasangan baharu terus membuka SePadan.
- `latest.json` tidak diubah. Tiada kemas kini diedarkan.

## Binaan ujian

`powershell -NoProfile -ExecutionPolicy Bypass -File desktop/installer/bina-ujian.ps1` menghasilkan `desktop/dist/HadirDesktop-Ujian-<versi>.zip`. Ia dipasang dalam `%LOCALAPPDATA%\HadirDesktop-Ujian` dan boleh berjalan bersebelahan HADIR sedia ada.

## Ujian

`dotnet test desktop/HadirDesktop.sln`. Tetapkan `HADIR_PLATFORM` kepada folder repo `sepadan/platform` untuk menjalankan ujian terhadap Worker portal sebenar (D1 dalam memori); tanpanya dua ujian itu dilangkau. `HADIR_TANGKAP=<folder>` menyimpan tangkap layar.

Belum diuji: MOEIS KPM sebenar, portal staging sebenar, Windows 10, dan simpanan serentak daripada komputer lain.

## Paparan

| | |
|---|---|
| ![Utama](sepadan/utama.png) | ![Mod gelap](sepadan/utama-gelap.png) |
| ![Sambung](sepadan/sambung.png) | ![Sesi tamat](sepadan/sesi-tamat.png) |
| ![Penyelarasan](sepadan/penyelarasan.png) | ![MOEIS](sepadan/moeis.png) |
| ![Aktiviti](sepadan/aktiviti.png) | ![Tetapan](sepadan/tetapan.png) |

![Tetingkap sempit](sepadan/utama-sempit.png)
