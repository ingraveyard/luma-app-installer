# NOX App Installer

> **Обновление бренда:** NOX App Installer — новое название в каталоге NOX Vector. Текущие загружаемые сборки могут сохранять прежнее имя и имена файлов; инструкции ниже относятся к опубликованному выпуску.

**1.1.0 Beta** · Windows 10/11 x64 · WPF · WinGet · Русский интерфейс

[Download EXE / Скачать EXE](https://github.com/ingraveyard/luma-app-installer/releases/download/v1.1.0-beta/Luma.exe) · [Release & SHA-256](https://github.com/ingraveyard/luma-app-installer/releases/tag/v1.1.0-beta) · [Русский](#русский) · [English](#english) · [Changelog](CHANGELOG.md)

Choose a preset, save reusable named app sets or follow the guided New PC workflow. Check versions, install in sequence, upgrade installed selections with confirmation, review local history and save verified installers for 14 supported entries.

Выберите готовый набор из 27 приложений, сохраните собственный набор или пройдите три шага режима «Новый ПК». Проверяйте версии, запускайте установку, обновляйте установленные приложения после подтверждения, просматривайте журнал и скачивайте проверенные установщики.

> **Unsigned prerelease / Неподписанная бета.** 35 automated checks passed, including mocked updates, retries, named-set persistence and the New PC flow. A live read-only WinGet 1.30.320 lookup for 7-Zip passed in 1.1.0. The previous 1.0.1 build passed an OpenOffice RU x86 download. Real installation, upgrade and offline execution remain untested.
>
> Пройдено 35 автоматических проверок: в том числе сохранение наборов, обновления и повтор ошибок на имитаторе WinGet, режим «Новый ПК». В 1.1.0 проверен статус 7-Zip реальным WinGet 1.30.320 без установки; в 1.0.1 прошло скачивание OpenOffice RU x86. Реальные установка, обновление и автономный запуск не тестировались.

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
`79ADB6088A186DF07471BFFDE8F9DCD28A94EB1D0F4C8B99E4FBB36475DE98EF`

No third-party installers are bundled. Review [license notes](RIGHTS.md) before distributing software with a PC. Сторонние установщики не включены. Перед передачей ПК ознакомьтесь с [условиями распространения](RIGHTS.md).
## Русский

**Новое в 1.1.0 Beta.**

- **Мои наборы.** Отметьте приложения, введите имя набора и нажмите «Сохранить». В следующий запуск выберите имя в списке и нажмите «Выбрать». Замена набора требует подтверждения; импорт не запускает установки. Наборы хранит приложение локально, в `%LOCALAPPDATA%\Luma\AppInstaller\Sets`. Доступ к позициям владельца по-прежнему требует галочки владельца.
- **Обновить.** Обновляет только отмеченные и уже установленные программы через WinGet, пропускает отсутствующие. Список выбранных программ показывается перед запуском. Обновления не выполняются автоматически при старте и не обходят UAC или соглашения. Галочка «Обновлять установленные» отдельно разрешает обновление в обычной очереди установки.
- **Журнал.** Проверки, установки, обновления и повторы сохраняют отдельные локальные отчёты в `%LOCALAPPDATA%\Luma\AppInstaller\History`. Кнопка «Журнал» открывает прошлые запуски, «Отчёт» экспортирует текущий. Повтор ошибок сохраняет прошлую запись и исходный режим обновления. Перед передачей отчёта проверьте содержимое; отчёты могут включать вывод WinGet и пути к файлам.
- **Новый ПК.** Нажмите пресет «Новый ПК», выберите нужные программы, проверьте версии, запустите подтверждённую установку и проверьте журнал. По умолчанию существующие приложения не обновляются. Драйверы и Windows Update проверяются вручную.
- QR TikTok уменьшен (82 → 74 px), декодирование подтверждено на WPF-снимке интерфейса.

![Мои наборы / Saved sets](sets.png)

**Новое в 1.0.1.** Отметьте Apache OpenOffice отдельно. Если нужен только он, снимите галочку LibreOffice после выбора набора «Офис». OpenOffice 4.1.17 обозначен в WinGet как 4.117.9818. Для русской версии загружается установщик x86 на Windows x64. Кнопка NVIDIA App открывает [официальную страницу NVIDIA](https://www.nvidia.com/en-us/software/nvidia-app/). Установка приложения и выбор драйверов остаются за вами. Карточка не входит в очередь, импорт или экспорт.

Портативная неподписанная утилита для Windows 10/11 x64 с .NET Framework 4.8 и WinGet 1.8+ (проверена версия 1.30.320). Требуются интернет, App Installer и работающий псевдоним winget.exe. Запускайте Luma.exe от обычного пользователя. Если WinGet запрашивает условия источника, изучите их в терминале самостоятельно. Luma не подтверждает соглашения. Не отключайте защиту.

1. Выберите пресет или программы вручную. Пресет заменяет выбор. Для своего компьютера сначала отметьте режим владельца. Он открывает ещё 13 позиций. При подготовке на продажу оставьте его выключенным и изучите RIGHTS.md.
2. «Проверить» вызывает list и show для отмеченных ID. Разверните подсказку статуса для полной строки. Доступная версия зависит от источника и архитектуры. Карточка до проверки показывает сохранённую версию. Условия и источник открываются через ⓘ.
3. «Установить» запрашивает подтверждение и выполняет последовательные команды --silent. Обновления включаются отдельно. Системные запросы UAC могут появиться. Для VC++, .NET и DirectX выбирайте только необходимые приложению версии. Luma не определяет эти зависимости за вас.
4. «Отмена» останавливает очередь после текущей команды. При зависании установщика автоматического тайм-аута нет. Повтор обрабатывает отмеченные ошибки последней операции, сохраняя историю предыдущей попытки. Журнал хранится локально. Перед передачей проверьте пути и вывод WinGet в отчёте.
5. Импорт и экспорт используют TXT по одному точному ID на строку, до 8 КБ. Пустые строки, дубликаты и недоступные ID отклоняются. Импорт ничего не запускает.

### Скачивание

Выберите позиции ↓ и каталог на носителе. Создаётся отдельная папка для каждого пакета. Используются версия и SHA-256 из catalog.txt для Windows x64, без зависимостей. При отличии языка, архитектуры, смене файла или снятии версии проверка может завершиться ошибкой. Используйте только файлы с успешным статусом и SHA256SUMS.txt. Папки .partial не используйте даже при наличии контрольной суммы. После проверки одного установщика Luma удаляет сопутствующие YAML, отклоняет лишние файлы и только затем переименовывает папку. Повторно проверьте хеш после переноса через Get-FileHash и эталон из доверенной копии каталога. Установщик может требовать интернет. Luma не выполняет автономную установку.

## English

**New in 1.1.0 Beta.**

- **Saved sets:** select apps, type a set name and click Save (Сохранить). Choose it on later launches and click Select (Выбрать). Overwrite requires explicit confirmation. Sets are local in `%LOCALAPPDATA%\Luma\AppInstaller\Sets`. Owner-only entries still require the owner checkbox.
- **Update** (Обновить) upgrades only selected apps that are already installed, skipping missing apps. It lists selections and requires confirmation before calling WinGet. No automatic startup update or auto-accepting source terms; UAC can still appear. The separate install-queue update checkbox remains available.
- **History** (Журнал) opens past local run logs in `%LOCALAPPDATA%\Luma\AppInstaller\History`. Failed attempts and subsequent retries are separate records; retry preserves the prior update setting. Review logs for paths and WinGet output before sharing. Report (Отчёт) exports the current run.
- **New PC:** choose the New PC preset, review the selected apps, check package status, confirm installation and review the log. Updates are off by default. Windows Update and drivers remain manual.
- TikTok QR has been reduced from 82 to 74 px and decoded from the rendered WPF screen capture.

**New in 1.0.1.** Choose Apache OpenOffice separately. The Office preset still selects LibreOffice, so clear it if you only want OpenOffice. WinGet lists 4.1.17 as 4.117.9818. The [manifest](https://github.com/microsoft/winget-pkgs/blob/master/manifests/a/Apache/OpenOffice/4.117.9818/Apache.OpenOffice.installer.yaml) selects a Russian x86 installer on Windows x64. The NVIDIA App card opens NVIDIA’s official site only. It is excluded from the queue, imports and exports. No drivers are installed by this action.

Portable, unsigned Windows 10/11 x64 utility with a Russian interface. Requires .NET Framework 4.8, internet, App Installer and a working WinGet 1.8+ app execution alias. Run Luma.exe as a standard user. Review any source terms separately in WinGet. Luma never auto-accepts agreements.

Choose New PC, Office, Gaming or Diagnostics, or check individual entries. Presets replace the selection. Only enable the owner checkbox for your own machine, before choosing a preset. Read RIGHTS.md before preparing a machine for sale. Use ⓘ for license links. Check (Проверить) runs list and show. Hover for details. Install (Установить) runs silent commands in order after confirmation. Updates require the second checkbox. UAC may appear. Select runtimes only when needed. Cancel waits for the current command without a timeout. Retry uses selected failures from the last run. Review the persistent local history or export the current report, checking paths before sharing.

Import/export uses UTF-8 TXT, one exact ID per line, up to 8 KB. Duplicates, blank lines and unavailable IDs are rejected. Download (Скачать) saves pinned ↓ installers to the selected drive without dependencies and checks their SHA-256 against the embedded catalog. Never use .partial folders. The app checks exactly one pinned installer, removes YAML sidecars and rejects other entries before publishing the folder. Only use successful files with SHA256SUMS.txt and verify again after copying. Availability and locale may change. Internet may still be necessary. Offline execution is outside this beta.

## Build / Сборка

From the source folder run ./build.ps1 in PowerShell with the Windows .NET Framework 4.8 compiler. No external build packages. Luma.exe --test runs hidden mock and rendering tests and writes tests.log, catalog.png, sets.png, gaming.png and minimum.png. Test and probe history use isolated temporary storage. Luma.exe --probe checks WinGet and 7-Zip status only, writing probe.log. All probes require a writable working directory. Luma.exe --probe-download-7zip downloads only 7-Zip into a new test folder under the working directory. Use --probe-openoffice for a read-only status check or --probe-download-openoffice for a real download. Download probes passed on WinGet 1.30.320 in 1.0.1; the read-only 7-Zip probe also passed in 1.1.0. The downloaded payload matched the [Apache SHA-256](https://downloads.apache.org/openoffice/4.1.17/binaries/ru/Apache_OpenOffice_4.1.17_Win_x86_install_ru.exe.sha256). No real install, upgrade or offline execution was tested. Before release use a disposable Windows VM for these scenarios and test UAC, failure recovery, locale, DPI and Windows 10/11 compatibility.

[WinGet download](https://learn.microsoft.com/windows/package-manager/winget/download) · [WinGet install](https://learn.microsoft.com/windows/package-manager/winget/install) · [Manifests](https://github.com/microsoft/winget-pkgs)
