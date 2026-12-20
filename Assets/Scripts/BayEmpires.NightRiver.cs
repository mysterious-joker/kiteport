using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class AncientCoast
    {
        public Transform extraStones,southSlab,eastSlab,scaleBeam,balanceLeft,balanceRight,raft,boatShade,diskArm;
        public readonly Transform[] riverLights=new Transform[5];
        public readonly Transform[] caskets=new Transform[2],wisps=new Transform[5];
        public readonly Vector3[] sleepers=new Vector3[5];
        Transform Pivot(string label,Vector3 p,bool solid=false)
        {
            var item=Batch(label,solid);item.position=p;return item;
        }
        void Panel(float x,float z,float y,float span,bool along,bool door=false)
        {
            if(door)
            {
                var d=(span+4)*.25f;
                for(int side=-1;side<=1;side+=2)
                    Panel(x+(along?0:d*side),z+(along?d*side:0),y,span*.5f-2,along);
                Box(V(x,y+5.12f,z),along?1:4,2.84f,along?4:1,basalt,true);
                Box(V(x,y+3.78f,z),along?1.21f:4.4f,.18f,along?4.4f:1.21f,sun);
                return;
            }
            Box(V(x,y+3.25f,z),along?.72f:span,6.52f,along?span:.72f,ink,true);
            var run=along?Vector3.forward:Vector3.right;
            for(int j=0;j<7;j++)
            {
                int n=CeilToInt(span/2.8f)+j%2;
                for(int i=0;i<n;i++)
                {
                    var p=V(x,y+.46f+.924f*j,z)+run*((i+.5f)*span/n-span*.5f);
                    var col=j==4 || j==0?lapis:j==5?bronze:stone;
                    Box(p,along?.89f:span/n-.021f,.906f,along?span/n-.021f:.89f,col*(.86f+.13f*Sin(j*23+i*17)));
                }
            }
            foreach(float h in new[]{.9f,3.68f,4.59f})
                Box(V(x,y+h,z),along?.95f:span,.084f,along?span:.95f,sun);
        }

        void Flight(Vector3 start,Vector3 end)
        {
            var q=Quaternion.LookRotation(end-start);
            var flat=Yaw(Abs(end.x-start.x)>1?90:0);
            var up=q*Vector3.up;
            float distance=(end-start).magnitude;
            var center=(end+start)/2;
            Block(parent,center-up*.27f,V(4.5f,.55f,distance+.15f),q);
            b.Box(center-up*.3f,V(4.5f,.51f,distance+.15f),loam,q);
            var cover=center+up*3.69f;
            Block(parent,cover,V(5.5f,.65f,distance+4),q);
            b.Box(cover,V(5.5f,.65f,distance+4),basalt,q);
            for(int s=-1;s<=1;s+=2)
            {
                var wall=center+q*V(s*2.39f,1.49f,0);
                b.Box(wall,V(.98f,4.67f,distance+2.69f),basalt,q);
                Block(parent,wall,V(.98f,4.67f,distance+2.69f),q);
                for(int i=0;i<14;i++)
                {
                    var p=Vector3.Lerp(start,end,(i+.5f)/14);
                    for(int j=0;j<4;j++)
                        b.Box(p+q*V(s*1.984f,.45f+j*.83f,0),V(.21f,.81f,distance/14-.032f),
                            j==1?lapis:(i+j)%3==0?loam:stone*.89f,q);
                    b.Box(p+q*V(s*1.853f,1.28f,0),V(.108f,.077f,distance/14),sun,q);
                    if(i%3==0)
                    {
                        var light=p+flat*V(s*1.67f,1.6f,0);
                        Pillar(light,.32f,.087f,.254f,bronze);
                        Egg(light+V(0,.41f,0),.15f,.28f,.15f,whitegold);
                    }
                }
            }
            for(int i=0;i<52;i++)
            {
                var p=Vector3.Lerp(start,end,(i+.5f)/52);
                b.Box(p-V(0,.15f,0),V(4,.34f, .555f),i%2==0?ochre:loam,flat);
                b.Box(p+flat*V(0,.03f,-.225f),V(3.83f,.041f,.078f),i%5==0?sun:stone,flat);
            }
        }

        void Hall(float x,float y,float w,bool south,bool west,bool east)
        {
            Box(V(x,y-.43f,644),w+.1f,.86f,16.25f,basalt,true);
            Box(V(x,y+6.63f,644),w+.6f,.62f,16.84f,ink,true);
            Panel(x,636,y,w,false,south);Panel(x,652,y,w,false);
            Panel(x-w*.5f,644,y,16,true,west);Panel(x+w*.5f,644,y,16,true,east);
            for(int i=0;i<w/2;i++)
            for(int j=0;j<8;j++)
            {
                var p=V(x-w/2+1+2*i,y,637+2*j);
                Box(p,1.97f,.024f,1.97f,(i+j)%2==0?C(0x60515c):C(0x735653));
                var star=p+V(0,6.244f,0);
                for(int k=0;k<5;k++)b.Pole(star,star+Ring(k*PI*.4f)*.35f,.055f,.007f,sun,4);
            }
            foreach(int side in new[]{-1,1})
            {
                Box(V(x,y+.023f,644+side*1.59f),w,.017f,.126f,sun);
                for(int j=0;j<2;j++)
                {
                    var p=V(x+side*(w*.5f-3.51f),y,j==0?639:649);
                    Pillar(p,.36f,1.05f,.84f,stone,12);
                    Pillar(p,5.59f,.71f,.59f,lapis,16);
                    Pillar(p+V(0,5.39f,0),1.06f,.58f,1.27f,bronze,16);
                    for(int k=0;k<6;k++)Pillar(p+V(0,.66f+.93f*k,0),.102f,.76f-.024f*k,.76f-.024f*k,k%2==0?sun:blue,16);
                    Block(parent,p+V(0,3.1f,0),V(1.46f,6.2f,1.46f));
                }
            }
            Wings(V(x,y+3.48f,651.49f),.992f);
        }

        // Downward swinging pans and two sliding portcullises. Static jambs
        // and ceilings are separate from the moving collision boxes.
        void Balance()
        {
            var pivot=V(616.79f,-12.72f,604.66f);
            Box(pivot-V(0,2.08f,0),3.69f,.39f,1.66f,lapis,true);
            Pillar(pivot-V(0,1.98f,0),2.17f,.151f,.107f,sun);
            Box(pivot-V(0,.90f,0),.24f,1.93f,.24f,bronze,true);
            Batch("Keeper of measures");
            Box(Vector3.zero,3.32f,.143f,.21f,sun);
            Egg(V(0,0,-.105f),.23f,.23f,.108f,blue);
            Box(V(0,.292f,0),.068f,.64f,.083f,whitegold);
            scaleBeam=Pivot("Beam of the heart",pivot);
            for(int s=-1;s<=1;s+=2)
            {
                Pillar(V(0,-1,0),.148f,.183f,.55f,bronze,16);
                Pillar(V(0,-.86f,0),.044f,.56f,.56f,sun,16);
                for(int j=0;j<3;j++)
                {
                    b.Pole(Vector3.zero,Ring(j*PI*2/3)*.51f-Vector3.up*.84f,.017f,.017f,whitegold,5);
                    if(j==0 || s<0)Egg(V(s<0?(j-1)*.25f:0,-.705f,0),.119f,.119f,.119f,whitegold,12);
                }
                var pan=Pivot("Hanging pan",pivot+V(s*1.41f,0,0));
                if(s<0)balanceLeft=pan;else balanceRight=pan;
            }
            for(int s=-1;s<=1;s+=2)Egg(V(s*.25f,-.705f,0),.119f,.119f,.119f,whitegold,12);
            extraStones=Pivot("Matched gold",pivot);
            Box(V(0,0,0),4,4.32f,.59f,lapis);
            for(int k=-4;k<=4;k++)
            {
                Box(V(k*.427f,0,-.307f),.348f,3.97f,.08f,bronze);
                for(int i=-3;i<=3;i++)Box(V(k*.427f,i*.5f,-.361f),.177f,.177f,.061f,
                    (k+i)%2==0?ink:ochre,false);
            }
            Wings(V(0,.25f,-.451f),.452f);
            southSlab=Pivot("The false wall",V(620,-13,607));
            southSlab.gameObject.AddComponent<BoxCollider>().size=V(4,4.28f,.77f);
            Box(Vector3.zero,.58f,4.3f,4,ink);
            for(int k=-5;k<=5;k++)
            {
                Box(V(-.324f,0,k*.351f),.09f,4,.266f,k%2==0?bronze:lapis);
                Egg(V(-.37f,1.59f,k*.351f),.089f,.1f,.091f,sun);
            }
            eastSlab=Pivot("The eastern sluice",V(630,-24,644));
            eastSlab.gameObject.AddComponent<BoxCollider>().size=V(.75f,4.31f,4);
        }
        // Funeral barque lofted from a narrow keel, with the two upturned stems.
        void SunBoat()
        {
            Vector3 Point(float u,float h,float side)
            {
                float bowl=1-u*u;
                return V(u*(2.48f+.38f*h),.61f+.74f*h+1.27f*Pow(u,6),side*.74f*(.46f+.54f*h)*bowl);
            }
            for(int i=0;i<28;i++)
            {
                float u=(i-14)/14f,v=(i-13)/14f;
                for(int j=0;j<5;j++)
                {
                    float h=j*.2f,k=h+.2f;
                    for(int s=-1;s<=1;s+=2)
                        b.Face(Point(u,h,s),Point(u,k,s),Point(v,k,s),Point(v,h,s),j%2==0?sun:lapis);
                }
                b.Face(Point(u,1,-1),Point(u,1,1),Point(v,1,1),Point(v,1,-1),loam);
            }
            Box(V(0,2.53f,0),.064f,2.39f,.074f,sun);
            for(int i=0;i<12;i++)
            {
                Vector3 Sail(int j,float h)=>V((j-6)*(.12f+.079f*h),1.86f+h*1.58f,-.34f*Sin(h*PI));
                for(int k=0;k<8;k++)
                    b.Face(Sail(i,k/8f),Sail(i,(k+1)/8f),Sail(i+1,(k+1)/8f),Sail(i+1,k/8f),
                        k==0 || k==7?sun:i%3==0?blue:silk);
            }
            for(int s=-1;s<=1;s+=2)
            {
                b.Pole(V(0,3.65f,0),V(2.52f*s,2.04f,0),.015f,.015f,whitegold,5);
                b.Pole(V(s*2.79f,2.52f,0),V(s*3.05f,3.27f,0),.11f,.02f,sun);
            }
            Egg(V(-3.05f,3.31f,0),.19f,.19f,.19f,red);
        }

        void FerryOfNames()
        {
            var shore=V(592,-26,648.7f);
            Box(shore+V(0,.31f,0),6.76f,.62f,2.55f,basalt,true);
            Box(shore+V(0,.67f,0),6.52f,.143f,2.33f,blue);
            for(int i=0;i<5;i++)
            {
                var p=V(582.75f,-26,638+i*2.81f);
                Box(p+V(0,.57f,0),2.4f,1.14f,2.35f,basalt,true);
                Box(p+V(0,1.21f,0),2.24f,.20f,2.16f,bronze);
                for(int k=0;k<16;k++)
                {
                    float r=.18f+.12f*Sin(k*PI/16);
                    Egg(p+V((k-8)*.112f,1.39f,0),.108f,r*.9f,r,k%3==0?stone:silk,9);
                }
                Egg(p+V(.777f,1.53f,0),.245f,.23f,.228f,sun,12);
                Box(p+V(-1,2.84f,0),.31f,3.11f,2.02f,lapis);
                Coin(p+V(-.53f,3.1f,.13f),.32f,.12f,sun);
                sleepers[i]=p+V(.93f,2.39f,0);
            }
            // Wall lights echo the westward crossing, with five rays on the
            // west horizon and a pale east disk overhead.
            for(int i=0;i<5;i++)
                b.Pole(shore+V(-3,3.19f,0),shore+V(-3+.51f*Cos(i*.78f),3.19f+.51f*Sin(i*.78f),0),.042f,.021f,whitegold);
            Batch("The quay of the unnamed");
            SunBoat();raft=Pivot("Boat of the setting sun",shore);
            for(int i=0;i<5;i++)
            {
                // Translucent-looking strands of blue glazed beads, a bird's
                // head and swept wings. Each spirit rises from one bier.
                Egg(V(0,.28f,-.075f),.169f,.216f,.168f,whitegold,11);
                Egg(Vector3.zero,.216f,.282f,.194f,blue,10);
                for(int side=-1;side<=1;side+=2)
                {
                    Egg(V(.082f*side,.301f,-.22f),.029f,.038f,.033f,ink);
                    for(int k=0;k<7;k++)
                        b.Pole(V(.155f*side,.07f,0),V((.36f+.064f*k)*side,-.21f+.116f*k,.051f*k),
                            .076f,.008f,k%2==0?sea:whitegold,6);
                }
                for(int k=1;k<7;k++)Egg(V(.062f*Sin(k),-.125f*k,.055f*k),.121f/k,.162f/k,.129f/k,sea,7);
                wisps[i]=Pivot("Keeper of a lost name",sleepers[i]);
            }
        }

        void GoldRoom()
        {
            Jackal(V(673,-37,640),-1);
            Jackal(V(673,-37,648),1);
            for(int i=0;i<8;i++)
            {
                var pile=V(664.5f+i%4*2.46f,-37,i<4?637.94f:650.14f);
                for(int j=0;j<4;j++)for(int k=0;k<6-j;k++)
                {
                    var q=pile+V(.346f*(k-2.5f+j*.5f),.14f+j*.251f,0);
                    Box(q,.324f,.232f,.76f,j%2==0?ochre:bronze);
                    Box(q+V(0,.10f,0),.317f,.066f,.727f,whitegold);
                }
                Block(parent,pile+V(0,.48f,0),V(1.96f,.96f,.81f));
            }
            Box(V(676,-36.47f,644),2.11f,1.06f,3.5f,lapis,true);
            Box(V(676,-35.91f,644),2.18f,.105f,3.57f,sun);
            Batch("The store of the last boatwright");
            SunBoat();
            Egg(V(0,2.65f,-.37f),.283f,.269f,.064f,C(0xff8124),18);
            b.Pole(V(0,2.89f,-.335f),V(-.062f,3.046f,-.314f),.033f,.02f,umber);
            b.Pole(V(-.04f,2.96f,-.335f),V(.263f,3.054f,-.321f),.093f,.007f,green);
            boatShade=Pivot("A star in the hold",V(676,-36.13f,644));
            boatShade.localScale=Vector3.one*.491f;
            boatShade.localRotation=Yaw(90);
        }

        void Coffer(int index,Vector3 at)
        {
            Box(at+V(0,.47f,0),1.61f,.94f,1.07f,lapis,true);
            for(int k=-3;k<=3;k++)
            {
                Box(at+V(k*.225f,.47f,-.545f),.184f,.84f,.046f,k%2==0?bronze:stone);
                for(int j=0;j<3;j++)Pillar(at+V(k*.202f,.943f,(j-1)*.27f),.139f+.13f*Cos(k*5+j*2),.121f,.124f,whitegold,12);
            }
            for(int s=-1;s<=1;s+=2)Box(at+V(0,.45f+s*.386f,0),1.667f,.111f,1.179f,sun);
            Batch("Temple treasury");
            for(int k=0;k<14;k++)
            {
                float u=(k+.5f)*PI/14;
                var p=V(0,Sin(u)*.452f,Cos(u)*.59f-.59f);
                var turn=Quaternion.Euler(u*Rad2Deg,0,0);
                b.Box(p,V(1.661f,.255f,.076f),k%3==0?bronze:lapis,turn);
                for(int s=-1;s<=1;s+=2)b.Box(p+V(.56f*s,0,0),V(.134f,.263f,.097f),sun,turn);
            }
            for(int s=-1;s<=1;s+=2)Egg(V(.764f*s,0,-.59f),.095f,.437f,.59f,sun);
            Egg(V(0,.066f,-1.174f),.15f,.17f,.082f,whitegold);
            caskets[index]=Pivot("Hinged strongbox",at+V(0,.94f,.59f));
        }

        void NightRiver()
        {
            Balance();
            Flight(V(620,-15,608),V(620,-26,636));
            Hall(620,-26,20,true,true,true);
            // West funerary passage and east flight occupy disjoint volumes.
            Box(V(606,-26.4f,644),8.23f,.8f,4.51f,stone,true);
            Box(V(606,-21.99f,644),8.5f,.5f,5.4f,ink,true);
            for(int s=-1;s<=1;s+=2)Panel(606,644+2.41f*s,-26,8,false);
            Hall(591,-26,22,false,false,true);
            Flight(V(630,-26,644),V(658,-37,644));
            Hall(668,-37,20,false,true,false);
            // East disk and west boat are the two alternatives on the dial.
            Pillar(V(623,-26,647),1.18f,.71f,.482f,lapis,12);
            Pillar(V(623,-24.82f,647),.23f,.721f,.721f,sun,16);
            Block(parent,V(623,-25.32f,647),V(1.22f,1.41f,1.21f));
            var dial=V(623,-24.59f,647);
            Pillar(dial,.065f,.591f,.59f,lapis,36);
            for(int i=0;i<24;i++)
            {
                var r=Ring(i*PI/12);
                b.Pole(dial+r*.651f,dial+r*(i%6==0?.42f:.573f),.029f,.023f,i==18?red:whitegold,6);
            }
            // Cut five cups on the near side. They fill in the same order as the boat.
            for(int i=-2;i<=2;i++)
            {
                var p=dial+V(.248f*i,-.25f,-.661f+.027f*i*i);
                Coin(p,.122f,.062f,whitegold);Coin(p,.097f,.082f,ink);
            }
            Batch("Sun dial and buried stair");
            for(int i=-2;i<=2;i++)
            {
                Egg(Vector3.zero,.087f,.084f,.065f,sea,12);
                riverLights[i+2]=Pivot("Glazed faience wick",dial+V(.248f*i,-.25f,-.729f+.027f*i*i));
            }
            Pillar(Vector3.zero,.099f,.16f,.115f,whitegold,18);
            b.Pole(Vector3.zero,V(0,0,.55f),.064f,.036f,whitegold);
            b.Pole(Vector3.zero,V(0,0,-.33f),.051f,.012f,sun);
            Pillar(V(0,0,.521f),.055f,.166f,.154f,whitegold,22);
            Egg(V(0,.057f,.521f),.131f,.057f,.13f,red,18);
            diskArm=Pivot("Horizon of the sun",dial+V(0,.099f,0));
            FerryOfNames();
            GoldRoom();
            Coffer(0,V(597,-26,647.8f));
            Coffer(1,V(669,-37,645.22f));
        }
    }
}
