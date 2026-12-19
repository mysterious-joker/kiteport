using UnityEngine;
using P=CoastCar.Profile;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    static readonly Color champagne=C(0xc99871);
    // Profile sections are measured relative to the axle centres. Stations are
    // ordered even on the short overhangs of the hatch and the rear-engine coupe.
    float Belt=>spec.style switch{
        P.Box=>1.269f,P.Range=>1.166f,P.Crossover=>1.07f,P.Hatch=>.932f,P.Formal=>spec.id==6?.979f:1.026f,
        P.Drop=>.806f,P.Muscle=>.953f,P.Bubble=>.684f,P.Wedge=>.725f,P.Wing=>.72f,
        _=>spec.Race?.756f+(spec.canopy-1.14f)*.41f:spec.canopy*.642f};
    float BackScreen=>Max(-halfLength+.156f,spec.roofBack-(spec.style switch{
        P.Box=>.14f,P.Range=>.411f,P.Crossover=>.736f,P.Hatch=>.337f,P.Formal=>spec.id==6?.643f:.825f,
        P.Drop=>1.35f,P.GT=>1.052f,P.Muscle=>.887f,P.Bubble=>.596f,P.Liftback=>1.093f,P.Wedge=>1.065f,
        _=>spec.Race?.962f:.681f}));
    float FrontScreen=>spec.roofFront+(spec.style switch{
        P.Box=>.282f,P.Range=>.673f,P.Crossover=>.75f,P.Hatch=>.48f,P.Formal=>spec.id==6?.727f:.624f,
        P.Muscle=>.778f,P.Wedge=>1.178f,P.Spider=>1.032f,P.Bubble=>.962f,P.GT=>.818f,P.Arc=>.991f,
        _=>.851f});

    Vector4[] Stations()
    {
        float b=Belt,l=halfLength-.045f,a=axle;
        // Nose height, tail height, waist breadth, stern breadth, swell at
        // the rear wheel and front brow. No random deformation of production cars.
        (float nose,float tail,float waist,float rump,float swell,float brow) shape=spec.style switch
        {
            P.Box       =>(1.185f,1.258f,1.01f,.955f,.025f,.012f),
            P.Hatch     =>(.812f,.923f,.976f,.81f,.018f,.029f),
            P.Range     =>(1.071f,1.135f,1f,.864f,.011f,.035f),
            P.Crossover =>(.791f,1.08f,.97f,.827f,.039f,.023f),
            P.Muscle    =>(.838f,1.005f,.968f,.908f,.085f,.064f),
            P.Spider    =>(.478f,.81f,.924f,.788f,.098f,.143f),
            P.Wedge     =>(.436f,.85f,.901f,.849f,.073f,.067f),
            P.Bubble    =>(.459f,.79f,.85f,.692f,.153f,.085f),
            P.Wing      =>(.474f,.787f,.895f,.805f,.122f,.154f),
            P.Arc       =>(.572f,.806f,.948f,.767f,.108f,.125f),
            P.Drop      =>(.648f,.824f,.937f,.759f,.086f,.173f),
            P.Liftback  =>(.754f,.948f,.979f,.769f,.049f,.031f),
            P.Formal    =>(.934f,.983f,.994f,.845f,.017f,.034f),
            P.Coupe     =>(.776f,.945f,.981f,.833f,.052f,.018f),
            P.GT        =>(.637f,.885f,.944f,.738f,.087f,.038f),
            _           =>(.824f,.969f,.988f,.794f,.037f,.016f)
        };
        float nose=shape.nose,tail=shape.tail,w=shape.waist,e=shape.swell;
        switch(spec.id)
        {
            case 6:nose=.868f;tail=.934f;break;
            case 7:nose=.558f;tail=.77f;break;
            case 13:nose=.836f;break;
            case 17:nose=.66f;tail=.923f;break;
            case 19:nose=.852f;break;
            case 23:nose=.612f;break;
            case 27:nose=1.124f;break;
            case 29:nose=.708f;tail=.852f;break;
            case 31:case 32:case 33:nose=b-.056f;break;
            case 37:nose=.435f;w=.799f;break;
            case 41:nose=.511f;tail=.75f;break;
            case 43:nose=.51f;tail=.812f;w=.966f;break;
        }
        float flare=spec.Race?1.075f:1.022f;
        float crest=Max(tyreRadius*2+.123f,Lerp(b,nose,.31f)+shape.brow);
        float snub=spec.style is P.Formal or P.Box or P.Range or P.Muscle?.868f:spec.style==P.Wedge?.517f:.692f;
        return new Vector4[]{
            new(-l,shape.rump,tail,tail-.029f),
            new(Lerp(-l,-a,.173f),.94f,tail+.035f,tail+.013f),
            new(Lerp(-l,-a,.62f),1.014f,Lerp(tail,b,.66f)+.021f,b+e*.9f),
            new(-a,flare,b+.022f,Max(b+e,tyreRadius*2+.127f)),
            new(-a+.461f,1.008f,b+.021f,b+e*.5f),
            new(.074f,w,b,b-.013f),
            new(a-.441f,1.004f,b,Max(b,.771f)),
            new(a,flare-.011f,Lerp(b,nose,.336f),crest),
            new(Lerp(a,l,.41f),1.014f,Lerp(b,nose,.648f),Lerp(crest,nose,.267f)),
            new(Lerp(a,l,.784f),.96f,nose+.055f,nose+.102f),
            new(Lerp(a,l,.927f),Lerp(.999f,snub,.43f),nose+.022f,nose+.032f),
            new(l,snub,nose,nose)
        };
    }

    void Commission()
    {
        int id=spec.id;
        var chromeLine=id==6?champagne:chrome;
        float front=halfLength, y=lines[lines.Length-1].z,b=Belt;
        // Hand-built light signatures and intakes, from twin scalloped grilles
        // to the continuous electric visor. These sit proud of the nose.
        if(!spec.Electric && (!spec.Race || id==12))
        {
            float gw=id==6?.506f:id==12?.65f:id==4?.461f:.445f,h=id==6?.439f:spec.Race?.184f:spec.Utility?.428f:.312f;
            var centre=V(0,y-h*.5f-.064f,front-.015f);
            detail.Box(centre,V(gw*2,h,.062f),black);
            for(int q=-16;q<=16;q++)
            {
                var p=centre+V(q*gw/16,0,.037f);
                metal.Box(p,V(id==4&&q==0?.048f:.009f,h,.016f),id==6||id==9?chromeLine:steel);
                if(q<16)foreach(int s in sides)
                {
                    Vector3 Rim(int n)=>centre+V(n*gw/16,s*h*.5f+(id==4?.03f*Sin(n*PI/16):0),.046f);
                    Beam(metal,Rim(q),Rim(q+1),.013f,chromeLine);
                }
            }
            if(id==6)
            {
                var p=V(0,y+.063f,front-.049f);
                metal.Pole(p,p+V(0,.095f,0),.022f,.002f,gilt);
                metal.Oval(p+V(0,.091f,0),V(.027f,.031f,.008f),gilt);
            }
        }
        else if(spec.Electric)Beam(leds,V(-.61f,y-.071f,front),V(.61f,y-.071f,front),.012f,ice);
        foreach(int s in sides)
        {
            Vector3 Nose(float x,float rise,float inset)=>V(s*x,y+rise,front-inset);
            Vector3 Tail(float x,float rise,float inset)=>V(s*x,b+rise,-front+inset);
            if(id==9||id==11||id==15||id==25||id==28||id==36)
            {
                for(int i=0;i<(id==9||id==28?2:1);i++)
                {
                    var p=Nose(id==9||id==28?.579f+i*.211f:.718f,id==11?.043f:-.076f,.08f+i*.062f);
                    float r=(id==9||id==28?.108f:.139f)-i*.022f;
                    metal.Oval(p,V(r,r,.097f),chromeLine,22,11);
                    leds.Oval(p+V(0,0,.028f),V(r*.78f,r*.78f,.079f),ivory,20,9);
                    detail.Oval(p+V(0,0,.062f),V(r*.51f,r*.51f,.05f),steel,16,7);
                }
            }
            else
            {
                Vector3 Led(float u)=>Nose(.498f+u*.381f,-.078f+.079f*u*u,.008f+.201f*Pow(u,4));
                for(int i=0;i<12;i++)
                {
                    var a=Led(i/12f);var c=Led((i+1)/12f);
                    Beam(detail,a,c,.057f,glass);
                    Beam(leds,a+V(0,.019f,.053f),c+V(0,.019f,.053f),.014f,ice);
                }
                if(id==8||id==14)Beam(leds,Led(.5f)+V(0,0,.059f),Nose(.58f,.105f,.43f),.022f,ice);
                for(int i=0;i<3;i++)leds.Oval(Led(.22f+i*.2f)+V(0,-.019f,.055f),V(.031f,.016f,.012f),ivory);
            }
            if(id==7)
                for(int i=0;i<2;i++)
                {
                    var p=Tail(.54f+.216f*i,-.151f,.039f+.071f*i);
                    red.Oval(p,V(.096f,.096f,.073f),garnet,18,9);
                    detail.Oval(p-V(0,0,.047f),V(.064f,.064f,.037f),black,14,7);
                }
            else
            {
                var p=Tail(spec.Race||spec.Electric?0:.316f,-.144f,0);
                var q=Tail(.72f,-.127f,.012f);
                Beam(detail,p,q,.054f,black);
                Beam(red,p-V(0,0,.054f),q-V(0,0,.054f),.018f,garnet);
                Beam(red,q-V(0,0,.054f),Tail(.923f,-.083f,.109f),.027f,garnet);
            }
            Intakes(s);
            TurnLamp(s,Nose(.805f,-.121f,.07f),Tail(.79f,-.191f,.057f));
            if(!spec.Electric)
            {
                var pipe=Tail(.561f,.293f-b,.016f);
                metal.Pole(pipe,pipe+V(0,0,.137f),.092f,.095f,chromeLine,18);
                detail.Oval(pipe,V(.078f,.078f,.013f),black,16,6);
            }
            float mid=spec.Race?.967f:.993f;
            Beam(metal,V(s*mid,b-.097f,-.82f),V(s*mid,b-.097f,.865f),.011f,chromeLine);
            metal.Box(V(mid*s,b-.166f,-.093f),V(.042f,.027f,.17f),chromeLine);
            if(spec.Race && !spec.FourDoors && spec.style!=P.GT)
            {
                var a=V(s*1.029f,b-.112f,-.891f);var q=V(s*Max(.844f,lines[5].y),.264f,.521f);
                detail.Face(a,V(s*1.018f,.264f,-.834f),q,V(s*.994f,b-.201f,-.113f),carbon);
                Beam(metal,a,q,.023f,shell);
            }
            if(spec.FourDoors)
            {
                metal.Box(V(1.029f*s,b-.17f,-1.172f),V(.038f,.024f,.175f),chromeLine);
                Beam(metal,V(s*.882f,b,-1.379f),V(s*.738f,spec.canopy,-1.21f),.032f,chromeLine);
            }
        }
        for(int j=-4;j<=4;j++)detail.Box(V(j*.112f,.204f,-front+.072f),V(.022f,.114f,.209f),graphite);
        Plate(V(0,b-.349f,-front),.8f,5,9,id/10,id%10);
    }

    void Salon(BayMesh m,BayMesh trim,BayMesh glow,Color silk,Color walnut,Color led)
    {
        m.Box(V(0,.462f,-1.2f),V(1.578f,.133f,1.68f),C(0x3e2732));
        m.Box(V(0,.651f,-1.199f),V(.262f,.315f,1.31f),walnut);
        m.Box(V(0,.825f,-1.55f),V(.251f,.07f,.568f),silk);
        foreach(int s in sides)
        {
            var baseAt=V(.436f*s,.565f,-1.445f);
            // A padded, raked shell with a quilted centre. Sample the
            // stitching on the actual upholstery so corners stay attached.
            Vector3 Cushion(float u,float v,bool back)
            {
                float x=(back?.259f-.022f*v:.259f)*u;
                float crown=(1-u*u)*Sin(v*PI);
                if(back)return baseAt+V(x,.08f+.529f*v,-.013f-.16f*v+.053f*crown+.049f*u*u);
                return baseAt+V(x,.093f+.043f*crown+.037f*u*u-.051f*v*v,-.061f+.653f*v);
            }
            foreach(bool back in new[]{false,true})
            {
                var underside=back?V(0,0,-.121f):V(0,-.113f,0);
                for(int j=0;j<16;j++)for(int i=0;i<12;i++)
                {
                    Vector3 P(int h,int r)=>Cushion((h-6)/6f,r/16f,back);
                    var a=P(i,j);var b=P(i+1,j);var c=P(i+1,j+1);var d=P(i,j+1);
                    m.Face(a,b,c,d,silk*(.918f+.081f*Cos((i-5.5f)*.31f)));
                    if(i==0 || i==11)
                    {
                        var p=i==0?a:b;var q=i==0?d:c;
                        m.Face(p,q,q+underside,p+underside,silk*.76f);
                        Beam(trim,p,q,.0032f,champagne);
                    }
                    if(j==0 || j==15)
                    {
                        var p=j==0?a:d;var q=j==0?b:c;
                        m.Face(p,q,q+underside,p+underside,silk*.72f);
                    }
                }
                for(int j=0;j<6;j++)for(int k=-2;k<=2;k++)foreach(int edge in sides)
                {
                    Vector3 Stitch(float row,float col)=>Cushion(col*.283f,.061f+row*.141f,back)-underside*.023f;
                    Beam(m,Stitch(j,k),Stitch(j+.5f,k+edge*.5f),.0018f,champagne);
                    Beam(m,Stitch(j+1,k),Stitch(j+.5f,k+edge*.5f),.0018f,champagne);
                }
            }
            m.Oval(baseAt+V(0,.682f,-.203f),V(.186f,.114f,.114f),silk,22,11);
            m.Oval(baseAt+V(0,.608f,-.148f),V(.146f,.091f,.078f),silk*.922f,18,9);
            var panel=V(.444f*s,.966f,-.471f);
            trim.Box(panel,V(.419f,.257f,.022f),champagne);
            m.Box(panel-V(0,0,.017f),V(.392f,.226f,.019f),glass);
            for(int j=0;j<7;j++)
                glow.Box(panel+V(.044f*j-.13f,-.049f,-.028f),V(.012f,.046f+.027f*Cos(j),.004f),ice);
            m.Box(V(.788f*s,.791f,-1.348f),V(.121f,.551f,1.166f),silk);
            m.Box(V(.772f*s,.919f,-1.337f),V(.12f,.09f,1.144f),walnut);
            glow.Box(V(.704f*s,.949f,-1.331f),V(.009f,.009f,1.109f),led);
            trim.Oval(V(.053f*s,.817f,-.997f),V(.044f,.019f,.044f),champagne);
            m.Oval(V(.053f*s,.823f,-.997f),V(.038f,.018f,.038f),black);
        }
    }
}
