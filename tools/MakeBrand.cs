using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Collections.Generic;

// Lossless brand artwork: a circular crop from the supplied original, scaled
// with transparent corners. No redrawing, lettering substitution, or recoloring.
class MakeBrand {
    static Bitmap Scale(Image image,int size) {
        var output=new Bitmap(size,size,PixelFormat.Format32bppArgb);
        using(var g=Graphics.FromImage(output)) {
            g.Clear(Color.Transparent);g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.CompositingQuality=CompositingQuality.HighQuality;
            g.DrawImage(image,new Rectangle(0,0,size,size),0,0,image.Width,image.Height,GraphicsUnit.Pixel);
        }
        return output;
    }
    static void Main(string[] args) {
        if(args.Length!=3)throw new ArgumentException("source.png circular.png output.ico");
        using(var original=Image.FromFile(args[0]))
        using(var crop=new Bitmap(1280,1280,PixelFormat.Format32bppArgb)) {
            using(var g=Graphics.FromImage(crop))
            using(var circle=new GraphicsPath()) {
                g.Clear(Color.Transparent);
                circle.AddEllipse(0,0,1279,1279);g.SetClip(circle);using(var bg=new SolidBrush(Color.FromArgb(5,12,12)))g.FillRectangle(bg,0,0,1280,1280);
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.DrawImage(original,new Rectangle(22,30,1254,1254),new Rectangle(0,0,original.Width,original.Height),GraphicsUnit.Pixel);
            }
            using(var logo=Scale(crop,512))logo.Save(args[1],ImageFormat.Png);
            int[] sizes={16,20,24,32,40,48,64,128,256};
            var frames=new List<byte[]>();
            foreach(int size in sizes)using(var b=Scale(crop,size))using(var ms=new MemoryStream()){
                b.Save(ms,ImageFormat.Png);frames.Add(ms.ToArray());
            }
            using(var file=File.Create(args[2]))using(var w=new BinaryWriter(file)){
                w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)sizes.Length);
                int offset=6+16*sizes.Length;
                for(int i=0;i<sizes.Length;i++){
                    w.Write((byte)(sizes[i]==256?0:sizes[i]));w.Write((byte)(sizes[i]==256?0:sizes[i]));
                    w.Write((byte)0);w.Write((byte)0);w.Write((ushort)1);w.Write((ushort)32);
                    w.Write(frames[i].Length);w.Write(offset);offset+=frames[i].Length;
                }
                foreach(var f in frames)w.Write(f);
            }
        }
    }
}

