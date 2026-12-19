using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    static readonly Color champagne=C(0xc99871);
    float Belt=>spec.Race?.736f+(spec.canopy-1.13f)*.49f:spec.canopy*.64f;
    float BackScreen=>Max(-halfLength+.216f,spec.roofBack+(spec.id==13?-.458f:spec.Race?-1.036f:-.801f));

    // Fit the haunches to each pair of axles and the roof, then fair the
    // sections in Surface(). The compact coupe has its mass over the rear.
    Vector4[] Stations()
    {
        bool wedge=spec.id==8||spec.id==14;
        float b=Belt,l=halfLength-.042f,a=axle,nose=wedge?.451f:spec.Race?.562f:b*.862f;
        float flare=spec.Race?1.079f:1.022f;
        float crest=spec.id==11?.91f:spec.Race?.837f:Max(b,.932f);
        return new Vector4[]{
            new(-l,.714f,b-.062f,b-.068f),new(-l+.16f,.947f,b-.024f,b-.01f),
            new(-a-.338f,1.017f,b+.027f,crest+.039f),new(-a,flare,b+.036f,crest+.094f),
            new(-a+.461f,1.015f,b+.034f,b+.045f),new(.19f,spec.Race?.966f:.989f,b,b-.019f),
            new(a-.441f,1.009f,b,Max(b,.777f)),new(a,flare-.012f,Lerp(b,nose,.35f),crest),
            new(a+.359f,1.018f,Lerp(b,nose,.65f),Lerp(crest,nose,.241f)),
            new(l-.238f,.959f,nose+.064f,nose+.108f),new(l-.077f,.854f,nose+.029f,nose+.048f),
            new(l,.704f,nose,nose)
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
            float gw=id==6?.506f:id==12?.65f:id==4?.461f:.445f,h=id==6?.493f:spec.Race?.184f:.308f;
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
            if(id==9||id==11)
            {
                for(int i=0;i<(id==9?2:1);i++)
                {
                    var p=Nose(id==11?.698f:.579f+i*.211f,id==11?.043f:-.076f,.08f+i*.062f);
                    float r=(id==11?.139f:.108f)-i*.022f;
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
            if(spec.Race)
            {
                var a=V(s*1.029f,b-.112f,-.891f);var q=V(s*.972f,.264f,.521f);
                detail.Face(a,V(s*1.018f,.264f,-.834f),q,V(s*.994f,b-.201f,-.113f),carbon);
                Beam(metal,a,q,.023f,shell);
            }
            if(id==6 || id==13 || id==5 || id==10)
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
            var baseAt=V(.436f*s,.605f,-1.542f);
            m.Oval(baseAt+V(0,.025f,.182f),V(.313f,.105f,.374f),silk,20,9);
            m.Oval(baseAt+V(0,.291f,-.123f),V(.319f,.416f,.171f),silk,20,9);
            m.Oval(baseAt+V(0,.664f,-.169f),V(.192f,.157f,.124f),silk,18,10);
            for(int i=0;i<6;i++)for(int k=-2;k<=2;k++)
            foreach(int u in sides)
            {
                Vector3 Stitch(float row,float col)=>baseAt+V(col*.074f,.117f+row*.074f,.053f-.001f*Pow(row-2.7f,2)-.005f*col*col);
                Beam(m,Stitch(i,k),Stitch(i+.5f,k+u*.5f),.0024f,champagne);
                Beam(m,Stitch(i+1,k),Stitch(i+.5f,k+u*.5f),.0024f,champagne);
            }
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
