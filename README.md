# Luma App Installer

**1.0 Beta r2** · Windows 10/11 x64 · WPF · WinGet · Русский интерфейс

[Download EXE / Скачать EXE](https://github.com/ingraveyard/luma-app-installer/releases/download/v1.0-beta/Luma.exe) · [Release & SHA-256](https://github.com/ingraveyard/luma-app-installer/releases/tag/v1.0-beta) · [Русский](#русский) · [English](#english) · [Changelog](CHANGELOG.md)

Choose a preset or build a custom queue from 26 apps. Check versions, install in sequence and save verified installers for 13 supported entries.

Выберите один из четырёх наборов или соберите свой из 26 приложений. Проверьте версии, запустите установку по очереди или сохраните установщики для 13 поддерживаемых позиций.

> **Unsigned prerelease / Неподписанная бета.** 21 automated checks passed. Live testing covered package lookup and one 7-Zip download. Installation, upgrades and offline execution remain untested.
>
> 21 автоматическая проверка пройдена. Через WinGet проверены поиск пакетов и скачивание 7-Zip. Установка, обновление и автономный запуск не тестировались.

![Luma app catalog / Каталог приложений](catalog.png)

<details>
<summary>Gaming preset / Игровой набор</summary>

![Gaming preset](gaming.png)

</details>

### Verify / Проверка файла

~~~powershell
Get-FileHash .\Luma.exe -Algorithm SHA256
~~~

Expected / Ожидаемый SHA-256
`EBD361D271477F1A5258080B6AE97C81BABE22451DEEC4157856336FCD696707`

No third-party installers are bundled. Review [license notes](RIGHTS.md) before distributing software with a PC. Сторонние установщики не включены. Перед передачей ПК ознакомьтесь с [условиями распространения](RIGHTS.md).
## Русский

Портативная неподписанная утилита для Windows 10/11 x64 с .NET Framework 4.8 и WinGet 1.8+ (проверена версия 1.30.320). Требуются интернет, App Installer и работающий псевдоним winget.exe. Запускайте Luma.exe от обычного пользователя. Если WinGet запрашивает условия источника, изучите их в терминале самостоятельно. Luma не подтверждает соглашения. Не отключайте защиту.

1. Выберите пресет или программы вручную. Пресет заменяет выбор. Для своего компьютера сначала отметьте режим владельца. Он открывает ещё 13 позиций. При подготовке на продажу оставьте его выключенным и изучите RIGHTS.md.
2. «Проверить» вызывает list и show для отмеченных ID. Разверните подсказку статуса для полной строки. Доступная версия зависит от источника и архитектуры. Карточка до проверки показывает сохранённую версию. Условия и источник открываются через ⓘ.
3. «Установить» запрашивает подтверждение и выполняет последовательные команды --silent. Обновления включаются отдельно. Системные запросы UAC могут появиться. Для VC++, .NET и DirectX выбирайте только необходимые приложению версии. Luma не определяет эти зависимости за вас.
4. «Отмена» останавливает очередь после текущей команды. При зависании установщика автоматического тайм-аута нет. Повтор обрабатывает отмеченные ошибки последней операции. Сохраните отчёт до следующего запуска очереди. Перед передачей проверьте пути и вывод WinGet в отчёте.
5. Импорт и экспорт используют TXT по одному точному ID на строку, до 8 КБ. Пустые строки, дубликаты и недоступные ID отклоняются. Импорт ничего не запускает.

### Скачивание

Выберите позиции ↓ и каталог на носителе. Создаётся отдельная папка для каждого пакета. Используются версия и SHA-256 из catalog.txt для Windows x64, без зависимостей. При отличии языка, архитектуры, смене файла или снятии версии проверка может завершиться ошибкой. Используйте только файлы с успешным статусом и SHA256SUMS.txt. Папки .partial не используйте даже при наличии контрольной суммы. После проверки одного установщика Luma удаляет сопутствующие YAML, отклоняет лишние файлы и только затем переименовывает папку. Повторно проверьте хеш после переноса через Get-FileHash и эталон из доверенной копии каталога. Установщик может требовать интернет. Luma не выполняет автономную установку.

## English

Portable, unsigned Windows 10/11 x64 utility with a Russian interface. Requires .NET Framework 4.8, internet, App Installer and a working WinGet 1.8+ app execution alias. Run Luma.exe as a standard user. Review any source terms separately in WinGet. Luma never auto-accepts agreements.

Choose New PC, Office, Gaming or Diagnostics, or check individual entries. Presets replace the selection. Only enable the owner checkbox for your own machine, before choosing a preset. Read RIGHTS.md before preparing a machine for sale. Use ⓘ for license links. Check (Проверить) runs list and show. Hover for details. Install (Установить) runs silent commands in order after confirmation. Updates require the second checkbox. UAC may appear. Select runtimes only when needed. Cancel waits for the current command without a timeout. Retry uses selected failures from the last run. Export the report before starting a new queue and review paths before sharing it.

Import/export uses UTF-8 TXT, one exact ID per line, up to 8 KB. Duplicates, blank lines and unavailable IDs are rejected. Download (Скачать) saves pinned ↓ installers to the selected drive without dependencies and checks their SHA-256 against the embedded catalog. Never use .partial folders. The app checks exactly one pinned installer, removes YAML sidecars and rejects other entries before publishing the folder. Only use successful files with SHA256SUMS.txt and verify again after copying. Availability and locale may change. Internet may still be necessary. Offline execution is outside this beta.

## Build / Сборка

From the source folder run ./build.ps1 in PowerShell with the Windows .NET Framework 4.8 compiler. No external build packages. Luma.exe --test runs hidden mock and rendering tests and writes tests.log, catalog.png and gaming.png. Luma.exe --probe checks WinGet and 7-Zip status only, writing probe.log. Both require a writable working directory. Luma.exe --probe-download-7zip downloads only 7-Zip into a new test folder under the working directory. The real 7-Zip 26.06 x64 MSI download passed on WinGet 1.30.320. No real install, upgrade or offline execution was tested. Before release use a disposable Windows VM for these scenarios and test UAC, failure recovery, locale, DPI and Windows 10/11 compatibility.

[WinGet download](https://learn.microsoft.com/windows/package-manager/winget/download) · [WinGet install](https://learn.microsoft.com/windows/package-manager/winget/install) · [Manifests](https://github.com/microsoft/winget-pkgs)



