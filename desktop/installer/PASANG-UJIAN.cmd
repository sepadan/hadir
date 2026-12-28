@echo off
rem Pemasang HADIR Desktop (Ujian). Klik dua kali. Tidak menyentuh HADIR Desktop sedia ada.
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0pasang-ujian.ps1"
echo.
echo Tekan sebarang kekunci untuk tutup tetingkap ini.
pause >nul
