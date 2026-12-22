# Compatibility and testing

- Windows 10 1809+ / Windows 11, .NET Framework 4.7.2+.
- Spotify Windows desktop application; no browser tab controls.
- Spotify audio mixer controls require a non-expired Spotify audio session in Windows shared-mode audio.
- Playback uses Windows media sessions with a targeted Spotify-window fallback. No global media-key injection.
- Some actions such as stop and seek may be rejected by Spotify or unavailable in the fallback.
- Game or elevated-window hotkey behavior can vary. If shortcuts show Unavailable, free the binding or choose another one.
- Fullscreen popup suppression is best effort.

## Validation of v1.0.1

- App compiled successfully; executable file version 1.0.1.0.
- All four screens rendered and inspected, with demo track metadata only.
- A temporary global hotkey was registered and immediately released.
- Preferences XML serialization/deserialization passed.
- Read-only Windows audio mixer found one Spotify session, without mixer error.
- The restricted development environment denied access to the live Windows media-session API. No real playback, volume change or gameplay hotkey action was attempted.

For interactive validation: close other Spotify hotkey utilities, open Spotify desktop, play a track, try Next/Previous and Pause, then verify Mute/Volume affect only Spotify. Test a changed hotkey, tray behavior, and notification preview.
