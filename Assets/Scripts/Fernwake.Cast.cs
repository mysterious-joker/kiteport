using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    readonly Transform[] actors=new Transform[10],gates=new Transform[6],flowersToWake=new Transform[3];
    Transform meteorShower,replyVessel,glyphs;
    static readonly int[] Dyes={0xf5ad38,0xff811f,0x44c8a2,0x04a4df,0xc64452,0x5bd9c4,0xe27237,0x48e4f1,0xb6a4ff,0xffd56d};

    void SetUpStory()
    {
        lightInk=new Material(Resources.Load<Shader>("Lucent"));
        progress.currentGate=Clamp(progress.currentGate,0,3);
        progress.windGate=Clamp(progress.windGate,0,3);
        progress.blooms&=7;
        tracked=LeafCount==10?-1:NextLeaf;
        bay.powerCut=progress.gridCut;
        MakeEffects();
        MakeFloe();
        for(int i=0;i<10;i++)actors[i]=Cast(i);
        for(int i=0;i<6;i++)
        {
            var m=new BayMesh();
            float radius=i<3?3.4f:4.5f;
            for(int j=0;j<44;j++)
            {
                Vector3 P(float k)=>V(Sin(k*PI/22),Cos(k*PI/22),0)*radius;
                var c=i<3?C(0x21f9fb):C(0xffc94b);
                m.Pole(P(j),P(j+.94f),.112f,.058f,c,5);
                if(j%4==0)m.Pole(P(j)*1.02f,P(j)*1.15f,.17f,.013f,C(0xfff6d6),5);
            }
            gates[i]=m.Finish(i<3?"Sounding":"Flight trial",bay.root,lightInk,false,false);
            gates[i].position=i<3?Currents[i]:Winds[i-3];
        }
        for(int i=0;i<3;i++)
        {
            var seed=new BayMesh();
            seed.Pole(V(0,-.82f,0),Vector3.zero,.16f,.08f,C(0x2f8666));
            seed.Oval(Vector3.zero,V(.35f,.4f,.35f),C(0xffa128),10,5);
            seed.Finish("Closed heart",bay.root,bay.paint).position=Roots[i];
            var petals=new BayMesh();
            for(int k=0;k<12;k++)
            {
                var a=Ring(k*PI/6);
                petals.Pole(a*.2f,a*.76f+V(0,.37f,0),.11f,.24f,C(0x46eabc),6);
                petals.Pole(a*.76f+V(0,.37f,0),a*1.06f+V(0,.74f,0),.24f,.012f,C(0xf77297),6);
            }
            flowersToWake[i]=petals.Finish("Root flower",bay.root,lightInk,false,false);
            flowersToWake[i].position=Roots[i];
        }
        var constellation=new BayMesh();
        for(int i=0;i<29;i++)
        {
            float a=3.4f*i;
            var p=V(43*Sin(a),19+18*Cos(5*a),65+25*Sin(a*2));
            var c=Color.Lerp(C(0x50e6ff),C(0xffbd45),.5f+.5f*Cos(a));
            constellation.Pole(p,p+V(7,5,8),.22f,.02f,c,5);
            constellation.Oval(p,Vector3.one*.34f,c,6,4);
        }
        meteorShower=constellation.Finish("The falling lake",bay.root,lightInk,false,false);
        BuildReply();
        bay.GrowOrchard(lightInk);
        StoryWorld(0);
    }

    Transform Cast(int id)
    {
        var m=new BayMesh();var lit=new BayMesh();
        Color dark=C(0x192e47),gold=C(0xf0b758),white=C(0xffe6c6),c=C(Dyes[id]);
        Vector3 up=Vector3.up;
        if(id==0)
        {
            // A thin piece of basalt hangs inside a droplet of the lake.
            // The same five gold clasps reappear on the reader's spine.
            var heart=up*.4f;
            m.Box(heart,V(.49f,.65f,.084f),dark);
            m.Box(heart+V(0,0,.043f),V(.439f,.605f,.016f),C(0x236166));
            foreach(int s in new[]{-1,1})
            {
                m.Box(heart+V(0,s*.32f,0),V(.504f,.025f,.097f),gold);
                m.Box(heart+V(.238f*s,0,0),V(.022f,.65f,.099f),gold);
                for(int k=-2;k<=2;k++)
                {
                    float h=.22f-.026f*Abs(k);
                    m.Box(heart+V(k*.056f,s*h,.055f),V(.013f,.085f,.013f),gold);
                }
            }
            for(int j=-2;j<=2;j++)
                m.Box(heart+V(-.24f,j*.131f,0),V(.092f,.043f,.116f),gold);
            m.Box(heart+V(0,0,.058f),V(.181f,.181f,.029f),gold,Quaternion.Euler(0,0,45));
            m.Oval(heart+V(0,0,.079f),V(.093f,.097f,.053f),C(0x01b8c7),8,4);
            lit.Oval(heart,V(.39f,.51f,.26f),C(0xff7d05),11,7,.06f,.85f);
            for(int j=0;j<40;j++)
            {
                Vector3 At(int k)=>heart+Quaternion.Euler(32,0,23)*Ring(k*.05f*PI)*.51f;
                lit.Pole(At(j),At(j+1),.006f,.006f,gold,4);
                if(j%5==0)m.Oval(At(j),Vector3.one*.027f,c,7,4);
            }
        }
        else if(id==1)
        {
            for(int i=-1;i<=1;i++)
            {
                Vector3 p=V(i*1.84f,0,0);
                m.Pole(p,p+up*.96f,.4f,.35f,dark,7);
                m.Pole(p+up*.95f,p+up*1.22f,.38f,.54f,gold,7);
                m.Oval(p+up*1.46f,Vector3.one*.32f,c,8,5);
                BayIsland.Block(bay.root,Stations[1].at+p+up*.68f,V(.65f,1.36f,.65f));
                for(int k=0;k<(i==0?1:i==1?2:3);k++)
                    lit.Oval(p+up*2.2f+V((k-.6f)*.18f,0,0),Vector3.one*.078f,gold,6,4);
            }
        }
        else
        {
            bool spirit=id==2||id==3||id==6;
            float size=id==2?.84f:id==5||id==8?1.22f:1;
            Color skin=spirit?id==6?C(0xd48650):C(0x76cfc7):id==7?C(0xa95a3b):C(0xe6a171);
            Color hair=id==5||id==8?C(0xf8eed5):C(0x322137);
            for(int s=-1;s<=1;s+=2)
            {
                m.Oval(V(s*.15f,.11f,0),V(.14f,.115f,.24f),dark,7,4);
                m.Pole(V(s*.14f,.12f,0),V(s*.13f,.65f,0),.09f,.11f,dark);
            }
            m.Pole(up*.24f,up*1.24f,id==7?.33f:.46f,.28f,c,12);
            m.Pole(up*.24f,up*.32f,.47f,.46f,dark,12);
            m.Pole(up*.91f,up*1.02f,.38f,.36f,gold,12);
            m.Oval(up*1.27f,V(.43f,.17f,.36f),dark,11,5);
            m.Oval(up*1.69f,V(.47f,.48f,.44f),skin,15,9);
            m.Oval(V(0,1.91f,-.09f),V(.52f,.34f,.45f),hair,14,7,.11f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Pole(V(s*.28f,1.19f,0),V(s*.49f,.86f,.19f),.16f,.21f,c,9);
                m.Oval(V(s*.5f,.82f,.24f),Vector3.one*.123f,skin,8,4);
                m.Oval(V(s*.177f,1.692f,.398f),V(.073f,.108f,.046f),dark,9,6);
                m.Oval(V(s*.157f,1.735f,.441f),Vector3.one*.023f,white,6,4);
                if(spirit)
                {
                    m.Pole(V(s*.3f,1.86f,0),V(s*.67f,2.36f,.04f),.23f,.019f,skin,7);
                    m.Pole(V(s*.36f,1.89f,.167f),V(s*.64f,2.32f,.07f),.099f,.01f,gold,6);
                }
                else m.Oval(V(s*.454f,1.62f,0),V(.09f,.12f,.08f),skin,7,4);
                if(id==3 || id==2)
                    for(int j=0;j<5;j++)
                        lit.Pole(V(s*.21f,1,0),V(s*(.81f+.2f*Sin(j)),.52f+.31f*j,-.4f),.17f,.015f,c,6);
                if(id==7)
                    m.Pole(V(s*.18f,1.69f,.357f),V(s*.18f,1.69f,.422f),.158f,.153f,C(0x345373),12);
                if(id==4 || id==9)m.Oval(V(.48f*s,1.93f,-.1f),Vector3.one*.2f,hair,9,6);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var brow=V(s*.176f,1.826f,.399f);
                m.Pole(brow+V(s*.083f,-.016f,-.023f),brow+V(-s*.064f,.013f,.049f),.012f,.017f,hair,7);
                if(id==2 || id==3)
                {
                    for(int d=0;d<3;d++)
                        lit.Oval(V(s*(.23f+.05f*d),1.585f+.028f*d,.376f-.034f*d),Vector3.one*.016f,C(0x6aebdf),6,3);
                }
                if(id==7||id==9)
                {
                    m.Pole(V(s*.13f,1.26f,.32f),V(s*.12f,.45f,.443f),.022f,.017f,white);
                    m.Oval(V(s*.47f,1.53f,.035f),V(.035f,.068f,.033f),gold,8,5);
                }
                if(id==5||id==8)
                    m.Pole(V(s*.39f,1.87f,-.19f),V(s*.31f,.51f,-.47f),.14f,.068f,hair,9);
            }
            var lips=C(0x713c39);
            for(int j=-3;j<3;j++)
            {
                Vector3 Lip(int n)=>V(n*.029f,1.52f+((id==1||id==8)?-.002f:.0025f)*n*n,.432f);
                m.Pole(Lip(j),Lip(j+1),.012f,.012f,lips,6);
            }
            if(id==5)m.Pole(V(0,1.43f,.28f),V(0,.72f,.56f),.28f,.035f,hair,11);
            if(id==6||id==4)m.Pole(up*2.11f,up*2.39f,.78f,.17f,id==4?C(0xc58445):c,15);
            if(id==8||id==5)
                for(int k=0;k<11;k++)
                {
                    var at=Ring(k*.5712f)*.36f+up*2.08f;
                    m.Pole(at,at+up*(.38f+.16f*Cos(2*k)),.115f,.018f,gold,6);
                }
            lit.Oval(V(0,1.25f,.354f),V(.08f,.11f,.05f),gold,7,4);
            if(id!=3)BayIsland.Block(bay.root,Stations[id].at+up*.81f*size,V(.64f,1.62f,.64f)*size);
        }
        var actor=m.Finish(Stations[id].speaker,bay.root,bay.paint);
        actor.position=Stations[id].at;
        actor.rotation=Yaw(id==5||id==4?-90:180);
        actor.localScale=Vector3.one*(id==2?.84f:id==5||id==8?1.22f:1);
        var glow=lit.Finish("Script",actor,lightInk,false,false);
        if(id==1)glyphs=glow;
        return actor;
    }

    void BuildReply()
    {
        var hull=new BayMesh();var lamps=new BayMesh();
        Color shell=C(0xdedfd8),gold=C(0xfbb24a),c=C(0x1dcde3);
        for(int s=-1;s<=1;s+=2)
            for(int k=0;k<7;k++)
            {
                var tip=V(s*(9-k*.79f),k*.38f,-4-k*.86f);
                hull.Pole(V(0,k*.16f,6-k),tip,.86f,.12f,k%2==0?shell:gold,6);
                lamps.Pole(tip,tip+V(0,0,-3),.14f,.001f,c,5);
            }
        hull.Oval(Vector3.zero,V(1.87f,1.5f,10),shell,16,8);
        hull.Oval(V(0,1,2),V(1.42f,1.54f,4),C(0x17648a),15,8);
        replyVessel=hull.Finish("The listening vessel",bay.root,bay.paint);
        lamps.Finish("Ion wake",replyVessel,lightInk,false,false);
    }

    void StoryWorld(float dt)
    {
        if(Inside)return;
        MotionEffects(dt);
        Melt();
        bay.WheelTime(dt,progress.frost);
        bay.OrchardTick(time,progress.blooms==7);
        meteorShower.gameObject.SetActive(!ReadLeaf(0) && Vector3.Distance(Here,BayIsland.Spawn)<138);
        float rain=Repeat(time*.18f,1);
        meteorShower.position=V(16-rain*39,9-rain*28,-13-rain*38);
        actors[0].gameObject.SetActive(!ReadLeaf(0));
        actors[0].SetPositionAndRotation(Stations[0].at+V(0,.62f+.1f*Sin(3*time),0),Yaw(203+25*Sin(time*1.35f)));
        glyphs.gameObject.SetActive(progress.translated && !ReadLeaf(1));
        for(int i=2;i<actors.Length;i++)
        {
            var to=Here-actors[i].position;to.y=0;
            if(to.sqrMagnitude<196 && to.sqrMagnitude>.01f)
                actors[i].rotation=Quaternion.Slerp(actors[i].rotation,Quaternion.LookRotation(to),1-Exp(-4*dt));
            if(i==3)actors[i].position=Stations[i].at+V(0,.44f*Sin(time*1.7f),0);
        }
        for(int i=0;i<6;i++)
        {
            bool wet=i<3;
            bool active=wet?progress.divingLesson && progress.currentGate<=i:progress.liftLesson && progress.windGate<=i-3;
            if(gates[i].gameObject.activeSelf!=active)gates[i].gameObject.SetActive(active);
            if(active)gates[i].rotation=Quaternion.Euler(0,i==4?-10:0,20*time+i);
            if(wet)
            {
                bool awake=(progress.blooms&(1<<i))!=0;
                float s=awake?1.46f:.47f;
                flowersToWake[i].localScale=Vector3.Lerp(flowersToWake[i].localScale,V(s,awake?1:.54f,s),1-Exp(-4*dt));
                flowersToWake[i].rotation=Yaw(time*22+i*123);
            }
        }
        replyVessel.gameObject.SetActive(progress.ending==1);
        if(progress.ending==1)
        {
            float t=CodaTime;
            replyVessel.SetPositionAndRotation(Stations[9].at+V(36*Sin(t*PI),18+180*t*t+Sin(time),50+71*t),Quaternion.Euler(-74*t,48-92*t,-21*Sin(t*PI)));
        }
    }
}
