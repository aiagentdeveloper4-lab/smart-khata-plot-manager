$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$framework = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
Push-Location $project
try {
    & "$framework\csc.exe" /nologo /out:dist\InputRegression.exe /reference:dist\SmartKhata.exe `
        "/reference:$framework\WPF\PresentationFramework.dll" `
        "/reference:$framework\WPF\PresentationCore.dll" `
        "/reference:$framework\WPF\WindowsBase.dll" /reference:System.Xaml.dll tests\InputRegression.cs
    if ($LASTEXITCODE -ne 0) { throw 'Input regression compilation failed' }
    & .\dist\InputRegression.exe
    if ($LASTEXITCODE -ne 0) { throw 'Input regression failed' }
} finally { Pop-Location }
