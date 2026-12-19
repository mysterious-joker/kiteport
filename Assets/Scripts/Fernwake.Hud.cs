using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    readonly Color ink=C(0x173c43), paper=C(0xfff8e6), amber=C(0xffcd63), mint=C(0x91e2c8), sea=C(0x226961);
    readonly Color tint=new(.038f,.156f,.185f,.90f);
    string address="127.0.0.1";
    GUIStyle letters,field;
    float width,height;
    static void Fill(Rect r,Color color,float radius=0)
    {
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }
    void Plate(float x,float y,float w,float h, Color color,float r=18)
    {
        Fill(new Rect(x,y+3,w,h),new Color(.04f,.11f,.12f,.21f),r);
        Fill(new Rect(x,y,w,h),color,r);
    }
    void Text(float x,float y,float w,float h,string value,int size,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft)
    {
        letters.fontSize=size; letters.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        letters.normal.textColor=color; letters.alignment=align;
        GUI.Label(new Rect(x,y,w,h),value,letters);
    }
    void Line(Vector2 a, Vector2 b,float thick,Color col)
    {
        var prev=GUI.matrix;
        var rotation=Quaternion.Euler(0,0,Atan2(b.y-a.y,b.x-a.x)*Rad2Deg);
        GUI.matrix=prev*Matrix4x4.TRS(a,rotation,Vector3.one);
        Fill(new Rect(0,-thick*.5f,(b-a).magnitude,thick),col,thick*.45f);
        GUI.matrix=prev;
    }
    void SunIcon(float x,float y)
    {
        Vector2 p=new(x,y);
        Fill(new Rect(x-8,y-8,16,16),amber,8);
        for(int i=0;i<8;i++)
        {
            Vector2 d=new Vector2(Cos(i*PI/4),Sin(i*PI/4));
            Line(p+d*11,p+d*15,2.3f,amber);
        }
    }
    void BookIcon(float x,float y)
    {
        Fill(new Rect(x,y,21,25),amber,4);
        Fill(new Rect(x+4,y+1,2,23),ink);
        Fill(new Rect(x+9,y+7,8,2),ink);
        Fill(new Rect(x+9,y+12,6,2),ink);
    }
    bool Button(float x,float y,float w,float h,string text,bool primary=false)
    {
        Rect r=new(x,y,w,h);
        var col=primary?sea:C(0xe9e2cd);
        if(r.Contains(Event.current.mousePosition)) col=primary?C(0x328679):C(0xf8cf72);
        Fill(r,col,12);
        Text(x,y,w,h,text,16,primary?paper:ink,true,TextAnchor.MiddleCenter);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Hint(string str,float y,float w,Color accent)
    {
        float x=(width-w)*.5f;
        Plate(x,y,w,43,tint,21);
        Text(x+5,y,w-10,43,str,16,accent,true,TextAnchor.MiddleCenter);
    }

    void OnGUI()
    {
        if(bay==null || !bay.root || !body) return;
        if(letters==null)
        {
            letters=new GUIStyle(GUI.skin.label) { padding=new RectOffset(), clipping=TextClipping.Clip, wordWrap=false };
            var font=Font.CreateDynamicFontFromOSFont(new[]{"Avenir Next","Helvetica Neue","Arial"},18);
            if(font!=null) letters.font=font;
            field=new GUIStyle(GUI.skin.textField){fontSize=17,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(12,12,2,2)};
            foreach(var style in new[]{field.normal,field.focused,field.hover,field.active})
            {
                style.background=null; style.textColor=ink;
            }
        }
        var previous=GUI.matrix;
        float scale=Max(.4f,Min(Screen.width/1200f,Screen.height/690f));
        GUI.matrix=Matrix4x4.Scale(V(scale,scale,1));
        width=Screen.width/scale; height=Screen.height/scale;
        if(page!=Page.Explore) Panel();
        else if(hud || building) HeadsUp();
        GUI.matrix=previous;
    }

    void HeadsUp()
    {
        Plate(26,24,278,66,tint,22);
        SunIcon(58,57);
        string region=sailing?"Fernwake Crossing":BayIsland.District(Here);
        Text(89,31,211,29,region,18,paper,true);
        string session=net.Online ? "   /   "+(net.Remotes.Count+1)+" online" : "   /   Day "+(1+FloorToInt((9.5f+time/50)/24));
        Text(89,57,179,25,$"{(int)Day:00}:{(int)(Day*60)%60:00}"+session,14,mint,true);

        if(sailing) { Hint("Crossing to "+(outbound?"Clocktower Gardens":"Otter Pier"),height-72,352,paper); return; }
        int count=0;
        for(int i=0;i<4;i++)count+=(progress.stamps>>i)&1;
        float bx=width-258;
        Plate(bx,24,168,53,tint,19);
        BookIcon(bx+18,38);
        Text(bx+49,24,112,53,"Journal   "+count+"/4",15,paper,true);
        if(GUI.Button(new Rect(bx,24,168,53),GUIContent.none,GUIStyle.none)) Show(Page.Journal);
        Plate(width-79,24,53,53,tint,19);
        for(int i=-1;i<=1;i++) Fill(new Rect(width-62,49+i*6,19,2),paper,1);
        if(GUI.Button(new Rect(width-79,24,53,53),GUIContent.none,GUIStyle.none)) Show(Page.Menu);
        if(target>=0 && !building)
        {
            Vector3 to=BayIsland.Stations[target]-Here;
            float angle=DeltaAngle(yaw,Atan2(to.x,to.z)*Rad2Deg);
            string way=BayIsland.Names[target]+"   "+RoundToInt(to.magnitude)+" m";
            float span=way.Length*8.3f+54;
            float x=width-26-span;
            Plate(x,88,span,36,tint,17);
            Vector2 c=new Vector2(x+19,106);
            Vector2 dir=new(Sin(angle*Deg2Rad),-Cos(angle*Deg2Rad));
            Vector2 side=new(-dir.y,dir.x);
            Line(c-dir*4-side*6,c+dir*6,3,amber);
            Line(c-dir*4+side*6,c+dir*6,3,amber);
            Text(x+37,88,span-39,36,way,14,paper,true);
        }
        if(building)
        {
            float x=width/2-304;
            Plate(x,height-129,608,103,tint,22);
            for(int i=0;i<types.Length;i++)
            {
                float at=x+12+i*117;
                Rect cell=new(at,height-118,112,38);
                if(i==kind) Fill(cell,amber,13);
                Text(at,height-118,112,38,(i+1)+"  "+types[i],14,i==kind?ink:paper,true,TextAnchor.MiddleCenter);
                if(GUI.Button(cell,GUIContent.none,GUIStyle.none)){kind=i;SetBuild(true);}
            }
            Text(x+5,height-76,598,22,buildHint,15,mint,true,TextAnchor.MiddleCenter);
            Text(x+5,height-55,598,22,"R   Rotate      /      Backspace   Remove      /      B   Finish      /      "+visible.Count+" of 128",13,paper,false,TextAnchor.MiddleCenter);
        }
        else if(messageUntil>Time.unscaledTime) Hint(message,height-76,Max(270,message.Length*8.8f+44),amber);
        else if(distanceToPier<3.8f || distanceToFar<4.1f)
            Hint(distanceToPier<3.8f?"E    Talk to Pip, the ferryman":"E    Ferry to Otter Pier",height-76,302,paper);
        else if(time<20) Hint("WASD  Move    /    Drag  Look    /    Space  Jump    /    Esc  Menu",height-70,605,paper);
        else if(IsPlot(Here)) Hint("B    Build in the meadow",height-70,254,paper);
    }

    void Panel()
    {
        Fill(new Rect(0,0,width,height),new Color(.024f,.095f,.105f,.42f));
        float h=page switch {Page.Journal=>440,Page.Crew=>352,Page.Ferryman=>273,_=>490};
        float x=width*.5f-240,y=(height-h)*.5f;
        Plate(x,y,480,h,paper,28);
        x+=30;y+=24;
        Text(x,y,297,24,"K I T E P O R T     /     F E R N W A K E",12,sea,true);
        if(Button(x+360,y-4,60,32,"Esc")) {Show(Page.Explore);return;}
        y+=36;
        string header=page switch {Page.Journal=>"Field journal",Page.Crew=>"Play together",Page.Ferryman=>"Pip's ferry",_=>"Fernwake Bay"};
        Text(x,y,420,46,header,32,ink,true); y+=58;
        if(page==Page.Journal)
        {
            Text(x,y,420,24,"Walk to each landmark to collect its stamp.",16,ink);
            y+=44;
            for(int i=0;i<4;i++)
            {
                bool done=(progress.stamps&(1<<i))!=0;
                Fill(new Rect(x,y,420,50),C(0xeee9d8),14);
                Fill(new Rect(x+11,y+9,32,32),done?sea:amber,16);
                Text(x+11,y+9,32,32,done?"OK":"0"+(i+1),13,done?paper:ink,true,TextAnchor.MiddleCenter);
                Text(x+56,y,221,50,BayIsland.Names[i],17,ink,true);
                if(Button(x+293,y+6,120,38,i==target?"Tracking":"Track",i==target)) {target=i;Show(Page.Explore);}
                y+=60;
            }
            Text(x,y,420,25,"H   Travel to Hearth Meadow to build",15,sea,true);
        }
        else if(page==Page.Crew)
        {
            Text(x,y,420,26,net.Status,17,sea,true); y+=39;
            if(net.Online || net.Connecting)
            {
                Text(x,y,420,26,"Players connected   "+(net.Remotes.Count+1)+" / 8",16,ink);
                if(Button(x,y+57,420,46,net.Connecting?"Cancel":"Leave session",true)) net.Leave();
            }
            else
            {
                if(Button(x,y,420,43,"Host on local network",true)) net.Host();
                y+=60;
                Fill(new Rect(x,y,294,41),C(0xe3dfc9),10);
                address=GUI.TextField(new Rect(x,y,294,41),address,32,field);
                if(Button(x+306,y,114,41,"Join",true)) net.Join(address);
            }
            Text(x,y+(net.Online||net.Connecting?125:62),420,26,"Trusted LAN only. Everyone can edit the host's plots.",15,ink);
            Text(x,y+(net.Online||net.Connecting?150:87),420,25,"Join with the host's IPv4 address. Port 7777 by default.",14,sea);
        }
        else if(page==Page.Ferryman)
        {
            bool home=distanceToPier<distanceToFar;
            Text(x,y,420,27,home?"The longnecks are out today. Watch for the calf!":"Heading back? I'll bring the ferry around.",16,ink);
            Text(x,y+29,420,27,home?"I can take you across to the clocktower.":"We'll be at Otter Pier in no time.",16,ink);
            if(Button(x,y+80,264,46,"E    Board ferry",true)) Board();
            if(Button(x+275,y+80,145,46,"Stay here")) Show(Page.Explore);
        }
        else
        {
            Text(x,y,420,25,"WASD   Move       Shift   Run       Space   Jump",16,ink,true);
            Text(x,y+31,420,25,"Drag or arrows   Look       Scroll   Zoom",16,ink);
            Text(x,y+62,420,25,"E   Ferry      B   Build      H   Meadow      Tab   Hide HUD",15,ink);
            y+=110;
            if(Button(x,y,420,47,"Back to the bay",true)) Show(Page.Explore);
            y+=57;
            if(Button(x,y,204,45,"J    Field journal")) Show(Page.Journal);
            if(Button(x+216,y,204,45,"M    Multiplayer")) Show(Page.Crew);
            y+=55;
            if(Button(x,y,204,45,"Back to overlook")) { Place(BayIsland.Spawn,0); Show(Page.Explore); }
            if(Button(x+216,y,204,45,muted?"Sound off":"Sound on")) { muted=!muted; sounds.mute=surf.mute=muted; }
            y+=55;
            if(Button(x,y,420,43,"Quit game"))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
