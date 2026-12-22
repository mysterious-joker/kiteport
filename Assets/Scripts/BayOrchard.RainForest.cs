using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        // The river cuts into an older fan of volcanic scree. Repeated
        // terraces stagger on either side of the open swimming and flight line.
        void RainForest()
        {
            var cards=new BayMesh();
            var escarpment=new BayMesh{surface=FinishID.Stone};
            var fern=C(0x74a24f);var dark=C(0x294636);
            void Lianas(Vector3 a,float length,float phase){
                frame.surface=FinishID.Oak;
                var last=a;
                int n=6;
                for(int i=1;i<=n;i++){
                    float f=i/(float)n;
                    var tip=a+V(.28f*Sin(phase+i),-length*f,.41f*Sin(.74f*i+phase));
                    frame.Pole(last,tip,.081f-.056f*f,.064f-.048f*f,dark,5);
                    var right=Ring(i*2.7f+phase)*.43f;
                    SprayCard(cards,last,tip-last-right*.51f,right,(right+Vector3.up).normalized,fern*(1-.36f*f),0);
                    last=tip;
                }
            }
            void FernCrown(Vector3 p,float span,Color hue,bool near){
                if(near){
                    for(int k=0;k<9;k++)
                        Frond(frame,p,k*2.4f+p.x,span*Pick(.73f,1.31f),hue*Pick(.71f,1.25f),Pick(1.1f,1.76f),1.66f-k*.055f);
                }
                Crown(frame,cards,p,span*.81f,hue,near?6:9,true);
            }
            void Broadleaf(Vector3 p,float h,int j,bool closeUp){
                h=ReedHeight(p,h);
                frame.surface=FinishID.Oak;
                var axis=Ring(1.79f*j);
                var bend=p+axis*h*.164f+Up(h*.52f);
                var top=p+Up(h)+Ring(j)*h*.135f;
                var bark=Color.Lerp(C(0x36252a),C(0x81624a),Pick(.01f,.72f));
                Limb(frame,p-Up(1.52f),bend,top,.074f*h,.023f*h,bark,8,10);
                var stem=Vector3.Lerp(top,bend,.17f);
                for(int k=0;k<4;k++){
                    var d=Ring(k*1.57f+j);
                    var limb=stem+d*Pick(.137f,.28f)*h+Up(Pick(-.112f,.19f)*h);
                    Limb(frame,stem-Up(.56f),stem+d*h*.078f,limb,.028f*h,.009f*h,bark,4,6);
                    Color hue=Color.Lerp(jade,fern,Pick(.19f,.89f));
                    if(k==2&&j%3==0)hue=C(0xcf763d);
                    Crown(frame,cards,limb,.162f*h,hue,7,true);
                    if(closeUp&&k%2==1)Lianas(limb,Pick(.21f,.59f)*h,k+j);
                }
                Solid(p+Up(.31f*h)+axis*h*.05f,V(.069f,.63f,.069f)*h);
                if(closeUp){
                    FernCrown(top,h*.162f,j%4==1?C(0xca6d35):fern,true);
                    for(int k=0;k<5;k++){
                        var d=Ring(j+k*2.4f);
                        var toe=p+d*.24f*h;
                        Limb(frame,p+Up(.23f*h),p+d*1.26f,Soil(toe.x,toe.z)-Up(.51f),.041f*h,.013f*h,bark);
                    }
                }
            }
            void Shelf(Vector3 floor,float rise,float r,int j){
                rise=ReedHeight(floor,rise);
                // Eroded layering varies in depth with elevation. Each projecting
                // ledge bears a fringe of pandanus and short flowering vines.
                Vector3 cap=floor+Up(rise);
                Vector3 last=floor-Up(2.4f);
                for(int i=0;i<5;i++){
                    var c=Color.Lerp(C(0x3e4146),jade,Pick(.11f,.46f));
                    var step=floor+Up(rise*(i+1)*.2f)+Ring(i*2.37f+j)*r*.23f;
                    float width=r*Pick(.82f,1.12f);
                    escarpment.Pole(last,step,width*.97f,width,c,11,c*1.27f);
                    if(i%2==0){
                        var g=step-Vector3.right*width*.89f;
                        Crown(frame,cards,g,Min(2.9f,.41f*r),fern,7,true);
                        if(i==4&&j%2==0)Lianas(g,Min(rise*.61f,r*1.42f),j);
                    }
                    last=step;
                }
                escarpment.Oval(cap,V(r,1.3f,r*.86f),dark,12,5,.19f);
                FernCrown(cap+Up(.82f),r*.64f,j%3==2?C(0xad743e):fern,j%3==0);
            }

            // An orchard garden grows into tropical scrub. Keep a handcart's
            // width on both sides of every threshold and along the vent line.
            for(int j=0;j<1900;j++){
                var v=Soil(Pick(417,488),Pick(-881,-789));
                if(Abs(v.x-453)<3.95f)continue;
                bool inLane=false;
                for(int i=0;i<6;i++){
                    var local=Quaternion.Inverse(CapTurn(i))*(v-CapOrigin(i));
                    if(local.sqrMagnitude<17.6f || (Abs(local.x)<2&&local.z>0&&local.z<7.52f)
                        || (Abs(v.z-CapDoor(i).z+.5f)<2.34f&&Abs(v.x-453)<13))inLane=true;
                }
                if(inLane)continue;
                Tuft(cards,v,Pick(.189f,.74f),j%7==1?C(0xacb955):fern,j%6<2);
                if(j%9==0)Tuft(cards,v,Pick(.37f,.93f),dark,true);
            }
            for(int i=0;i<6;i++){
                var p=CapOrigin(i);
                var a=Soil(p.x+(i%2==0?-1:1)*6.86f,p.z-2.81f);
                TreeAt(a,Pick(11,15),i%3);
                for(int k=0;k<5;k++){
                    var n=Soil(a.x+Pick(-1,1),a.z+Pick(-3,3));
                    escarpment.Oval(n,V(1.86f,.86f,1.44f),Color.Lerp(rock,jade,Pick(.1f,.69f)),11,5,.27f);
                    FernCrown(n+Up(.48f),1.28f,leaf,false);
                }
            }
            // A sheltered return toward the southern watershed. Leave the
            // original entry road and the stations clear on either side.
            for(int j=0;j<46;j++){
                int s=j%2==0?1:-1;
                var p=Soil(453+s*Pick(6.84f,53),Pick(-923,-870));
                TreeAt(p,Pick(11.5f,26),j%4==0?3:j%3);
                for(int k=0;k<8;k++){
                    var a=p+Ring(k*2.4f)*Pick(1.2f,3.7f);
                    Tuft(cards,Soil(a.x,a.z),Pick(.48f,1.13f),fern,true);
                }
            }
            for(int j=0;j<12;j++){
                int s=j%2==0?1:-1;
                var p=Soil(453+s*Pick(8.6f,14.4f),-870+6.19f*j);
                if(Abs(p.z-CapOrigin(j/2).z)<6.3f)continue;
                Broadleaf(p,Pick(11,16),j,true);
            }
            for(int j=0;j<4;j++){
                int s=j%2==0?1:-1;
                var p=Soil(453+s*(6.83f+.34f*j),-866+18.1f*j);
                TreeAt(p,10+j,j%3);
            }
            for(int j=0;j<940;j++){
                int s=j%2==0?1:-1;
                var p=Soil(453+.63f*Sin(.2f*j)+s*Pick(2.87f,8.53f),Pick(-877,-796));
                bool path=false;
                for(int i=0;i<6;i++){
                    path|=Abs(p.z-CapDoor(i).z+.41f)<1.74f||(p-CapOrigin(i)).sqrMagnitude<23;
                }
                if(path)continue;
                float h=Pick(.114f,.42f);
                Tuft(cards,p,h,Color.Lerp(fern,straw,.21f),j%5==0);
                if(j%17==0)Ginger(p,h*1.5f,j);
            }
            Batch(cards,"Leaf litter • lantern lane",bough);cards=new BayMesh();

            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<12;j++){
                    var p=Soil(479+3.23f*j,-768+s*Pick(5.94f,9.73f));
                    if(j%3==0)Broadleaf(p,Pick(13,22),17+j*s,true);
                    var a=p+Up(5.37f+Sin(j));
                    if(j%3==1){
                        var b=Soil(p.x+2,-768-s*Pick(6,8));
                        var crest=p+V(1.65f,8.64f,-s*6.9f);
                        Limb(frame,p-Up(.43f),a,crest,.82f,.33f,timber);
                        Limb(frame,b-Up(.47f),b+Up(7.47f),crest,.55f,.32f,timber);
                        FernCrown(crest,3.74f,j%2==0?fern:leaf,true);
                        Lianas(Vector3.Lerp(a,crest,.39f),3.12f,2*j);
                    }
                    var e=Soil(p.x,-768+s*Pick(3.2f,5.27f));
                    FernCrown(e,Pick(.86f,2.1f),j%5==0?C(0xbd5e27):fern,true);
                    if(j%3==0)Ginger(e,1.51f,j);
                }
            }
            // Reeds run right into the shallows. A few broken banks, with
            // marked roots rather than a full ring of identical palms.
            for(int j=0;j<570;j++){
                float x=Pick(509,583);float z=-768+(j%2==0?1:-1)*Pick(8,35.6f);
                var p=Soil(x,z);
                if(p.y<-.41f||p.y>9.1f)continue;
                bool bar=(p-V(542,.69f,-753)).sqrMagnitude<43;
                if(bar && p.x<544)continue;
                float span=Pick(.28f,1.45f);
                Tuft(cards,p,span,j%4==0?fern:leaf,j%2==0);
                if(j%9==0)Ginger(p,span,j);
                if(j%8==0){
                    FernCrown(p,span*1.88f,j%5==0?C(0xee964c):Color.Lerp(fern,jade,Pick(0,.84f)),true);
                    var foot=p+Ring(j)*2.89f;
                    frame.surface=FinishID.Oak;
                    Limb(frame,p-Up(.19f),p+Up(1.69f)+Ring(j)*.96f,Soil(foot.x,foot.z)-Up(.26f),.18f,.061f,iron);
                }
            }
            for(int j=0;j<26;j++){
                int s=j%2==0?1:-1;
                float x=Pick(503,576),z=-768+s*Pick(32,54);
                var p=Soil(x,z);
                if(j%5==0||j%7==0)Shelf(p,Pick(9,18),Min(Pick(4,9),ReedHeight(p,9)),j);
                else Broadleaf(p,Pick(12,27),j,j%3!=0);
            }
            for(int i=0;i<47;i++){
                float a=2.4f*i;
                var v=V(546,0,-768)+Ring(a)*Pick(38,57);
                if(Abs(v.z+768)<12)continue;
                var p=Soil(v.x,v.z);
                TreeAt(p,ReedHeight(p,Pick(15,26)),i%13==1?3:i%3);
            }
            for(int j=0;j<16;j++){
                int s=j%2==0?1:-1;
                float x=565+1.97f*j;
                var p=Soil(x,-768+s*Pick(14.62f,29.24f));
                if(x>574)Shelf(p,Pick(14,26),Pick(4.6f,7.32f),j);
                if(j%3!=1)Broadleaf(p,Pick(21,37),31-j,true);
            }
            // The continuation beyond the arch is visible through the gap
            // from the low route and in profile on the flight back.
            for(int i=0;i<62;i++){
                var p=Soil(Pick(589,714),Pick(-849,-684));
                if(Abs(p.z+768)<11&&p.x<620)continue;
                TreeAt(p,ReedHeight(p,Pick(14,28)),i%11==3?3:i%3);
            }
            for(int i=0;i<41;i++){
                float x=Pick(591,669);float z=Pick(-815,-714);
                if(x<606&&Abs(z+768)<11)continue;
                var p=Soil(x,z);
                if(i%4==0)Shelf(p,Pick(10,18),Pick(3.6f,6.1f),i);
                else Broadleaf(p,Pick(11,31),i,i%4==1);
            }
            for(int i=0;i<27;i++){
                int s=i%2==0?1:-1;
                var p=Soil(586+Pick(0,51),-768+s*Pick(6.31f,17.5f));
                FernCrown(p,Pick(1.8f,4.62f),i%3==2?C(0xb77d41):fern,true);
                if(i%4==1)Ginger(p,Pick(1,2.57f),i);
            }
            for(int j=0;j<19;j++){
                int s=j%2==0?1:-1;
                float x=555+4.91f*j;
                var floor=Soil(x,-768+s*(13+8*Sin(j*.73f)));
                // Keep spray in the hollows at each side of the path. Its
                // lower margin never cuts the reflecting surface, even where
                // Soil() returns a point on the submerged bed.
                floor.y=Max(.14f,floor.y-.72f);
                float reach=11.41f+1.73f*Sin(j*1.82f);
                Cloth(floor,floor+Up(19.21f),V(2.15f*Cos(j),0,reach),C(0xbeded6),5);
            }
            for(int s=-1;s<=1;s+=2){
                // Seeping aquifers above the arch collect on a ledge. Soft
                // impact mist and a lower ribbon feed the original plunge pool.
                var f=Soil(579,-768+s*22);
                var top=f+Up(34);
                Shelf(f,34,5.7f,18+s);
                var lip=top+V(-5.2f,.71f,-s*2.3f);
                var bowl=s==1?V(572,26.76f,-754.2f):V(577.1f,31.21f,-786.7f);
                Cloth(top+Up(1.23f),lip,Vector3.forward*1.82f,jade,3);
                Cascade(lip,bowl,Vector3.forward*1.6f);
                for(int k=0;k<5;k++)Lianas(lip+V(.74f,.21f,s*(1.64f+.34f*k)),Pick(4,9),k);
                for(int i=0;i<12;i++){
                    var p=Soil(580+Pick(1,20),-768+s*Pick(9.61f,17.2f));
                    FernCrown(p,Pick(1.18f,3.66f),i%3==1?C(0xbc7538):leaf,true);
                }
                Broadleaf(Soil(596,-768+s*7.5f),20.54f,3+s,true);
            }
            // Fine leeward banks either side of the wading path. The subtle
            // S bend is visual, with a wide continuous strip of stable ground.
            for(int j=0;j<32;j++){
                int s=j%2==0?1:-1;
                float x=570.9f+j*.76f;
                var p=Soil(x,-768+s*(4.44f+.9f*Sin(.58f*j)));
                float r=Pick(.477f,1.57f);
                escarpment.Oval(p-Up(.12f),V(r,.76f*r,.71f*r),Color.Lerp(rock,jade,Pick(.15f,.86f)),10,6,.19f);
                if(j%2==0)FernCrown(p+Up(.49f*r),r*1.45f,fern,true);
                else Ginger(p+Up(.43f*r),r,j);
                for(int i=0;i<19;i++){
                    float k=x+Pick(-.739f,.734f);
                    var a=Soil(k,-768+s*Pick(1.33f,7.1f));
                    if(a.y<-.13f)continue;
                    Tuft(cards,a,Pick(.25f,.86f),Color.Lerp(fern,jade,Pick(.1f,.83f)),i%3==1);
                }
                if(j%5==1){
                    var a=Soil(x,-768+s*5.3f);
                    Broadleaf(a,Pick(7,11),j,true);
                }
            }
            close.surface=FinishID.Stone;
            for(int j=0;j<774;j++){
                float x=Pick(569,595),offset=Pick(-2.68f,2.68f);
                var p=Soil(x,-768+offset);
                float size=Pick(.028f,.153f)*(.51f+Abs(offset)*.49f);
                close.Oval(p-Up(.038f),V(1,.59f,.87f)*size,Color.Lerp(rock,straw,Pick(.09f,.88f)),7,3,.13f);
            }
            for(int j=0;j<8;j++){
                int s=j%2==0?1:-1;
                var p=Soil(575+1.7f*j,-768+s*Pick(6.41f,9.67f));
                var b=p+V(1,8.43f,-s*3.55f);
                Limb(frame,p-Up(.41f),p+Up(6.22f),b,.632f,.139f,C(0x534836));
                FernCrown(b,2.69f,j%3==1?C(0xc97739):leaf,true);
                Lianas(b,3.94f,j);
            }
            var ridge=Soil(634,-763);
            Shelf(ridge,22,9.3f,7);
            Broadleaf(Soil(615,-770),23.5f,5,true);
            for(int j=0;j<1600;j++){
                var p=Soil(Pick(579,680),Pick(-827,-707));
                if(p.y>.29f)Tuft(cards,p,Pick(.38f,1.26f),j%4==0?fern:leaf,j%4==0);
            }
            Batch(escarpment,"The flooded fan • shelves",surface,true,true,true);
            Batch(cards,"Rainforest • hanging gardens",bough,true);
            Flush("Rainforest • lee of the springs");
        }
    }
}
