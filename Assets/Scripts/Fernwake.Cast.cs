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
        if(id>=2)return MakePerson(id);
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
