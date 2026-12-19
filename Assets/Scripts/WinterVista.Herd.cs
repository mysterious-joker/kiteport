using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    void Passage()
    {
        // A bore through a bank of frozen cataracts. Open at the meltwater
        // channel to the east and a narrow forest path to the south.
        for(int j=0;j<26;j++)
        {
            float x=380+j*2.87f;
            float h=27+11*Cos(j*.54f)+13*Sin(j*.23f);
            var rock=V(x,29,1488+Sin(j*.71f)*3);
            var tip=rock+V(-1,h,0);
            m.Pole(rock,tip,10,5,C(0x123469),7,glass);
            m.Oval(tip,V(6,2,6),snow,8,5,.15f);
            for(int k=0;k<4;k++)
            {
                var edge=tip+V(.8f*k,0,-4);
                var lip=edge+V(0,-3,-4);
                var end=rock+V(1.33f*k,12+2*Sin(3*k+j),-15);
                Color c=Color.Lerp(blue,frost,.65f+.33f*Sin(j*7+k*4));
                m.Pole(edge,lip,1.31f,1.63f,frost,7,c);
                m.Pole(lip,end,1.32f,.42f,c,6,blue);
                if(k==1)m.Pole(end,end+V(.27f,-1.45f,0),.41f,.01f,glass,6);
            }
        }
        for(int j=0;j<17;j++)
        {
            var foot=V(389+j*3.45f,30,1461+Sin(j*2.4f));
            float height=18+7*Cos(j*1.6f);
            var lip=foot+V(0,height,5);
            var a=V(foot.x,40,1460);var b=V(foot.x-2,43,1486);
            m.Pole(a,b,3.19f,4.2f,blue,7,C(0x15408c));
            m.Oval(a+up*4,V(4.1f,1.75f,3),snow,8,4,.14f);
            if(Abs(foot.x-414)<5)continue;
            m.Pole(foot,lip,3,2,blue,7,frost);
            m.Oval(lip,V(3,1.69f,4),frost,7,4,.18f);
            for(int k=0;k<4;k++)
            {
                var start=lip+V(k*.8f-1.2f,0,-1);
                var end=foot+V(k*.8f-1.2f,0,-2);
                m.Pole(start,end,.83f,.52f,k%2==0?glass:frost,6,blue);
                m.Oval(end+up*2,V(2.3f,1.2f,1.7f),snow,7,4,.14f);
            }
        }
        for(int i=0;i<9;i++)
            m.Pole(V(393,31,1459+3*i),V(394,45,1461+3*i),4,3,blue,6,frost);
        Flush("Cobalt passage",true);

        // Mineral deposits along the ceiling conceal the hard seams
        // between the load-bearing ribs but leave the headroom clear.
        for(int j=0;j<96;j++)
        {
            var lip=V(396+.51f*j,39.51f+Sin(1.97f*j),1469+6.28f*Cos(j*5.4f));
            var tip=lip+V(.29f,-2.4f+1.62f*Sin(5.2f*j),.27f*Cos(7.4f*j));
            m.Pole(lip,tip,.81f,.016f,j%3==0?steel:blue,6,glass);
        }
        for(int j=0;j<26;j++)
        {
            var p=V(395+1.81f*j,32,1476+1.3f*Cos(6.83f*j));
            m.Oval(p+up*1.12f,V(1.9f,2.84f+Sin(j*2.9f),1.81f),j%2==0?blue:steel,8,5,.29f);
            Stop(p+up*1.34f,V(1.94f,3.12f,1.74f));
            if(j%3==0)
            {
                var end=p+V(.73f,3.57f,-2);
                m.Pole(p,end,.51f,.093f,green,6,lamp);
                lit.Pole(end-up*.14f,end+up*.17f,.11f,.028f,gold,6);
            }
        }
        for(int j=0;j<34;j++)
        {
            var p=Spring+Vector3.Scale(Ring(j*PI/17),V(4.9f,.05f,3.4f));
            float r=.6f+.21f*Sin(j*3.6f);
            m.Oval(p,V(1,.41f,1)*r,j%3==0?frost:steel,9,5,.2f);
        }
        m.Oval(Spring,V(4.95f,.083f,3.6f),C(0x168e93),39,6);
        var water=new BayMesh();
        water.Oval(Spring+up*.071f,V(4.89f,.038f,3.54f),glass,39,5);
        var thermal=new Material(ice);thermal.SetFloat("_Lake",3);
        water.Finish("Warm current",root,thermal,false,false).gameObject.layer=6;
        foreach(int s in sides)
        for(int j=0;j<9;j++)
        {
            var p=V(420+8*j,32,1470+s*(4+1.24f*Sin(j*6)));
            p.y=BayIsland.Height(p.x,p.z)-.19f;
            for(int i=0;i<5;i++)
            {
                var b=p+Ring(i*4.413f);
                var t=b+V(.45f*Sin(i),1+1.16f*Sin(i*2.2f+j),0);
                m.Pole(b,t,.33f,.029f,blue,5,lamp);lit.Pole(t-up*.64f,t,.124f,.023f,rust,5);
            }
        }
        var mist=new BayMesh();
        for(int i=0;i<38;i++)
        {
            var a=Ring(i*2.39f)*(1+1.96f*Sin(i*3.3f));
            var tint=new Color(Repeat(i*.618f,1),1,1);
            int k=mist.Point(a,V(-1,-1,0),tint);
            mist.Point(a,V(-1,1,0),tint);
            mist.Point(a,V(1,1,0),tint);
            mist.Point(a,V(1,-1,0),tint);
            mist.Quad(k,k+1,k+2,k+3);
        }
        var vapour=new Material(ice);vapour.SetFloat("_Lake",2);
        steam=mist.Finish("Mineral mist",root,vapour,false,false);steam.position=Spring;
        steam.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(up*1.5f,V(12,5,12));
    }

    static void Crown(BayMesh b,Vector3 p,float scale,Color tint)
    {
        foreach(int s in sides)
        {
            Vector3 Antler(float t)=>p+V(s*(.073f+.53f*Sin(t*1.74f)),.62f*t*t+.19f*t,-.17f*t+.16f*Sin(t*5.2f))*scale;
            for(int j=0;j<10;j++)
            {
                float t=j*.1f;
                var a=Antler(t);
                b.Pole(a,Antler(t+.1f),(.041f-.033f*t)*scale,(.037f-.035f*t)*scale,tint,6);
                if(j>=2 && j%2==0)
                {
                    var tip=a+V(s*.067f,.242f+.061f*Cos(j),.14f)*scale;
                    b.Pole(a,tip,.019f*scale,.002f*scale,tint,6);
                }
            }
        }
    }
    void Herd()
    {
        var body=new BayMesh();
        body.Oval(V(0,1.064f,0),V(.245f,.325f,.697f),frost,18,8);
        body.Oval(V(0,1.138f,.38f),V(.23f,.367f,.33f),snow,14,8);
        body.Pole(V(0,1.15f,.4f),V(0,1.855f,.738f),.232f,.104f,snow,13);
        body.Pole(V(0,1.66f,.658f),V(0,1.075f,.729f),.126f,.032f,frost,9);
        body.Oval(V(0,1.867f,.787f),V(.132f,.148f,.203f),snow,14,8);
        body.Pole(V(0,1.818f,.836f),V(0,1.71f,1.079f),.118f,.07f,snow,10);
        body.Oval(V(0,1.73f,1.075f),V(.067f,.043f,.043f),steel,9,5);
        body.Pole(V(0,1.2f,-.528f),V(0,1.07f,-.822f),.096f,.021f,snow,8);
        Crown(body,V(0,1.969f,.759f),1,lamp);
        foreach(int s in sides)
        {
            var p=V(.117f*s,1.872f,.872f);
            body.Oval(p,V(.019f,.027f,.028f),steel,9,5);
            body.Oval(p+V(.014f*s,.008f,.01f),Vector3.one*.006f,snow,6,4);
            body.Pole(V(s*.08f,1.917f,.715f),V(s*.312f,2.054f,.664f),.076f,.008f,snow,8);
            body.Pole(V(s*.113f,1.92f,.746f),V(s*.294f,2.03f,.711f),.048f,.005f,rust,8);
        }
        deer=body.Finish("Twelve branches",root,paint);
        deer.SetPositionAndRotation(Snare,Yaw(135));
        for(int i=0;i<4;i++)
        {
            var leg=new BayMesh();
            var knee=V(0,-.523f,i<2?.055f:-.132f);var heel=V(0,-.948f,.029f);
            leg.Oval(V(0,-.101f,0),V(.11f,.232f,.147f),frost,10,6);
            leg.Pole(Vector3.zero,knee,.11f,.038f,snow,9);
            leg.Oval(knee,V(.048f,.056f,.059f),frost,8,4);
            leg.Pole(knee,heel,.036f,.026f,frost,8);
            leg.Pole(heel,heel+V(0,-.091f,.041f),.035f,.055f,steel,7);
            legs[i]=leg.Finish("Hoof",deer,paint);
            legs[i].localPosition=V((i%2==0?1:-1)*.146f,1.04f,i<2?.436f:-.47f);
        }
        for(int j=0;j<3;j++)
        {
            var t=shadows[j]=Object.Instantiate(deer,root);
            t.name="The drowned herd";t.localScale=new Vector3(2.46f,1.85f,2.69f)*(1+.093f*j);
            var deep=new Material(paint);deep.SetColor("_Tint",C(0x08314a));
            foreach(var r in t.GetComponentsInChildren<MeshRenderer>())
            {
                r.sharedMaterial=deep;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
        var knots=new BayMesh();
        for(int j=0;j<4;j++)
        {
            var a=Snare+Yaw(135)*V(.146f,.21f+j*.039f,.465f);
            knots.Pole(a,a+up*.038f,.07f,.071f,crimson);
            knots.Pole(a,Snare+V(1.37f,.09f,j*.056f),.018f,.018f,wood,5);
        }
        m.Box(Snare+V(1.4f,.24f,0),V(.155f,.56f,.155f),wood);
        rope=knots.Finish("Caught in a survey line",root,paint);
        // The slot left by each half of a cloven hoof.
        for(int i=0;i<106;i++)
        {
            float t=i/106f;
            var a=Vector3.Lerp(V(499,32,1381),Snare,t)+V(.26f*Cos(i),.028f,4*Sin(2*PI*t));
            foreach(int s in sides)m.Oval(a+V(.022f*s,0,.09f*s),V(.079f,.012f,.035f),blue,6,3);
        }
    }

    // Same astronomical figure on the ice, the fixed prism and the rotating
    // brass overlay. The crooked wing and red eye make the match unambiguous.
    static void Kite(BayMesh b,Vector3 p,Quaternion rot,float r,Color c)
    {
        Vector3[] figure={V(0,1,0),V(-.33f,.25f,0),V(-1,.1f,0),V(-.32f,-.14f,0),
            V(0,-.83f,0),V(.12f,-.15f,0),V(.78f,.15f,0),V(.31f,.2f,0),V(0,1,0)};
        for(int i=0;i<8;i++)
        {
            var v=p+rot*figure[i]*r;
            bool ceiling=r>2;
            b.Pole(v,p+rot*figure[i+1]*r,r*(ceiling?.004f:.009f),r*(ceiling?.004f:.009f),c,5);
            var star=Vector3.one*(r*(i==0?.093f:.045f));
            if(ceiling)star.y=.026f;
            b.Oval(v,star,i==0?crimson:c,8,5);
        }
    }
    void Observatory()
    {
        var heart=Chart+V(0,2.79f,-.39f);
        Quaternion flat=Quaternion.Euler(90,0,0);
        // Place the astronomical wheel in a weathered reading circle.
        m.Pole(Chart-up*.12f,Chart+up*.037f,14.8f,14.8f,C(0x17354d),78,steel);
        for(int j=0;j<78;j++)
        {
            float a=j*PI/39,b=(j+1)*PI/39;
            var p=Chart+up*.067f;
            m.Pole(p+Ring(a)*10.42f,p+Ring(b)*10.42f,.032f,.032f,gold,5);
            m.Pole(p+Ring(a)*13.74f,p+Ring(b)*13.74f,.109f,.116f,green,5);
            float radius=j%6==0?11.74f:10.9f;
            m.Pole(p+Ring(a)*10.42f,p+Ring(a)*radius,.061f,.008f,frost,5);
        }
        Kite(lit,V(542,32.2f,1458),flat,10,lamp);
        var reflected=new BayMesh();
        Kite(reflected,V(542,32.19f,1458),flat,10,frost);
        reflected.Finish("The red eye of the kite",root,paint,false,false).gameObject.layer=6;
        for(int j=0;j<9;j++)
        {
            var p=V(524,32.13f,1468)+Vector3.Scale(Ring(j*.785f),V(41,0,34));
            Kite(lit,p,flat*Quaternion.Euler(0,0,j*146),2.5f+j*.42f,frost);
        }
        for(int i=0;i<13;i++)
        {
            var a=Disc(i*PI*2/13);
            var b=Disc((i+1)*PI*2/13);
            var gate=heart+a*2.39f;
            m.Pole(gate,heart+b*2.39f,.15f,.15f,gold,8);
            m.Pole(gate,gate+a*.25f,.2f,.041f,steel,6,lamp);
            m.Oval(gate,Vector3.one*.171f,i==0?steel:gold,11,7);
            var t=new BayMesh();
            t.Oval(Vector3.zero,Vector3.one*.185f,lamp,12,6);
            tones[i]=t.Finish("Bell seat",root,light,false,false);
            tones[i].position=gate; tones[i].gameObject.SetActive(false);
            var post=Chart+Ring(i*PI*2/13)*13;
            if(post.z<Chart.z-9 || Abs(post.z-1470)<4 && post.x<526)continue;
            m.Pole(post,post+up*8.3f,.78f,.44f,steel,8,green);
            m.Pole(post+up*8.3f,post+up*10.06f,.53f,1.4f,gold,9);
            Stop(post+up*4.7f,V(1.04f,9.42f,1.04f));
            for(int k=0;k<8;k++)
            {
                var v=post+up*(1+k*.88f);
                m.Pole(v,v+up*.079f,.699f,.706f,gold,10);
            }
        }
        m.Pole(heart+V(0,0,.2f),heart+V(0,0,.066f),2.36f,2.36f,steel,48);
        Stop(Chart+up*2.63f,V(4.9f,5.41f,.76f));
        m.Box(Chart+up*.36f,V(5.5f,.72f,1.3f),steel);
        m.Box(Chart+up*.708f,V(5.63f,.077f,1.4f),gold);
        foreach(int s in sides)
        {
            var arm=Chart+V(s*3.01f,0,0);
            m.Pole(arm,arm+up*2.78f,.368f,.136f,green,9,gold);
            m.Pole(arm+up*2.79f,Chart+up*2.79f,.156f,.081f,gold,7);
            m.Oval(arm+up*2.78f,Vector3.one*.23f,gold);
            Stop(arm+up*1.34f,V(.544f,2.85f,.54f));
        }
        for(int j=0;j<53;j++)
        {
            var a=Ring(2*PI*j/53);
            var b=Ring(2*PI*(j+1)/53);
            var start=Chart+a*13+up*9.29f;
            var end=Chart+b*13+up*9.29f;
            m.Pole(start,end,.257f,.26f,gold,8);
            m.Pole(start-up*.37f,end-up*.37f,.095f,.083f,green,8);
            m.Pole(start,Chart+up*9.39f+a*6,.086f,.042f,gold,6);
            m.Pole(Chart+a*6+up*9.39f,Chart+b*6+up*9.39f,.131f,.138f,lamp,6);
            var basin=V(526,22,1470);
            var point=basin+Vector3.Scale(a,V(29.7f,0,24));
            if(point.z<1450 && Abs(point.x-526)<9 || point.x<519 && Abs(point.z-1470)<9)continue;
            var lip=point+up*9.91f;
            var tip=point+V(1.3f*Sin(j),4.47f+2.71f*Sin(j*1.89f),1.6f*Cos(j));
            m.Pole(lip,tip,2.54f,.23f,blue,6,glass);
            m.Pole(tip,tip-up*1.14f,.21f,.041f,glass,6,steel);
            for(int k=0;k<3;k++)
            {
                var drip=lip+Ring(k*2+j)*1.71f;
                m.Pole(drip,drip+V(.41f*Cos(j),-3.8f-3.15f*Sin(8.87f*j+4*k),.71f),.54f,.018f,steel,5,glass);
            }
        }
        for(int j=0;j<117;j++)
        {
            float t=j*2*PI/117;
            var arm=Disc(t);
            var p=heart+V(0,0,-.037f);
            m.Pole(p+arm*2.26f,p+arm*(j%9==0?2.05f:2.17f),.017f,.011f,glass,5);
        }
        Kite(lit,heart,Quaternion.identity,1.88f,glass);
        var turning=new BayMesh();
        Kite(turning,Vector3.zero,Quaternion.identity,1.88f,lamp);
        for(int j=0;j<48;j++)
        {
            var a=Disc(j*PI/24);
            turning.Pole(a*2.08f,Disc((j+1)*PI/24)*2.08f,.022f,.025f,gold,5);
            turning.Pole(a*2.08f,a*(j%12==0?2.25f:2.14f),.024f,.01f,lamp,5);
        }
        wheel=turning.Finish("The mirrored kite",root,paint);
        wheel.position=heart+V(0,0,-.105f);
        for(int i=0;i<18;i++)
        {
            var p=V(526,22.12f,1446+i*1.03f);
            m.Box(p,V(5.1f,.16f,.996f),i%2==0?green:steel);
            foreach(int s in sides)
            {
                m.Box(p+V(2.1f*s,.088f,0),V(.092f,.012f,.98f),lamp);
                if(i%4==0)
                {
                    m.Pole(p+V(2.49f*s,0,0),p+V(2.49f*s,.94f,0),.17f,.071f,gold);
                    lit.Oval(p+V(2.49f*s,1.05f,0),Vector3.one*.138f,lamp);
                }
            }
        }
        Stop(V(526,22.094f,1454.75f),V(5.12f,.21f,18.46f),default,true);
    }
}
