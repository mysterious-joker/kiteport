using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void Hazel(BayMesh b,Vector3 p,Vector3 size,Color tint,int phase)
        {
            for(int j=0;j<17;j++){
                var n=Ring(j*2.4f+phase);
                var q=p+Vector3.Scale(n*(.29f+.31f*Cos(j*5.29f))+Up(.461f+.272f*Sin(j)),size);
                b.surface=FinishID.Oak;
                b.Pole(p-Up(.155f),q,.057f,.019f,C(0x734637),5);
                Spray(b,q,.317f+.125f*size.x,Color.Lerp(tint,C(0x92ae36),.44f+.34f*Sin(j)),phase+2.4f*j,10);
            }
            b.surface=FinishID.Auto;
        }

        static void Landing(BayMesh m)
        {
            var slope=Quaternion.LookRotation(V(-10,-3.42f,0));
            var old=m.surface;
            m.surface=FinishID.Oak;
            for(int i=0;i<92;i++){
                var p=V(-55.625f-i*.25f,.615f,-330);
                var c=Color.Lerp(C(0x89664b),C(0xb7835a),.54f+.39f*Sin(i*3.79f));
                m.Box(p,V(.238f,.025f,4.217f),c);
                m.surface=FinishID.Iron;
                foreach(int s in signs){
                    var n=p+V(.037f*Cos(i),.011f,1.714f*s);
                    m.Pole(n,n+Up(.005f),.017f,.016f,C(0x60483d),6);
                }
                m.surface=FinishID.Oak;
            }
            var start=V(-52.2f,2.15f,-330);
            for(int i=0;i<41;i++)
                m.Box(start+slope*V(0,.178f,(i-20)*.263f),V(4.211f,.021f,.249f),C(0xb88559)*(.94f+.106f*Sin(i*52)),slope);
            foreach(int s in signs){
                m.Box(start+slope*V(s*2.011f,.22f,0),V(.127f,.106f,10.81f),oak,slope);
                m.Box(V(-67,.258f,-330+s*1.988f),V(22.86f,.29f,.216f),oak);
                for(int j=0;j<5;j++){
                    var center=V(-56-5*j,.896f,-330+s*1.89f);
                    m.surface=FinishID.Linen;
                    for(int i=0;i<30;i++){
                        float angle=i*PI*.25f;
                        var p=center+Ring(angle)*.186f+Up(.004f*i);
                        var q=center+Ring(angle+PI*.25f)*.186f+Up(.004f*(i+1));
                        m.Pole(p,q,.018f,.017f,C(0xc1a271),5);
                    }
                    m.surface=FinishID.Iron;
                    m.Pole(center+Up(.599f),center+Up(.712f),.192f,.177f,C(0x435051),9);
                    m.Pole(center-Up(.517f),center-Up(.392f),.184f,.182f,C(0x4b605e),9);
                    var pin=center+V(.51f,-.241f,-s*.151f);
                    m.Box(pin,V(.268f,.064f,.11f),ink);
                    m.Box(pin+Up(.048f),V(.084f,.114f,.077f),ink);
                    m.Pole(pin+V(-.179f,.105f,0),pin+V(.181f,.105f,0),.039f,.042f,C(0x56605d),7);
                }
            }
            m.surface=old;
        }

        // Follow the sampled waterline. Planted groups leave broad clearings by
        // the pier and at the end of the bridge where the ducks turn around.
        static void Sedges(BayMesh b)
        {
            var random=new System.Random(7645);
            float Sample()=>(float)random.NextDouble();
            for(int j=0;j<78;j++){
                float x,z;
                if(j<38){
                    float a=j*2.4f;
                    float r=43+5.4f*Sample();
                    x=-103+r*Cos(a*.071f-PI);
                    z=-330+r*Sin(a*.071f-PI)*1.32f;
                    if(Abs(z+330)<4.5f)continue;
                }else{
                    x=(j%2==0?1:-1)*(6.9f+23*Sample());
                    float curve=8*Sin(x*.057f)*InverseLerp(16,72,Abs(x));
                    z=-381.5f-curve+(j%4<2?1:-1)*(5.4f+2.14f*Sample());
                }
                var p=Ground(x,z);
                if(p.y<-.87f||p.y>3.91f)continue;
                for(int i=0;i<4;i++){
                    var pt=Ground(p.x+.91f*(Sample()-.5f),p.z+1.96f*(Sample()-.5f));
                    if(pt.y<-.7f)continue;
                    b.surface=FinishID.Leaf;
                    float h=.381f+.638f*Sample();
                    var basePoint=pt-Up(.092f);
                    var c=Color.Lerp(C(0x446444),C(0x83934a),Sample());
                    for(int k=0;k<12;k++){
                        var dir=Ring(2.4f*k+i);
                        Blade(b,basePoint,dir*.263f+Up(h*(.38f+.6f*Sample())),.022f+.028f*Sample(),
                            c*(.97f+.26f*Sin(k)),.437f,-dir);
                    }
                    var ray=V(.06f*Sin(i+j),h+.176f,.067f*Cos(j));
                    var tip=basePoint+ray;
                    b.Pole(basePoint,tip,.012f,.015f,C(0x52613c),5);
                    if(i%2==0)b.Pole(tip-Up(.146f),tip+Up(.013f),.038f,.027f,C(0x744028),6);
                    else if(j%3==1)Floret(b,tip,V(.27f,1,.21f).normalized,.085f,C(0xfcbb58),6,i);
                    if(i==0){
                        b.surface=FinishID.Stone;
                        b.Oval(pt-Up(.05f),V(.446f,.218f,.324f),C(0x8c8264),8,4,.22f);
                    }
                }
            }
            b.surface=FinishID.Auto;
        }
    }
}
