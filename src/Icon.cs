using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.IO;
class MakeIcon {
    static void Main() {
        using(var f=new BinaryWriter(File.Create("Chinese.ico"))) {
            int[] sizes={16,24,32,48,64,128,256};
            int offset=6+16*sizes.Length;
            f.Write((ushort)0);f.Write((ushort)1);f.Write((ushort)sizes.Length);
            byte[][] bufs=new byte[sizes.Length][];
            for(int k=0;k<sizes.Length;k++){
                int n=sizes[k];
                using(var b=new Bitmap(n,n,PixelFormat.Format32bppArgb))
                using(var g=Graphics.FromImage(b))
                using(var path=new GraphicsPath())
                using(var fill=new LinearGradientBrush(new Rectangle(0,0,n,n),Color.FromArgb(23,74,144),Color.FromArgb(9,141,126),75))
                using(var mem=new MemoryStream()) {
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    float r=n*.45f, d=n-1-r;
                    path.AddArc(0,0,r,r,180,90);path.AddArc(d,0,r,r,270,90);path.AddArc(d,d,r,r,0,90);path.AddArc(0,d,r,r,90,90);path.CloseFigure();
                    g.FillPath(fill,path);
                    using(var p=new Pen(Color.White,Math.Max(1.45f,n*.077f))) {
                        g.DrawRectangle(p,n*.218f,n*.292f,n*.558f,n*.348f);g.DrawLine(p,n*.50f,n*.144f,n*.50f,n*.853f);
                    }
                    b.Save(mem,ImageFormat.Png);bufs[k]=mem.ToArray();
                }
                f.Write((byte)(n%256));f.Write((byte)(n%256));f.Write((ushort)0);f.Write((ushort)1);f.Write((ushort)32);
                f.Write(bufs[k].Length);f.Write(offset);offset+=bufs[k].Length;
            }
            foreach(var bytes in bufs) f.Write(bytes);
        }
    }
}
