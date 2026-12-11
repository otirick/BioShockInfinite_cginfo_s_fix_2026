$ErrorActionPreference = 'Stop'
$baseDir = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "=== Фикс русификатора CGInfo для BioShock Infinite (Steam 2026) ===" -ForegroundColor Cyan

$patchBin = Join-Path $baseDir "patch.bin"
$xxxDir = Join-Path $baseDir "xxx"
$fixedDir = Join-Path $baseDir "fixed_xxx"

if (-not (Test-Path -LiteralPath $patchBin) -or -not (Test-Path -LiteralPath $xxxDir)) {
    Write-Host "[ОШИБКА] Не найдены patch.bin или папка xxx\" -ForegroundColor Red
    Write-Host "Распакуйте все файлы фикса в папку с оригинальным установщиком (рядом с bsi_installer.exe) и запустите apply_fix.bat снова." -ForegroundColor Yellow
    exit 1
}

# 1. Удаляем устаревший XEntry_p.xxx (2023 года), чтобы не перезаписывал обновлённый файл от Steam
$xentry = Join-Path $xxxDir "XEntry_p.xxx"
if (Test-Path -LiteralPath $xentry) {
    Remove-Item -LiteralPath $xentry -Force
    Write-Host "[1/3] Удалён устаревший xxx\XEntry_p.xxx" -ForegroundColor Green
} else {
    Write-Host "[1/3] xxx\XEntry_p.xxx уже отсутствует (ОК)" -ForegroundColor Gray
}

# 2. Обновляем смещение записи #836 в patch.bin (1580560853 -> 1682589443)
$entryOffset = 4 + 836 * 9
$fs = [System.IO.File]::Open($patchBin, [System.IO.FileMode]::Open, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
try {
    $br = New-Object System.IO.BinaryReader($fs)
    $count = $br.ReadInt32()
    if ($count -ne 867) {
        throw "Неожиданное количество записей в patch.bin: $count (ожидалось 867)"
    }
    $fs.Seek($entryOffset, [System.IO.SeekOrigin]::Begin) | Out-Null
    $tfcIdx = $br.ReadByte()
    $len = $br.ReadInt32()
    $off = $br.ReadInt32()

    if ($tfcIdx -ne 1 -or $len -ne 2424445) {
        throw "Неожиданная запись #836 в patch.bin: tfcIdx=$tfcIdx, len=$len"
    }

    if ($off -eq 1682589443) {
        Write-Host "[2/3] patch.bin уже пропатчен (ОК)" -ForegroundColor Gray
    } elseif ($off -eq 1580560853) {
        $fs.Seek($entryOffset + 5, [System.IO.SeekOrigin]::Begin) | Out-Null
        $bw = New-Object System.IO.BinaryWriter($fs)
        $bw.Write([int]1682589443)
        $bw.Flush()
        Write-Host "[2/3] patch.bin успешно обновлён (запись #836 перенесена на 1682589443)" -ForegroundColor Green
    } else {
        throw "Неожиданное смещение записи #836 в patch.bin: $off"
    }
} finally {
    $fs.Dispose()
}

# 3. Копируем исправленные S_Fink_Lockup_Geo.xxx и S_Fink_Lockup_Geo2.xxx
foreach ($fn in @("S_Fink_Lockup_Geo.xxx", "S_Fink_Lockup_Geo2.xxx")) {
    $src = Join-Path $fixedDir $fn
    $dst = Join-Path $xxxDir $fn
    if (-not (Test-Path -LiteralPath $src)) {
        throw "Не найден файл фикса: $src"
    }
    Copy-Item -LiteralPath $src -Destination $dst -Force
}
Write-Host "[3/3] Обновлены xxx\S_Fink_Lockup_Geo.xxx и xxx\S_Fink_Lockup_Geo2.xxx" -ForegroundColor Green

Write-Host ""
Write-Host "Готово! Теперь:" -ForegroundColor Cyan
Write-Host "1. Если вы уже пытались ставить старый русификатор — сначала проверьте целостность файлов игры в Steam."
Write-Host "2. Запустите bsi_installer.exe и установите русификатор как обычно."
