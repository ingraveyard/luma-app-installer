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
