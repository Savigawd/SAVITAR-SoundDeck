# Build

## Prerequisites

Windows 10/11 with the .NET Framework 4.x compiler and Windows Runtime support. No external dependency restore is required.

Run from a PowerShell terminal inside the source folder:

```powershell
.\Build.ps1
```

This creates `SAVITAR-SoundDeck.exe` with the embedded logo, application manifest, and multi-resolution Windows icon.

The original artwork and its circular conversion are inside `assets/`. The conversion source is `tools/MakeBrand.cs`. The social preview generator is `tools/MakeSocialPreview.cs`. The pre-generated assets included in the source ZIP are sufficient for a normal build.

## Read-only diagnostic

```powershell
Start-Process -FilePath .\SAVITAR-SoundDeck.exe -ArgumentList '--diagnostics','sounddeck-diagnostics.txt' -Wait
Get-Content .\sounddeck-diagnostics.txt
```

The diagnostics query Spotify, inspect the audio sessions without changing their volume, perform and release a test hotkey registration, and perform a settings XML round-trip in memory.
