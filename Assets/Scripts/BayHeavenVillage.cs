using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Source of truth for the gate carvings, Sayo's notes and her answers.
    public static int GateStars(int gate)=>gate switch {0=>3,1=>1,2=>2,_=>0};

    sealed partial class OutlyingSites
    {
        Petalfall petalfall;

        // The shrine and the bell path use unpainted cedar, bark and braided
        // straw. Temple roofs and the fortified keep across the pond use slate.
        sealed class Petalfall
        {
            readonly Transform frame;
            readonly Material paint;
            readonly Color cedar=C(0x6f3823), plaster=C(0xffedcc), slate=C(0x354451),
                lacquer=C(0xc53518), granite=C(0x808478), pine=C(0x235b46);
            readonly BayMesh trees=new(), ground=new(), petals=new(), roofs=new(), ornaments=new(),
                water=new(), spray=new(), air=new();
            readonly System.Random seed=new(4874);
            float Drift(float a,float b)=>Lerp(a,b,(float)seed.NextDouble());
            public readonly Transform chime;
            readonly Transform[] carp=new Transform[7];
            readonly Transform[] spirits=new Transform[6];

            public Petalfall(Transform parent,Material paint,Vector3 origin)
            {
                this.paint=paint;
                frame=new GameObject("Petalfall • valley of three stars").transform;
                frame.SetParent(parent,false);
                frame.localPosition=origin;
                // The carved stars are the local bellmakers' notation.
                for(int i=0;i<3;i++)Torii(-60+18*i,GateStars(i));
                for(int j=0;j<47;j++)
                for(int s=-1;s<=1;s+=2)
                {
                    var p=V(1.47f*s,.037f,-82+2*j);
                    ornaments.Box(p,V(2.89f,.074f,1.97f),Color.Lerp(granite,C(0xd3c7b2),Drift(.13f,.85f)));
                    if(j%4==0)Lantern(p+V(s*2.43f,0,0));
                }
                Shrine();
                chime=Bell();
                Castle();
                Temple();
                Pond();
                for(int i=0;i<4;i++)
                {
                    House(V(-74+15*i,0,-61+2*Cos(i)),i);
                    House(V(31+i*14,0,-65+3*Sin(i)),i+4);
                }
                Grove();
                ground.Finish("Stone lanterns and village walls",frame,paint,true);
                roofs.Finish("Cedar, tile and bark",frame,paint,true);
                trees.Finish("Sakura and dwarf pines",frame,paint);
                ornaments.Finish("Petalfall • details",frame,paint,false,false);
                air.Finish("Low mist",frame,VeilMaterial(0),false,false);
                spray.Finish("Sacred cascade",frame,VeilMaterial(1),false,false);
                petals.Finish("Drifting cherry petals",frame,VeilMaterial(2),false,false);
                water.Finish("Reflecting pools",frame,VeilMaterial(3),false,false);
                Foxfire();
            }

            void Torii(float z,int stars)
            {
                var q=V(0,0,z);
                for(int s=-1;s<=1;s+=2)
                {
                    var p=q+V(5.87f*s,0,0);
                    ground.Pole(p,p+V(-.45f*s,8.56f,0),.56f,.44f,lacquer,12);
                    ground.Pole(p,p+Vector3.up*1.28f,.64f,.55f,ink,10);
                    ground.Pole(p,p+Vector3.up*.44f,.91f,.84f,granite,8);
                    roofs.Pole(p+V(-s*.4f,7.86f,0),p+V(-s*.4f,8.57f,0),.79f,.79f,ink,10);
                }
                roofs.Box(q+V(0,6.25f,0),V(14.72f,.53f,.62f),lacquer);
                for(int i=-8;i<8;i++)
                {
                    Vector3 Tip(float j)=>q+V(j*1.17f,8.34f+.95f*Pow(j/8f,4),0);
                    var mid=(Tip(i)+Tip(i+1))*.5f;
                    var rot=Quaternion.FromToRotation(Vector3.right,Tip(i+1)-Tip(i));
                    roofs.Box(mid,V(1.33f,.62f,1.34f),lacquer,rot);
                    roofs.Box(mid+Vector3.up*.49f,V(1.37f,.49f,1.66f),ink,rot);
                }
                // Five pointed gold silhouettes against a dark blue votive.
                roofs.Box(q+V(0,7.24f,-.41f),V(6.17f,2.11f,.44f),brass);
                roofs.Box(q+V(0,7.24f,-.68f),V(5.91f,1.91f,.14f),C(0x162d39));
                for(int j=0;j<stars;j++)
                {
                    var centre=q+V((j-(stars-1)*.5f)*1.89f,7.24f,-.77f);
                    Vector3 Spike(int k)
                    {
                        float a=PI*.2f*k;
                        return centre+V(Sin(a),Cos(a),0)*(k%2==0?.87f:.39f);
                    }
                    for(int k=0;k<10;k+=2)
                        ornaments.Face(centre,Spike(k-1),Spike(k),Spike(k+1),C(0xffda57));
                }
            }

            void Lantern(Vector3 p)
            {
                ground.Box(p+V(0,.18f,0),V(.99f,.36f,.99f),granite);
                ground.Pole(p+V(0,.34f,0),p+V(0,1.42f,0),.27f,.18f,stone,7);
                ground.Box(p+V(0,1.34f,0),V(.91f,.21f,.91f),granite);
                ornaments.Box(p+V(0,1.73f,0),V(.67f,.68f,.67f),butter);
                for(int k=0;k<4;k++)
                {
                    var a=p+Ring(PI/4+k*PI/2)*.47f;
                    ornaments.Box(a+V(0,1.74f,0),V(.13f,.73f,.13f),granite);
                }
                ground.Pole(p+V(0,2.07f,0),p+V(0,2.56f,0),.87f,.14f,slate,6);
                ornaments.Oval(p+V(0,2.62f,0),Vector3.one*.19f,granite,7,4);
            }

            void Gable(Vector3 end,float w,float d,float rise,Color bark,bool tile)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    var run=V(w*s,-rise,0);
                    float length=run.magnitude;
                    var q=Quaternion.FromToRotation(Vector3.right,run*s);
                    roofs.Box(end+run*.5f,V(length,tile?.53f:.84f,2*d),bark,q);
                    ornaments.Box(end+run*.5f+V(0,-.2f,-d-.09f),V(length,tile?.49f:.64f,.27f),tile?ink:cedar,q);
                    if(tile)
                    {
                        for(float z= -d;z<d;z+=.59f)
                        {
                            var start=end+V(0,.31f,z);
                            ornaments.Pole(start,start+run,.114f,.141f,slate,5);
                        }
                    }
                }
                roofs.Pole(end+V(0,.33f,-d-.5f),end+V(0,.33f,d+.5f),.46f,.46f,tile?ink:cedar,8);
            }

            void Shrine()
            {
                var p=V(0,0,13);
                ground.Box(p+V(0,1,0),V(18,2,12),slate);
                ground.Box(p+V(0,5,2),V(14,6,7),cedar);
                for(int i=0;i<9;i++)
                    ground.Box(p+V(0,.11f*(i+1),i*.45f-9.8f),V(9,.22f*(i+1),.45f),wood);
                for(int i=-2;i<=2;i++)
                {
                    var post=p+V(3.8f*i,2,-5);
                    if(i!=0) ground.Pole(post,post+V(0,6,0),.39f,.36f,bark,8);
                    ornaments.Box(p+V(i*2.56f,4.8f,-1.61f),V(2.28f,4.7f,.21f),i==0?ink:plaster);
                    for(int j=-2;j<=2;j++)
                        ornaments.Box(p+V(i*2.56f+.46f*j,4.8f,-1.74f),V(.075f,4.92f,.1f),cedar);
                }
                roofs.Box(p+V(0,8,0),V(18.24f,.68f,11.34f),bark);
                Gable(p+V(0,14,0),10.28f,7.7f,5.68f,C(0x846443),false);
                // Shifting roof finials and ridge billets mark this sanctuary.
                for(int k=-3;k<=3;k++)
                    ornaments.Pole(p+V(-1.72f,14.95f,1.59f*k),p+V(1.72f,14.95f,1.59f*k),.32f,.32f,cedar,8);
                for(int s=-1;s<=1;s+=2)
                for(int k=-1;k<=1;k+=2)
                {
                    var start=p+V(-3.89f*k,12,7.3f*s);
                    ornaments.Pole(start,start+V(7.2f*k,4.62f,0),.32f,.24f,cedar,6);
                }
                for(int i=-14;i<14;i++)
                {
                    Vector3 At(float x)=>V(.54f*x,5.62f+x*x*.0061f,7.4f);
                    ornaments.Pole(At(i),At(i+1),.19f,.19f,brass,6);
                    if(i%4!=0)continue;
                    for(int k=0;k<4;k++)
                        ornaments.Box(At(i)+V(k%2*.12f,-.26f-.23f*k,-.07f),V(.34f,.32f,.043f),plaster);
                }
            }

            Transform Bell()
            {
                ground.Pole(V(0,0,0),V(0,.29f,0),2.25f,2.25f,granite,12);
                for(int s=-1;s<=1;s+=2)
                    ground.Box(V(2.1f*s,2.26f,0),V(.47f,4.52f,.47f),bark);
                roofs.Box(V(0,4.42f,0),V(5,.51f,1.92f),wood);
                Gable(V(0,5.92f,0),3.13f,1.62f,1.21f,slate,true);
                var shape=new BayMesh();
                shape.Pole(V(0,-2.13f,0),V(0,-1.78f,0),1.11f,.84f,C(0x69502c),14);
                shape.Pole(V(0,-1.79f,0),V(0,-.43f,0),.84f,.6f,C(0x9d713a),14);
                shape.Pole(V(0,-.43f,0),V(0,0,0),.61f,.21f,brass,10);
                shape.Pole(V(0,-3,0),V(0,-1.9f,0),.078f,.055f,brass);
                shape.Oval(V(0,-2.76f,0),Vector3.one*.21f,cedar,8,4);
                var t=shape.Finish("Bell of the three tides",frame,paint,true);
                t.localPosition=V(0,4.22f,0);
                return t;
            }

            // A sloping stone foundation and white fireproof walls distinguish
            // the castle from the timber village. Its roofs lie in dark bands.
            void Castle()
            {
                var p=V(51,0,37);
                for(int i=0;i<12;i++)
                {
                    float w=48-i*.82f;
                    ground.Box(p+V(0,.5f+i,0),V(w,1,w*.8f),Color.Lerp(granite,slate,i*.051f));
                    for(int j=-7;j<=7;j++)
                        ornaments.Box(p+V(j*w/16+i%2*.68f,i+.5f,-w*.4f),V(.11f,.92f,.072f),slate);
                }
                for(int level=0;level<4;level++)
                {
                    float w=16-2.85f*level;
                    var a=p+V(0,12+9*level,0);
                    ground.Box(a+V(0,4.5f,0),V(2*w,9,1.64f*w),plaster);
                    for(int i=0;i<4;i++)
                    {
                        var q=Yaw(i*90);
                        float width=i%2==0?w:.82f*w;
                        float d=i%2==0?.82f*w:w;
                        ornaments.Box(a+q*V(0,.23f,d+.1f),V(2*width,1.05f,.33f),ink,q);
                        for(int j=-2;j<=2;j++)
                        {
                            var win=a+q*V(j*width*.39f,3.63f,d+.05f);
                            ornaments.Box(win,V(width*.23f,2.36f,.29f),ink,q);
                            foreach(float shift in new[]{-.054f,.054f})
                                ornaments.Box(win+q*V(shift*width,0,.21f),V(.13f,2.39f,.13f),plaster,q);
                        }
                    }
                    Gable(a+V(0,12,0),w+3.31f,w*.82f+3,5.6f,slate,true);
                    if(level<3)Gable(a+V(0,10.6f,-w*.82f-1.22f),w*.38f,3.81f,4.73f,slate,true);
                }
            }

            void Temple()
            {
                var centre=V(-57,0,10);
                ground.Box(centre+V(0,.64f,0),V(26,1.28f,26),granite);
                for(int level=0;level<3;level++)
                {
                    float w=10-level*1.45f;
                    var at=centre+V(0,1.28f+level*7,0);
                    ground.Box(at+V(0,3.5f,0),V(1.4f*w,7,1.4f*w),cedar);
                    for(int i=0;i<4;i++)
                    {
                        var q=Yaw(90*i);
                        for(int j=-2;j<=2;j++)
                        {
                            var p=at+q*V(w*.26f*j,2.55f,w*.71f);
                            ornaments.Box(p,V(w*.19f,3.22f,.22f),plaster,q);
                            ornaments.Box(p,V(.14f,3.64f,.33f),bark,q);
                        }
                        var left=at+q*V(-w*1.28f,5.63f,w*1.28f);
                        var right=at+q*V(w*1.28f,5.63f,w*1.28f);
                        var peak=at+V(0,10,0);
                        RoofTriangle(roofs,left,right,peak,slate);
                        ornaments.Pole(left,right,.25f,.25f,ink,7);
                        ornaments.Pole(left,peak,.31f,.31f,slate,7);
                    }
                }
                ground.Pole(centre+V(0,25,0),centre+V(0,36,0),.41f,.22f,brass,8);
                for(int j=0;j<9;j++)
                {
                    var p=centre+V(0,26+j,0);
                    ornaments.Pole(p,p+V(0,.29f,0),1.7f-.14f*j,1.7f-.14f*j,brass,9);
                }
                // Raked gravel ripples around the three moss islands.
                var raked=V(-50,0,-25);
                ornaments.Box(raked+V(0,.035f,0),V(46,.07f,34),plaster);
                for(int i=-1;i<=1;i++)
                {
                    var p=raked+V(14*i,.09f,6*Cos(3*i));
                    ground.Oval(p,V(3.44f,2.4f+i*.74f,2),slate,8,5,.24f);
                    ornaments.Oval(p,V(3.86f,.82f,2.8f),pine,8,5,.2f);
                    for(int r=0;r<7;r++)
                    for(int k=0;k<20;k++)
                        ornaments.Pole(p+Ring(k*.314159f)*(4+r*.57f),p+Ring((k+1)*.314159f)*(4+r*.57f),.039f,.039f,stone,4);
                }
            }

            void House(Vector3 centre,int i)
            {
                ground.Box(centre+V(0,2.36f,0),V(11,4.72f,9),cedar);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=-3;j<=3;j++)
                    {
                        var p=centre+V(j*1.41f,1.95f,4.58f*s);
                        ornaments.Box(p,V(1.31f,3.42f,.2f),j==0?bark:plaster);
                        ornaments.Box(p,V(.06f,3.46f,.23f),cedar);
                        ornaments.Box(p,V(1.42f,.091f,.23f),cedar);
                    }
                    for(int j=-1;j<=1;j++)
                        ornaments.Box(centre+V(j*.92f,3.54f,5.21f*s),V(.89f,.95f,.08f),cloth[i%cloth.Length]);
                }
                Gable(centre+V(0,7.51f,0),6.62f,5.78f,3.05f,i%2==0?slate:ink,true);
            }

            readonly Vector3 pond=V(32,0,-25);
            void Pond()
            {
                ornaments.Pole(pond,pond+V(0,.048f,0),21,21,C(0x124f52),42);
                for(int j=0;j<44;j++)
                {
                    var a=pond+Ring(j*PI/22)*21;
                    var c=pond+Ring((j+.5f)*PI/22)*21;
                    var d=pond+Ring((j+1)*PI/22)*21;
                    var mid=pond+V(0,.27f,0);
                    VeilQuad(water,mid,a+V(0,.27f,0),c+V(0,.27f,0),d+V(0,.27f,0),C(0x3f928b),.64f);
                    if(Abs(a.x-32)<3.5f)continue;
                    ground.Oval(a,V(2,Drift(.59f,1.68f),1.45f),C(0x666d60),7,4,.21f);
                }
                var koi=new BayMesh();
                koi.Oval(Vector3.zero,V(.23f,.117f,.68f),plaster,7,4);
                koi.Oval(V(0,.072f,.33f),V(.19f,.07f,.19f),lacquer,7,4);
                koi.Pole(V(0,0,-.44f),V(0,0,-.89f),.08f,.19f,amber,5);
                carp[0]=koi.Finish("Garden koi",frame,paint,false,false);
                for(int i=1;i<carp.Length;i++)carp[i]=Object.Instantiate(carp[0],frame);
                for(int j=-18;j<18;j++)
                {
                    Vector3 Arch(float i)=>pond+V(0,.098f+2.87f*Cos(PI*i/36),i*1.26f);
                    var d=Arch(j+1)-Arch(j);
                    var q=Quaternion.LookRotation(d);
                    var p=Arch(j)+d*.5f;
                    ground.Box(p-q*V(0,.19f,0),V(4.8f,.38f,d.magnitude),wood,q);
                    for(int s=-1;s<=1;s+=2)
                    {
                        ground.Box(p+V(s*2.26f,.97f,0),V(.24f,.24f,d.magnitude),lacquer,q);
                        if(j%3==0)ground.Box(Arch(j)+V(s*2.26f,.56f,0),V(.25f,1.45f,.24f),lacquer);
                    }
                }
            }

            void Grove()
            {
                for(int i=0;i<40;i++)
                {
                    var p=V(Drift(-86,86),0,Drift(62,95));
                    float h=Drift(16,53);
                    ground.Oval(p,V(18,h,13),pine,8,5,.21f);
                    if(i%2==0)Wisp(air,p+V(0,12,0),Vector3.right*32,Vector3.up*13,pearlTint,.47f);
                }
                for(int i=-3;i<=3;i++)
                {
                    var p=V(-14+i*2.4f,0,51);
                    float h=26+2*Sin(i*2.4f);
                    ground.Pole(p,p+V(0,h,5),4.7f,3.6f,granite,7);
                    var f=p+V(0,h,0);
                    var b=p+V(0,.11f,-5);
                    VeilQuad(spray,f-Vector3.right*2,f+Vector3.right*2,b+Vector3.right*2,b-Vector3.right*2,pearlTint,.86f,0);
                    Wisp(air,b,Vector3.right*8,Vector3.up*3,pearlTint,.82f);
                }
                Wisp(water,V(-14,.21f,40),Vector3.right*13,Vector3.forward*8,jade,.78f);
                for(int i=0;i<141;i++)
                {
                    var q=V(Drift(-94,-72),0,Drift(-48,59));
                    var tip=q+V(Drift(-2,2),Drift(9,22),Drift(-1,1));
                    ground.Pole(q,tip,.16f,.095f,pine,5);
                    for(int j=1;j<9;j++)
                    {
                        var leaf=Vector3.Lerp(tip,q,j*.091f);
                        ornaments.Pole(leaf,leaf+V(0,.12f,0),.19f,.19f,jade,5);
                        if(j>5)continue;
                        var dir=Ring(i*2.4f+j*2.5f);
                        var v=Vector3.Cross(dir,Vector3.up);
                        trees.Face(leaf,leaf+dir+v*.22f,leaf+dir*2.18f+V(0,.18f,0),leaf+dir-v*.22f,mint);
                    }
                }
                for(int i=0;i<26;i++)
                {
                    var p=V((i%2==0?-1:1)*Drift(7.9f,11.4f),0,-77+6*(i/2));
                    Cherry(p,Drift(6,11));
                }
                for(int i=0;i<21;i++)Cherry(V(Drift(-26,23),0,Drift(25,33)),Drift(8,13));
            }
            readonly Color pearlTint=C(0xd7ecfc);

            void Cherry(Vector3 basePt,float h)
            {
                float s=Mathf.Sign(basePt.x);
                var fork=basePt+V(-s*1.41f,h*.45f,0);
                ground.Pole(basePt,fork,.61f,.35f,bark,7);
                for(int i=0;i<7;i++)
                {
                    var end=fork+Ring(i*2.4f)*3.4f+V(0,h*Drift(.34f,.71f),0);
                    ground.Pole(fork,end,.31f,.11f,bark,5);
                    var tint=Color.Lerp(rose,C(0xffe3e5),Drift(.21f,1));
                    trees.Oval(end,V(3.35f,1.84f,3.24f),tint,8,4,.31f,.42f);
                    for(int k=0;k<6;k++)
                    {
                        var q=end+Ring(k*1.0472f)*2.91f;
                        trees.Oval(q,V(1.43f,1.14f,1.27f),tint*Drift(.94f,1.21f),6,3,.21f,.7f);
                        var a=V(Drift(-15,15),9,basePt.z+Drift(-5,5));
                        float phase=Drift(0,1);
                        int n=petals.Point(a,V(0,0,phase),pink,.93f);
                        petals.Point(a+V(.14f,0,.04f),V(0,0,phase),plaster,.93f);
                        petals.Point(a+V(.039f,.072f,.08f),V(0,0,phase),pink,.93f);
                        petals.Tri(n,n+1,n+2);
                    }
                }
            }

            void Foxfire()
            {
                var spirit=new BayMesh();
                spirit.Oval(Vector3.zero,V(.32f,.31f,.56f),plaster,8,4);
                spirit.Oval(V(0,.29f,.46f),V(.37f,.34f,.32f),plaster,8,5);
                spirit.Pole(V(0,0,-.35f),V(0,.41f,-1.1f),.12f,.21f,amber,6,plaster);
                for(int s=-1;s<=1;s+=2)
                {
                    spirit.Pole(V(.18f*s,.39f,.42f),V(.31f*s,.89f,.36f),.184f,.024f,plaster,6,rose);
                    spirit.Oval(V(.16f*s,.32f,.72f),V(.077f,.04f,.043f),lacquer,6,3);
                }
                spirits[0]=spirit.Finish("Lantern fox",frame,paint);
                for(int i=1;i<spirits.Length;i++)spirits[i]=Object.Instantiate(spirits[0],frame);
            }
            public void Tick(float t)
            {
                for(int i=0;i<carp.Length;i++)
                {
                    float a=t*(.15f+i*.01f)+i*2.4f;
                    carp[i].SetLocalPositionAndRotation(pond+Ring(a)*(5+i*1.97f)+V(0,.15f,0),Yaw(a*Rad2Deg+90));
                }
                for(int i=0;i<spirits.Length;i++)
                {
                    float a=t*.46f+i*2.17f;
                    var pos=V((i%2==0?1:-1)*(1.75f+.41f*Sin(a)),.69f+.21f*Cos(a*4),-57+18*i*.54f+5*Cos(a));
                    spirits[i].SetLocalPositionAndRotation(pos,Yaw(90+90*Sin(a)));
                }
            }
        }
    }
}
