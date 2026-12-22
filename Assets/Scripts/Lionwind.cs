using UnityEngine;
using System.Collections.Generic;
using static BayMesh;
using static UnityEngine.Mathf;

// One coordinate frame, in metres from the fracture in the sword court.
// All decks, roofs and barriers stay live. Only the small decorative meshes cull.
internal sealed partial class Lionwind
{
    internal static readonly Vector3 Origin=V(-1330,14,605);
    internal static bool Near(Vector3 p)=>Abs(p.x+1330)<105 && Abs(p.z-605)<111;
    // The whole keep stands on a dry plateau. Even the listening gallery
    // is above sea level. Leave clearance for the controller's contact skin.
    internal static bool BelowFoundations(Vector3 p)=>p.y<Origin.y+levels[0]-.2f && Near(p);
    internal static bool Excavated(float x,float z)
    {
        x+=1330;z-=605;
        return Abs(x)<40 && z> -30 && z<52 || Abs(x)<48.99f && z> -52 && z< -40;
    }
    readonly Transform root;
    readonly Material paint;
    BayMesh b=new();
    readonly List<(Renderer r,Vector3 center,float range)> details=new();
    readonly List<(Transform leaf,Vector3 hinge,int sign)> doors=new();
    static readonly Color cut=C(0xe0ccaa),cap=C(0xf0ddba),sill=C(0xb7a080),slate=C(0x293950),
        lead=C(0x496079),dusk=C(0x232432),clay=C(0x995331),oak=C(0x553021),umber=C(0x342328),
        brasswork=C(0xd9a44c),fire=C(0xffd781),imperial=C(0x852332),jadeSilk=C(0x235047),rockwork=C(0x726757);
    static readonly int[] Mirror={-1,1};
    static readonly float[] levels={-10,-5,0,6,12,17.5f};
    void Solid(Vector3 p,Vector3 size,Quaternion q=default)=>BayIsland.Block(root,p,size,q);
    void Box(Vector3 center,float w,float h,float d,Color color,bool solid=false)
    {
        b.Box(center,V(w,h,d),color);
        if(solid)Solid(center,V(w,h,d));
    }
    void Post(Vector3 bottom,float height,float r,float r2,Color color,int sides=10)=>
        b.Pole(bottom,bottom+Vector3.up*height,r,r2,color,sides);
    void Blob(Vector3 p,float rx,float ry,float rz,Color color,int n=10,float rough=0)=>
        b.Oval(p,V(rx,ry,rz),color,n,n/2+1,rough);
    Transform Finish(string name,bool casts=true)
    {
        var t=b.Finish(name,root,paint,false,casts);b=new BayMesh();return t;
    }
    void Detail(string name,Vector3 center,float range=55)
    {
        var r=Finish(name).GetComponent<Renderer>();
        r.enabled=false;details.Add((r,center,range*range));
    }
    // Decks over the excavation replace the continental ground. Include the
    // real lower surface at openings, so terrain probes and wheels see the
    // correct height. Upper floors stay on the building layer.
    void SetGround() => root.GetChild(root.childCount-1).gameObject.layer=3;
    void Slab(float x1,float x2,float z1,float z2,float y,Color c,float h=.3f)
    {
        Box(V((x1+x2)*.5f,y-h*.5f,(z1+z2)*.5f),x2-x1,h,z2-z1,c,true);
        if(y<=.02f)SetGround();
    }
    void Guard(Vector3 a,Vector3 end,float height=1.06f)
    {
        var v=end-a;var d=V(v.x,0,v.z);int n=CeilToInt(d.magnitude/.89f);
        Vector3 up=Vector3.up*height;
        b.Pole(a+up,end+up,.068f,.068f,brasswork,8);
        b.Pole(a+up*.26f,end+up*.26f,.039f,.039f,dusk,6);
        for(int i=0;i<=n;i++)
        {
            var p=a+v*((float)i/n);
            Post(p,height,.045f,.036f,dusk,6);
            Post(p+up*.71f,.12f,.07f,.04f,brasswork,6);
            if(i<n) b.Pole(p+up*.27f,p+v/n+up,.019f,.019f,dusk,5);
        }
        // Sloping handrails also occupy a narrow strip at shin height.
        var q=Quaternion.LookRotation(v);
        Solid((a+end)*.5f+up*.51f,V(.13f,height*1.12f,v.magnitude),q);
    }
    void Flight(Vector3 start,Vector3 end,float width,Color c,bool smooth=false)
    {
        var v=end-start;
        var flat=V(v.x,0,v.z);
        var q=Quaternion.LookRotation(v);
        Vector3 slab=(start+end)*.5f-q*Vector3.up*.135f;
        Solid(slab,V(width,.27f,v.magnitude+.04f),q);
        if(Max(start.y,end.y)<=0)SetGround();
        b.Box(slab,V(width,.27f,v.magnitude+.04f),c*.69f,q);
        if(smooth)return;
        int n=CeilToInt(Abs(v.y)/.185f);
        for(int i=0;i<n;i++)
        {
            var p=start+v*((i+.5f)/n);
            var r=Quaternion.LookRotation(flat);
            b.Box(p,V(width,Abs(v.y)/n+.015f,flat.magnitude/n+.024f),c*(i%2==0?.96f:1),r);
            b.Box(p+V(0,Abs(v.y)/n*.5f,0)-flat/(2*n),V(width*.96f,.034f,.053f),cap*.86f,r);
        }
    }
    internal Lionwind(Transform parent,Material material)
    {
        root=new GameObject("18 · Lionwind | Maison de Bréval").transform;
        root.SetParent(parent,false);root.localPosition=Origin;paint=material;
        Approach();
        Decks();
        Palace();
        Wings();
        Foundations();
        SwordCourt(); MountSeal();
        Landings();
        Salons();
        TurnMills(0,1,0,V(0,0,-110));
    }
    readonly List<Vector3> guests=new();
    internal void ExpectDoor(Vector3 local)=>guests.Add(local);
    float inspectAt;
    internal float Speed {get;private set;}=1;
    internal float Angle {get;private set;}
    bool started;
    internal void Tick(float t,float dt,Vector3 player,bool brake,float day)
    {
        Vector3 local=player-Origin;
        if(!started){started=true;Speed=brake?0:1;}
        Speed=MoveTowards(Speed,brake?0:1,dt*.42f);
        Angle=Repeat(Angle+dt*20*Speed,360);
        TurnMills(t,Speed,Angle,local);
        if(t>=inspectAt || t<inspectAt-.4f)
        {
            inspectAt=t+.14f;TickSalons(local);
            foreach(var item in details)
                item.r.enabled=(local-item.center).sqrMagnitude<item.range;
        }
        if(Abs(local.x)>150 || Abs(local.z)>160){guests.Clear();return;}
        foreach(var panel in doors)
        {
            var diff=local-panel.hinge;
            bool near=diff.y>-.9f && diff.y<2.9f && diff.x*diff.x+diff.z*diff.z<31;
            foreach(var g in guests)near|=(g-panel.hinge).sqrMagnitude<25;
            float opening=near?103:0;
            panel.leaf.localRotation=Quaternion.RotateTowards(panel.leaf.localRotation,Yaw(panel.sign*opening),160*dt);
        }
        guests.Clear();Mechanism(t,brake,day);
    }

    void Decks()
    {
        // Lap the last terrain triangles on all four edges of both excavations.
        var paving=C(0xb9a487);
        Slab(-47,47,-52,-40,-4,rockwork);
        Slab(-51,-47,-54,-39,.015f,rockwork);Slab(47,52,-54,-39,.015f,rockwork);
        Slab(-47,47,-54,-52,.015f,rockwork);Slab(-47,47,-40,-38,.015f,rockwork);
        // Distinct holes for the skylight, court stair and west delivery ramp.
        Slab(-41,42.2f,-30.2f,-11,0,paving);
        Slab(-41,8,-11,-1,0,paving);
        Slab(13,42.2f,-11,3,0,paving);
        Slab(-41,-4,-1,1,0,paving);Slab(-2,8,-1,1,0,paving);
        Slab(-41,8,1,3,0,paving);
        Slab(-41,42.2f,3,24,0,paving);
        Slab(-41,-38,24,53,0,paving);Slab(-38,-32,39.9f,53,0,paving);
        Slab(-32,-30,24,53,0,paving);Slab(30,42.2f,24,53,0,paving);
        Slab(-30,30,48,53,0,paving);
        // This is the south service court. The ramp opens on the B1 landing.
        Flight(V(-35,-5,35),V(-35,0,24),6,rockwork,true);
        Slab(-38,-30,35,40,-5,rockwork);
        foreach(int side in Mirror){
            float x=-35+side*3;
            Box(V(x,-2.5f,side==1?29.5f:32),.32f,5,side==1?11:16,rockwork,true);
            Guard(V(x,0,24),V(x,0,40));
        }
        // The landing extends two metres past the ramp, under the paving.
        // Return both retaining walls to the kitchen, leaving its door clear.
        Box(V(-34,-2.5f,40),8,5,.4f,rockwork,true);
        Box(V(-31,-2.5f,35),2,5,.4f,rockwork,true);
        Guard(V(-38,0,40),V(-32,0,40));
        for(int i=0;i<levels.Length;i++)
        {
            float y=levels[i];var c=i<2?rockwork:i==2?sill:i==5?lead:oak;
            Slab(-30,30,24,40,y,c);
            Slab(-22,22,40,48,y,c);
            if(i==0){Slab(-30,-22,40,48,y,c);Slab(22,30,40,48,y,c);}
            if(i==levels.Length-1)continue;
            foreach(int side in Mirror)
            {
                float rise=levels[i+1]-y;
                float mid=y+.5f*rise;
                Flight(V(side*24,y,40),V(side*24,mid,46),3.8f,cut);
                Slab(side*26-4,side*26+4,46,48,mid,sill);
                Flight(V(side*28,mid,46),V(side*28,y+rise,40),3.8f,cut);
                Guard(V(side*25.91f,y,40),V(side*25.91f,mid,46));
                Guard(V(side*26.09f,y+rise,40),V(side*26.09f,mid,46));
                Box(V(side*22,y+rise*.5f,44),.28f,rise,8,cut,true);
                if(i==0)Guard(V(side*26.15f,y,40),V(side*30,y,40));
                if(i==4)Guard(V(side*22,y+rise,40),V(side*25.87f,y+rise,40));
            }
        }
        Finish("Masonry · cellar decks and return flights");
        // Recessed joints keep the courtyard readable even from the belvedere.
        bool Hole(float x,float z)=>x>=7.9f && x<=13.1f && z>=-11.1f && z<=3.1f || Abs(x+3)<1.15f && Abs(z)<1.15f;
        for(int j=-25;j<20;j++)for(int i=-11;i<=11;i++)
        {
            float x=i*2+(j%2)*.83f,z=j*1.2f+.6f;
            if(Hole(x-1,z-.6f)||Hole(x+1,z+.6f)||Hole(x+1,z-.6f)||Hole(x-1,z+.6f))continue;
            Box(V(x,.007f,z),1.98f,.014f,1.18f,Color.Lerp(cut,sill,.26f+.23f*Sin(91*i+79*j)));
        }
        Detail("Cobbles of the sword court",Vector3.zero,108);
    }
}
