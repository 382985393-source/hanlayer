using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Forms;

namespace HanLayer {
    internal sealed class Tile {
        internal string Text;
        internal Rectangle Area;
        internal float Size;
        internal bool Bold, Hint, Center;
        internal Color Bg=Color.White;
    }

    internal static class Layout {
        static int Px(double logical, float scale) { return (int)Math.Round(logical*scale); }
        static bool Near(Rectangle a, Rectangle b, int pad) {
            return Math.Abs(a.Top-b.Top)<=pad && Math.Abs(a.Left-b.Left)<=pad;
        }
        static Rectangle Trim(Rectangle r, int left, int top, int right) {
            return Rectangle.FromLTRB(r.Left+left,r.Top+top,r.Right-right,r.Bottom-top);
        }
        static bool Intersects(Tile candidate, List<Tile> seen) {
            foreach(Tile t in seen) {
                Rectangle q=Rectangle.Intersect(t.Area,candidate.Area);
                if(q.Width>2&&q.Height>3)return true;
            }
            return false;
        }
        static bool FitsText(Rectangle r,string text,float size) {
            return r.Width>=size*0.88*Math.Min(text.Length,2) && r.Height>=size*.90f;
        }

        internal static List<Tile> Plan(View v) {
            var tiles=new List<Tile>();
            if(v==null||v.Modal||v.Pieces.Count>480||v.Scale<1||v.Scale>4) return tiles;
            float s=v.Scale;
            var frame=new Rectangle(Point.Empty,v.Bounds.Size);
            var options=new List<Piece>(v.Pieces);
            bool onboarding=options.Exists(delegate(Piece p){return p.Term.En=="Local folders and repositories"||p.Term.En=="From GitHub";});
            bool hasProjects=options.Exists(delegate(Piece p){return p.Term.En=="Projects"&&p.Kind==ControlType.Text&&p.Box.X<90*s;});
            int sidebarLabels=options.FindAll(delegate(Piece p){return p.Kind==ControlType.Button&&p.Term.Style=="nav"&&p.Box.X<60*s&&p.Box.Width>130*s;}).Count;
            Piece empty=null,configure=null;
            // Prefer the narrow text rectangle over the full-width heading or list item.
            options.Sort(delegate(Piece a,Piece b){
                int order=(a.Kind==ControlType.Text?0:1)-(b.Kind==ControlType.Text?0:1);
                return order!=0 ? order : a.Box.Width.CompareTo(b.Box.Width);
            });
            var headingBounds = new Dictionary<string,List<Rectangle>>();
            foreach(Piece p in options) {
                Rectangle box=p.Box;
                string tag=p.Term.Style, en=p.Term.En;
                if(en=="No sessions yet") empty=p;
                if(en=="Configure sessions") configure=p;
                if (box.Height<9*s || box.Width<8*s || box.Height>160*s || !frame.Contains(box))continue;
                if (v.Settings && box.Left>v.Bounds.Width/2+490*s)continue;
                var t=new Tile{Text=p.Term.Zh,Size=13*s,Area=box,Hint=tag=="body",Bold=tag=="title"||tag=="head"};
                if (p.Kind==ControlType.Text) {
                    if(tag=="value"||tag=="chip")continue;
                    // Keep the conversation and its warnings in the original language.
                    if(!v.Settings && !onboarding && box.Right>296*s)continue;
                    if(!v.Settings && tag=="body" && en!="No projects yet" && en!="No sessions yet")continue;
                    if(!v.Settings&&!onboarding&&(tag=="option"||tag=="action")&&box.Left>290*s)continue;
                    if (!v.Settings && !onboarding && tag=="option" && box.Width>260*s)continue;
                    List<Rectangle> same;
                    if(!headingBounds.TryGetValue(en,out same))headingBounds[en]=same=new List<Rectangle>();
                    if(same.Exists(delegate(Rectangle r){return Near(r,box,Px(3,s));}))continue;
                    same.Add(box);
                    if(box.Height>30*s&&tag!="body"&&tag!="title")continue;
                    if(tag=="body" && box.Height>26*s && box.Width<150*s)continue;
                    if(tag=="title")t.Size=Math.Min(18*s,box.Height*.74f);
                    if(tag=="head" && en=="Projects"&&box.Left<70*s){t.Size=12*s;t.Bold=false;}
                    if(v.Settings&&tag=="nav"&&en=="Sessions"&&box.Left>v.Bounds.Width/2-140*s){t.Size=14*s;t.Bold=true;}
                    if(box.Height<22*s) t.Size=Math.Min(t.Size,box.Height*.79f);
                    if (tag=="head" && box.Width>500*s && en.Length<30 && !v.Settings)continue;
                } else if (p.Kind==ControlType.Button && tag=="nav" && (v.Settings || (box.Left<60*s && sidebarLabels>=2)) && box.Width>125*s && box.Height>=25*s && box.Height<=41*s) {
                    if(en=="Computer Use Preview" && options.Exists(delegate(Piece k){return k.Term.En=="Computer Use"&&k.Kind==ControlType.Text;}))continue;
                    float f=box.Height/32f;
                    int start=Px(32,f);
                    int span=Math.Min(box.Width-start-Px(20,s),Px(Math.Min(166,Math.Max(52,9*en.Length+12)),f));
                    t.Area=new Rectangle(box.Left+start,box.Top+Px(5,f),span,box.Height-2*Px(5,f));
                    t.Size=13*f;
                } else if(tag=="chip" && p.Kind==ControlType.Button && box.Height<=40*s && box.Width>=40*s && box.Width<220*s) {
                    bool bare=en.StartsWith("Mode:");
                    var f=box.Height/28f;
                    t.Area=Trim(box,Px(bare?4:25,f),Px(4,f),Px(4,f));
                    t.Size=12*f;t.Center=true;
                } else if(tag=="value" && v.Settings && (p.Kind==ControlType.ComboBox||p.Kind==ControlType.Button) && box.Width>=75*s && box.Height<48*s) {
                    t.Area=Trim(box,Px(6,s),Px(4,s),Px(26,s));t.Size=12*s;
                } else if(p.Kind==ControlType.Button && tag=="action" && en=="Continue" && onboarding && box.Width>87*s && box.Height>31*s) {
                    t.Area=new Rectangle(box.Left+Px(9,s),box.Top+Px(5,s),Px(63,s),box.Height-Px(10,s));
                    t.Center=true;t.Bold=true;
                } else if(p.Kind==ControlType.Button && (tag=="action"||tag=="option"||tag=="nav"||en=="Manage sessions"||tag=="section") && box.Width>38*s && box.Height>=22*s && box.Height<=40*s && box.Width>=s*(en.Length*5+9) && box.Width<=s*(en.Length*8+30)) {
                    if (en=="New session"||en=="Configure sessions"||en=="Share feedback")continue;
                    t.Area=Trim(box,Px(5,s),Px(4,s),Px(5,s));t.Size=12*s;t.Center=true;
                } else if((p.Kind==ControlType.MenuItem||p.Kind==ControlType.TabItem) && box.Height>=21*s && box.Height<=44*s && box.Width>46*s && box.Width<320*s) {
                    bool tab=p.Kind==ControlType.TabItem;
                    if(!tab && box.Width<105*s)continue;
                    t.Area=Trim(box,Px(tab?6:10,s),Px(4,s),Px(tab?6:32,s));
                    t.Size=12.5f*s;t.Center=tab;
                } else continue;
                if(t.Area.Width<=0||t.Area.Height<=0||!frame.Contains(t.Area)||!FitsText(t.Area,t.Text,t.Size)) continue;
                if(!Intersects(t,tiles))tiles.Add(t);
            }
            // This release exposes the Sessions header as a group, not a static text node.
            if (!v.Settings && hasProjects && empty!=null && configure!=null && sidebarLabels>=3 &&
                empty.Box.Left<60*s && configure.Box.Left>empty.Box.Left+95*s &&
                Math.Abs((empty.Box.Top-configure.Box.Top)/s-36)<5) {
                var t=new Tile{Text="会话",Size=12*s,Bold=true,Area=new Rectangle(empty.Box.Left,configure.Box.Top+Px(5,s),Px(68,s),Px(18,s))};
                if(frame.Contains(t.Area)&&!Intersects(t,tiles))tiles.Add(t);
            }
            return tiles;
        }

        // Sample flat label margins from the verified app window only. Never capture bitmaps.
        [DllImport("user32.dll")] static extern IntPtr GetWindowDC(IntPtr hwnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd,IntPtr dc);
        [DllImport("gdi32.dll")] static extern uint GetPixel(IntPtr dc,int x,int y);
        static Color ColorAt(IntPtr dc,int x,int y) {
            var value=GetPixel(dc,x,y);
            if(value==0xffffffff) return Color.Empty;
            return Color.FromArgb((int)(value&255),(int)((value>>8)&255),(int)((value>>16)&255));
        }
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point pt);
        [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr w,uint kind);
        internal static bool Colors(View v,List<Tile> tiles) {
            if(v.Handle==IntPtr.Zero || !Target.IsWindowVisible(v.Handle) || Target.Bounds(v.Handle)!=v.Bounds)return false;
            // A covered label or a WebView child can have an unreadable pixel.
            // Use the normal palette for just that label; never discard the entire layer.
            IntPtr dc=GetWindowDC(v.Handle);
            try {
                foreach(Tile tile in tiles) {
                    var b=tile.Area;
                    bool sidebar=!v.Settings && b.X<275*v.Scale && b.Right<294*v.Scale && tiles.Exists(delegate(Tile it){return it.Text=="拉取请求" && it.Area.Left<90*v.Scale;});
                    bool chip=!v.Settings && (tile.Text=="本机"||tile.Text=="对话"||tile.Text=="默认"||tile.Text=="交互模式");
                    tile.Bg=(sidebar||chip)?Color.FromArgb(247,248,248):Color.White;
                    if(sidebar && tile.Text=="新建")tile.Bg=Color.FromArgb(235,236,237);
                    int x=Math.Max(0,b.Left-2),y=b.Top+2;
                    if(dc==IntPtr.Zero || GetAncestor(WindowFromPoint(new Point(v.Bounds.X+x,v.Bounds.Y+y)),2)!=v.Handle)continue;
                    var bg=ColorAt(dc,x,y);
                    // The host can report a white backing surface under WebView2.
                    // Keep the app's light-theme panel colors when the host returns white.
                    if(!bg.IsEmpty && (bg.R+bg.G+bg.B)>12 && (bg.R+bg.G+bg.B)<765)tile.Bg=bg;
                }
            } finally {if(dc!=IntPtr.Zero)ReleaseDC(v.Handle,dc);}
            return Target.IsWindowVisible(v.Handle) && !Target.IsIconic(v.Handle) && Target.Bounds(v.Handle)==v.Bounds;
        }
        internal static bool Same(List<Tile> a,List<Tile> b) {
            if(a==null||b==null||a.Count!=b.Count)return false;
            for(int i=0;i<a.Count;i++) {
                if(a[i].Area!=b[i].Area || a[i].Text!=b[i].Text || a[i].Bg!=b[i].Bg || a[i].Bold!=b[i].Bold ||
                   a[i].Center!=b[i].Center || a[i].Hint!=b[i].Hint || a[i].Size!=b[i].Size)return false;
            }
            return true;
        }

        internal static void Draw(Graphics g,List<Tile> tiles) {
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            foreach (var tile in tiles) {
                var box=tile.Area; Color bg=tile.Bg;
                var light=(299*bg.R+587*bg.G+114*bg.B)>153000;
                var fg=light?(tile.Hint?Color.FromArgb(84,94,104):Color.FromArgb(29,35,42)):(tile.Hint?Color.FromArgb(202,212,222):Color.White);
                using(var fmt=(StringFormat)StringFormat.GenericTypographic.Clone())
                using(var back=new SolidBrush(bg))
                using(var pen=new SolidBrush(fg)) {
                    fmt.Alignment=tile.Center?StringAlignment.Center:StringAlignment.Near;
                    fmt.LineAlignment=box.Height>tile.Size*2.2f?StringAlignment.Near:StringAlignment.Center;
                    fmt.Trimming=StringTrimming.None;
                    var style=tile.Bold?FontStyle.Bold:FontStyle.Regular;
                    for(float size=tile.Size;size>=tile.Size*.79f;size-=.5f) {
                        using(var font=new Font("Microsoft YaHei UI",size,style,GraphicsUnit.Pixel)) {
                            int chars,lines;
                            var m=g.MeasureString(tile.Text,font,new SizeF(box.Width,box.Height),fmt,out chars,out lines);
                            if(chars!=tile.Text.Length||m.Width>box.Width+.5f||m.Height>box.Height+1.5f) continue;
                            var state=g.Save();
                            g.SetClip(box);
                            g.FillRectangle(back,box);
                            g.DrawString(tile.Text,font,pen,box,fmt);
                            g.Restore(state);
                            break;
                        }
                    }
                }
            }
        }
    }

    // The layer is a passive popup in the normal desktop band, immediately before the
    // target in Z order. Never raise Copilot, attach input queues, or set TOPMOST.
    internal sealed class LabelLayer:NativeWindow,IDisposable {
        const int Transparent=0x20, Layered=0x80000, ToolWindow=0x80, NoActivate=0x08000000;
        const uint HideOnly=0x0297,ShowPassive=0x253;
        const int HitTest=0x84, MouseActivate=0x21;
        [StructLayout(LayoutKind.Sequential)] struct Blend {public byte op,flags,alpha,format;}
        [StructLayout(LayoutKind.Sequential)] struct Dib {
            public int size,width,height;public ushort planes,bits;
            public int compression,bytes,xppm,yppm,colors,important;
        }
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hwnd,IntPtr insert,int x,int y,int cx,int cy,uint flags);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetStyle(IntPtr hwnd,int index);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd,int direction);
        [DllImport("user32.dll")] static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dst,ref Point origin,ref Size size,IntPtr src,ref Point from,int key,ref Blend fn,int flags);
        [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr other);
        [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,ref Dib dib,uint usage,out IntPtr bits,IntPtr section,uint offset);
        [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr obj);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h,int attr,out int value,int size);
        internal static bool Cloaked(IntPtr h){
            int cloaked;return DwmGetWindowAttribute(h,14,out cloaked,4)==0 && cloaked!=0;
        }
        internal LabelLayer() {
            CreateHandle(new CreateParams{Caption="汉幕",Style=unchecked((int)0x80000000),ExStyle=Transparent|Layered|ToolWindow|NoActivate,Width=1,Height=1});
            if(!Passive())throw new InvalidOperationException();
        }
        internal bool Visible {get{return Target.IsWindowVisible(Handle);}}
        internal bool Passive() {
            int mask=Layered|Transparent|NoActivate|ToolWindow;
            return (GetStyle(Handle,-20)&mask)==mask;
        }
        protected override void WndProc(ref Message msg) {
            if(msg.Msg==HitTest){msg.Result=new IntPtr(-1);return;}
            if(msg.Msg==MouseActivate){msg.Result=new IntPtr(3);return;}
            base.WndProc(ref msg);
        }
        Rectangle frame;
        List<Tile> current;
        bool PaintLayer(Rectangle bounds,List<Tile> tiles) {
            if((long)bounds.Width*bounds.Height>24000000)return false;
            IntPtr dc=CreateCompatibleDC(IntPtr.Zero),data,prev=IntPtr.Zero,handle=IntPtr.Zero;
            if(dc==IntPtr.Zero)return false;
            try {
                var d=new Dib{size=40,width=bounds.Width,height=-bounds.Height,planes=1,bits=32};
                handle=CreateDIBSection(dc,ref d,0,out data,IntPtr.Zero,0);
                if(handle==IntPtr.Zero||data==IntPtr.Zero)return false;
                prev=SelectObject(dc,handle);
                using(var im=new Bitmap(bounds.Width,bounds.Height,4*bounds.Width,System.Drawing.Imaging.PixelFormat.Format32bppPArgb,data))
                using(var g=Graphics.FromImage(im)){
                    g.Clear(Color.Transparent);
                    Layout.Draw(g,tiles);
                }
                var origin=bounds.Location;
                var size=bounds.Size;
                var local=Point.Empty;
                var blend=new Blend{alpha=255,format=1};
                return UpdateLayeredWindow(Handle,IntPtr.Zero,ref origin,ref size,dc,ref local,0,ref blend,2);
            }finally{
                if(prev!=IntPtr.Zero)SelectObject(dc,prev);
                if(handle!=IntPtr.Zero)DeleteObject(handle);
                DeleteDC(dc);
            }
        }
        internal void Follow(IntPtr w) {
            if(current==null)return;
            if(!Target.IsWindowVisible(w)||Target.IsIconic(w)||Target.Bounds(w)!=frame){Clear();return;}
            IntPtr above=GetWindow(w,3);
            if(above==Handle && Visible)return;
            if(above==Handle)above=GetWindow(Handle,3);
            if(above!=IntPtr.Zero && (GetStyle(above,-20)&8)!=0)above=IntPtr.Zero;
            if(!SetWindowPos(Handle,above,0,0,0,0,ShowPassive))Clear();
        }
        internal void Display(IntPtr w,Rectangle bounds,List<Tile> tiles) {
            if(tiles.Count==0||!Target.IsWindowVisible(w)||Target.IsIconic(w)||Target.Bounds(w)!=bounds){Clear();return;}
            if(frame!=bounds||!Layout.Same(current,tiles)){
                if(!PaintLayer(bounds,tiles)){Clear();return;}
                frame=bounds;current=tiles;
            }
            Follow(w);
        }
        internal void Clear() {
            if(Visible)SetWindowPos(Handle,IntPtr.Zero,0,0,0,0,HideOnly);
            current=null;
        }
        public void Dispose(){Clear();DestroyHandle();}
    }
}
