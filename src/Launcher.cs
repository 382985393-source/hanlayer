using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace HanLayer {
    // Foreground requests are made by the interactive helper or a tray command only.
    internal static class Launcher {
        const int GWL_EXSTYLE=-20, GW_OWNER=4;
        const int TOOLWINDOW=0x80, NOACTIVATE=0x08000000;
        internal const int SW_SHOW=5, SW_RESTORE=9;
        delegate bool Callback(IntPtr hwnd,IntPtr data);
        [DllImport("user32.dll")] static extern bool EnumWindows(Callback callback,IntPtr data);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd,int kind);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetStyle(IntPtr hwnd,int index);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd,StringBuilder text,int max);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder text,int max);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr hwnd,int cmd);
        [DllImport("user32.dll")] static extern IntPtr GetLastActivePopup(IntPtr hwnd);
        [DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr hwnd);

        static bool OwnedBy(IntPtr w,int pid){
            int actual;
            return w!=IntPtr.Zero&&Target.GetWindowThreadProcessId(w,out actual)!=0&&actual==pid;
        }
        internal static int Rank(bool named,bool appClass,bool visible,bool minimized,bool foreground,bool auxiliary,bool owned,int width,int height) {
            if(auxiliary||owned||(!named&&!appClass))return 0;
            if(!minimized&&(width<260||height<120))return 0;
            return (named?16:0)+(appClass?8:0)+(visible?4:0)+(foreground?2:0)+1;
        }
        static int Score(IntPtr w,int pid) {
            if(!OwnedBy(w,pid))return 0;
            var style=GetStyle(w,GWL_EXSTYLE);
            var buf=new StringBuilder(512);
            GetClassName(w,buf,buf.Capacity);
            var cls=buf.ToString();
            bool appClass=cls.Equals("Tauri Window",StringComparison.OrdinalIgnoreCase);
            buf.Clear();GetWindowText(w,buf,buf.Capacity);
            bool named=buf.ToString().IndexOf("GitHub Copilot",StringComparison.OrdinalIgnoreCase)>=0;
            var b=Target.Bounds(w);
            return Rank(named,appClass,Target.IsWindowVisible(w),Target.IsIconic(w),
                w==Target.GetForegroundWindow(),(style&(TOOLWINDOW|NOACTIVATE))!=0||cls=="#32770",
                GetWindow(w,GW_OWNER)!=IntPtr.Zero,b.Width,b.Height);
        }
        internal static bool MainWindow(IntPtr w,int pid){return Score(w,pid)>0;}
        internal static IntPtr Locate(int pid) {
            IntPtr best=IntPtr.Zero; int score=0;
            EnumWindows(delegate(IntPtr w,IntPtr unused){
                int n=Score(w,pid);
                if(n>score){score=n;best=w;}
                return true;
            },IntPtr.Zero);
            return best;
        }
        internal enum Intent {Background, Activate, Show, Restore}
        internal static Intent Route(bool manual,bool running,bool found,bool visible,bool iconic){
            if(!manual||!running||!found)return Intent.Background;
            if(iconic)return Intent.Restore;
            return visible?Intent.Activate:Intent.Show;
        }
        internal static void Execute(Intent how,Action<int> show,Action activate){
            if(how==Intent.Background)return;
            if(how==Intent.Show||how==Intent.Restore)show(how==Intent.Restore?SW_RESTORE:SW_SHOW);
            activate();
        }
        internal static void Open(Process app) {
            bool running=app!=null&&!app.HasExited;
            int pid=running?app.Id:0;
            IntPtr w=running?Locate(pid):IntPtr.Zero;
            if(running&&w==IntPtr.Zero){
                Thread.Sleep(80);
                w=Locate(pid);
            }
            var how=Route(true,running,w!=IntPtr.Zero,Target.IsWindowVisible(w),Target.IsIconic(w));
            Execute(how,delegate(int cmd){
                if(app.HasExited||!OwnedBy(w,pid))return;
                ShowWindowAsync(w,cmd);
                for(int i=0;i<18&&!Target.Eligible(w,pid);i++)Thread.Sleep(20);
            },delegate {
                if(app.HasExited||!OwnedBy(w,pid))return;
                IntPtr popup=IsWindowEnabled(w)?IntPtr.Zero:GetLastActivePopup(w);
                IntPtr dest=Target.Eligible(popup,pid)?popup:w;
                if(Target.GetForegroundWindow()!=dest)SetForegroundWindow(dest);
            });
        }
    }
}
