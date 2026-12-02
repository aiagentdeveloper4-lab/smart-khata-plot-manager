$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$Compiler = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$MSBuild = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe'
$Dist = Join-Path $ProjectRoot 'dist'

New-Item -ItemType Directory -Force -Path $Dist | Out-Null
Push-Location $ProjectRoot

& $MSBuild wpf\SmartKhataWpf.csproj /t:Rebuild /p:Configuration=Release /p:PlatformTarget=x64 /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }

& $Compiler /nologo /target:winexe /optimize+ `
    /out:dist\AL_ARAB_Sale_Purchase_Setup.exe `
    /reference:System.dll /reference:System.Core.dll /reference:System.Windows.Forms.dll `
    /reference:Microsoft.CSharp.dll `
    /resource:dist\SmartKhata.exe,SmartKhata.exe `
    installer\Installer.cs
if ($LASTEXITCODE -ne 0) { throw 'Installer build failed.' }

Write-Host "Build complete: $Dist\AL_ARAB_Sale_Purchase_Setup.exe"
Pop-Location
