using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    AncientCoast empires;
    void Empires()
    {
        empires=new AncientCoast(root,paint);
    }
    void EmpiresTick(float time) => empires.Tick(time);

    // Split the coast into small, separately culled districts. Only the moving
    // ornaments keep transforms. Stairways share a smooth, continuous ramp.
    sealed class AncientCoast
    {
        readonly Transform parent;
        readonly Material paint;
        BayMesh b=new();
        readonly Transform[] cascades=new Transform[10];
        Transform instrument,fire;
        readonly System.Random seed=new(717);
        float Pick(float a,float z)=>Lerp(a,z,(float)seed.NextDouble());
        static readonly Color sandstone=C(0xeab067), limestone=C(0xffde9f), ochre=C(0xb26738),
            cream=C(0xffefd2), umber=C(0x75402b), lapis=C(0x164689), blue=C(0x1589b1),
            dark=C(0x192a45), bronze=C(0x37877c), verdigris=C(0x65b99b), shadow=C(0x235460),
            sun=C(0xffbb35), whitegold=C(0xffe889), red=C(0xc6402f), green=C(0x358247),
            citron=C(0x94c841), marble=C(0xfff9de), grape=C(0x88497b),
            olive=C(0x778e40), stone=C(0xc29a78), sea=C(0x49ddd9);
        static readonly Color[] booth={red,blue,grape,bronze,sun};

        public AncientCoast(Transform parent,Material material)
        {
            this.parent=parent;
            paint=material;
            Desert();
            Gardens();
            Aegean();
        }
        Transform Batch(string label,bool solid=false,bool casts=true)
        {
            var obj=b.Finish(label,parent,paint,solid,casts);
            b=new BayMesh();
            return obj;
        }
        void Box(Vector3 p,float w,float h,float d,Color color,bool solid=false)
        {
            var size=V(w,h,d);
            b.Box(p,size,color);
            if(solid) Block(parent,p,size);
        }
        void Egg(Vector3 p,float x,float y,float z,Color color,int n=9) =>
            b.Oval(p,V(x,y,z),color,n,n/2+1);
        void Pillar(Vector3 p,float h,float r,float end,Color color,int n=10) =>
            b.Pole(p,p+Vector3.up*h,r,end,color,n);
        void Coin(Vector3 p,float radius,float depth,Color c) =>
            b.Pole(p,p+Vector3.back*depth,radius,radius,c,20);
        void Stairs(Vector3 foot,float width,float run,float rise,Color primary,Color edge)
        {
            var dir=V(0,rise,run);
            var q=Quaternion.LookRotation(dir);
            Block(parent,foot+dir*.5f-q*Vector3.up*.25f,V(width,.5f,dir.magnitude),q);
            int count=CeilToInt(rise/.29f);
            for(int i=0;i<count;i++)
            {
                float h=rise*(i+1)/count;
                var p=foot+V(0,h,run*(i+.5f)/count);
                Box(p-Vector3.up*h*.5f,width,h,run/count+.003f,i%2==0?primary:primary*.94f);
                Box(p-V(0,.034f,run/count*.5f),width,.068f,.095f,edge);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var p=foot+dir*.5f+V(s*(width*.5f+.38f),.27f,0);
                b.Box(p,V(.78f,.9f,dir.magnitude),primary,q);
                b.Box(p+Vector3.up*.52f,V(.85f,.14f,dir.magnitude),edge,q);
                Block(parent,p,V(.8f,1,dir.magnitude),q);
            }
        }
        void Palm(Vector3 p,float h)
        {
            var top=p+V(.053f*Sin(p.x),1,.06f*Cos(p.z))*h;
            b.Pole(p,top,h*.046f,h*.028f,umber,7);
            for(int i=0;i<10;i++)
            {
                var d=Ring(i*2.4f);
                float l=h*(i%2==0?.38f:.27f);
                var mid=top+(d*.56f+Vector3.up*.18f)*l;
                var w=Vector3.Cross(Vector3.up,d)*l*.16f;
                var tip=top+d*l-Vector3.up*l*(i%2==0?.28f:.01f);
                Vector3 Leaf(float u)=>Vector3.Lerp(Vector3.Lerp(top,mid,u),Vector3.Lerp(mid,tip,u),u)+Vector3.up*l*.19f*Sin(PI*u);
                for(int j=0;j<7;j++)
                {
                    float u=j/7f;var start=Leaf(u);var end=Leaf(u+1f/7);
                    var side=w*(.21f+Sin(PI*u));
                    Color c=Color.Lerp(green,citron,(j+i%3)*.087f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var edge=end+s*side-Vector3.up*l*.09f;
                        b.Face(start,end,edge+d*.09f*l,edge-d*.025f*l,c);
                    }
                }
            }
            Block(parent,(top+p)*.5f,V(h*.072f,h,h*.072f));
        }

        // Four stone faces, with the opening cut out of the stonework itself.
        // The passage and its interior are accessible directly from the avenue.
        void Pyramid(Vector3 center,float r,bool tomb)
        {
            int courses=tomb?50:24;
            const int opening=5;
            for(int side=0;side<4;side++)
            {
                var turn=Yaw(90*side);
                Vector3 At(float x,float y,float z)=>center+turn*V(x,y,-z);
                for(int row=0;row<courses;row++)
                {
                    float a=r*(1f-row/(float)courses), c=r*(1f-(row+1f)/courses);
                    float low=(r-a)*1.3f, high=(r-c)*1.3f;
                    Color tint=row>=courses-3?sun:row%7==0?limestone:sandstone;
                    bool gate=tomb && side==0 && row<opening;
                    for(int sign=-1;sign<=1;sign+=2)
                    {
                        int n=Max(1,RoundToInt(a/6.2f));
                        int first=gate?6:0;
                        for(int i=0;i<n;i++)
                        {
                            float u=i/(float)n,v=(i+1f)/n;
                            float l=sign*Lerp(first,a,u),m=sign*Lerp(first,a,v);
                            float t=sign*Lerp(first,c,u),k=sign*Lerp(first,c,v);
                            var col=tint*Pick(.922f,1.042f);
                            if(c==0)
                            {
                                var normal=turn*V(0,1,-1.3f).normalized;
                                int v0=b.Point(At(Min(l,m),low,a),normal,col);
                                b.Point(At(0,high,0),normal,col);
                                b.Point(At(Max(l,m),low,a),normal,col);
                                b.Tri(v0,v0+1,v0+2);
                            }
                            else if(sign==1) b.Face(At(l,low,a),At(t,high,c),At(k,high,c),At(m,low,a),col);
                            else b.Face(At(m,low,a),At(k,high,c),At(t,high,c),At(l,low,a),col);
                        }
                    }
                }
            }
            Batch(tomb?"Sun pyramid • open doorway":"Satellite pyramid",true);
        }

        // Winged solar disc inset on pylons and the tomb altar.
        void Wings(Vector3 p,float r)
        {
            Coin(p,r*1.14f,.21f,whitegold);
            Coin(p-Vector3.forward*.22f,r,.22f,red);
            for(int s=-1;s<=1;s+=2)
                for(int j=0;j<9;j++)
                {
                    float t=j/8f;
                    var q=p+V(s*(1.06f+t*2.92f)*r,.22f*r*t,0);
                    b.Box(q,V(.42f*r,(1.36f-t*.77f)*r,.29f),
                        j%3==0?sun:j%2==0?blue:lapis,Quaternion.Euler(0,0,s*(13+22*t)));
                }
        }

        void Desert()
        {
            Pyramid(V(620,7,595),96,true);
            Pyramid(V(803,7,645),54,false);
            Pyramid(V(465,7,670),46,false);
            // South-facing vestibule, tunnel and a tall, enclosed burial chamber.
            const float y=7;
            Box(V(620,y+.033f,553),12.4f,.066f,117,ochre);
            Box(V(620,y+.044f,582),34,.088f,56,ochre);
            Box(V(620,y+13,527),14,1,55.8f,umber,true);
            Box(V(620,y+18,582),36,1,56,dark,true);
            Box(V(620,y+9,610),36,18,1,umber,true);
            Box(V(620,y+15,554),12,5,1,umber,true);
            for(int s=-1;s<=1;s+=2)
            {
                Box(V(620+s*6.53f,y+6.5f,526.5f),1.06f,13,55.5f,sandstone,true);
                Box(V(620+s*17.5f,y+9,582),1,18,56,umber,true);
                Box(V(620+s*11.5f,y+9,554),11,18,1,umber,true);
                for(int j=0;j<10;j++)
                {
                    var p=V(620+s*5.47f,y,501+j*5.65f);
                    Pillar(p,11.8f,.53f,.47f,lapis);
                    Pillar(p+Vector3.up*11.8f,.8f,.46f,.98f,sun);
                    for(int k=1;k<4;k++) Pillar(p+Vector3.up*k*2.8f,.31f,.58f,.58f,whitegold);
                    Box(p+V(-s*.65f,2,0),.73f,.24f,.65f,umber);
                    Egg(p+V(-s*.83f,2.36f,0),.29f,.56f,.29f,whitegold);
                }
                Block(parent,V(620+s*5.55f,13,526.5f),V(1.31f,12,55.5f));
                for(int j=0;j<5;j++)
                {
                    var p=V(620+s*12.3f,y,561+10.8f*j);
                    Pillar(p,16.47f,1.24f,1.04f,limestone,14);
                    Pillar(p+Vector3.up*16.2f,1.41f,1.06f,2.4f,sun,14);
                    Pillar(p+Vector3.up*2.4f,1.52f,1.28f,1.28f,lapis,14);
                    Block(parent,p+Vector3.up*8,V(2.31f,16,2.31f));
                    for(int k=0;k<4;k++)
                    {
                        var mark=p+V(-s*1.3f,5.15f+2.45f*k,0);
                        b.Box(mark,V(.14f,1.18f,1.18f),k%2==0?red:lapis,Quaternion.Euler(45,0,0));
                    }
                }
                Box(V(620+2*s,y+.11f,534),.24f,.035f,108,whitegold);
                Box(V(620+s*4.63f,y+.11f,534),.44f,.035f,108,lapis);
                Box(V(620+s*11,y+8.9f,496),10,17.8f,7,sandstone,true);
                Box(V(620+s*11,y+17.4f,496),11.2f,1.45f,8,lapis);
                for(int i=0;i<9;i++)
                {
                    float xx=620+s*(7.4f+i*.91f);
                    Box(V(xx,y+8.26f,492.44f),.42f,i%2==0?14.8f:11.83f,.22f,i%2==0?ochre:limestone);
                }
            }
            Box(V(620,y+14.73f,495.2f),14,4.94f,6,sandstone,true);
            Wings(V(620,y+14.76f,492.01f),1.75f);
            Wings(V(620,y+10,609.31f),3.6f);
            Box(V(620,y+.32f,591),6,.64f,4,lapis,true);
            Box(V(620,y+1.04f,591),4.2f,.94f,2.65f,sun,true);
            Box(V(620,y+1.57f,591),4.43f,.19f,2.92f,whitegold);
            for(int i=-3;i<=3;i++)
                Box(V(620+i*.48f,y+1,589.63f),.19f,.87f,.11f,lapis);
            Batch("Sun vault • gilded corridor and burial chamber");

            for(int s=-1;s<=1;s+=2)
            {
                Guardian(V(620+s*24,y,477));
                var ob=V(620+s*37,y,461);
                Box(ob+Vector3.up*1.23f,7.8f,2.51f,7.8f,ochre,true);
                Pillar(ob+Vector3.up*2.42f,31,4.17f,2.16f,limestone,4);
                Pillar(ob+Vector3.up*33.42f,5,2.16f,.06f,sun,4);
                Block(parent,ob+Vector3.up*16,V(4.16f,32,4.16f));
                for(int k=0;k<7;k++)
                {
                    var pt=V(620+s*(49+8*k),y,479);
                    Pillar(pt,12.5f,2,1.64f,limestone,12);
                    Pillar(pt+Vector3.up*12,2.8f,1.6f,2.59f,blue,12);
                    Box(pt+Vector3.up*15.42f,8.03f,1.52f,5,sandstone);
                    Block(parent,pt+Vector3.up*6,V(3.38f,12,3.38f));
                    Palm(pt+V(.5f,0,-11.05f),Pick(8,14));
                }
            }
            Batch("The avenue of falcons");
            for(int s=-1;s<=1;s+=2)
                for(int row=0;row<3;row++)
                {
                    for(int i=0;i<6;i++)
                    {
                        var q=V(620+s*(119+16*i),7,477+row*34);
                        TerraceHouse(q,0);
                        if(i%2==0) Palm(q+V(5,0,-9),13);
                    }
                    Batch("Ochre quarter");
                }
        }

        void Guardian(Vector3 p)
        {
            Box(p+Vector3.up*.82f,13,1.64f,20,ochre,true);
            Box(p+V(0,6,3),10,10,10,lapis,true);
            Egg(p+V(0,14,.4f),5.56f,8,4.16f,shadow,14);
            Egg(p+V(0,23,0),4.71f,5,4.12f,bronze,16);
            Egg(p+V(0,22,-3.4f),3.19f,2.98f,2.27f,shadow,14);
            b.Pole(p+V(0,23,-4),p+V(0,21.5f,-7),1.58f,.17f,sun,9);
            Pillar(p+V(0,26,0),1.84f,3.67f,3.06f,lapis,14);
            Coin(p+V(0,30,-.44f),3.32f,.97f,sun);
            for(int k=0;k<4;k++)
                Pillar(p+Vector3.up*(16+k*.65f),.52f,5.33f-.08f*k,5.26f-.08f*k,k%2==1?lapis:sun,16);
            for(int s=-1;s<=1;s+=2)
            {
                Coin(p+V(s*2.11f,23.48f,-3.66f),.79f,.39f,whitegold);
                Coin(p+V(s*2.11f,23.48f,-4.06f),.54f,.17f,dark);
                Egg(p+V(s*2.69f,6,-3.55f),2.33f,5.54f,2.43f,bronze,10);
                Egg(p+V(s*2.69f,2.51f,-5.52f),2.32f,1.1f,3.23f,shadow,10);
                b.Pole(p+V(s*5,16,0),p+V(s*5.16f,10,-1.84f),1.63f,1.4f,bronze);
                b.Pole(p+V(s*5.16f,10,-1.84f),p+V(s*3.13f,11,-4.6f),1.3f,1.09f,bronze);
                Egg(p+V(s*3.13f,11,-4.6f),1.38f,1.17f,1.2f,sun);
                for(int i=0;i<4;i++) Pillar(p+V(s*3.87f,18.4f+i*1.73f,0),.79f,1.73f,1.74f,i%2==0?lapis:sun);
            }
        }

        // A garden terrace every fourteen metres. Paired spillways run down
        // either side of a single climb from the bazaar to the summit court.
        void Gardens()
        {
            for(int k=0;k<5;k++)
            {
                float z=502+14*k, y=5+12*k, rx=69-12*k, rz=575-z;
                var wall=V(30,y+6,575);
                Box(wall,rx*2,12,rz*2,k%2==0?ochre:stone,true);
                Box(wall+Vector3.up*4.36f,rx*2+.52f,.8f,rz*2+.52f,lapis);
                Box(wall+Vector3.up*5.18f,rx*2+.87f,.88f,rz*2+.87f,sandstone);
                Box(wall+Vector3.up*5.78f,rx*2+.96f,.42f,rz*2+.96f,green);
                Stairs(V(30,y,z-14),10,14,12,limestone,sun);
                for(int s=-1;s<=1;s+=2)
                {
                    var spill=V(30+s*9.44f,y,z);
                    Box(spill+V(0,12.07f,6.42f),4.1f,.14f,14.77f,sea);
                    Box(spill+V(0,6,-.44f),4.12f,12,.69f,blue);
                    for(int i=0;i<13;i++)
                    {
                        var stream=spill+V((i-6)*.297f,0,-1.01f+Pick(-.16f,.16f));
                        b.Pole(stream+Vector3.up*12.13f,stream+Vector3.back*.12f,.21f,.24f,i%4==0?marble:sea,6);
                    }
                    for(int i=0;i<8;i++)
                        Egg(spill+V(Pick(-2,2),.35f,Pick(-1.89f,-.77f)),.91f,.56f,.77f,cream,7);
                    for(float x=15;x<rx-1;x+=5.28f)
                    {
                        var pier=V(30+s*x,y,z);
                        Box(pier+V(0,4.89f,-.26f),2.71f,9.78f,.56f,umber);
                        Coin(pier+V(0,8.45f,-.55f),1.36f,.14f,sun);
                        Box(pier+V(0,4.49f,-.59f),.64f,7.29f,.17f,sandstone);
                        Egg(pier+V(0,12,-.29f),3.2f,1.43f,2.51f,Foliage(),8);
                        for(int i=-2;i<=2;i++)
                        {
                            Vector3 a=pier+V(i*1.02f,12,-1.48f);
                            b.Pole(a,a+V(.19f,Pick(-6,-1),-.4f),Pick(.25f,.72f),.052f,Foliage(),6);
                        }
                        if(x>18 && x<rx-2 && ((int)x)%2==0)
                            Palm(pier+V(0,12,5.83f),Pick(7,13));
                    }
                    for(float d=z+5;d<575+rz-2;d+=7.5f)
                    {
                        var top=V(30+s*(rx-1.3f),y+12,d);
                        Box(top+V(s*1.28f,-6,0),.97f,11.8f,1.98f,limestone);
                        Egg(top,3.94f,2.12f,4.4f,Foliage(),7);
                        Pillar(top,Pick(5,11),1.31f,.18f,green,7);
                    }
                }
                Batch("Hanging gardens • terrace "+(k+1));
            }
            for(int j=0;j<10;j++)
            {
                // Five repeats of a foam pattern descend continuously together.
                for(int i=0;i<11;i++)
                {
                    float x=(i-5)*.343f,z=Pick(-.59f,-.43f);
                    float start=Pick(.4f,1.2f),length=Pick(.34f,1.12f);
                    for(int m=0;m<5;m++)
                    {
                        var point=V(x,start+2.4f*m,z);
                        b.Pole(point,point+Vector3.up*length,.071f,.048f,marble,5);
                    }
                }
                cascades[j]=Batch("Garden cascade",false,false);
                cascades[j].localPosition=V(30+(j%2==0?-1:1)*9.44f,5+12*(j/2),501.04f+14*(j/2));
            }
            var crown=V(30,65,578);
            Box(crown+V(0,6,6),19,12,1,blue,true);
            for(int i=-2;i<=2;i++)
            {
                if(i==0) continue;
                var col=crown+V(i*4,0,-8);
                Pillar(col,12,1.3f,1.1f,lapis,12);
                Pillar(col+Vector3.up*10.66f,1.5f,1.1f,2,sun);
                Block(parent,col+Vector3.up*6,V(2.36f,12,2.36f));
            }
            Box(crown+V(0,12.27f,-1),22,1.42f,17,lapis);
            Box(crown+V(0,13.2f,-1),22.48f,.66f,17.57f,sun);
            Pillar(crown+Vector3.up*13.5f,7.81f,9,.16f,blue,4);
            Coin(crown+V(0,22,-.5f),2.63f,.67f,sun);
            Box(crown+Vector3.up*.78f,4,1.56f,3,sun,true);
            Batch("Palace of the morning star");

            for(int s=-1;s<=1;s+=2)
            {
                var p=V(30+s*15,5,439);
                Box(p+Vector3.up*13,16,26,13,lapis,true);
                for(int i=0;i<7;i++)
                {
                    var stripe=p+V(0,.75f+3.8f*i,0);
                    Box(stripe,16.52f,.46f,13.55f,i%2==0?sun:blue);
                    for(int k=-2;k<=2;k++)
                    {
                        var star=stripe+V(k*2.79f,1.83f,-6.64f);
                        b.Box(star,V(1.06f,1.06f,.36f),whitegold,Quaternion.Euler(0,0,45));
                        Coin(star+Vector3.back*.18f,.29f,.07f,blue);
                    }
                }
                for(int i=-2;i<=2;i++)
                {
                    var cap=p+V(i*3.16f,27,0);
                    Box(cap,2.22f,2.16f,13,blue);
                    Box(cap+Vector3.up*1.16f,1.55f,.97f,13.07f,sun);
                }
                for(int i=0;i<5;i++)
                {
                    var at=V(30+s*(15+10*i),5,461);
                    Market(at);
                    Palm(at+V(2,0,9),Pick(9,15));
                }
                for(int i=0;i<2;i++) Palm(p+V(s*(11+i*8),0,-8),14+i*4);
            }
            Box(V(30,24,439),14,6,12,blue,true);
            for(int i=0;i<21;i++)
            {
                float angle=PI*(i+.5f)/21;
                var p=V(30+7.35f*Cos(angle),16+7.35f*Sin(angle),439);
                b.Box(p,V(1.27f,1.08f,12.65f),i%2==0?sun:whitegold,Quaternion.Euler(0,0,angle*Rad2Deg));
            }
            Batch("Blue gate and spice bazaar");
            for(int i=0;i<2;i++)
            {
                var at=V(-72,5,i==0?452:606);
                Box(at-Vector3.up*.31f,34,.62f,8,sandstone,true);
                for(int s=-1;s<=1;s+=2)
                {
                    Box(at+V(0,.42f,s*3.78f),34,.84f,.42f,lapis,true);
                    Box(at+V(0,.86f,s*3.78f),34,.15f,.57f,sun);
                    for(int j=-3;j<=3;j++)
                        Box(at+V(j*4.91f,1.23f,s*3.78f),.83f,1.43f,.83f,blue);
                    Box(at+V(s*10,-6,0),3,11,7.95f,ochre,true);
                }
            }
            Batch("Canal crossings");
            for(int row=0;row<2;row++)
            {
                for(int i=0;i<9;i++) TerraceHouse(V(121+row*23,5,469+22*i),1);
                Batch("Canal quarter");
            }
        }

        Color Foliage()=>Color.Lerp(green,citron,Pick(0,1));

        void Market(Vector3 p)
        {
            Box(p+Vector3.up*.74f,7.65f,1.48f,3.6f,umber,true);
            var fabric=booth[seed.Next(5)];
            for(int i=-1;i<=1;i+=2)
                for(int j=-1;j<=1;j+=2)
                    Pillar(p+V(i*3.72f,0,j*1.56f),4.23f,.125f,.112f,ochre,6);
            for(int j=0;j<9;j++)
            {
                var top=p+V((j-4)*.96f,4.12f,0);
                var color=j%2==0?fabric:cream;
                b.Box(top,V(.961f,.17f,4.56f),color,Quaternion.Euler(-7,0,0));
                Box(top+V(0,-.56f,-2.23f),.96f,.55f,.13f,color);
                var fruit=p+V((j-4)*.72f,1.48f,0);
                Pillar(fruit,.54f,.27f,.35f,stone,7);
                Egg(fruit+Vector3.up*.55f,.35f,.32f,.35f,j%2==0?red:citron,7);
            }
        }

        void TerraceHouse(Vector3 p,int style)
        {
            float h=Pick(4.75f,10);
            Color wall=style==2?marble:Color.Lerp(ochre,limestone,Pick(.25f,.92f));
            Color paint=style==2?blue:style==1?lapis:umber;
            Box(p+Vector3.up*h*.5f,10,h,9,wall,true);
            Box(p+Vector3.up*h,10.38f,.57f,9.4f,paint);
            if(style==2)
            {
                Egg(p+Vector3.up*h,4.11f,3.15f,4.11f,blue,14);
                Pillar(p+Vector3.up*(h+2.93f),1.53f,.14f,.14f,sun);
            }
            else if(h>7)
                Box(p+V(-1,h+1,0),7.25f,2.12f,6.34f,wall*.9f);
            Box(p+V(0,1.51f,-4.53f),1.79f,3.04f,.21f,paint);
            Coin(p+V(0,3.02f,-4.52f),.894f,.14f,paint);
            for(int j=-1;j<=1;j+=2)
            {
                Box(p+V(j*3.08f,2.34f,-4.54f),1.41f,1.82f,.13f,dark);
                Box(p+V(j*3.08f,1.46f,-4.72f),1.74f,.22f,.54f,paint);
                Box(p+V(j*4.97f,2.61f,0),.19f,1.89f,1.64f,paint);
            }
        }

        void Aegean()
        {
            Sentinel();
            Stairs(V(-490,5,493),48,12,3.6f,marble,limestone);
            var deck=V(-490,8.6f,540);
            Box(deck-Vector3.up*1.8f,62,3.6f,70,stone,true);
            Box(deck-Vector3.up*.26f,62.52f,.52f,69.99f,marble);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-4;i<=4;i++) MarbleColumn(deck+V(s*27,0,i*6.11f));
                for(int i=-4;i<=4;i++) MarbleColumn(deck+V(i*6.75f,0,s*30.44f));
                var frieze=deck+V(0,25,s*32);
                for(int j=-19;j<=19;j++)
                    Box(frieze+V(j*1.54f,-.65f,s*.13f),.51f,1.16f,1.2f,marble);
                var a=frieze+V(-30,1,0);
                var top=frieze+V(0,11,0);
                var c=frieze+V(30,1,0);
                b.Face(a,top,c,c,blue);
                for(int j=-5;j<=5;j++)
                {
                    float high=7.8f-Abs(j)*1.33f;
                    var q=frieze+V(j*5.09f,1.06f,s*.29f);
                    Pillar(q,high,.83f,.53f,whitegold,7);
                    Egg(q+Vector3.up*high,.61f,.57f,.57f,marble);
                }
                b.Box(deck+V(s*15,31,0),V(32.67f,1.31f,66),red,Quaternion.Euler(0,0,-s*18.435f));
                b.Box(deck+V(s*15,31.63f,0),V(32.79f,.66f,66.33f),marble,Quaternion.Euler(0,0,-s*18.435f));
                for(int j=0;j<13;j++)
                {
                    var foot=V(-490+s*31,5,474+8*j);
                    Pillar(foot,10+3*Sin(j),1.87f,.04f,olive);
                    Block(parent,foot+Vector3.up*2,V(1.34f,4,1.34f));
                }
            }
            Box(deck+Vector3.up*24,61,4,64,limestone);
            Box(deck+Vector3.up*22.7f,61.32f,1.42f,64.38f,marble);
            Box(deck+Vector3.up*25.5f,62,1.08f,65.6f,marble);
            Batch("Marble court • sanctuary of the navigator");
            var atlas=deck+V(0,0,-2);
            Pillar(atlas,1.21f,4.2f,3.23f,bronze,20);
            Pillar(atlas+Vector3.up*1.18f,.44f,3.6f,3.6f,sun,20);
            Pillar(atlas+Vector3.up*1.58f,7,.29f,.29f,bronze,10);
            Block(parent,atlas+Vector3.up*1.4f,V(6,2.8f,6));
            Egg(atlas+Vector3.up*8.3f,2.7f,2.7f,2.7f,blue,18);
            Batch("Sanctuary • celestial globe");
            for(int j=0;j<3;j++)
            {
                Vector3 Arc(float a)=>Quaternion.Euler(j*44,0,26)*Ring(a)*(4.25f+j*.71f);
                for(int i=0;i<48;i++)
                {
                    var a=Arc(i*PI/24);
                    b.Pole(a,Arc((i+1)*PI/24),.11f,.11f,sun,6);
                    if(i%8==0) Egg(a,.29f,.29f,.29f,whitegold);
                }
            }
            instrument=Batch("Meridian rings");
            instrument.localPosition=atlas+Vector3.up*8.3f;

            Theater();
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<3;j++)
                {
                    for(int i=0;i<7;i++)
                    {
                        float x=-490+s*(48+17*i),z=489+35*j;
                        if(s<0 && i>=3 && j>=1)continue;
                        var at=V(x,5,z);
                        TerraceHouse(at,2);
                        if(i%2==0) Market(at-Vector3.forward*12);
                        else Palm(at+V(6,0,-10),13);
                    }
                    Batch("Whitewashed port district");
                }
                for(int i=0;i<3;i++)
                {
                    var p=V(-490+s*(57+43*i),5,449);
                    Box(p-Vector3.up*.41f,8,.82f,46,stone,true);
                    for(int j=0;j<5;j++)
                    {
                        for(int k=-1;k<=1;k+=2)
                        {
                            var foot=p+V(k*3.77f,-45,10*j-21);
                            Pillar(foot,45.84f,.46f,.43f,umber,7);
                            Pillar(foot+Vector3.up*45.62f,.3f,.46f,.46f,cream);
                            Block(parent,foot+Vector3.up*22.8f,V(.79f,45.8f,.79f));
                        }
                    }
                }
                Batch("Harbor quays");
            }
        }

        void MarbleColumn(Vector3 p)
        {
            Box(p+Vector3.up*.47f,4.3f,.94f,4.3f,limestone,true);
            Pillar(p+Vector3.up*.92f,19.16f,1.69f,1.44f,marble,14);
            Pillar(p+Vector3.up*20,1.11f,1.5f,2.39f,cream,14);
            Box(p+Vector3.up*21.55f,4.73f,.93f,4.73f,marble);
            Block(parent,p+Vector3.up*11,V(3.05f,22,3.05f));
            for(int i=0;i<10;i++)
            {
                var d=Ring(i*PI/5);
                b.Pole(p+Vector3.up+d*1.63f,p+Vector3.up*20+d*1.39f,.141f,.106f,limestone,5);
            }
        }

        void Theater()
        {
            var stage=V(-610,5,547);
            // A stepped horseshoe of marble seating, with a continuous
            // underlying walkable incline. The orchestra faces south.
            for(int i=0;i<20;i++)
            {
                float angle=-1.69f+(i+.5f)*.169f;
                var d=Ring(angle);
                var q=Yaw(angle*Rad2Deg);
                for(int j=0;j<18;j++)
                {
                    float r=19+j*1.81f, h=.81f*(j+1);
                    var at=stage+d*r+Vector3.up*h;
                    b.Box(at-Vector3.up*h*.5f,V(r*.174f,h,1.88f),i%5==0?stone:limestone,q);
                    b.Box(at+Vector3.up*.041f,V(r*.174f,.105f,1.92f),marble,q);
                }
                var ramp=q*Quaternion.Euler(-Atan2(.81f,1.81f)*Rad2Deg,0,0);
                var center=stage+d*34.38f+Vector3.up*7.56f;
                Block(parent,center-ramp*Vector3.up*.48f,V(9.29f,.96f,35.7f),ramp);
                Block(parent,stage+d*50.12f+Vector3.up*7.2f,V(8.71f,14.37f,1.08f),q);
                if(i%2==0)
                {
                    var col=stage+d*51;
                    Pillar(col,21,.91f,.8f,marble);
                    Block(parent,col+Vector3.up*10.5f,V(1.7f,21,1.7f));
                    Pillar(col+Vector3.up*21,1.2f,.79f,1.35f,limestone);
                }
            }
            Pillar(stage,.069f,16,16,cream,40);
            Pillar(stage+Vector3.up*.07f,.035f,10.5f,10.5f,red,40);
            Pillar(stage+Vector3.up*.11f,.027f,9.8f,9.8f,limestone,40);
            Batch("Sunken theater");
        }

        // The harbormaster stands across the channel. Coils of bronze and
        // lacquered bronze scales follow the stance of the limbs and cuirass.
        void Sentinel()
        {
            var p=V(-490,14,405);
            for(int s=-1;s<=1;s+=2)
            {
                var basePoint=V(-490+s*28,0,405);
                Box(basePoint-Vector3.up*14,23,52,27,stone,true);
                Box(basePoint+Vector3.up*1.5f,23.5f,2.4f,27.5f,limestone);
                Box(basePoint+Vector3.up*11.42f,23.32f,.94f,27.59f,whitegold);
                Box(basePoint+Vector3.up*13,23.8f,2,27.9f,bronze,true);
                for(int j=-3;j<=3;j++)
                {
                    var relief=basePoint+V(j*3,7,-13.54f);
                    Box(relief,1.8f,7.12f,.33f,lapis);
                    Coin(relief+V(0,2,-.22f),.67f,.17f,sun);
                }
                Vector3 heel=p+V(28*s,4,1.62f*s);
                Vector3 knee=p+V(16.44f*s,27,-1.46f+1.03f*s);
                Vector3 hip=p+V(s*7.03f,49,0);
                Egg(heel-V(0,1.69f,2.66f),5.28f,3.61f,8.01f,bronze,14);
                Egg(heel-V(0,2.11f,7.28f),5.48f,2.51f,4.19f,shadow,14);
                b.Pole(heel,knee,4.16f,5.19f,bronze,14);
                Egg(knee,5.58f,6.51f,5.57f,verdigris,14);
                Egg(Vector3.Lerp(heel,knee,.61f)+Vector3.forward*1.21f,5.18f,8.62f,5.17f,bronze,14);
                b.Pole(knee,hip,5.3f,7.14f,bronze,14);
                for(int i=0;i<4;i++)
                {
                    float t=.14f+i*.051f;
                    b.Pole(Vector3.Lerp(heel,knee,t),Vector3.Lerp(heel,knee,t+.031f),4.84f,4.88f,i%2==0?sun:shadow,14);
                }
                Coin(knee+Vector3.back*5.33f,2.22f,.39f,sun);
            }
            Batch("Harbor guardian • pylons and greaves",true);
            // Pleated skirt and armor.
            Pillar(p+Vector3.up*37,17,18.42f,11,shadow,24);
            for(int i=0;i<30;i++)
            {
                var d=Ring(i*PI/15);
                var low=p+d*17.91f+Vector3.up*(37+Sin(i*1.92f));
                var high=p+d*10.74f+Vector3.up*54;
                b.Pole(low,high,1.82f,1.14f,i%3==0?verdigris:bronze,7);
                b.Pole(low,Vector3.Lerp(low,high,.081f),1.86f,1.86f,sun,7);
            }
            Egg(p+Vector3.up*61,11.27f,14.35f,7.47f,bronze,20);
            Pillar(p+Vector3.up*51,3.51f,11.41f,11.24f,sun,20);
            Coin(p+V(0,52.67f,-11.09f),2.39f,.84f,whitegold);
            for(int s=-1;s<=1;s+=2)
            {
                Egg(p+V(s*6.28f,71.45f,0),9.45f,10.73f,8.54f,bronze,16);
                Egg(p+V(s*6.03f,72,-5.64f),8.31f,6.84f,4.14f,verdigris,14);
                Egg(p+V(s*15,75,0),7.4f,7.05f,7.65f,shadow,16);
                for(int j=0;j<3;j++)
                    Egg(p+V(s*3.27f,58.6f+j*3.56f,-6.44f),3.51f,2.57f,1.57f,verdigris,12);
                b.Pole(p+V(s*15,73,-5),p+V(0,65,-9),1.11f,.62f,sun);
            }
            Pillar(p+Vector3.up*76,10,6.04f,5.24f,bronze,14);
            Coin(p+V(0,65,-9.13f),2.66f,1.12f,sun);
            var face=p+Vector3.up*89;
            Egg(face,7.02f,9.7f,7.58f,bronze,20);
            Egg(face+V(0,-4.45f,-2.8f),5.48f,5.26f,5.23f,bronze,16);
            Egg(face+V(0,-6.55f,-5.17f),3.65f,2.77f,2.56f,verdigris,14);
            Egg(face+V(0,-1.53f,-7.53f),1.01f,2.21f,1.57f,verdigris,12);
            Egg(face+V(0,-4.74f,-7.97f),1.91f,.26f,.25f,shadow);
            for(int s=-1;s<=1;s+=2)
            {
                var eye=face+V(2.36f*s,.05f,-7.04f);
                Egg(eye,1.42f,.52f,.47f,whitegold,12);
                Egg(eye+Vector3.back*.43f,.46f,.48f,.25f,shadow);
                b.Pole(eye+V(-1.44f*s,.72f,-.5f),eye+V(s*1.82f,1.54f,.03f),.49f,.41f,shadow);
                Egg(face+V(s*6.6f,-.39f,0),1.09f,2.32f,1.32f,bronze);
                for(int j=0;j<4;j++)
                    Egg(face+V(s*6.23f,-1.62f+j*1.64f,-3.92f),1.69f,1.61f,1.79f,shadow,10);
            }
            Pillar(face+Vector3.up*2.17f,1.86f,8.14f,8.11f,sun,18);
            Egg(face+Vector3.up*3.6f,8.24f,7.09f,8.56f,shadow,18);
            for(int i=-5;i<=5;i++)
            {
                var d=V(Sin(.268f*i),Cos(.268f*i),0);
                b.Pole(face+V(0,3.51f,-2)+d*7,face+V(0,3.51f,-2)+d*(15-Abs(i)*.63f),1.26f,.052f,sun,8);
            }
            Coin(face+V(0,4.12f,-8.48f),1.56f,.58f,whitegold);
            Batch("Harbor guardian • sun crown",true);
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 elbow=p+(s<0?V(-27,85,-3):V(27,61,0));
                Vector3 hand=p+(s<0?V(-32,103,-7):V(29,62,-17));
                b.Pole(p+V(15*s,75,0),elbow,5.53f,4.53f,bronze,14);
                Egg(elbow,4.55f,4.91f,4.59f,bronze,14);
                b.Pole(elbow,hand,4.63f,3.52f,verdigris,14);
                b.Pole(Vector3.Lerp(elbow,hand,.68f),Vector3.Lerp(elbow,hand,.83f),4.42f,4.36f,sun,12);
                Egg(hand,4.61f,5.23f,4.31f,bronze,14);
                for(int i=0;i<4;i++)
                    Egg(hand+V(.81f,i*1.79f-2.68f,-3.19f),3.32f,1.11f,1.62f,verdigris,10);
                if(s<0)
                {
                    Pillar(hand-Vector3.up*11,19,1.96f,2.51f,shadow);
                    Pillar(hand+Vector3.up*8,6,2.49f,7.86f,sun,14);
                    Pillar(hand+Vector3.up*13.21f,1.51f,8.44f,8.46f,whitegold,14);
                }
                else
                {
                    Coin(hand+Vector3.back*3,17.4f,3.2f,sun);
                    Coin(hand+Vector3.back*6.23f,15.91f,.86f,shadow);
                    for(int i=0;i<12;i++)
                    {
                        float t=PI*i/6;
                        var d=V(Sin(t),Cos(t),0);
                        b.Pole(hand+d*5+Vector3.back*7.21f,hand+d*14+Vector3.back*7.21f,1.36f,.13f,sun,6);
                    }
                    Egg(hand+Vector3.back*7.32f,5.01f,5.01f,3.12f,whitegold,14);
                }
            }
            Batch("Harbor guardian • the beacon",true);
            for(int j=0;j<7;j++)
            {
                var a=Ring(j*2.4f)*(j==0?0:4.11f);
                b.Pole(a,a*.86f+V(2,Pick(9,17),.6f),3.49f,.021f,j%2==0?sun:C(0xff611f),8);
            }
            fire=Batch("Eternal flame",false,false);
            fire.localPosition=p+V(-32,117.7f,-7);
        }

        public void Tick(float t)
        {
            instrument.localRotation=Quaternion.Euler(0,t*8,0);
            fire.localScale=V(1,1+.085f*Sin(t*5.56f),1);
            for(int i=0;i<cascades.Length;i++)
            {
                var p=cascades[i].localPosition;
                p.y=5+12*(i/2)-Repeat(t*5.14f+i*.431f,2.4f);
                cascades[i].localPosition=p;
            }
        }
    }
}
