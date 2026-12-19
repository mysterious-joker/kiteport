using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    Transform core;
    public static readonly (Vector3 at,float facing,int item)[] Traders={
        (V(15,5,458),180,0), (V(45,5,458),180,3),
        (V(65,5,458),180,1), (V(-15,5,458),180,4),
        (V(1240,9,78),90,3), (V(1260,9,92),-90,2),
        (V(1240,9,120),90,0), (V(1260,9,134),-90,4)
    };
    public static string Region(Vector3 p)
    {
        float x=p.x,z=p.z;
        if(Abs(x-238)<66 && Abs(z+458)<63)return "Rowanweald";
        if(Abs(x-335)<27 && Abs(z-537)<62)return "Saffron Court";
        if(Abs(x)<162 && z< -220 && z> -461)return "Aurelia";
        if((p-Mill).sqrMagnitude<46*46)return "Counterflow Falls";
        if(DryVault(p))return "Sun Kings’ Road";
        if(p.y< -4)return x< -580 && z>188 && z<320?"Midnight Trench":"Pearl Sanctuary";
        if(Abs(x-1191)<88 && Abs(z-1450)<84)return "Bellflower Glacier";
        if(Abs(x-286)<129 && Abs(z-1468)<76)return "Lake of Borrowed Stars";
        if(z>848)return "Winterglass";
        if(x< -1080 && x> -1240 && z>230 && z<340)return "The Singing Vault";
        if(z>338)
        {
            if(x< -940)return "Lionwind Keep";
            if(x< -220)return "Bronze Strait";
            if(x<210)return "Hanging Gardens";
            if(x<306)return "River of Meltwater";
            return x>960?"The Jade Oasis":"Sun Kings’ Road";
        }
        if(x< -680 && z<4)return z< -1125?"Copper Plains":z< -460 && z> -690?"Neon Mile":"Port Meridian";
        if(x< -676)return "Kestrel Pass";
        if(z>100 && x< -270)return "Bronze Strait";
        if(x>790 && z< -920)return "Court of Lanterns";
        if(x>212 && z< -1010)return "Incense Steps";
        if(x>1240 && z< -50 && z> -506)return "Ember Caldera";
        if(z< -608 && x<0)return "Petalfall";
        if(z< -632 && x>165 && x<656)return "Sporelight";
        if(x>1030 && z>0)return "Seven Wells";
        if(x>750 && z< -407)return "Glassback Pass";
        return "Meridian Coast";
    }

    void Crossroads()
    {
        Outposts();
        IceDivide();
        Woodlands();
        RainVault();
        Approaches();
        Headwater();
        var lava=new BayMesh();
        var spires=new BayMesh();
        var coal=C(0x261d32);
        Vector3 center=V(1440,42,-255);
        lava.Pole(center-V(0,1,0),center+V(0,.17f,0),36,35,C(0xff6c10),48);
        for(int j=0;j<53;j++)
        {
            Vector3 d=Ring(j*2.39996f),p=center+d*(24+j%7);
            float h=14+23*Sin(5.3f*j)+28;
            spires.Pole(p-V(0,6,0),p+d*7+V(0,h,0),5.6f,1,coal,5,C(0x672745));
            lava.Pole(p-d*4,p+d*5+V(0,h*.86f,0),.66f,.04f,C(0xff5810),4);
            if(j%4==0)lava.Pole(center+d*6,p,.4f,1,C(0xffd155),4);
        }
        for(int j=0;j<11;j++)
        {
            var p=center+Ring(j*2.4f)*j*1.63f;
            spires.Pole(p,p+V(0,.78f,0),2.6f,2.4f,coal,7);
        }
        lava.Finish("The last sunrise",root,paint);
        spires.Finish("Crucible",root,paint,true);
        var star=new BayMesh();
        star.Pole(V(0,-2,0),Vector3.zero,.03f,1.45f,C(0xff6d07),6,C(0xffed68));
        star.Pole(Vector3.zero,V(0,1.6f,0),1.45f,.02f,C(0xffed68),6,C(0xff7d04));
        core=star.Finish("Star core",root,paint);
        foreach(var stall in Traders)
        {
            var host=BayCreatures.Otter(root);
            host.SetPositionAndRotation(stall.at,Yaw(stall.facing));
            Block(root,stall.at+V(0,.73f,0),V(.74f,1.45f,.74f));
        }
        foreach(var p in new[]{V(-925,5.12f,-36),V(-1045,5.12f,-576)})
        {
            var host=BayCreatures.Otter(root);
            host.position=p;host.rotation=Yaw(0);
        }
    }
    void BeyondTick(float t)
    {
        OutpostsTick(t);
        core.SetPositionAndRotation(V(1440,46+.62f*Sin(t),-255),Yaw(25*t));
    }
    void IceDivide()
    {
        var ice=new BayMesh();
        var rim=new BayMesh();
        Color blue=C(0x2882b7),light=C(0xa9ebff),white=C(0xf3fbff);
        for(float x=301;x<1710;x+=11)
        {
            float gap=Min(Abs(x-620),Abs(x-935));
            if(gap<31)continue;
            float z=855+5*Sin(.021f*x)+4*Sin(.094f*x);
            float h=116+121*PerlinNoise(x*.008f,2)+26*Sin(.049f*x)+19*Sin(x*2.72f);
            float width=Min(gap-15,24);
            for(int i=0;i<3;i++)
            {
                var p=V(x,-8,z-12+i*13);
                var summit=p+V(4*Sin(x),h*(.8f+.19f*i+.09f*Cos(6*x+i)),4);
                var mid=Vector3.Lerp(p,summit,.69f);
                ice.Pole(p,mid,width,width*.79f,Color.Lerp(blue,light,.19f*i),6,light);
                ice.Pole(mid,summit,width*.88f,3+7*Abs(Cos(x)),light,5,white);
                rim.Pole(summit-Vector3.up*6,summit+V(7*Sin(x),8+7*Cos(x),-2),6,.4f,white,5);
                if(i!=0)continue;
                var spur=p+V(0,4,-13);
                ice.Pole(spur,spur+V(-4,h*.44f,8),Min(13,width),1,C(0x338cc9),5,white);
            }
        }
        foreach(float x in new[]{620,935})
        {
            for(int i=0;i<=18;i++)
            {
                float u=i*PI/18;
                var p=V(x+40*Cos(u),18+50*Sin(u),855);
                ice.Oval(p,V(11,13,22),Color.Lerp(blue,light,i/18f),7,5,.22f);
                rim.Pole(p-V(0,5,13),p-V(0,16+9*Sin(i*4),15),2.1f,.03f,light,5,white);
            }
        }
        ice.Finish("The Winter Divide",root,paint,true);
        rim.Finish("Frost cornices",root,paint);
    }

    static bool Reserved(float x,float z)
    {
        if(x>112 && x<1325 && z>1212 && z<1570)return true;
        if(Patch(x,z,-1240,-1080,225,340,14)>0)return true;
        if(Tide(x,z)<208 || Roadside(x,z,out _)<14)return true;
        if(Patch(x,z,-2000,-660,-1132,12,9)>0 || Patch(x,z,-715,170,394,741,14)>0 ||
           Patch(x,z,-1510,-1200,490,710,15)>0 || Patch(x,z,-1460,-1100,-1560,-1260,15)>0 ||
           Patch(x,z,-540,-330,-865,-656,15)>0 || Patch(x,z,300,603,-914,-676,15)>0 ||
           Patch(x,z,860,1300,-1345,-828,18)>0 || Patch(x,z,375,925,1028,1512,18)>0)return true;
        return x>290 && z> -494 && z<873;
    }
    void Woodlands()
    {
        var seed=new System.Random(70314);
        float Next()=>(float)seed.NextDouble();
        for(int j=-9;j<9;j++)
        for(int i=-9;i<9;i++)
        {
            var leaves=new BayMesh();var bark=new BayMesh();
            int count=0;
            for(int c=0;c<9;c++)
            {
                float a=(i+Next())*196,b=(j+Next())*196;
                if(PerlinNoise(a*.0042f+9,b*.0042f+12)<.39f)continue;
                for(int k=0;k<7;k++)
                {
                    float x=a+51*(Next()-Next()),z=b+51*(Next()-Next());
                    if(Reserved(x,z))continue;
                    // Consume the original forest seed even for newly graded plots.
                    // Otherwise building one cottage would shift every later tree.
                    var p=V(x,Elevation(x,z,false),z);
                    if(p.y<1.4f || Abs(Elevation(x+3,z,false)-p.y)>4.5f)continue;
                    bool snow=z>850;
                    float h=(6+Next()*13)*(snow?1.18f:1);
                    var fir=snow || Next()<.35f;
                    var crown=p+V(Next()-.5f,.64f*h,Next()-.5f);
                    var trunk=C(0x634431);
                    Color leaf=Color.Lerp(C(0x115452),C(0x9bb533),Next()*.86f);
                    if((Abs(z-537)<7 && x>=157 && x<=318) || (Abs(x-238)<52 && Abs(z+458)<48) ||
                       (z< -206 && z> -455 && x> -169 && x<148) ||
                       (z< -440 && z> -550 && Abs(x)<14))continue;
                    if(z>1514 && z<1590 && x>356 && x<945)
                    {
                        float rise=Height(x,z)-p.y;
                        p.y+=rise;crown.y+=rise;
                    }
                    if(z< -184 && z> -725 && x> -189 && x<411)
                    {
                        float rise=Height(x,z)-p.y;
                        p.y+=rise;crown.y+=rise;
                    }
                    if(x>265 && x<840 && Abs(z+1160)<58)
                    {
                        // The cut is steeper across the stair than along it.
                        // Reject a root ball that would hang over a near-vertical
                        // face. Continue after consuming the woodland seed.
                        if(Abs(Elevation(x,z+2,false)-p.y)>2.4f ||
                           Abs(Elevation(x,z-2,false)-p.y)>2.4f)continue;
                        if(Physics.Raycast(p+Vector3.up*18,Vector3.down,out var soil,36,1<<TerrainLayer))
                        {
                            if(soil.normal.y<.58f)continue;
                            crown.y+=soil.point.y-p.y;
                            p.y=soil.point.y;
                        }
                    }
                    bark.Pole(p-Vector3.up*3,crown,h*.052f,h*.017f,trunk,5);
                    if(fir)Needles(leaves,p,h,snow?C(0x205372):leaf,snow,5);
                    else for(int arm=0;arm<4;arm++)
                    {
                        Vector3 q=crown+Ring(arm*2.4f+x)*(h*.185f)+V(0,arm*h*.073f,0);
                        bark.Pole(crown-V(0,.27f*h,0),q,h*.025f,.04f,trunk,4);
                        leaves.Oval(q,V(.245f,.21f,.24f)*h,leaf*(.74f+arm*.14f),6,3,.31f,.6f);
                    }
                    count++;
                }
            }
            if(count==0)continue;
            bark.Finish("Branches",root,paint,true,false).gameObject.layer=6;
            leaves.Finish("Woodland canopy",root,paint,false,false).gameObject.layer=6;
        }
    }
    static void Needles(BayMesh b,Vector3 p,float h,Color leaf,bool snow,int layers)
    {
        for(int k=0;k<layers;k++)
        {
            float f=k/(float)layers;
            float w=h*(.245f-.16f*f);
            var root=p+V(0,h*(.32f+f*.59f),0);
            int n=8;
            for(int i=0;i<n;i++)
            {
                float theta=2*PI*i/n+p.z+k;
                var outwards=Ring(theta);
                float length=w*(.92f+.24f*Sin(13.8f*i+22*k+p.x));
                Vector3 edge=root+outwards*length-Vector3.up*w*(.16f+.23f*Cos(theta*5));
                Vector3 a=root+Ring(theta-.68f)*w*.51f,bend=root+Ring(theta+.68f)*w*.58f;
                var peak=root+Vector3.up*h*(.33f-.13f*f);
                Color tone=leaf*(.79f+f*.47f+.16f*Sin(i*6.7f+k));
                b.Face(peak,a,edge,bend,tone);
                if(snow)b.Face(peak+V(0,.16f,0),Vector3.Lerp(a,peak,.25f)+V(0,.13f,0),
                    Vector3.Lerp(edge,peak,.19f)+V(0,.13f,0),Vector3.Lerp(bend,peak,.25f)+V(0,.13f,0),C(0xeff9ff));
            }
        }
    }
}
