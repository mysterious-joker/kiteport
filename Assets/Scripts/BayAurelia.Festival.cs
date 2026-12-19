using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        Transform flotilla, lanternGlints;
        readonly Transform[] fireworks=new Transform[3];
        readonly Material[] embers=new Material[3];
        Material luminous;
        static readonly int Strength=Shader.PropertyToID("_Strength");

        void NightMarket()
        {
            // The way out west passes three guilds. The stalls and stock
            // remain in place as daylight gives way to lamplight.
            var lit=Resources.Load<Shader>("Lucent");
            luminous=new Material(lit);
            var lights=new BayMesh();
            for(int i=0;i<3;i++)
            {
                float x=-23-8.17f*i;
                var frame=Frame("The lantern lane",V(x,4,-324),0);
                var b=new BayMesh();var ware=new BayMesh();
                Color dye=i==0?cabernet:i==1?jade:azur;
                Table(frame,b,V(0,0,-.55f),4.61f,1.21f,.94f);
                foreach(int s in signs)
                {
                    var end=V(s*2.31f,0,-.55f);
                    b.Pole(end,end+Up(3.15f),.123f,.081f,oak,8);
                    Block(frame,end+Up(1.5f),V(.18f,3,.18f));
                    b.Pole(end+Up(3.05f),V(s*2.31f,3.89f,.51f),.077f,.08f,cider);
                    Lantern(ware,end+V(0,2.07f,-.23f));
                    lights.Oval(frame.TransformPoint(end+V(0,2.07f,-.23f)),V(.199f,.31f,.199f),C(0xff9638),8,4);
                    b.Box(V(s*2.19f,.52f,-1.13f),V(.18f,.83f,.12f),brass);
                }
                b.Box(V(0,.56f,-1.08f),V(4.27f,.81f,.14f),dye);
                b.Box(V(0,.23f,-1.16f),V(4.42f,.08f,.06f),bone);
                for(int k=-6;k<=6;k++)
                {
                    Color stripe=(k%2==0)?dye:bone;
                    float u=.429f*k;
                    var p=V(u,3.34f,-.42f);
                    b.Box(p,V(.43f,.128f,2.36f),stripe,Quaternion.Euler(-24,0,0));
                    b.Box(V(u,3.34f,1.68f),V(.43f,.128f,2.36f),stripe,Quaternion.Euler(24,0,0));
                    b.Oval(V(u,2.87f,-1.5f),V(.22f,.25f,.106f),stripe,8,4);
                    ware.Box(V(u*.68f,.55f,-1.178f),V(.132f,.132f,.049f),brass,Quaternion.Euler(0,0,45));
                }
                b.Box(V(0,2.76f,-1.62f),V(3.56f,.76f,.16f),brass);
                b.Box(V(0,2.76f,-1.72f),V(3.44f,.639f,.11f),ink);
                Words.Sign(frame,V(0,2.76f,-1.79f),0,.376f,
                    i==0?"Honey Pears":i==1?"Wild Dyes":"Glass Stars",
                    i==0?"蜜梨铺":i==1?"草木染坊":"琉璃星铺");
                for(int k=-2;k<=2;k++)
                {
                    var p=V(k*.81f,.98f,-.56f);
                    Color c=k%2==0?C(0x50d9c9):k==1?C(0xe23968):k<0?C(0xad79c0):glow;
                    if(i==0)
                    {
                        ware.Pole(p,p+Up(.244f),.27f,.39f,cider,9);
                        ware.Pole(p+Up(.211f),p+Up(.248f),.41f,.41f,sand,9);
                        for(int j=0;j<6;j++)
                        {
                            var fruit=p+Up(j==5?.49f:.304f)+Ring(1.257f*j)*(j==5?0:.24f);
                            ware.Oval(fruit,V(.142f,.172f,.149f),j%2==0?brass:C(0xbcc631),7,4);
                            ware.Pole(fruit+Up(.154f),fruit+V(.067f,.228f,.047f),.034f,.01f,fern,4);
                        }
                    }
                    else if(i==1)
                    {
                        ware.Pole(p,p+Up(.3f),.174f,.241f,c,10);
                        ware.Pole(p+Up(.3f),p+Up(.491f),.241f,.113f,c,10);
                        ware.Pole(p+Up(.482f),p+Up(.581f),.092f,.092f,brass,10);
                        ware.Box(V(p.x,2.13f,.71f),V(.63f,2.2f,.12f),c);
                        for(int j=0;j<4;j++)
                            ware.Box(V(p.x,1.36f+j*.41f,.61f),V(.246f,.246f,.024f),bone,Quaternion.Euler(0,0,45));
                    }
                    else
                    {
                        var glass=p+Up(.76f+.32f*Cos(k*1.71f));
                        ware.Pole(glass,p+Up(2.39f),.022f,.017f,brass,5);
                        for(int j=0;j<6;j++)
                        {
                            var d=DialPoint(j*PI/3);
                            ware.Pole(glass,glass+d*.318f,.106f,.01f,c,5,bone);
                        }
                        lights.Oval(frame.TransformPoint(glass),Vector3.one*.114f,c,8,4);
                    }
                }
                b.Finish("Guild awnings",frame,paint);
                ware.Finish("Bowls, dyes and hanging glass",frame,warm,false,false);
            }
            var lanterns=new BayMesh();
            for(int j=0;j<45;j++)
            {
                float a=j*.076f+3.13f;
                var p=AureliaLake+V(33.73f*Cos(a),.084f,41.37f*Sin(a));
                // The jetty, the lake chart and the flight line remain unobstructed.
                if(Abs(p.z+330)<6.07f)continue;
                lanterns.Pole(p-Up(.111f),p+Up(.056f),.211f,.43f,oak,7);
                lanterns.Pole(p+Up(.042f),p+Up(.69f),.192f,.22f,j%3==1?cabernet:brass,6);
                lanterns.Pole(p+Up(.67f),p+Up(.83f),.281f,.062f,ink,6);
                var litColor=j%3==1?C(0xff4641):C(0xffbc34);
                lights.Pole(p+Up(.112f),p+Up(.617f),.226f,.253f,litColor,6);
                // Short broken reflections keep the moonlit channel readable.
                for(int i=0;i<7;i++)
                {
                    var v=p+V(.36f+.186f*i,-.067f,J(-.16f,.16f));
                    lights.Oval(v,V(.123f,.006f,J(.076f,.23f)),litColor*(.51f-.052f*i),6,3);
                }
            }
            flotilla=lanterns.Finish("The lantern boats",town,paint,false,false);
            lanternGlints=lights.Finish("Floating points of light",town,luminous,false,false);
            for(int k=0;k<3;k++)
            {
                var sparks=new BayMesh();
                var color=k==0?C(0xff9c29):k==1?C(0x79ffdb):C(0xff4373);
                for(int i=0;i<67;i++)
                {
                    float y=(i-33)/34f;
                    var axis=Ring(2.39996f*i)*Sqrt(1-y*y)+Up(y);
                    float length=J(11,18)*(i%7==1?.44f:1);
                    Vector3 Spark(float t)=>axis*(length*t)-Up(3.74f*t*t*t);
                    for(int j=0;j<4;j++)
                    {
                        float t=.59f+j*.111f;
                        sparks.Pole(Spark(t),Spark(t+.11f),.014f+j*.017f,.031f+j*.017f,color*(.18f+j*.21f),4);
                    }
                    sparks.Oval(Spark(1.035f),Vector3.one*.193f,i%7==1?bone:color,5,3);
                }
                embers[k]=new Material(lit);
                fireworks[k]=sparks.Finish("Evening chrysanthemum",town,embers[k],false,false);
            }
        }

        void Festival(float hour,float time,float daylight)
        {
            bool lit=daylight<.53f;
            if(lanternGlints.gameObject.activeSelf!=lit)lanternGlints.gameObject.SetActive(lit);
            if(lit)luminous.SetFloat(Strength,.39f*Clamp01(1-2*daylight));
            flotilla.localPosition=Up(.026f*Sin(time*2.32f));
            // Twenty minutes in the game world. Dawn and the last night stay quiet.
            float second=(hour-20)*68;
            for(int i=0;i<fireworks.Length;i++)
            {
                float elapsed=second-i*1.84f;
                float f=Repeat(elapsed,6.24f)/2.36f;
                bool active=elapsed>0 && second<22.7f && f<1;
                var t=fireworks[i];
                if(t.gameObject.activeSelf!=active)t.gameObject.SetActive(active);
                if(!active)continue;
                float offset=Floor(elapsed/6.24f)*1.54f+i;
                t.position=AureliaLake+V(-5,43+11*Cos(offset*2)-16*f*f,24*Sin(offset*2.18f));
                t.localScale=Vector3.one*(.041f+1-Exp(-3.47f*f));
                embers[i].SetFloat(Strength,(1-Line(f,.18f,.97f))*.72f);
            }
        }
    }
}
