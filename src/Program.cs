using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
[assembly:AssemblyTitle("HanLayer · 汉幕 · 本地中文标签")]
[assembly:AssemblyDescription("本机只读中文标签，适用 GitHub Copilot 1.8.0")]
[assembly:AssemblyVersion("1.0.1.0")]

namespace HanLayer {
    internal static class Program {
        const string Key=@"Local\HanLayer.Public.v1";
        internal const string EndName=Key+".English";
        internal const string ShowName=Key+".Chinese";
        static bool Signal(string name) {
            EventWaitHandle e;
            if(!EventWaitHandle.TryOpenExisting(name,out e))return false;
            using(e) return e.Set();
        }
        internal static void OpenFromTray(Process app) {
            try { Launcher.Open(app); }
            catch { MessageBox.Show("请手动打开 Copilot 窗口。","HanLayer"); }
        }
        static string Explain(int code) {
            switch(code) {
                case 4:return "请先启动受支持的 GitHub Copilot 桌面版。";
                case 6:return "未匹配已适配的客户端构建。请继续使用原版，等待汉幕适配更新。";
                case 7:return "检测到多个匹配的客户端进程。请只保留一个实例后再试。";
                default:return "无法核对客户端。请用同一普通用户运行两个程序后再试。";
            }
        }
        internal static void ShowLicense() {
            MessageBox.Show("汉幕 / HanLayer 1.0.1\n© 2026 HanLayer contributors\n\n社区许可 1.0 / Community License 1.0\n"+
                "个人及企业内部自用免费。收费转售或提供付费服务须另行授权。\n"+
                "Free for personal and internal business use. Paid resale and paid hosting require a separate license.\n\n"+
                "许可与署名 / Terms and attribution   LICENSE · NOTICE.md",
                "关于与许可 / About & licenses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        [STAThread] static int Main(string[] args) {
            if(args.Length==1 && args[0]=="--about"){ShowLicense();return 0;}
            bool quiet=args.Length==1 && args[0]=="--attach";
            bool check=args.Length==1 && args[0]=="--check";
            bool off=args.Length==1 && args[0]=="--english";
            if(args.Length!=0 && !quiet && !off && !check)return 2;
            try {
                if(off){Signal(EndName);return 0;}
                int status;
                if(check){using(var found=Target.Find(out status))return status;}
                Target.SetProcessDpiAwarenessContext(new IntPtr(-4));
                bool first;
                using(var gate=new Mutex(true,Key,out first)) {
                    if(!first && quiet)return 0;
                    using(var process=Target.Find(out status)) {
                        if(process==null) {
                            if(!quiet)MessageBox.Show(Explain(status),"汉幕 · 未启用中文",MessageBoxButtons.OK,MessageBoxIcon.Information);
                            return status;
                        }
                        if(!quiet)Launcher.Open(process);
                        if(!first){Signal(ShowName);return 0;}
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);
                        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                        using(var ctx=new Lifetime(process))Application.Run(ctx);
                    }
                    GC.KeepAlive(gate);
                }
                return 0;
            } catch {
                if(!quiet && !check && !off)MessageBox.Show("中文显示已停止。原版可继续使用。","HanLayer",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return 5;
            }
        }
    }

    internal sealed class Snapshot {
        internal View View;
        internal List<Tile> Tiles;
        internal int Serial;
        internal long Started;
    }
    internal sealed class Lifetime:ApplicationContext {
        readonly Process app;
        readonly LabelLayer layer=new LabelLayer();
        readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
        readonly EventWaitHandle end=new EventWaitHandle(false,EventResetMode.AutoReset,Program.EndName);
        readonly EventWaitHandle resume=new EventWaitHandle(false,EventResetMode.AutoReset,Program.ShowName);
        readonly NotifyIcon icon=new NotifyIcon();
        readonly ContextMenuStrip menu=new ContextMenuStrip();
        readonly ToolStripMenuItem toggle=new ToolStripMenuItem();
        readonly Stopwatch now=Stopwatch.StartNew();
        int serial=0;
        long next=0,last=0,locateAt=0;
        volatile bool busy;
        bool paused,disposed;
        IntPtr bound;
        Rectangle frame;
        Snapshot pending;
        internal Lifetime(Process p) {
            app=p;
            toggle.Click+=delegate {SetPaused(!paused);};
            menu.Items.Add("显示 Copilot 窗口",null,delegate {Program.OpenFromTray(app);});
            menu.Items.Add(toggle);
            menu.Items.Add("关于与许可 / About & licenses",null,delegate {Program.ShowLicense();});
            menu.Items.Add("退出并恢复英文",null,delegate {ExitThread();});
            icon.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            icon.ContextMenuStrip=menu;
            icon.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)Program.OpenFromTray(app);};
            SetPaused(false);
            icon.Visible=true;
            timer.Interval=45;
            timer.Tick+=Tick;
            timer.Start();
        }
        void SetPaused(bool state) {
            paused=state;
            toggle.Text=paused?"显示中文":"暂停中文";
            icon.Text=paused?"汉幕已暂停，右键显示中文":"汉幕已开启，右键暂停或退出";
            Forget();
        }
        void Forget() {
            serial++;layer.Clear();bound=IntPtr.Zero;next=0;
            Interlocked.Exchange(ref pending,null);
        }
        void Tick(object sender,EventArgs e) {
            if(end.WaitOne(0)||app.HasExited){ExitThread();return;}
            if(resume.WaitOne(0))SetPaused(false);
            if(paused)return;
            long time=now.ElapsedMilliseconds;
            IntPtr w=bound;
            if(w==IntPtr.Zero) {
                if(time<locateAt)return;
                locateAt=time+450;
                w=Launcher.Locate(app.Id);
            }
            if(!Target.Eligible(w,app.Id)||LabelLayer.Cloaked(w)){
                if(bound!=IntPtr.Zero)Forget();
                return;
            }
            var b=Target.Bounds(w);
            if(w!=bound||b!=frame){
                Forget();bound=w;frame=b;next=time+75;
                if(!Launcher.MainWindow(w,app.Id)){bound=IntPtr.Zero;return;}
            }
            var snap=Interlocked.Exchange(ref pending,null);
            if(snap!=null && snap.Serial==serial) {
                if(app.HasExited || !Target.Eligible(w,app.Id) || time-snap.Started>1250||snap.View==null||snap.View.Bounds!=frame||snap.View.Handle!=bound){
                    layer.Clear();
                } else {
                    layer.Display(w,frame,snap.Tiles);
                    last=time;
                }
            }
            if(layer.Visible){
                if(time-last>1800)layer.Clear();
                else layer.Follow(w);
            }
            if(busy || time<next)return;
            int version=serial;
            int pid=app.Id;
            busy=true;
            next=time+(Target.GetForegroundWindow()==w?300:700);
            ThreadPool.QueueUserWorkItem(delegate {
                var info=new Snapshot{Serial=version,Started=now.ElapsedMilliseconds};
                try {
                    if(!Target.Eligible(w,pid))return;
                    long began=info.Started;
                    var view=Reader.Read(w,pid);
                    if(view==null||view.Modal||now.ElapsedMilliseconds-began>1050)return;
                    var tiles=Layout.Plan(view);
                    if(tiles.Count>95||!Layout.Colors(view,tiles)||now.ElapsedMilliseconds-began>1250)return;
                    info.Tiles=tiles;
                    info.View=view;
                } catch {
                    info.View=null;
                } finally {Interlocked.Exchange(ref pending,info);busy=false;}
            });
        }
        protected override void ExitThreadCore() {
            timer.Stop();
            layer.Clear();
            icon.Visible=false;
            base.ExitThreadCore();
        }
        protected override void Dispose(bool disposing) {
            if(disposing&&!disposed){
                disposed=true;
                timer.Stop();timer.Dispose();layer.Dispose();icon.Visible=false;
                var img=icon.Icon;icon.Dispose();if(img!=null)img.Dispose();menu.Dispose();
                end.Dispose();resume.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
