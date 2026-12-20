using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    readonly Figure[] castRig=new Figure[10];
    Transform MakePerson(int id)
    {
        var person=castRig[id]=new Figure(id,bay,lightInk,Cameo);
        return person.actor;
    }

    // The player can stop time to read dialogue. The speaker still breathes
    // and blinks, even when the rest of the world stops updating.
    void PersonTick(float dt)
    {
        Shader.SetGlobalFloat("_CameoLantern",Inside||bay.InAureliaRoom(Here)||InLodge||InBoutique?1:0);
        for(int i=2;i<castRig.Length;i++)
        {
            var p=castRig[i];
            if(p==null || (Here-p.actor.position).sqrMagnitude>75*75)continue;
            if(i==8 || page==Page.Talk && encounter==i)p.Listen(Here,dt);
            p.Perform(dt,page==Page.Talk && encounter==i);
        }
    }

    sealed partial class Figure
    {
        public readonly Transform actor;
        readonly Transform head,eyes,body,gesture,support;
        readonly int id;
        readonly bool elder,aquatic,suit,robe,resident,student,traveller;
        readonly Color skin,cloth,hair,iris;
        static readonly Color ink=C(0x1a1928),gold=C(0xefbd69),pearl=C(0xfff2d6),
            navy=C(0x183054),rust=C(0x8e3828),jade=C(0x2cd6bb);
        static readonly int[] both={-1,1};
        float phase,talking;

        public Figure(int index,BayIsland bay,Material lit,Material surface,int neighbor=-1,bool local=false,bool junior=false,bool guest=false)
        {
            role=neighbor;
            resident=local;student=junior;traveller=guest;
            id=index;
            royal=id==8;
            finish=surface;
            phase=index*1.427f+role*.951f;
            elder=id==5;aquatic=id==3;suit=id==7||id==9;robe=id==4||elder||id==8;
            cloth=C(Dyes[id]);
            skin=C(id switch{
                2=>0x7ac2aa,3=>0x69a9c4,4=>0xf3b293,5=>0xe6ae85,
                6=>0xb87448,7=>0x975035,8=>0xeed3c9,_=>0xd2956b});
            hair=C(id switch{
                2=>0x1b473e,3=>0x132b55,4=>0x241b2d,5=>0xeae6e1,
                6=>0x48221d,7=>0x2b191c,8=>0xd1dbff,_=>0x482a33});
            iris=C(id==8?0x5549b7:id==2||id==3?0x15605f:0x533323);
            if(royal)
            {
                skin=C(0xffc7ac);
                cloth=C(0x205691);
                hair=C(0x622b43);
                iris=C(0x293779);
            }
            if(Villager)
            {
                elder=role==0||role==8 && !student;
                suit=true;
                robe=false;
                cloth=C(Aprons[role]);
                hair=C(student && role==8?0x8a412e:Styles[role]);
                skin=C(Tones[role]);
                iris=C(role%3==1?0x36636c:role%3==2?0x724424:0x586e3e);
                if(traveller)
                {
                    // Passers-by should not be doubles of the nearby shopkeepers.
                    hair=C(Styles[(role+3)%Styles.Length]);
                    cloth=Color.Lerp(C(Aprons[(role+4)%Aprons.Length]),ink,.21f);
                    skin=C(Tones[(role+2)%Tones.Length]);
                    elder=role==5;
                }
            }
            actor=new GameObject(Stations[id].speaker).transform;
            actor.SetParent(bay.root,false);
            actor.position=Stations[id].at;
            actor.rotation=Yaw(id==5||id==4?-90:180);
            float size=id switch {2=>.86f,3=>1.04f,4=>.94f,5=>1.06f,6=>1.01f,7=>.96f,8=>.647f,_=>.964f};
            actor.localScale=Vector3.one*size;
            if(!aquatic && !Villager)BayIsland.Block(bay.root,actor.position+Vector3.up*.855f*size,V(.473f,1.71f,.404f)*size);
            var baseMesh=new BayMesh();var coat=new BayMesh();
            var face=new BayMesh();var light=new BayMesh();var sight=new BayMesh();
            var hand=new BayMesh();var offHand=Villager?new BayMesh():coat;
            Face(face,sight,light);
            if(royal)
            {
                Coronation(face,light);
                Winter(baseMesh,coat,hand);
            }
            else
            {
                if(Villager)TownLocks(face);
                else Locks(face,light);
                Tailor(baseMesh,coat,hand,offHand);
                if(Villager)
                {
                    if(traveller)TravellingCoat(coat);
                    else AtWork(coat);
                    if(resident)LocalDetails(face,coat);
                    Loft(baseMesh,navy,0,20,0,Level(.841f,.191f,.136f),Level(.95f,.199f,.138f));
                }
            }
            pelvis=baseMesh.Finish("Hem and boots",actor,finish);
            body=coat.Finish("Coat",actor,finish);
            // The shoulder pivot is the true sleeve centre. Each townsperson
            // can counter-swing both arms without pulling away from the collar.
            var pivot=V(Villager?Shoulders-.023f:royal?.175f:elder||id==6?.199f:.179f,1.414f,0);
            if(Villager)
            {
                support=new GameObject("Balancing arm").transform;
                support.SetParent(body,false);
                support.localPosition=V(-pivot.x,pivot.y,0);
                offHand.Finish("Left sleeve",support,finish).localPosition=-support.localPosition;
            }
            gesture=new GameObject("Speaking arm").transform;
            gesture.SetParent(body,false);gesture.localPosition=pivot;
            hand.Finish("Sleeve",gesture,finish).localPosition=-pivot;
            if(Articulated)
            {
                // Upper sleeves and forearms are built before either shoulder exists.
                rightElbow.SetParent(gesture,false);
                rightElbow.localPosition-=pivot;
                leftElbow.SetParent(support,false);
                leftElbow.localPosition-=support.localPosition;
            }
            head=face.Finish("Portrait",body,finish);
            head.localPosition=V(0,1.68f,.012f);
            eyes=sight.Finish("Gaze",head,finish,false,false);
            pupils=pupilMesh.Finish("Iris",eyes,finish,false,false);
            brows=browMesh.Finish("Brow",head,finish,false,false);
            mouth=mouthMesh.Finish("Speech",head,finish,false,false);
            mouth.localPosition=V(0,-MouthLine,0);
            if(resident)
            {
                head.localScale=Vector3.one*(student?1.44f:role==0?1.22f:1.15f+.03f*Sin(role*3));
                if(!student)FitTrade();
            }
            else if(traveller)head.localScale=Vector3.one*(1.129f+.029f*Cos(role*2));
            else if(royal)head.localScale=Vector3.one*1.82f;
            else if(!Villager)head.localScale=Vector3.one*(elder?1.04f:id==7?1.085f:id==4||id==9?1.121f:1.069f);
            if(!Villager)light.Finish("Jewels",head,lit,false,false);
            if(royal)Drape();
        }

        public void Perform(float dt,bool speaking,float walking=0,bool offDuty=false)
        {
            phase+=dt;
            talking=MoveTowards(talking,speaking?1:0,dt*3);
            float breath=Sin(phase*2.1f),word=Sin(phase*3.73f);
            body.localPosition=V(.003f*Sin(phase),.004f*breath,0);
            head.localRotation=Quaternion.Euler(1.5f+breath+talking*word*2,
                3.4f*Sin(phase*.87f),1.8f*Sin(phase*1.41f));
            float blink=Abs(Repeat(phase,3.46f)-1.73f);
            eyes.localScale=V(1,SmoothStep(.075f,1,Clamp01(blink/.096f)),1);
            float sentence=SmoothStep(0,1,Clamp01(.75f+Sin(phase*2.87f)));
            float vowel=sentence*talking*Clamp01(.42f+.46f*Sin(phase*17)+.32f*Cos(phase*11));
            openness=Lerp(openness,vowel,1-Exp(-23*dt));
            mouth.localScale=V(1-.13f*openness,1+openness*.82f,1);
            brows.localPosition=V(0,(.0019f*sentence+.0008f*word)*talking,.0002f);
            pupils.localPosition=V(.0015f*(Sin(phase*.87f)*-.63f+Sin(phase*3.62f)*.12f+talking*.41f),
                -.0007f+.00074f*Sin(phase*1.6f),0);
            gesture.localRotation=Quaternion.Euler(-2-breath*2-talking*(18+word*7),-talking*18,talking*7);
            if(royal)Wind(dt,word);
            else if(!Villager)
            {
                float focus=Clamp01(talking);
                float tilt=id==7?6.4f:elder?2.5f:id==4?-3f:1;
                float drift=Sin(phase*.85f);
                head.localRotation*=Quaternion.Euler(tilt*(1-focus)+focus*(2.7f*word+1.5f),focus*(attention*.54f+2*drift),drift*tilt*.61f);
                if(id==7)eyes.localScale=Vector3.Scale(eyes.localScale,V(1,.86f+.14f*focus,1));
                if(elder)gesture.localRotation*=Quaternion.Euler(1+4*Sin(phase),2*drift,-4+3*Cos(phase*.56f));
                if(id==9)gesture.localRotation*=Quaternion.Euler(-18*focus,0,-6*focus);
            }
            if(Villager)Stroll(dt,walking,offDuty);
        }

        // Each level stores height, two elliptical radii and the fore-aft
        // centre. Smooth adjacent normals preserve the shape of the jaw and
        // the taper of the cloth without one object per section.
        static void Loft(BayMesh m,Color color,float shift,int n,float pleat,params Vector4[] levels)
        {
            Vector3 At(int index,float a)
            {
                Vector4 h=levels[Clamp(index,0,levels.Length-1)];
                float f=1+pleat*(Sin(13*a+h.x)+.46f*Sin(7*a-h.x));
                return V(shift+Sin(a)*h.y*f,h.x,h.w+Cos(a)*h.z*f);
            }
            for(int i=0;i<levels.Length;i++)
            for(int j=0;j<=n;j++)
            {
                float t=2*PI*j/n;
                var normal=Vector3.Cross(At(i,t+.02f)-At(i,t-.02f),At(i+1,t)-At(i-1,t)).normalized;
                float tint=.955f+.045f*Cos(t)+pleat*Sin(t*13);
                int k=m.Point(At(i,t),normal,color*tint);
                if(i>0 && j>0)m.Quad(k-n-2,k-n-1,k,k-1);
            }
        }
        static Vector4 Level(float y,float x,float depth,float z=0)=>new(y,x,depth,z);

        // Cubic swept locks, seams and ribbons. Parallel-transport the cross
        // section around bends so a strand will not flip at the crown.
        static void Strand(BayMesh m,Color color,float start,float end,
            Vector3 a,Vector3 b,Vector3 c,Vector3 d,int steps=9,float flat=.72f)
        {
            Vector3 P(float t)
            {
                float u=1-t;
                return a*(u*u*u)+b*(3*u*u*t)+c*(3*u*t*t)+d*(t*t*t);
            }
            var right=Abs((b-a).normalized.x)>.91f?Vector3.up:Vector3.right;
            const int n=6;
            for(int j=0;j<=steps;j++)
            {
                float t=j/(float)steps;
                var forward=(P(t+.01f)-P(t-.01f)).normalized;
                var up=Vector3.Cross(forward,right).normalized;
                right=Vector3.Cross(up,forward).normalized;
                float radius=Lerp(start,end,t*t);
                for(int i=0;i<=n;i++)
                {
                    float phi=2*PI*i/n;
                    var side=right*Cos(phi);var height=up*Sin(phi);
                    int k=m.Point(P(t)+(side+height*flat)*radius,(side+height/flat).normalized,
                        color*(.96f+.04f*Sin(phi)));
                    if(j>0 && i>0)m.Quad(k-n-2,k-n-1,k,k-1);
                }
            }
        }

        void Locks(BayMesh m,BayMesh lit)
        {
            var highlight=Color.Lerp(hair,pearl,.28f);
            m.Oval(V(0,.044f,-.039f),V(.112f,.112f,.12f),hair,28,13);
            m.Oval(V(0,.091f,-.007f),V(.103f,.066f,.114f),hair,24,10);
            float length=elder?.558f:aquatic?.359f:id==4?.18f:.102f;
            // Sweep a hairline from an offset part to each temple. Alternate
            // larger locks with fine highlights following the same comb.
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                for(int i=0;i<13;i++)
                {
                    float t=i/12f;
                    var start=X(.014f*s,.075f+.073f*t,.094f-.124f*t);
                    var a=X(.064f,.069f+.083f*t,.118f-.126f*t);
                    var b=X(.125f,.061f+.062f*t,.04f-.134f*t);
                    var end=X(.098f,-.074f-.072f*t,-.042f-.058f*t);
                    Strand(m,hair*(.86f+.18f*Sin(3*i)),.021f,.006f,start,a,b,end,12);
                    var rim=X(.002f,.013f,.005f);
                    if(i%2==0)Strand(m,highlight,.002f,.0004f,start+rim,a+rim,b+rim,end,12);
                }
                for(int i=0;i<10;i++)
                {
                    float t=i/9f;
                    var start=X(.093f*t,.101f,-.064f);
                    var a=X(.148f*t,.016f,-.194f+.116f*t);
                    var b=X(.114f*t,-.71f*length,-.147f+.067f*Sin(2*t));
                    var end=X(.129f*t+.032f*Sin(i),-length*(.89f+.11f*Cos(i)),-.21f+.046f*Cos(i));
                    Strand(m,i%3==0?highlight:hair,.033f,.001f,start,a,b,end,14);
                }
                if(elder)
                {
                    Strand(m,hair,.015f,.001f,X(.09f,.047f,.055f),X(.139f,-.088f,.095f),
                        X(.096f,-.163f,.186f),X(.14f,-.328f,.187f),16);
                    for(int i=0;i<11;i++)
                    {
                        float t=i/10f;
                        var start=X(.006f+.068f*t,-.094f+.056f*t,.095f-.047f*t);
                        var end=X(.008f+t*.044f,-.52f+.147f*t+.027f*Cos(i*2),.247f-.036f*t);
                        Strand(m,i%3==0?C(0xbcb8bb):hair,.016f,.0003f,start,X(.015f+.091f*t,-.19f,.183f),
                            X(.023f+.024f*t,-.254f,.149f),end,16);
                        Strand(m,i%3==0?pearl:hair,.009f,.0003f,
                            X(.005f+.009f*t,-.054f,.114f),X(.06f,-.064f,.129f),
                            X(.066f+.019f*t,-.105f,.154f),X(.057f+.025f*t,-.2f,.19f));
                    }
                    Strand(m,pearl,.006f,.0002f,X(.02f,.022f,.115f),X(.048f,.042f,.111f),
                        X(.077f,.036f,.093f),X(.104f,.057f,.063f));
                }
                if(id==4||elder)
                {
                    var pin=elder?X(.147f,.17f,-.053f):X(.172f,.081f,-.081f);
                    m.Pole(V(0,pin.y,pin.z),pin,.005f,.003f,gold);
                    lit.Oval(pin,V(.008f,.014f,.008f),jade,8,6);
                    if(!elder)
                    {
                        m.Oval(X(.09f,.064f,-.086f),Vector3.one*.064f,hair,14,8);
                        for(int i=0;i<5;i++)
                            m.Oval(X(.114f+.029f*Cos(i*1.257f),.066f+.029f*Sin(i*1.257f),-.001f),
                                V(.018f,.019f,.01f),i%2==0?cloth:pearl,10,7);
                    }
                }
                if(id==2||aquatic)
                {
                    var tip=X(.218f,.125f,-.051f);
                    Strand(m,skin,.044f,.002f,X(.092f,-.028f,0),X(.126f,.008f,0),X(.174f,.071f,0),tip);
                    for(int i=0;i<6;i++)
                    {
                        var root=X(.091f,.016f,-.03f);
                        var top=X(.139f+.026f*i,.22f-.076f*i,-.142f);
                        Strand(m,i%2==0?cloth:jade,.027f,.002f,root,X(.135f,0,-.09f),
                            X(.172f,.13f-i*.033f,-.154f),top);
                        lit.Oval(top,Vector3.one*.009f,jade,8,5);
                    }
                }
                if(id==9)
                {
                    m.Oval(X(.111f,-.011f,0),V(.022f,.052f,.043f),navy,14,9);
                    m.Pole(X(.126f,-.01f,0),X(.136f,-.01f,0),.027f,.025f,gold,16);
                    lit.Oval(X(.139f,-.01f,0),V(.003f,.009f,.009f),jade,8,5);
                    Strand(m,navy,.009f,.009f,X(.133f,0,0),X(.113f,.127f,0),X(.073f,.164f,0),X(0,.166f,0));
                }
                if(id==7)
                    for(int i=0;i<12;i++)
                    {
                        float phi=PI*i/12;
                        m.Oval(X(.097f*Sin(phi),.105f+.022f*Cos(3*phi),.106f*Cos(phi)-.03f),
                            V(.046f,.049f,.049f),hair*(1+.19f*Cos(i)),10,7,.053f);
                    }
            }
            if(!Villager && id is 7 or 9 or 4 or 5)
            {
                foreach(int s in both)
                {
                    for(int j=0;j<4;j++)
                    {
                        float k=.004f*j, fringe=id==9?.102f:elder?.153f:.087f;
                        var a=V(.061f*s,.088f,.082f);
                        var d=V((.082f+k)*s,-fringe+j*.012f,.049f);
                        Strand(m,Color.Lerp(hair,pearl,.07f*j),.007f,.00032f,a,
                            V((.118f+k)*s,.058f,.051f+k),V((.076f+k)*s,.001f,.086f-k),d,20,.59f);
                    }
                    if(id==7)
                    {
                        Strand(m,Color.Lerp(skin,rust,.44f),.00075f,.00008f,Cheek(.027f*s,-.014f,.001f),
                         Cheek(.041f*s,-.019f,.002f),Cheek(.055f*s,-.017f,.002f),Cheek(.059f*s,-.013f,.001f));
                    }
                }
            }
            if(elder||id==7)
            {
                m.Oval(V(0,.151f,-.063f),Vector3.one*(elder?.069f:.089f),hair,18,11);
                m.Pole(V(0,.124f,-.062f),V(0,.152f,-.062f),.077f,.074f,gold,22);
                m.Oval(V(0,.149f,.013f),V(.015f,.018f,.009f),jade,10,7);
            }
            if(id==6)
            {
                for(int j=0;j<8;j++)
                    m.Oval(V(0,.076f+j*.013f,-.01f),V(.151f-j*.004f,.041f,.158f-j*.006f),
                        j%2==0?cloth:C(0xc45530),20,9);
                m.Oval(V(0,.101f,.143f),V(.031f,.039f,.012f),gold,14,8);
                m.Oval(V(0,.101f,.151f),V(.017f,.022f,.01f),jade,14,8);
            }
        }

        void Tailor(BayMesh baseMesh,BayMesh coat,BayMesh hand,BayMesh offHand)
        {
            Color dye=Villager?cloth:elder?C(0xf6efda):id==7?C(0xb6cdda):id==9?C(0x506077):cloth;
            Color facing=Villager?Color.Lerp(ink,cloth,.27f):elder?C(0x18666c):id==4?C(0x72253d):navy;
            float width=Villager?Shoulders:elder||id==6?.222f:.202f;
            float waist=suit?.142f:robe?.163f:.158f;
            float ribs=robe?.033f:.015f;
            if(aquatic)
            {
                Loft(baseMesh,C(0x11727f),0,28,.033f,
                    Level(.052f,.035f,.033f,-.49f),Level(.121f,.082f,.067f,-.33f),
                    Level(.339f,.092f,.091f,-.197f),Level(.621f,.144f,.133f,-.017f),
                    Level(.881f,.19f,.148f),Level(1.005f,.169f,.12f));
                foreach(int s in both)
                    Strand(baseMesh,cloth,.112f,.008f,V(0,.094f,-.417f),V(.232f*s,.083f,-.461f),
                        V(.28f*s,.086f,-.639f),V(.386f*s,.135f,-.758f),14,.206f);
            }
            else foreach(int s in both)
            {
                float leg=.109f*s,step=.034f*s;
                if(Villager){WalkingLeg(s,facing);continue;}
                var shoe=baseMesh;
                Loft(shoe,facing,leg,18,.02f,
                    Level(.089f,.058f,.06f,step),Level(.347f,.069f,.082f,step-.012f),
                    Level(.482f,.062f,.073f,step),Level(.538f,.071f,.08f,step+.021f),
                    Level(.798f,.096f,.114f),Level(.923f,.098f,.129f),Level(.99f,.082f,.117f));
                Loft(shoe,ink,leg,18,.015f,
                    Level(.004f,.066f,.142f,.063f+step),Level(.036f,.067f,.142f,.063f+step),
                    Level(.079f,.067f,.125f,.043f+step),Level(.127f,.061f,.076f,step),
                    Level(.219f,.064f,.073f,step),Level(.233f,.072f,.081f,step));
                shoe.Pole(V(leg,.213f,step),V(leg,.228f,step),.077f,.078f,gold,18);
            }
            if(!aquatic && !suit)
            {
                float hem=robe?.092f:id==6?.49f:.685f;
                float skirt=robe?.339f:.265f;
                Loft(baseMesh,facing,0,40,.054f,Level(hem,skirt,.226f),
                    Level(hem+.081f,skirt-.01f,.221f),Level(.854f,.228f,.154f),Level(1.068f,.164f,.119f));
                Loft(baseMesh,gold,0,40,.054f,Level(hem+.008f,skirt+.001f,.228f),
                    Level(hem+.03f,skirt,.228f));
                for(int k=-3;k<=3;k++)
                {
                    float t=k*.078f;
                    Strand(baseMesh,k==0?gold:dye,k==0?.012f:.026f,.007f,V(.4f*t,1.047f,.126f),
                        V(t*.61f,.866f,.176f),V(t*.8f,hem+.14f,.246f-.84f*t*t),V(t,hem+.023f,.235f-.9f*t*t));
                }
            }
            Loft(coat,dye,0,32,ribs,
                Level(.827f,.198f,.149f),Level(.905f,.204f,.148f),
                Level(1.027f,waist,.111f),Level(1.138f,waist+.009f,.123f),
                Level(1.29f,width-.016f,.148f,.01f),Level(1.399f,width+.017f,.126f),
                Level(1.462f,width,.103f),Level(1.503f,.099f,.091f),Level(1.512f,.062f,.064f));
            Loft(coat,skin,0,18,0,Level(1.451f,.069f,.067f),Level(1.56f,.055f,.059f),
                Level(1.638f,.064f,.056f,.007f));
            Loft(coat,facing,0,32,.01f,Level(.987f,waist+.039f,.137f),Level(1.043f,waist+.022f,.134f),
                Level(1.094f,waist+.026f,.136f));
            coat.Oval(V(0,1.04f,.139f),V(.058f,.047f,.013f),gold,15,8);
            coat.Oval(V(0,1.04f,.15f),V(.041f,.032f,.011f),cloth,12,7);
            foreach(int s in both)
            {
                Vector3 X(float x,float y,float z)=>V(x*s,y,z);
                var sleeve=s>0?hand:offHand;
                var shoulder=X(width-.023f,1.414f,0);
                var elbow=X(robe?.287f:Villager?width+.04f:.246f,1.119f,.043f);
                var wrist=X(robe?.282f:.219f,.916f,robe?.233f:.146f);
                var cuff=robe?.14f:Articulated?.048f:.059f;
                sleeve.Oval(shoulder,V(.093f,.086f,.089f)*(Articulated?.828f:Villager?.9f:1),dye,16,9);
                Strand(sleeve,dye,Articulated?.075f:Villager?.083f:.093f,robe?.116f:Articulated?.064f:.076f,shoulder,X(width+.008f,1.36f,0),
                    X(width+.046f,1.229f,.01f),elbow,11,1.03f);
                if(Articulated)sleeve=new BayMesh();
                sleeve.Oval(elbow,Vector3.one*(robe?.118f:Articulated?.066f:.077f),dye,15,9);
                Strand(sleeve,dye,robe?.117f:Articulated?.066f:.078f,cuff,elbow,elbow+X(.008f,-.064f,.023f),
                    wrist+X(.013f,.067f,-.053f),wrist,10,1);
                var axis=(wrist-elbow).normalized;
                sleeve.Pole(wrist-axis*.061f,wrist,cuff+.014f,cuff+.012f,facing,18);
                sleeve.Pole(wrist-axis*.021f,wrist-axis*.009f,cuff+.014f,cuff+.014f,gold,18);
                var palm=wrist+axis*.043f;
                if(Articulated && s>0)grip=palm-elbow;
                if(Articulated)
                {
                    var braid=Color.Lerp(facing,pearl,.36f);
                    var p=wrist-axis*.043f+X(.061f,0,0);
                    sleeve.Oval(p,V(.005f,.008f,.009f),gold,8,4);
                    Strand(sleeve,braid,.0029f,.0018f,elbow+X(.064f,0,0),elbow+X(.087f,-.086f,.014f),
                        p+X(.003f,.05f,-.035f),p,9);
                }
                sleeve.Oval(palm,V(.028f,.059f,.045f),skin,16,10);
                for(int i=0;i<4;i++)
                {
                    float span=.071f-.005f*Abs(1-i)-.011f*(i==3?1:0);
                    var knuckle=palm+axis*.028f+X(.003f,.008f,.023f-.017f*i);
                    Strand(sleeve,skin,.01f,.0066f,knuckle,knuckle+X(-.002f,-.025f,.016f),
                        knuckle+X(-.012f,-span,.015f),knuckle+X(-.03f,-span,.01f),9);
                }
                Strand(sleeve,skin,.018f,.009f,palm+X(-.01f,.005f,.018f),
                    palm+X(-.032f,.013f,.034f),palm+X(-.042f,-.023f,.039f),
                    palm+X(-.035f,-.033f,.045f),9);
                if(Articulated)
                {
                    var joint=Pivot(sleeve,"Cuff and hand",actor,elbow);
                    if(s<0)leftElbow=joint;else rightElbow=joint;
                }
                // Faced collar, narrow braid and hanging ties.
                var cross=robe?X(-.11f,1.071f,.132f):X(.066f,1.077f,.135f);
                var collar=X(.086f,1.49f,.048f);
                Strand(coat,facing,.036f,.021f,collar,X(.172f,1.405f,.147f),
                    X(.08f,1.31f,.192f),cross,16,.497f);
                Strand(coat,gold,.006f,.004f,collar+X(.004f,0,.019f),X(.174f,1.405f,.164f),
                    X(.079f,1.31f,.214f),cross+X(.001f,0,.013f),16);
                if(robe)
                {
                    for(int i=0;i<7;i++)
                    {
                        float a=i*PI/7;
                        coat.Oval(X(.16f+.026f*Cos(a),1.402f+.02f*Sin(a),.103f),
                            V(.012f,.013f,.008f),pearl,7,5);
                    }
                    Strand(coat,gold,.007f,.004f,X(.079f,1.048f,.132f),X(.172f,.931f,.188f),
                        X(.105f,.83f,.168f),X(.128f,.684f,.204f));
                    coat.Oval(X(.128f,.684f,.204f),V(.019f,.041f,.019f),jade,10,6);
                }
            }
            if(suit && !Villager)
            {
                for(int i=0;i<8;i++)
                    coat.Oval(V(0,1.106f+.04f*i,.139f+.022f*Sin(i*.41f)),Vector3.one*.009f,gold,8,5);
                coat.Box(V(-.119f,1.344f,.148f),V(.082f,.102f,.017f),navy);
                coat.Box(V(-.119f,1.363f,.159f),V(.066f,.026f,.008f),cloth);
                for(int i=-1;i<=1;i++)
                    coat.Box(V(-.12f+.021f*i,1.321f,.159f),V(.013f,.012f,.008f),pearl);
            }
            if(!Villager && (id==6||id==2))
            {
                Strand(coat,rust,.037f,.024f,V(.19f,1.443f,.058f),V(.113f,1.342f,.201f),
                    V(-.148f,1.05f,.174f),V(-.21f,.928f,.095f),18,.512f);
                coat.Oval(V(-.183f,.921f,.162f),V(.105f,.117f,.068f),C(0x603123),16,9);
                coat.Oval(V(-.183f,.964f,.19f),V(.108f,.067f,.046f),rust,12,7);
                coat.Oval(V(-.183f,.943f,.239f),Vector3.one*.014f,gold);
            }
        }
    }
}
