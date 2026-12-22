using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    internal Material OrchardPaint=>aurelia.OrchardMaterial;
    internal static void OrchardSprig(BayMesh mesh,Vector3 p,int j)
    {
        for(int k=0;k<8;k++){
            float u=k*2.4f+j;
            var t=p+Ring(u)*.276f+Vector3.up*(.214f+.143f*Cos(2*u));
            mesh.surface=FinishID.Oak;
            mesh.Pole(p,t,.021f,.008f,C(0x77533b),5);
            BellTown.Spray(mesh,t,.355f,C(0x89a94b)*(.87f+.19f*Sin(3*u)),u,14);
        }
        mesh.surface=FinishID.Oak;
    }

    sealed partial class BellTown
    {
        internal Material OrchardMaterial=>paint;
        // Forks carry small terminal rosettes. The narrow shaded leaf at a
        // twig's root moves less than the warm outer blades above it.
        internal static void Spray(BayMesh b,Vector3 p,float reach,Color c,float phase,int count)
        {
            var restore=b.surface;
            b.surface=FinishID.Leaf;
            for(int k=0;k<count;k++){
                float a=phase+k*2.39996f, variation=Cos(k*5.27f+phase);
                var ray=(Ring(a)*(.99f-.21f*Abs(variation))+Up(.12f+.78f*variation))*reach;
                float width=.202f+.061f*Sin(a*3.1f);
                var tint=Color.Lerp(c*.58f,c*1.13f,.56f+.44f*variation);
                tint.g+=.033f*Sin(a*27.6f);
                if(k%3==0 && reach>.37f)MapleSprig(b,p,ray,reach*width,tint,a);
                else Blade(b,p,ray,reach*width,tint,.56f+.28f*Cos(a),Up(.8f)+Ring(a+1.66f)*.62f);
            }
            b.surface=restore;
        }

        static void MapleSprig(BayMesh b,Vector3 p,Vector3 ray,float w,Color col,float phase)
        {
            var a=Vector3.Cross(ray,Up(1)+Ring(phase+.28f)*.32f).normalized;
            var n=Vector3.Cross(a,ray).normalized;
            float breeze=.64f+.24f*Sin(phase*3.1f);
            int k=b.Point(p,n,col*.56f,.17f);
            b.Point(p+.52f*ray+.316f*n*w,n,col,breeze*.78f);
            for(int s=1;s>=-1;s-=2){
                var face=(n+a*s*.53f).normalized;
                b.Point(p+ray*.398f+a*(s*w),face,col*.82f,breeze*.64f);
                b.Point(p+ray*.519f+a*(s*w*.57f),face,col,breeze*.77f);
                b.Point(p+ray*.798f+a*(s*w*1.051f),face,col*1.13f,breeze*.93f);
                b.Point(p+ray*.714f+a*(s*w*.36f),face,col*1.02f,breeze*.88f);
            }
            b.Point(p+ray,n,col*1.09f,breeze);
            b.Tri(k,k+2,k+1);b.Tri(k+2,k+3,k+1);b.Tri(k+3,k+4,k+1);
            b.Tri(k+4,k+5,k+1);b.Tri(k+5,k+10,k+1);
            b.Tri(k,k+1,k+6);b.Tri(k+1,k+7,k+6);b.Tri(k+1,k+8,k+7);
            b.Tri(k+1,k+9,k+8);b.Tri(k+1,k+10,k+9);
        }

        static void Maple(BayMesh b,Vector3 fork,Vector3 tip,Vector3 dir,float height,Color shade,Color sun,int limb)
        {
            float u=height*.125f;
            b.surface=FinishID.Oak;
            for(int j=0;j<5;j++){
                float a=limb+2.4f*j;
                var d=Ring(a);
                var basePoint=Vector3.Lerp(fork,tip,j==0?.55f:j<3?.84f:1);
                var elbow=basePoint+(d*.55f+dir*.19f+Up(.23f+.32f*Sin(a*3.1f)))*u;
                var bud=elbow+(d*.48f+Up(.41f))*u;
                var c=Color.Lerp(shade,sun,.54f+.4f*Sin(a*2.3f));
                b.Pole(basePoint,elbow,.075f*u,.043f*u,C(0x734730),6);
                b.Pole(elbow,bud,.046f*u,.021f*u,C(0x8d6344),5);
                for(int k=0;k<6;k++){
                    float v=a+2.41f*k;
                    var node=Vector3.Lerp(elbow,bud,.15f*k);
                    var end=node+(Ring(v)*.433f+Up(.163f+.417f*Sin(v*3.32f)))*u;
                    b.Pole(node,end,.019f*u,.007f*u,C(0x845635),4);
                    Spray(b,end,(.52f+.117f*Cos(v))*u,c*(.98f+.18f*Cos(v)),v,12);
                }
            }
            b.surface=FinishID.Auto;
        }

        static void RootFlare(BayMesh b,Vector3 p,Vector3 fork,float height)
        {
            var a=Vector3.Lerp(p,fork,.33f);
            b.surface=FinishID.Oak;
            for(int i=0;i<11;i++){
                var d=Ring(2*PI*i/11);
                var exposed=p+d*(height*(.067f+.008f*Cos(i*1.4f)))+Up(.495f);
                b.Pole(exposed,a+Up(.2f),height*.017f,height*.024f,C(0x514031),6);
                b.Pole(exposed,p+d*height*.142f+Up(.242f),height*.019f,.059f,C(0x664333),5);
            }
            for(int j=0;j<16;j++){
                var d=Ring(j*PI/8);
                var bas=p+Up(.431f)+d*height*.062f;
                var top=Vector3.Lerp(p,fork,.43f+.32f*Sin(j*2.11f))+d*(height*.048f);
                b.Pole(bas,top,.051f,.014f,j%3==0?C(0x513328):C(0x68402c),5);
            }
            // Old pollarding scar visible in the younger bridge photograph.
            if(p.x<0 && p.z< -369){
                var scar=Vector3.Lerp(p,fork,.465f)+V(.46f,0,-.136f);
                b.Pole(scar-V(.13f,.08f,0),scar+V(.086f,.16f,0),.203f,.138f,C(0x4e3421),10);
                b.Pole(scar+V(.083f,.16f,0),scar+V(.092f,.17f,0),.113f,.099f,C(0xb88f66),10);
            }
            b.surface=FinishID.Auto;
        }
    }
}
