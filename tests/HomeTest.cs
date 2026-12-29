using System;
using System.Drawing;
using System.Windows.Automation;
using System.Drawing.Imaging;
using HanLayer;
class HomeTest {
    static HanLayer.View scene=new HanLayer.View{Scale=1.75f,Bounds=new Rectangle(0,0,2264,1569)};
    static void Add(string en,ControlType k,int x,int y,int w,int h){
        scene.Pieces.Add(new Piece{Term=Lexicon.Terms[en],Kind=k,Box=new Rectangle(x,y,w,h)});
    }
    static void Main(){
        if(Lexicon.Terms.Count!=394 || Lexicon.Terms.ContainsKey("new"))throw new Exception("Dictionary mismatch");
        using(var layer=new LabelLayer()){
            if(!layer.Passive() || layer.Visible)throw new Exception("Window styles");
        }
        int y=94;
        foreach(var t in new[]{"New","Pull requests","Automations","Customize","More"}){
            Add(t,ControlType.Button,26,y,461,57);
            y+=56;
        }
        Add("Projects",ControlType.Text,40,413,391,28);
        Add("Projects",ControlType.Button,40,413,391,28);
        Add("No projects yet",ControlType.Text,40,463,154,31);
        Add("Configure sessions",ControlType.Button,382,535,49,50);
        Add("New session",ControlType.Button,431,535,49,50);
        Add("No sessions yet",ControlType.Text,40,599,156,32);
        Add("Share feedback",ControlType.Button,382,1495,49,49);
        Add("Environment: Computer, This computer",ControlType.Button,716,805,157,50);
        Add("Repository: Chat",ControlType.Button,879,805,109,50);
        Add("Default, model and reasoning, Ctrl + Shift + E",ControlType.Button,1779,805,129,50);
        Add("Mode: Interactive, Ctrl + Shift + M",ControlType.Button,1914,805,120,50);
        // A matching word in the central conversation must not create a tile.
        Add("Projects",ControlType.Text,1100,970,158,31);
        scene.Modal=true;
        if(Layout.Plan(scene).Count!=0)throw new Exception("Modal filter");
        scene.Modal=false;
        var tiles=Layout.Plan(scene);
        foreach(var tile in tiles)if(tile.Area.Contains(1140,982))throw new Exception("Body filter");
        int passed=0;
        using(var canvas=new Bitmap(2264,1569,PixelFormat.Format32bppPArgb)){
            using(var graphics=Graphics.FromImage(canvas)){
                graphics.Clear(Color.Transparent);
                foreach (var tile in tiles)tile.Bg=tile.Text=="新建"?Color.FromArgb(234,236,239):Color.FromArgb(246,248,250);
                Layout.Draw(graphics,tiles);
            }
            foreach(var t in tiles){
                int ink=0,opaque=0;
                for(int i=t.Area.X; i<t.Area.Right;i++)
                for(int j=t.Area.Y; j<t.Area.Bottom;j++){
                    var c=canvas.GetPixel(i,j);
                    if(c.A==255)opaque++;
                    if(c.A==255&&c.R<170)ink++;
                }
                if(ink>14&&opaque==t.Area.Width*t.Area.Height)passed++;
            }
            Console.WriteLine("Home geometry: matched "+tiles.Count+", opaque text tiles "+passed+", icon area alpha "+canvas.GetPixel(57,120).A+", input area alpha "+canvas.GetPixel(830,759).A);
            if(tiles.Count!=13||passed!=13||canvas.GetPixel(57,120).A!=0||canvas.GetPixel(830,759).A!=0) Environment.ExitCode=3;
        }
    }
}
