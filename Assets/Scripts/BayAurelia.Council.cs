using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    public void CrownSluice(bool open)=>aurelia.SetSluice(open);

    sealed partial class BellTown
    {
        Transform sluice,waterwheel;
        bool sluiceOpen=true;
        float sluiceLift=1,wheelAngle,lastCrownTime;
        static readonly Color velvet=C(0x9a2947),malachite=C(0x117573),peacock=C(0x15455b),
            silk=C(0xfff1d6),gilt=C(0xffc867),walnut=C(0x542d32);
        static readonly Vector3 millBase=V(3.38f,.883f,5),millAxle=millBase+V(-.37f,.28f,.195f);

        public void SetSluice(bool open)=>sluiceOpen=open;
        void CrownTick(float t)
        {
            // The mill coasts to a stop as its gate descends. Time stands
            // still during the chime, including the player's working model.
            float dt=Clamp(t-lastCrownTime,0,.15f);
            lastCrownTime=t;
            if(!sluice.gameObject.activeInHierarchy)return;
            sluiceLift=MoveTowards(sluiceLift,sluiceOpen?1:0,dt*1.6f);
            wheelAngle=Repeat(wheelAngle+dt*66*sluiceLift,360);
            waterwheel.localRotation=Quaternion.Euler(wheelAngle,0,0);
            sluice.localPosition=millBase+V(-.38f,.148f+.215f*sluiceLift,-.233f);
        }

        void MountCouncil(Transform detail)
        {
            // Keep all moving parts with the room's streamed furniture.
            detail.GetComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("CrownLight"));
            var gate=new BayMesh();
            gate.Box(Vector3.zero,V(.4f,.22f,.046f),walnut);
            for(int i=-1;i<=1;i++)
                gate.Box(Up(.084f*i),V(.41f,.018f,.052f),brass);
            gate.Pole(Vector3.zero,Up(.39f),.016f,.016f,gilt);
            sluice=gate.Finish("Mill • sliding sluice",detail,warm,false,false);
            var wheel=new BayMesh();
            for(int i=0;i<12;i++)
            {
                var q=Quaternion.Euler(i*30,0,0);
                var radial=q*Vector3.up;
                wheel.Box(radial*.216f,V(.236f,.058f,.022f),cider,q);
                foreach(int s in signs)
                {
                    var edge=V(s*.108f,0,0);
                    wheel.Box(edge+radial*.197f,V(.019f,.026f,.11f),brass,q);
                    if(i%2==0)wheel.Pole(edge,edge+radial*.199f,.012f,.01f,gilt,5);
                }
            }
            waterwheel=wheel.Finish("Mill • twelve paddles",detail,warm,false,false);
            waterwheel.localPosition=millAxle;
            CrownTick(0);
        }

        static void MillTable(Transform f,BayMesh m)
        {
            var p=millBase;
            Table(f,m,p-Up(.883f),1.78f,1.72f);
            Block(f,p+Up(.298f),V(1.31f,.614f,1.285f));
            m.Box(p,V(1.8f,.058f,1.73f),brass);
            m.Box(p+Up(.033f),V(1.74f,.025f,1.665f),C(0x53c4c6));
            foreach(int s in signs)
            {
                m.Box(p+V(-.38f+.228f*s,.312f,-.23f),V(.053f,.57f,.061f),peacock);
                m.Box(p+V(-.38f+.162f*s,.146f,.195f),V(.048f,.287f,.062f),oak);
                m.Box(p+V(-.38f+.23f*s,.123f,-.557f),V(.04f,.158f,.536f),gilt);
                // Three spans of the stone bridge across the inlet.
                m.Box(p+V(-.38f+.231f*s,.108f,.586f),V(.082f,.132f,.172f),bone);
                m.Box(p+V(-.38f,.194f,.586f+s*.084f),V(.86f,.072f,.024f),gilt);
            }
            m.Box(p+V(-.38f,.16f,.586f),V(.86f,.05f,.184f),silk);
            m.Box(p+V(-.38f,.568f,-.23f),V(.552f,.047f,.08f),brass);
            m.Pole(millAxle-Vector3.right*.206f,millAxle+Vector3.right*.206f,.028f,.028f,brass,8);
            m.Box(p+V(.358f,.089f,0),V(.902f,.09f,1.565f),jade);
            // Miniature houses, gables and the stepped belfry on the bank.
            for(int k=0;k<6;k++)
            {
                var foot=p+V(.164f+.389f*(k%2),.13f,.507f-.509f*(k/2));
                float h=k==3?.506f:.139f+.051f*(k%3);
                m.Box(foot+Up(h*.5f),V(.223f,h,.27f),k==3?brass:bone);
                m.Pole(foot+Up(h),foot+Up(1.43f*h),.211f,0,k%2==0?velvet:peacock,4);
                m.Box(foot+V(-.115f,.082f,0),V(.016f,.13f,.076f),ink);
            }
        }

        static void Register(Transform f,BayMesh m)
        {
            var desk=V(-3.38f,0,9);
            Table(f,m,desk,2.08f,1.06f);
            m.Box(desk+V(0,.483f,-.389f),V(1.84f,.621f,.128f),walnut);
            m.Box(desk+V(0,.478f,-.466f),V(1.68f,.512f,.036f),brass);
            m.Box(desk+V(0,.478f,-.488f),V(1.59f,.438f,.019f),malachite);
            m.Box(desk+Up(.869f),V(1.855f,.018f,.858f),peacock);
            foreach(int s in signs)
            {
                var leaf=desk+V(.196f*s,.917f,.055f);
                var tilt=Quaternion.Euler(0,0,-6*s);
                m.Box(leaf,V(.39f,.065f,.536f),silk,tilt);
                for(int j=0;j<9;j++)
                    m.Box(leaf+tilt*V(0,.033f,.198f-.047f*j),V(j%3==1?.177f:.29f,.003f,.011f),oak,tilt);
            }
            m.Pole(desk+V(.577f,.877f,.174f),desk+V(.577f,1.01f,.174f),.087f,.061f,ink);
            m.Pole(desk+V(.577f,1.01f,.174f),desk+V(.719f,1.355f,.102f),.009f,.021f,gilt);
            m.Oval(desk+V(.718f,1.35f,.103f),V(.036f,.116f,.024f),silk,9,5);
            for(int i=0;i<3;i++)
            {
                var roll=desk+V(-.692f,.936f+.115f*(i/2),-.171f+.145f*(i%2)+.0725f*(i/2));
                m.Pole(roll-Vector3.right*.228f,roll+Vector3.right*.228f,.064f,.064f,bone,12);
                m.Pole(roll-Vector3.right*.042f,roll+Vector3.right*.042f,.069f,.069f,velvet,12);
            }
            Cup(m,desk+V(.748f,.88f,-.173f));

            // Matching carved archive drawers and the watch's rack of shields.
            foreach(int side in signs)
            {
                var p=V(side*7.34f,0,16.81f);
                Block(f,p+Up(1.235f),V(2.908f,2.47f,.739f));
                m.Box(p+Up(1.235f),V(2.91f,2.47f,.737f),walnut);
                m.Box(p+Up(2.463f),V(3.025f,.109f,.819f),gilt);
                for(int i=0;i<4;i++)
                for(int j=0;j<6;j++)
                {
                    var c=p+V((i-1.5f)*.692f,.321f+j*.37f,-.39f);
                    m.Box(c,V(.652f,.324f,.091f),j==4 && i==1?jade:oak*1.31f);
                    m.Box(c+V(0,.049f,-.05f),V(.273f,.111f,.019f),gilt);
                    m.Box(c+V(0,.049f,-.065f),V(.224f,.08f,.015f),silk);
                    m.Oval(c+V(0,-.075f,-.086f),V(.078f,.046f,.047f),brass,7,4);
                }
                for(int k=0;k<2;k++)
                {
                    var bench=V(7.36f*side,0,6.17f+4.48f*k);
                    Table(f,m,bench,2.44f,.62f,.492f);
                    Block(f,bench+V(0,.75f,.27f),V(2.44f,.56f,.092f));
                    m.Box(bench+V(0,.83f,.27f),V(2.44f,.53f,.101f),walnut);
                    m.Box(bench+V(0,.8f,.21f),V(2.32f,.406f,.043f),peacock);
                    m.Box(bench+V(0,1.094f,.27f),V(2.53f,.041f,.145f),brass);
                    for(int j=-1;j<=1;j++)
                        m.Box(bench+V(j*.797f,.537f,-.028f),V(.759f,.094f,.49f),velvet);
                }
                var pike=V(side*7.55f,0,1.32f);
                Block(f,pike+Up(1.33f),V(2.32f,2.68f,.651f));
                m.Box(pike+Up(.165f),V(2.31f,.312f,.61f),walnut);
                for(int i=-2;i<=2;i++)
                {
                    var basePt=pike+Vector3.right*(.472f*i);
                    m.Pole(basePt,basePt+Up(2.374f),.033f,.028f,cider);
                    m.Pole(basePt+Up(2.37f),basePt+Up(2.559f),.04f,.125f,brass);
                    m.Pole(basePt+Up(2.559f),basePt+Up(2.923f),.125f,.01f,silk);
                    if(i%2!=0)continue;
                    var shield=basePt+V(0,1.104f,.11f);
                    m.Oval(shield,V(.417f,.601f,.137f),gilt);
                    m.Oval(shield+V(0,0,.041f),V(.354f,.552f,.129f),peacock);
                    m.Oval(shield+V(0,0,.161f),V(.107f,.123f,.051f),brass);
                }
            }
        }

        static void ChairOfPetitions(Transform f,BayMesh m)
        {
            // The magistrate sits to the right so the procession can continue
            // straight through the paired doors even with the canopy in place.
            var dais=V(3.51f,0,16.081f);
            Block(f,dais+Up(.19f),V(2.32f,.38f,2.29f));
            Block(f,dais+Up(1.42f),V(1.39f,2.84f,1.04f));
            for(int k=0;k<3;k++)
            {
                var p=dais+Up(.077f+k*.137f);
                float span=2.32f-.231f*k;
                m.Box(p,V(span,.154f,span),k%2==0?peacock:ink);
                m.Box(p+Up(.051f),V(span+.03f,.033f,span+.03f),brass);
                m.Box(p+V(0,.08f,-.318f),V(.971f,.011f,span-.6f),velvet);
            }
            m.Box(dais+Up(.63f),V(1.31f,.423f,.947f),walnut);
            m.Box(dais+Up(.837f),V(1.4f,.138f,1.055f),brass);
            m.Oval(dais+Up(.968f),V(.712f,.173f,.592f),velvet,18,7);
            var back=dais+V(0,1.903f,.408f);
            m.Box(back,V(1.37f,2.248f,.176f),walnut);
            m.Box(back-V(0,0,.087f),V(1.176f,2.221f,.133f),gilt);
            m.Box(back-V(0,0,.134f),V(1.067f,2.093f,.129f),velvet);
            for(int k=0;k<5;k++)
            for(int i=-1;i<=1;i++)
                m.Oval(back+V(.272f*i,.264f*k-.66f+.112f*(i%2),-.206f),Vector3.one*.029f,brass,7,4);
            Rose(m,back+V(0,.823f,-.22f),.414f,malachite);
            foreach(int s in signs)
            {
                var arm=dais+V(.64f*s,0,-.417f);
                m.Pole(arm+Up(.4f),arm+Up(1.327f),.092f,.064f,brass);
                m.Oval(arm+Up(1.36f),Vector3.one*.124f,glow);
                m.Box(arm+V(0,1.302f,.446f),V(.195f,.166f,.895f),walnut);
                m.Box(arm+V(0,1.369f,.446f),V(.211f,.056f,.924f),gilt);
                var post=dais+V(.721f*s,0,.453f);
                m.Pole(post+Up(.39f),post+Up(3.052f),.115f,.069f,brass);
                m.Pole(post+Up(3),post+Up(3.349f),.135f,0,gilt,7);
            }
            for(int i=-4;i<=4;i++)
            {
                var tip=back+V(i*.14f,1.064f,-.021f);
                m.Pole(tip,tip+Up(.619f-.117f*Abs(i)),.102f,.013f,gilt,6);
            }
            // The matching canopy on the left shelters the charter. Its two
            // brass rollers and wax seals distinguish the document from a door.
            var plinth=V(-3.58f,0,16.52f);
            Block(f,plinth+Up(1.504f),V(1.769f,3.06f,.75f));
            m.Box(plinth+Up(.423f),V(1.85f,.846f,.8f),ink);
            m.Box(plinth+Up(.841f),V(1.93f,.109f,.892f),gilt);
            m.Box(plinth+Up(2.017f),V(1.587f,2.484f,.173f),walnut);
            m.Box(plinth+V(0,2.04f,-.115f),V(1.335f,2.179f,.086f),silk);
            for(int i=0;i<13;i++)
                m.Box(plinth+V(0,2.579f-i*.095f,-.166f),V(i%4==0?.682f:1.029f,.024f,.012f),oak);
            Rose(m,plinth+V(0,2.829f,-.172f),.206f,jade);
            foreach(int s in signs)
            {
                var roller=plinth+V(0,2.04f+s*1.07f,-.144f);
                m.Pole(roller-Vector3.right*.82f,roller+Vector3.right*.82f,.072f,.072f,brass);
                m.Oval(plinth+V(.264f*s,1.169f,-.184f),V(.088f,.102f,.035f),velvet);
                var canopy=V(3.54f*s,4.128f,16.051f);
                m.Box(canopy,V(2.703f,.279f,2.591f),peacock);
                m.Box(canopy-Up(.139f),V(2.77f,.064f,2.661f),brass);
                for(int j=-3;j<=3;j++)
                {
                    var curl=canopy+V(.347f*j,-.311f,-1.236f);
                    m.Oval(curl,V(.19f,.299f,.079f),j%2==0?velvet:cabernet);
                    m.Oval(curl-Up(.291f),Vector3.one*.05f,gilt);
                }
                foreach(int e in signs)
                {
                    var wire=canopy+V(.991f*e,0,-.92f);
                    m.Pole(wire,wire+Up(6.16f),.028f,.028f,brass,5);
                    m.Pole(wire+V(0,0,1.773f),wire+V(0,6.16f,1.773f),.028f,.028f,brass,5);
                }
            }
        }

        static void VaultRib(BayMesh m,Vector3 center,Vector3 span,float height,float radius)
        {
            for(int i=0;i<16;i++)
            {
                Vector3 At(int j)=>center+span*Cos(PI*j/16f)+Up(height*Sin(PI*j/16f));
                var a=At(i);var b=At(i+1);
                m.Pole(a,b,radius,radius,peacock,8);
                var rim=Up(radius*.88f);
                m.Pole(a-rim,b-rim,radius*.24f,radius*.24f,brass,6);
                if(i%4==0)m.Oval(a-rim,Vector3.one*(radius*.53f),gilt,7,4);
            }
        }

        static void LampsOfTheLake(BayMesh m,Vector3 p,float r)
        {
            m.Pole(p,p+Up(4.5f),.036f,.038f,brass,6);
            m.Pole(p-Up(.35f),p+Up(.661f),.173f,.248f,brass);
            m.Oval(p-Up(.45f),V(.25f,.336f,.25f),silk);
            for(int i=0;i<12;i++)
            {
                var dir=Ring(i*PI/6);
                var cup=p+dir*r;
                m.Pole(cup,p+Ring((i+1)*PI/6)*r,.059f,.059f,gilt,7);
                m.Pole(cup-Up(.039f),cup+Up(.09f),.043f,.167f,brass);
                m.Pole(cup+Up(.08f),cup+Up(.311f),.057f,.057f,silk,6);
                m.Oval(cup+Up(.379f),V(.053f,.108f,.053f),glow,7,4);
                m.Pole(cup,cup-Up(.28f),.012f,.012f,gilt,5);
                m.Oval(cup-Up(.302f),V(.054f,.101f,.054f),C(0x9bffed),6,4);
                if(i%3==0)
                {
                    m.Pole(p-Up(.1f),cup,.055f,.055f,brass,6);
                    m.Pole(cup,p+Up(1.469f),.023f,.023f,brass,6);
                }
            }
        }

        static void Council(Transform f,BayMesh m)
        {
            MillTable(f,m);
            Register(f,m);
            ChairOfPetitions(f,m);
            var lintel=V(0,3.248f,17.018f);
            m.Box(lintel,V(4.17f,.264f,.534f),peacock);
            m.Box(lintel+Up(.142f),V(4.42f,.069f,.612f),brass);
            Rose(m,V(0,5.83f,17.574f),2.164f,malachite);
            VaultRib(m,lintel+Up(.286f),Vector3.right*2.49f,4.881f,.159f);
            // Arcades, gilded pier collars, painted vaults and paired pennants.
            for(int k=0;k<4;k++)
            {
                float z=2.91f+4.09f*k;
                VaultRib(m,V(0,6.381f,z),Vector3.right*5.48f,3.31f,.281f);
                foreach(int s in signs)
                {
                    var pier=V(s*5.48f,0,z);
                    foreach(float y in new[]{.156f,.924f,1.127f,5.748f,6.138f})
                    {
                        float r=y<1?1.076f:.896f;
                        m.Pole(pier+Up(y),pier+Up(y+.087f),r,r,gilt,12);
                    }
                    // Recessed fillets trace the taper of the twelve-sided
                    // shaft and flare out below the capital.
                    for(int j=0;j<12;j++)
                    {
                        var ray=Ring((j+.5f)*PI/6);
                        m.Pole(pier+ray*.764f+Up(1.201f),pier+ray*.671f+Up(5.79f),.024f,.019f,sand,5);
                        m.Pole(pier+ray*.674f+Up(6.167f),pier+ray*.848f+Up(6.44f),.032f,.063f,gilt,6);
                    }
                    if(k==3)continue;
                    VaultRib(m,pier+V(0,4.631f,2.045f),Vector3.forward*2.045f,2.44f,.185f);
                    var crest=pier+V(-s*.513f,5.794f,-.712f);
                    m.Pole(crest-Vector3.right*.805f,crest+Vector3.right*.805f,.053f,.053f,gilt);
                    for(int i=-4;i<=4;i++)
                    {
                        float h=2.113f-Abs(i)*.097f;
                        m.Box(crest+V(i*.14f,-h*.5f,.029f*Cos(2*i)),V(.144f,h,.084f),
                            Abs(i)==4?gilt:i%2==0?velvet:cabernet);
                    }
                    Rose(m,crest+V(0,-.839f,-.106f),.397f,peacock);
                    for(int j=0;j<7;j++)
                    {
                        var stitch=V(s*2.283f,.041f,1.142f+(k*7+j)*.75f);
                        m.Box(stitch,V(.144f,.006f,.144f),brass,Yaw(45));
                        m.Box(stitch+Up(.004f),V(.077f,.006f,.077f),peacock,Yaw(45));
                    }
                }
            }
            LampsOfTheLake(m,V(0,6.12f,4.936f),1.214f);
            LampsOfTheLake(m,V(0,6.12f,10.897f),1.71f);
            // One broad inlaid compass in the carpet, directly between the
            // registrar and the instrument. Distinct from the sealed chamber.
            var center=V(0,.043f,8.16f);
            m.Pole(center,center+Up(.006f),1.94f,1.94f,brass,48);
            m.Pole(center+Up(.006f),center+Up(.01f),1.868f,1.868f,ink,48);
            for(int n=0;n<16;n++)
            {
                var dir=Ring(n*PI/8);var side=Ring((n+4)*PI/8)*.179f;
                var origin=center+Up(.015f);
                var tip=origin+dir*(n%4==0?1.81f:n%2==0?1.51f:1.023f);
                foreach(int sign in signs)
                    m.Face(origin,origin+dir*.53f+sign*side,tip,origin+dir*.63f,sign<0?brass:silk);
            }
            m.Pole(center+Up(.016f),center+Up(.021f),.42f,.42f,gilt,24);
            m.Pole(center+Up(.021f),center+Up(.026f),.31f,.31f,malachite,24);
        }
    }
}
