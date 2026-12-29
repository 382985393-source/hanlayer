using System;
using System.Collections.Generic;
using HanLayer;
class LauncherCheck {
    static void Case(bool manual,bool running,bool window,bool visible,bool minimized,string expect){
        var commands=new List<string>();
        Launcher.Execute(Launcher.Route(manual,running,window,visible,minimized),cmd=>commands.Add("show"+cmd),()=>commands.Add("front"));
        if(string.Join(",",commands.ToArray())!=expect)throw new Exception("route");
    }
    static int Main() {
        try {
            Case(false,false,false,false,false,"");
            Case(false,true,true,true,true,"");
            Case(true,false,false,false,false,"");
            Case(true,true,false,false,false,"");
            Case(true,true,true,false,false,"show5,front");
            Case(true,true,true,true,true,"show9,front");
            Case(true,true,true,false,true,"show9,front");
            Case(true,true,true,true,false,"front");
            if(Launcher.Rank(true,true,true,false,false,true,false,490,300)!=0 ||
               Launcher.Rank(true,true,true,false,false,false,true,490,300)!=0 ||
               Launcher.Rank(true,true,true,false,false,false,false,140,31)!=0 ||
               Launcher.Rank(true,true,true,true,false,false,false,160,28)==0)throw new Exception("main window filter");
            Console.WriteLine("PASS 8 routing tests and 4 window filters, mock actions only");
            if(Target.Verified(null) || Target.Verified("github.exe") ||
               Target.Verified(@"\\invalid.example\share\github.exe") ||
               Target.Verified(typeof(LauncherCheck).Assembly.Location))return 3;
            Console.WriteLine("PASS 4 rejected paths");
            if(Target.Result(0,0,false)!=4 || Target.Result(1,0,false)!=6 ||
               Target.Result(1,1,false)!=0 || Target.Result(2,2,false)!=7 ||
               Target.Result(2,1,true)!=8 || Target.Result(0,0,true)!=8)return 4;
            var b=new Target.Build("Example","2.0",4096,"DEMO");
            if(!b.Matches("Example","2.0",4096,"DEMO")||b.Matches("Other","2.0",4096,"DEMO")||
               b.Matches("Example","2.1",4096,"DEMO")||b.Matches("Example","2.0",2048,"DEMO")||
               b.Matches("Example","2.0",4096,"OTHER"))return 5;
            Console.WriteLine("PASS 6 selection outcomes and 5 build comparisons");
            return 0;
        }catch(Exception ex){Console.WriteLine(ex.Message);return 8;}
    }
}
