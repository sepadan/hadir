# Pasang HADIR Desktop (Ujian) ke %LOCALAPPDATA%\HadirDesktop-Ujian.
# Berasingan sepenuhnya daripada HADIR Desktop yang digunakan sekolah: fail, tetapan, sesi dan proses lama tidak disentuh.
# Idempoten: memasang semula menggantikan exe sahaja dan mengekalkan sambungan serta tetapan.
param([switch] $TanpaPintasan, [switch] $TanpaLancar)
$ErrorActionPreference = "Stop"

$src       = Join-Path $PSScriptRoot "HadirDesktop-Ujian.exe"
$folder    = Join-Path $env:LOCALAPPDATA "HadirDesktop-Ujian"
$sasaran   = Join-Path $folder "HadirDesktop-Ujian.exe"
if (-not (Test-Path $src)) { Write-Error "HadirDesktop-Ujian.exe tiada dalam folder pakej. Ekstrak zip dahulu."; exit 1 }

# Hanya proses daripada folder ujian ini dihentikan.
Get-Process -Name "HadirDesktop-Ujian" -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $sasaran } | ForEach-Object {
    Write-Host "Menutup HADIR Desktop (Ujian) yang sedang berjalan ..."
    Stop-Process -Id $_.Id -Force
    $_.WaitForExit(15000) | Out-Null
}

New-Item -ItemType Directory -Force -Path $folder | Out-Null
$baharu = $sasaran + ".baharu"
Copy-Item -Path $src -Destination $baharu -Force
if ((Get-FileHash $src).Hash -ne (Get-FileHash $baharu).Hash) { Write-Error "Salinan tidak lengkap. Tiada fail diganti."; exit 1 }
for ($i = 0; ; $i++) {
    try { Move-Item -Path $baharu -Destination $sasaran -Force; break }
    catch { if ($i -ge 20) { throw }; Start-Sleep -Milliseconds 500 }
}
Write-Host "Dipasang: $sasaran"

if (-not $TanpaPintasan) {
    $lnk = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path ([Environment]::GetFolderPath("Desktop")) "HADIR Desktop (Ujian).lnk"))
    $lnk.TargetPath = $sasaran
    $lnk.WorkingDirectory = $folder
    $lnk.Save()
    Write-Host "Pintasan dicipta pada Desktop."
}
if (-not $TanpaLancar) { Start-Process -FilePath $sasaran -WorkingDirectory $folder }
Write-Host "Siap."
exit 0
