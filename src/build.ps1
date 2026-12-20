param([switch]$Test)
$ErrorActionPreference="Stop"
Push-Location $PSScriptRoot
try {
$f="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$m=Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\UnionMetadata\10.*\Windows.winmd"|Sort-Object FullName -Descending|Select-Object -First 1
if(!$m){throw "Install Windows SDK 22621"}
$flags=@('/target:winexe','/out:../桌面猫.exe','/resource:atlas.png,atlas','/resource:posesA.png,posesA','/resource:posesB.png,posesB','/win32icon:cat.ico','/resource:profile.xaml,profile','/resource:cat.ico,icon','/resource:panel.xaml,panel')
if($Test){[void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot "../../work"));$flags+=@('/define:TEST','/target:exe','/out:../../work/test.exe')}
& "$f\csc.exe" /nologo /r:"$f\System.Runtime.InteropServices.WindowsRuntime.dll" /codepage:65001 /optimize+ /platform:x64 /r:"$m" /r:"$f\System.Runtime.WindowsRuntime.dll" /r:"$f\System.Runtime.dll" /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll @flags *.cs
if($LASTEXITCODE){throw "Build failed"}
} finally { Pop-Location }


