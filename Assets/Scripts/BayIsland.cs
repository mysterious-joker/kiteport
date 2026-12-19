using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// Coordinates in metres. Sea level is zero. The trail, shoreline and building plots all
// use this same surface, so a saved placement doesn't depend on rendering detail.
public sealed partial class BayIsland
{
    public readonly Transform root;
    public readonly Material paint;
    public Transform ferryman, ferry;
    Transform large, small, airship;
    readonly Transform[] birds = new Transform[9];
    readonly Transform[] mist = new Transform[24];
    readonly System.Random rng = new(201226);
    float R(float a=0, float b=1) => Lerp(a,b,(float)rng.NextDouble());
    public static readonly Vector3 Spawn = Ground(0,-16);
    public static readonly Vector3 Pier = V(-2.6f,1.02f,5.6f);
    public static readonly Vector3 FarPier = V(16.9f,1.02f,24.1f);
    public static readonly Vector3 Mooring = V(.95f,0,5.6f);
    public static readonly Vector3 FarMooring = V(12.04f,0,24.1f);
    public static readonly Vector3[] Stations = {
        Pier, Ground(26,34), Ground(-24,19), Ground(13,-29)
    };
    public static readonly string[] Names = {"Otter Pier","Clocktower Gardens","Fern Falls","Hearth Meadow"};
    public static float Trail(float z) => -1.3f-1.3f*Cos(z*PI/16);
    static float Line(float value, float min, float max) => SmoothStep(0,1,InverseLerp(min,max,value));
    static float Mound(float x,float z,float radius) => Clamp01(1-(x*x+z*z)/(radius*radius));
    public static float Height(float x,float z)
    {
        float west=(-x-20-3.4f*Sin(.16f*z)-.012f*(z-19)*(z-19))*.51f;
        float east=(x-17.2f-2.1f*Sin(.24f*z)-.009f*(z-23)*(z-23))*.46f;
        float shore=.81f-.30f*z+.37f*Sin(x*.46f+1.3f);
        float coast=Max(shore,Max(west,east));
        float h=Min(coast,6.5f);
        float wild=Line(Abs(x),9,32);
        float hills=1.35f*Sin(.18f*x+.3f)*Sin(.25f*z)+3.6f*PerlinNoise(.062f*x+11,.061f*z+22)-1.1f;
        h+=wild*Line(h,1,6)*hills;
        h+=8*Mound(x+39,z-22,18)+6*Mound(x-36,z-39,17);
        h+=5*Mound(x-11,z+58,22)+8*Mound(x+24,z+61,26);
        float shoreLimit=Min(71-Sqrt(x*x+.88f*z*z),62-z+Sin(x*.28f)*3);
        h=Min(h,shoreLimit*.68f);
        float lawns=Line(z,-50,-43)*(1-Line(z,-22,-17))*(1-Line(Abs(x),31,44));
        h=Lerp(h,6.5f,lawns);
        // A shallow sandbank under the herd with a deeper channel for the ferry.
        float bank=Sqrt((x+.7f)*(x+.7f)+1.26f*(z-23)*(z-23))+.68f*Sin(.61f*x+.34f*z)+.36f*Cos(.79f*z);
        h=Max(h,-.62f-3.2f*Line(bank,8.3f,12.12f));
        return Max(-3.8f,h)+.08f*Sin(x*.62f)*Sin(z*.74f)*(1-lawns);
    }

    public static Vector3 Ground(float x,float z) => V(x,Height(x,z),z);
    public static string District(Vector3 p)
    {
        if (p.z < -21 && p.z > -44 && Abs(p.x)<32) return p.x<0 ? "Wildwood Frontier" : "Hearth Meadow";
        if (p.x>17 && p.z>7) return "Clocktower Gardens";
        if (p.x< -18 && p.z>5) return "Fern Falls";
        if (p.z>0 && Abs(p.x)<18) return "Otter Pier";
        return "Fernwake Bay";
    }
    static float PathDistance(float x, float z)
    {
        float main = Max(Abs(x-Trail(z)),z-2);
        float fork = Abs(z+11.8f-2.1f*Sin(.27f*x));
        float east = Max(Abs(x-24.5f-2.6f*Sin(z*.23f)), Max(-z-12,z-37));
        float west = Max(Abs(x+26+1.7f*Cos(z*.23f)),Max(-z-12,z-23));
        float lane = Max(Abs(x-12.6f+1.7f*Sin(.24f*z)),Max(-z-29,z+10));
        return Min(Min(main,fork),Min(east,Min(west,lane)));
    }

    public BayIsland(Transform parent)
    {
        root=new GameObject("Fernwake Bay").transform;
        root.SetParent(parent,false);
        paint=new Material(Resources.Load<Shader>("Island")) { name="Fernwake paint" };
        Terrain();
        Landmarks();
        Village();
        Gardens();
        MakeButterflies();
        Dockside();
        large=BayCreatures.Dinosaur(root,1);
        small=BayCreatures.Dinosaur(root,.48f);
        Tick(0);
    }

    void Terrain()
    {
        BayMesh land=new();
        const int n=280;
        float step=156f/n;
        // Bake the actual seabed while building the land. One byte per vertex
        // gives the shallows a stable coastline even at grazing camera angles.
        var depths=new byte[(n+1)*(n+1)];
        for(int j=0;j<=n;j++)
        for(int i=0;i<=n;i++)
        {
            float x=i*step-78,z=j*step-78;
            var p=Ground(x,z);
            depths[j*(n+1)+i]=(byte)RoundToInt(255*Clamp01((1-p.y)/5));
            Vector3 normal=V(Height(x-.28f,z)-Height(x+.28f,z),.56f,Height(x,z-.28f)-Height(x,z+.28f)).normalized;
            float brush=PerlinNoise(110+x*.37f,70+z*.37f);
            float patch=PerlinNoise(34+x*.104f,14+z*.104f);
            Color turf=Color.Lerp(C(0x53965a),C(0xadd956),patch*.95f+brush*.24f);
            Color sand=Color.Lerp(C(0xd39557),C(0xffdc92),brush*.74f+patch*.35f);
            Color col=Color.Lerp(sand,turf,Line(p.y+brush*.58f,1.08f,1.62f));
            col=Color.Lerp(sand,col,Line(PathDistance(x,z)+brush*.44f,1.22f,1.87f));
            int k=land.Point(p,normal,col*R(.977f,1.023f));
            if (i*j>0) land.Quad(k-n-2,k-1,k,k-n-1);
        }
        land.Finish("Trails and tidal flats",root,paint,true);
        var water=new BayMesh();
        water.Face(V(-390,0,-390),V(-390,0,390),V(390,0,390),V(390,0,-390),Color.white);
        var bed=new Texture2D(n+1,n+1,TextureFormat.R8,false,true) {
            name="Bay depth", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear
        };
        bed.LoadRawTextureData(depths);
        bed.Apply(false,true);
        var lagoon=new Material(Resources.Load<Shader>("Lagoon"));
        lagoon.SetTexture("_BayDepth",bed);
        lagoon.SetFloat("_BedScale",1/(step*(n+1)));
        water.Finish("Lagoon",root,lagoon,false,false);
    }

    public static void Block(Transform parent,Vector3 center,Vector3 dim,Quaternion orientation = default)
    {
        var t=new GameObject("Solid").transform;
        t.SetParent(parent,false); t.localPosition=center;
        if(!orientation.Equals(default(Quaternion))) t.localRotation=orientation;
        t.gameObject.AddComponent<BoxCollider>().size=dim;
    }

    void Landmarks()
    {
        BayMesh rock=new(),forests=new(), distant=new();
        // Far shore painted in several rows of graduating blue to retain the sense of depth.
        for(int i=0;i<58;i++)
        {
            float a=i*2*PI/58,d=R(117,211),h=R(14,49);
            var pt=Ring(a)*d;
            distant.Oval(pt-Vector3.up*6,V(R(20,43),h,R(20,40)),Color.Lerp(C(0x629097),C(0x6994bb),i%4*.27f),13,9,.28f);
            if(h>42) distant.Oval(pt+Vector3.up*(h*.79f-5), V(12,h*.22f,11),C(0xcedee4),10,6,.19f);
        }
        distant.Finish("Distant islands",root,paint,false,false);

        // Arch out at sea. Overlapping, tilted rock strata keep an open window underneath.
        for (int i=0;i<=22;i++)
        {
            float a=PI*i/22;
            Vector3 p=V(-5+18.5f*Cos(a),.44f+19*Sin(a),68+Sin(a*4)*1.4f);
            float rx=R(3.4f,5.1f),ry=R(3.3f,4.35f);
            rock.Oval(p,V(rx,ry,5.5f),Color.Lerp(C(0x716e6c),C(0xad9981),R()),8,6,.21f);
            if(i>1 && i<21)
            {
                rock.Oval(p+Vector3.up*(ry*.78f),V(rx,1.07f,5.4f),C(0x709e3c),10,5,.24f);
                if(i%2==0) Pine(forests,p+Vector3.up*ry,R(1.5f,4.4f));
                for(int k=0;k<5;k++)
                {
                    Vector3 top=p+V(R(-2,2),ry*.73f,-4.6f);
                    forests.Pole(top,top+V(-.2f,-R(1,4.3f),0),R(.12f,.31f),.025f,C(0x457843),5);
                }
            }
        }
        // The twin falls and fern bluff are visible from the overlook.
        for(int i=0;i<18;i++)
        {
            float h=R(12,18);
            Vector3 p=V(-47+i*2.08f,0,44+Sin(.6f*i)*2.6f);
            rock.Oval(p+Vector3.up*2,V(5.35f,h,7.7f),Color.Lerp(C(0x655f5a),C(0xa49482),R()),9,7,.21f);
            rock.Oval(p+Vector3.up*(1+h),V(5.3f,1.85f,6),C(0x5b993f),9,5,.15f);
            Pine(forests,p+Vector3.up*(2+h),R(4,13));
        }
        for(int i=0;i<27;i++)
        {
            float x=R(-39,-17),z=R(27,45);
            if (x< -28 && z<35) continue;
            var size=V(R(1.1f,3),R(1,5),R(2.4f,4.4f));
            Vector3 p=Ground(x,z);
            rock.Oval(p,size,C(0x8d8071),8,5,.25f);
        }
        for(int i=0;i<2;i++)
        {
            var top=V(-19.6f+i*6.2f,16.1f+i*1.5f,36.4f+i*.3f);
            for(int j=0;j<19;j++)
            {
                var a=top+V((j-9)*.195f,R(.0f,.7f),R(-.35f,.34f));
                var b=V(a.x+R(-.2f,.2f),0,30.8f+R(-.65f,.65f));
                Color c=Color.Lerp(C(0x6fe1ed),C(0xf3ffff),R());
                rock.Pole(a,Vector3.Lerp(a,b,.26f)+Vector3.forward*1.05f,.29f,.22f,c,6);
                rock.Pole(Vector3.Lerp(a,b,.26f)+Vector3.forward*1.05f,b,.22f,.24f,c,6);
            }
        }
        // Mossy ledges and trailing vines break up the sheer river bluff.
        for(int i=0;i<10;i++)
        {
            float y=i*1.46f;
            var ledge=V(-7.9f-.28f*i+1.04f*Sin(i*3.72f),y,35.6f+.26f*i);
            float w=3.51f+.89f*Cos(4*i);
            rock.Oval(ledge,V(w,2.42f,3.6f),Color.Lerp(C(0x67625d),C(0xbd936d),.5f+.36f*Sin(1.4f*i)),10,5,.23f);
            if(i!=1 && i!=5 && i!=8) continue;
            var soil=ledge+Vector3.up*1.8f;
            rock.Oval(soil,V(w,.84f,3.8f),C(0x69a440),10,6,.15f);
            for(int j=0;j<13;j++)
            {
                var rim=soil+Vector3.Scale(Ring(1.82f+.18f*j),V(w,0,3.72f));
                float drop=1.66f+1.1f*Sin(j*18+i);
                forests.Pole(rim,rim+V(.18f,-drop,-.16f),.19f,.033f,C(0x3f8740),6);
                forests.Oval(rim+Vector3.up*.22f,V(.58f,.5f,.65f),C(0x86be36),8,5,.21f,.39f);
            }
        }
        rock.Finish("Sandstone arch and twin falls",root,paint);
        forests.Finish("Hanging gardens",root,paint,false,false);
        var cloud=new BayMesh();
        cloud.Oval(Vector3.zero,V(1,.64f,.94f),C(0xe6fffc),8,5,.13f);
        mist[0]=cloud.Finish("Spray",root,paint,false,false);
        for(int i=1;i<mist.Length;i++) mist[i]=Object.Instantiate(mist[0],root);
        var gull=new BayMesh();
        for(int s=-1;s<=1;s+=2)
        {
            var shoulder=V(s*.33f,.13f,.02f);
            gull.Pole(Vector3.zero,shoulder,.066f,.064f,C(0xfffbed),5);
            gull.Pole(shoulder,V(s*.74f,-.055f,-.12f),.064f,.006f,C(0xfffbed),5,C(0x2c5055));
        }
        birds[0]=gull.Finish("Tern",root,paint,false,false);
        for(int i=1;i<birds.Length;i++) birds[i]=Object.Instantiate(birds[0],root);
    }

    public void Tick(float time)
    {
        Flutter(time);
        float a=time*.058f+.80f;
        Vector3 herd=V(-.8f+7.6f*Cos(a),-.65f,24+5.55f*Sin(a));
        Vector3 facing=V(-7.6f*Sin(a),0,5.55f*Cos(a));
        large.SetPositionAndRotation(herd,Quaternion.LookRotation(facing));
        // Follow on the inside of the loop, clear of the adult's swaying tail.
        var calf=herd+V(0,.27f,0)-facing.normalized*5.3f-Vector3.Cross(Vector3.up,facing.normalized)*3.75f;
        small.SetPositionAndRotation(calf,Quaternion.LookRotation(facing));
        airship.position=V(13+36*Sin(.021f*time),24+.65f*Cos(.27f*time),62+18*Cos(.021f*time));
        airship.rotation=Quaternion.Euler(0,74+Sin(time*.021f)*110,Sin(time*.23f)*3);
        for(int i=0;i<birds.Length;i++)
        {
            float b=time*(.12f+i*.006f)+i*.4f;
            birds[i].SetPositionAndRotation(V(15*Cos(b),12+Sin(3*b)+i*.61f,35+12*Sin(b)),Quaternion.Euler(0,-b*Rad2Deg,16*Sin(3*b)));
        }
        for(int i=0;i<mist.Length;i++)
        {
            float age=Repeat(time*.43f+i*.161f,1);
            mist[i].position=V(-19.6f+i%2*6.2f+2*Sin(i*5.9f+age),.12f+1.38f*age,30.6f-age*2+Cos(i*2.7f));
            mist[i].localScale=Vector3.one*(1.13f*Sin(age*PI));
        }
    }
}
