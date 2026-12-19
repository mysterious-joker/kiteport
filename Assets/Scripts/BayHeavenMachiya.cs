using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public void PetalfallDoors(Vector3 visitor,float dt)=>sites.Slide(visitor,dt);
    public static Vector3 TeaHouse => V(-435,9,-773)+OutlyingSites.Home(3);

    sealed partial class OutlyingSites
    {
        public static Vector3 Home(int i)=>i<4?V(-74+15*i,0,-61+2*Cos(i)):V(31+(i-4)*14,0,-65+3*Sin(i-4));
        public void Slide(Vector3 visitor,float dt)=>petalfall.Slide(visitor,dt);

        sealed partial class Petalfall
        {
            readonly Transform[,] panels=new Transform[8,2];
            readonly float[] open=new float[8];
            readonly Material screen=new Material(Resources.Load<Shader>("BayHeavenCraft"));
            readonly BayMesh joinery=new(), wares=new();
            static readonly Color rice=C(0xffe5b6), straw=C(0xd9c07f), tea=C(0x455243), walnut=C(0x562819);
            static readonly Vector3 sill=V(0,.24f,-4.41f);

            // A pair of tracked sliding screens. The leaves pocket behind the
            // fixed panels. Keep them open until the capsule clears the sill.
            public void Slide(Vector3 visitor,float dt)
            {
                var at=frame.InverseTransformPoint(visitor);
                for(int i=0;i<8;i++)
                {
                    var v=at-Home(i)-sill;
                    float closeAt=open[i]>0?3.58f:3.09f;
                    bool near=Abs(v.y)<2.85f && Abs(v.x)<2.28f && Abs(v.z)<closeAt;
                    float amount=MoveTowards(open[i],near?1:0,dt*(near?2.86f:1.4f));
                    if(amount==open[i])continue;
                    open[i]=amount;
                    float gap=1.49f*SmoothStep(0,1,amount);
                    for(int j=0;j<2;j++)
                        panels[i,j].localPosition=Home(i)+sill+Vector3.right*((2*j-1)*(.74f+gap));
                }
            }

            void Shoji(BayMesh m,Vector3 basePoint,float width,float height,Color frameTint)
            {
                var mid=basePoint+Vector3.up*height*.5f;
                m.Box(mid,V(width,height,.066f),rice);
                for(int j=0;j<=4;j++)
                    m.Box(mid+V(width*(j*.25f-.5f),0,0),V(j%4==0?.065f:.029f,height,.133f),frameTint);
                for(int i=0;i<=7;i++)
                    m.Box(basePoint+V(0,height*i/7,0),V(width,.037f,.138f),frameTint);
                m.Box(basePoint+V(0,.21f,0),V(width,.42f,.12f),frameTint);
            }

            void House(Vector3 p,int id)
            {
                var c=cloth[id%cloth.Length];
                float sign=(id%2==0?1:-1);
                var floor=p+V(0,.24f,0);
                // Continuous engawa. The first step and the rush mats all
                // remain below the player controller's single step height.
                joinery.Box(p+V(0,.063f,0),V(11.48f,.401f,11.18f),wood);
                for(int i=0;i<4;i++)
                for(int j=0;j<4;j++)
                {
                    var mat=floor+V((j-1.5f)*2.47f,0,(i-1.5f)*2.04f);
                    var q=Yaw(((i+j)%2)*180);
                    wares.Box(mat,V(2.45f,.048f,2.03f),tea,q);
                    for(int s=-1;s<=1;s+=2)
                        wares.Box(mat+V(0,.034f,s*.507f),V(2.35f,.034f,.972f),straw*(.91f+.045f*((id+j+i)%3)));
                }
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=0;j<5;j++)
                        wares.Box(floor+V(0,0,s*(4.33f+j*.272f)),V(11.45f,.048f,.258f),wood*(.81f+.14f*(j%2)));
                    joinery.Box(floor+V(5.24f*s,2,0),V(.23f,4,8.92f),rice);
                    for(int j=-2;j<=2;j++)
                        joinery.Box(floor+V(5.24f*s,2.07f,2.22f*j),V(.32f,4.18f,.24f),walnut);
                    joinery.Box(floor+V(0,3.87f,4.42f*s),V(11.43f,.59f,.42f),cedar);
                    joinery.Box(floor+V(5.22f*s,2.16f,-5.31f),V(.22f,4.28f,.22f),cedar);
                    for(int j=0;j<2;j++)
                    {
                        Shoji(joinery,floor+V((2.41f+j*1.84f)*s,0,-4.22f),1.84f,3.61f,cedar);
                        Shoji(joinery,floor+V((2.02f+j*1.98f)*s,0,4.41f),1.98f,3.61f,cedar);
                    }
                    var door=new BayMesh();
                    Shoji(door,Vector3.zero,1.47f,3.61f,walnut);
                    door.Box(V(-s*.59f,1.16f,0),V(.076f,.44f,.17f),brass);
                    var leaf=door.Finish("Shoji • sliding leaf",frame,screen);
                    leaf.gameObject.layer=6;
                    var box=leaf.gameObject.AddComponent<BoxCollider>();
                    box.center=V(0,1.8f,0);box.size=V(1.48f,3.6f,.14f);
                    panels[id,(s+1)/2]=leaf;
                    leaf.localPosition=p+sill+V(.74f*s,0,0);
                    for(int j=0;j<3;j++)
                    {
                        var rail=floor+V(s*5,1+j*1.25f,0);
                        wares.Box(rail,V(.29f,.14f,8.81f),cedar);
                    }
                }
                joinery.Box(floor+V(0,1.91f,4.42f),V(2.4f,3.85f,.21f),cedar);
                joinery.Box(floor+V(0,4.04f,0),V(10.76f,.24f,9.8f),wood);
                for(int i=-2;i<=2;i++)
                    wares.Box(floor+V(i*2.33f,3.89f,0),V(.19f,.26f,10.94f),walnut);
                for(int i=-2;i<=2;i++)
                {
                    var basePt=p+V(0,4.41f,-5.66f);
                    wares.Box(basePt+V(i*.88f,-.53f,0),V(.856f,1.11f,.051f),c);
                    wares.Box(basePt+V(i*.88f,-.98f,-.04f),V(.85f,.047f,.033f),rice);
                    wares.Oval(basePt+V(i*.88f,-.55f,-.031f),V(.22f,.24f,.028f),rice,8,4);
                    wares.Oval(basePt+V(i*.88f,-.55f,-.05f),V(.15f,.18f,.033f),c,8,4);
                }
                for(int j=0;j<8;j++)
                for(int s=-1;s<=1;s+=2)
                    wares.Box(p+V(0,4.48f+j*.36f,s*4.43f),V(10.45f-j*1.32f,.36f,.22f),cedar*(.9f+.1f*(j%2)));
                Gable(p+V(0,7.51f,0),6.62f,5.78f,3.05f,id%2==0?slate:ink,true);
                Lantern(p+V(3.43f*sign,0,-6.61f));
                Alcove(floor,c,sign);
                TeaTable(floor+V(sign*1.91f,.047f,-.48f),c);
                Cabinet(floor+V(-sign*3.49f,0,3.58f),id);
                if(id%4<2)Bedding(floor+V(-sign*3.37f,0,-.77f),c);
                else if(id%4==2)Loom(floor+V(-sign*3.44f,0,-.74f),c);
                else Hearth(floor+V(-sign*3.14f,0,-.9f));
                for(int s=-1;s<=1;s+=2)
                {
                    var a=floor+V(s*3.41f,2.79f,-2.92f);
                    wares.Pole(a,a+V(0,1.33f,0),.029f,.029f,cedar,5);
                    wares.Oval(a,V(.39f,.52f,.39f),rice,10,6);
                    for(int j=-1;j<=1;j++)
                        wares.Pole(a+V(0,j*.31f,0),a+V(0,j*.31f+.039f,0),j==0?.41f:.33f,j==0?.41f:.33f,walnut,10);
                }
            }

            void Alcove(Vector3 p,Color c,float sign)
            {
                var wall=p+V(0,2.1f,4.22f);
                wares.Box(wall,V(1.48f,2.67f,.06f),c);
                wares.Box(wall-V(0,0,.04f),V(1.27f,2.22f,.04f),rice);
                wares.Oval(wall+V(.23f*sign,.48f,-.068f),V(.26f,.26f,.023f),lacquer,10,5);
                for(int k=0;k<3;k++)
                for(int j=-16;j<16;j++)
                {
                    Vector3 Peak(int i,bool crest)
                    {
                        float h=.14f+(1.19f-.27f*k)*Exp(-Pow((i+4-6*k)*.158f,2))+.041f*Sin(i*.91f+k);
                        return wall+V(i*.039f,(crest?h:0)-1.071f,-.078f-.008f*k);
                    }
                    wares.Face(Peak(j,false),Peak(j,true),Peak(j+1,true),Peak(j+1,false),
                        k==0?C(0x758391):k==1?slate:ink);
                }
                for(int j=-1;j<=1;j+=2)
                    wares.Pole(wall+V(-.81f,j*1.34f,0),wall+V(.81f,j*1.34f,0),.038f,.038f,walnut,8);
                joinery.Box(p+V(0,.17f,3.95f),V(2.56f,.34f,.74f),walnut);
                var vase=p+V(-.78f*sign,.56f,3.8f);
                wares.Oval(vase,V(.194f,.29f,.194f),jade,8,5);
                for(int j=-2;j<=2;j++)
                {
                    var tip=vase+V(j*.15f,.9f-.08f*Abs(j),.07f*j);
                    wares.Pole(vase,tip,.018f,.009f,pine,4);
                    wares.Oval(tip,V(.088f,.077f,.084f),rose,6,4);
                }
            }

            void TeaTable(Vector3 at,Color c)
            {
                joinery.Box(at+V(0,.46f,0),V(1.86f,.14f,1.23f),walnut);
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=-1;j<=1;j+=2)
                        joinery.Box(at+V(s*.76f,.22f,j*.46f),V(.11f,.4f,.11f),wood);
                    wares.Box(at+V(0,.092f,s*1.19f),V(.94f,.164f,.84f),c);
                    var cup=at+V(.06f,.54f,s*.387f);
                    wares.Pole(cup,cup+V(0,.139f,0),.11f,.156f,rice,9);
                    wares.Pole(cup+V(0,.137f,0),cup+V(0,.142f,0),.128f,.128f,tea,9);
                }
                var pot=at+V(.41f,.69f,0);
                wares.Oval(pot,V(.224f,.19f,.23f),slate);
                wares.Pole(pot,pot+V(-.38f,.123f,0),.094f,.046f,slate);
                wares.Oval(pot+V(0,.212f,0),Vector3.one*.063f,brass);
            }
            void Cabinet(Vector3 at,int id)
            {
                joinery.Box(at+V(0,.84f,0),V(2.56f,1.68f,.85f),walnut);
                for(int i=-1;i<=1;i++)
                {
                    for(int j=0;j<3;j++)
                    {
                        var p=at+V(i*.81f,.34f+j*.52f,-.423f);
                        wares.Box(p,V(.773f,.46f,.065f),wood);
                        wares.Box(p+V(0,0,-.08f),V(.26f,.066f,.088f),brass);
                    }
                    var jar=at+V(i*.68f,1.95f,0);
                    var glaze=cloth[(i+id+1)%6];
                    wares.Oval(jar,V(.244f,.299f,.237f),glaze,14,9);
                    wares.Pole(jar+V(0,.18f,0),jar+V(0,.385f+.1f*i,0),.15f,.072f,glaze,12);
                    wares.Pole(jar+V(0,.375f+.1f*i,0),jar+V(0,.413f+.1f*i,0),.098f,.095f,brass,12);
                    wares.Pole(jar,jar+V(0,.029f,0),.248f,.248f,rice,14);
                }
            }
            void Bedding(Vector3 p,Color c)
            {
                joinery.Box(p+V(0,.17f,0),V(1.76f,.23f,2.91f),rice);
                wares.Box(p+V(0,.32f,-.28f),V(1.8f,.19f,2.31f),c);
                wares.Oval(p+V(0,.43f,1.09f),V(.49f,.18f,.29f),rice);
            }
            void Loom(Vector3 p,Color c)
            {
                for(int s=-1;s<=1;s+=2)
                    joinery.Box(p+V(s*.91f,1.09f,0),V(.183f,2.18f,.28f),cedar);
                joinery.Box(p+V(0,2,0),V(2.27f,.2f,.2f),wood);
                wares.Box(p+V(0,1.41f,0),V(1.63f,1.14f,.076f),c);
                for(int j=-8;j<=8;j++)wares.Box(p+V(j*.094f,1.09f,0),V(.019f,1.7f,.09f),rice);
            }
            void Hearth(Vector3 p)
            {
                joinery.Box(p+V(0,.15f,0),V(1.84f,.25f,1.65f),stone);
                for(int i=0;i<8;i++)wares.Oval(p+Ring(i*.7854f)*.37f+V(0,.29f,0),V(.21f,.1f,.19f),i%2==0?amber:lacquer,6,3);
                wares.Pole(p+V(0,1,0),p+V(0,4,0),.056f,.056f,walnut);
                joinery.Oval(p+V(0,.84f,0),V(.48f,.39f,.48f),slate);
                wares.Pole(p+V(0,1.17f,0),p+V(0,1.26f,0),.36f,.29f,ink);
            }
            void TeaLane()
            {
                // Walking planes at the path height keep toes above the flagstones.
                joinery.Box(V(-43,.027f,-71.86f),V(76,.101f,3.66f),granite);
                joinery.Box(V(0,.019f,-39),V(5.816f,.097f,86),granite);
                for(int side=-1;side<=1;side+=2)
                {
                    var bed=CatGarden-frame.position+V(side*2.34f,0,0);
                    ground.Box(bed+V(0,.13f,0),V(1.81f,.26f,3.24f),cedar);
                    ornaments.Box(bed+V(0,.26f,0),V(1.71f,.05f,3.12f),ink);
                    for(int i=0;i<26;i++)
                    {
                        var p=bed+V(Drift(-.76f,.76f),.28f,Drift(-1.43f,1.43f));
                        var tip=p+V(Drift(-.1f,.1f),Drift(.23f,.54f),0);
                        trees.Pole(p,tip,.014f,.009f,pine,5);
                        for(int j=0;j<4;j++)
                        {
                            var leaf=Ring(i+j*PI*.5f);
                            trees.Pole(p+V(0,.07f,0),p+leaf*.13f+V(0,.29f,0),.062f,.007f,j%2==0?pine:C(0x6e994b),6);
                            trees.Oval(tip+leaf*.028f,Vector3.one*.029f,i%2==0?plaster:rose,5,3);
                        }
                    }
                }
                // A path off the bell avenue leads first to the kettle.
                for(int i=-40;i<=40;i++)
                {
                    if(Abs(i)<3)continue;
                    float z=i<0?-71.86f:-76.4f;
                    ornaments.Box(V(i*2,.038f,z),V(1.92f,.083f,3.66f),i%3==0?granite:stone);
                }
                for(int i=0;i<8;i++)
                {
                    var p=Home(i);
                    for(float z=p.z-6.5f;z>(i<4?-71.86f:-76.4f);z-=.93f)
                        joinery.Box(V(p.x,.067f,z),V(1.77f,.098f,.84f),stone);
                    var a=p+V(-3,0,7.32f);
                    for(int j=0;j<6;j++)
                    {
                        ground.Oval(a+V(j*1.05f,0,0),V(.81f,.54f,.81f),pine,6,4,.19f);
                        trees.Oval(a+V(j*1.05f,.44f,0),V(.54f,.26f,.44f),i%2==0?rose:plaster,6,4,.19f);
                    }
                }
                RobedFigure(ground,ornaments,V(-54,0,-8),ink,amber,false);
                RobedFigure(ground,ornaments,V(-44,0,-41),cedar,brass,false);
                joinery.Finish("Petalfall • cedar frames and furnishings",frame,screen,true).gameObject.layer=6;
                wares.Finish("Petalfall • hearths, woven mats and screens",frame,screen,false,false).gameObject.layer=6;
            }
        }
    }
}
