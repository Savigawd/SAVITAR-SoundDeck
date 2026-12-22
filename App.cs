using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace SavitarSoundDeck {
public class Shortcut {
    public string Action{get;set;} public bool Enabled{get;set;} public int Key{get;set;} public uint Mods{get;set;}
    public Shortcut(){} public Shortcut(string a,Keys k,bool en){Action=a;Key=(int)k;Mods=7;Enabled=en;}
    public string Display {get{var parts=new List<string>();if((Mods&2)!=0)parts.Add("Ctrl");if((Mods&1)!=0)parts.Add("Alt");if((Mods&4)!=0)parts.Add("Shift");if((Mods&8)!=0)parts.Add("Win");parts.Add(Key==(int)Keys.Oemcomma?",":Key==(int)Keys.OemPeriod?".":((Keys)Key).ToString());return string.Join(" + ",parts);}}
}
public class Preferences {
    public bool Global=true,Tray=true,Startup=false,Notify=false,OnlyHotkeys=true,HideFullscreen=true;
    public int Step=5,Seconds=3;public string Corner="Bottom right";
    public List<Shortcut> Shortcuts=new List<Shortcut>();
    public static Preferences Default(){
        var p=new Preferences();string[] names={"Play / Pause","Next track","Previous track","Toggle mute","Volume up","Volume down","Stop","Back 10s","Forward 10s","Show Spotify","Copy track","Show notification"};
        Keys[] keys={Keys.Space,Keys.Right,Keys.Left,Keys.M,Keys.Up,Keys.Down,Keys.S,Keys.Oemcomma,Keys.OemPeriod,Keys.O,Keys.C,Keys.T};
        for(int i=0;i<names.Length;i++)p.Shortcuts.Add(new Shortcut(names[i],keys[i],i<6));return p;
    }
    static string SettingsPath {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SAVITAR","SoundDeck","settings.xml");}}
    public static Preferences Load(){try{using(var f=File.OpenRead(SettingsPath)){var p=(Preferences)new XmlSerializer(typeof(Preferences)).Deserialize(f);var old=p.Shortcuts??new List<Shortcut>();p.Shortcuts=Default().Shortcuts.Select(x=>old.FirstOrDefault(s=>s.Action==x.Action)??x).ToList();p.Step=Math.Max(1,Math.Min(25,p.Step));p.Seconds=Math.Max(1,Math.Min(10,p.Seconds));return p;}}catch{return Default();}}
    public void Save(){Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));using(var f=File.Create(SettingsPath))new XmlSerializer(typeof(Preferences)).Serialize(f,this);}
}
static class UI {
    public static readonly Color Bg=Color.FromArgb(9,14,15), Side=Color.FromArgb(13,23,24), Card=Color.FromArgb(19,30,31), Control=Color.FromArgb(30,48,49), White=Color.FromArgb(235,245,243), Muted=Color.FromArgb(158,183,178), Lime=Color.FromArgb(171,238,58), Cyan=Color.FromArgb(79,225,215), Green=Color.FromArgb(171,238,58), Warning=Color.FromArgb(245,202,110);
    public static Font Font(float s,FontStyle style=FontStyle.Regular){return new Font("Segoe UI",s,style);}
    public static Label L(string t,int s=10,Color? c=null,FontStyle style=FontStyle.Regular){return new Label{Text=t,Font=Font(s,style),ForeColor=c??White,AutoSize=false,TextAlign=ContentAlignment.MiddleLeft,BackColor=Color.Transparent,AutoEllipsis=true};}
    public static Button B(string t,bool primary=false){var b=new Button{Text=t,Font=Font(10,FontStyle.Bold),ForeColor=primary?Bg:White,BackColor=primary?Lime:Control,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,UseVisualStyleBackColor=false};b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(194,255,94):Color.FromArgb(42,65,66);return b;}
    public static Panel P(Color c){return new Panel{BackColor=c};}
    public static CheckBox C(string t,bool v){return new CheckBox{Text=t,Checked=v,ForeColor=White,BackColor=Color.Transparent,Font=Font(11),AutoSize=false};}
    public static void At(Control parent,Control child,int x,int y,int w,int h){child.SetBounds(x,y,w,h);parent.Controls.Add(child);}
}
sealed class CaptureKey:Form {
    public int Key;public uint Mods;Label hint;
    public CaptureKey(string a){Text="Set shortcut";ClientSize=new Size(450,177);BackColor=UI.Bg;StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=MinimizeBox=false;ShowInTaskbar=false;KeyPreview=true;
        UI.At(this,UI.L("Shortcut: "+a,16,UI.White,FontStyle.Bold),18,14,415,35);UI.At(this,UI.L("Press a key combination, F-key or media key.",11,UI.Muted),18,53,415,30);
        hint=UI.L("Waiting for keys...",14,UI.Cyan,FontStyle.Bold);UI.At(this,hint,18,91,270,53);var b=UI.B("Cancel");b.Click+=(s,e)=>{DialogResult=DialogResult.Cancel;Close();};UI.At(this,b,315,115,117,38);KeyDown+=Record;
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
    void Record(object s,KeyEventArgs e){e.Handled=true;e.SuppressKeyPress=true;if(e.KeyCode==Keys.Escape){DialogResult=DialogResult.Cancel;Close();return;}if(e.KeyCode==Keys.ControlKey||e.KeyCode==Keys.ShiftKey||e.KeyCode==Keys.Menu||e.KeyCode==Keys.LWin||e.KeyCode==Keys.RWin)return;
        uint m=0;if(e.Control)m|=2;if(e.Alt)m|=1;if(e.Shift)m|=4;if((GetAsyncKeyState(0x5B)&0x8000)!=0||(GetAsyncKeyState(0x5C)&0x8000)!=0)m|=8;
        if(m==0 && !((e.KeyCode>=Keys.F1 && e.KeyCode<=Keys.F24)||e.KeyCode==Keys.MediaNextTrack||e.KeyCode==Keys.MediaPreviousTrack||e.KeyCode==Keys.MediaPlayPause||e.KeyCode==Keys.MediaStop)){hint.Text="Include a modifier or use an F-key";return;}Key=(int)e.KeyCode;Mods=m;DialogResult=DialogResult.OK;Close();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys data){if((data&Keys.Modifiers)!=0||data==Keys.Escape){Record(this,new KeyEventArgs(data));return true;}return base.ProcessCmdKey(ref msg,data);}
}
sealed class Popup:Form {
    Timer timer;
    public Popup(string action,string title,string artist,int seconds,string corner){FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;BackColor=UI.Card;ClientSize=new Size(365,108);StartPosition=FormStartPosition.Manual;var area=Screen.PrimaryScreen.WorkingArea;Location=new Point(corner.Contains("left")?area.Left+18:area.Right-Width-18,corner.StartsWith("Top")?area.Top+18:area.Bottom-Height-18);
        UI.At(this,UI.P(UI.Lime),0,0,4,108);UI.At(this,Branding.Logo(),13,22,64,64);UI.At(this,UI.L(action.ToUpperInvariant(),9,UI.Cyan,FontStyle.Bold),89,9,263,22);UI.At(this,UI.L(title,13,UI.White,FontStyle.Bold),89,36,263,32);UI.At(this,UI.L(artist,10,UI.Muted),89,69,263,29);timer=new Timer{Interval=1000*seconds};timer.Tick+=(s,e)=>Close();Shown+=(s,e)=>timer.Start();FormClosed+=(s,e)=>timer.Dispose();
    }
    protected override bool ShowWithoutActivation{get{return true;}}
    protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08000000|0x80;return p;}}
}
sealed class MainForm:Form {
    readonly Preferences prefs;readonly SpotifyMedia media=new SpotifyMedia();readonly Dictionary<int,string> registered=new Dictionary<int,string>();readonly Dictionary<string,Label> states=new Dictionary<string,Label>();readonly Dictionary<string,Button> nav=new Dictionary<string,Button>();
    Panel pane,sidebar,body;Label status,title,artist,connection,mixLabel,volText,position;Button play,mute;DeckSlider slider,progress;NotifyIcon tray;Timer poll;Popup popup;
    TrackInfo track=new TrackInfo();MixerState mixer=new MixerState();bool busy,refreshing,updateSlider,exiting;readonly bool preview;
    public MainForm(bool isPreview=false){
        preview=isPreview;prefs=preview?Preferences.Default():Preferences.Load();
        Text="SAVITAR SoundDeck";BackColor=UI.Bg;ForeColor=UI.White;Font=UI.Font(10);ClientSize=new Size(1050,690);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.None;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        sidebar=UI.P(UI.Side);UI.At(this,sidebar,0,0,220,690);body=UI.P(UI.Bg);UI.At(this,body,220,0,830,642);
        UI.At(sidebar,Branding.Logo(),35,18,150,150);
        var brand=UI.L("SAVITAR",19,UI.White,FontStyle.Bold);brand.TextAlign=ContentAlignment.MiddleCenter;UI.At(sidebar,brand,12,170,196,36);
        var deck=UI.L("SOUNDDECK",10,UI.Cyan,FontStyle.Bold);deck.TextAlign=ContentAlignment.MiddleCenter;UI.At(sidebar,deck,12,206,196,24);
        UI.At(sidebar,UI.P(UI.Control),20,246,180,1);
        Nav("Overview",263);Nav("Global hotkeys",314);Nav("Settings",365);Nav("Contact developer",416);
        UI.At(sidebar,UI.L("SPOTIFY CONTROLLER",9,UI.Muted,FontStyle.Bold),20,610,194,23);UI.At(sidebar,UI.L("v1.0.1  •  Local controls",9,UI.Muted),20,639,194,22);
        var footer=UI.P(UI.Side);UI.At(this,footer,220,642,830,48);status=UI.L("Ready",10,UI.Muted);UI.At(footer,status,20,0,790,48);
        Page("Overview");
        if(!preview){tray=new NotifyIcon{Icon=Icon,Text="SAVITAR SoundDeck",Visible=true};var menu=new ContextMenuStrip();menu.Items.Add("Open SoundDeck",null,(s,e)=>Restore());menu.Items.Add("Play / Pause",null,async(s,e)=>await Run("Play / Pause",false));menu.Items.Add("Mute / Unmute",null,async(s,e)=>await Run("Toggle mute",false));menu.Items.Add("-");menu.Items.Add("Exit",null,(s,e)=>{exiting=true;Close();});tray.ContextMenuStrip=menu;tray.DoubleClick+=(s,e)=>Restore();
            poll=new Timer{Interval=1800};poll.Tick+=async(s,e)=>await RefreshData();Shown+=async(s,e)=>{Apply();poll.Start();if(Environment.GetCommandLineArgs().Contains("--tray"))Hide();await RefreshData();};
        }
        FormClosing+=(s,e)=>{if(!preview&&!exiting&&prefs.Tray&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();return;}if(poll!=null)poll.Dispose();Clear();if(tray!=null){tray.Visible=false;tray.Dispose();}if(popup!=null&&!popup.IsDisposed)popup.Close();};
        Resize+=(s,e)=>{if(!preview&&prefs.Tray&&WindowState==FormWindowState.Minimized)Hide();};
    }
    void Nav(string name,int y){var b=UI.B(name);b.TextAlign=ContentAlignment.MiddleLeft;b.Padding=new Padding(12,0,0,0);UI.At(sidebar,b,12,y,196,42);nav[name]=b;b.Click+=(s,e)=>Page(name);}
    void Page(string name){if(pane!=null){body.Controls.Remove(pane);pane.Dispose();}pane=UI.P(UI.Bg);UI.At(body,pane,0,0,830,642);foreach(var p in nav){bool active=p.Key==name;p.Value.BackColor=active?UI.Lime:UI.Side;p.Value.ForeColor=active?UI.Bg:UI.White;p.Value.FlatAppearance.MouseOverBackColor=active?Color.FromArgb(194,255,94):UI.Control;}title=artist=connection=mixLabel=volText=position=null;play=mute=null;slider=progress=null;states.Clear();if(name=="Overview")Overview();else if(name=="Global hotkeys")Hotkeys();else if(name=="Settings")Settings();else Contact();Visual();}
    void Header(string heading,string sub){UI.At(pane,UI.L(heading,24,UI.White,FontStyle.Bold),25,20,780,42);UI.At(pane,UI.L(sub,11,UI.Muted),27,65,780,28);}
    Panel Card(int y,int h){var p=UI.P(UI.Card);UI.At(pane,p,26,y,778,h);return p;}
    Button Action(Control p,string caption,string a,int x,int y,int w,int h,bool primary=false){var b=UI.B(caption,primary);UI.At(p,b,x,y,w,h);b.Click+=async(s,e)=>await Run(a,false);return b;}
    void Overview(){
        Header("Now playing","Control Spotify without leaving your game or current app.");
        var now=Card(111,207);UI.At(now,UI.L("SPOTIFY SESSION",9,UI.Cyan,FontStyle.Bold),20,14,340,23);connection=UI.L("Connecting...",10,UI.Muted,FontStyle.Bold);connection.TextAlign=ContentAlignment.MiddleRight;UI.At(now,connection,442,14,314,23);
        var cover=UI.P(UI.Control);UI.At(now,cover,20,49,109,109);var note=UI.L("♫",36,UI.Lime,FontStyle.Bold);note.TextAlign=ContentAlignment.MiddleCenter;UI.At(cover,note,0,0,109,109);
        title=UI.L("Waiting for Spotify",21,UI.White,FontStyle.Bold);UI.At(now,title,149,48,605,44);artist=UI.L("Open Spotify desktop.",12,UI.Muted);UI.At(now,artist,150,93,600,29);
        progress=new DeckSlider{Enabled=false,TabStop=false,BackColor=UI.Card,AccessibleName="Track progress"};UI.At(now,progress,145,135,610,26);position=UI.L("Track progress unavailable",9,UI.Muted);UI.At(now,position,151,163,600,23);
        var p=Card(331,136);UI.At(p,UI.L("PLAYBACK",9,UI.Cyan,FontStyle.Bold),20,12,730,22);
        Action(p,"Previous","Previous track",20,47,128,49);play=Action(p,"Play / Pause","Play / Pause",158,47,155,49,true);Action(p,"Next","Next track",323,47,125,49);Action(p,"− 10s","Back 10s",458,47,91,49);Action(p,"+ 10s","Forward 10s",559,47,91,49);Action(p,"Stop","Stop",660,47,97,49);
        var a=Card(480,107);UI.At(a,UI.L("SPOTIFY-ONLY VOLUME",9,UI.Cyan,FontStyle.Bold),20,12,375,23);mixLabel=UI.L("Waiting for audio",9,UI.Muted);mixLabel.TextAlign=ContentAlignment.MiddleRight;UI.At(a,mixLabel,398,12,359,23);
        mute=Action(a,"Mute","Toggle mute",20,45,115,42);Action(a,"−","Volume down",146,45,47,42);slider=new DeckSlider{BackColor=UI.Card,AccessibleName="Spotify volume"};UI.At(a,slider,206,50,398,30);slider.MouseUp+=async(s,e)=>await SetVolume();slider.KeyUp+=async(s,e)=>await SetVolume();slider.ValueChanged+=(s,e)=>{if(!updateSlider&&volText!=null)volText.Text=slider.Value+"%";};Action(a,"+","Volume up",615,45,47,42);volText=UI.L("—%",15,UI.White,FontStyle.Bold);volText.TextAlign=ContentAlignment.MiddleRight;UI.At(a,volText,670,45,87,42);
        Action(pane,"Open Spotify","Show Spotify",26,599,175,32);Action(pane,"Copy track","Copy track",212,599,145,32);Action(pane,"Notification","Show notification",368,599,150,32);
    }
    void Hotkeys(){
        Header("Global hotkeys","Choose which actions work from anywhere in Windows.");
        var enabled=UI.C("Enable global hotkeys",prefs.Global);UI.At(pane,enabled,27,103,380,31);enabled.CheckedChanged+=(s,e)=>{prefs.Global=enabled.Checked;Save();Apply();};
        var reset=UI.B("Reset defaults");UI.At(pane,reset,641,103,162,31);reset.Click+=(s,e)=>{prefs.Shortcuts=Preferences.Default().Shortcuts;Save();Apply();Page("Global hotkeys");};
        var list=Card(145,481);UI.At(list,UI.L("ACTION",9,UI.Cyan,FontStyle.Bold),16,7,260,25);UI.At(list,UI.L("SHORTCUT (CLICK TO CHANGE)",9,UI.Cyan,FontStyle.Bold),292,7,280,25);UI.At(list,UI.L("STATUS",9,UI.Cyan,FontStyle.Bold),601,7,150,25);
        for(int i=0;i<prefs.Shortcuts.Count;i++){
            var sc=prefs.Shortcuts[i];int y=36+i*36;var cb=UI.C(sc.Action,sc.Enabled);UI.At(list,cb,16,y,260,32);var b=UI.B(sc.Display);UI.At(list,b,291,y+1,277,29);var l=UI.L("Disabled",9,UI.Muted,FontStyle.Bold);UI.At(list,l,602,y,155,31);states[sc.Action]=l;
            cb.CheckedChanged+=(s,e)=>{sc.Enabled=cb.Checked;Save();Apply();};b.Click+=(s,e)=>Record(sc,b);
        }Labels();
    }
    void Settings(){
        Header("Settings","Make SoundDeck work the way you want.");
        var p=Card(111,224);UI.At(p,UI.L("GENERAL",9,UI.Cyan,FontStyle.Bold),20,12,738,22);
        var start=UI.C("Launch SoundDeck with Windows",prefs.Startup);UI.At(p,start,20,48,725,35);start.CheckedChanged+=(s,e)=>{try{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true)){if(k==null)throw new Exception("Startup registry unavailable.");if(start.Checked)k.SetValue("SavitarSoundDeck","\""+Application.ExecutablePath+"\" --tray");else k.DeleteValue("SavitarSoundDeck",false);}prefs.Startup=start.Checked;Save();}catch(Exception ex){Status("Startup setting failed: "+ex.Message,true);}};
        var tr=UI.C("Minimize and close to the system tray",prefs.Tray);UI.At(p,tr,20,90,725,35);tr.CheckedChanged+=(s,e)=>{prefs.Tray=tr.Checked;Save();};
        UI.At(p,UI.L("Volume change per shortcut",11),20,143,500,35);var step=new NumericUpDown{Minimum=1,Maximum=25,Value=prefs.Step,BackColor=UI.Control,ForeColor=UI.White,Font=UI.Font(12)};UI.At(p,step,620,147,100,32);UI.At(p,UI.L("%",11,UI.Muted),728,143,35,35);step.ValueChanged+=(s,e)=>{prefs.Step=(int)step.Value;Save();};
        var n=Card(349,276);UI.At(n,UI.L("NOTIFICATIONS",9,UI.Cyan,FontStyle.Bold),20,12,738,22);
        var notify=UI.C("Show SoundDeck notifications",prefs.Notify);UI.At(n,notify,20,45,730,34);notify.CheckedChanged+=(s,e)=>{prefs.Notify=notify.Checked;Save();};
        var only=UI.C("Only show on hotkey actions",prefs.OnlyHotkeys);UI.At(n,only,20,84,730,34);only.CheckedChanged+=(s,e)=>{prefs.OnlyHotkeys=only.Checked;Save();};
        var fs=UI.C("Suppress notifications in fullscreen apps",prefs.HideFullscreen);UI.At(n,fs,20,123,730,34);fs.CheckedChanged+=(s,e)=>{prefs.HideFullscreen=fs.Checked;Save();};
        UI.At(n,UI.L("Duration",11),20,170,126,35);var duration=new NumericUpDown{Minimum=1,Maximum=10,Value=prefs.Seconds,BackColor=UI.Control,ForeColor=UI.White,Font=UI.Font(12)};UI.At(n,duration,145,173,73,30);UI.At(n,UI.L("sec",10,UI.Muted),225,170,48,35);duration.ValueChanged+=(s,e)=>{prefs.Seconds=(int)duration.Value;Save();};
        UI.At(n,UI.L("Position",11),310,170,100,35);var corner=UI.B(prefs.Corner+"  ▾");UI.At(n,corner,416,172,340,32);var options=new ContextMenuStrip();foreach(string item in new[]{"Bottom right","Bottom left","Top right","Top left"}){string chosen=item;options.Items.Add(chosen,null,(s,e)=>{prefs.Corner=chosen;corner.Text=chosen+"  ▾";Save();});}corner.Click+=(s,e)=>options.Show(corner,new Point(0,corner.Height));corner.Disposed+=(s,e)=>options.Dispose();
        var b=UI.B("Preview notification");UI.At(n,b,20,225,230,34);b.Click+=(s,e)=>Toast("Preview",true);
    }
    void Contact(){
        Header("Contact developer","Connect with SAVITAR for feedback, support and updates.");
        var p=Card(111,199);
        UI.At(p,Branding.Logo(),20,24,150,150);
        UI.At(p,UI.L("SAVITAR",23,UI.White,FontStyle.Bold),190,32,555,42);
        UI.At(p,UI.L("Developer of SoundDeck",13,UI.Cyan),192,80,553,30);
        UI.At(p,UI.L("Questions, bug reports or feature ideas? Reach me below.",11,UI.Muted),192,122,550,38);
        var contact=Card(324,289);
        ContactRow(contact,"Discord","Direct developer profile",Branding.Discord,22);
        ContactRow(contact,"GitHub","github.com/Savigawd",Branding.Github,108);
        ContactRow(contact,"Instagram","@Savigawd",Branding.Instagram,194);
    }
    void ContactRow(Panel parent,string platform,string description,string url,int y){
        var row=UI.P(UI.Control);UI.At(parent,row,20,y,738,64);
        UI.At(row,UI.L(platform,13,UI.White,FontStyle.Bold),15,3,420,29);
        UI.At(row,UI.L(description,10,UI.Muted),15,32,420,23);
        var b=UI.B("Open "+platform,true);UI.At(row,b,556,11,166,42);
        b.Click+=(s,e)=>{try{Branding.Open(url);Status("Opening "+platform+".");}catch(Exception ex){Status("Unable to open "+platform+": "+ex.Message,true);}};
    }
    void Record(Shortcut sc,Button b){Clear();string warning=null;try{using(var cap=new CaptureKey(sc.Action))if(cap.ShowDialog(this)==DialogResult.OK){var duplicate=prefs.Shortcuts.FirstOrDefault(x=>x!=sc&&x.Key==cap.Key&&x.Mods==cap.Mods);if(duplicate!=null)warning="Shortcut already assigned to "+duplicate.Action;else{sc.Key=cap.Key;sc.Mods=cap.Mods;b.Text=sc.Display;Save();}}}finally{Apply();if(warning!=null)Status(warning,true);}}
    void Clear(){foreach(int id in registered.Keys.ToArray())Native.UnregisterHotKey(Handle,id);registered.Clear();}
    void Apply(){if(preview)return;Clear();int id=1000,errors=0;if(prefs.Global)foreach(var x in prefs.Shortcuts)if(x.Enabled){if(Native.RegisterHotKey(Handle,id,x.Mods|0x4000,(uint)x.Key))registered[id]=x.Action;else errors++;id++;}Labels();Status(errors>0?errors+" shortcut(s) unavailable. Exit Toastify or change the shortcuts.":prefs.Global?registered.Count+" global shortcuts active.":"Global shortcuts disabled.",errors>0);}
    void Labels(){foreach(var x in prefs.Shortcuts){Label l;if(!states.TryGetValue(x.Action,out l))continue;bool active=registered.ContainsValue(x.Action);l.Text=!x.Enabled||!prefs.Global?"Disabled":active?"Registered":"Unavailable";l.ForeColor=active?UI.Green:x.Enabled&&prefs.Global?UI.Warning:UI.Muted;}}
    void Save(){if(preview)return;try{prefs.Save();Status("Settings saved.");}catch(Exception e){Status("Could not save settings: "+e.Message,true);}}
    void Status(string t,bool error=false){status.Text=t;status.ForeColor=error?UI.Warning:UI.Muted;}
    protected override void WndProc(ref Message m){if(m.Msg==0x312){string a;if(registered.TryGetValue(m.WParam.ToInt32(),out a)){var ignore=Run(a,true);}}base.WndProc(ref m);}
    async Task RefreshData(){if(refreshing||busy||IsDisposed)return;refreshing=true;try{track=await media.Query();mixer=await Task.Run(()=>SpotifyMixer.Access());Visual();}catch(Exception e){Status("Refresh: "+e.Message,true);}finally{refreshing=false;}}
    void Visual(){if(title==null||IsDisposed)return;connection.Text=track.Connected?"●  CONNECTED":"○  WAITING";connection.ForeColor=track.Connected?UI.Green:UI.Muted;title.Text=track.Connected?(string.IsNullOrWhiteSpace(track.Title)?"Spotify connected":track.Title):"Waiting for Spotify";artist.Text=string.IsNullOrWhiteSpace(track.Artist)?(track.Connected?track.Detail:"Open Spotify desktop and play a track."):track.Artist;play.Text=track.Playing?"Pause":"Play / Pause";progress.Value=(int)Math.Max(0,Math.Min(100,track.Duration>0?track.Position/track.Duration*100:0));position.Text=track.Duration>0?TimeText(track.Position)+" / "+TimeText(track.Duration):"Track progress unavailable";mixLabel.Text=mixer.Error!=null?"Mixer unavailable":mixer.Sessions>0?"Audio mixer connected":"Waiting for Spotify audio";mute.Text=mixer.Muted?"Unmute":"Mute";updateSlider=true;slider.Enabled=mixer.Sessions>0&&mixer.Error==null;if(!slider.Capture)slider.Value=(int)Math.Round(Math.Max(0,Math.Min(1,mixer.Volume))*100);volText.Text=slider.Enabled?slider.Value+"%":"—%";updateSlider=false;}
    static string TimeText(double seconds){var t=TimeSpan.FromSeconds(Math.Max(0,seconds));return ((int)t.TotalMinutes)+":"+t.Seconds.ToString("00");}
    async Task SetVolume(){if(updateSlider||busy||slider==null||!slider.Enabled)return;int value=slider.Value;busy=true;try{mixer=await Task.Run(()=>SpotifyMixer.Access(absolute:value/100f));Visual();Status(mixer.Error??("Spotify volume: "+value+"%"),mixer.Error!=null);}finally{busy=false;}}
    async Task Run(string action,bool hotkey){if(busy||IsDisposed)return;if(action=="Show Spotify"){try{Native.OpenSpotify();Status("Opening Spotify.");}catch(Exception e){Status(e.Message,true);}return;}if(action=="Show notification"){Toast("Now playing",true);return;}busy=true;try{
        if(action=="Copy track"){if(string.IsNullOrWhiteSpace(track.Title)){Status("No track metadata available.",true);return;}Clipboard.SetText(track.Title+(string.IsNullOrWhiteSpace(track.Artist)?"":" — "+track.Artist));Status("Track copied to clipboard.");return;}
        if(action=="Toggle mute"||action=="Volume up"||action=="Volume down"){int step=prefs.Step;mixer=await Task.Run(()=>SpotifyMixer.Access(delta:action=="Volume up"?step/100f:action=="Volume down"?-step/100f:(float?)null,toggleMute:action=="Toggle mute"));if(mixer.Error!=null){Status("Spotify mixer: "+mixer.Error,true);return;}if(mixer.Sessions==0){Status("No Spotify audio session. Play a track first.",true);return;}Status(action=="Toggle mute"?(mixer.Muted?"Spotify muted.":"Spotify unmuted."):"Spotify volume: "+Math.Round(mixer.Volume*100)+"%");Visual();}
        else {var error=await media.Perform(action);if(error!=null){Status(error,true);return;}Status(action+" sent to Spotify.");await Task.Delay(250);track=await media.Query();Visual();}
        if(prefs.Notify&&(!prefs.OnlyHotkeys||hotkey))Toast(action,false);
    }catch(Exception e){Status(action+": "+e.Message,true);}finally{busy=false;}}
    void Toast(string heading,bool manual){if(!manual&&prefs.HideFullscreen&&Native.FullscreenForeground())return;if(popup!=null&&!popup.IsDisposed)popup.Close();string name=string.IsNullOrEmpty(track.Title)?"Spotify":track.Title;string text=heading=="Toggle mute"?(mixer.Muted?"Muted":"Unmuted"):heading.StartsWith("Volume")?"Spotify volume: "+Math.Round(mixer.Volume*100)+"%":string.IsNullOrEmpty(track.Artist)?"SAVITAR SoundDeck":track.Artist;popup=new Popup(heading,name,text,prefs.Seconds,prefs.Corner);popup.Show();}
    void Restore(){Show();WindowState=FormWindowState.Normal;Activate();}
    public void Preview(string page){Page(page);track=new TrackInfo{Connected=true,Playing=true,Title="Night Drive",Artist="Demo artist",Duration=213,Position=84};mixer=new MixerState{Sessions=1,Volume=.65f};Visual();}
}
static class Program {
    [STAThread]static void Main(string[] args){
        if(args.Length==2&&args[0]=="--diagnostics"){try{var backend=new SpotifyMedia();var t=backend.Query().GetAwaiter().GetResult();var a=SpotifyMixer.Access();bool hotkey=Native.RegisterHotKey(IntPtr.Zero,0x7011,7|0x4000,(uint)Keys.F10);if(hotkey)Native.UnregisterHotKey(IntPtr.Zero,0x7011);var ser=new XmlSerializer(typeof(Preferences));bool xml;using(var ms=new MemoryStream()){ser.Serialize(ms,Preferences.Default());ms.Position=0;xml=((Preferences)ser.Deserialize(ms)).Shortcuts.Count==12;}File.WriteAllText(args[1],"Media connected: "+t.Connected+"\r\nMedia backend: "+t.Detail+"\r\nSpotify mixer sessions: "+a.Sessions+"\r\nMixer error: "+(a.Error??"none")+"\r\nMedia API error: "+(backend.LastError??"none")+"\r\nGlobal hotkey registration: "+hotkey+"\r\nSettings XML round-trip: "+xml+"\r\nDefaults: "+Preferences.Default().Shortcuts.Count);}catch(Exception e){File.WriteAllText(args[1],e.ToString());}return;}
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==2&&args[0]=="--preview"){using(var f=new MainForm(true)){f.Show();Application.DoEvents();foreach(string p in new[]{"Overview","Global hotkeys","Settings","Contact developer"}){f.Preview(p);Application.DoEvents();using(var bmp=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));bmp.Save(Path.Combine(args[1],p+".png"));}}}return;}
        bool created;using(var mutex=new System.Threading.Mutex(true,@"Local\SAVITAR.SoundDeck.1",out created)){if(!created){MessageBox.Show("SoundDeck is already running. Open it from the system tray.","SAVITAR SoundDeck");return;}Application.Run(new MainForm());mutex.ReleaseMutex();}
    }
}
}






