# Bina pakej UJIAN untuk Owner. Tidak menerbitkan apa-apa: tiada tag, tiada release, tiada latest.json.
# Penghantaran MOEIS sebenar kekal dimatikan (HADIRPenghantaranSebenar tidak ditetapkan).
$ErrorActionPreference = "Stop"
$desktop = Split-Path $PSScriptRoot -Parent
$csproj  = Join-Path $desktop "HadirDesktop\HadirDesktop.csproj"
$binaan  = Join-Path $desktop "dist\ujian-win-x64"
if (Test-Path $binaan) { Remove-Item $binaan -Recurse -Force }
dotnet publish $csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:HADIRUjian=true -p:AssemblyName=HadirDesktop-Ujian -p:DebugType=none -o $binaan
if ($LASTEXITCODE -ne 0) { Write-Error "Publish gagal."; exit 1 }
$exe   = Join-Path $binaan "HadirDesktop-Ujian.exe"
$versi = "$(& $exe --versi | Select-Object -First 1)".Trim()
if ($versi -notmatch '^\d+\.\d+\.\d+') { Write-Error "Versi exe tidak dapat dibaca."; exit 1 }
$nama  = "HadirDesktop-Ujian-$versi"
$pakej = Join-Path $desktop "dist\$nama"
$zip   = "$pakej.zip"
if (Test-Path $pakej) { Remove-Item $pakej -Recurse -Force }
if (Test-Path $zip)   { Remove-Item $zip -Force }
New-Item -ItemType Directory -Force -Path $pakej | Out-Null
Copy-Item $exe $pakej
foreach ($f in "pasang-ujian.ps1", "PASANG-UJIAN.cmd", "BACA-SAYA-UJIAN.md") { Copy-Item (Join-Path $PSScriptRoot $f) $pakej }
Compress-Archive -Path (Join-Path $pakej "*") -DestinationPath $zip
Write-Host "Pakej: $zip"
Write-Host "SHA256: $((Get-FileHash $zip -Algorithm SHA256).Hash)"
exit 0
