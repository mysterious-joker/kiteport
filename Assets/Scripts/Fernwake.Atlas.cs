using UnityEngine;
using static Words;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    static readonly (string name,Vector3 spot,float yaw,float pitch)[] Ports={
        ("Fernwake Bay",BayIsland.Spawn,0,3),
        ("Sun Kings’ Road",V(519,38.18f,413),29,-5),
        ("Winterglass",V(620,32.2f,1050),0,-12),
        ("Hanging Gardens",V(-37,5.14f,437),37,-8),
        ("Bronze Strait",V(-490,-.87f,158),0,-15),
        ("Pearl Sanctuary",V(-490,-22,173),0,-3),
        ("Port Meridian",V(-1633,5.16f,-88),180,-5),
        ("Neon Mile",V(-1020,5.2f,-560),-80,-8),
        ("Court of Lanterns",V(918,215.3f,-1160),90,-15),
        ("Incense Steps",V(285,12.3f,-1160),90,-15),
        ("Petalfall",V(-435,9.2f,-850),0,-8),
        ("Sporelight",V(453,12.2f,-873),0,-8),
        ("Seven Wells",V(1250,9.2f,51),0,-9),
        ("Lionwind Keep",V(-1330,14.2f,505),0,-9),
        ("Copper Plains",V(-1270,16.2f,-1410),0,-6),
        ("Glassback Pass",V(935,5.3f,-560),123,-6),
        ("Aurelia",BayIsland.AureliaSpawn,0,3),
        ("Rowanweald",V(238,7.2f,-477),0,-7),
        ("Saffron Court",V(335,8.25f,511),0,-8),
        ("Bellflower Glacier",V(1191,118.16f,1428),0,-23),
        ("Lake of Borrowed Stars",V(286,32.16f,1419),0,14)
    };
    static readonly (Vector3 p,string thing,string story)[] Relics={
        (V(620,-15,587),"Open the sun seal","Under the ships, five cuts cross the unworked bedrock."),
        (V(30,65,572),"Read the garden tablets","An inscription traces every canal to a frozen gate."),
        (V(-490,8.6f,532),"Turn the orrery","A pearl turns. A ray falls from an empty patch of sky."),
        (V(-490,-36,283),"Lift the pearl","A submerged bell answers from beyond the trench."),
        (V(620,32,1302),"Touch the ice throne","The throne is warm. A tiny sun burns under its seat."),
        (V(1156,215,-1160),"Read the jade altar","The first archivist drew the light. The margin above it is blank."),
        (V(1075,215,-924),"Ring the cloud bell","Across the pass, lanterns flicker in reply."),
        (V(-1330,14,602),"Grasp the sword","The blade sings when the windmills turn."),
        (V(-1270,16,-1353),"Examine the totem","Herd trails mark a river that vanished long ago."),
        (V(1250,9,147),"Search the fountain","A merchant hid a purse inside a brass fish."),
        (V(-435,9,-776),"Sound the temple bell","The last note hangs in the bamboo."),
        (V(453,12,-795),"Listen to the crystal","You hear a tide rolling beneath the forest."),
        (V(1440,43,-255),"Inspect the star core","The stone holds the last light of an extinct star."),
        (V(-1160,4,315),"Strike the tuning stone","The cascade falls silent for a heartbeat. The vault hums.")
    };
    bool localChart,marking;
    Texture2D atlas;

    void Visit(int i)
    {
        if(i==0){Travel(0);return;}
        Dismount();
        Show(Page.Explore);
        var port=Ports[i];
        Place(port.spot,port.yaw);
        if(i!=4&&i!=5)body.Move(Vector3.down*.7f);
        if(i==4||i==5)
        {
            swimming=true;swimAmount=1;vertical=0;
            body.transform.position=i==4?V(-490,-.87f,158):port.spot;
        }
        pitch=port.pitch; zoom=desiredZoom=6.5f;
        Notice(port.name);
    }

    string FieldPrompt(bool use)
    {
        if(Lionwind.Near(Here))
        {
            string action=LionPrompt(use);
            if(!string.IsNullOrEmpty(action))return action;
        }
        for(int i=0;i<Relics.Length;i++)
        {
            if(i==7)continue; // The sword and the two remote mechanisms share LionPrompt.
            var item=Relics[i];
            if((Here-item.p).sqrMagnitude>30)continue;
            bool taken=(progress.finds&(1<<i))!=0;
            if(i is 1 or 2 or 8 or 12)
            {
                if(use){
                    progress.finds|=1<<i;
                    MeasureTide(MarkPorts[i]);
                }
                return "E    "+item.thing;
            }
            if(use)
            {
                if(!taken){
                    progress.finds|=1<<i;Credit("find."+i,300);
                    LogEvent("relic."+i,MarkPorts[i],4,item.story,Words.Zh(item.story));
                    Chime();Save();
                }
                Notice(taken?item.story:Pair(item.story+"    +300 coins",Zh(item.story)+"    +300 金币"));
            }
            return "E    "+item.thing+(taken?"":"    /    Unexplored");
        }
        foreach(var seller in BayIsland.Traders)
        {
            if((seller.at-Here).sqrMagnitude>12)continue;
            int item=seller.item;
            if(!Open(item))return "Market closed    /    "+Hours(item);
            if(use)
            {
                if(progress.coins<price[item]) Notice("Bring "+price[item]+" coins for "+goods[item]+".");
                else
                {
                    ConfirmSale(goods[item],price[item],()=>{AddItem(item,1);Notice(goods[item]+" added to your bag");});
                }
            }
            return "E    Buy "+goods[item]+"    /    "+price[item]+" coins";
        }
        return Here.x< -800?BoutiquePrompt(use):LodgePrompt(use);
    }

    void ConfirmSale(string item,int value,System.Action received)
    {
        int before=progress.coins;
        Ask(item,Pair($"Pay {value} coins?   {before} → {before-value}",$"支付 {value} 枚金币？   {before} → {before-value}"),a=>{
            if(a!=1 || progress.coins<value)return;
            progress.coins-=value;received();Chime();Save();
        },Pair("Cancel","取消"),Pair("Confirm payment","确认付款"));
    }

    void Wayfinder()
    {
        if(Inside||pin<0)return;
        var target=Ports[pin];
        if(townPin>=0){var local=Town[townPin];target.name=Words.Pair(local.en,local.zh);target.spot=local.p;}
        var delta=(routePin?GoalPoint(pin):target.spot)-Here;
        float bearing=DeltaAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg);
        float distance=delta.magnitude;
        string direction=Abs(bearing)<9?"Ahead":bearing<0?"Left  "+RoundToInt(-bearing)+"°":"Right  "+RoundToInt(bearing)+"°";
        if(routePin && pin==13 && !ResolvedStop(13) && distance<2.5f)return;
        if(distance<(routePin||townPin>=0?2.5f:12)){Notice(target.name);pin=-1;routePin=false;return;}
        Plate(width*.5f-184,22,368,44,tint,20);
        Text(width*.5f-184,22,368,44,Words.FrameLabel($"{NumberFor(pin):00}  {target.name}   /   {RoundToInt(distance)} m   /   {direction}",$"{NumberFor(pin):00}  {Words.Zh(target.name)}   /   {RoundToInt(distance)} 米   /   "+(Abs(bearing)<9?"正前方":(bearing<0?"向左 ":"向右 ")+RoundToInt(Abs(bearing))+"°")),15,amber,true,TextAnchor.MiddleCenter);
    }
    void WorldMap(float x,float y)
    {
        const int n=351;
        const float half=1870,size=421;
        if(atlas==null)
        {
            atlas=new Texture2D(n,n,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            var pixels=new Color32[n*n];
            for(int j=0;j<n;j++)
            for(int i=0;i<n;i++)
            {
                float a=(2f*i/n-1)*half,b=(2f*j/n-1)*half;
                float h=BayIsland.Height(a,b);
                Color c=h<0?Color.Lerp(C(0x63bcb9),C(0x226481),Clamp01(-h/35)):
                    b>846?C(0xd7ecfa):a>300&&b> -520?C(0xf3be69):
                    a< -680 && b<0 && b> -1121?C(0x657888):a< -700 && b< -1200?C(0xd59b58):C(0x70aa75);
                if(h>0)c=Color.Lerp(c,C(0x345864),Clamp01(h/380));
                pixels[i+j*n]=c;
            }
            atlas.SetPixels32(pixels);atlas.Apply(false,true);
        }
        GUI.DrawTexture(new Rect(x,y,size,size),atlas);
        Vector2 Pixel(Vector3 p)=>new(x+size*.5f*(1+p.x/half),y+size*.5f*(1-p.z/half));
        foreach(var r in BayIsland.Roads)Line(Pixel(r.a),Pixel(r.b),1.5f,paper);
        for(int i=0;i<7;i++)Line(Pixel(V(-1580+140*i,0,-1100)),Pixel(V(-1580+140*i,0,-20)),1,paper);
        for(int j=0;j<9;j++)Line(Pixel(V(-1580,0,-1100+135*j)),Pixel(V(-680,0,-1100+135*j)),1,paper);
        Line(Pixel(V(285,0,850)),Pixel(V(1670,0,850)),3,C(0xe0f8ff));
        for(int order=0;order<Journey.Length;order++)
        {
            int i=Journey[order].port;
            var dest=Ports[i];
            var p=Pixel(dest.spot);
            if(i==5)p+=new Vector2(-14,10);
            if(i==2)p+=new Vector2(0,-5);
            if(i==20)p+=new Vector2(-3,-2);
            var r=new Rect(p.x-9,p.y-9,18,18);
            var row=new Rect(x+435,y+20*order,238,19);
            bool over=r.Contains(Event.current.mousePosition)||row.Contains(Event.current.mousePosition);
            if(Seen(i) || i==OpenStop || i==pin)
            {
                Fill(r,over||pin==i||i==OpenStop?amber:ResolvedStop(i)?sea:ink,9);
            Fill(row,over||pin==i?amber:C(0xebe4d3),8);
            Text(r.x,r.y,18,18,(order+1).ToString("00"),11,over||pin==i||i==OpenStop?ink:paper,true,TextAnchor.MiddleCenter);
            }
            else Disc(p.x,p.y,3,sea);
            Text(row.x+9,row.y,30,21,(order+1).ToString("00"),12,sea,true);
            Text(row.x+39,row.y,176,19,dest.name,14,ink,Seen(i)||i==OpenStop);
            if(ResolvedStop(i))Text(row.x+219,row.y,19,19,"✓",15,sea,true);
            else if(i==OpenStop)Text(row.x+219,row.y,19,19,"◆",14,ink,true);
            if(GUI.Button(row,GUIContent.none,GUIStyle.none)||GUI.Button(r,GUIContent.none,GUIStyle.none))
            {
                tracked=-1;
                routePin=i==OpenStop;pin=-1;
                if(marking){pin=i;Show(Page.Explore);}else {Visit(i);if(routePin)pin=i;}
                return;
            }
        }
        var me=Pixel(Here);
        Fill(new Rect(me.x-4,me.y-4,8,8),C(0xff5026),4);
        Line(me,me+new Vector2(Sin(yaw*Deg2Rad),-Cos(yaw*Deg2Rad))*14,3,C(0xff5026));
    }
}
