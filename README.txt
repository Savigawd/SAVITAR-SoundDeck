SAVITAR SOUNDDECK 1.0.1
Spotify controller for Windows
==============================

QUICK START
1. Extract this ZIP to a permanent folder, then double-click SAVITAR-SoundDeck.exe.
2. Exit Toastify from its tray menu before using SoundDeck; identical hotkeys
   cannot be registered by both applications.
3. Open the Spotify desktop app and start a track.
4. Use the Overview controls, or open Global hotkeys to assign your shortcuts.
5. Minimize or close the window to keep SoundDeck in your Windows system tray.
   Right-click the tray icon and choose Exit to quit completely.

DEFAULT GLOBAL HOTKEYS
Ctrl + Alt + Shift + Space   Play / Pause
Ctrl + Alt + Shift + Right   Next track
Ctrl + Alt + Shift + Left    Previous track
Ctrl + Alt + Shift + M       Toggle Spotify mute
Ctrl + Alt + Shift + Up      Spotify volume up
Ctrl + Alt + Shift + Down    Spotify volume down

All shortcuts are editable. Click the shortcut and press the replacement
combination. Function and media keys may also be assigned by themselves.
Windows-reserved keys and keys registered by another app may be unavailable.
The Global hotkeys tab shows registration status. More actions are present
but disabled by default: Stop, Back 10s, Forward 10s, Show Spotify, Copy
track, and Show notification.

FEATURES
- Original SAVITAR logo in the app, taskbar/tray icon and notification popup.
- Electric green and cyan theme with custom volume and progress sliders.
- Contact developer page with Discord, GitHub and Instagram links.
- Spotify-specific playback requests, using Windows media sessions and a direct
  Spotify-window fallback. No system-wide media key injection.
- Spotify-only mute and volume control through Windows audio sessions.
  The game, Discord and other applications are not changed.
- Adjustable audio volume step, now-playing information when exposed by
  Spotify, track copy, and manual controls.
- Optional configurable notifications with duration and screen-corner choices.
  Automatic notifications can be suppressed when a fullscreen app is detected.
- Optional startup with Windows. Enable this only after moving the executable
  to its permanent folder. Startup is off by default.
- Local settings only; no Spotify login, web API, analytics or API key required.

REQUIREMENTS AND LIMITS
Windows 10 version 1809 or later / Windows 11, with .NET Framework 4.7.2+
and Spotify desktop installed. Designed for normal Windows desktop Spotify
sessions; web-player/browser tabs are not supported.
The executable is portable and unsigned; review the source or verify the
provided SHA-256 if you prefer. No administrator rights are required.
Spotify must have an audio session for mixer changes to work. Stop and seek
depend on Spotify's current media-session capabilities. Protected or unusual
sessions may have limited functionality. The fallback cannot guarantee current
artist, duration or playback status. Fullscreen detection is best effort.
Settings are kept in:
%LOCALAPPDATA%\SAVITAR\SoundDeck\settings.xml

TESTING
Build completed successfully. All three pages rendered. A temporary test
global hotkey was successfully registered and immediately unregistered.
Preferences passed an XML serialization round trip. A read-only audio
probe found one Spotify audio session with no mixer error.
The build environment denied access to the actual Windows media control API,
so playback, mixer writes and real gameplay hotkey behavior must still be
verified in your own interactive desktop. No live playback or volume was changed.

Optional read-only diagnostics:
In PowerShell, from the extracted folder:
Start-Process -FilePath .\SAVITAR-SoundDeck.exe -ArgumentList '--diagnostics','sounddeck-diagnostics.txt' -Wait
Get-Content .\sounddeck-diagnostics.txt

UNINSTALL
Exit SoundDeck. If startup was enabled, turn it off in Settings first.
Delete the extracted application folder. If you also want to remove your
preferences, delete the SoundDeck settings folder listed above.

DEVELOPER CONTACT
Discord: https://discord.com/users/271775674690174976
GitHub: https://github.com/Savigawd
Instagram: https://www.instagram.com/Savigawd/
