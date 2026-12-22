using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Everything here is in the entrance frame, with the meridian running
        // east along +Z. Keep the astronomer at (0,0,5) and the porch at zero.
        Transform brassSky, sidereal;
        void MeridianTick(float t)
        {
            if(!brassSky.gameObject.activeInHierarchy)return;
            brassSky.localRotation=Yaw(t*6.32f);
            sidereal.localRotation=Quaternion.Euler(-54+4*Sin(t*.068f),0,0);
        }

        void StarHouse(Transform f,BayMesh shell,BayMesh stonework,BayMesh panes,BayMesh detail)
        {
            const float deck=4.44f, spring=8.07f;
            var midnight=C(0x132b43);var verdigris=C(0x347978);var gild=C(0xd99f52);
            var limestone=C(0xffe1b8);var umber=C(0x48282b);

            var roof=new BayMesh();
            var zenith=V(0,spring,7);
            void Course(float r,float y,float thick,Color col)
            {
                for(int i=0;i<72;i++)
                    stonework.Pole(zenith+Up(y)+Ring(PI*i/36)*r,zenith+Up(y)+Ring(PI*(i+1)/36)*r,thick,thick,col,8);
            }
            // High lantern windows. The visible panes and the collision around
            // the walk are separate, so the gallery has an uninterrupted view.
            foreach(int side in signs)
            foreach(bool end in new[]{true,false})
            {
                float span=end?13:14;
                Vector3 Wall(float u,float v,float outwards=0)=>
                    V(0,0,7)+Up(v)+(end?V(u*side,0,side*(7+outwards)):V(side*(6.5f+outwards),0,-side*u));
                Quaternion wallTurn=Yaw((end?0:90)+(side<0?180:0));
                var hub=Wall(0,6.21f);
                Block(f,hub,V(span,3.49f,.19f),wallTurn);
                stonework.surface=FinishID.Stone;
                foreach(float y in new[]{4.52f,7.73f,8.016f})
                    stonework.Box(Wall(0,y),V(span+.53f,.217f,y>7?.695f:.55f),limestone,wallTurn);
                stonework.Box(Wall(0,4.818f),V(span,.49f,.4f),sand,wallTurn);
                stonework.Box(Wall(0,7.51f),V(span,.37f,.34f),sand,wallTurn);
                for(int i=-2;i<=2;i++)
                {
                    float bay=i*span/5;
                    var point=Wall(bay,6.15f);
                    Rebate(stonework,panes,point,1.74f,end?(side==1?180:0):(side==1?-90:90),midnight,false);
                    foreach(int sign in signs){
                        float margin=(span/5-1.74f)*.5f;
                        stonework.surface=FinishID.Stone;
                        stonework.Box(Wall(bay+sign*(.87f+margin*.5f),6.17f),V(margin,2.4f,.32f),limestone,wallTurn);
                    }
                    float seam=bay+span/10;
                    stonework.Pole(Wall(seam,5,.142f),Wall(seam,7.32f,.142f),.16f,.13f,limestone,12);
                    foreach(float y in new[]{5.09f,7.31f}){
                        stonework.Box(Wall(seam,y,.16f),V(.44f,.13f,.49f),sand,wallTurn);
                        stonework.Box(Wall(seam,y-.082f,.16f),V(.51f,.071f,.53f),gild,wallTurn);
                    }
                    stonework.surface=FinishID.Brass;
                    for(int k=0;k<12;k++){
                        Vector3 Arch(int n)=>Wall(bay+1.025f*Cos(PI*n/12),7.16f+.409f*Sin(PI*n/12),.205f);
                        stonework.Pole(Arch(k),Arch(k+1),.049f,.049f,gild,7);
                    }
                    stonework.Box(Wall(bay,7.523f,.29f),V(.219f,.219f,.09f),gild,wallTurn*Quaternion.Euler(0,0,45));
                }
            }

            // A real, open-sided bore through a copper hemisphere. Cutting in
            // longitude holds the width of the slot even across the pole.
            const int N=48;
            Vector3 Dome(float i,float j,float r){
                float x=i*PI/N,a=j*PI/N;
                return zenith+V(r*Sin(x),r*Sin(a)*Cos(x),r*Cos(a)*Cos(x));
            }
            for(int i=-24;i<24;i++){
                for(int j=0;j<N;j++){
                    if(i>=-3 && i<3 && j>=2 && j<28)continue;
                    float r=6.31f;
                    roof.surface=FinishID.Copper;
                    var color=Color.Lerp(C(0x174951),verdigris,.62f+.215f*Sin(i*43.7f+j*.72f)+.13f*Cos(j*.45f));
                    roof.Face(Dome(i,j,r),Dome(i+1,j,r),Dome(i+1,j+1,r),Dome(i,j+1,r),color);
                    roof.surface=FinishID.Plaster;
                    roof.Face(Dome(i,j,6.071f),Dome(i,j+1,6.071f),Dome(i+1,j+1,6.071f),Dome(i+1,j,6.071f),midnight);
                    if(i%3==0){
                        stonework.surface=FinishID.Brass;
                        stonework.Pole(Dome(i,j,6.328f),Dome(i,j+1,6.328f),.043f,.043f,gild,7);
                        detail.Pole(Dome(i,j,6.044f),Dome(i,j+1,6.044f),.028f,.028f,gild,6);
                    }
                    if((j*17+13*i+400)%9==0){
                        var here=Dome(i+.47f,j+.52f,6.035f);
                        float size=.014f+.029f*(.5f+.5f*Cos(j*21+i));
                        detail.surface=FinishID.Glow;
                        detail.Oval(here,Vector3.one*size,glow,6,4);
                    }
                }
            }
            foreach(int sign in signs){
                int i=sign*3;
                for(int j=2;j<28;j++){
                    roof.Face(Dome(i,j,6.058f),Dome(i,j+1,6.058f),Dome(i,j+1,6.379f),Dome(i,j,6.379f),gild);
                    stonework.Pole(Dome(i,j,6.38f),Dome(i,j+1,6.38f),.104f,.104f,brass,9);
                    detail.Pole(Dome(i,j,6.04f),Dome(i,j+1,6.04f),.076f,.076f,gild,9);
                }
            }
            foreach(int j in new[]{2,28})for(int i=-3;i<3;i++)
                roof.Face(Dome(i,j,6.061f),Dome(i+1,j,6.061f),Dome(i+1,j,6.37f),Dome(i,j,6.37f),gild);
            // Fill only the four pendentives outside the drum.
            for(int i=0;i<144;i++){
                Vector3 Edge(int j,bool outside){
                    var d=Ring(j*PI/72);
                    return zenith+d*(outside?1/Max(Abs(d.x)/6.61f,Abs(d.z)/7.09f):6.09f);
                }
                roof.surface=FinishID.Slate;
                roof.Face(Edge(i,false),Edge(i,true),Edge(i+1,true),Edge(i+1,false),ink);
                roof.Face(Edge(i,false),Edge(i+1,false),Edge(i+1,true),Edge(i,true),umber);
                float r=i%6==0?.334f:.141f;
                detail.Pole(Edge(i,false)-Up(.22f),Edge(i,false)-Up(.22f)-Ring(i*PI/72)*r,.018f,.018f,brass,6);
            }
            Course(6.29f,.024f,.18f,ink);
            Course(6.31f,.24f,.077f,gild);
            Course(6.066f,-.103f,.182f,umber);
            Course(5.99f,-.256f,.06f,gild);
            // The shell has thickness and blocks flight; only the open
            // meridian aperture has no triangles in the player's path.
            roof.Finish("Meridian shutters and star vault",f,paint,true);
            EastMeridian(stonework);
            StarGallery(f,stonework,detail,deck);
            StarInstrument(f,detail);
            foreach(int side in signs)for(int j=0;j<2;j++)
                Lantern(detail,V(side*5.69f,3.46f,1.33f+10.09f*j));
        }

        // The rear is the wall behind the deep archive. A bronze relief
        // mounted outside depicts the path of the sun over the two ridges.
        void EastMeridian(BayMesh m)
        {
            var wash=C(0x286464);
            var gilt=C(0xe1af5f);
            m.surface=FinishID.Stone;
            for(int i=0;i<13;i++){
                m.Box(V(i-6,.203f,14.144f),V(.984f,.489f,.247f),i%4==1?sand:bone);
                m.Box(V(i-6,.47f,14.16f),V(.994f,.098f,.34f),sand);
            }
            m.Box(V(0,4.037f,14.15f),V(13.32f,.27f,.307f),oak);
            foreach(int side in signs){
                foreach(float x in new[]{2.21f,6.31f}){
                    var c=V(side*x,0,14.162f);
                    m.Pole(c+Up(.49f),c+Up(3.86f),.177f,.135f,sand,12);
                    foreach(float y in new[]{.56f,3.8f}){
                        m.Box(c+Up(y),V(.48f,.168f,.44f),bone);
                        m.Box(c+Up(y+.105f),V(.49f,.043f,.49f),gilt);
                    }
                }
                var panel=V(4.26f*side,2.04f,14.197f);
                m.Box(panel,V(3.08f,2.81f,.098f),ink);
                // Graduated arcs in glazed tiles over a stepped horizon.
                for(int i=-6;i<=6;i++)for(int j=-5;j<=5;j++){
                    float k=Cos(i*1.7f+j*2.95f)*.07f;
                    float ridge=1.87f*Sin(i*.55f+side)-2.65f;
                    var colour=j<ridge?wash:Color.Lerp(ink,C(0x497d90),.37f-.05f*j);
                    m.Box(panel+V(i*.228f,j*.249f,.056f),V(.222f,.243f,.028f),colour*(1+k));
                }
                for(int i=0;i<6;i++){
                    float u=-1.23f+.49f*i;
                    Vector3 Star(float x)=>panel+V(x,.19f+.61f*Cos(1.31f*x)+side*.27f*x,.103f);
                    m.Pole(Star(u),Star(u+.49f),.018f,.018f,gilt,6);
                    m.Box(Star(u)+Vector3.forward*.013f,V(.105f,.105f,.039f),bone,Quaternion.Euler(0,0,45));
                }
                m.Box(panel-Up(1.416f),V(3.28f,.12f,.39f),sand);
                for(int i=0;i<24;i++){
                    Vector3 Hood(int k)=>panel+V(1.62f*Cos(k*PI/24),1.32f+.489f*Sin(k*PI/24),.094f);
                    m.Pole(Hood(i),Hood(i+1),.077f,.077f,wash,8);
                }
            }
            m.surface=FinishID.Brass;
            var origin=V(0,2.178f,14.235f);
            m.Pole(origin-Vector3.forward*.09f,origin,1.62f,1.58f,ink,64);
            m.Pole(origin,origin+Vector3.forward*.098f,.48f,.42f,gilt,48);
            for(int k=0;k<96;k++){
                Vector3 Tick(float r,int i)=>origin+V(Sin(i*PI/48)*r,Cos(i*PI/48)*r,.046f);
                foreach(float r in new[]{.592f,1.209f,1.557f})
                    m.Pole(Tick(r,k),Tick(r,k+1),.026f,.026f,gilt,6);
                m.Pole(Tick(1.49f,k),Tick(k%4==0?1.24f:1.38f,k),.015f,.015f,gilt,6);
                if(k%4==0)m.Pole(Tick(.493f,k),Tick(k%8==0?1.141f:.811f,k),.088f,.007f,gilt,8);
            }
        }

        void StarGallery(Transform f,BayMesh m,BayMesh details,float y)
        {
            const float start=2.37f,run=8.53f;
            var darkWood=C(0x603f34);
            void Walkway(float x,float z,float w,float l){
                var center=V(x,y-.151f,z);
                Block(f,center,V(w,.302f,l));
                m.surface=FinishID.Oak;
                m.Box(center,V(w,.26f,l),oak);
                int boards=CeilToInt(l/.208f);
                for(int k=0;k<boards;k++)
                    m.Box(V(x,y-.015f,z+l*((k+.5f)/boards-.5f)),V(w,.032f,l/boards-.005f),cider*(.84f+.123f*Cos(k*35)));
            }
            Walkway(0,12.43f,12.87f,3.08f);
            Walkway(5.136f,6.6f,2.52f,8.6f);
            Walkway(0,1.16f,12.87f,2.32f);
            var a=V(-5.03f,.02f,start);var b=V(-5.03f,y,start+run);
            var tilt=Quaternion.LookRotation(b-a);
            Block(f,(a+b)*.5f-tilt*Up(.124f),V(2.51f,.25f,(b-a).magnitude+.086f),tilt);
            for(int k=0;k<27;k++){
                var p=Vector3.Lerp(a,b,(k+.5f)/27);
                m.Box(p-Up(.087f),V(2.53f,.222f,.332f),darkWood);
                m.Box(p+V(0,.015f,-.15f),V(2.55f,.048f,.045f),brass);
            }
            m.Box((a+b)*.5f-tilt*Up(.224f),V(2.53f,.229f,(b-a).magnitude),oak,tilt);
            void Rail(Vector3 p,Vector3 q){
                var d=q-p;
                var dir=Quaternion.LookRotation(d);
                Block(f,(p+q)*.5f+Up(.506f),V(.11f,1.076f,d.magnitude+.027f),dir);
                int n=CeilToInt(d.magnitude/.26f);
                for(int k=0;k<=n;k++){
                    var foot=p+d*(k/(float)n);
                    bool post=k%5==0||k==n;
                    float w=post?.064f:.022f;
                    details.surface=FinishID.Brass;
                    details.Pole(foot,foot+Up(.992f),w,w*.78f,brass,8);
                    if(post)details.Oval(foot+Up(1.082f),Vector3.one*.089f,brass,9,5);
                    else details.Oval(foot+Up(.58f),V(.044f,.142f,.044f),jade,7,5);
                }
                m.Box((p+q)*.5f+Up(1.017f),V(.14f,.093f,d.magnitude+.06f),oak,dir);
                m.Box((p+q)*.5f-Up(.07f),V(.16f,.241f,d.magnitude+.06f),darkWood,dir);
            }
            Rail(a+Vector3.right*1.21f,b+Vector3.right*1.21f);
            Rail(V(-3.83f,y,10.95f),V(3.93f,y,10.95f));
            Rail(V(3.93f,y,10.95f),V(3.93f,y,2.26f));
            Rail(V(3.93f,y,2.26f),V(-6.24f,y,2.26f));
            foreach(float z in new[]{2.24f,11.04f})foreach(int s in signs){
                var foot=V(3.98f*s,0,z);
                m.surface=FinishID.Stone;
                m.Pole(foot,foot+Up(4.35f),.186f,.158f,bone,16);
                foreach(float h in new[]{.2f,.44f,3.81f,4.05f}){
                    m.Pole(foot+Up(h-.083f),foot+Up(h),.309f,.29f,brass,16);
                    m.Pole(foot+Up(h),foot+Up(h+.14f),.302f,.242f,sand,16);
                }
                Block(f,foot+Up(2.1f),V(.385f,4.2f,.385f));
            }
            for(int i=0;i<6;i++){
                var p=V(-5.16f+i*2.07f,0,13.45f);
                Table(f,details,p,2,.63f,.99f);
                if(i==1||i==4)StudyBooks(details,p+Up(1.006f));
                if(i==2||i==3)ShopLamp(details,p+V(.12f,1.01f,-.032f),jade);
            }
        }
        void StarInstrument(Transform f,BayMesh m)
        {
            // A split yoke supports the long refractor at its actual trunnion.
            // The counterweight and fine-focus train share the same pivot.
            var center=V(0,0,7.89f);
            var pole=V(0,3.14f,7.89f);
            m.surface=FinishID.Stone;
            m.Pole(center,pole-Up(.59f),.689f,.265f,ink,24);
            foreach(float y in new[]{.08f,.26f,2.45f,2.58f})
                m.Pole(center+Up(y-.054f),center+Up(y+.061f),y<1?.765f:.452f,y<1?.735f:.43f,brass,32);
            Block(f,center+Up(1.55f),V(1.23f,3.1f,1.23f));
            foreach(int s in signs){
                var v=Vector3.right*(s*.577f);
                m.Pole(pole+v-Up(.73f),pole+v,.12f,.133f,cider,12);
                m.Pole(pole+v*.72f,pole+v*1.27f,.275f,.276f,brass,32);
                for(int k=0;k<28;k++){
                    float angle=PI*k/14;
                    m.Box(pole+v+V(0,.294f*Sin(angle),.294f*Cos(angle)),V(.12f,.05f,.067f),oak,Quaternion.Euler(-angle*Rad2Deg,0,0));
                }
            }
            var tube=new BayMesh{surface=FinishID.Brass};
            Vector3 Along(float z)=>Vector3.forward*z;
            tube.Pole(Along(-2.71f),Along(-1.64f),.109f,.166f,brass,24);
            tube.Pole(Along(-1.64f),Along(3.75f),.251f,.381f,jade,40);
            tube.Pole(Along(3.75f),Along(4.41f),.454f,.526f,ink,40);
            tube.Pole(Along(4.464f),Along(4.475f),.484f,.459f,C(0x66abc4),40);
            foreach(float z in new[]{-2.72f,-2.47f,-1.76f,-.8f,0,.86f,2.67f,3.54f,3.78f,4.4f}){
                float r=z< -1.8f?.146f:z>3.7f?.538f:.306f+(z+1.64f)*.025f;
                tube.Pole(Along(z-.058f),Along(z+.058f),r,r,brass,40);
            }
            tube.Pole(Along(-2.79f),Along(-2.69f),.126f,.131f,dark,24);
            tube.Pole(V(.16f,.13f,-1.46f),V(.42f,.22f,2.55f),.073f,.11f,brass,16);
            sidereal=tube.Scenery("Equatorial refractor",f,paint);
            sidereal.localPosition=pole;
            var clockwork=new BayMesh();
            Orrery(clockwork,Vector3.zero,1.4f);
            brassSky=clockwork.Scenery("Sidereal train",f,paint);
            brassSky.localPosition=V(3.88f,2.26f,7.16f);
            m.Pole(V(3.88f,0,7.16f),V(3.88f,1.94f,7.16f),.53f,.17f,ink,18);
            Block(f,V(3.88f,1.51f,7.16f),V(1.55f,3.02f,1.55f));
            // Concentric engraved circles and an eight-direction wind rose.
            m.surface=FinishID.Brass;
            for(int j=0;j<144;j++){
                Vector3 Mark(float r,int k)=>center+Ring(PI*k/72)*r+Up(.028f);
                foreach(float r in new[]{1.16f,2.41f,2.94f})
                    m.Pole(Mark(r,j),Mark(r,j+1),.021f,.021f,brass,6);
                m.Pole(Mark(j%9==0?2.46f:2.72f,j),Mark(2.93f,j),.015f,.015f,brass,6);
                if(j%18==0){
                    m.Face(Mark(1.03f,j-3),Mark(2.341f,j),Mark(1.03f,j),Mark(1.03f,j),sand);
                    m.Face(Mark(1.03f,j),Mark(2.341f,j),Mark(1.03f,j+3),Mark(1.03f,j+3),jade);
                }
            }
        }
    }
}
