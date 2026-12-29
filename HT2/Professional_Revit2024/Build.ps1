param([string]$DotNet='dotnet',[string]$Revit='C:\Program Files\Autodesk\Revit 2024',[string]$Output='build')
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
 $sdk=& $DotNet --list-sdks | Where-Object {$_ -match '^10\.\d+\.\d+ \['}|Select-Object -Last 1
 if(!$sdk -or $sdk -notmatch '^(\S+) \[(.+)\]'){throw 'Cần .NET SDK 10'}
 $csc=Join-Path $Matches[2] "$($Matches[1])\Roslyn\bincore\csc.dll"
 $out=(Resolve-Path -LiteralPath $Output).Path
 $ref=Get-Content references.txt | ForEach-Object {$_.Trim('"').Replace('@REVIT@',$Revit).Replace('@WIN@',$env:SystemRoot)}
 function Build-HT2Module($name,$dependencies,$kind='library'){
   $params=@('/nologo','/parallel-','/platform:x64',"/target:$kind",'/nostdlib','/optimize+','/deterministic+','/codepage:65001','/define:NET48,REVIT2024,R24,R24PLUS')
   $params+=@($ref|Where-Object {($name -eq 'Route' -or $_ -notlike '*AvalonDock*') -and ($name -notin 'Core','OrderTest' -or $_ -notlike '*RevitAPI*')})
   foreach($dep in $dependencies){$params+="/r:$out\HT2.Pro.$dep.dll"}
   if($kind -eq 'library'){
    if(Test-Path "$name.rsp"){$params+="@$name.rsp"}
    $params+=@(Get-ChildItem "src\$name" -Filter '*.cs' -File |Sort-Object Name|ForEach-Object {"src\$name\$($_.Name)"})
    $params+="/out:$out\HT2.Pro.$name.dll"
   }else{$params+=@('tests\OrderTest.cs',"/out:$out\OrderTest.exe")}
   & $DotNet $csc @params
   if($LASTEXITCODE){throw "Build $name"}
   "OK $name"
 }
 Build-HT2Module Core @()
 Build-HT2Module Main @('Core')
 Build-HT2Module Dim @()
 Build-HT2Module Level @()
 Build-HT2Module Route @()
 Build-HT2Module Single @('Main','Level','Dim','Route')
 if($Output -ne 'build'){
   Build-HT2Module OrderTest @('Core') 'exe'
   & "$out\OrderTest.exe"
   if($LASTEXITCODE){throw 'Sai thứ tự Bóc KL'}
 }
} finally {Pop-Location}

