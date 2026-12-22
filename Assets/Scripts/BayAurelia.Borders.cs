using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Each blade has a cambered spine and lighter folded edges. Taper
        // movement into its attachment point to stop stems becoming detached.
        internal static void Blade(BayMesh b,Vector3 p,Vector3 ray,float width,Color col,float wind,Vector3 normal)
        {
            var across=Vector3.Cross(ray,normal).normalized;
            var n=Vector3.Cross(across,ray).normalized;
            var mid=p+ray*.48f+n*(width*.21f);
            var k=b.Point(p,n,col*.64f,wind*.47f);
            b.Point(mid+across*width,n*.91f+across*.36f,col,wind*.81f);
            b.Point(mid+n*width*.32f,n,col*1.12f,wind*.81f);
            b.Point(mid-across*width,n*.91f-across*.36f,col*.86f,wind*.81f);
            b.Point(p+ray,n*.87f+ray.normalized*.44f,col*1.06f,wind);
            b.Tri(k,k+1,k+2);b.Tri(k,k+2,k+3);
            b.Tri(k+1,k+4,k+2);b.Tri(k+2,k+4,k+3);
        }

        // Slightly cupped foliage for the planters at eye height. Two unequal
        // lobes on each side allow the edge to catch light separately from the vein.
        static void SoftLeaf(BayMesh m,Vector3 root,Vector3 ray,float w,Color c,float phase,float wind)
        {
            var across=Vector3.Cross(ray,V(.15f*Sin(phase),1,-.34f)).normalized;
            var n=Vector3.Cross(across,ray).normalized;
            int k=m.Point(root,n,c*.48f,wind*.42f);
            for(int j=0;j<3;j++)
            {
                float a=.207f+j*.283f;
                float width=w*(j==0?.591f:j==1?1f:.711f);
                var center=root+ray*a+n*(w*.77f*Sin(a*PI))+across*(w*.217f*Cos(phase+a*3));
                var q=n*.94f+ray.normalized*(a-.5f);
                m.Point(center+across*width-n*w*.14f,(q+.47f*across).normalized,c*(.69f+.338f*a),wind*(.39f+.58f*a));
                m.Point(center,q.normalized,c*(.81f+.475f*a),wind*(.39f+.58f*a));
                m.Point(center-across*(width*.93f)-n*w*.17f,(q-.36f*across).normalized,c*(.72f+.242f*a),wind*(.39f+.58f*a));
                int t=k+1+j*3;
                if(j==0){m.Tri(k,t,t+1);m.Tri(k,t+1,t+2);}
                else{m.Quad(t-3,t,t+1,t-2);m.Quad(t-2,t+1,t+2,t-1);}
            }
            m.Point(root+ray,(n+ray.normalized*.541f).normalized,c*1.07f,wind);
            m.Tri(k+7,k+10,k+8);m.Tri(k+8,k+10,k+9);
        }

        internal static void Floret(BayMesh b,Vector3 p,Vector3 n,float r,Color col,int petals,float spin)
        {
            var e=Vector3.Cross(n,Vector3.right).normalized;
            var f=Vector3.Cross(n,e);
            for(int i=0;i<petals;i++){
                float a=spin+i*2*PI/petals;
                var u=e*Sin(a)+f*Cos(a);
                var v=e*Cos(a)-f*Sin(a);
                var c=col*(.93f+.1f*Sin(i*4+spin));
                var t=p+r*(u+n*(.25f+.13f*Sin(i*31.1f)));
                var m=t-r*(u*.27f+n*.083f);
                float w=.41f*r;
                int k=b.Point(p,n,c*.5f,.116f);
                b.Point(m-v*w,n+v*.31f,c,.131f);
                b.Point(t-v*w*.53f,n-u*.37f,c*1.11f,.134f);
                b.Point(t+v*w*.53f,n-u*.37f,c*1.19f,.134f);
                b.Point(m+v*w,n-v*.32f,c,.13f);
                b.Point(p+u*(r*.67f)+n*(r*.36f),n,c*1.03f,.13f);
                b.Quad(k,k+1,k+2,k+5);b.Quad(k,k+5,k+3,k+4);
                b.Tri(k+2,k+3,k+5);
            }
            var center=p+n*r*.24f;
            b.Pole(p,center,r*.19f,r*.18f,C(0xe7972e),6,C(0xffce4d));
        }

        void Flowerbox(BayMesh m,Vector3 p,float w,Color petals)
        {
            var restore=m.surface;
            bool florist=petals==jade;
            bool bakery=Abs(p.x-3.45f)<.02f && Abs(p.y-.72f)<.1f;
            m.surface=FinishID.Oak;
            for(int j=0;j<3;j++)m.Box(p+Up((j-1)*.109f),V(w,.105f,.412f),Color.Lerp(oak,cider,.36f+.12f*j));
            m.Box(p+Up(.17f),V(w+.075f,.06f,.452f),C(0xc1865a));
            m.surface=FinishID.Soil;
            m.Box(p+Up(.2f),V(w-.06f,.019f,.365f),C(0x40302b));
            foreach(int s in signs){
                m.surface=FinishID.Iron;
                var strap=p+Vector3.right*(s*w*.425f);
                m.Box(strap,V(.064f,.336f,.43f),ink);
                m.Box(strap+V(0,-.18f,.091f),V(.072f,.055f,.64f),ink);
                if(p.y<.73f)m.Pole(strap+V(0,-.174f,-.14f),strap+V(0,-.451f,.31f),.018f,.025f,ink,6);
                m.Oval(strap+V(0,.095f,-.215f),Vector3.one*.021f,brass,6,3);
            }
            m.surface=FinishID.Leaf;
            // Preserve the three random samples per old flower on the town stream.
            for(int i=0;i<8;i++){
                float x=(i-3.5f)*w*.124f;
                var root=p+V(x,.204f,J(-.108f,.093f));
                float rise=J(.118f,bakery?.22f:florist?.419f:.288f);
                var tint=Color.Lerp(C(0x255745),C(0x94ad48),J(.04f,.82f));
                for(int j=0;j<15;j++){
                    float phase=j*2.4f+i*5.2f;
                    var e=Ring(phase);
                    float k=Sin(phase*4);
                    var sprig=(e*.198f+Up(.153f+.112f*k));
                    if(j<7)SoftLeaf(m,root+e*.036f,sprig,.047f+.017f*k,tint*(1+.16f*k),phase,.196f);
                    else Blade(m,root+e*.039f,sprig*.77f,.028f+.011f*k,tint*(1+.18f*k),.24f,Up(1)-e*.35f);
                }
                for(int j=-1;j<=1;j++){
                    float spin=4.83f*i+7.13f*j+p.x;
                    var normal=V(.52f*Sin(spin*2),.71f+.497f*Cos(spin),-.67f+.13f*Sin(spin)).normalized;
                    var head=root+V(.093f*j,rise+.069f*Cos(spin),.06f*Sin(spin)-.11f);
                    m.Pole(root,head,.009f,.005f,C(0x49743e),4);
                    var c=florist?(i%2==0?C(0xd6476b):C(0xf69b67)):
                        (petals==ink||petals==jade)?C(0xd46164):petals;
                    if(j!=0 && i%3==0)c=C(0xfff2d4);
                    if(j==1 && i%3==1)
                        m.Oval(head,V(.031f,.052f,.033f),c,6,4);
                    else{
                        float r=.074f+.022f*Sin(spin*2);
                        Floret(m,head,normal,r,c,i%2==0?6:9,spin);
                        if(florist && j==0){
                            Floret(m,head+normal*r*.18f,normal,r*.66f,Color.Lerp(c,bone,.11f),6,spin+.522f);
                            for(int tooth=0;tooth<7;tooth++){
                                var flake=head+normal*r*.39f+
                                    Quaternion.FromToRotation(Vector3.up,normal)*Ring(tooth*.897f)*(r*.167f);
                                m.Pole(flake,flake+normal*r*.13f,.003f,.004f,C(0xffd07c),4);
                            }
                        }
                    }
                }
                if(i%3==1){
                    var branch=root;
                    for(int j=0;j<9;j++){
                        var tip=p+V(x+.051f*Sin(j*.92f+i),.277f-.071f*j,-.246f-.04f*Cos(j*.6f));
                        m.Pole(branch,tip,.007f,.005f,tint,4);
                        SoftLeaf(m,tip,V(j%2==0?.113f:-.098f,-.085f,-.076f),.053f,tint,j*.67f,.18f);
                        branch=tip;
                    }
                }
            }
            m.surface=restore;
        }
    }
}
