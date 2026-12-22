using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Diagnostics;

namespace SavitarSoundDeck {
    static class Branding {
        public const string Discord="https://discord.com/users/271775674690174976";
        public const string Github="https://github.com/Savigawd";
        public const string Instagram="https://www.instagram.com/Savigawd/";
        public static PictureBox Logo() {
            Bitmap logo;
            using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Savitar.Brand.png"))
            using(var image=Image.FromStream(stream))logo=new Bitmap(image);
            var p=new PictureBox{Image=logo,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Transparent,AccessibleName="SAVITAR logo"};
            p.Disposed+=(s,e)=>logo.Dispose();return p;
        }
        public static void Open(string url) { Process.Start(new ProcessStartInfo(url){UseShellExecute=true}); }
    }
    // Themed linear slider. A disabled instance is a read-only track meter.
    sealed class DeckSlider:Control {
        int value; public event EventHandler ValueChanged;
        public DeckSlider(){SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint|ControlStyles.Selectable,true);TabStop=true;AccessibleRole=AccessibleRole.Slider;}
        public int Value {get{return value;}set{int v=Math.Max(0,Math.Min(100,value));if(this.value==v)return;this.value=v;Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}}
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            float start=9,end=Math.Max(start+1,Width-9),y=Height/2f,x=start+(end-start)*Value/100f;
            using(var p=new Pen(UI.Control,5)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,start,y,end,y);}
            if(Value>0)using(var p=new Pen(UI.Cyan,5)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,start,y,x,y);}
            if(Enabled){using(var b=new SolidBrush(UI.Lime))g.FillEllipse(b,x-6,y-6,12,12);if(Focused)using(var p=new Pen(UI.Cyan,1))g.DrawEllipse(p,x-9,y-9,18,18);}
        }
        void Position(int x){Value=(int)Math.Round(Math.Max(0,Math.Min(1,(x-9)/(double)Math.Max(1,Width-18)))*100);}
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left&&Enabled){Focus();Capture=true;Position(e.X);}}
        protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(Capture&&Enabled)Position(e.X);}
        protected override void OnMouseUp(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left){Position(e.X);Capture=false;}base.OnMouseUp(e);}
        protected override bool IsInputKey(Keys keyData){var k=keyData&Keys.KeyCode;if(k==Keys.Left||k==Keys.Right||k==Keys.Up||k==Keys.Down||k==Keys.Home||k==Keys.End)return true;return base.IsInputKey(keyData);}
        protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);switch(e.KeyCode){case Keys.Left:case Keys.Down:Value--;break;case Keys.Right:case Keys.Up:Value++;break;case Keys.Home:Value=0;break;case Keys.End:Value=100;break;default:return;}e.Handled=true;}
        protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
        protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
        protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);Invalidate();}
    }
}

