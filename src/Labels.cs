using System;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows.Automation;
using System.Drawing;

namespace HanLayer {
    internal static class Target {
        // Only reviewed desktop builds may be selected. Version strings alone never authorize a target.
        internal sealed class Build {
            internal readonly string Product,Version,Digest;
            internal readonly long Size;
            internal Build(string product,string version,long size,string digest) {
                Product=product;Version=version;Size=size;Digest=digest;
            }
            internal bool Matches(string product,string version,long size,string digest) {
                return Size==size && Product==product && Version==version && Digest==digest;
            }
        }
        static readonly Build[] Supported={
            new Build("GitHub Copilot","1.8.0",675609888L,
                "85CFF8C1C1C391E89ECE2BB72FEE33A2E3E908C0224B868E9D348F48D30FE9C6")
        };
        internal static bool Verified(string path) {
            if (string.IsNullOrEmpty(path) || path.Length<4 || path[1]!=':' || path[2]!='\\' ||
                !string.Equals(Path.GetFileName(path),"github.exe",StringComparison.OrdinalIgnoreCase))
                return false;
            var drive=new DriveInfo(Path.GetPathRoot(path));
            if (drive.DriveType!=DriveType.Fixed || !File.Exists(path) ||
                (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
            using(var f=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(!Array.Exists(Supported,b=>b.Size==f.Length))return false;
                var info=FileVersionInfo.GetVersionInfo(path);
                if(!Array.Exists(Supported,b=>b.Size==f.Length && b.Product==info.ProductName &&
                    b.Version==info.ProductVersion))return false;
                using(var sha=SHA256.Create()){
                    string digest=BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");
                    return Array.Exists(Supported,b=>b.Matches(info.ProductName,info.ProductVersion,f.Length,digest));
                }
            }
        }
        internal static int Result(int candidates,int matches,bool unreadable) {
            if(matches>1)return 7;
            if(unreadable)return 8;
            if(matches==1)return 0;
            return candidates==0?4:6;
        }
        internal static Process Find(out int status) {
            int session;
            using (var self=Process.GetCurrentProcess())session=self.SessionId;
            Process match=null;
            int candidates=0,matches=0;
            bool unreadable=false;
            foreach (Process p in Process.GetProcessesByName("github")) {
                try {
                    if(p.SessionId!=session || p.HasExited)continue;
                    candidates++;
                    if(matches<2 && Verified(p.MainModule.FileName) && !p.HasExited) {
                        matches++;
                        if(match==null)match=p;
                    }
                } catch (Exception) {
                    unreadable=true;
                } finally {
                    if(match!=p)p.Dispose();
                }
            }
            status=Result(candidates,matches,unreadable);
            if(status!=0 && match!=null){match.Dispose();return null;}
            return match;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int L,T,R,B; }
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out RECT r);
        [DllImport("user32.dll")] internal static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr hwnd,out int pid);
        [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr ctx);
        [DllImport("user32.dll")] internal static extern uint GetDpiForWindow(IntPtr hwnd);
        internal static Rectangle Bounds(IntPtr w) {
            RECT r;
            if (!GetWindowRect(w,out r)) return Rectangle.Empty;
            return Rectangle.FromLTRB(r.L,r.T,r.R,r.B);
        }
        internal static bool Eligible(IntPtr w,int pid) {
            int actual;
            return w!=IntPtr.Zero && GetWindowThreadProcessId(w,out actual)!=0 && actual==pid && !IsIconic(w) && IsWindowVisible(w);
        }
    }

    internal sealed class Phrase {
        internal string En,Zh,Style;
    }
    internal class Piece {
        internal Rectangle Box;
        internal Phrase Term;
        internal ControlType Kind;
    }
    internal sealed class View {
        internal Rectangle Bounds;
        internal IntPtr Handle;
        internal float Scale;
        internal bool Settings,Modal;
        internal readonly List<Piece> Pieces=new List<Piece>();
    }
    internal static class Lexicon {
        internal static readonly Dictionary<string,Phrase> Terms=Load();
        internal static Dictionary<string,Phrase> Load() {
            var t=new Dictionary<string,Phrase>(StringComparer.Ordinal);
            string[] styles={"action","body","chip","head","nav","option","section","title","value"};
            using(var file=Assembly.GetExecutingAssembly().GetManifestResourceStream("zh.txt"))
            using(var sr=new StreamReader(file,Encoding.UTF8,true)){
                string s; int n=0;
                while((s=sr.ReadLine())!=null) {
                    n++; if(s.Length==0||s.StartsWith("#")) continue;
                    string[] fields=s.Split('|');
                    if(fields.Length!=3 || Array.IndexOf(styles,fields[0])<0 ||
                       fields[1].Length<1 || fields[1].Length>64 || fields[1].Trim()!=fields[1] ||
                       fields[2].Length<1 || fields[2].Length>24 || fields[2].Trim()!=fields[2] ||
                       t.ContainsKey(fields[1])) throw new InvalidDataException("词条行 "+n);
                    t.Add(fields[1],new Phrase{En=fields[1],Zh=fields[2],Style=fields[0]});
                }
            }
            return t;
        }
    }
    internal static class Reader {
        static readonly ControlType[] Types={ControlType.Text,ControlType.Button,ControlType.MenuItem,ControlType.TabItem,ControlType.ComboBox,ControlType.Window};
        static Condition ConditionForLabels() {
            var a=new List<Condition>();
            foreach(var t in Types) a.Add(new PropertyCondition(AutomationElement.ControlTypeProperty,t));
            return new AndCondition(
                new PropertyCondition(AutomationElement.IsPasswordProperty,false),
                new PropertyCondition(AutomationElement.IsOffscreenProperty,false),
                new OrCondition(a.ToArray()));
        }
        static readonly Condition Match=ConditionForLabels();
        internal static View Read(IntPtr w,int pid) {
            if(!Target.Eligible(w,pid)) return null;
            var start=Target.Bounds(w);
            if(start.Width<260||start.Height<120||start.Width>12288||start.Height>8192) return null;
            var view=new View{Handle=w,Bounds=start,Scale=Math.Max(1f,Target.GetDpiForWindow(w)/96f)};
            var root=AutomationElement.FromHandle(w);
            if(root==null) return null;
            // Restrict the lookup to the Copilot web UI, excluding native OS dialogs.
            var doc=root.FindFirst(TreeScope.Descendants,new AndCondition(
                new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Document),
                new PropertyCondition(AutomationElement.AutomationIdProperty,"RootWebArea")));
            if(doc==null)return null;
            var request=new CacheRequest{TreeScope=TreeScope.Element,TreeFilter=Automation.RawViewCondition,AutomationElementMode=AutomationElementMode.None};
            request.Add(AutomationElement.ControlTypeProperty);
            request.Add(AutomationElement.BoundingRectangleProperty);
            request.Add(AutomationElement.IsOffscreenProperty);
            request.Add(AutomationElement.IsPasswordProperty);
            request.Add(AutomationElement.NameProperty);
            AutomationElementCollection controls;
            using(request.Activate()) controls=doc.FindAll(TreeScope.Descendants,Match);
            if(controls.Count>3500) return null;
            foreach(AutomationElement el in controls) {
                var c=el.Cached;
                if (c.IsPassword || c.IsOffscreen) continue;
                if(c.ControlType==ControlType.Window){
                    if(c.Name=="Settings")view.Settings=true; else view.Modal=true;
                    continue;
                }
                var b=c.BoundingRectangle;
                if(b.IsEmpty||b.Width<3||b.Height<3||b.Width>start.Width||b.Height>start.Height) continue;
                var kind=c.ControlType;
                // Accessible labels are compared in memory. No value or text patterns, and no editable control lookup.
                var name=c.Name;
                if(string.IsNullOrEmpty(name)||name.Length>64) continue;
                Phrase term;
                if(!Lexicon.Terms.TryGetValue(name.Trim(),out term)) continue;
                var box=Rectangle.FromLTRB((int)Math.Floor(b.Left)-start.X,(int)Math.Floor(b.Top)-start.Y,(int)Math.Ceiling(b.Right)-start.X,(int)Math.Ceiling(b.Bottom)-start.Y);
                if (!new Rectangle(0,0,start.Width,start.Height).Contains(box))continue;
                view.Pieces.Add(new Piece{Term=term,Box=box,Kind=kind});
            }
            if(!Target.Eligible(w,pid) || start!=Target.Bounds(w)) return null;
            return view;
        }
    }
}
