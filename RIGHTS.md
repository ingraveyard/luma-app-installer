# Предпродажная настройка / Pre-sale review

catalog.txt содержит ID, название, номера пресетов, режим, версию, SHA-256, заявленную лицензию, сайт, справочную ссылку и URL из winget show. Режим cache даёт возможность скачать для собственного обслуживания. Режим owner доступен только владельцу. Хеши относятся к снимку каталога. Онлайн-установка получает актуальную версию и проверку WinGet. В архиве отсутствуют сторонние установщики.

Это предварительный фильтр, юридическая проверка конкретной поставки остаётся за продавцом. Передача ПК с установленным ПО может считаться распространением. Если не можете выполнить условия, снимите галочку. Безопаснее предоставить владельцу возможность установить программы самостоятельно.

- 7-Zip и PeaZip. Учитывайте LGPL, ограничения unRAR и условия компонентов. [7-Zip](https://7-zip.org/license.txt)
- LibreOffice и Libre Hardware Monitor. MPL и отдельные условия компонентов, сохраняйте уведомления и доступ к соответствующим исходникам. [MPL](https://www.mozilla.org/MPL/2.0/)
- SumatraPDF, VLC, Telegram Desktop, OBS, Audacity, GIMP и Blender. Условия GPL конкретной версии, лицензии компонентов и обязанности по предоставлению соответствующего исходного кода при передаче бинарников. Одна ссылка на главную страницу может быть недостаточной. [GNU FAQ](https://www.gnu.org/licenses/gpl-faq.html)
- CrystalDiskInfo и CrystalDiskMark. Стандартные сборки с MIT по данным WinGet, сохраняйте уведомления об авторских правах и текст лицензии. Учитывайте отдельные условия оформления и компонентов.
- Firefox, Chrome, PDF24, Reader, Discord, Steam, Epic Games, Prime95, .NET Desktop, VC++ и DirectX закрыты в режиме продавца. Условия бренда, конкретного бинарного пакета, сервиса, OEM или распространения требуют отдельного рассмотрения. [Mozilla](https://www.mozilla.org/en-US/foundation/trademarks/distribution-policy/) · [Adobe OEM](https://www.adobe.com/products/reader/rdr_distribution1.html) · [PDF24 для бизнеса](https://tools.pdf24.org/en/creator)
- Geeks3D.FurMark.2 найден, коммерческие условия не подтверждены. Blender можно использовать для ручной проверки рендера, это не специализированный стресс-тест. Intel.IntelDriverAndSupportAssistant найден и исключён вместе с драйверными утилитами. Поиск NVIDIA App, Radeon и Luma PC Check не дал подходящих пакетов. Нагрузка не запускается. Не включены HWiNFO, платный Office, репаки и пробные версии.

## English

Fields in catalog.txt are ID, display name, preset numbers, mode, version, SHA-256, declared license, homepage, reference link and installer URL. All 27 IDs were checked with winget show. The source is the Microsoft community catalog. Third-party binaries are excluded from this release.

The cache flag allows local download for servicing only. It grants no redistribution rights. Before transferring a PC, check the exact binary and components, preserve notices and license texts, satisfy applicable GPL/LGPL/MPL source obligations and review trademark restrictions. MIT requires copyright and permission notices. Respect unRAR restrictions. Omit packages if obligations cannot be met. Owner-only software has no pre-sale clearance. Adobe OEM distribution requires separate review. Driver utilities and FurMark are excluded. Blender is a manual rendering workload only. No driver or stress job is launched by Luma.
Fields 11 and 12 in catalog.txt specify WinGet installer type and optional installer locale. The pinned SHA-256 identifies the exact payload. Optional field 13 specifies the download architecture (default x64). Apache OpenOffice uses x86. No separate PE header analysis.

## Apache OpenOffice & NVIDIA App

[Apache OpenOffice](https://www.openoffice.org/license.html) распространяется под [Apache License 2.0](https://www.apache.org/licenses/LICENSE-2.0). При передаче сохраняйте текст лицензии, применимые уведомления NOTICE и условия компонентов. Учитывайте права на товарные знаки. [NVIDIA App](https://www.nvidia.com/en-us/software/nvidia-app/) доступна только по ссылке. Проверяйте условия NVIDIA перед установкой.

Preserve the Apache license, relevant NOTICE files and component notices when redistributing OpenOffice. Review trademarks and third-party terms separately. NVIDIA App is an external link only. No NVIDIA software, drivers or rights to redistribute them are included.
