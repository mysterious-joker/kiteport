using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using System.Collections.Generic;

public sealed partial class BayIsland
{
    // Only the upstream elbow crosses the existing stair return. The water
    // shoulder is a cut in the actual walkable mesh with a shallow ford.
    static float Rill(float x)=>-397.5f+3.6f*Sin(.118f*(x-208))+1.71f*Sin(.257f*(x-209));
    static float MillBank(float x,float z,float h)
    {
        float field=Patch(x,z,190,271,-468,-379,24);
        if(field<=0)return h;
        float u=Abs(x-224);
        float thicket=Line(u,22,57)*Range(z,-434,-381,13);
        float rim=Line(z,-396,-363);
        float roll=PerlinNoise(.059f*x+46,.067f*z+54);
        float y=7+(rim*6+thicket*8)*(.41f+roll)+.55f*(roll-.5f);
        float flat=Patch(x,z,203,252,-439,-405,6);
        y=Lerp(y,7,flat);
        float d=Abs(z-Rill(x));
        float water=1-Line(d,2.3f,7.4f);
        y=Lerp(y,5.64f+.42f*roll,water*Range(x,173,268,6));
        float junction=Max(Patch(x,z,202,256,-444,-402,2),Range(z,-400,-376,14));
        junction=Max(junction,Range(z,-423,-397,9));
        return Lerp(h,y,field*junction);
    }
    sealed partial class CanopyWalk
    {
        Material bough;
        readonly System.Random wild=new(18119);
        float J(float a,float b)=>a+(float)wild.NextDouble()*(b-a);
        readonly Dictionary<int,Transform> species=new();
        // The four quadrants are Cycles renders of two rowan spray shapes, a
        // bundle of bent grass and a young shuttlecock fern. Vertex normals
        // follow the crown rather than the plane of each small leafy branch.
        static void SprayCard(BayMesh m,Vector3 a,Vector3 along,Vector3 across,Vector3 n,Color c,int type)
        {
            float x=(type%2)*.5f,y=type<2?.5f:0;
            float twist=type>=2?.6f:1;
            var t=across.normalized;
            int j=m.Point(a-across,n,c*.52f,new Vector2(x+.002f,y+.002f),t,.04f);
            m.Point(a+across,n,c*.57f,new Vector2(x+.498f,y+.002f),t,.05f);
            m.Point(a+along+across,n,c,new Vector2(x+.498f,y+.498f),t,twist);
            m.Point(a+along-across,n,c,new Vector2(x+.002f,y+.498f),t,twist*.92f);
            m.Quad(j,j+1,j+2,j+3);
        }
        // Sweep a continuously tapering, fluted bole along a crooked centreline.
        static void Limb(BayMesh m,Vector3 a,Vector3 bend,Vector3 b,float radius,float neck,Color c,int rings=6,int faces=8)
        {
            var axis=(b-a).normalized;
            var basis=Vector3.Cross(axis,Abs(axis.y)<.9f?Vector3.up:Vector3.right).normalized;
            float length=Vector3.Distance(a,b);

            for(int i=0;i<=rings;i++){
                float t=(float)i/rings;
                var p=Vector3.Lerp(Vector3.Lerp(a,bend,t),Vector3.Lerp(bend,b,t),t);
                var forward=Vector3.Lerp(bend-a,b-bend,t).normalized;
                var bitan=Vector3.Cross(forward,basis).normalized;
                basis=Vector3.Cross(bitan,forward).normalized;
                float width=Lerp(neck,radius,Pow(1-t,1.42f));
                for(int j=0;j<=faces;j++){
                    float r=2*PI*j/faces;
                    float groove=Sin(5*r+3*t)+.57f*Sin(9*r-t*2);
                    var dir=basis*Cos(r)+bitan*Sin(r);
                    int k=m.Point(p+dir*width*(1+.103f*groove),(dir+axis*.08f).normalized,
                        c*(.82f+.16f*groove+.12f*t),new Vector2(length*t,r*radius),forward);

                    if(j*i!=0)m.Quad(k-faces-2,k-faces-1,k,k-1);
                }
            }
        }
        void Crown(BayMesh wood,BayMesh leaves,Vector3 baseP,float span,Color hue,int n,bool far)
        {
            var dim=span*.47f;
            for(int k=0;k<n;k++){
                float theta=k*2.4f+J(-.4f,.4f);
                var d=Ring(theta);
                var end=baseP+span*(d*J(.32f,1.03f)+Up(J(-.27f,.57f)));
                if(!far)Limb(wood,baseP,Vector3.Lerp(baseP,end,.56f)-Up(span*.16f),end,.046f*span,.008f*span,C(0x5c5040),2,4);
                float extent=span*(far?1.75f:1.07f);
                for(int j=0;j<(far?3:6);j++){
                    float spin=theta+j*2.37f;
                    var rad=Ring(spin);
                    var normal=(d*.69f+rad*.35f+Up(.95f+J(-.38f,.32f))).normalized;
                    var tip=rad*J(.42f,.98f)+Up(J(-.72f,.97f));
                    var side=Ring(spin+PI*.5f)+Up(J(-.61f,.61f));
                    SprayCard(leaves,end-tip*(extent*.37f),tip*extent,side*extent*.61f,normal,
                        hue*J(.78f,1.3f),j%2);
                }
            }
        }
        Transform Sapling(int kind)
        {
            if(species.TryGetValue(kind,out var template))return template;
            template=new GameObject("Woodland • seed "+kind).transform;
            template.SetParent(root,false);template.gameObject.SetActive(false);
            species[kind]=template;
            var bark=new BayMesh{surface=FinishID.Oak};
            var twigs=new BayMesh{surface=FinishID.Oak};
            var crowns=new BayMesh();var farLeaves=new BayMesh();
            var tone=C(kind switch {1=>0xabbf51,2=>0x447965,3=>0xcf8550,4=>0xffbabc,5=>0xfae3d0,6=>0x75914d,_=>0x719e42});
            var wood=C(kind>=4?0x533832:0x70503a);
            float twist=J(-1,1);
            var lean=V(twist*1.41f,7.5f,.84f);
            Limb(bark,Up(-.65f),V(-twist,4,-.42f),lean,.63f,.185f,wood,9,13);
            for(int k=0;k<6;k++){
                var d=Ring(2.39f*k);
                Limb(bark,Up(1.24f),d*.55f+Up(.165f),d*1.85f-Up(.24f),.347f,.05f,wood,4,7);
            }
            for(int j=0;j<10;j++){
                var d=Ring(j*2.41f+twist);
                float h=3.75f+j*.371f+twist*.45f;
                var a=V(twist*h*(h-3)/24,h,.43f);
                var b=a+d*J(1.38f,3.67f)+Up(J(1.73f,3.45f));
                Limb(bark,a-d*.182f,a+d*1.67f+Up(.37f),b,J(.188f,.315f),.074f,wood,5,7);
                var side=b+Ring(j*2.41f+twist+1.51f)*1.28f+Up(.337f);
                Limb(bark,Vector3.Lerp(a,b,.58f),side-Up(1),side,.118f,.045f,wood,3,6);
                var tint=tone*(.65f+.045f*j);
                Crown(twigs,crowns,b,1.93f,tint,10,false);
                Crown(twigs,crowns,side,1.34f,tint,4,false);
                Crown(bark,farLeaves,b,2.33f,tint,6,true);
            }
            var trunk=bark.Scenery("Trunk and forks",template,surface);
            var near=crowns.Scenery("Sprays",template,bough);
            var far=farLeaves.Scenery("Canopy",template,bough,false,false);
            var levels=template.gameObject.AddComponent<LODGroup>();
            var stem=trunk.GetComponent<Renderer>();
            var sprays=twigs.Scenery("Branchlets",template,surface,false,false).GetComponent<Renderer>();
            levels.SetLODs(new[]{new LOD(.116f,new[]{stem,sprays,near.GetComponent<Renderer>()}),new LOD(.021f,new[]{stem,far.GetComponent<Renderer>()})});
            levels.RecalculateBounds();
            return template;
        }
        void TreeAt(Vector3 p,float height,int kind,bool collide=true)
        {
            var seedling=Object.Instantiate(Sapling(kind),root);
            seedling.SetPositionAndRotation(p,Yaw(J(0,360)));
            seedling.localScale=V(1,J(.83f,1.18f),1)*height*.1f;
            seedling.gameObject.SetActive(true);
            if(collide)Solid(p+Up(height*.194f),V(.067f,.42f,.067f)*height);
        }
        void Tuft(BayMesh m,Vector3 p,float h,Color tone,bool fern)
        {
            float a=J(0,PI);
            for(int i=0;i<(fern?3:2);i++){
                var d=Ring(a+i*1.59f);
                var w=d*h*(fern?.72f:.99f);
                var f=Ring(a+1.57f+i*1.59f)*h*J(-.29f,.29f);
                SprayCard(m,p-Up(.045f),Up(h)+f,w,(Vector3.up+d*.32f).normalized,tone,fern?3:2);
            }
        }
        void MakeSprays()
        {
            bough=new Material(Resources.Load<Shader>("Sprays")){name="Sunlit branch sets",enableInstancing=true};
            bough.SetTexture("_Branches",Resources.Load<Texture2D>("CanopySprays"));
        }
    }
}
