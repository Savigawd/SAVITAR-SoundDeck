using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SavitarSoundDeck {
    internal sealed class TrackInfo {
        public bool Connected, Playing, Seekable;
        public string Title = "", Artist = "", Detail = "";
        public double Position, Duration;
    }

    // Windows Global System Media Transport Controls. Resolve WinRT at runtime
    // so the portable executable does not require a Windows SDK or NuGet package.
    internal sealed class SpotifyMedia {
        private object manager; public string LastError {get;private set;}
        private Type managerType, sessionType, propertyType, playbackType, timelineType;
        private readonly MethodInfo asTask = typeof(System.WindowsRuntimeSystemExtensions).GetMethods().First(m => m.Name == "AsTask" && m.IsGenericMethodDefinition && m.GetGenericArguments().Length == 1 && m.GetParameters().Length == 1);
        private static Type Win(string name) { return Type.GetType("Windows.Media.Control." + name + ", Windows, ContentType=WindowsRuntime", true); }
        private static object Read(Type type, object obj, string prop) { return type.GetProperty(prop).GetValue(obj, null); }
        private async Task<object> Await(object op, Type result) {
            var task = (Task)asTask.MakeGenericMethod(result).Invoke(null, new object[] { op });
            await task;
            return task.GetType().GetProperty("Result").GetValue(task, null);
        }
        private async Task<object> FindSession() {
            if (manager == null) {
                managerType = Win("GlobalSystemMediaTransportControlsSessionManager");
                sessionType = Win("GlobalSystemMediaTransportControlsSession");
                propertyType = Win("GlobalSystemMediaTransportControlsSessionMediaProperties");
                playbackType = Win("GlobalSystemMediaTransportControlsSessionPlaybackInfo");
                timelineType = Win("GlobalSystemMediaTransportControlsSessionTimelineProperties");
                manager = await Await(managerType.GetMethod("RequestAsync").Invoke(null, null), managerType);
            }
            var sessions = (IEnumerable)managerType.GetMethod("GetSessions").Invoke(manager, null);
            foreach (var s in sessions) {
                var id = Convert.ToString(Read(sessionType, s, "SourceAppUserModelId"));
                if (id.IndexOf("spotify", StringComparison.OrdinalIgnoreCase) >= 0) return s;
            }
            return null;
        }
        public async Task<TrackInfo> Query() {
            try {
                var s = await FindSession();
                if (s != null) {
                    var result = new TrackInfo { Connected = true, Detail = "Windows media session" };
                    var props = await Await(sessionType.GetMethod("TryGetMediaPropertiesAsync").Invoke(s, null), propertyType);
                    if (props != null) { result.Title = Convert.ToString(Read(propertyType, props, "Title")); result.Artist = Convert.ToString(Read(propertyType, props, "Artist")); }
                    var playback = sessionType.GetMethod("GetPlaybackInfo").Invoke(s, null);
                    if (playback != null) {
                        result.Playing = Convert.ToString(Read(playbackType, playback, "PlaybackStatus")) == "Playing";
                        var controls = Read(playbackType, playback, "Controls");
                        if (controls != null) result.Seekable = (bool)Read(Win("GlobalSystemMediaTransportControlsSessionPlaybackControls"), controls, "IsPlaybackPositionEnabled");
                    }
                    var tl = sessionType.GetMethod("GetTimelineProperties").Invoke(s, null);
                    if (tl != null) {
                        result.Position = ((TimeSpan)Read(timelineType, tl, "Position")).TotalSeconds;
                        result.Duration = ((TimeSpan)Read(timelineType, tl, "EndTime")).TotalSeconds;
                    }
                    return result;
                }
            } catch (Exception e) { LastError = e.GetBaseException().Message; manager = null; }
            var hwnd = Native.SpotifyWindow();
            if (hwnd != IntPtr.Zero) return new TrackInfo { Connected = true, Title = Native.WindowTitle(hwnd), Detail = "Window controls (limited metadata)" };
            return new TrackInfo { Detail = "Open Spotify and play a track to connect." };
        }

        public async Task<string> Perform(string action) {
            object s = null;
            try { s = await FindSession(); } catch (Exception e) { LastError = e.GetBaseException().Message; manager = null; }
            if (s != null) {
                try {
                    string method = null; object[] args = null;
                    switch (action) {
                        case "Play / Pause": method = "TryTogglePlayPauseAsync"; break;
                        case "Next track": method = "TrySkipNextAsync"; break;
                        case "Previous track": method = "TrySkipPreviousAsync"; break;
                        case "Stop": method = "TryStopAsync"; break;
                        case "Back 10s": case "Forward 10s":
                            var tl = sessionType.GetMethod("GetTimelineProperties").Invoke(s, null);
                            var position = (TimeSpan)Read(timelineType, tl, "Position");
                            var end = (TimeSpan)Read(timelineType, tl, "EndTime");
                            long target = Math.Max(0L, position.Ticks + TimeSpan.FromSeconds(action == "Back 10s" ? -10 : 10).Ticks);
                            if (end.Ticks > 0) target = Math.Min(end.Ticks, target);
                            method = "TryChangePlaybackPositionAsync"; args = new object[] { target }; break;
                    }
                    if (method != null) {
                        var result = (bool)await Await(sessionType.GetMethod(method).Invoke(s, args), typeof(bool));
                        if (result) return null;
                        if (action == "Back 10s" || action == "Forward 10s") return "Spotify does not currently support seeking this track.";
                    }
                } catch (Exception e) { LastError = e.GetBaseException().Message; manager = null; }
            }
            // Fallback is explicitly addressed to Spotify's own window, never a global media key.
            int command = action == "Play / Pause" ? 14 : action == "Next track" ? 11 : action == "Previous track" ? 12 : action == "Stop" ? 13 : 0;
            if (command == 0) return "Seeking needs an active Spotify media session.";
            var hwnd = Native.SpotifyWindow();
            if (hwnd == IntPtr.Zero) return "Spotify is not connected. Open the desktop app and play a track.";
            return Native.SendAppCommand(hwnd, command) ? null : "Spotify did not acknowledge this action.";
        }
    }
    internal static class Native {
        internal delegate bool EnumWindow(IntPtr hwnd, IntPtr state);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindow callback, IntPtr state);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd, System.Text.StringBuilder text, int length);
        [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr hwnd, int command);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport("user32.dll", SetLastError=true)] static extern IntPtr SendMessageTimeout(IntPtr hwnd,uint message,IntPtr wparam,IntPtr lparam,uint flags,uint timeout,out IntPtr result);
        [DllImport("user32.dll", SetLastError=true)] internal static extern bool RegisterHotKey(IntPtr hwnd,int id,uint modifiers,uint key);
        [DllImport("user32.dll", SetLastError=true)] internal static extern bool UnregisterHotKey(IntPtr hwnd,int id);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll")] static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
        [StructLayout(LayoutKind.Sequential)] struct Rect { public int L,T,R,B; }
        internal static bool IsSpotify(uint pid) {
            if (pid == 0) return false;
            try { using (var p = Process.GetProcessById((int)pid)) { return string.Equals(p.ProcessName, "Spotify", StringComparison.OrdinalIgnoreCase); } } catch { return false; }
        }
        internal static IntPtr SpotifyWindow() {
            IntPtr best = IntPtr.Zero;
            EnumWindows(delegate(IntPtr h, IntPtr unused) {
                uint pid; GetWindowThreadProcessId(h, out pid);
                if (!IsSpotify(pid)) return true;
                if (!string.IsNullOrWhiteSpace(WindowTitle(h))) { best = h; if (IsWindowVisible(h)) return false; }
                return true;
            }, IntPtr.Zero);
            return best;
        }
        internal static string WindowTitle(IntPtr hwnd) { var s = new System.Text.StringBuilder(512); GetWindowText(hwnd,s,s.Capacity); return s.ToString(); }
        internal static bool SendAppCommand(IntPtr hwnd,int cmd) {
            IntPtr result;
            return SendMessageTimeout(hwnd, 0x319, hwnd, (IntPtr)(cmd << 16), 0x2, 1200, out result) != IntPtr.Zero;
        }
        internal static void OpenSpotify() {
            var h=SpotifyWindow();
            if (h!=IntPtr.Zero) { ShowWindowAsync(h,9); SetForegroundWindow(h); }
            else Process.Start(new ProcessStartInfo("spotify:"){UseShellExecute=true});
        }
        internal static bool FullscreenForeground() {
            var h=GetForegroundWindow(); if(h==IntPtr.Zero || h==GetDesktopWindow() || h==GetShellWindow()) return false;
            Rect r; if(!GetWindowRect(h,out r)) return false;
            var s=Screen.FromHandle(h).Bounds;
            return r.L<=s.Left && r.T<=s.Top && r.R>=s.Right && r.B>=s.Bottom;
        }
    }

    // WASAPI shared-mode volume controls: enumerate active render endpoints and
    // change only sessions whose process is Spotify.exe.
    internal sealed class MixerState { public int Sessions; public float Volume; public bool Muted; public string Error; }
    internal static class SpotifyMixer {
        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class DeviceEnumeratorCom { }
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDeviceEnumerator { [PreserveSig] int EnumAudioEndpoints(int flow,uint mask,out IDeviceCollection devices); [PreserveSig] int GetDefaultAudioEndpoint(int flow,int role,out IDevice device); }
        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDeviceCollection { [PreserveSig] int GetCount(out uint count); [PreserveSig] int Item(uint index,out IDevice device); }
        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IDevice { [PreserveSig] int Activate(ref Guid id,uint ctx,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)]out object obj); }
        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISessionManager2 {
            [PreserveSig] int GetAudioSessionControl(ref Guid id,uint flags,out ISessionControl control);
            [PreserveSig] int GetSimpleAudioVolume(ref Guid id,uint flags,out ISimpleAudioVolume vol);
            [PreserveSig] int GetSessionEnumerator(out ISessionEnumerator enumerator);
        }
        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISessionEnumerator { [PreserveSig] int GetCount(out int count); [PreserveSig] int GetSession(int index,out ISessionControl control); }
        [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISessionControl { [PreserveSig] int GetState(out int state); }
        [ComImport, Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISessionControl2 {
            [PreserveSig] int GetState(out int state);
            [PreserveSig] int GetDisplayName([MarshalAs(UnmanagedType.LPWStr)]out string name);
            [PreserveSig] int SetDisplayName([MarshalAs(UnmanagedType.LPWStr)]string name,ref Guid context);
            [PreserveSig] int GetIconPath([MarshalAs(UnmanagedType.LPWStr)]out string path);
            [PreserveSig] int SetIconPath([MarshalAs(UnmanagedType.LPWStr)]string path,ref Guid context);
            [PreserveSig] int GetGroupingParam(out Guid id);
            [PreserveSig] int SetGroupingParam(ref Guid id,ref Guid context);
            [PreserveSig] int RegisterAudioSessionNotification(IntPtr notify);
            [PreserveSig] int UnregisterAudioSessionNotification(IntPtr notify);
            [PreserveSig] int GetSessionIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string id);
            [PreserveSig] int GetSessionInstanceIdentifier([MarshalAs(UnmanagedType.LPWStr)]out string id);
            [PreserveSig] int GetProcessId(out uint pid);
            [PreserveSig] int IsSystemSoundsSession();
            [PreserveSig] int SetDuckingPreference([MarshalAs(UnmanagedType.Bool)]bool optOut);
        }
        [ComImport, Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface ISimpleAudioVolume {
            [PreserveSig] int SetMasterVolume(float value,ref Guid context);
            [PreserveSig] int GetMasterVolume(out float value);
            [PreserveSig] int SetMute([MarshalAs(UnmanagedType.Bool)]bool mute,ref Guid context);
            [PreserveSig] int GetMute([MarshalAs(UnmanagedType.Bool)]out bool mute);
        }
        static void Check(int result) { if(result<0) Marshal.ThrowExceptionForHR(result); }
        static void Release(object obj) { if(obj!=null && Marshal.IsComObject(obj)) Marshal.ReleaseComObject(obj); }
        internal static MixerState Access(float? absolute=null,float? delta=null,bool toggleMute=false) {
            var result=new MixerState { Muted=true }; var volumes=new List<ISimpleAudioVolume>(); var releases=new List<object>();
            try {
                var en=(IDeviceEnumerator)new DeviceEnumeratorCom(); releases.Add(en);
                IDeviceCollection devices; Check(en.EnumAudioEndpoints(0,1,out devices)); releases.Add(devices);
                uint count; Check(devices.GetCount(out count));
                for(uint i=0;i<count;i++) {
                    IDevice device; if(devices.Item(i,out device)<0) continue; releases.Add(device);
                    object manager; var iid=typeof(ISessionManager2).GUID;
                    if(device.Activate(ref iid,23,IntPtr.Zero,out manager)<0) continue; releases.Add(manager);
                    ISessionEnumerator sessions; if(((ISessionManager2)manager).GetSessionEnumerator(out sessions)<0) continue; releases.Add(sessions);
                    int n; if(sessions.GetCount(out n)<0) continue;
                    for(int j=0;j<n;j++) {
                        ISessionControl control; if(sessions.GetSession(j,out control)<0) continue; releases.Add(control);
                        var c2=control as ISessionControl2; uint pid; int state;
                        if(c2==null || c2.GetProcessId(out pid)<0 || !Native.IsSpotify(pid) || c2.GetState(out state)<0 || state==2) continue;
                        var v=control as ISimpleAudioVolume; if(v==null) continue;
                        float level; bool mute; if(v.GetMasterVolume(out level)<0 || v.GetMute(out mute)<0) continue;
                        volumes.Add(v); result.Volume+=level; result.Muted &= mute;
                    }
                }
                result.Sessions=volumes.Count;
                if(result.Sessions==0) { result.Muted=false; return result; }
                result.Volume/=result.Sessions;
                var context=Guid.Empty;
                if(absolute.HasValue || delta.HasValue) {
                    float target=Math.Max(0,Math.Min(1,absolute ?? (result.Volume+delta.Value)));
                    foreach(var v in volumes) Check(v.SetMasterVolume(target,ref context));
                    result.Volume=target;
                }
                if(toggleMute) { bool target=!result.Muted; foreach(var v in volumes) Check(v.SetMute(target,ref context)); result.Muted=target; }
            } catch(Exception e) { result.Error=e.Message; }
            finally { for(int i=releases.Count-1;i>=0;i--) try { Release(releases[i]); } catch {} }
            return result;
        }
    }
}


