<p align="center">
  <img src="assets/social-preview.png" alt="SAVITAR SoundDeck">
</p>

# SAVITAR SoundDeck

A lightweight, independent Spotify desktop controller for Windows. Manage playback and Spotify-only volume from configurable global shortcuts without leaving your game or current app.

**Current version:** v1.0.1

## Download

Go to the [Releases page](https://github.com/Savigawd/SAVITAR-SoundDeck/releases) and download the Windows ZIP. Extract it into a permanent folder and run `SAVITAR-SoundDeck.exe`.

> No installer, administrator access, Spotify web API key, or separate Spotify account sign-in is required. Spotify desktop must be installed.

## Features

- Play/pause, next/previous track, stop, and 10-second seek where supported.
- Spotify-only mute and volume through Windows per-app audio sessions.
- Fully configurable global keyboard shortcuts with conflict feedback.
- Now-playing metadata, track progress, and copy current track where available.
- Adjustable notifications with position, duration, and fullscreen suppression.
- System tray controls and optional startup with Windows.
- Original SAVITAR emblem and electric green/cyan visual identity.
- Developer contact links in the app.

## Interface

![SoundDeck overview with illustrative demo track metadata](assets/overview-demo.png)

The overview screenshot shows illustrative demo data, not a live Spotify account.

![SoundDeck contact developer page](assets/contact.png)

## Quick start

1. Exit any other global Spotify hotkey utility, such as Toastify, to avoid shortcut conflicts.
2. Launch Spotify desktop and start a track.
3. Open SoundDeck. Test a playback or volume action.
4. Use **Global hotkeys** to change or disable individual shortcuts.
5. Minimize or close SoundDeck to leave it running in the system tray.

Right-click the tray icon and select **Exit** to quit completely. Existing SoundDeck settings are preserved between v1.0 and v1.0.1.

## Default keyboard shortcuts

| Action | Shortcut |
|---|---|
| Play / Pause | Ctrl + Alt + Shift + Space |
| Next track | Ctrl + Alt + Shift + Right |
| Previous track | Ctrl + Alt + Shift + Left |
| Toggle mute | Ctrl + Alt + Shift + M |
| Volume up | Ctrl + Alt + Shift + Up |
| Volume down | Ctrl + Alt + Shift + Down |

Each can be changed, and other actions can be enabled. Windows-reserved or already-owned shortcuts may be unavailable.

## Requirements and compatibility

- Windows 10 version 1809 or newer, or Windows 11.
- .NET Framework 4.7.2 or later.
- Spotify desktop (not a browser web player).
- An active Spotify audio session for the per-application mixer.

Play/pause and track changes are requested through Windows media sessions, with a direct Spotify-window fallback. Seeking and stop depend on Spotify's exposed capabilities. Fullscreen detection is best effort.

The build environment successfully compiled and rendered all screens and detected a Spotify audio session. It denied access to live Windows media controls, so active playback, volume changes and real gameplay hotkeys still need interactive testing on the user's desktop. See [compatibility and test notes](docs/COMPATIBILITY.md).

## Build from source

See [build instructions](docs/BUILD.md). The application uses C# and built-in Windows/.NET Framework APIs, with no NuGet dependencies or Spotify API credentials. The brand image is embedded in the executable.

## Privacy

SoundDeck stores preferences locally. It does not collect analytics or require external API keys. Developer links are only opened when clicked.

## Developer

**SAVITAR**

- [Discord](https://discord.com/users/271775674690174976)
- [GitHub](https://github.com/Savigawd)
- [Instagram](https://www.instagram.com/Savigawd/)

SoundDeck is an independent project and is not affiliated with Spotify. The SAVITAR logo is project branding.
