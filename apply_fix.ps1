$ErrorActionPreference = 'Stop'
$baseDir = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "=== Полный фикс русификатора CGInfo для BioShock Infinite (Steam 2026 + Burial at Sea Ep.2) ===" -ForegroundColor Cyan

$patchBin  = Join-Path $baseDir "patch.bin"
$patchCBin = Join-Path $baseDir "patch_c.bin"
$xxxDir    = Join-Path $baseDir "xxx"
$fixedXxx  = Join-Path $baseDir "fixed_xxx"
$fixedBin  = Join-Path $baseDir "fixed_bin"
$remapCsv  = Join-Path $baseDir "patch_c_remap.csv"

if (-not (Test-Path -LiteralPath $patchBin) -or -not (Test-Path -LiteralPath $xxxDir)) {
    Write-Host "[ОШИБКА] Не найдены patch.bin или папка xxx\" -ForegroundColor Red
    Write-Host "Распакуйте все файлы патча в папку с оригинальным установщиком CGInfo (рядом с bsi_installer.exe и patch.bin) и запустите apply_fix.bat снова." -ForegroundColor Yellow
    exit 1
}

# 1. Удаляем устаревший XEntry_p.xxx (2023 года), чтобы не перезаписывал обновлённый файл главного меню от Steam
$xentry = Join-Path $xxxDir "XEntry_p.xxx"
if (Test-Path -LiteralPath $xentry) {
    Remove-Item -LiteralPath $xentry -Force
    Write-Host "[1/5] Удалён устаревший xxx\XEntry_p.xxx" -ForegroundColor Green
} else {
    Write-Host "[1/5] xxx\XEntry_p.xxx уже отсутствует (ОК)" -ForegroundColor Gray
}

# 2. Обновляем смещение записи #836 (1580560853 -> 1682589443) и добавляем 6 перенесённых вывесок главного меню (WorldTextures2/3/5/6.tfc)
$menuAdds = @(
    @{ SrcIdx = 68;  DstTi = [byte]9; DstOff = [int]29846510;   Len = [int]1759834 },
    @{ SrcIdx = 70;  DstTi = [byte]2; DstOff = [int]1688134232; Len = [int]1419347 },
    @{ SrcIdx = 595; DstTi = [byte]8; DstOff = [int]42882456;   Len = [int]1938485 },
    @{ SrcIdx = 769; DstTi = [byte]2; DstOff = [int]1674469738; Len = [int]2254694 },
    @{ SrcIdx = 789; DstTi = [byte]9; DstOff = [int]31606344;   Len = [int]494171  },
    @{ SrcIdx = 790; DstTi = [byte]3; DstOff = [int]1786669222; Len = [int]1845974 }
)

$entryOffset = 4 + 836 * 9
$needAppendMenu = $false
$fs = [System.IO.File]::Open($patchBin, [System.IO.FileMode]::Open, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
try {
    $br = New-Object System.IO.BinaryReader($fs)
    $count = $br.ReadInt32()
    if ($count -ne 867 -and $count -ne 873) {
        throw "Неожиданное количество записей в patch.bin: $count (ожидалось 867 или 873)"
    }
    $fs.Seek($entryOffset, [System.IO.SeekOrigin]::Begin) | Out-Null
    $tfcIdx = $br.ReadByte()
    $len = $br.ReadInt32()
    $off = $br.ReadInt32()

    if ($tfcIdx -ne 1 -or $len -ne 2424445) {
        throw "Неожиданная запись #836 в patch.bin: tfcIdx=$tfcIdx, len=$len"
    }

    if ($off -eq 1580560853) {
        $fs.Seek($entryOffset + 5, [System.IO.SeekOrigin]::Begin) | Out-Null
        $bw = New-Object System.IO.BinaryWriter($fs)
        $bw.Write([int]1682589443)
        $bw.Flush()
        Write-Host "[2/5] Запись #836 в patch.bin перенесена на 1682589443" -ForegroundColor Green
    } elseif ($off -ne 1682589443) {
        throw "Неожиданное смещение записи #836 в patch.bin: $off"
    }

    if ($count -eq 867) {
        $needAppendMenu = $true
    } else {
        Write-Host "[2/5] patch.bin уже обновлён (873 записи, включая 6 вывесок главного меню, ОК)" -ForegroundColor Gray
    }
} finally {
    $fs.Dispose()
}

if ($needAppendMenu) {
    Write-Host "[2/5] Добавляем 6 русских вывесок главного меню в patch.bin (подождите пару секунд)..." -ForegroundColor Cyan
    $tmpMain = $patchBin + ".tmp"
    if (Test-Path -LiteralPath $tmpMain) { Remove-Item -LiteralPath $tmpMain -Force }

    $fsIn = [System.IO.File]::OpenRead($patchBin)
    $fsOut = [System.IO.File]::Open($tmpMain, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
    try {
        $brM = New-Object System.IO.BinaryReader($fsIn)
        $bwM = New-Object System.IO.BinaryWriter($fsOut)
        $origCnt = $brM.ReadInt32()
        $origTi  = New-Object byte[] $origCnt
        $origLen = New-Object int[] $origCnt
        $origOff = New-Object int[] $origCnt
        $dataPos = New-Object long[] $origCnt
        [long]$hdrEnd = 4 + $origCnt * 9
        [long]$curPos = $hdrEnd
        for ($i = 0; $i -lt $origCnt; $i++) {
            $origTi[$i]  = $brM.ReadByte()
            $origLen[$i] = $brM.ReadInt32()
            $origOff[$i] = $brM.ReadInt32()
            $dataPos[$i] = $curPos
            $curPos += $origLen[$i]
        }

        foreach ($m in $menuAdds) {
            if ($origLen[$m.SrcIdx] -ne $m.Len) {
                throw "Несовпадение длины записи #$($m.SrcIdx) в patch.bin (ожидалось $($m.Len), найдено $($origLen[$m.SrcIdx]))"
            }
        }

        # Записываем новый заголовок (867 + 6 = 873 записей)
        $bwM.Write([int]($origCnt + $menuAdds.Count))
        for ($i = 0; $i -lt $origCnt; $i++) {
            $bwM.Write([byte]$origTi[$i])
            $bwM.Write([int]$origLen[$i])
            $bwM.Write([int]$origOff[$i])
        }
        foreach ($m in $menuAdds) {
            $bwM.Write([byte]$m.DstTi)
            $bwM.Write([int]$m.Len)
            $bwM.Write([int]$m.DstOff)
        }
        $bwM.Flush()

        # Потоково копируем все оригинальные данные
        $fsIn.Seek($hdrEnd, [System.IO.SeekOrigin]::Begin) | Out-Null
        $bufM = New-Object byte[] (8 * 1024 * 1024)
        while ($true) {
            $read = $fsIn.Read($bufM, 0, $bufM.Length)
            if ($read -le 0) { break }
            $fsOut.Write($bufM, 0, $read)
        }

        # Дописываем 6 блоков вывесок главного меню из исходных записей
        foreach ($m in $menuAdds) {
            $fsIn.Seek($dataPos[$m.SrcIdx], [System.IO.SeekOrigin]::Begin) | Out-Null
            $rem = $m.Len
            while ($rem -gt 0) {
                $toRead = [Math]::Min($bufM.Length, $rem)
                $read = $fsIn.Read($bufM, 0, $toRead)
                if ($read -le 0) { throw "Неожиданный конец patch.bin на записи #$($m.SrcIdx)" }
                $fsOut.Write($bufM, 0, $read)
                $rem -= $read
            }
        }
        $fsOut.Flush()
    } finally {
        $fsIn.Dispose()
        $fsOut.Dispose()
    }

    Remove-Item -LiteralPath $patchBin -Force
    Move-Item -LiteralPath $tmpMain -Destination $patchBin -Force
    Write-Host "[2/5] patch.bin успешно обновлён (873 записи: фикс #836 + 6 вывесок главного меню)" -ForegroundColor Green
}

# 3. Копируем исправленные S_Fink_Lockup_Geo.xxx и S_Fink_Lockup_Geo2.xxx
foreach ($fn in @("S_Fink_Lockup_Geo.xxx", "S_Fink_Lockup_Geo2.xxx")) {
    $src = Join-Path $fixedXxx $fn
    $dst = Join-Path $xxxDir $fn
    if (-not (Test-Path -LiteralPath $src)) {
        throw "Не найден файл фикса: $src"
    }
    Copy-Item -LiteralPath $src -Destination $dst -Force
}
Write-Host "[3/5] Обновлены xxx\S_Fink_Lockup_Geo.xxx и xxx\S_Fink_Lockup_Geo2.xxx" -ForegroundColor Green

# 4. Перемапливаем patch_c.bin для Burial at Sea Эпизод 2 (267 -> 268 активных записей across all 10 DLCC TFCs)
if (-not (Test-Path -LiteralPath $patchCBin)) {
    Write-Host "[4/5] patch_c.bin не найден (пропущено — нет файлов DLC Burial at Sea)" -ForegroundColor Yellow
} else {
    if (-not (Test-Path -LiteralPath $remapCsv)) {
        throw "Не найдена таблица перемаппинга: $remapCsv"
    }
    $fsIn = [System.IO.File]::OpenRead($patchCBin)
    $needRemap = $false
    try {
        $brC = New-Object System.IO.BinaryReader($fsIn)
        $cntC = $brC.ReadInt32()
        if ($cntC -eq 268) {
            Write-Host "[4/5] patch_c.bin уже пересобран для 2-го эпизода DLC (268 записей, ОК)" -ForegroundColor Gray
        } elseif ($cntC -eq 267) {
            $needRemap = $true
        } else {
            throw "Неожиданное количество записей в patch_c.bin: $cntC (ожидалось 267 или 268)"
        }
    } finally {
        $fsIn.Dispose()
    }

    if ($needRemap) {
        Write-Host "[4/5] Пересборка patch_c.bin под активные текстуры Burial at Sea Ep.2 (подождите пару секунд)..." -ForegroundColor Cyan
        $rows = Get-Content -LiteralPath $remapCsv | Where-Object { $_.Trim() -ne "" }
        $remapRows = New-Object System.Collections.Generic.List[object]
        foreach ($line in $rows) {
            $p = $line.Split(',')
            $remapRows.Add(@{
                OrigIdx = [int]$p[0]
                SrcTi   = [byte]$p[1]
                Len     = [int]$p[2]
                SrcOff  = [int]$p[3]
                NewTi   = [byte]$p[4]
                NewOff  = [int]$p[5]
            })
        }
        if ($remapRows.Count -ne 268) {
            throw "Неожиданное число строк в patch_c_remap.csv: $($remapRows.Count)"
        }

        $tmpPath = $patchCBin + ".tmp"
        if (Test-Path -LiteralPath $tmpPath) { Remove-Item -LiteralPath $tmpPath -Force }

        $fsIn = [System.IO.File]::OpenRead($patchCBin)
        $fsOut = [System.IO.File]::Open($tmpPath, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
        try {
            $brC = New-Object System.IO.BinaryReader($fsIn)
            $bwC = New-Object System.IO.BinaryWriter($fsOut)
            $origCnt = $brC.ReadInt32()

            # Read original table and compute data offsets inside patch_c.bin
            $origTi  = New-Object byte[] $origCnt
            $origLen = New-Object int[] $origCnt
            $origOff = New-Object int[] $origCnt
            $dataPos = New-Object long[] $origCnt
            [long]$curPos = 4 + $origCnt * 9
            for ($i = 0; $i -lt $origCnt; $i++) {
                $origTi[$i]  = $brC.ReadByte()
                $origLen[$i] = $brC.ReadInt32()
                $origOff[$i] = $brC.ReadInt32()
                $dataPos[$i] = $curPos
                $curPos += $origLen[$i]
            }

            # Validate every remap row against original patch_c.bin header
            foreach ($r in $remapRows) {
                $idx = $r.OrigIdx
                if ($origTi[$idx] -ne $r.SrcTi -or $origLen[$idx] -ne $r.Len -or $origOff[$idx] -ne $r.SrcOff) {
                    throw "Несовпадение записи #$idx в patch_c.bin (возможно, другая версия русификатора)"
                }
            }

            # Write new header (268 entries)
            $bwC.Write([int]$remapRows.Count)
            foreach ($r in $remapRows) {
                $bwC.Write([byte]$r.NewTi)
                $bwC.Write([int]$r.Len)
                $bwC.Write([int]$r.NewOff)
            }
            $bwC.Flush()

            # Stream payloads
            $buf = New-Object byte[] (4 * 1024 * 1024)
            foreach ($r in $remapRows) {
                $idx = $r.OrigIdx
                $fsIn.Seek($dataPos[$idx], [System.IO.SeekOrigin]::Begin) | Out-Null
                $rem = $r.Len
                while ($rem -gt 0) {
                    $toRead = [Math]::Min($buf.Length, $rem)
                    $read = $fsIn.Read($buf, 0, $toRead)
                    if ($read -le 0) { throw "Неожиданный конец файла patch_c.bin на записи #$idx" }
                    $fsOut.Write($buf, 0, $read)
                    $rem -= $read
                }
            }
            $fsOut.Flush()
        } finally {
            $fsIn.Dispose()
            $fsOut.Dispose()
        }

        Remove-Item -LiteralPath $patchCBin -Force
        Move-Item -LiteralPath $tmpPath -Destination $patchCBin -Force
        Write-Host "[4/5] patch_c.bin успешно пересобран (268 активных записей для 2-го эпизода DLC)" -ForegroundColor Green
    }
}

# 5. Обновляем bsi_installer.exe (добавлена поддержка WorldTextures5/6.tfc и WorldTextures5/6_dlcc.tfc)
$srcExe = Join-Path $fixedBin "bsi_installer.exe"
$dstExe = Join-Path $baseDir "bsi_installer.exe"
if (-not (Test-Path -LiteralPath $srcExe)) {
    throw "Не найден обновлённый bsi_installer.exe: $srcExe"
}
Copy-Item -LiteralPath $srcExe -Destination $dstExe -Force
Write-Host "[5/5] Обновлён bsi_installer.exe (поддержка WorldTextures5/6.tfc и WorldTextures5/6_dlcc.tfc)" -ForegroundColor Green

Write-Host ""
Write-Host "Готово! Все исправления применены." -ForegroundColor Cyan
Write-Host "1. Если вы уже ставили старую версию русификатора — сначала проверьте целостность файлов игры в Steam."
Write-Host "2. Запустите обновлённый bsi_installer.exe и установите русификатор для основной игры и DLC."
