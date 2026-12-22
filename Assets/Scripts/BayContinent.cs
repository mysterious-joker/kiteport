using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// All climates share one height field, sea level and coordinate system. The
// increased sampling density in the home bay preserves existing saved plots.
public sealed partial class BayIsland
{
    public const int Horizon=2024;
    const int TerrainLayer=3;
    static float Range(float v,float lo,float hi,float shoulder)=>1-Line(Max(lo-v,v-hi),0,shoulder);
    static float Patch(float x,float z,float a,float b,float c,float d,float w)=>
        Range(x,a,b,w)*Range(z,c,d,w);
    static float Tide(float x,float z)=>Max(Abs(x),Abs(z));
    public static float Height(float x,float z)=>Elevation(x,z,true);
    static float Elevation(float x,float z,bool settled)
    {
        float r=Tide(x,z);
        if(r<=Extent)
        {
            float local=HomeHeight(x,z);
            if(r>=108 && Abs(z+20)<34)
                local=Lerp(local,5,Line(Abs(x),107,118)*Range(z,-30,-10,10));
            return settled?BayBridgeGrade(x,z,local):local;
        }
        float n=PerlinNoise(x*.0041f+22,z*.0041f+12);
        float k=PerlinNoise(x*.019f+8,z*.019f+12);
        float ridge=1-Abs(PerlinNoise(x*.007f+19,z*.007f+9)*2-1);
        float w=PerlinNoise(x*.045f+51,z*.045f+12);
        float rolling=11+36*(n-.5f)+10*(k-.5f)+4*(w-.5f);
        float peaks=(.32f+.68f*ridge*ridge)*(.57f+.6f*n)+.12f*(k-.5f)+.066f*(w-.5f);
        float inland=rolling;
        float snow=Line(z,820,900);
        float high=Line(-z,495,1175)*Line(x,240,820);
        float dunes=6+14*Pow(.5f+.5f*Sin(.076f*x+.026f*z+6*n+1.4f*k),1.8f)+5*k;
        inland=Lerp(inland,dunes,Line(x,270,370)*Line(z,-410,220)*(1-snow));
        inland+=peaks*(85*Mound(x+410,z+278,205)+142*Mound(x+1160,z-340,240)
            +84*Mound(x-1180,z-376,198)+90*Mound(x+1490,z-1150,340));
        inland=Lerp(inland,32+peaks*(22+175*Line(Abs(x-620),214,580)+146*Line(z,1400,1740)),snow);
        inland=Lerp(inland,45+high*125+peaks*161,high);
        inland+=peaks*100*Mound(x+109,z+985,315);
        inland=Lerp(inland,5,Patch(x,z,-1680,-678,-1122,3,43));
        inland=Lerp(inland,5,Patch(x,z,-700,167,409,740,65));
        inland=Lerp(inland,7,Patch(x,z,403,878,449,746,54));
        inland=Lerp(inland,32,Patch(x,z,375,925,1030,1516,74));
        inland=Lerp(inland,215,Patch(x,z,890,1275,-1305,-1006,98));
        // Outlying settlements and a hanging valley beneath the celestial bridge.
        inland=Lerp(inland,14,Patch(x,z,-1510,-1200,490,710,52));
        inland=Lerp(inland,16,Patch(x,z,-1460,-1100,-1560,-1260,60));
        inland=Lerp(inland,9,Patch(x,z,1150,1410,24,255,46));
        inland=Lerp(inland,9,Patch(x,z,-540,-330,-865,-656,64));
        inland=Lerp(inland,12,Patch(x,z,300,603,-914,-676,52));
        inland=Lerp(inland,68+38*peaks,Patch(x,z,1000,1220,-966,-812,40));
        float crater=Sqrt((x-1440)*(x-1440)+(z+255)*(z+255));
        inland=Lerp(inland,42+peaks*146*Line(crater,28,175),1-Line(crater,165,360));
        inland=Lerp(inland,4+2*k,Patch(x,z,530,700,752,1040,55)*(1-Line(z,787,1010)));
        // The meltwater channel runs down into the inland sea.
        float river=Abs(x-268-14*Sin(z*.016f));
        inland=Lerp(inland,-10+16*Line(river,23,39),Range(z,175,834,80)*(1-Line(river,40,92)));
        inland=Lerp(inland,-4+9*Line(Abs(x+72),6,10),Range(z,383,685,25)*Range(x,-86,-58,8));
        float oasis=Sqrt((x-1026)*(x-1026)+1.76f*(z-523)*(z-523))+5*k;
        inland=Lerp(inland,-4+9*Line(oasis,31,49),1-Line(oasis,48,93));
        float west=Patch(x,z,-643,-327,115,406,76);
        float gulf=Patch(x,z,-624,-355,175,354,52);
        float depth=Min(1,Line(-x,100,390)+Line(z,195,340));
        float bed=-5-35*depth*(.72f+.39f*n)-2*w;
        float estuary=Patch(x,z,-586,323,206,271,77);
        float coast=Min(1790-Abs(x),1790-Abs(z))+(n-.5f)*202+(k-.5f)*32;
        float h=Min(inland,Lerp(bed,366,Line(coast,-54,80)));
        h=Lerp(h,bed,Max(estuary,west));
        h=Lerp(h,-38,gulf);
        if(x< -300 && x> -680) h=Lerp(h,-38+43*Line(z,392,470),Range(x,-640,-340,40)*Range(z,390,470,39));
        // A navigable tidal cut joins Bronze Strait to the western ocean.
        float cut=Abs(z-202-16*Sin((x+740)*.013f));
        h=Lerp(h,-21+26*Line(cut,25,39),Range(x,-1790,-642,46)*(1-Line(cut,39,63)));
        h=Lerp(h,3,Patch(x,z,-1224,-1096,241,329,17));
        h=Lerp(h,Clamp((z-234)*.41f,-19,3),Patch(x,z,-1183,-1137,202,243,10));
        h-=45*Mound(x+606,z-245,34);
        if(x< -1680 && z<0 && z> -1120)h=Lerp(5,bed,Line(-x,1680,1750));
        h=Lerp(-3.8f,h,Line(r,184,224));
        // Cut roads into high ground. Leave waterways open below the viaducts.
        if(x>420 && x<600 && z>366 && z<451)
        {
            float knoll=Mound(x-519,(z-413)*2.16f,80);
            h=Lerp(h,28+10*knoll,Line(knoll,0,.98f));
        }
        h=Coastline(x,z,h);
        if(settled && x> -676 && x< -343 && z>380 && z<484) h=CoveGrade(x,z,h);
        if(settled)h=WinterGrade(x,z,CrossingGrade(x,z,AureliaGrade(x,z,h)));
        h=SkyValleys(x,z,h);
        RouteGrade(ref h,x,z);
        if(settled && x>165 && x<296 && z> -494 && z< -354)h=MillBank(x,z,h);
        if(settled && x>488 && x<603 && z> -829 && z< -707) h=GladeGrade(x,z,h);
        if(x>552 && x<697 && z>501 && z<670)
        {
            // Excavate below the floor inside the solid pyramid. Outside
            // this volume keep the normal world terrain.
            float cavity=Patch(x,z,585,654,517,619,16);
            h=Lerp(h,-20,cavity);
            // Keep the excavated rock below the crypts, including the far
            // corners of the third storey. Preserve the surface at the south gate.
            h=Lerp(h,-44,Patch(x,z,577,683,604,655,10));
        }
        return settled?BayBridgeGrade(x,z,h):h;
    }

    static Color GroundTone(float x,float z,float h,float steep)
    {
        float p=PerlinNoise(x*.032f+12,z*.032f+33);
        float m=PerlinNoise(x*.0064f+14,z*.0064f+6);
        float t=.59f*p+.41f*m;
        if(x>=171 && x<=297 && z> -492 && z< -356){
            var baseTone=Color.Lerp(C(0x355339),C(0xb5ba62),Line(t,.32f,.74f));
            float path=Min(Abs(z+403),Min(Abs(x-210),Abs(x-234)));
            path=Min(path,Abs(x-238)*.78f);
            baseTone=Color.Lerp(baseTone,C(0xa88758),.8f*(1-Line(path,1,3.9f)));
            return Color.Lerp(C(0x3c4841),baseTone,Line(h,5.82f,6.99f));
        }
        Color rock=Color.Lerp(C(0x484251),C(0xa9937e),t);
        Color dirt=Color.Lerp(C(0x286340),C(0xb0bf59),t);
        if(z>848)
        {
            dirt=Color.Lerp(C(0x84bcdd),C(0xffffff),p+.13f);rock=C(0x6493af);
            if(h<32 && x>195 && x<343 && z>1421 && z<1518)
                dirt=Color.Lerp(Color.Lerp(C(0x164071),C(0x3591b8),p),dirt,Line(h,27,32));
        }
        else if(x>295 && z> -370)
        {
            dirt=Color.Lerp(C(0xcd7330),C(0xffde82),p*.48f+.35f*m+.18f*Sin(x*.35f+5*m+z*.1f));
            rock=C(0x994231);
            if(Abs(x-268-14*Sin(.016f*z))<67 || (x>968 && x<1088 && z>470 && z<580))
                dirt=Color.Lerp(C(0x40914a),dirt,Clamp01(h*.12f));
        }
        else if(z>395 && x<170 && x> -700) dirt=Color.Lerp(C(0xc59958),C(0xf2cf8e),t);
        else if(x>790 && z< -700) dirt=Color.Lerp(C(0x236257),C(0xb2dc8c),t);
        else if(x< -676 && x> -1682 && z<3 && z> -1123)dirt=C(0x717876);
        else if(z< -1130 && x< -700)dirt=Color.Lerp(C(0xac913d),C(0xffc464),p);
        if(x>905 && x<1400 && z< -433 && z> -842){
            float volcanic=Patch(x,z,966,1350,-727,-490,48);
            dirt=Color.Lerp(dirt,Color.Lerp(C(0x4c4148),C(0xbb804a),p*.6f+m*.3f),volcanic);
            rock=Color.Lerp(rock,C(0x4d3941),volcanic);
        }
        if(x>1190 && z< -55 && z> -501)dirt=Color.Lerp(C(0x30283a),C(0x804032),t);
        if(x< -1645 && z> -1100 && z< -30)dirt=Color.Lerp(C(0xf3bb76),C(0xffefba),p);
        if(h<1.8f)dirt=Color.Lerp(C(0xe7bd7d),dirt,Line(h,.5f,1.8f));
        if(h< -1)dirt=Color.Lerp(C(0x133d59),C(0x63c2a7),p);
        if(x> -676 && x< -343 && z>380 && z<484) dirt=CoveTone(x,z,h,dirt);
        // Rainforest floor: a sheltered green pool grades into wet silt,
        // upper fern beds and the openings worn into the settlement.
        if(x>364 && x<730 && z> -936 && z< -644){
            float forest=Patch(x,z,405,684,-891,-691,39);
            float d=PerlinNoise(x*.109f,z*.109f+167);
            float light=Line(.52f*t+.48f*d,.21f,.78f);
            var colour=Color.Lerp(C(0x23493c),C(0x9ba64f),light);
            var wet=Color.Lerp(C(0x3b4541),C(0x7b7444),light);
            var sand=Color.Lerp(C(0xa76c43),C(0xf2cd89),light);
            float cove=Patch(x,z,533,547,-761,-749,8);
            var silt=Color.Lerp(wet,sand,Max(cove,Line(p,.38f,.63f)));
            colour=Color.Lerp(silt,colour,Line(h,.3f+cove,2.2f+1.6f*d));
            colour=Color.Lerp(C(0x174e47),colour,Line(h,-2,.24f));
            float town=(1-Line(Abs(x-453+.72f*Sin(.13f*z)),.5f,5))*Range(z,-877,-800,8);
            float river=(1-Line(Abs(z+768),.5f,4.6f))*Range(x,483,587,10);
            colour=Color.Lerp(colour,C(0xb08a55),Max(town,river)*Line(h,1,4));
            dirt=Color.Lerp(dirt,colour,forest);
            rock=Color.Lerp(rock,wet,forest);
        }
        return Color.Lerp(dirt,rock,Line(steep,.19f,.48f));
    }

    public Texture2D seaChart;
    void Continent()
    {
        const int rows=40,n=22*rows;
        const float step=184f/rows;
        var h=new float[n+3,n+3];
        var depths=new byte[(n+1)*(n+1)];
        for(int j=0;j<=n+2;j++)
        for(int i=0;i<=n+2;i++) h[i,j]=Height((i-1)*step-Horizon,(j-1)*step-Horizon);
        for(int j=0;j<=n;j++)
        for(int i=0;i<=n;i++)
            depths[j*(n+1)+i]=DryVault(V(i*step-Horizon,0,j*step-Horizon))?(byte)0:(byte)RoundToInt(255*Clamp01((1-h[i+1,j+1])/9));
        seaChart=new Texture2D(n+1,n+1,TextureFormat.R8,false,true){wrapMode=TextureWrapMode.Clamp};
        seaChart.LoadRawTextureData(depths);seaChart.Apply(false,true);
        Shader.SetGlobalTexture("_ContinentalDepth",seaChart);
        Shader.SetGlobalFloat("_ContinentalScale",1/(step*(n+1)));

        // Replace the first coarse cell outside Fernwake with a graded strip.
        // Both resolutions use the exact positions of their existing edge vertices.
        const int lo=n/2-rows, hi=n/2+rows;
        bool BorderCell(int i,int j)=>
            ((i==lo || i==hi+1) && j>lo && j<=hi) ||
            ((j==lo || j==hi+1) && i>lo && i<=hi);
        for(int y=0;y<n;y+=rows)
        for(int x=0;x<n;x+=rows)
        {
            if(x>=lo && x<hi && y>=lo && y<hi)continue;
            var mesh=new BayMesh();
            bool dry=false;
            for(int j=y;j<=y+rows;j++)
            for(int i=x;i<=x+rows;i++)
            {
                float px=i*step-Horizon,pz=j*step-Horizon,level=h[i+1,j+1];
                var normal=V(h[i,j+1]-h[i+2,j+1],2*step,h[i+1,j]-h[i+1,j+2]).normalized;
                var k=mesh.Point(V(px,level,pz),normal,GroundTone(px,pz,level,1-normal.y));
                dry|=level> -1;
                // The castle provides its own deck and cellar floors. Cull whole
                // 4.6 m quads here and lap their edges under the masonry skirts.
                if(px> -1381 && px< -1277 && pz>=552 && pz<659 &&
                    Lionwind.Excavated(px-step*.5f,pz-step*.5f))continue;
                if(i>x && j>y && !BorderCell(i,j))mesh.Quad(k-rows-2,k-1,k,k-rows-1);
            }
            var land=mesh.Finish("Continental shelf",root,paint,true,dry);
            land.gameObject.layer=TerrainLayer;
        }
        for(int edge=0;edge<4;edge++)
        {
            bool alongX=edge<2, positive=(edge&1)==0;
            int outer=positive?hi+1:lo-1;
            var seam=new BayMesh();
            float fine=2f*Extent/FineIntervals;
            for(int i=0;i<=FineIntervals;i++)
            {
                float along=i*fine-Extent,cross=positive?Extent:-Extent;
                float a=alongX?along:cross,b=alongX?cross:along;
                float level=Height(a,b);
                Vector3 normal=V(Height(a-fine,b)-Height(a+fine,b),2*fine,Height(a,b-fine)-Height(a,b+fine)).normalized;
                seam.Point(V(a,level,b),normal,GroundTone(a,b,level,1-normal.y));
            }
            for(int k=lo;k<=hi;k++)
            {
                int i=alongX?k:outer,j=alongX?outer:k;
                float a=i*step-Horizon,b=j*step-Horizon,level=h[i+1,j+1];
                Vector3 normal=V(h[i,j+1]-h[i+2,j+1],2*step,h[i+1,j]-h[i+1,j+2]).normalized;
                seam.Point(V(a,level,b),normal,GroundTone(a,b,level,1-normal.y));
            }
            // Connect the next closest pair, preserving upward winding on all sides.
            const int coarseIntervals=hi-lo;
            int u=0,v=0;
            while(u<FineIntervals || v<coarseIntervals)
            {
                int a=u,b=FineIntervals+1+v;
                int c=v==coarseIntervals || (u<FineIntervals && (2*u+1)*coarseIntervals<=(2*v+1)*FineIntervals)
                    ?++u:FineIntervals+1+(++v);
                if(alongX==positive)seam.Tri(a,b,c);else seam.Tri(a,c,b);
            }
            seam.Finish("Fernwake shoreline transition",root,paint,true).gameObject.layer=TerrainLayer;
        }
        Highways();
        Empires(); Realms(); Metro();
        Crossroads();
        aurelia=new BellTown(root,paint);
        cove=new SoundingCove(root);
    }
}
