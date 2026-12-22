using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public readonly struct Road
    {
        public readonly Vector3 a,b;
        readonly float left,right,bottom,top,inv;
        public Road(Vector3 from,Vector3 to)
        {
            a=from;b=to;left=Min(a.x,b.x)-34;right=Max(a.x,b.x)+34;
            bottom=Min(a.z,b.z)-34;top=Max(a.z,b.z)+34;
            inv=1/((b.x-a.x)*(b.x-a.x)+(b.z-a.z)*(b.z-a.z));
        }
        public float Distance(float x,float z,out float deck)
        {
            deck=0;
            if(x<left||x>right||z<bottom||z>top)return 100;
            float t=Clamp01(((x-a.x)*(b.x-a.x)+(z-a.z)*(b.z-a.z))*inv);
            float dx=x-Lerp(a.x,b.x,t),dz=z-Lerp(a.z,b.z,t);
            deck=a.x==285 && b.x==818?IncenseHeight(x):Lerp(a.y,b.y,t);
            return Sqrt(dx*dx+dz*dz);
        }
    }
    public static readonly Road[] Roads={
        new(V(-680,5.06f,-20),V(-116,5.06f,-20)),new(V(116,5.06f,-20),V(935,5.06f,-20)),
        new(V(-680,5.06f,-560),V(935,5.06f,-560)),
        new(V(-680,5.06f,-1100),V(285,12,-1100)),
        new(V(-1580,5.06f,-1100),V(-1580,16,-1450)),new(V(-1580,16,-1450),V(-1080,16,-1450)),
        new(V(-740,5.06f,-20),V(-740,9,365)),new(V(-740,9,365),V(-740,9,790)),
        new(V(-1480,9,365),V(1370,9,365)), new(V(-1480,9,790),V(1410,9,790)),
        new(V(-1580,5.06f,-20),V(-1480,9,365)),new(V(-1480,9,365),V(-1480,9,790)),
        new(V(-215,8.43f,-1100),V(-215,5.06f,-560)),new(V(-215,5.06f,-560),V(-215,5.06f,-20)),
        new(V(-215,5.06f,-20),V(-215,9,365)),new(V(-215,9,365),V(-215,9,790)),
        new(V(390,5.06f,-560),V(390,5.06f,-20)),new(V(390,5.06f,-20),V(390,9,365)),
        new(V(390,9,365),V(390,9,790)),new(V(935,5.06f,-560),V(935,5.06f,-20)),
        new(V(935,5.06f,-20),V(935,9,365)),new(V(935,9,365),V(935,9,790)),
        new(V(935,9,790),V(935,32.2f,1050)),new(V(935,32.2f,1050),V(935,32.2f,1220)),
        new(V(935,5.06f,-20),V(1370,5.06f,-20)),new(V(1370,5.06f,-20),V(1370,9,365)),
        new(V(1370,9,365),V(1410,9,790)),
        // Glassback pass winds around the caldera to the south palace gate.
        new(V(935,5.06f,-560),V(1100,24,-670)), new(V(1100,24,-670),V(1320,44,-615)),
        new(V(1320,44,-615),V(1520,76,-763)),new(V(1520,76,-763),V(1550,105,-937)),
        new(V(1550,105,-937),V(1440,126,-1040)),new(V(1440,126,-1040),V(1288,152,-1058)),
        new(V(1288,152,-1058),V(1260,183,-1230)),new(V(1260,183,-1230),V(1230,215,-1335)),
        new(V(1230,215,-1335),V(835,215,-1335)),new(V(835,215,-1335),V(835,215,-1160)),
        new(V(285,12,-1100),V(285,12,-1160)),new(V(285,12,-1160),V(818,215,-1160)),
        new(V(818,215,-1160),V(893,215,-1160))
    };
    static float Roadside(float x,float z,out float floor)
    {
        float best=99;floor=0;
        foreach(var link in Roads)
        {
            float d=link.Distance(x,z,out float y);
            if(d<best){best=d;floor=y;}
        }
        return best;
    }
    static void RouteGrade(ref float h,float x,float z)
    {
        float dist=Roadside(x,z,out float deck);
        if(dist>=34)return;
        // A coarse terrain triangle spanning the start of a flight would
        // cut through the nosings at the concave join. Remove exactly the
        // excess from the two grid columns either side of that join.
        if(x>FootX-3 && x<FootX+Run*Flights && Abs(z-ProcessionZ)<27)
        {
            const float spacing=184f/40;
            float start=FootX+RestPad+Run*Round((x-FootX-RestPad)/Run);
            float d=Abs(x-start);
            if(start<FootX+Run*Flights && d<spacing)
                deck-=(Rise/SlopeRun)*d*(1-d/spacing);
        }
        float t=1-Line(dist,12,34);
        bool bridge=(x< -678 && z>145 && z<255) || (Abs(z-365)<34 && x> -675&&x< -320) ||
            (Abs(x-268)<60 && z>330) || (Abs(x+215)<32 && z>175 && z<298) ||
            (Abs(x-390)<31 && z>155 && z<279);
        if(bridge)h=Min(h,deck-1);
        else h=Lerp(h,deck-.24f,t);
    }

    void Highways()
    {
        Color asphalt=C(0x454a54),gold=C(0xffc259),white=C(0xfff5d3),facing=C(0xcac5b3);
        int id=0;
        foreach(var link in Roads)
        {
            Vector3 a=link.a,b=link.b,dir=(b-a).normalized,mid=(a+b)*.5f;
            float len=Vector3.Distance(a,b);
            var rot=Quaternion.LookRotation(dir);
            if(a.x==285 && b.x==818){IncenseSteps();id++;continue;}
            var road=new BayMesh();
            float width=17;
            var size=V(width,.65f,len+1);
            // Small offset between crossing decks prevents fighting at intersections.
            var centre=mid+rot*V(0,-.325f-.002f*(id++%7),0);
            bool arrival=(a.x==818 && b.x==893)||(a.x==835 && b.z==-1160);
            road.Box(centre,size,arrival?C(0xb6b1a6):asphalt,rot);
            Block(root,centre,size,rot);
            root.GetChild(root.childCount-1).gameObject.layer=TerrainLayer;
            if(arrival){
                PilgrimWay(road,a,dir,rot,len);
                continue;
            }
            for(int s=-1;s<=1;s+=2)
            {
                road.Box(mid+rot*V(s*(width*.5f-.45f),.017f,0),V(.26f,.03f,len),white,rot);
                road.Box(mid+rot*V(s*width*.5f,-.33f,0),V(.22f,.64f,len),facing,rot);
            }
            for(float j=6;j<len-5;j+=9)
                road.Box(a+dir*j,V(.19f,.03f,4.3f),gold,rot);
            var details=new BayMesh();
            for(float j=21;j<len-12;j+=42)
            {
                var p=a+dir*j;
                if(Height(p.x,p.z)<p.y-2 && Abs(p.x+490)>19 && Abs(p.x-268)>26 && !(p.x< -680 && Abs(p.z-202)<32))
                {
                    details.Pole(p-V(0,54,0),p-V(0,.5f,0),2.5f,1.6f,C(0xa7a294),8);
                    details.Box(p-V(0,1.35f,0),V(15,1.8f,3.5f),facing,rot);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    if(s<0)continue;
                    var l=p+rot*V(s*(width*.5f-.2f),0,0);
                    bool junction=false;
                    foreach(var other in Roads)
                        if(other.a!=a || other.b!=b)
                            junction|=other.Distance(l.x,l.z,out _)<11;
                    if(junction)continue;
                    float ht=6;
                    var pole=l+V(0,ht,0);
                    details.Pole(l-V(0,.3f,0),pole,.15f,.09f,C(0x304055),6);
                    details.Pole(pole,pole-rot*V(1.9f,0,0),.1f,.1f,C(0x344652),5);
                    details.Box(pole-rot*V(1.48f,.08f,0),V(1,.17f,.48f),white,rot);
                }
            }
            road.Finish("Meridian road",root,paint,false,false);
            details.Finish("Guide lights and piers",root,paint,true);
        }
        // A stone saddle with an open, ribbed tunnel. Its vault is also a walkable ridge.
        var vault=new BayMesh();var lamps=new BayMesh();
        Vector3 Curve(float z,float u,float size)=>V(-740+Cos(u*PI)*size,5.4f+.0102f*z+Sin(u*PI)*size,z);
        for(int j=0;j<22;j++)
        {
            float z=60+10*j;
            for(int k=0;k<12;k++)
            {
                float u=k/12f,v=(k+1)/12f;
                vault.Face(Curve(z,u,11),Curve(z,v,11),Curve(z+10,v,11),Curve(z+10,u,11),C(0x38435c));
                if(j==0||j==21)
                {
                    float end=j==0?z:z+10;
                    vault.Face(Curve(end,u,11),Curve(end,u,21),Curve(end,v,21),Curve(end,v,11),C(0x85735d));
                }
                lamps.Pole(Curve(z,u,11),Curve(z,v,11),.33f,.33f,C(0x887e77),5);
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                lamps.Box(V(-740+sign*8.8f,11+.0102f*z,z+5),V(.55f,.48f,7),C(0xffe6a1));
                vault.Box(V(-740+sign*15,9.2f,z+5),V(9,5.4f,10),C(0x475362));
            }
            float ht=18+43*Sin(PI*(j+.5f)/22)+4*Sin(j*3.7f);
            var point=V(-740,18+ht*.42f,z+5);
            vault.Oval(point,V(27+ht*.52f,ht*.52f,13),C(0x665b55),10,5,.19f);
            vault.Oval(point+V(0,ht*.36f,0),V(19+ht*.46f,ht*.23f,16),C(0x65803d),10,5,.17f);
        }
        vault.Finish("Kestrel tunnel",root,paint,true);
        lamps.Finish("Tunnel lights",root,paint);
    }
}
