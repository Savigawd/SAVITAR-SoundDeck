using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
class MakeSocialPreview {
    static void Text(Graphics g,string text,int size,FontStyle style,Color color,float x,float y){
        using(var f=new Font("Segoe UI",size,style,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(color))g.DrawString(text,f,b,x,y);
    }
    static void Main(string[] args){
        using(var logo=Image.FromFile(args[0]))
        using(var bitmap=new Bitmap(1280,640,PixelFormat.Format24bppRgb))
        using(var g=Graphics.FromImage(bitmap)){
            var bg=Color.FromArgb(8,14,15);var lime=Color.FromArgb(171,238,58);var cyan=Color.FromArgb(79,225,215);var white=Color.FromArgb(236,245,243);var gray=Color.FromArgb(165,192,185);
            g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            using(var brush=new LinearGradientBrush(new Rectangle(0,0,1280,640),Color.FromArgb(12,27,27),bg,LinearGradientMode.Horizontal))g.FillRectangle(brush,0,0,1280,640);
            using(var brush=new SolidBrush(lime))g.FillRectangle(brush,0,0,640,5);
            using(var brush=new SolidBrush(cyan))g.FillRectangle(brush,640,0,640,5);
            g.DrawImage(logo,new Rectangle(36,61,520,520));
            using(var p=new Pen(Color.FromArgb(39,70,68),1))g.DrawLine(p,585,78,585,562);
            Text(g,"SAVITAR",39,FontStyle.Bold,white,633,95);
            Text(g,"SOUNDDECK",64,FontStyle.Bold,lime,628,139);
            Text(g,"Spotify controls for Windows",30,FontStyle.Regular,white,635,233);
            using(var brush=new SolidBrush(cyan))g.FillRectangle(brush,637,303,94,4);
            string[] features={"Global hotkeys","Playback controls","Spotify-only volume"};
            for(int i=0;i<features.Length;i++){
                using(var b=new SolidBrush(i==1?cyan:lime))g.FillEllipse(b,639,348+i*58,11,11);
                Text(g,features[i],26,FontStyle.Regular,gray,665,335+i*58);
            }
            Text(g,"Local controls  •  No API key required",20,FontStyle.Regular,cyan,635,548);
            bitmap.Save(args[1],ImageFormat.Png);
        }
    }
}
