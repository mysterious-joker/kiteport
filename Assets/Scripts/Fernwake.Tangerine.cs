using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Tangerine is a small dayboat with a built-down keel and a cutaway cockpit.
    // The stations run aft to forward, ending in a raked stem. All trim follows
    // the same sheer, including the raised foredeck, transom cap and lifelines.
    Transform Launch()
    {
        var m=new BayMesh();
        Color deep=C(0x103552),lagoon=C(0x097487),boot=C(0xf8edcf),gold=C(0xf2b651),
            teak=C(0xc98651),oak=C(0x703822),rope=C(0xe7cea0),ink=C(0x203441),
            orange=C(0xf96a23),amber=C(0xffdd8c);
        float Beam(float u)=>(.81f+.31f*Sin(PI*u))*(1-Pow(u,3.1f))+.012f;
        float Rail(float u)=>.545f+.083f*Cos(PI*1.55f*u)+.23f*Pow(u,4);
        Vector3 Edge(int side,float u,float rise=0,float inset=0)=>
            V(side*(Beam(u)-inset),Rail(u)+rise,-2.68f+u*5.61f);
        void Line(Vector3 a,Vector3 b,float size,Color paint)=>m.Pole(a,b,size,size,paint,6);
        void Pin(Vector3 p,float size,Color paint)=>m.Oval(p,Vector3.one*size,paint,8,5);

        float[] heights={-.63f,-.39f,-.16f,.014f,.062f,.12f,.34f,.364f,.41f,.455f,.477f,.50f};
        float[] fullness={.05f,.54f,.82f,.916f,.94f,.96f,1,1,1,1.012f,1.018f,1};
        Color[] paint={oak,C(0x9a452d),deep,boot,lagoon,deep,gold,deep,boot,oak,teak};
        Vector3 Plank(int side,float u,int j)
        {
            var edge=Edge(side,u);
            float low=1-InverseLerp(-.65f,.5f,heights[j]);
            return V(edge.x*fullness[j],heights[j]+(edge.y-.50f)*(1-.56f*low)+
                .31f*low*Pow(Abs(u*2-1),3),edge.z+.39f*low*(1-2*u));
        }
        const int stations=36;
        for(int i=0;i<stations;i++)
        {
            float a=i/(float)stations,b=(i+1f)/stations;
            for(int side=-1;side<=1;side+=2)
            {
                float u=side>0?a:b,v=side>0?b:a;
                for(int j=0;j<paint.Length;j++)
                    m.Face(Plank(side,u,j),Plank(side,u,j+1),Plank(side,v,j+1),Plank(side,v,j),paint[j]);
                var l=Edge(side,u);var r=Edge(side,v);
                float Width(float t)=>Min(Beam(t),.148f);
                var insideL=Edge(side,u,0,Width(u));var insideR=Edge(side,v,0,Width(v));
                m.Face(l,insideL,insideR,r,teak);
                Line(l,r,.022f,gold);
                m.Face(insideL,insideR,insideR+Vector3.down*.32f,insideL+Vector3.down*.32f,oak);
                Line(insideL,insideR,.017f,oak);
                // Fore and aft decks slope with the topsides, meeting the footwell.
                if(i<4 || i>=19)
                {
                    m.Face(insideL,Edge(0,u),Edge(0,v),insideR,teak);
                    for(int j=1;j<6;j++)
                    {
                        float f=j/6f;
                        Line(Vector3.Lerp(Edge(0,u),insideL,f),Vector3.Lerp(Edge(0,v),insideR,f),.004f,oak);
                    }
                }
            }
            m.Face(Plank(-1,a,0),Plank(1,a,0),Plank(1,b,0),Plank(-1,b,0),deep);
        }
        for(int j=0;j<paint.Length;j++)
        {
            m.Face(Plank(-1,0,j),Plank(-1,0,j+1),Plank(1,0,j+1),Plank(1,0,j),paint[j]);
            m.Face(Plank(1,1,j),Plank(1,1,j+1),Plank(-1,1,j+1),Plank(-1,1,j),paint[j]);
        }
        foreach(float u in new[]{4f/stations,19f/stations})
        {
            var x=Edge(-1,u);var y=Edge(1,u);
            m.Face(x,y,y+Vector3.down*.28f,x+Vector3.down*.28f,oak);
            Line(x,y,.022f,oak);
        }
        m.Box(V(0,.277f,-.89f),V(1.65f,.068f,2.45f),oak);
        for(int i=-6;i<=6;i++)
            m.Box(V(.127f*i,.311f,-.89f),V(.121f,.022f,2.39f),teak*(.94f+.06f*Sin(i*27)));
        m.Box(V(.67f,.42f,-.93f),V(.36f,.20f,1.96f),oak);
        m.Box(V(.67f,.553f,-.93f),V(.38f,.08f,1.99f),boot);
        for(int i=0;i<3;i++)m.Box(V(.67f,.598f,-1.57f+.64f*i),V(.36f,.045f,.615f),C(0x58aca8));
        // Glazed skylight, brass frame and battens.
        m.Box(V(0,.532f,1.15f),V(.81f,.124f,.68f),oak);
        m.Box(V(0,.60f,1.15f),V(.766f,.04f,.63f),gold);
        m.Box(V(0,.625f,1.15f),V(.713f,.024f,.57f),deep);
        for(int i=-2;i<=2;i++)m.Box(V(.139f*i,.65f,1.15f),V(.027f,.029f,.59f),teak);
        for(int s=-1;s<=1;s+=2)
        {
            var prior=Edge(s,0,.31f);
            foreach(float u in new[]{0,.16f,.34f,.56f,.72f,.87f,.995f})
            {
                var pin=Edge(s,u);var top=pin+Vector3.up*.31f;
                Line(pin,top,.014f,gold);
                if(u>0)
                {
                    var sag=(prior+top)*.5f-Vector3.up*.042f;
                    Line(prior,sag,.011f,rope);Line(sag,top,.011f,rope);
                }
                prior=top;
            }
            // Stern lamps, deck fittings and cork fenders.
            var lamp=Edge(s,0,.335f);
            m.Pole(lamp,lamp+V(0,.15f,0),.064f,.078f,amber,10);
            m.Pole(lamp+V(0,.15f,0),lamp+V(0,.225f,0),.10f,.018f,ink,10);
            m.Pole(lamp-Vector3.up*.023f,lamp,.083f,.083f,ink);
            for(int i=0;i<4;i++)
            {
                var ray=Ring(PI*.5f*i)*.064f;
                Line(lamp+ray,lamp+ray+V(0,.15f,0),.009f,oak);
            }
            foreach(float u in new[]{.12f,.45f})
            {
                var pin=Edge(s,u,.04f,-.096f);
                Line(Edge(s,u,.22f),pin,.013f,rope);
                m.Oval(pin-V(0,.195f,0),V(.081f,.203f,.081f),boot);
                m.Pole(pin-V(0,.14f,0),pin-V(0,.11f,0),.081f,.076f,lagoon);
            }
            foreach(float u in new[]{.025f,.51f,.78f})
            {
                var pin=Edge(s,u,.008f,.08f);
                m.Pole(pin,pin+V(0,.071f,0),.061f,.044f,ink);
                Line(pin+V(0,.072f,-.10f),pin+V(0,.072f,.10f),.022f,gold);
            }
            Line(Edge(s,.56f,.025f),V(0,5.15f,.52f),.009f,rope);
            Line(Edge(s,.32f,.03f),V(0,3.98f,.52f),.011f,ink);
        }
        // A coiled warp and a gilded compass set into the stern.
        Vector3 Coil(float t)=>V(.38f,.597f,-2.35f)+Ring(t)*(.055f+.0049f*t);
        for(int i=0;i<99;i++)Line(Coil(i*.245f),Coil((i+1)*.245f),.014f,rope);
        var jewel=V(0,.259f,-2.598f);
        for(int i=0;i<8;i++)
        {
            float a=PI*.25f*i;
            var ray=V(Sin(a),Cos(a),0);
            var point=jewel+ray*(i%2==0?.17f:.106f);
            point.z-=ray.y*.043f;
            m.Pole(jewel,point,.038f,.002f,gold,5);
        }
        Pin(jewel,.061f,orange);
        var wheel=V(-.48f,1.18f,-1.102f);
        m.Pole(wheel+V(0,-.866f,.12f),wheel+V(0,0,.12f),.079f,.051f,oak);
        Line(wheel+V(0,0,.135f),wheel,.052f,gold);
        Line(V(0,.42f,.52f),V(0,5.91f,.52f),.057f,oak);
        foreach(float y in new[]{.61f,1.85f,1.96f,4,5.56f,5.88f})
            m.Pole(V(0,y,.52f),V(0,y+.05f,.52f),.068f,.068f,gold);
        Line(V(0,5.49f,.52f),Edge(0,.992f,.07f),.013f,rope);
        var hull=m.Finish("Tangerine • lapstrake hull",bay.root,bay.paint);
        m=new BayMesh();
        Vector3 Rim(int i)=>V(Cos(i*PI/18),Sin(i*PI/18),0);
        for(int i=0;i<36;i++)
        {
            Line(Rim(i)*.235f,Rim(i+1)*.235f,.018f,oak);
            if(i%6==0)Line(Vector3.zero,Rim(i)*.27f,.013f,gold);
        }
        Pin(Vector3.zero,.056f,gold);
        helm=m.Finish("Helm",hull,bay.paint);
        helm.localPosition=wheel;

        // Cut the cloth in curved panels. The hems and emblem live on the
        // canvas itself, so both sides read from a distance without decals.
        void Cloth(bool jib)
        {
            Vector3 Sail(float u,float h)
            {
                float foot=1-h;
                float belly=Sin(u*PI)*foot*(.32f+.12f*Sin(PI*h));
                if(jib)return V(-foot*.80f*(1-u)+belly,.98f+4.39f*h+.29f*foot*(1-u),
                    .52f+foot*(.065f+2.27f*u));
                return V(belly,1.95f+3.59f*h+.085f*foot*Sin(PI*u),
                    -.072f-(2.66f*foot+.091f+.26f*Sin(PI*h))*u);
            }
            Color Panel(float u,float h)
            {
                if(jib)
                {
                    if(h<.034f || u>.972f)return lagoon;
                    if(h<.068f || h>.84f)return orange;
                    if(h<.095f)return gold;
                    return boot;
                }
                if(h>.88f || h<.045f || u>.965f)return lagoon;
                if(h>.817f || h<.095f)return orange;
                if(h<.119f)return gold;
                return boot;
            }
            int cols=jib?22:28,rows=jib?30:42;
            for(int j=0;j<rows;j++)
            {
                float a=j/(float)rows,b=(j+1f)/rows;
                for(int i=0;i<cols;i++)
                {
                    float u=i/(float)cols,v=(i+1f)/cols;
                    m.Face(Sail(u,a),Sail(u,b),Sail(v,b),Sail(v,a),Panel((u+v)*.5f,(a+b)*.5f));
                }
                Line(Sail(0,a),Sail(0,b),.012f,rope);
                Line(Sail(1,a),Sail(1,b),.011f,rope);
            }
            if(!jib)
            {
                // Two thin inlays over the camber, subdivided along each ray.
                // The compass rim stays round without a dense canvas grid.
                for(int side=-1;side<=1;side+=2)
                {
                    Vector3 Patch(Vector2 offset)
                    {
                        float h=.34f+offset.y/3.59f;
                        float width=2.66f*(1-h)+.091f+.26f*Sin(PI*h);
                        return Sail(.49f+offset.x/width,h)+V(side*.0065f,0,0);
                    }
                    void Sew(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color col)
                    {
                        if(side<0)m.Face(Patch(a),Patch(b),Patch(c),Patch(d),col);
                        else m.Face(Patch(d),Patch(c),Patch(b),Patch(a),col);
                    }
                    Vector2 Radial(float i)=>new(Sin(i*PI/32),Cos(i*PI/32));
                    for(int i=0;i<64;i++)
                    {
                        var a=Radial(i);var b=Radial(i+1);
                        Sew(a*.005f,a*.133f,b*.133f,b*.005f,orange);
                        Sew(a*.133f,a*.171f,b*.171f,b*.133f,gold);
                        if(i%16!=0 && i%16!=15)Sew(a*.49f,a*.518f,b*.518f,b*.49f,gold);
                        if(i%4==2)Sew(a*.444f,a*.487f,b*.487f,b*.444f,lagoon);
                    }
                    for(int i=0;i<8;i++)
                    {
                        var axis=Radial(8*i);
                        var tip=axis*(i%2==0?.638f:.411f);
                        var start=axis*.171f;
                        for(int j=0;j<6;j++)
                        {
                            float u=j/6f,v=(j+1)/6f;
                            var a=Vector2.Lerp(start,tip,u);var b=Vector2.Lerp(start,tip,v);
                            var l=Radial(8*i-4)*.203f;var r=Radial(8*i+4)*.203f;
                            Sew(Vector2.Lerp(l,tip,u),Vector2.Lerp(l,tip,v),b,a,i%2==0?deep:lagoon);
                            Sew(a,b,Vector2.Lerp(r,tip,v),Vector2.Lerp(r,tip,u),i%2==0?lagoon:gold);
                        }
                    }
                }
            }
            for(int i=0;i<14;i++)
            for(int j=0;j<7;j++)
            {
                float h=j/7f;
                Line(Sail(i/14f,h),Sail((i+1)/14f,h),j==0?.011f:.0045f,j==0?gold:rope);
            }
        }
        m=new BayMesh();
        Cloth(true);
        // Forked pennant above the head of the mainsail.
        for(int i=0;i<=14;i++)
        {
            float f=i/14f;
            var p=V(.09f*Sin(f*6)+.32f*f,5.93f-.105f*f,.52f-.96f*f);
            float flap=.52f*f;
            var tint=f<.16f?gold:orange;
            int k=m.Point(p,Vector3.left,tint,flap);
            m.Point(p+V(0,-.14f,-.13f*Pow(f,5)),Vector3.left,tint,flap);
            m.Point(p+V(0,-.28f,0),Vector3.left,tint,flap);
            if(i>0){m.Quad(k-3,k-2,k+1,k);m.Quad(k-2,k-1,k+2,k+1);}
        }
        m.Finish("Staysail and pennant",hull,bay.paint);
        m=new BayMesh();
        Cloth(false);
        Line(V(0,1.89f,0),V(0,1.89f,-2.92f),.041f,oak);
        Line(V(0,1.89f,-2.77f),V(0,1.89f,-2.92f),.047f,gold);
        Line(V(0,1.89f,-2.89f),V(0,5.78f,0),.009f,rope);
        mainSheet=m.Finish("Evening star • mainsail",hull,bay.paint);
        mainSheet.localPosition=V(0,0,.52f);
        return hull;
    }
}
