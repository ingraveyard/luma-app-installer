# 1.1.0 Beta

- Named local app sets: save, choose, persist across restarts, validate names and IDs, confirm replacement.
- Selected installed apps can be updated via a separate confirmed WinGet queue; missing apps are skipped. No startup or unattended upgrade.
- Persistent, separate run history includes errors and retries; retained update setting for retries.
- Guided New PC workflow: review selection, check status, confirm install, inspect history. Existing apps are skipped unless updates are enabled.
- Reduced TikTok QR from 82 to 74 px; verified by decoding a WPF-rendered screenshot.
- 35 automated checks and live read-only WinGet 1.30.320 lookup passed. Real installation, upgrade and offline execution remain untested.
- Собственные сохраняемые наборы, подтверждаемое обновление только установленных программ, локальный журнал ошибок/повторов и пошаговый режим «Новый ПК». Проверено декодирование уменьшенного TikTok QR, пройдено 35 автоматических проверок и запрос статуса 7-Zip через реальный WinGet 1.30.320. Реальная установка и обновление пока не проверялись.

# 1.0.1 Beta

- Added Apache OpenOffice 4.1.17 (WinGet 4.117.9818, x86, ru) alongside LibreOffice. Office still selects LibreOffice by default.
- Added an explicit manual link to NVIDIA App outside the WinGet queue. No driver actions.
- Selected download architecture per package and included it in verified filenames.
- Добавлен Apache OpenOffice для ручного выбора в списке. Набор «Офис» сохраняет LibreOffice. Карточка NVIDIA App открывает официальный сайт и ничего не устанавливает.
- 26 automated checks. See README for live test scope.

# 1.0 Beta

- Initial portable WPF build with embedded mascot, QR and 26 WinGet IDs.
- Four presets, owner filter, validated TXT import/export, sequential queue, optional updates, stop and retry.
- Pinned downloads for 13 entries, SHA-256 verification, manual report export.
- Hidden mock tests, WPF screenshots and a read-only WinGet smoke test.
- Pending isolated installation, upgrade and offline validation, commercial distribution review and signing.

## 1.0 Beta revision 2
- Require x64, pinned installer type and optional locale. Reject ambiguous payloads and remove YAML sidecars before publishing cache folders.
- Added tampering, type, architecture and duplicate tests. Live 7-Zip download verified without execution.
