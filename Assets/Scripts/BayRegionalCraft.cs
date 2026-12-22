using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The foundry leaves the same rolled lip and rivet spacing on the temple
    // bronze, bazaar fountain, and the inspection ports at the opposite coast.
    static void TurnedBand(BayMesh m,Vector3 p,float radius,float thickness,Color col,int n=40)
    {
        for(int j=0;j<n;j++)m.Pole(p+Ring(j*2*PI/n)*radius,p+Ring((j+1)*2*PI/n)*radius,thickness,thickness,col,6);
    }
    static void CastBell(BayMesh m)
    {
        var bronze=C(0x7c623f);var dark=C(0x305148);var gold=C(0xc69243);
        m.surface=FinishID.Brass;
        // Closed cross section, including a concave interior and the underside
        // of the flare. Preserve the clapper's pivot on the old timber beam.
        Vector2[] section={new(.192f,-.04f),new(.198f,-.19f),new(.43f,-.25f),new(.59f,-.4f),
            new(.68f,-.59f),new(.77f,-1.61f),new(.816f,-1.78f),new(.93f,-1.95f),new(1.044f,-2.014f),
            new(1.068f,-2.094f),new(1.026f,-2.13f),new(.936f,-2.13f),new(.916f,-2.067f),
            new(.72f,-1.84f),new(.58f,-.61f),new(.424f,-.39f),new(.044f,-.309f),new(.045f,-.04f),new(.192f,-.04f)};
        Vector3 At(int i,int j)=>Vector3.up*section[i].y+Ring(j*PI/24)*section[i].x;
        for(int i=0;i<section.Length-1;i++)
        for(int j=0;j<48;j++)
            m.Face(At(i,j),At(i+1,j),At(i+1,j+1),At(i,j+1),i>=11?C(0x413932):i==8?gold:i==5||i==3?dark:bronze);
        foreach(int i in new[]{2,4,5,6,7,9})TurnedBand(m,Vector3.up*section[i].y,section[i].x,.022f,i==6?dark:gold);
        for(int k=0;k<12;k++)
        {
            var dir=Ring(k*PI/6);
            m.Pole(dir*.68f-Vector3.up*.58f,dir*.774f-Vector3.up*1.608f,.016f,.021f,gold,6);
            for(int row=0;row<3;row++)
            for(int i=1;i<=3;i++)
                m.Oval(Ring((k+i*.25f)*PI/6)*(.697f+.009f*row)-Vector3.up*(.742f+.119f*row),Vector3.one*.045f,bronze,8,5);
            var face=Ring((k+.5f)*PI/6);
            var p=face*.749f-Vector3.up*1.33f;
            var right=Vector3.Cross(Vector3.up,face);
            for(int i=0;i<6;i++){
                float t=i*PI/3;
                var v=right*Cos(t)+Vector3.up*Sin(t);
                m.Pole(p+v*.025f,p+v*.133f,.033f,.013f,gold,7);
            }
        }
        m.Pole(V(0,-3,0),V(0,-.22f,0),.056f,.034f,bronze);
        m.surface=FinishID.Oak;
        m.Oval(V(0,-2.76f,0),V(.156f,.236f,.156f),C(0x764128),14,9);
    }

    void DynamoPlumbing(Vector3 intake)
    {
        var m=new BayMesh();
        var up=Vector3.up;var face=Vector3.back;var steel=C(0xa8bdbe);
        var dark=C(0x122535);var brass=C(0xa26f40);
        for(int s=-1;s<=1;s+=2)
        {
            var a=intake+V(s*6.45f,1.58f,-4.49f);
            m.surface=FinishID.Iron;
            m.Box(a,V(5.43f,2.72f,.08f),dark);
            for(int j=-9;j<10;j++)
                m.Box(a+V(0,j*.127f,-.094f),V(5.36f,.041f,.114f),C(0x657980),Quaternion.Euler(21,0,0));
            for(int i=0;i<2;i++){
                var b=intake+V(s*(10.24f+1.26f*i),1.58f,-4.48f);
                m.Pole(b,b+face*.21f,.485f,.458f,steel,32);
                m.Pole(b+face*.21f,b+face*.23f,.369f,.369f,dark,32);
                m.Pole(b+face*.23f,b+face*.24f,.303f,.303f,C(0xe6dac9),32);
                for(int j=0;j<24;j++){
                    var v=V(Cos(j*.2618f),Sin(j*.2618f),0);
                    if(j%3==0)m.Pole(b+v*.411f+face*.207f,b+v*.411f+face*.248f,.027f,.027f,dark,6);
                    if(j<3||j>15)m.Pole(b+v*.277f+face*.241f,b+v*(j%3==0?.199f:.238f)+face*.241f,.009f,.008f,dark,5);
                }
                m.Pole(b+face*.25f,b+face*.25f+V(s*.14f,.13f,0),.024f,.008f,C(0xb7392b),7);
                m.surface=FinishID.Copper;
                m.Pole(b-up*1.54f,b-up*.427f,.138f,.138f,brass,16);
                m.Pole(b-up*.82f,b-up*.72f,.185f,.185f,steel,16);
                m.surface=FinishID.Iron;
            }
            for(int j=0;j<11;j++){
                var p=intake+V(s*(2.25f+j*1.062f),3.38f,-3.59f);
                m.Pole(p,p+up*1.13f,.046f,.041f,steel,8);
                if(j==10)continue;
                foreach(float h in new[]{.56f,1.09f})
                    m.Pole(p+up*h,p+up*h+Vector3.right*s*1.063f,.043f,.043f,steel,8);
            }
        }
        m.Scenery("Lumen • pressure gauges and return pipes",root,BayStone).gameObject.layer=6;
    }

    void Basalt(Vector3 centre)
    {
        var m=new BayMesh{surface=FinishID.Slate};
        var up=Vector3.up;
        for(int i=0;i<86;i++)
        {
            float a=i*2.39996f;
            var dir=Ring(a);
            var foot=centre+dir*(17.42f+4.42f*Sin(i*7.43f));
            float r=1.16f+.59f*Sin(i*.81f),h=3.52f+2.97f*Sin(i*4.273f);
            var cap=foot+up*h+dir*h*.22f;
            var grey=Color.Lerp(C(0x332e3e),C(0x614045),.5f+.5f*Sin(i*4));
            m.Pole(foot-up*.36f,cap,r*1.04f,r,grey,6);
            m.Pole(cap,cap+up*.129f,r,r*.875f,C(0x776161),6);
            for(int j=0;j<3;j++){
                var p=Vector3.Lerp(foot,cap,.31f+j*.26f);
                m.Pole(p,p+up*.034f,r*1.05f,r*1.04f,C(0x291f31),6);
            }
        }
        // The central sample pad stays level and the old star-core interaction
        // remains in the centre of the original collision disc.
        m.surface=FinishID.Brass;
        var hub=centre+up*.785f;
        TurnedBand(m,hub,1.75f,.024f,C(0xc39465));
        TurnedBand(m,hub,1.93f,.042f,C(0x61453d));
        for(int i=0;i<36;i++){
            var d=Ring(i*PI/18);
            m.Pole(hub+d*1.74f,hub+d*(i%3==0?1.38f:1.64f),.024f,.022f,C(0xdca45d),6);
        }
        m.Scenery("Caldera • cooled columns and test plate",root,BayStone);
    }

    sealed partial class OutlyingSites
    {
        Material marketCraft;
        void SpiceBench(Vector3 a,int s,Color fabric,int variant)
        {
            marketCraft??=new Material(Resources.Load<Shader>("Aurelia")){name="Wells • hand looms and lustreware"};
            var m=new BayMesh{surface=FinishID.Oak};
            var u=Vector3.up;
            for(int k=-4;k<=4;k++)m.Box(a+V(0,.951f,.786f*k),V(6.14f,.078f,.781f),k%2==0?C(0x976543):C(0x8c5539));
            m.surface=FinishID.Linen;
            for(int j=-2;j<=2;j++){
                var p=a+V(-2.29f*s,1.012f,j*1.32f);
                var edge=p+Vector3.left*.786f*s;
                m.surface=FinishID.Linen;
                m.Box(p,V(1.64f,.026f,1.17f),fabric);
                m.Box(edge-u*.32f,V(.039f,.68f,1.17f),fabric);
                for(int k=0;k<2;k++)
                    m.Box(edge-u*(.463f+.096f*k),V(.047f,.034f,1.16f),k==0?ink:butter);
                for(int k=-7;k<=7;k++){
                    var start=edge+V(0,-.65f,k*.073f);
                    m.Pole(start,start+V(-.008f*s,-.1f-.013f*Cos(j+k),0),.014f,.006f,pale,5);
                }
                m.surface=FinishID.Porcelain;
                var glaze=j%2==0?navy:C(0x98553b);
                m.Pole(p,p+u*.08f,.274f,.328f,glaze,18);
                m.Pole(p+u*.08f,p+u*.314f,.328f,.52f,glaze,24);
                m.Pole(p+u*.282f,p+u*.324f,.519f,.517f,pale,24);
                m.surface=FinishID.Brass;
                m.Pole(p+u*.256f,p+u*.28f,.489f,.51f,brass,24);
                m.surface=FinishID.Soil;
                var tone=((variant+j+6)%5) switch {0=>C(0xd17428),1=>C(0xb72d1c),2=>C(0x8a8b42),3=>C(0xf2b42f),_=>C(0x7b3142)};
                var top=p+u*.32f;
                m.Pole(top,top+V(.036f,.243f,-.04f),.49f,.094f,tone,18);
                for(int k=1;k<=19;k++){
                    float radius=.097f*Sqrt(k);
                    m.Oval(top+Ring(k*2.4f)*radius+u*(.266f-.56f*radius),V(.051f,.039f,.043f),tone*(.89f+.22f*Sin(variant+k)),5,3);
                }
                var handle=top+V(-s*.241f,.14f,.19f);
                m.surface=FinishID.Brass;
                m.Pole(handle,handle+V(-s*.32f,.295f,.108f),.036f,.02f,brass,8);
                m.Oval(handle,V(.113f,.045f,.128f),brass);
            }
            m.Scenery("Caravan • pigment and ground spice",root,marketCraft).gameObject.layer=6;
        }

        void Cistern(Vector3 p)
        {
            var u=Vector3.up;
            var m=new BayMesh{surface=FinishID.Stone};
            m.Pole(p,p+u*.18f,2.46f,2.36f,stone,32);
            m.Pole(p+u*.18f,p+u*.82f,2.24f,2.33f,C(0x758d84),32);
            m.Pole(p+u*.82f,p+u*.92f,2.39f,2.45f,pale,32);
            m.surface=FinishID.Porcelain;
            for(int i=0;i<64;i++)
            {
                var q=Yaw(i*5.625f);
                var r=p+q*Vector3.forward*2.283f;
                for(int j=0;j<2;j++)
                    m.Box(r+u*(.35f+j*.299f),V(.217f,.291f,.091f),(i+j)%2==0?navy:jade,q);
                if(i%2==0)m.Box(r+u*.49f+q*V(0,0,.063f),V(.154f,.154f,.027f),pale,q*Quaternion.Euler(0,0,45));
            }
            m.surface=FinishID.Brass;
            TurnedBand(m,p+u*.93f,2.29f,.054f,brass,48);
            m.Pole(p+u*.95f,p+u*2.73f,.46f,.26f,jade,24);
            m.Pole(p+u*2.72f,p+u*3.093f,.36f,.794f,brass,24);
            m.Pole(p+u*3.082f,p+u*3.627f,.79f,1.36f,C(0xb77941),32);
            TurnedBand(m,p+u*3.61f,1.356f,.076f,brass);
            m.Pole(p+u*3.62f,p+u*3.93f,.232f,.06f,brass,16);
            for(int i=0;i<8;i++){
                var d=Ring(i*PI/4);
                m.Pole(p+d*.453f+u*1.1f,p+d*.272f+u*2.71f,.049f,.039f,brass,8);
                m.Pole(p+d*1.17f+u*3.486f,p+d*1.45f+u*3.62f,.123f,.084f,brass,10);
                for(int k=0;k<12;k++){
                    Vector3 Jet(float t)=>p+d*(1.45f+.552f*t)+u*(3.62f+.29f*t-2.96f*t*t);
                    b.Pole(Jet(k/12f),Jet((k+1)/12f),.051f,.046f,k%3==2?C(0xb3ecf2):light,7);
                }
            }
            b.Pole(p+u*.919f,p+u*.949f,2.22f,2.22f,light,36);
            m.Scenery("Seven Wells • tiled court",root,marketCraft);
        }
    }
}
