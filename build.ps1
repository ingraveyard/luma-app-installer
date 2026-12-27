$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$fw="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$fw\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:icon.ico /out:Luma.exe /resource:mascot.png /resource:qr.png /resource:catalog.txt /resource:Main.xaml /r:"$fw\WPF\PresentationFramework.dll" /r:"$fw\WPF\PresentationCore.dll" /r:"$fw\WPF\WindowsBase.dll" /r:System.Xaml.dll /r:System.Windows.Forms.dll Luma.cs
if($LASTEXITCODE){throw 'Build failed'}
$p=Start-Process .\Luma.exe -ArgumentList '--test' -PassThru -Wait -WindowStyle Hidden
Get-Content tests.log
if($p.ExitCode){throw 'Tests failed'}
