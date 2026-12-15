# Фикс русификатора CGInfo для BioShock Infinite (Steam 2026 + Burial at Sea Ep.2)

Минимальный патч (~9 МБ), который применяет **все исправления** поверх уже скачанного оригинального установщика русификатора от **CGInfo** (`BioShockInfinite_cginfo_s`) для работы на актуальной Steam-версии **BioShock Infinite** (включая оба эпизода DLC *Burial at Sea*).

## Что исправляет
1. **Вылет `I/O failure operating on '..\..\XGame\CookedPCConsole_FR\WorldTextures1.tfc'`** — переносит запись `#836` в `patch.bin` в конец `WorldTextures1.tfc` и обновляет 5 смещений мипмапов в `S_Fink_Lockup_Geo.xxx` и `S_Fink_Lockup_Geo2.xxx`.
2. **Вылет `Fatal error!` в главном меню + русские вывески меню** — удаляет устаревший `xxx\XEntry_p.xxx` (2023 года), сохраняя обновлённый файл главного меню от Steam, и переносит 6 русских вывесок главного меню (включая «БАКАЛЕЯ и МЯСО у Курта») на их новые адреса в `WorldTextures2/3/5/6.tfc`.
3. **Неработающие русские текстуры в DLC *Burial at Sea — Episode 2* (`DLCC`)** — пересобирает `patch_c.bin` (перенаправляет все 267 текстур из мёртвой первой половины `*_DLCC.tfc` в активную вторую половину и `WorldTextures5/6_dlcc.tfc`, итого 268 активных записей) и обновляет `bsi_installer.exe` для поддержки `WorldTextures5/6.tfc` и `WorldTextures5/6_dlcc.tfc`.

## Как использовать
1. **Если вы уже ставили старый русификатор** — сначала восстановите чистые файлы игры в Steam:
   *ПКМ по игре → Свойства → Установленные файлы → Проверить целостность файлов игры*.
2. Скачайте и распакуйте все файлы патча в папку с оригинальным установщиком `BioShockInfinite_cginfo_s` (рядом с `bsi_installer.exe`, `patch.bin` и `patch_c.bin`).
3. Запустите **`apply_fix.bat`** и дождитесь сообщения `Готово! Все исправления применены.`.
4. Запустите обновлённый **`bsi_installer.exe`** и установите русификатор для основной игры и DLC как обычно.

## Исходный код `bsi_installer.exe`
В папке [`installer_src/`](installer_src/) лежит полный исходный код пересобранного `bsi_installer.exe` на C# (.NET Framework 4.0, WinForms). Установщик перекомпилирован начисто стандартным компилятором `csc.exe` без сторонних упаковщиков — единственное функциональное изменение относительно оригинального установщика CGInfo 3.0 это добавление `WorldTextures5.tfc` / `WorldTextures6.tfc` (в `Form1.tfcs`) и `WorldTextures5_dlcc.tfc` / `WorldTextures6_dlcc.tfc` (в `Form1.tfcs_c`).
