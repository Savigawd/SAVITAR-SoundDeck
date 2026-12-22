$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    $csc = Join-Path $framework 'csc.exe'
    if (-not (Test-Path -LiteralPath $csc)) { throw '.NET Framework 4.x compiler not found.' }
    & $csc /nologo /target:winexe /platform:anycpu /optimize+ /out:SAVITAR-SoundDeck.exe /win32icon:SoundDeck.ico /win32manifest:app.manifest "/r:$framework\System.Runtime.WindowsRuntime.dll" /r:System.Windows.Forms.dll /r:System.Drawing.dll /resource:assets\savitar-logo.png,Savitar.Brand.png Backend.cs App.cs Branding.cs AssemblyInfo.cs
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed ($LASTEXITCODE)." }
    Write-Host 'Built SAVITAR-SoundDeck.exe'
} finally {
    Pop-Location
}

