param([string]$Bin,[string]$Revit='C:\Program Files\Autodesk\Revit 2024')
$ErrorActionPreference='Stop'
if(!$Bin){throw 'Chọn thư mục đã biên dịch bằng -Bin'}
$w=(Resolve-Path -LiteralPath $Bin).Path
$fx=Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319'
& "$fx\csc.exe" /nologo /platform:x64 "/r:$fx\WPF\WindowsBase.dll" "/r:$fx\WPF\PresentationCore.dll" "/out:$w\Verify.exe" "$PSScriptRoot\Verify.cs"
if($LASTEXITCODE){throw 'Verify compile failed'}
& "$w\Verify.exe" $w $Revit
if($LASTEXITCODE){throw 'Verify failed'}
