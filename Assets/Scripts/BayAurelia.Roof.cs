using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Local axes match the gable. X is across the house and each strip of
        // pitched slate follows Z along the ridge, ending under a bargeboard.
        static void SlateCourse(BayMesh b,BayMesh main,float w,float depth,float y,float rise,int side,Color roof)
        {
            var top=V(0,y+rise,0);
            float pitch=Atan2(rise,w);
            var q=Quaternion.Euler(0,0,-side*pitch*Rad2Deg);
            float breadth=(w+.92f)/Cos(pitch)+.064f;
            int rows=CeilToInt(breadth/.384f);
            int slates=CeilToInt((depth+2.04f)/.463f);
            float wide=(depth+2.04f)/slates;
            b.surface=FinishID.Slate;
            for(int j=0;j<rows;j++){
                float r0=j*breadth/rows, r1=(j+1)*breadth/rows;
                float offset=(j%2)*.5f;
                for(int k=0;k<slates+(j%2);k++){
                    float a=Max(0,k-offset)*wide-1.02f+.004f;
                    float z=Min(slates,k+1-offset)*wide-1.02f-.004f;
                    float variation=Sin(k*41.22f+j*18.57f+side);
                    float h=.187f+.005f*variation;
                    var c=roof*(.97f+.063f*variation+.059f*Sin(k+j*2.3f));
                    var near=top+q*V(side*r0,.159f,0);
                    var end=top+q*V(side*r1,h,0);
                    var p=near+V(0,0,a);
                    var d=near+V(0,0,z);
                    var e=end+V(0,0,z);
                    var f=end+V(0,0,a);
                    if(side>0)b.Face(p,d,e,f,c);
                    else b.Face(d,p,f,e,c);
                    var under=q*Up(-.031f);
                    if(side>0)b.Face(f,e,e+under,f+under,c*.55f);
                    else b.Face(e,f,f+under,e+under,c*.55f);
                }
            }
            b.surface=FinishID.Auto;
            b=main;
            b.surface=FinishID.Oak;
            var eave=top+q*V(side*(breadth-.136f),-.122f,depth*.5f);
            b.Box(eave,V(.171f,.264f,depth+2.09f),oak);
            for(int i=0;i<=depth;i+=2){
                var stud=eave+V(0,-.085f,i-depth*.5f);
                b.Box(stud-q*V(side*.39f,0,0),V(.99f,.14f,.125f),C(0x875237),q);
            }
            b.surface=FinishID.Copper;
            var edge=V(side*(w+1.042f),y-rise*.92f/w+.067f,-.984f);
            var copper=C(0x617165);
            for(int k=0;k<7;k++){
                float t0=k*PI/7,t1=t0+PI/7;
                var a=edge+V(.119f*Cos(t0),-.141f*Sin(t0),0);
                var c=edge+V(.119f*Cos(t1),-.141f*Sin(t1),0);
                var run=V(0,0,depth+2);
                b.Face(a,c,c+run,a+run,copper*(.84f+.097f*Cos(t0)));
                if(k==0)b.Pole(a,a+run,.017f,.017f,C(0xa0845c),6);
            }
            b.Pole(edge-V(.12f,0,0),edge+V(-.12f,0,depth+2),.015f,.015f,C(0x856941),6);
            for(int j=0;j<depth+2;j+=2)
                b.Box(edge+V(-.016f*side,-.083f,j),V(.272f,.158f,.056f),copper*.736f);
            var drop=edge+V(0,-.11f,.8f);
            var elbow=V(side*(w+.367f),drop.y-.485f,-.18f);
            var foot=V(elbow.x,.23f,elbow.z);
            b.Pole(drop+Up(.067f),drop-Up(.048f),.119f,.087f,copper,10);
            b.Pole(drop,elbow,.072f,.072f,copper,10);
            b.Pole(elbow,foot,.072f,.075f,copper,10);
            b.Pole(foot+Up(.071f),foot-V(0,.162f,.251f),.073f,.091f,copper,10);
            foreach(float h in new[]{.27f,1.92f,elbow.y-.264f}){
                var p=V(foot.x,h,foot.z);
                b.Pole(p,p+Up(.044f),.089f,.089f,C(0xa37c59),10);
                b.Box(p-V(.127f*side,0,0),V(.218f,.033f,.068f),ink);
            }
            b.surface=FinishID.Auto;
        }

        static void Corners(BayMesh b,float w,float depth,float y,Shop shop)
        {
            foreach(int s in signs)
            {
                b.surface=FinishID.Stone;
                int n=CeilToInt((w-1.49f)/.84f);
                float d=(w-1.49f)/n;
                // Individual plinth courses return around the corner of the shop.
                if(shop!=Shop.Home || s>0)
                    for(int j=0;j<n;j++){
                        var pt=V(s*(1.49f+d*(j+.5f)),.134f,-.138f);
                        var c=Color.Lerp(C(0xb29576),C(0xdac3a4),.45f+.32f*Sin(j));
                        b.Box(pt,V(d-.014f,.513f,.281f),c);
                        b.Box(pt+Up(.295f),V(d-.009f,.073f,.347f),c*1.09f);
                    }
                int blocks=CeilToInt(depth/.88f);
                for(int i=0;i<blocks;i++){
                    var p=V(s*(w+.237f),.161f,depth*(i+.5f)/blocks);
                    b.Box(p,V(.061f,.593f,depth/blocks-.011f),C(0xbda78d)*(.98f+.066f*Cos(i*3.93f)));
                }
                b.surface=FinishID.Oak;
                foreach(float x in new[]{w,1.52f}){
                    var jamb=V(x*s,0,-.151f);
                    b.Box(jamb+Up(.345f),V(.389f,.166f,.373f),C(0x80553b));
                    b.Box(jamb+Up(2.951f),V(.404f,.095f,.416f),C(0x80553b));
                    foreach(float h in new[]{1.12f,3.021f,3.14f,y-.129f}){
                        var peg=jamb+V(0,h,-.14f);
                        b.Pole(peg,peg-V(0,0,.087f),.029f,.029f,C(0xae8152),8);
                    }
                }
                var post=V(s*w,y,-.286f);
                b.Box(post-Up(.32f),V(.31f,.188f,.264f),oak);
                b.Box(post+V(-s*.35f,-.61f,0),V(.181f,.951f,.102f),oak,Quaternion.Euler(0,0,s*42));
            }
            b.surface=FinishID.Stone;
            b.Box(V(0,-.103f,-.446f),V(2.94f,.166f,.644f),C(0xd7bd94));
            // A sheltered vine climbs the corner post of the florist and café.
            if(shop==Shop.Herb || shop==Shop.Cafe || shop==Shop.Book || shop==Shop.Home){
                float s=shop==Shop.Book?1:-1;
                var root=V(s*(w-.078f),-.023f,-.47f);
                b.surface=FinishID.Soil;
                b.Pole(root,root+Up(.414f),.188f,.26f,C(0xba6040),12);
                b.Pole(root+Up(.386f),root+Up(.44f),.286f,.286f,C(0xc87752),12);
                b.Pole(root+Up(.437f),root+Up(.45f),.24f,.24f,C(0x493526),12);
                b.surface=FinishID.Oak;
                b.Pole(root+Up(.43f),root+Up(3.725f),.022f,.012f,oak,6);
                var prev=root+Up(.421f);
                b.surface=FinishID.Leaf;
                for(int i=0;i<28;i++){
                    float v=i*.631f;
                    var end=root+V(.093f*Sin(v)-s*.169f*Max(0,i-22),.55f+.114f*i,.083f*Cos(v));
                    b.Pole(prev,end,.013f,.012f,C(0x645b38),5);
                    for(int k=-1;k<=1;k++){
                        var n=V(k*.141f+.033f*Sin(v),.071f+.19f*Cos(i*5+k),-.153f);
                        Blade(b,prev,n,.077f,Color.Lerp(C(0x336444),C(0x869a43),.53f+.44f*Sin(i*3.29f+k)),.26f,V(k,.36f,-1));
                    }
                    if(shop==Shop.Herb && i%4==2)Floret(b,prev-V(0,0,.086f),V(.3f,.1f,-.9f),.116f,C(0xfbd2ad),9,v);
                    prev=end;
                }
            }
            b.surface=FinishID.Auto;
        }

        static void FireplaceFlashing(BayMesh b,Vector3 stack,float w,float rise,float y)
        {
            float angle=Atan2(rise,w);
            var q=Quaternion.Euler(0,0,-angle*Rad2Deg);
            var seat=V(stack.x,y+rise*(1-stack.x/w)+.181f/Cos(angle),stack.z);
            b.surface=FinishID.Iron;
            b.Box(seat,V(1.33f/Cos(angle),.094f,1.613f),C(0x776a62),q);
            b.surface=FinishID.Stone;
            for(int i=0;i<3;i++){
                var p=stack+V(0,.38f*rise+.17f,(i-1)*.427f);
                b.Pole(p,p+Up(.379f),.161f,.14f,C(0xa75b47),12);
                b.Pole(p+Up(.321f),p+Up(.412f),.18f,.184f,C(0x9b503c),12);
                b.Pole(p+Up(.413f),p+Up(.416f),.13f,.13f,C(0x392a25),12);
            }
            b.surface=FinishID.Auto;
        }
    }
}
