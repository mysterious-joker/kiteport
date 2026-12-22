using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    readonly Transform[] petals=new Transform[46], fish=new Transform[22], steam=new Transform[11];
    public Vector3 shorelineRock;

    void Sign(string message,Vector3 p,Quaternion q,float scale)
    {
        Words.Label(root,p,q,scale*8,message,false);
    }

    void MuseumGardens(BayMesh b)
    {
        // Gardening changes should not move trees in front of the harbour.
        var gardenSeed=new System.Random(307);
        float Scatter(float a,float z)=>Lerp(a,z,(float)gardenSeed.NextDouble());
        const float rise=6.2f, run=12.5f, start=25;
        var q=Quaternion.LookRotation(V(0,rise,run));
        var ramp=V(34,2.15f+rise*.5f,start+run*.5f);
        Block(root,ramp-q*Vector3.up*.37f,V(5.13f,.74f,Sqrt(run*run+rise*rise)),q);
        for(int j=0;j<26;j++)
        {
            float y=2.15f+rise*(j+1)/26;
            var step=V(34,y,start+run*(j+.5f)/26);
            b.Box(step-Vector3.up*.53f,V(5.5f,1.06f,run/26+.004f),j%2==0?C(0xe2bf98):C(0xffdfb5));
            b.Box(step-V(0,.041f,.23f),V(5.59f,.082f,.126f),trim);
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 edge=step+Vector3.right*side*2.69f;
                b.Box(edge-Vector3.up*1.38f,V(.44f,3.81f,.5f),plaster);
                b.Box(edge+Vector3.up*.57f,V(.59f,.15f,.55f),trim);
                if(j%8==0)Lamp(b,edge+Vector3.up*.66f);
                // The west verge narrows beside Juniper's extended kitchen.
                float size=side<0?.39f:1;
                var hedge=edge+Vector3.right*side*(side<0?.424f:.91f);
                b.Box(hedge-Vector3.up*1.8f,V(1.67f*size,4.35f,.55f),timber);
                b.Oval(hedge+Vector3.up*.78f,V(1.02f*size,.69f,1.01f),j%3==0?C(0x538c32):C(0x347948),9,6,.14f);
                for(int k=0;k<5;k++) b.Oval(hedge+V(size*Scatter(-.73f,.73f),Scatter(1.11f,1.37f),Scatter(-.36f,.36f)),
                    Vector3.one*.15f,k%2==1?C(0xe75387):gold,7,4);
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            Block(root,ramp+V(s*(s<0?3:3.5f),0,0),V(s<0?1.04f:2,2.6f,14),q);
            for(int j=0;j<6;j++)
            {
                float x=34+s*Scatter(5.9f,8.3f),z=27+j*2;
                var p=Ground(x,z);
                if(x<29 && z<34)continue;
                b.Pole(p-Vector3.up*.63f,p+Vector3.up*2,.19f,.13f,timber);
                b.Oval(p+Vector3.up*2.8f,V(1.12f,2.29f,1.18f),C(0x438142),10,8,.18f,.36f);
                Block(root,p+Vector3.up*1.76f,V(.6f,3.72f,.6f));
            }
        }
        for(int i=0;i<13;i++)
        {
            if(i<4 || i>=11)continue;
            var p=Ground(19.9f,31+i*1.6f);
            for(int k=0;k<2;k++)
            {
                var pt=p+V(-k*.45f,-2.18f*k,0);
                b.Oval(pt-V(0,1.8f,0),V(1.93f,2.29f,2.12f),C(0xa8886a),9,6,.26f);
                b.Oval(pt,V(2.26f,.85f,2.09f),C(0x5f9d45),9,6,.19f,.25f);
                if(k==0) Block(root,pt-Vector3.up*(p.y*.5f),V(3.65f,p.y+1.22f,1.85f));
            }
        }
    }

    void Waterfront(BayMesh town)
    {
        for(int j=-4;j<33;j++)
        {
            var p=Ground(19.7f,j);
            if(Abs(j-24)<3 || j>=27)continue;
            if(j<30)
            {
                for(int k=0;k<6;k++)
                {
                    var brick=V(18.21f-.048f*k,1.94f-k*.39f,j+(k%2)*.36f);
                    town.Box(brick,V(1.03f,.385f,.994f),Color.Lerp(C(0x917f75),C(0xe4bb92),R()));
                }
                town.Box(V(18.76f,2.13f,j),V(2.29f,.19f,.999f),C(0xffe7c2));
                if(j%4==0)
                {
                    var hedge=V(18.46f,2.47f,j);
                    if(j!=4)QuayBed(town,hedge,2.24f,j+6);
                    for(int l=0;l<27;l++)R();
                }
            }
            town.Box(p-Vector3.up*1.92f,V(1.24f,3.72f,1.02f),C(0xb09278));
            town.Box(p-Vector3.up*.094f,V(1.48f,.21f,.98f),C(0xffebc8));
            if(j%6==0) Lamp(town,p);
            if(j%3==0)
            {
                town.Pole(p,p+Vector3.up*.92f,.1f,.074f,tile,8);
                town.Oval(p+Vector3.up*.92f,Vector3.one*.12f,gold,8,4);
            }
            if(Abs(j+.5f-24)>2.6f && (j<2||j>3))
                town.Pole(p+Vector3.up*.79f,Ground(19.7f,j+1)+Vector3.up*.79f,.047f,.047f,timber);
        }
        Block(root,V(19.7f,2.55f,.27f),V(.26f,.82f,3.46f));
        Block(root,V(19.7f,2.55f,12.65f),V(.26f,.82f,17.3f));
        for(int j=0;j<2;j++)
        {
            float len=j==0?25:3;
            Block(root,V(18.7f,.93f,j==0?8:28),V(2.1f,2.5f,len));
        }
        // Hand-laid flagstones, festoon ropes, painted paper banners.
        for(int row=0;row<55;row++)
        for(int j=0;j<3;j++)
        {
            float z=-3+row*.6f;
            if(Abs(z-24)<5) continue;
            var p=Ground(20.48f+j*.78f,z);
            town.Box(p+Vector3.up*.083f,V(.765f,.06f,.574f),Color.Lerp(C(0xe9c79e),C(0xfce9c6),R()));
        }
        for(int i=0;i<5;i++)
        {
            var a=Ground(19.64f,i*6)+V(0,3.43f,0);
            var b=Ground(23.18f,i*6+2)+V(0,4.5f,0);
            if(i==4) continue;
            town.Pole(a-Vector3.up*1.16f,a,.046f,.046f,tile,6);
            Vector3 Point(float t)=>Vector3.Lerp(a,b,t)-Vector3.up*.38f*Sin(PI*t);
            for(int j=0;j<11;j++)
            {
                var start=Point(j/11f);
                var end=Point((j+1)/11f);
                town.Pole(start,end,.018f,.018f,timber,5);
                Vector3 tip=(start+end)*.5f-V(0,.37f,.09f);
                town.Face(start,end,tip,tip,j%3==0?gold:j%3==1?copper:tile);
            }
        }
        // A scallop cistern fed from Wildflower’s rear wall. The return
        // pavement is only 3.3 m wide after the back rooms were built.
        var f=Ground(25.7f,11.1f)+V(4.598f,0,2.29f);
        var lip=C(0xd6ae77);var wet=C(0x28515b);var water=C(0x4faeab);
        Vector3 Shell(float a,float r,float y)=>f+V(.622f*Cos(a)*r,y,.903f*Sin(a)*r);
        town.Box(f+V(.062f,1.21f,0),V(.13f,2.36f,1.87f),lagoon);
        for(int j=-5;j<=5;j++) {
            float a=j*.256f;
            Vector3 petal=f+V(.159f,1.28f+.99f*Cos(a),.832f*Sin(a));
            town.Pole(f+V(.183f,1.225f,0),petal,.006f,.086f,j%2==0?tile:wet,8);
            town.Pole(petal,petal+V(.022f,.077f,0),.094f,.072f,lip,9);
        }
        for(int i=0;i<24;i++) {
            float a=(i-12)*PI/24,b=(i-11)*PI/24;
            var foot=Shell(a,.88f,-.54f);var next=Shell(b,.88f,-.54f);
            var r=Shell(a,1,.746f);var t=Shell(b,1,.746f);
            town.Face(foot,r,t,next,i%4==1?C(0xc8b089):C(0xd9c59d));
            town.Pole(r,t,.073f,.073f,lip,8);
            town.Pole(Shell(a,.98f,.62f),Shell(b,.98f,.62f),.041f,.041f,wet,7);
            town.Face(Shell(0,0,.71f),Shell(b,1,.71f),Shell(a,1,.71f),Shell(a,1,.71f),water);
        }
        foreach(int side in new[]{-1,1}) {
            var pier=f+V(.108f,.17f,.929f*side);
            town.Box(pier+V(0,.972f,0),V(.216f,2.34f,.108f),trim);
            town.Box(pier+V(0,2.14f,0),V(.31f,.118f,.23f),lip);
        }
        town.Oval(f+V(.197f,1.36f,0),V(.133f,.176f,.17f),gold,16,7);
        town.Pole(f+V(.205f,1.36f,0),f+V(.382f,1.36f,0),.074f,.053f,lip,12);
        Vector3 Flow(float u)=>f+V(.38f+.119f*u,1.36f-.652f*u*u,0);
        for(int k=0;k<10;k++)town.Pole(Flow(.1f*k),Flow(.1f*(k+1)),.018f,.016f,C(0xbeeff0),6);
        for(int k=0;k<18;k++)
            town.Pole(Flow(1)+Ring(k*PI/9)*.081f,Flow(1)+Ring((k+1)*PI/9)*.081f,.009f,.007f,trim,5);
        Block(root,f+V(.31f,.165f,0),V(.66f,1.23f,1.84f));
        Block(root,f+V(.1f,1.52f,0),V(.216f,1.65f,1.97f));
    }

    void Blossom(BayMesh b,Vector3 p,float h)
    {
        var bark=C(0x653943);
        var fork=p+V(.29f,h*.51f,.18f);
        b.Pole(p-Vector3.up*.7f,fork,h*.067f,h*.042f,bark,9);
        Block(root,p+Vector3.up*h*.24f,V(.092f*h,.57f*h,.092f*h));
        for(int j=0;j<7;j++)
        {
            var dir=Ring(j*2.4f+p.z);
            var tip=fork+h*(dir*R(.18f,.45f)+Vector3.up*R(.18f,.49f));
            b.Pole(fork,tip,h*.036f,.06f,bark,7);
            var tone=Color.Lerp(C(0xd65585),C(0xffacba),R());
            b.Oval(tip,h*V(.271f,.151f,.21f),tone,10,6,.18f,.67f);
            for(int k=0;k<4;k++)
                b.Oval(tip+h*(Ring(k*1.57f)*.15f+Vector3.up*.091f),h*V(.153f,.105f,.15f),
                    Color.Lerp(tone,C(0xffefe0),R(.22f,.77f)),8,5,.17f,.95f);
        }
    }

    void RiverBridge(BayMesh b)
    {
        var vermilion=C(0xb6382b);
        Vector3 At(float t)=>V(0,2.39f+2.52f*Sin(PI*t),-70-24*t);
        for(int j=0;j<48;j++)
        {
            Vector3 a=At(j/48f),c=At((j+1)/48f);
            var q=Quaternion.LookRotation(a-c);
            b.Box((a+c)*.5f-Vector3.up*.17f,V(4.18f,.34f,.55f),j%2==0?oak:timber,q);
            Block(root,(a+c)*.5f-Vector3.up*.22f,V(4,.44f,.56f),q);
            for(int s=-1;s<=1;s+=2)
            {
                var o=V(1.91f*s,0,0);
                if(j%3==0)
                {
                    b.Pole(a+o-Vector3.up*.77f,a+o+Vector3.up*1.16f,.105f,.105f,vermilion,8);
                    b.Oval(a+o+Vector3.up*1.21f,Vector3.one*.14f,gold);
                }
                if(j%12==0)
                {
                    var foot=a+o;
                    b.Pole(foot,foot-Vector3.up*8,.21f,.35f,vermilion,9);
                    Block(root,foot-Vector3.up*4,V(.46f,8,.46f));
                }
                for(int l=0;l<3;l++)
                {
                    var v=o+Vector3.up*(l==0?-.48f:l==1?.41f:1);
                    float r=l==0?.188f:.08f;
                    b.Pole(a+v,c+v,r,r,l==2?C(0x391e31):vermilion,6);
                }
                if(j%3==0)Block(root,(At(j/48f)+At((j+3)/48f))*.5f+o+Vector3.up*.52f,V(.16f,1.11f,1.63f),q);
            }
        }
        for(int i=-1;i<=1;i+=2)
        for(int j=0;j<4;j++)
        {
            var p=Ground(i*3.63f,-66-j*2.2f);
            b.Pole(p,p+Vector3.up*2.76f,.09f,.069f,timber,6);
            b.Oval(p+Vector3.up*2.42f,V(.31f,.42f,.31f),C(0xff6436),10,7);
            b.Pole(p+Vector3.up*2.78f,p+Vector3.up*3.05f,.47f,.05f,tile,6);
        }
    }
    void Outlands()
    {
        var b=new BayMesh(); var stones=new BayMesh();
        // A solid landmark beside the trail doubles as a repeatable collision check.
        shorelineRock=Ground(-3.65f,-14);
        stones.Oval(shorelineRock,V(1.09f,1.28f,1.18f),C(0x826f63),12,8,.085f);
        for(int i=0;i<56;i++)
        {
            var p=Ground(R(-16,15),R(-21,-2));
            if(PathDistance(p.x,p.z)<2.16f || Abs(p.x)<2)continue;
            Fern(b,p,R(.73f,1.94f),false);
        }
        for(int i=0;i<115;i++)
        {
            float z=R(-19,-1.8f);
            float x=Trail(z)+R(-1.36f,1.36f);
            var p=Ground(x,z);
            b.Oval(p,V(R(.04f,.3f),R(.016f,.046f),R(.04f,.16f)),Color.Lerp(C(0xad7750),C(0xffdea8),R()),7,4,.13f);
        }
        for(int i=0;i<8;i++)
        {
            var origin=Ground(-6.3f-i*.72f,-11+1.31f*i);
            Fern(b,origin,2.2f,true);
        }
        b.Finish("Wild fern walk",root,paint); b=new();
        RiverBridge(b);
        for(int i=0;i<64;i++)
        {
            float x=R(-65,72),z=Brook(x)+(i%2==0?1:-1)*R(10,26);
            if(Abs(x)<5 || Height(x,z)<1)continue;
            Blossom(b,Ground(x,z),R(4.1f,9.4f));
        }
        for(int i=0;i<2;i++) Blossom(b,Ground(i==0?-6:6,-70),7.65f);
        for(int j=0;j<520;j++)
        {
            var p=Ground(R(-33,33),R(-109,-60));
            if(p.y>0) b.Oval(p,V(R(.16f,.68f),.065f,R(.12f,.62f)),C(0xff9aba),6,4,.22f);
        }
        b.Finish("Blossom River",root,paint);b=new();
        for(int i=0;i<180;i++)
        {
            var p=Ground(R(-132,-56),R(-56,56));
            if(p.x< -106 && Abs(p.z+20)<11)continue;
            if(p.y<1.1f || PathDistance(p.x,p.z)<2.7f || (Abs(p.x+95)<12 && Abs(p.z)<21)) continue;
            Pine(b,p,R(9,24));
            if(i%2==0)Fern(b,p+Vector3.right,R(.7f,2.1f),false);
        }
        for(int i=0;i<55;i++)
        {
            float t=2*PI*i/55;
            var v=Ring(t);
            var p=Ground(-95+v.x*11.5f,8+v.z*10.04f);
            if(Abs(p.x+95)<3 && p.z<8)continue;
            stones.Oval(p,V(R(.48f,1.63f),R(.59f,1.87f),R(.92f,1.91f)),C(0x615554),10,7,.21f);
            Fern(b,p+v*1.37f,R(.49f,1.57f),false);
        }
        b.Finish("Old-growth cedars",root,paint); b=new();
        for(int i=0;i<87;i++)
        {
            var p=Ground(R(64,124),R(-42,47));
            if(p.x>106 && Abs(p.z+20)<12)continue;
            if(p.y<.4f || Abs(p.z+10)<4 || (p-Stops[6]).sqrMagnitude<64 || Abs(p.z-(p.x-89)*.286f)<5.7f)continue;
            float s=R(.6f,3.4f);
            for(int j=0;j<3;j++) stones.Oval(p+Vector3.up*(j*.58f*s),V(s,s*.57f,s*.86f)*(1-.14f*j),
                j==1?C(0xc97243):C(0xea9857),9,5,.14f);
        }
        // A line of ancient sun gates above the cape.
        for(int i=0;i<4;i++)
        {
            var p=Ground(96+7*i,2+i*2);
            for(int side=-1;side<=1;side+=2)
            {
                var a=p+V(0,0,3*side);
                stones.Pole(a-Vector3.up*5,a+Vector3.up*8,.93f,.74f,C(0xf5cc8a),9);
                stones.Pole(a+Vector3.up*7.1f,a+Vector3.up*7.74f,1.01f,1.14f,tile,9);
            }
            stones.Box(p+Vector3.up*8.33f,V(2,1,9.75f),C(0xefad5f));
            b.Oval(p+Vector3.up*9.8f,V(.21f,1.24f,1.24f),gold,14,9);
        }
        for(int i=0;i<36;i++)
        {
            var p=Ground(R(-5,49),R(90,144));
            if(p.y>1 && Abs(p.x-23)>3.2f) Tree(b,p,R(5,10),true);
        }
        for(int i=0;i<110;i++)
        {
            var p=Ground(R(-5,51),R(88,145));
            if(p.y<-.2f||p.y>1.2f) continue;
            for(int j=0;j<5;j++)
                b.Pole(p+Vector3.up*.076f,p+Ring(j*PI*.4f)*.35f,.124f,.017f,C(0xf35a46),6);
        }
        Biomes(b,stones);
        stones.Finish("Solid shore and canyon stone",root,paint,true);
        b.Finish("Tropical strand and Sunstone",root,paint);

        var wing=new BayMesh();
        wing.Oval(Vector3.zero,V(.045f,.012f,.092f),C(0xffafc9),7,4);
        petals[0]=wing.Finish("Petal",root,paint,false,false);
        for(int i=1;i<petals.Length;i++)petals[i]=Object.Instantiate(petals[0],root);
        wing=new();
        wing.Oval(Vector3.zero,V(.119f,.181f,.35f),C(0xfa7432),11,6);
        wing.Oval(V(0,0,.074f),V(.122f,.185f,.04f),trim,10,6);
        wing.Pole(V(0,0,-.27f),V(0,0,-.52f),.043f,.167f,gold,5);
        for(int i=-1;i<=1;i+=2) wing.Oval(V(.089f*i,.07f,.17f),Vector3.one*.032f,C(0x242f36),6,4);
        fish[0]=wing.Finish("Mandarin fish",root,paint,false,false);
        LivingBody.Attach(fish[0],Vector3.zero,.125f,.72f,2,true,true);
        for(int i=1;i<fish.Length;i++)fish[i]=Object.Instantiate(fish[0],root);
        for(int i=0;i<steam.Length;i++)steam[i]=Object.Instantiate(mist[0],root);
    }

    void Roam(float t)
    {
        Graze(t);
        for(int i=0;i<petals.Length;i++)
        {
            float a=t*.39f+i;
            petals[i].SetPositionAndRotation(V(7*Sin(a*.53f),.9f+Repeat(-t*.84f+i*3.61f,9),-80+14*Sin(i*2.37f+a*.34f)),
                Quaternion.Euler(a*133,a*68,50*Sin(a*4)));
        }
        for(int i=0;i<fish.Length;i++)
        {
            float a=.38f*t+i*.48f;
            var c=i<12?V(-7,0,10):V(22,0,91);
            fish[i].SetPositionAndRotation(c+V(5.7f*Cos(a),-.26f-.09f*Sin(a*3),2*Sin(a)+Sin(i*3)),
                Quaternion.LookRotation(V(-5.7f*Sin(a),0,2*Cos(a)))*Yaw(9*Sin(8*t+i)));
        }
        for(int i=0;i<steam.Length;i++)
        {
            float age=Repeat(.25f*t+i*.19f,1);
            steam[i].position=V(-95+6*Cos(i),age*1.6f,8+5*Sin(i)+age);
            steam[i].localScale=V(1,.34f,1)*Sin(PI*age)*1.34f;
        }
    }
}
