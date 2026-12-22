using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    readonly Color ink=C(0x173c43), paper=C(0xfff8e6), amber=C(0xffcd63), mint=C(0x91e2c8), sea=C(0x226961);
    readonly Color tint=new(.038f,.156f,.185f,.90f);
    GUIStyle letters;
    Font western;
    readonly GUIContent measure=new();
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
        if(testRun && !Words.Chinese)Words.Zh(value);
        value=Words.T(value);
        if(string.IsNullOrEmpty(value))return;
        letters.font=Words.Chinese || value.Contains("中文") ? Words.Face:western;
        letters.fontSize=size; letters.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        letters.normal.textColor=color; letters.alignment=align;
        measure.text=value;
        bool wrap=letters.wordWrap;
        if(h>=2.5f*size)letters.wordWrap=true;
        while(letters.fontSize>11 && (letters.wordWrap?letters.CalcHeight(measure,w)>h+1:letters.CalcSize(measure).x>w-2))
            letters.fontSize--;
        GUI.Label(new Rect(x,y,w,h),measure,letters);
        letters.wordWrap=wrap;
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
    bool Button(float x,float y,float w,float h,string text,bool primary=false)
    {
        Rect r=new(x,y,w,h);
        var col=primary?sea:C(0xd7ccb4);
        if(r.Contains(Event.current.mousePosition)) col=primary?C(0x328679):C(0xf8cf72);
        Fill(r,primary?col.linear:col,12);
        Text(x,y,w,h,text,16,primary?paper:ink,true,TextAnchor.MiddleCenter);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void Hint(string str,float y,float w,Color accent)
    {
        w=Min(width-40,w);
        float x=(width-w)*.5f;
        Plate(x,y,w,43,tint,21);
        Text(x+5,y,w-10,43,str,16,accent,true,TextAnchor.MiddleCenter);
    }

    void OnGUI()
    {
        if(bay==null || !bay.root || !body || (testRun && castCloseup)) return;
        if(letters==null)
        {
            letters=new GUIStyle(GUI.skin.label) { padding=new RectOffset(), clipping=TextClipping.Clip, wordWrap=false };
            var font=Font.CreateDynamicFontFromOSFont(new[]{"Avenir Next","Helvetica Neue","Arial"},18);
            western=font;
        }
        var previous=GUI.matrix;
        float scale=Max(.4f,Min(Screen.width/1200f,Screen.height/690f));
        GUI.matrix=Matrix4x4.Scale(V(scale,scale,1));
        width=Screen.width/scale; height=Screen.height/scale;
        if(welcome)TitleCard();
        else if(film!=0)FilmCaption();
        else if(page==Page.Garage) GarageHud();
        else if(page==Page.FieldLog) LogHud();
        else if(page==Page.Taking) PickupHud();
        else if(page==Page.Recovery || page==Page.Repose) RecoveryHud();
        else if(page==Page.Developer) DeveloperPanel();
        else if(page==Page.Help || page==Page.Reset || page==Page.LastChance) SettingsExtra();
        else if(page==Page.Codex)FieldNotes();
        else if(page==Page.Coda)CodaCaption();
        else if(page==Page.Book)StoneBook();
        else if(page==Page.Inquiry)InquiryCard();
        else if(page==Page.Talk)Talking();
        else if(page!=Page.Explore) Panel();
        else if(hud || building)
        {
            HeadsUp();
            if(developerMode){
                Plate(24,height-49,196,31,basalt,12);
                Text(24,height-49,196,31,Words.Pair("DEV   /   Saving off","开发者模式   /   不存档"),15,gilt,true,TextAnchor.MiddleCenter);
            }
        }
        if(!welcome && (film!=0 || page==Page.Talk || page==Page.Book || page==Page.Codex || page==Page.Inquiry || page==Page.Coda))
            SwitchLabel();
        GUI.matrix=previous;
    }

    void HeadsUp()
    {
        string region=Inside?BayIsland.Shops[room]:sailing?"Fernwake Crossing":BayIsland.District(Here);
        Plate(24,22,260,66,tint,21);
        SunIcon(56,55);
        Text(84,29,197,28,region,18,paper,true);
        Text(84,55,195,23,$"{(int)Day:00}:{FloorToInt(Day*60)%60:00}    /    Day {DayNumber}",14,mint,true);
        Wayfinder();
        TradeCompass();
        BookHud();
        VitalHud();
        GarageRibbon();
        if(Lionwind.Near(Here))KeepHud();
        if(sailing) {Hint("Crossing to "+(outbound?"Harbour market":"Otter Pier"),height-75,314,paper);return;}
        float rx=width-267;
        Plate(rx,22,243,49,tint,18);
        Text(rx+15,22,81,49,"M  Map",15,paper,true);
        if(GUI.Button(new Rect(rx,22,80,49),GUIContent.none,GUIStyle.none))
        {
            Show(Page.Map);
        }
        Text(rx+94,22,72,49,"I  Bag",15,paper,true);
        if(GUI.Button(new Rect(rx+80,22,71,49),GUIContent.none,GUIStyle.none)){shopNote="";Show(Page.Bag);}
        Text(rx+164,22,86,49,"Menu",15,paper,true);
        if(GUI.Button(new Rect(rx+151,22,92,49),GUIContent.none,GUIStyle.none)) Show(Page.Menu);
        if(Energized)Text(rx+124,78,118,32,"Energized",15,amber,true);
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
        else
        {
            string hint=Prompt();
            if(messageUntil>Time.unscaledTime) hint=message;
            if(hint=="" && time<14) hint="WASD   Move     /     Two fingers   Look     /     E   Interact     /     M   World atlas";
            if(hint!="") Hint(hint,height-72,Max(236,hint.Length*10.2f+42),paper);
        }
    }

    Texture2D chart;
    void Atlas(float x,float y)
    {
        const int n=290;
        if(chart==null)
        {
            chart=new Texture2D(n,n,TextureFormat.RGBA32,false);
            var colors=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++)
            {
                float px=i-n*.5f,pz=j-n*.5f,h=BayIsland.Height(px,pz);
                var c=h<0 ? Color.Lerp(C(0x9bd7ba),C(0x408f91),Clamp01(-h*.24f)):
                    h<1.4f ? C(0xf5d696):Color.Lerp(C(pz< -65?0xe2aaa3:px>60?0xeaad67:0xb7c769),C(0x3e8157),Clamp01(h*.066f));
                if(px>19 && px<42 && pz>0 && pz<37) c=C(0xdd9b6a);
                colors[j*n+i]=c;
            }
            chart.SetPixels32(colors);
            chart.Apply(false,true);
        }
        GUI.DrawTexture(new Rect(x,y,421,421),chart);
        Vector2 Point(Vector3 at)=>new(x+210.5f+at.x*421/n,y+210.5f-at.z*421/n);
        for(int i=0;i<BayIsland.Stops.Length;i++)
        {
            Vector2 p=Point(BayIsland.Stops[i]);
            var r=new Rect(p.x-11,p.y-11,22,22);
            float yy=y+42*i;
            var row=new Rect(x+439,yy,235,37);
            bool over=row.Contains(Event.current.mousePosition)||r.Contains(Event.current.mousePosition);
            Fill(row,over?amber:C(0xe8dfc9),10);
            Fill(r,over?amber:paper,11);
            Text(r.x,r.y,22,22,(i+1).ToString(),12,ink,true,TextAnchor.MiddleCenter);
            Text(row.x+10,yy,28,37,(i+1).ToString("00"),13,sea,true);
            Text(row.x+42,yy,188,37,BayIsland.Places[i],16,ink,true);
            if(GUI.Button(row,GUIContent.none,GUIStyle.none)||GUI.Button(r,GUIContent.none,GUIStyle.none)){Travel(i);return;}
        }
        Vector2 pos=Point(Here);
        Fill(new Rect(pos.x-5,pos.y-5,10,10),C(0xdc4925),5);
        Line(pos,pos+new Vector2(Sin(yaw*Deg2Rad),-Cos(yaw*Deg2Rad))*14,3,C(0xdc4925));
    }

    void Panel()
    {
        Fill(new Rect(0,0,width,height),new Color(.024f,.095f,.105f,.42f));
        float h=page switch {Page.Map=>558,Page.Bag=>544,Page.Shop=>324,Page.Ferryman=>264,_=>534};
        float w=page==Page.Map?734:526;
        float x=(width-w)*.5f,y=(height-h)*.5f;
        Plate(x,y,w,h,paper,26);
        x+=30;y+=22;
        Text(x,y,page==Page.Menu?248:308,24,page==Page.Menu?
            Words.Pair("Neral   /   "+Application.version,"尼拉尔   /   "+Application.version):"Neral      /      M E R I D I A N",12,sea,true);
        if(page==Page.Menu && Button(x+255,y-3,137,32,Words.Pick("F2   简体中文","F2   English"),true))Words.Set(!Words.Chinese);
        if(Button(x+w-124,y-3,64,32,"Esc")){Show(Page.Explore);return;}
        y+=33;
        string title=page switch {Page.Map=>townChart?"Aurelia":localChart?"Fernwake Bay":"World atlas",Page.Bag=>"Backpack",Page.Ferryman=>"Pip’s ferry",Page.Shop=>BayIsland.Shops[room],_=>Words.Pair("Settings","设置")};
        Text(x,y,w-63,44,title,30,ink,true);
        if(page==Page.Menu && Button(x+228,y+3,238,39,developerMode?
            Words.Pair("D   Developer mode   ·   ON","D   开发者模式   ·   已开启"):
            Words.Pair("D   Developer mode","D   开发者模式"),developerMode)){Show(Page.Developer);return;}
        if(page==Page.Bag || page==Page.Shop)
            Text(x+332,y,134,44,progress.coins+" coins",17,sea,true,TextAnchor.MiddleRight);
        y+=54;
        if(page==Page.Map)
        {
            if(Button(x+541,y-54,132,32,localChart?"World atlas":"Fernwake Bay")){localChart=!localChart;townChart=false;}
            if(Button(x+411,y-54,121,32,townChart?"World atlas":"Aurelia")){townChart=!townChart;localChart=false;}
            if(!townChart && !localChart && Button(x+245,y-54,156,32,marking?"Mode   /   Pin":"Mode   /   Travel",true))marking=!marking;
            if(!localChart && pin>=0 && Button(x+419,y-86,112,29,"Clear pin"))pin=-1;
            Text(x,y-11,661,23,townChart?Words.Pair("Choose a landmark to walk there. Your position is shown in orange.","点选地标，步行前往。橙色圆点是你的位置。"):localChart?"Choose a local stop to travel.":marking?"Choose a destination to follow its bearing. Orange shows your position.":"Choose a destination to visit, or switch to Pin to navigate there yourself.",15,ink);
            if(townChart)TownMap(x,y+16);else if(localChart) Atlas(x,y+16);else WorldMap(x,y+16);
        }
        else if(page==Page.Ferryman)
        {
            Text(x,y,460,26,distanceToPier<distanceToFar?"Look out for the calf on our way to the market.":"I can take you back to Otter Pier.",17,ink);
            if(Button(x,y+65,282,48,"E    Board ferry",true)) Board();
            if(Button(x+294,y+65,172,48,"Stay here")) Show(Page.Explore);
        }
        else if(page==Page.Bag)
        {
            Text(x,y,467,25,progress.fruit+" mandarins     /     Sell to a shopkeeper for 40 coins each",15,ink);
            for(int i=0;i<5;i++)
            {
                y+=50;
                Text(x,y,306,39,goods[i]+"    × "+Count(i),17,ink,true);
                if(Count(i)>0 && Button(x+313,y,153,39,i switch {0=>"Eat",2=>"Read",3=>"Drink",_=>"Place at home"},true)) UseItem(i);
            }
            Snacks(x,y+52);
            Text(x,y+110,470,26,shopNote,15,sea,true);
        }
        else if(page==Page.Shop)
        {
            if(room<5)
            {
                Text(x,y,460,25,hosts[room]+"    /    "+Hours(room),16,sea,true);
                Text(x,y+32,460,27,descriptions[room],16,ink);
                if(Button(x,y+80,274,48,goods[room]+"    ·    "+price[room]+" coins",true)) Trade(true);
                if(Button(x+285,y+80,180,48,"Sell fruit  ("+progress.fruit+")")) Trade(false);
            }
            else if(room==7)
            {
                Text(x,y,465,28,"A giant of the floodplains",19,sea,true);
                Text(x,y+38,465,28,"Its long tail balanced the weight of its neck.",16,ink);
                Text(x,y+67,465,28,"From the ferry, watch how the calf turns with its parent.",16,ink);
                if(Button(x,y+118,465,42,"Step back",true)) Show(Page.Explore);
            }
            else
            {
                Text(x,y,456,28,room==8?"A hot soak and a night under the cedars.":"Sleep until 08:30, or put something in the room.",16,ink);
                if(Button(x,y+65,277,46,room==8?"Stay overnight    ·    200 coins":"Sleep until morning",true))
                {
                    if(room==8 && progress.coins<200) shopNote="You need 200 coins.";
                    else {if(room==8) progress.coins-=200; Rest();}
                }
                if(room!=8 && Button(x+289,y+65,177,46,"Open bag")) Show(Page.Bag);
            }
            Text(x,y+150,466,32,shopNote,15,sea,true);
        }
        else
        {
            Text(x,y,470,26,"WASD   Move     Shift   Run     Space   Jump     E   Interact",15,ink,true);
            Text(x,y+29,477,25,"Swipe or drag to look. Pinch to zoom. R to recenter.",15,ink);
            Text(x,y+57,470,25,CanEcho?"L   Journal    J   Book    G   Echo    T   Fly    1–3   Cars    K   View    V   Sail":Words.Pair("L   Journal      M   Map      1–3   Cars      K   View      V   Sail","L   手记      M   地图      1–3   车位      K   视角      V   航行"),15,ink);
            y+=95;
            Text(x,y,191,26,$"Look speed   {sensitivity:0.00}×",16,ink,true);
            sensitivity=GUI.HorizontalSlider(new Rect(x+198,y+7,254,22),sensitivity,.3f,2.2f);
            y+=36;
            if(Button(x,y,226,39,reverseX?"Swipe right → look left":"Swipe right → look right")) reverseX=!reverseX;
            if(Button(x+236,y,230,39,reverseY?"Swipe up → look down":"Swipe up → look up")) reverseY=!reverseY;
            y+=50;
            if(Button(x,y,125,34,muted?"Sound off":"Sound on")) SetMuted(!muted);
            Text(x+145,y+4,88,26,"Music",16,ink,true);
            SetMusicVolume(GUI.HorizontalSlider(new Rect(x+215,y+11,237,22),musicVolume,0,1));
            y+=53;
            if(Button(x,y,224,41,Words.Pair("Return home","回家"))) GoHome();
            if(ride!=null && !Afloat)
            {
                if(Button(x+235,y,231,41,"U    Unstick car")){Show(Page.Explore);RecoverCar();}
            }
            else if(Button(x+235,y,231,41,"Wait until morning"))Rest();
            y+=53;
            if(Button(x,y,219,44,Words.Pair("Controls & Help","操作与帮助")))Show(Page.Help);
            if(developerMode){
                if(Button(x+229,y,237,44,Words.Pair("Leave developer mode","退出开发者模式")))RequestDeveloperExit();
            }
            else if(Button(x+229,y,237,44,Words.Pair("New Game / Reset Progress","新游戏 / 重置进度")))Show(Page.Reset);
            if(Button(x,y+55,220,41,"Resume",true))Show(Page.Explore);
            if(Button(x+229,y+55,237,41,developerMode?Words.Pair("Quit without saving","不保存并退出游戏"):"Save and quit"))
            {
                Save();
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
