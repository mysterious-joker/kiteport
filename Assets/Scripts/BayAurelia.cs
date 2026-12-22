using System.Collections.Generic;
using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // The album, NPCs, route checks and story all use the same physical landmarks.
    public static readonly Vector3 AureliaSpawn=V(0,4.09f,-380), AureliaClasp=V(-3,4.09f,-370),
        AureliaBed=V(-24,4.14f,-353), AureliaStudy=V(-24,4.14f,-363), AureliaDisplay=V(-13,4.14f,-353),
        AureliaCat=V(-6,4.09f,-355), AureliaWatch=V(13,4.14f,-337), AureliaBaker=V(13,4.14f,-363),
        AureliaHerbalist=V(13,4.14f,-350), AureliaBooks=V(-13,4.14f,-337), AureliaCafe=V(35,4.14f,-319),
        AureliaLibrary=V(-34,4.14f,-308), AureliaLens=V(36,4.14f,-293), AureliaClock=V(14,4.14f,-306),
        AureliaFountain=V(0,4.08f,-321.5f), AureliaShore=V(-50,4,-330), AureliaGate=V(0,14.14f,-269),
        AureliaVault=V(0,14.14f,-245), AureliaLake=V(-103,0,-330);

    // This crossing straddles the 0.8 m home grid and 4.6 m continental grid.
    // The same span drives the deck, collision box, landings and seabed clearance.
    internal const float BayBridgeX=65, BayBridgeSouth=-231, BayBridgeNorth=-111,
        BayBridgeHalf=4.87f, TownDeck=4.07f;
    static float BayBridgeGrade(float x,float z,float h)
    {
        float offset=Abs(x-BayBridgeX);
        if(offset>BayBridgeHalf+14 || z<BayBridgeSouth-14 || z>BayBridgeNorth+14)return h;
        // Include one whole coarse cell past each parapet. Even the outside
        // corners of interpolated triangles must stay below the driving surface.
        float mask=1-Line(offset,BayBridgeHalf+5,BayBridgeHalf+14);
        float inside=Min(z-BayBridgeSouth,BayBridgeNorth-z);
        float approach=Line(inside,-14,-6);
        // Do not fill the tidal channel. Cut only the high ground beneath the
        // arches, rising to meet each road just below the lip of the deck.
        float under=Min(h,TownDeck-.86f);
        float target=Lerp(TownDeck-.07f,under,Line(inside,2,10));
        return Lerp(h,target,mask*approach);
    }

    // The bridge spans a real tidal channel. No cut edges or separate terrain.
    static float AureliaGrade(float x,float z,float h)
    {
        if(z> -184 || z< -550 || x< -185 || x>175)return h;
        float land=Patch(x,z,-157,134,-441,-230,26);
        // Leave the chapel footings flat up to the last terrain cell under its north wall.
        float hill=InverseLerp(-297,-274,z)*Range(x,-21,21,9);
        float baseY=4+hill*10*(1-Patch(x,z,-24,-5,-311,-291,4));
        // Hold the north end of the Star House lane flat across the
        // triangles on both sides of the paving. Keep the hill behind it.
        baseY=Lerp(baseY,4,Patch(x,z,23,34,-301,-289,6));
        float radius=Sqrt((x+103)*(x+103)+.574f*(z+330)*(z+330))+1.9f*Sin(.13f*x+.09f*z);
        baseY=Lerp(-7,baseY,Line(radius,35,50));
        float stream=z+381.5f+8*Sin(x*.057f)*Line(Abs(x),16,72);
        float bed=-2.2f+6.2f*Line(Abs(stream),3.8f,9.2f);
        baseY=Min(baseY,Lerp(bed,15,Max(Line(Abs(stream),10,21),Line(-x,83,108))));
        h=Lerp(h,baseY,land);
        // The two old trade routes and the causeway to the original bay.
        h=Lerp(h,4,Patch(x,z,54,76,-291,BayBridgeSouth+4,10));
        h=Lerp(h,4.82f-.82f*Line(z,-538,-440),Patch(x,z,-10,10,-540,-430,12));
        return h;
    }

    BellTown aurelia;
    // Fixed interiors in this release. Exclude door pockets, moving lifts
    // and the finale chamber on the other side of the old stone partition.
    public static bool ReadingOrCouncilFloor(Vector3 p)=>
        p.x< -29.76f && p.x> -44.62f && Abs(p.z+308)<7.24f && p.y>4 && p.y<8.39f ||
        Abs(p.x)<9 && p.z> -269.18f && p.z< -252.9f && Abs(p.y-14.14f)<.58f;
    public void PedestrianDoor(Vector3 p)=>aurelia.HoldDoor(p);
    public bool InAureliaRoom(Vector3 p)=>aurelia.InRoom(p);
    public void AureliaTick(Vector3 p,float dt,float time,float hour,float daylight,bool chime,bool passage,int leaves)
        =>aurelia.Tick(p,dt,time,hour,daylight,chime,passage,leaves);

    sealed partial class BellTown
    {
        readonly Transform town;
        readonly Material paint, warm;
        static readonly Color oak=C(0x573530), cider=C(0xb0673d), bone=C(0xffe2ae), ink=C(0x203348),
            brass=C(0xf7b750), dark=C(0x13283b), cabernet=C(0x953646), jade=C(0x197873),
            azur=C(0x2c5784), sand=C(0xdcb18a), glow=C(0xffdf78), fern=C(0x38834d);
        static readonly int[] signs={-1,1};
        readonly System.Random dice=new(13317);
        float J(float a=0,float b=1)=>Lerp(a,b,(float)dice.NextDouble());
        static Vector3 Up(float y)=>Vector3.up*y;
        sealed class Room
        {
            public Transform frame;
            public Vector2 size;
            public float clearance=5;
            public GameObject detail;
        }
        sealed class Door
        {
            public Transform frame,left,right;
            public float open;
            public bool secret,guest;
        }
        readonly List<Room> rooms=new();
        readonly List<Door> doors=new();
        readonly GameObject[] souvenirs=new GameObject[10];
        readonly Transform[] mills=new Transform[2], ducks=new Transform[6];
        Transform hand, minutes, star, petal, cat, spray, beat, fireflies;
        bool nearby;
        int previous=-1;

        public BellTown(Transform parent,Material mat)
        {
            var localShader=Resources.Load<Shader>("Aurelia");
            paint=new Material(localShader);
            warm=new Material(localShader);
            warm.SetFloat("_Joinery",1);
            using var surfaces=new AureliaSurface(paint,warm);
            town=new GameObject("Aurelia • the long homecoming").transform;
            town.SetParent(parent,false);
            Bridges();
            Promenade();
            House(-8,-358,-90,16,20,Shop.Home,"Home","家",C(0xffedca),C(0x346780));
            House(-8,-337,-90,11,12,Shop.Book,"Dog Ear","折页书店",C(0xf6c1aa),cabernet);
            House(8,-363,90,11,11,Shop.Bread,"Daybreak","晨光面包房",bone,C(0xaa4839));
            House(8,-350,90,10,10,Shop.Herb,"Rue & Rose","芸香花坊",C(0xf6c0c7),jade);
            House(8,-337,90,11,12,Shop.Clock,"Fine Time","分秒钟表铺",C(0xffe3a2),ink);
            House(30,-319,90,14,11,Shop.Cafe,"Little Spoon","小勺咖啡馆",C(0xffdeb3),cabernet);
            House(-29,-308,-90,15,16,Shop.Library,"Town Library","市立图书馆",bone,ink);
            House(31,-293,90,13,14,Shop.Lens,"Star House","观星台",C(0xf3dcbd),jade);
            House(-14,-311,0,12,16,Shop.Chapel,"First Light","初光礼拜堂",bone,C(0x395ca4));
            // The old tower shop consumed 20 floor planks and two flower
            // boxes. Preserve the neighbours' decoration and tree positions.
            for(int k=0;k<20+2*8*3;k++)J();
            House(0,-270,0,19,32,Shop.Castle,"Crown Hall","王冠大厅",bone,azur);
            Crown();
            Quarter();
            Lakeside();
            NightMarket();
            foreach(var r in rooms)AureliaSurface.Bind(r.frame,r.size,paint,warm);
            Tick(AureliaSpawn,0,0,9,1,false,false,0);
        }

        Transform Frame(string name,Vector3 p,float yaw=0)
        {
            var t=new GameObject(name).transform;
            t.SetParent(town,false);
            t.SetPositionAndRotation(p,Yaw(yaw));
            return t;
        }

        // Hold ordinary doors open for approaching readers and café customers.
        // Test the actual leaf, including the rotated east and west entrances.
        public void HoldDoor(Vector3 p)
        {
            if(!nearby)return;
            foreach(var d in doors)
                if(!d.secret && (p-d.frame.position).sqrMagnitude<7.84f)d.guest=true;
        }

        public bool InRoom(Vector3 p)
        {
            if(!nearby)return false;
            if(InBelfry(p))return true;
            foreach(var r in rooms)
            {
                var v=r.frame.InverseTransformPoint(p);
                if(Abs(v.x)<r.size.x && v.z>.06f && v.z<r.size.y && v.y>-.5f && v.y<r.clearance)return true;
            }
            return false;
        }

        // Prebuilt, immutable walls, stairs and collision never stream out. The compact
        // joinery batches reappear before even a fast car can reach a shop window.
        public void Tick(Vector3 p,float dt,float time,float hour,float daylight,bool chime,bool passage,int leaves)
        {
            var center=p-V(-27,5,-332);
            bool close=center.sqrMagnitude<(nearby?610*610:560*560);
            if(nearby!=close)
            {
                nearby=close;
                foreach(var r in rooms)r.detail.SetActive(false);
            }
            HomeTick(p,leaves,hour);
            if(!nearby)return;
            Festival(hour,time,daylight);
            foreach(var r in rooms)
            {
                bool visible=(r.frame.position-p).sqrMagnitude<(r.detail.activeSelf?155*155:122*122);
                if(r.detail.activeSelf!=visible)r.detail.SetActive(visible);
            }
            foreach(var d in doors)
            {
                var v=d.frame.InverseTransformPoint(p);
                bool open=d.secret?passage:d.guest || Abs(v.x)<2.55f && Abs(v.z)<(d.open>0?5.2f:4.45f) && v.y>-.65f && v.y<3.5f;
                d.guest=false;
                if(Abs(d.frame.position.z+363)<.5f && hour>=5 && hour<8)open=true;
                float amount=MoveTowards(d.open,open?1:0,dt*(d.secret?.65f:open?3.3f:1.65f));
                if(amount==d.open)continue;
                d.open=amount;
                var offset=Vector3.right*(.75f+SmoothStep(0,1,amount)*1.54f);
                d.left.localPosition=-offset;d.right.localPosition=offset;
            }
            hand.localRotation=Quaternion.Euler(0,0,chime?-14:-(hour%12)*30);
            minutes.localRotation=Quaternion.Euler(0,0,chime?-14:-hour*360);
            if(chime!=star.gameObject.activeSelf)star.gameObject.SetActive(chime);
            float t=chime && !passage?0:time;
            WindingTrain(t,hour,chime);
            MeridianTick(t);
            beat.localRotation=Quaternion.Euler(0,0,chime?0:12*Sin(t*PI));
            FountainTick(t,daylight,p);
            CrownTick(t);
            LibraryTick(t,dt);
            WorkshopTick(t,p,hour);
            DetailStreetTick(p,time,hour,daylight);
            petal.position=V(.41f*Sin(t),6.3f+.36f*Sin(t*1.65f),-319.6f);
            petal.rotation=Quaternion.Euler(t*24,25*t,32);
            for(int k=0;k<mills.Length;k++)mills[k].localRotation=Quaternion.Euler(0,0,t*(9+2*k));
            CatTick(t,p,dt);
            for(int i=0;i<ducks.Length;i++)DuckTick(i,t);
            if(fireflies.gameObject.activeSelf!=(daylight<.39f))fireflies.gameObject.SetActive(daylight<.39f);
            fireflies.localPosition=V(.52f*Sin(t*1.33f),.37f*Sin(t*2.04f),.37f*Cos(t*.74f));
        }
    }
}
