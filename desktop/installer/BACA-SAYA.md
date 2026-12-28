# HADIR Desktop untuk SePadan

Aplikasi ini mengambil kehadiran daripada portal SePadan dan mengisinya dalam MOEIS KPM. Windows 10 atau 11 (64-bit).

## Pasang

1. Ekstrak fail zip ini ke satu folder.
2. Klik dua kali `PASANG.cmd`. Jika Windows memberi amaran, tekan **More info**, kemudian **Run anyway**.

Pemasangan lama digantikan dan disandarkan sebagai `HadirDesktop.exe.bak-<versi>`. Data lama tidak dipadam. PC ini tidak lagi menghantar melalui sistem lama.

## Sambung (sekali sahaja)

1. Di portal: **HADIR** > **Sambungan Desktop** > isi nama PC > **Jana kod API** > **Salin kod API**. Kod sah 15 minit dan sekali guna.
2. Di aplikasi: tampal kod dan tekan **Sambung**. Semak nama sekolah.
3. Menu **MOEIS**: tekan **Akaun idMe**, isi akaun dan hidupkan log masuk automatik.
4. Menu **Utama**: tekan **Mula**.

## Selepas itu

- Aplikasi dibuka sendiri selepas log masuk Windows dan berjalan pada ikon sebelah jam. Butang X tidak menghentikannya. Ia boleh ditukar dalam **Tetapan** > **Mula bersama Windows**.
- PC mesti hidup, tidak tidur, dan pengguna Windows mesti sudah log masuk.
- Jika internet terputus atau MOEIS ditutup, kelas kekal dalam giliran. Aplikasi mencuba semula sendiri.
- Hanya kehadiran hari ini dihantar. Jika MOEIS ditutup sehingga hari berakhir, betulkan kelas itu dalam MOEIS.
- Anda perlu bertindak hanya jika aplikasi meminta: OTP atau CAPTCHA idMe, kata laluan idMe ditolak, akses PC dibatalkan, atau kelas bertanda **Semak**.

Kata laluan idMe disulitkan oleh Windows pada PC ini sahaja dan tidak dihantar ke portal.

## Kemas kini

Aplikasi menyemak portal setiap enam jam, mengesahkan SHA256 dan memasang kemas kini ketika tidak digunakan. Tetapan dikekalkan. Ia boleh dimatikan dalam **Tetapan**.

Jangan salin fail dalam `%LOCALAPPDATA%\HadirDesktop` ke PC lain. Jana kod API baharu untuk setiap PC.
