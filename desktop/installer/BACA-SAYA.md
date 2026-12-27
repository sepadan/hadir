# HADIR Desktop untuk SePadan

Aplikasi ini mengambil kehadiran daripada portal SePadan dan mengisinya dalam MOEIS KPM. Windows 10 atau 11 (64-bit).

## Pasang

1. Ekstrak fail zip ini ke satu folder.
2. Klik dua kali `PASANG.cmd`. Jika Windows memberi amaran, tekan **More info**, kemudian **Run anyway**.
3. Jawab `y` jika mahu aplikasi bermula bersama Windows.

Pemasangan lama digantikan dan disandarkan sebagai `HadirDesktop.exe.bak-<versi>`. Data lama tidak dipadam. PC ini tidak lagi menghantar melalui sistem lama.

## Sambung

1. Di portal: **Sambungan Desktop** > **Jana kod API** > **Salin kod API**. Kod sah 15 minit dan sekali guna.
2. Di aplikasi: tampal kod dan tekan **Sambung**. Semak nama sekolah.
3. Menu **MOEIS**: log masuk pada halaman rasmi idMe. Untuk log masuk automatik, tekan **Akaun idMe**.
4. Tekan **Mula**.

Kata laluan idMe disulitkan oleh Windows pada PC ini sahaja dan tidak dihantar ke portal.

## Kemas kini

Aplikasi menyemak portal setiap enam jam, mengesahkan SHA256 dan memasang kemas kini ketika tidak digunakan. Tetapan dikekalkan. Ia boleh dimatikan dalam **Tetapan**.

Jangan salin fail dalam `%LOCALAPPDATA%\HadirDesktop` ke PC lain. Jana kod API baharu untuk setiap PC.
