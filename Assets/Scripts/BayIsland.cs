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
    public MeshFilter oceanSurface { get; private set; }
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
    public static readonly Vector3[] Stops = {
        Spawn, Ground(21.13f,16.6f), Ground(13,-29), Ground(-25,16), Ground(-95,-3),
        Ground(0,-67), Ground(85,-2), Ground(23,94), Ground(34,25), Ground(-15,-36)
    };
    public static readonly string[] Places = {"Bay overlook","Harbour market","Hearth Meadow","Fern Falls",
        "Cedar Springs","Blossom River","Sunstone Cape","Starfish Isle","Clocktower Gardens","Wildwood cottage"};
    public static readonly float[] Headings = {0,34,180,-12,0,180,74,0,0,-90};
    public static float Brook(float x)=>-82+6*Sin(x*.064f);
    public const int Extent=184;
    public static float Trail(float z) => -1.3f-1.3f*Cos(z*PI/16);
    static float Line(float value, float min, float max) => SmoothStep(0,1,InverseLerp(min,max,value));
    static float Mound(float x,float z,float radius) => Clamp01(1-(x*x+z*z)/(radius*radius));
    static float HomeHeight(float x,float z)
    {
        float west=(-x-20-3.4f*Sin(.16f*z)-.012f*(z-19)*(z-19))*.51f;
        float east=(x-17.5f-.8f*Sin(.24f*z)-.002f*(z-23)*(z-23))*.46f;
        float shore=.81f-.30f*z+.37f*Sin(x*.46f+1.3f);
        float coast=Max(shore,Max(west,east));
        float h=Min(coast,6.5f);
        float wild=Line(Abs(x),9,32);
        float hills=1.35f*Sin(.18f*x+.3f)*Sin(.25f*z)+3.6f*PerlinNoise(.062f*x+11,.061f*z+22)-1.1f;
        h+=wild*Line(h,1,6)*hills;
        h+=8*Mound(x+39,z-22,18)+6*Mound(x-36,z-39,17);
        h+=5*Mound(x-11,z+58,22)+8*Mound(x+24,z+61,26);
        float radial=Sqrt(x*x+.88f*z*z);
        float shoreLimit=Min(72-radial,62-z+Sin(x*.28f)*3);
        h=Min(h,shoreLimit*.68f);
        // Join neighboring peninsulas directly to the old walking trails.
        float open=1-Line(z,40,66);
        float outer=4.1f+2.4f*Sin(x*.113f+z*.048f)+hills;
        float cedar=Mound(x+96,z-8,55);
        outer+=cedar*(7+7*Sin(x*.071f)*Cos(.112f*z))+10*Mound(x-96,z-18,39);
        float coastedge=139+8*Sin(x*.117f)+6*Sin(z*.14f)-radial;
        outer=Min(outer,.52f*Min(coastedge,63-z+7*Sin(.087f*x)));
        float westside=Line(Abs(x),45,62)*open;
        h=Lerp(h,outer,Max(westside,Line(-z,47,66)));
        if(z< -58)
        {
            float river=Abs(z-Brook(x));
            float slope=Line(river,5.6f,12f);
            h=Min(h,Lerp(-2.35f,7,slope));
            float banks=(1-Line(Abs(x),4,13))*(1-Line(river,15,23));
            h=Lerp(h,Lerp(-2.4f,2.4f,Line(river,5.7f,11)),banks);
        }
        if(x< -55)
        {
            float pool=Sqrt(.8f*(x+95)*(x+95)+(z-8)*(z-8));
            h=Lerp(h,Lerp(-1.34f,1.45f,Line(pool,6,10)),1-Line(pool,21,37));
        }
        if(z>74)
        {
            float isle=Sqrt((x-23)*(x-23)+1.12f*(z-117)*(z-117))+2.2f*Sin(.3f*x)*Sin(.19f*z);
            h=Max(h,Min(2.8f+hills*.55f+6*Mound(x-33,z-127,18),.42f*(31-isle)));
        }
        // A sloping waterfront promenade meets the ferry landing at deck height.
        float town=Line(x,16.45f,19)*(1-Line(x,49,61))*Line(z,-14,-2)*(1-Line(z,54,62));
        float level=2.15f+6.2f*Line(z,30,39);
        float ramp=1.03f+1.12f*Line(x,18,21);
        h=Lerp(h,Lerp(level,ramp,(1-Line(Abs(z-24),1.85f,5f))*(1-Line(x,20,23))),town);
        // Keep the northern tea room level where the museum hill begins.
        h=Lerp(h,2.15f,(1-Line(Abs(x-26.8f),3.76f,5.11f))*(1-Line(Abs(z-28.8f),3.35f,4.6f)));
        // Level thresholds where the museum and inn meet their approach paths.
        h=Lerp(h,8.35f,(1-Line(Abs(x-34),2.6f,5))*Line(z,33,37)*(1-Line(z,48,54)));
        h=Lerp(h,1.45f,Patch(x,z,-100,-90,-16.5f,-8,2));
        float lawns=Line(z,-50,-43)*(1-Line(z,-22,-17))*(1-Line(Abs(x),31,44));
        h=Lerp(h,6.5f,lawns);
        // A shallow sandbank under the herd with a deeper channel for the ferry.
        float bank=Sqrt((x+.7f)*(x+.7f)+1.26f*(z-23)*(z-23))+.68f*Sin(.61f*x+.34f*z)+.36f*Cos(.79f*z);
        h=Max(h,-.62f-3.2f*Line(bank,8.3f,12.12f));
        float bump=.08f*Sin(x*.62f)*Sin(z*.74f)*(1-lawns)*(1-town);
        if(x< -84 && x> -106 && z< -4 && z> -16) bump=0;
        return Max(-3.8f,h)+bump;
    }

    public static Vector3 Ground(float x,float z) => V(x,Height(x,z),z);
    public static string District(Vector3 p)
    {
        if(Tide(p.x,p.z)>140)return Region(p);
        if(p.z>83) return "Starfish Isle";
        if(p.z< -60) return "Blossom River";
        if(p.x< -57) return "Cedar Springs";
        if(p.x>58) return "Sunstone Cape";
        if(p.x>17 && p.x<46 && p.z> -4 && p.z<31) return "Harbour market";
        if (p.z < -21 && p.z > -44 && Abs(p.x)<32) return p.x<0 ? "Wildwood Frontier" : "Hearth Meadow";
        if (p.x>17 && p.z>7) return "Clocktower Gardens";
        if (p.x< -18 && p.z>5) return "Fern Falls";
        if (p.z>0 && Abs(p.x)<18) return "Otter Pier";
        return "Fernwake Bay";
    }
    static float PathDistance(float x, float z)
    {
        float main = Max(Abs(x-Trail(z)),z-2);
        if(z>=BayBridgeNorth && z<BayBridgeNorth+15)
            main=Min(main,Abs(x-BayBridgeX)-1.8f+4*Line(z,BayBridgeNorth+6,BayBridgeNorth+15));
        float fork = Abs(z+11.8f-2.1f*Sin(.27f*x));
        float east=Max(Abs(x-20.7f),Max(-z-12,z-31));
        east=Min(east,Max(Abs(x-31.1f),Max(-z,z-38)));
        east=Min(east,Max(Abs(z-24),Max(18-x,x-34)));
        east=Min(east,Max(Abs(z-7.1f),Max(19-x,x-34)));
        if(z< -42) east=Min(east,Max(Abs(x)-.25f,-z-110));
        if(Abs(x)>22) east=Min(east,Max(Abs(z+11.8f-2.1f*Sin(.27f*x)),Abs(x)-104));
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
        for(int i=0;i<doors.Length;i++) doors[i]=Ground(doors[i].x,doors[i].z);
        Gardens();
        Outlands();
        MakeButterflies();
        Dockside();
        large=BayCreatures.Dinosaur(root,1);
        small=BayCreatures.Dinosaur(root,.48f);
        foreach(var dino in new[]{large,small})
            for(int x=-1;x<=1;x+=2)
            for(int z=-1;z<=1;z+=2)
                Block(dino,V(x,1.5f,1.54f*z),V(.91f,3.21f,1.05f));
        letterforms=new BayMesh();
        Continent();
        Words.SignsReady(letterforms.Finish("Meridian • lettering",root,metroLights,false,false));
        letterforms=null;
        Tick(0);
    }

    const int FineIntervals=460;
    void Terrain()
    {
        const int n=FineIntervals, tileSize=46;
        float step=2f*Extent/n;
        var elevations=new float[n+3,n+3];
        for(int j=-1;j<=n+1;j++)
        for(int i=-1;i<=n+1;i++) elevations[i+1,j+1]=Height(i*step-Extent,j*step-Extent);
        // Bake the actual seabed while building the land. One byte per vertex
        // gives the shallows a stable coastline even at grazing camera angles.
        var depths=new byte[(n+1)*(n+1)];
        // Split the terrain so off-screen regions can skip rendering altogether.
        var shading=new float[(n+1)*(n+1)];
        for(int k=0;k<shading.Length;k++) shading[k]=R(.977f,1.023f);
        for(int z0=0;z0<n;z0+=tileSize)
        for(int x0=0;x0<n;x0+=tileSize)
        {
            BayMesh land=new();
            bool visible=false;
            for(int j=z0;j<=z0+tileSize;j++)
            for(int i=x0;i<=x0+tileSize;i++)
            {
                float x=i*step-Extent,z=j*step-Extent;
                var p=V(x,elevations[i+1,j+1],z);
                depths[j*(n+1)+i]=(byte)RoundToInt(255*Clamp01((1-p.y)/5));
                Vector3 normal=V(elevations[i,j+1]-elevations[i+2,j+1],2*step,elevations[i+1,j]-elevations[i+1,j+2]).normalized;
                float brush=PerlinNoise(110+x*.37f,70+z*.37f);
                float patch=PerlinNoise(34+x*.104f,14+z*.104f);
                Color turf=Color.Lerp(C(0x53965a),C(0xadd956),patch*.95f+brush*.24f);
                if(z < -62) turf=Color.Lerp(C(0x639661),C(0xc8ce75),patch);
                else if(x< -53) turf=Color.Lerp(C(0x295045),C(0x7baf48),patch);
                else if(x>57) turf=Color.Lerp(C(0xca7044),C(0xf9d06e),patch);
                Color sand=Color.Lerp(C(0xd39557),C(0xffdc92),brush*.74f+patch*.35f);
                Color col=Color.Lerp(sand,turf,Line(p.y+brush*.58f,1.08f,1.62f));
                col=Color.Lerp(sand,col,Line(PathDistance(x,z)+brush*.44f,1.22f,1.87f));
                if(x>=19 && x<44 && z>=-2 && z<38 && p.y>1) col=Color.Lerp(C(0xc5a176),C(0xffddad),patch);
                col*=shading[j*(n+1)+i];
                if(Max(Abs(x),Abs(z))>Extent-8)
                    col=Color.Lerp(col,GroundTone(x,z,p.y,1-normal.y),Line(Tide(x,z),Extent-8,Extent));
                int k=land.Point(p,normal,col);
                if(p.y> -3.6f) visible=true;
                if (i>x0 && j>z0) land.Quad(k-tileSize-2,k-1,k,k-tileSize-1);
            }
            land.Finish("Trails and tidal flats",root,paint,true,visible).gameObject.layer=TerrainLayer;
        }
        var water=new BayMesh();
        water.Face(V(-4200,0,-4200),V(-4200,0,4200),V(4200,0,4200),V(4200,0,-4200),Color.white);
        var bed=new Texture2D(n+1,n+1,TextureFormat.R8,false,true) {
            name="Bay depth", wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear
        };
        bed.LoadRawTextureData(depths);
        bed.Apply(false,true);
        var lagoon=new Material(Resources.Load<Shader>("Lagoon"));
        lagoon.SetTexture("_BayDepth",bed);
        lagoon.SetFloat("_BedScale",1/(step*(n+1)));
        oceanSurface=water.Finish("Lagoon",root,lagoon,false,false).GetComponent<MeshFilter>();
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
        BayMesh rock=new(),forests=new();
        // Advance the original island seed so existing foliage stays in place.
        for(int i=0;i<58;i++)
        {
            R(); R();

            R(); R();

        }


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
        var veil=new BayMesh();
        for(int i=0;i<2;i++)
        {
            var top=V(-19.6f+i*6.2f,16.1f+i*1.5f,36.4f+i*.3f);
            for(int j=0;j<19;j++)
            {
                var a=top+V((j-9)*.195f,R(.0f,.7f),R(-.35f,.34f));
                var b=V(a.x+R(-.2f,.2f),0,30.8f+R(-.65f,.65f));
                Color c=Color.Lerp(C(0x6fe1ed),C(0xf3ffff),R());
                veil.Pole(a,Vector3.Lerp(a,b,.26f)+Vector3.forward*1.05f,.29f,.22f,c,6);
                veil.Pole(Vector3.Lerp(a,b,.26f)+Vector3.forward*1.05f,b,.22f,.24f,c,6);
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
        rock.Finish("Sandstone arch and twin falls",root,paint,true);
        forests.Finish("Hanging gardens",root,paint,false,false);
        var spray=new Material(Resources.Load<Shader>("Spray"));
        veil.Finish("Cascade",root,spray,false,false);
        var haze=new Material(spray);
        haze.SetFloat("_Mode",1);
        var cloud=new BayMesh();
        cloud.Oval(Vector3.zero,V(1,.64f,.94f),C(0xe6fffc),8,5,.13f);
        mist[0]=cloud.Finish("Spray",root,haze,false,false);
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
        EmpiresTick(time); RealmsTick(time); MetroTick(time); BeyondTick(time);
        Flutter(time);
        Roam(time);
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
            mist[i].localScale=Vector3.one*(1.84f*Sin(age*PI));
        }
    }
}
