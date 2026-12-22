using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        readonly Hazelkin[] villagers=new Hazelkin[4];
        void Valley()
        {
            var sprays=new BayMesh();
            var soilCover=new BayMesh();
            var branches=new BayMesh{surface=FinishID.Oak};
            var stones=new BayMesh{surface=FinishID.Stone};
            var ancient=new BayMesh{surface=FinishID.Oak};
            var bole=V(222,7,-421);
            Limb(ancient,bole-Up(.85f),bole+V(1,16,2),bole+V(-1.31f,34,-.4f),3.41f,1.08f,C(0x6e4930),20,36);
            Batch(ancient,"Rowanweald • heartwood",surface,true,true,true);
            for(int j=0;j<16;j++){
                float a=2.399f*j;
                var d=Ring(a);
                var foot=bole+d*J(4,6.7f);
                var end=foot+Ring(a+.76f)*J(1.5f,3.7f)-Up(.4f);
                Limb(branches,bole+d*1.62f+Up(J(4,10)),bole+d*2.87f,foot+Up(.32f),1.14f,.44f,timber);
                Limb(branches,foot+Up(.32f),foot+Ring(a-.41f)*1.34f,end,.44f,.14f,C(0x695139));
                if(j%3==0)Limb(branches,foot+Up(.36f),foot+Ring(a-.83f),foot+d*2.04f-Up(.32f),.29f,.048f,oak);
                for(int i=0;i<5;i++)Tuft(soilCover,foot+Ring(i*2)*.77f,.74f,leaf,i%2==0);
                float rise=18+j*.98f;
                var branch=bole+V(-1,rise,0);
                var knee=branch+Up(2.2f)+d*J(6,10);
                var crown=knee+Ring(a-.38f)*J(1,6)+Up(J(3,8));
                Limb(branches,branch,branch+Up(1.7f)+d*2.1f,knee,1.23f,.68f,timber,7,12);
                Limb(branches,knee,knee+d*3+Up(1),crown,.73f,.18f,timber);
                for(int s=-1;s<=1;s++){
                    var tip=crown+Ring(a+1.46f)*s*4.4f+Up(J(-2,2));
                    Limb(branches,knee,tip-Up(3),tip,.435f,.125f,oak,4,6);
                    Crown(branches,sprays,tip,J(3.2f,4.72f),Color.Lerp(leaf,C(0xbca53e),J(.13f,.64f)),16,false);
                }
                if(j%2==0){
                    var fr=knee;
                    for(int i=0;i<15;i++){
                        var p=fr+V(.2f*Sin(i*.67f),-.55f,.18f*Cos(i*.88f));
                        branches.Pole(fr,p,.055f,.035f,jade,4);
                        SprayCard(sprays,fr,Vector3.down*.94f,Ring(a+i*1.03f)*.56f,d,leaf,0);fr=p;
                    }
                    shine.Oval(fr,V(.12f,.24f,.12f),straw);
                }
            }
            // Two main houses stand beyond the stair edges. Each has its own
            // porch, warped shingles, hearth, half-landing and sagging crossing.
            void Roost(float x,float z,float level,int sign,bool north,int variant)
            {
                float tz=z+(north?-3.7f:3.7f);
                var t=Soil(x+sign*3.72f,tz);
                var fork=V(t.x,level+5,t.z);
                Limb(branches,t-Up(.64f),t+V(sign*1.38f,7.49f,1.7f),fork,1.46f,.67f,timber,10,14);
                Solid((t+fork)*.5f,V(1.34f,fork.y-t.y,1.34f));
                for(int j=0;j<7;j++){
                    var tip=fork+Up(J(3.6f,7.8f))+Ring(j*2.399f)*J(3.3f,7.18f);
                    Limb(branches,fork-Up(.78f),Vector3.Lerp(fork,tip,.58f)-Up(J(1.55f,2.87f)),tip,.61f,.124f,oak);
                    Crown(branches,sprays,tip,J(2.82f,4.6f),Color.Lerp(leaf,C(0xeec047),J(.06f,.56f)),14,false);
                }
                Deck(x,level,tz,9.45f,7.4f);
                Deck(x,level,z,9.45f,3);
                Lodge(V(x,level,tz+(north?-1:1)),Yaw(north?180:0),variant%2==1);
                foreach(int s in sides){
                    var dest=V(x+3*s,level-.27f,z);
                    Limb(branches,t+Up(1.58f),t+V(-3*sign,4,0),dest,1.16f,.24f,timber);
                    Rail(V(x+4.6f*s,level,tz-2.13f),V(x+4.6f*s,level,tz+2.13f));
                }
                for(int k=0;k<18;k++){
                    float u=J(-3.55f,3.55f);
                    var eave=V(x+u,level+2.87f+3.41f*Pow(1-Abs(u)/3.8f,2),tz+(north?1.76f:-1.76f));
                    SprayCard(sprays,eave,V(.24f,-J(.48f,1.54f),north?.18f:-.18f),Vector3.right*.55f,Vector3.up,C(0x97bc53),0);
                }
                Lantern(V(x+sign*4.33f,level,z+.79f));
            }
            Roost(190,-435.5f,18.15f,-1,true,1);Roost(255,-435.5f,20.2f,1,true,2);
            Roost(190,-408,22.6f,-1,false,3);Roost(255,-408,23,1,false,4);
            Roost(269,-399,18.1f,1,false,5);
            Roost(174,-413,18.55f,-1,true,0);
            Span(V(208.54f,17,-435.5f),V(194.62f,18.15f,-435.5f),1.15f);
            Span(V(235.46f,17,-435.5f),V(250.38f,20.2f,-435.5f),1.26f);
            Span(V(190,18.15f,-434.1f),V(190,22.6f,-409.42f),2.02f);
            Span(V(255,20.2f,-434.1f),V(255,23,-409.42f),2.31f);
            Span(V(194.62f,22.6f,-408),V(219.9f,19.6f,-408),2.01f);
            Span(V(224.1f,19.6f,-408),V(250.38f,23,-408),2.23f);
            Deck(222,19.6f,-408,4.6f,4.2f);
            Deck(222,19.6f,-413.14f,8.6f,6.13f);
            Lodge(V(222,19.6f,-413.3f),Yaw(180),true);
            Lantern(V(220.23f,19.6f,-410.77f));
            foreach(var sign in sides){
                if(sign>0)Rail(V(219.8f,19.6f,-408+2*sign),V(224.2f,19.6f,-408+2*sign));
                Limb(branches,bole+Up(8),bole+V(1.6f*sign,9.4f,10),V(222+1.6f*sign,19.35f,-408),1.24f,.31f,timber,10,13);
            }
            Span(V(259.49f,23,-408),V(264.5f,18.1f,-399),.42f);
            Span(V(185.43f,22.6f,-408),V(178.58f,18.55f,-413),.42f);
            // Low, separate crossings avoid crowding the approach to the stair.
            foreach(float x in new[]{201,242}){
                float z=Rill(x);
                var a=Soil(x,z-8);var b=Soil(x,z+8);
                Span(a,b,-1.01f);
                float porch=x<222?11.5f:12.29f;
                float side=x<222?-1:1;
                var step=V(x,porch,a.z-9.35f);
                var stump=Soil(x+side*3.77f,step.z-4);
                Deck(x,porch,step.z-3.63f,9.23f,7.53f);
                Lodge(step-V(0,0,4.18f),Yaw(180),side<0);
                Span(a-Vector3.forward*2.27f,step,.167f);
                Limb(branches,stump-Up(.59f),stump+V(.22f*side,5,.23f),stump+Up(16),1.23f,.61f,timber,9,12);
                for(int i=0;i<5;i++) {
                    var tip=stump+Up(18+2.5f*Cos(i))+Ring(i*2.4f)*4.8f;
                    Limb(branches,stump+Up(15),tip-Up(3.57f),tip,.65f,.23f,timber);
                    Crown(branches,sprays,tip,J(2.8f,3.89f),Color.Lerp(leaf,straw,.32f),13,false);
                }
                foreach(int sign in sides){
                    var post=step+V(sign*3.64f,-.16f,-.58f);
                    var baseP=Soil(post.x,post.z);
                    Limb(branches,baseP-Up(.41f),stump+V(-side*2,.29f,3.36f),post,.81f,.34f,timber);
                    Rail(step+V(sign*1.54f,0,0),step+V(sign*4.44f,0,0));
                }
                Lantern(step+V(side*2.94f,0,-.26f));
            }
            // Rill is one continuous skin. Its margins extend under both
            // banks beyond the 7.4 m cut and the 4.6 m terrain interpolation.
            // Never overlap the transparent segments along the direction of flow.
            spray.surface=(FinishID)4;
            int lastWater=0;
            for(int i=0;i<=185;i++){
                float x=175+i*.51f;
                var v=V(x,6.61f+.00085f*(x-175),Rill(x));
                var bank=Vector3.forward*9.25f;
                int here=spray.Point(v-bank,Vector3.up,jade,new Vector2(0,x),Vector3.right);
                spray.Point(v+bank,Vector3.up,jade,new Vector2(1,x),Vector3.right);
                if(i>0)spray.Quad(lastWater,lastWater+1,here+1,here);
                lastWater=here;
                if(i%4==0)foreach(int side in sides){
                    var rockP=Soil(x,v.z+side*J(1.85f,4.53f));
                    if(Abs(x-201)<1.4f || Abs(x-242)<1.4f || Abs(rockP.z+403)<1.41f)continue;
                    stones.Oval(rockP,V(J(.4f,1.53f),J(.35f,.97f),J(.56f,1.49f)),C(0x665f4c)*J(.67f,1.28f),11,6,.275f);
                    Tuft(soilCover,rockP+Up(.33f),J(.51f,1.34f),C(0x76903b),true);
                }
            }
            for(int j=0;j<370;j++){
                float x=J(127,318),z=J(-529,-343);
                if((x>176 && x<270 && z> -474 && z< -380)|| (x>192 && x<242 && z> -390 && z< -361) ||Abs(z+424)<6 || (Abs(x-279)<9&&z< -467) || x<153&&z> -405)continue;
                var p=Soil(x,z);if(p.y<2)continue;
                TreeAt(p,J(10,26),j%3);
            }
            foreach(var q in new[]{V(227,16,-448),V(249,15,-448),V(212,22,-452),V(265,30,-457),V(258,18,-473),V(220,23,-473),V(198,20,-449),V(215,18,-378),V(194,20,-394),V(247,18,-392),V(257,26,-388),V(234,19,-381)})
                TreeAt(Soil(q.x,q.z),q.y,wild.Next(3));
            for(int j=0;j<12500;j++){
                float x=J(173,271),z=J(-473,-374);
                var p=Soil(x,z);
                if(p.y<6.57f || Abs(x-238)<2.1f&&z< -414 || Abs(x-238)<8&&Abs(z+451)<7 || Abs(x-246)<4&&Abs(z+430)<4)continue;
                float track=Min(Min(Abs(x-210),Abs(x-234)),Abs(z+403));
                float moist=1-Line(Abs(z-Rill(x)),2,9);
                float hedge=PerlinNoise(x*.21f+55,z*.21f+80);
                float size=J(.26f,.87f)*Line(track,.72f,2.63f)*(.54f+moist+hedge*.46f);
                if(size<.17f || (hedge<.41f && j%4!=0))continue;
                bool isFern=j%6==0||moist>.67f;
                Color cl=Color.Lerp(C(0x477034),C(0xc2bb49),Clamp01(hedge*1.21f-moist*.5f));
                Tuft(soilCover,p,size,cl,isFern);
                if(j%13==0&&hedge>.55f)OrchardSprig(close,p,(j*73)%29);
            }
            Batch(soilCover,"Rill • sedge, meadowsweet and fiddleheads",bough,false,false);
            Batch(stones,"Mossy ford",surface,true);
            Batch(branches,"Rowan • evening forks",surface,true);
            Batch(sprays,"Rowan • leaflets",bough,true);
            for(int k=0;k<4;k++)villagers[k]=new Hazelkin(root,surface,new[]{"High courier","Net maker","Ferry keeper","Baker"}[k],k);
        }
        void Span(Vector3 a,Vector3 b,float drop)
        {
            var side=Vector3.Cross(Vector3.up,b-a).normalized;
            int steps=CeilToInt((b-a).magnitude/.38f);
            Vector3 P(int i){
                float u=i/(float)steps;
                return Vector3.Lerp(a,b,u)-Up(4*drop*u*(1-u));
            }
            frame.surface=FinishID.Oak;
            for(int i=0;i<steps;i++){
                var p=P(i);var q=P(i+1);var d=q-p;var r=Quaternion.LookRotation(d);
                var mid=(p+q)*.5f;
                frame.Box(mid-r*Up(.058f),V(2.39f,.121f,d.magnitude-.011f),oak*J(.77f,1.12f),r);
                foreach(int s in sides){
                    var k=side*1.063f*s;
                    if(i%4==0)Rod(frame,p+k-Up(.24f),p+k+Up(1.11f),.108f,timber);
                    frame.Pole(p+k+Up(1.04f),q+k+Up(1.04f),.049f,.049f,straw,6);
                    frame.Pole(p+k+Up(.44f),q+k+Up(.44f),.024f,.024f,timber,5);
                    Rod(frame,p+k-Up(.15f),q+k-Up(.15f),.13f,timber);
                }
                if(i%5!=0)continue;
                var to=P(Min(steps,i+5));var rot=Quaternion.LookRotation(to-p);
                float l=Vector3.Distance(to,p)+.06f;
                Solid((p+to)*.5f-rot*Up(.091f),V(2.34f,.193f,l),rot);
                foreach(int s in sides) Solid((p+to)*.5f+side*1.087f*s+Up(.51f),V(.081f,1.08f,l),rot);
            }
        }
        void Handovers(float t)
        {
            float u=Clamp01(.5f+.72f*Sin(.42f*t));
            float v=SmoothStep(0,1,u);
            float x=Lerp(199,217.52f,v);
            float ratio=Clamp01((x-194.62f)/13.92f);
            float y=Lerp(18.15f,17,ratio)-4.6f*ratio*(1-ratio);
            villagers[0].Act(V(x,y,-435.94f-.72f*Pow(v,10)),Cos(.42f*t)>0?90+90*Pow(v,14):270,t,Pow(v,9));
            villagers[1].Act(V(217.55f,7,-439.12f),0,t,1-v);
            float h=Sin(.161f*t);
            villagers[2].Act(V(221.68f+6.3f*h,7,-404.83f),Cos(.161f*t)>0?90:270,t,0);
            villagers[3].Act(V(230.51f+Sin(.47f*t),17,-432.13f),180+65*Sin(.47f*t),t,.35f);
        }
    }
}
