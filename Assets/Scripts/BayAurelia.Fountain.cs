using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        Material springWater;
        static readonly int WaterClock=Shader.PropertyToID("_WaterClock");

        void Fountain()
        {
            var square=Frame("The swans of the four winds",V(0,4.08f,-318));
            var works=new SwanSpring();
            works.Basin();
            works.Dial();
            works.Falls();
            works.stone.Finish("Hourglass fountain",square,paint);
            var bronze=new Material(Resources.Load<Shader>("BayHeavenCraft"));
            bronze.SetFloat("_Court",2);
            works.chased.Finish("Verdigris, cloisonné and fire gilt",square,bronze);
            // The camera and character collide with broad surfaces only. No snagging
            // on feathers, small medallions or any of the water paths.
            var limit=new BayMesh();
            limit.Pole(Up(-.04f),Up(.66f),2.86f,2.77f,sand,48);
            limit.Pole(Up(.65f),Up(1.79f),.51f,.29f,sand,16);
            limit.Pole(Up(1.79f),Up(2.25f),.29f,1.20f,sand,24);
            limit.Pole(Up(2.25f),Up(2.41f),1.20f,1.20f,sand,24);
            limit.Oval(Up(3.36f),Vector3.one*.81f,sand,16,8);
            for(int k=0;k<4;k++)
            {
                var d=Ring(k*PI*.5f);
                limit.Oval(d*1.05f+Up(.76f),V(.32f+Abs(d.x)*.24f,.25f,.32f+Abs(d.z)*.24f),sand,10,6);
                limit.Pole(d*1.41f+Up(.79f),d*1.39f+Up(1.47f),.17f,.13f,sand,8);
            }
            var shell=limit.Finish("Swan pool • smooth coping",square,paint,true,false);
            shell.GetComponent<MeshRenderer>().enabled=false;
            springWater=new Material(Resources.Load<Shader>("SwanSpring"));
            spray=works.water.Finish("Twelve springs • four quarters",square,springWater,false,false);
            petal=works.Petal().Finish("Last petal",town,warm,false,false);
        }

        // Use the same local clock as the suspended flower and tower mechanism.
        // Nothing in the shader reads Unity's uninterrupted wall clock.
        void FountainTick(float t,float daylight,Vector3 p)
        {
            bool near=(p-spray.position).sqrMagnitude<225*225;
            if(spray.gameObject.activeSelf!=near)spray.gameObject.SetActive(near);
            if(near)Shader.SetGlobalFloat("_AureliaFlow",t);
            if(near)springWater.SetVector(WaterClock,new Vector4(t,1-Clamp01(daylight),0,0));
        }

        sealed class SwanSpring
        {
            public readonly BayMesh stone=new(),chased=new(),water=new();
            static readonly Color limestone=C(0xffe6c3),ochre=C(0xcd9a6a),flax=C(0xf4ce9e),
                deep=C(0x143e48),green=C(0x247675),aqua=C(0x62b6a3), gilt=C(0xf9bb50),
                amber=C(0xb57632),snow=C(0xfff6c9);
            const float Level=.59f, Impact=2.16f;

            // Section from the foot upwards and then back down the inside.
            // Varying the amplitude of each course allows the same flutes to
            // travel through the cornice while disappearing into the plinth.
            static void Turn(BayMesh m,int lobes,params (float y,float r,float flute,Color tint)[] courses)
            {
                int count=lobes*8;
                for(int j=0;j<courses.Length-1;j++)
                {
                    var a=courses[j];var b=courses[j+1];
                    int start=0;
                    for(int k=0;k<=count;k++)
                    {
                        float q=2*PI*k/count, phase=q*lobes;
                        var d=Ring(q);var right=Ring(q+PI/2);
                        float f=.5f+.5f*Cos(phase);
                        var u=d*(a.r+a.flute*f)+Up(a.y);
                        var v=d*(b.r+b.flute*f)+Up(b.y);
                        var tangent=right*(a.r+b.r+(a.flute+b.flute)*f)-d*(.5f*lobes*Sin(phase)*(a.flute+b.flute));
                        var norm=Vector3.Cross(tangent,v-u).normalized;
                        int index=m.Point(u,norm,a.tint);
                        m.Point(v,norm,b.tint);
                        if(k>0)m.Quad(start,index,index+1,start+1);
                        start=index;
                    }
                }
            }

            // A continuous tapered sweep for necks, orbit bands, quills and leaves.
            static void Sweep(BayMesh m,Vector3 across,int sides,Color lower,Color upper,
                params (Vector3 p,float width,float depth)[] path)
            {
                int first=0;
                for(int j=0;j<path.Length;j++)
                {
                    var axis=(path[Min(j+1,path.Length-1)].p-path[Max(0,j-1)].p).normalized;
                    var b=Vector3.Cross(axis,across).normalized;
                    var a=Vector3.Cross(b,axis).normalized;
                    var section=path[j];
                    for(int i=0;i<sides;i++)
                    {
                        float q=2*PI*i/sides;
                        var u=a*Cos(q);var v=b*Sin(q);
                        var normal=(u*section.depth+v*section.width).normalized;
                        int n=m.Point(section.p+u*section.width+v*section.depth,normal,
                            Color.Lerp(lower,upper,.74f*j/(path.Length-1)+.26f*(.5f+.5f*normal.y)));
                        if(i==0 && j==0)first=n;
                        if(j==0)continue;
                        int next=i==sides-1?n+1-sides:n+1;
                        m.Quad(n-sides,next-sides,next,n);
                        if(i>0 && i<sides-1)
                        {
                            if(j==1)m.Tri(first,first+i+1,first+i);
                            if(j==path.Length-1)m.Tri(n-i,n,n+1);
                        }
                    }
                }
            }
            public void Basin()
            {
                Turn(stone,12,(-.06f,2.88f,0,ochre),(.075f,2.88f,0,flax),(.13f,2.83f,0,limestone),
                    (.13f,2.72f,.056f,flax),(.209f,2.66f,.06f,ochre),(.244f,2.65f,.06f,flax),
                    (.53f,2.65f,.06f,flax),(.586f,2.70f,.073f,ochre),(.621f,2.736f,.07f,limestone),
                    (.704f,2.736f,.07f,flax),(.736f,2.702f,.07f,limestone),(.736f,2.505f,.067f,limestone),
                    (.69f,2.478f,.062f,flax),(.372f,2.478f,.062f,green),(.3f,.45f,0,deep));
                Turn(chased,12,(.231f,2.661f,.06f,amber),(.259f,2.66f,.06f,gilt),
                    (.278f,2.656f,.06f,deep),(.504f,2.656f,.06f,green),(.523f,2.66f,.06f,gilt),
                    (.537f,2.661f,.06f,amber));
                Turn(chased,12,(.738f,2.61f,.066f,gilt),(.738f,2.56f,.066f,amber));
                // Enamel rosettes alternate with narrow gilt lozenges. Twelve
                // bright centres repeat the familiar hour marks on the tower.
                for(int j=0;j<12;j++)
                {
                    float q=j*PI/6;
                    var ray=Ring(q);var side=Ring(q+PI/2);
                    var c=ray*2.72f+Up(.389f);
                    for(int k=0;k<8;k++)
                    {
                        float angle=k*PI/4;
                        Vector3 Axis(float theta)=>side*Sin(theta)+Up(Cos(theta));
                        var v=Axis(angle);
                        var w=Axis(angle+PI/2);
                        float x=k%2==0?.139f:.097f;
                        chased.Face(c,c+v*.074f+w*.029f,c+v*x,c+v*.074f-w*.029f,gilt);
                    }
                    chased.Pole(c,c+ray*.034f,.055f,.042f,amber,12,gilt);
                    chased.Oval(c+ray*.033f,Vector3.one*.032f,snow,8,5);
                    foreach(int s in signs)
                    {
                        var a=c+side*(.168f*s);
                        var b=Ring(q+s*PI/12)*2.662f+Up(.389f);
                        var h=Ring(q+s*PI/24)*2.69f+Up(.389f);
                        chased.Face(a,h+Up(.037f),b,h-Up(.037f),s>0?gilt:amber);
                        chased.Pole(c+ray*.008f+Up(.335f)+side*(.37f*s),
                            c-ray*.253f+Up(.348f)+side*(.33f*s),.006f,.006f,ochre,4);
                    }
                }
                Turn(stone,12,(.3f,.57f,0,ochre),(.69f,.57f,0,flax),(.775f,.48f,.038f,limestone),
                    (.84f,.39f,0,ochre),(.91f,.415f,0,limestone),(.97f,.386f,0,flax),
                    (1.17f,.277f,.064f,flax),(1.39f,.216f,.061f,limestone),(1.52f,.235f,.067f,flax),
                    (1.66f,.34f,.07f,ochre),(1.73f,.42f,0,limestone),(1.79f,.385f,0,ochre),
                    (1.91f,.53f,.06f,flax),(2.024f,.89f,.096f,limestone),(2.11f,1.03f,.104f,flax),
                    (2.21f,1.126f,.092f,limestone),(2.289f,1.147f,.084f,ochre),
                    (2.36f,1.133f,.084f,limestone),(2.36f,1.026f,.073f,limestone),
                    (2.15f,.83f,.056f,green),(2.07f,.14f,0,deep));
                Turn(chased,12,(.849f,.402f,0,amber),(.904f,.427f,0,gilt),(.929f,.41f,0,amber));
                Turn(chased,12,(1.673f,.423f,0,deep),(1.718f,.429f,0,gilt),(1.743f,.421f,0,amber));
                Turn(chased,12,(2.211f,1.132f,.093f,amber),(2.244f,1.152f,.091f,gilt),
                    (2.277f,1.156f,.089f,deep),(2.308f,1.159f,.088f,gilt),(2.326f,1.15f,.087f,amber));
                for(int k=0;k<4;k++)Swan(k*PI/2);
            }

            void Swan(float q)
            {
                var f=Ring(q);var d=Ring(q+PI/2);
                Vector3 P(float r,float h,float x=0)=>f*r+Up(h)+d*x;
                Sweep(chased,d,16,deep,green,(P(.49f,1.06f),.008f,.008f),(P(.67f,.87f),.152f,.11f),
                    (P(.89f,.747f),.251f,.18f),(P(1.15f,.715f),.298f,.235f),(P(1.36f,.731f),.218f,.203f),
                    (P(1.45f,.807f),.10f,.118f),(P(1.45f,.842f),.023f,.069f));
                Sweep(chased,d,12,green,aqua,(P(1.27f,.77f),.148f,.158f),(P(1.405f,.882f),.121f,.128f),
                    (P(1.448f,1.02f),.091f,.099f),(P(1.41f,1.146f),.076f,.084f),
                    (P(1.329f,1.308f),.067f,.074f),(P(1.331f,1.402f),.076f,.08f),
                    (P(1.384f,1.474f),.087f,.076f),(P(1.464f,1.5f),.099f,.094f),
                    (P(1.56f,1.491f),.083f,.071f),(P(1.591f,1.45f),.041f,.036f));
                Sweep(chased,d,10,amber,gilt,(P(1.521f,1.46f),.078f,.056f),
                    (P(1.609f,1.43f),.051f,.032f),(P(1.72f,1.410f),.035f,.026f));
                foreach(int s in signs)
                {
                    chased.Oval(P(1.502f,1.501f,.093f*s),Vector3.one*.028f,deep,9,5);
                    chased.Oval(P(1.511f,1.505f,.113f*s),Vector3.one*.013f,gilt,8,4);
                    // Quills overlap like scales, rising to two swept tips.
                    for(int i=0;i<6;i++)
                    {
                        float t=i/5f;
                        Sweep(chased,Up(1),8,i==0?amber:deep,i==0?gilt:aqua,
                            (P(1.33f,.783f+.055f*t,s*(.172f+.04f*t)),.046f,.028f),
                            (P(1.14f,.786f+.197f*t,s*(.295f+.032f*t)),.072f,.046f),
                            (P(.907f,.797f+.264f*t,s*(.27f+.083f*t)),.074f,.052f),
                            (P(.729f,.85f+.305f*t,s*(.208f+.121f*t)),.063f,.029f),
                            (P(.531f-.041f*t,.944f+.38f*t,s*(.191f+.085f*t)),.004f,.005f));
                    }
                }
            }

            public void Dial()
            {
                // A compass rose sits within three inclined meridians. Leave the
                // south view open to the clock and keep the petal clear below.
                Turn(chased,8,(2.06f,.35f,0,deep),(2.353f,.31f,.054f,green),
                    (2.406f,.363f,0,gilt),(2.477f,.26f,0,amber),(2.543f,.22f,.042f,green),
                    (2.63f,.149f,0,gilt),(2.715f,.119f,0,deep));
                var pole=Up(3.42f);
                chased.Pole(Up(2.60f),Up(4.242f),.043f,.038f,amber,10);
                for(int j=0;j<3;j++)
                {
                    var q=j==0?Quaternion.Euler(90,0,0):j==1?Quaternion.Euler(78,66,0):Quaternion.Euler(-18,9,21);
                    var arc=new (Vector3,float,float)[65];
                    for(int i=0;i<=64;i++)
                        arc[i]=(pole+q*Ring(i*PI/32)*(.807f-.074f*j),j==2?.056f:.036f,j==0?.039f:.026f);
                    Sweep(chased,q*Vector3.up,8,j==1?deep:amber,j==1?aqua:gilt,arc);
                    for(int i=0;i<12;i++)
                    {
                        var v=q*Ring(i*PI/6);
                        if(j==0)
                            chased.Pole(pole+v*.725f,pole+v*.865f,.024f,.027f,gilt,6);
                        if(j!=1)chased.Oval(pole+v*(.807f-.074f*j),Vector3.one*(i%3==0?.065f:.043f),
                            i%3==0?snow:j==2?jade:gilt,9,5);
                    }
                }
                chased.Oval(pole,Vector3.one*.211f,gilt,24,12);
                for(int k=0;k<8;k++)
                {
                    float a=k*PI/4;
                    var ray=V(Sin(a),Cos(a),0);
                    var t=V(Cos(a),-Sin(a),0);
                    var tip=pole+ray*(k%2==0?.578f:.414f);
                    foreach(int s in signs)
                    {
                        var ridge=pole+ray*.181f+V(0,0,s*.122f);
                        var stem=pole+ray*.161f;
                        chased.Face(stem,stem+t*.085f,tip,ridge,gilt);
                        chased.Face(stem,ridge,tip,stem-t*.085f,snow);
                    }
                }
                foreach(int s in signs)
                {
                    chased.Pole(pole+V(0,0,.148f*s),pole+V(0,0,.21f*s),.15f,.111f,amber,18,gilt);
                    chased.Oval(pole+V(0,0,.201f*s),V(.098f,.098f,.057f),aqua,12,7);
                }
                chased.Oval(Up(4.254f),Vector3.one*.073f,amber,10,6);
                chased.Pole(Up(4.30f),Up(4.46f),.061f,.002f,gilt,8);
            }

            public void Falls()
            {
                // Vertex alpha selects pool, jet, or ballistic splash. The bowls
                // and all twelve streams share one transparent batch.
                void Waterline(float h,float r,float flute)
                {
                    var col=new Color(h>1?1:0,0,0);
                    int c=water.Point(Up(h),Up(1),col);
                    for(int i=0;i<=96;i++)
                    {
                        float a=i*PI/48;
                        int n=water.Point(Up(h)+Ring(a)*(r+flute*(.5f+.5f*Cos(a*12))),Up(1),col);
                        if(i>0)water.Tri(c,n-1,n);
                    }
                }
                Waterline(Level,2.488f,.062f);
                Waterline(2.308f,1.015f,.068f);
                for(int k=0;k<12;k++)
                {
                    bool lower=k%3==0;
                    var d=Ring(k*PI/6);
                    var side=Ring(k*PI/6+PI/2);
                    float h=lower?1.41f:2.275f;
                    float r=lower?1.719f:1.305f;
                    if(!lower)
                    {
                        chased.Pole(d*1.147f+Up(h),d*r+Up(h),.087f,.056f,amber,12,gilt);
                        chased.Pole(d*r+Up(h),d*(r+.003f)+Up(h),.047f,.047f,deep,12);
                    }
                    float rise=lower?.008f:.138f;
                    float vy=Sqrt(19.62f*rise);
                    float duration=(vy+Sqrt(vy*vy+19.62f*(h-Level)))/9.81f;
                    float vr=(Impact-r)/duration;
                    for(int j=0;j<=48;j++)
                    {
                        float u=j/48f,t=duration*u;
                        var point=d*(r+vr*t)+Up(h+vy*t-4.905f*t*t);
                        var velocity=d*vr+Up(vy-9.81f*t);
                        var b=Vector3.Cross(velocity,side).normalized;
                        float size=(lower?.025f:.044f)*Sqrt(Max(vr,vy)/velocity.magnitude);
                        for(int i=0;i<8;i++)
                        {
                            var n=side*Cos(i*PI/4)+b*Sin(i*PI/4);
                            int v=water.Point(point+n*size,n,new Color(t,k/12f,u),.5f);
                            if(j>0)
                            {
                                int w=i==7?v-7:v+1;
                                water.Quad(v-8,w-8,w,v);
                            }
                        }
                    }
                    for(int j=0;j<14;j++)
                    {
                        // Droplets encode a phase, speed and bearing. Camera-
                        // facing diamonds use their normal field for the corners.
                        float seed=k*14+j;
                        var tint=new Color(Repeat(seed*.618034f,1),Repeat(seed*.4721f,1),Repeat(seed*.3183f,1));
                        var pos=Up(Level)+d*Impact;
                        int n=water.Point(pos,V(0,1,0),tint,1);
                        water.Point(pos,V(1,0,0),tint,1);
                        water.Point(pos,V(0,-1,0),tint,1);
                        water.Point(pos,V(-1,0,0),tint,1);
                        water.Quad(n,n+1,n+2,n+3);
                    }
                }
            }

            public BayMesh Petal()
            {
                var m=new BayMesh();
                // The close camera at the chime sees the folded underside too.
                Vector3 Leaf(float u,float v)
                {
                    float w=Pow(Max(.001f,Sin(PI*u)),.68f)*(.083f+.097f*u);
                    return V(v*w+.027f*u*u,.102f*u*u+.032f*v*v-.047f*Sin(PI*u),
                        .413f*(u-.5f)-.028f*Pow(u,9)*(1-v*v));
                }
                for(int i=0;i<16;i++)
                {
                    float a=i/16f,b=(i+1)/16f;
                    var tone=Color.Lerp(C(0xc02f58),C(0xffbdb7),a);
                    for(int j=-4;j<4;j++)
                    {
                        float l=j*.25f,r=(j+1)*.25f;
                        m.Face(Leaf(a,l),Leaf(b,l),Leaf(b,r),Leaf(a,r),tone*(j%2==0?1:.949f));
                    }
                    m.Pole(Leaf(a,0),Leaf(b,0),.005f,.004f,limestone,5);
                    if(i%4==1)foreach(int s in signs)
                        m.Pole(Leaf(a,0),Leaf(a+.166f,.85f*s),.0032f,.0008f,C(0xffc097),4);
                }
                return m;
            }
        }
    }
}
