using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    void Cradle()
    {
        // Smooth continuous collider on the same level as the mortised planks.
        // Both shoes sit 0.8 m onto the banks. The centre is cut in WinterGrade.
        var a=V(321,32,1398.4f);
        const float span=10.8f;
        Stop(a+up*.011f,V(3.41f,.224f,span),default,true);
        m.surface=FinishID.Oak;
        for(int j=-17;j<=17;j++){
            var p=a+V(0,.043f,j*.308f);
            m.Box(p,V(Brush(3.36f,3.58f),.157f,.298f),Color.Lerp(cedar,fir,Brush(.1f,.6f)));
            foreach(int s in sides){
                var pin=p+V(1.246f*s,.077f,0);
                m.Pole(pin,pin+up*.014f,.03f,.026f,soot,6);
                m.Oval(p+V(s*1.551f,.062f,0),V(Brush(.156f,.364f),Brush(.081f,.163f),.24f),snow,8,4,.11f);
            }
        }
        foreach(int s in sides){
            var edge=a+V(s*1.55f,0,0);
            m.Box(edge-up*.125f,V(.299f,.32f,span),fir);
            m.Box(edge+up*1.07f,V(.155f,.122f,span),bark);
            m.Box(edge+up*1.152f,V(.153f,.052f,span-.13f),frost);
            Stop(edge+up*.604f,V(.187f,1.11f,span));
            for(int j=-3;j<=3;j++){
                var foot=edge+V(0,-.783f,j*1.733f);
                m.Box(foot+up*1.016f,V(.179f,2.04f,.185f),wood);
                m.Box(foot+up*2.04f,V(.286f,.08f,.266f),fir);
                if(Abs(j)%2==1)WarmLantern(m,foot+up*2.08f,.574f);
                else m.Oval(foot+up*2.086f,V(.16f,.085f,.16f),snow,9,4,.23f);
                if(j==3)continue;
                var joint=foot+up*1.082f;
                m.Pole(joint,joint+V(0,.646f,1.733f),.052f,.046f,cedar,7);
                m.Pole(joint+V(0,.646f,0),joint+V(0,0,1.733f),.052f,.046f,cedar,7);
            }
            for(int k=0;k<34;k++){
                float x=Brush(-13.7f,13.7f);
                if(Abs(x)<1.97f)continue;
                var rock=V(321+x,31.63f,BayIsland.MeltLine(321+x)+s*Brush(2.2f,3.79f));
                float r=Brush(.24f,.63f);
                m.surface=FinishID.Stone;
                m.Oval(rock,V(r*1.6f,r,r*1.37f),flint,9,5,.24f);
                m.Oval(rock+up*r*.73f,V(r*1.57f,r*.54f,r*1.3f),snow,9,5,.24f);
                if(k%3!=0)continue;
                for(int j=0;j<9;j++){
                    var stem=rock+Ring(j*2.39f)*.45f;
                    m.Pole(stem,stem+V(Brush(-.24f,.25f),Brush(.51f,1.04f),s*Brush(-.28f,.26f)),.022f,.009f,honey,5,linen);
                }
            }
        }
        var runoff=new BayMesh();
        for(int j=0;j<76;j++){
            Vector3 Channel(float x,float s)=>V(x,31.826f,BayIsland.MeltLine(x)+s*7.5f);
            runoff.Face(Channel(293+j,-1),Channel(293+j,1),Channel(294+j,1),Channel(294+j,-1),glass);
        }
        var melt=new Material(ice);
        melt.SetFloat("_Lake",5);
        runoff.Scenery("Open thermal braid",root,melt,false,false).gameObject.layer=6;
        m.surface=FinishID.Oak;
    }
    void Stove()
    {
        var o=Refuge+V(3.05f,0,2.94f);
        m.surface=FinishID.Stone;
        m.Box(o+V(0,.082f,-.243f),V(2.188f,.162f,1.87f),flint);
        m.Box(o+up*.93f,V(1.87f,1.499f,1.28f),soot);
        Stop(o+up*.837f,V(1.973f,1.674f,1.67f));
        foreach(int s in sides){
            for(int j=0;j<5;j++)
                m.Box(o+V(.759f*s,.279f+j*.232f,-.478f),V(.468f,.219f,.71f),j%3==1?flint:bark);
        }
        m.Box(o+up*1.461f,V(2.121f,.263f,1.715f),fir);
        for(int j=0;j<6;j++)
            m.Pole(o+V(-.447f,.232f,-.837f-j*.032f),o+V(.421f,.25f+.038f*j,-1.07f+j*.059f),.071f,.069f,j%2==0?honey:bark,7);
        m.surface=FinishID.Glow;
        for(int j=0;j<13;j++){
            var ember=o+V(j*.064f-.4f,.239f,-.812f);
            m.Pole(ember,ember+V(.032f,Brush(.17f,.62f),.064f),.087f,.002f,C(0xffdf73),7,C(0xff6c22));
        }
        m.surface=FinishID.Iron;
        m.Pole(o+up*1.59f,o+up*2.38f,.811f,.33f,soot,10);
        m.Pole(o+up*2.32f,o+up*8.18f,.292f,.309f,fir,13);
        for(int k=0;k<7;k++)m.Pole(o+up*(2.6f+.89f*k),o+up*(2.66f+.89f*k),.343f,.343f,flint,13);
        m.Pole(o+up*8.06f,o+up*8.34f,.406f,.421f,bark,13);
        m.Pole(o+up*8.34f,o+up*8.383f,.421f,.420f,frost,13);
        m.Pole(o+up*8.376f,o+up*8.39f,.323f,.321f,soot,13);
        m.surface=FinishID.Stone;
        for(int j=0;j<10;j++){
            var q=o+up*(6.133f+j*.408f);
            foreach(int s in sides){
                m.Box(q+Yaw(j%2*90)*V(s*.281f,0,0),V(.549f,.398f,1.087f),Color.Lerp(flint,fir,Brush(0,1)),Yaw(j%2*90));
            }
        }
        m.Box(o+up*10.056f,V(1.37f,.239f,1.33f),flint);
        m.Oval(o+up*10.19f,V(.906f,.174f,.87f),snow,14,7,.097f);
        m.Pole(o+up*10.21f,o+up*10.387f,.34f,.324f,soot);
        var smoke=new BayMesh();
        for(int i=0;i<18;i++){
            var tint=new Color(Repeat(i*.617f,1),1,1);
            var e=Ring(i*2.42f)*.135f;
            int k=smoke.Point(e,V(-1,-1,0),tint);
            smoke.Point(e,V(-1,1,0),tint);
            smoke.Point(e,V(1,1,0),tint);
            smoke.Point(e,V(1,-1,0),tint);
            smoke.Quad(k,k+1,k+2,k+3);
        }
        var haze=new Material(ice);haze.SetFloat("_Lake",1.66f);
        var plume=smoke.Scenery("Hot bread • flue",root,haze,false,false);
        plume.position=o+up*10.39f;plume.gameObject.layer=6;
        plume.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(up*3,V(10,9,6));
        m.surface=FinishID.Oak;
    }
    void Comfort()
    {
        // A matched pair drying by the kettle. The second thumb sits
        // outside the first so the two mittens remain legible in silhouette.
        m.surface=FinishID.Linen;
        foreach(int s in sides){
            var mitten=Refuge+V(1.19f+.181f*s,.994f,1.44f);
            m.Oval(mitten,V(.118f,.041f,.17f),crimson,17,8,.032f);
            m.Oval(mitten+V(s*.104f,0,.014f),V(.061f,.034f,.084f),crimson,12,7);
            m.Box(mitten+V(0,0,-.117f),V(.194f,.056f,.111f),crimson);
            m.Box(mitten+V(0,.002f,-.171f),V(.198f,.071f,.061f),frost);
            for(int k=-3;k<=3;k++)
                m.Pole(mitten+V(.026f*k,.038f,-.194f),mitten+V(.026f*k,.038f,-.141f),.005f,.005f,green,5);
            for(int k=0;k<6;k++){
                var origin=mitten+V(0,.043f,.028f);
                m.Pole(origin,origin+Ring(k*PI/3)*.058f,.005f,.002f,frost,4);
            }
        }
        // Meltwater on the runner and damp wood where the boots were left.
        m.surface=FinishID.Water;
        for(int i=0;i<10;i++){
            var p=Refuge+V(.14f*(i%2==0?1:-1)+i*i*.024f,i<3?.046f:.073f,-3.77f+.413f*i);
            var q=Yaw(8+3*i);
            Color dark=i<3?fir:C(0x0e504c);
            if(i==9){p.y=Refuge.y+.046f;p.x+=.17f;}
            m.Oval(p,V(.082f,.006f,.117f),dark,9,4,.17f);
            m.Box(p+q*V(0,.003f,-.183f),V(.115f,.006f,.093f),dark,q);
        }
        m.surface=FinishID.Oak;
        for(int i=0;i<18;i++){
            var p=Refuge+V(-4.28f,.214f+.269f*(i/6),(i%6)*.285f+1.64f);
            m.Pole(p-Vector3.right*.338f,p+Vector3.right*.365f,.151f,.149f,fir,9);
            m.Pole(p+Vector3.right*.365f,p+Vector3.right*.369f,.132f,.132f,linen,10);
        }
        Stop(Refuge+V(-4.28f,.43f,2.35f),V(.72f,.86f,1.7f));
        for(int j=0;j<4;j++){
            var p=Refuge+V(-3.86f,.416f,-2.76f+.39f*j);
            m.Box(p,V(1.345f,.129f,.38f),cedar);
            m.Box(p+V(-.56f,-.202f,0),V(.143f,.419f,.334f),wood);
            m.Box(p+V(.56f,-.202f,0),V(.143f,.419f,.334f),wood);
        }
        Stop(Refuge+V(-3.86f,.221f,-2.175f),V(1.35f,.51f,1.57f));
        m.surface=FinishID.Linen;
        for(int i=0;i<3;i++){
            var p=Refuge+V(-3.85f,.55f+.117f*i,-2.32f);
            m.Box(p,V(.86f,.106f,.72f),i==1?linen:crimson,Yaw(5*i));
            for(int j=0;j<13;j++)
                m.Pole(p+V(.4f,-.037f,-.35f+.051f*j),p+V(.47f,-.084f,-.35f+.051f*j),.011f,.007f,linen,5);
        }
        m.surface=FinishID.Oak;
        WarmLantern(m,Refuge+V(-3.66f,.488f,-1.65f),.43f);
    }
}
