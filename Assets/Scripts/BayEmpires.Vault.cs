using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    public void OpenSealDoor(bool open)
    {
        var door=empires.escape;
        if(door.gameObject.activeSelf==open)door.gameObject.SetActive(!open);
    }

    sealed partial class AncientCoast
    {
        public Transform escape;
        readonly Color basalt=C(0x343345),loam=C(0x9d6950),silk=C(0xffdaa3),ink=C(0x273243);
        void LinenMarket()
        {
            // Keep the centre of the causeway and east-west trading lane open.
            for(int s=-1;s<=1;s+=2)
            {
                Palm(V(620+s*35,7,496),14);
                for(int i=0;i<4;i++)
                {
                    var a=V(620+s*(7+i*7.8f),7,489);
                    Color shade=booth[i];
                    for(int j=0;j<10;j++)
                    {
                        var c=j%4==0?cream:shade;
                        Vector3 Cloth(int k,int e)=>a+V(-3.25f+.65f*k,3.55f+.17f*e-.61f*Cos(k*.314f-1.57f),e*2.55f);
                        b.Face(Cloth(j,-1),Cloth(j,1),Cloth(j+1,1),Cloth(j+1,-1),c);
                        var edge=Cloth(j,-1);
                        b.Face(edge,Cloth(j+1,-1),Cloth(j+1,-1)+V(0,-.29f,0),edge+V(0,-.27f,0),c);
                        b.Oval(edge+V(.31f,-.26f,0),V(.33f,.18f,.041f),c,7,3);
                    }
                    for(int side=-1;side<=1;side+=2)
                    for(int end=-1;end<=1;end+=2)
                    {
                        var post=a+V(3.2f*side,0,end*2.49f);
                        Pillar(post,3.81f,.082f,.071f,umber,6);
                        Egg(post+V(0,3.87f,0),.15f,.18f,.15f,sun);
                        Block(parent,post+V(0,1.83f,0),V(.18f,3.66f,.18f));
                    }
                    Box(a+V(0,.48f,-1.55f),4.2f,.96f,1.16f,loam,true);
                    Box(a+V(0,.94f,-1.55f),4.42f,.13f,1.24f,cream);
                    for(int j=0;j<7;j++)
                    {
                        var p=a+V(.56f*(j-3),1.01f,-1.58f);
                        if(i==0 || i==3)Amphora(p,i==0?.74f:.5f,j%2==0?ochre:lapis);
                        if(i==1)for(int k=0;k<=j%3;k++)b.Pole(p+V(.02f,.13f+.23f*k,-.44f),p+V(.04f,.13f+.23f*k,.44f),.12f,.126f,k%2==0?cream:limestone,8);
                        if(i==2)for(int k=0;k<9;k++)Egg(p+V(.17f*(k%3-1),.12f+.16f*Sin(.45f*k),.19f*(k/3-1)),.116f,.127f,.113f,k%4==0?red:sun,6);
                    }
                    Box(a+V(0,.033f,0),5,.06f,4.2f,shade);
                }
            }
            Batch("Sun Kings · linen scales, water jars and fruit");
        }

        void Amphora(Vector3 p,float r,Color c)
        {
            Pillar(p,.14f*r,.19f*r,.23f*r,c);
            Pillar(p+V(0,.14f*r,0),.48f*r,.24f*r,.31f*r,c);
            Pillar(p+V(0,.62f*r,0),.19f*r,.31f*r,.12f*r,c);
            Pillar(p+V(0,.81f*r,0),.16f*r,.12f*r,.125f*r,c);
            Pillar(p+V(0,.95f*r,0),.061f*r,.16f*r,.16f*r,silk);
            Pillar(p+V(0,1.01f*r,0),.013f*r,.097f*r,.11f*r,ink);
            Pillar(p+V(0,.56f*r,0),.04f*r,.306f*r,.313f*r,whitegold);
            for(int s=-1;s<=1;s+=2)
            {
                var elbow=p+V(s*.375f,.79f,0)*r;
                b.Pole(p+V(s*.12f,.93f,0)*r,elbow,.028f*r,.03f*r,c,6);
                b.Pole(elbow,p+V(s*.23f,.51f,0)*r,.03f*r,.028f*r,c,6);
            }
        }

        void Masonry(float x,float z,float length,float height,bool along,Color tone)
        {
            var rise=V(0,height*.5f-15,0);
            var size=along?V(.91f,height,length):V(length,height,.91f);
            var origin=V(x,0,z);
            Box(origin+rise,size.x,size.y,size.z,umber,true);
            var run=along?Vector3.forward:Vector3.right;
            int rows=CeilToInt(height/.85f);
            for(int j=0;j<rows;j++)
            {
                int pieces=CeilToInt(length/2.12f)+j%2;
                var w=length/pieces;
                for(int i=0;i<pieces;i++)
                {
                    var pos=origin+run*((i+.5f)*w-length*.5f)+V(0,(j+.5f)*height/rows-15,0);
                    float r=Pick(.958f,1.047f);
                    Box(pos,along?r:w-.026f,height/rows-.027f,along?w-.026f:r,tone*Pick(.87f,1.14f));
                }
            }
        }

        void SunShaft()
        {
            // Recessed pilot stones hold the lintel up to the south casing.
            for(int s=-1;s<=1;s+=2)
            {
                if(s>0)Box(V(620+s*10,14.4f,499),10.2f,15.8f,4.3f,sandstone,true);
                else
                {
                    Box(V(610,16.15f,499),10.2f,12.52f,4.3f,sandstone,true);
                    Box(V(606.7f,8.51f,499),3.41f,3.21f,4.3f,stone,true);
                    Box(V(613.25f,8.51f,499),3.18f,3.21f,4.3f,stone,true);
                }
                Box(V(620+s*10,21.8f,499),10.41f,.61f,4.95f,limestone,true);
                Box(V(620+s*5,9.41f,502),2.1f,5.72f,8.1f,limestone,true);
                for(int j=0;j<7;j++)Box(V(620+s*5.41f,7.61f+1.64f*j,496.76f),.53f,.88f,.14f,lapis);
            }
            Box(V(620,16.45f,502),12,10.21f,10,sandstone,true);
            Box(V(620,18.25f,506),13,3.1f,9.6f,loam,true);
            Wings(V(620,14.9f,496.81f),1.21f);
            Box(V(620,6.68f,501),9,.72f,10.12f,limestone,true);
            for(int side=-1;side<=1;side+=2)
            {
                Box(V(620+side*3.19f,9.27f,503.8f),.69f,5.21f,6.16f,ochre,true);
                for(int j=0;j<5;j++)
                {
                    var p=V(620+side*3.33f,7.53f+j*.884f,500.62f);
                    Box(p,1.14f,.847f,.37f,j%2==1?stone:limestone);
                    Coin(p+V(0,0,-.2f),.224f,.033f,j%2==1?lapis:ochre);
                }
            }
            // Continuous collision ramp beneath the worn visual nosings.
            // Plaster disappears as the shaft enters darker bedrock.
            var foot=V(620,7.04f,506);
            var dir=V(0,-22.04f,55);
            var slope=Quaternion.LookRotation(dir);
            var up=slope*Vector3.up;
            void Ramp(float off,float width,Color tone)
            {
                var p=foot+dir*.5f+V(off,0,0);
                Block(parent,p-up*.3f,V(width,.61f,dir.magnitude+.12f),slope);
                b.Box(p-up*.4f,V(width,.67f,dir.magnitude+.12f),tone,slope);
                b.Box(p+up*4.03f,V(width+.84f,.95f,dir.magnitude+2.89f),loam,slope);
                Block(parent,p+up*4.03f,V(width+.84f,.95f,dir.magnitude+2.89f),slope);
                for(int k=0;k<100;k++)
                {
                    var at=foot+dir*((k+.5f)/100)+V(off,0,0);
                    Box(at-V(0,.136f,0),width,.351f,.55f,tone*Pick(.73f,1.08f));
                    if(k%5==0)Box(at+V(0,.041f,.07f),width,.017f,.082f,sun);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var wall=at+V((width*.5f-.21f)*s,0,0);
                        if(k%5==0)
                        {
                            var plate=wall+V(-s*.44f,.92f,0);
                            b.Box(plate,V(.041f,.062f,.413f),sun,Quaternion.Euler(-28,0,0));
                            b.Box(plate+V(0,-.15f,0),V(.041f,.062f,.413f),sun,Quaternion.Euler(28,0,0));
                        }
                        if(width>4 && k%16==8){
                            // A broken rhythm of black lintels and paired
                            // bronze oil lamps follows the descending floor.
                            var jamb=at+V(s*2.302f,1.83f,0);
                            b.Box(jamb,V(.245f,4.29f,.41f),loam,slope);
                            b.Box(jamb+V(-s*.058f,.73f,0),V(.274f,.309f,.48f),lapis,slope);
                            b.Box(jamb+V(-s*.063f,.52f,0),V(.31f,.093f,.533f),sun,slope);
                            if(s<0)b.Box(at+up*3.417f,V(4.86f,.326f,.57f),basalt,slope);
                            var wick=at+V(s*1.956f,1.789f,0);
                            b.Pole(wick+V(s*.37f,-.493f,0),wick-Vector3.up*.126f,.064f,.091f,bronze,8);
                            b.Pole(wick-Vector3.up*.181f,wick,.093f,.239f,bronze,10);
                            b.Pole(wick,wick+Vector3.up*.042f,.239f,.236f,sun,10);
                            b.Pole(wick,wick+V(-s*.046f,.306f,.021f),.073f,.008f,whitegold,7,sun);
                        }
                        if(k%4!=0)continue;
                        for(int n=0;n<5;n++)
                        {
                            var block=wall+V(0,.45f+.81f*n,1);
                            // Keep the original scenery seed for the rest of the coast.
                            if(width<4)b.Box(block,V(.763f,.79f,2.29f),limestone*(.78f+.11f*Sin(k+13*n+s)),slope);
                            else b.Box(block,V(Pick(.69f,.81f),.79f,2.29f),limestone*Pick(.66f,.89f),slope);
                        }
                    }
                }
                for(int s=-1;s<=1;s+=2)
                {
                    var wall=p+up*1.57f+V((width*.5f)*s,0,0);
                    b.Box(wall,V(.98f,5.22f,dir.magnitude+2.83f),umber,slope);
                    Block(parent,wall,V(1.09f,5.22f,dir.magnitude+2.83f),slope);
                }
            }
            Ramp(0,6,sandstone);
            // The guards dug their own escape along the parallel shaft.
            Ramp(-10,3.8f,stone);
            // Both passages are sealed all the way to the first ramp stone.
            Throat(610,1.36f,2.84f);
            Throat(620,2.48f,4.34f);
            Batch("Descending paths");
            Box(V(610,8.42f,499),3.48f,3.67f,.41f,ink);
            for(int k=-4;k<=4;k++)Box(V(610+k*.33f,8.51f,498.75f),.084f,2.96f,.12f,bronze);
            escape=Batch("Guard bolt",false);
            escape.gameObject.AddComponent<BoxCollider>().center=V(610,8.42f,499);
            escape.GetComponent<BoxCollider>().size=V(3.48f,3.67f,.44f);
            Box(V(610,6.68f,501),4.2f,.72f,10.2f,loam,true);
            // Cut the underground passage into a pillared landing, with
            // an open side gallery and separate guard cells on the east.
            Box(V(619,-15.63f,582),72,1.26f,52,stone,true);
            Box(V(619,-7.39f,582),72,1.4f,52,umber,true);
            Masonry(601,607,34,8,false,basalt);
            Masonry(638,607,32,8,false,basalt);
            Box(V(620,-9.08f,607),4.12f,4.21f,1.08f,basalt,true);
            Masonry(584,582,50,8,true,ochre);
            Masonry(654,582,50,8,true,ochre);
            Masonry(596,559,24,8,false,stone);
            Masonry(615,559,6,8,false,stone);
            Masonry(638,559,32,8,false,stone);
            Masonry(604,563.5f,9,8,true,loam);
            Masonry(604,591,31,8,true,loam);
            for(int s=-1;s<=1;s+=2)
            {
                // Keep the western jamb clear of the guard return ramp at x=610.
                Masonry(s<0?612:630,563.5f,9,8,true,stone);
                Masonry(620+10*s,591,31,8,true,stone);
                for(int j=0;j<7;j++)
                {
                    var p=V(620+s*7.34f,-15,565.53f+5.8f*j);
                    Pillar(p,6.7f,.86f,.6f,lapis,14);
                    Pillar(p+V(0,6.2f,0),.89f,.64f,1.5f,limestone,14);
                    for(int k=0;k<4;k++)Pillar(p+V(0,.92f+1.49f*k,0),.079f,.89f-.044f*k,.91f-.044f*k,whitegold,14);
                    Block(parent,p+V(0,3.4f,0),V(1.56f,6.8f,1.56f));
                    for(int k=0;k<3;k++)Box(p+V(-s*.72f,1.94f+1.16f*k,0),.21f,.58f,.49f,sun);
                }
                Box(V(620+s*2.67f,-14.985f,581),.18f,.038f,39,whitegold);
                Box(V(620+s*5,-14.984f,581),.24f,.038f,39,lapis);
            }
            // A pitched, corbelled ceiling frames the last of the daylight.
            for(int j=0;j<5;j++)
            for(int side=-1;side<=1;side+=2)
            {
                var p=V(620+side*(9.11f-j*1.83f),-10.61f+j*.52f,582.8f);
                Box(p,2.08f,.56f,44.6f,basalt);
                Box(p+V(-side*1.06f,.11f,0),.21f,.15f,44.6f,limestone);
                for(int k=0;k<44;k++)
                {
                    var star=p+V(0,-.29f,k-21.72f);
                    for(int l=0;l<5;l++)
                        b.Pole(star,star+Ring(l*2*PI/5)*.24f,.047f,.02f,k%4==0?sun:stone,4);
                }
            }
            for(int i=0;i<89;i++)
            {
                var p=V(620+1.23f*Cos(i*1.37f),-11+1.26f*Sin(i*.83f),553+1.07f*Cos(i*3.21f));
                b.Oval(p,Vector3.one*.018f,whitegold,4,3,0,.93f);
            }
            RoyalRest();
            for(int j=0;j<8;j++)
                Amphora(V(616+j*1.11f,-15,594.52f),1.41f+j%3*.22f,ochre);
            Batch("Vault · processional shaft and royal sarcophagus");
            SideGallery();
            NightRiver();
        }

        void SideGallery()
        {
            for(int n=0;n<7;n++)
            {
                var p=V(586,-15,563+6.37f*n);
                // Family niches. A rounded alabaster mask within a second
                // painted sycamore case; linen crosses at the shoulder.
                Box(p+V(0,2.91f,-2.91f),3.83f,5.82f,.74f,loam,true);
                Box(p+V(0,5.6f,0),4.02f,.77f,5.91f,stone,true);
                Box(p+V(0,.38f,0),3.8f,.76f,4.33f,basalt,true);
                if(n%3==0)
                {
                    Box(p+V(1.54f,3,0),.6f,6,6.1f,sandstone,true);
                    Box(p+V(1.87f,3,0),.12f,1.22f,2.54f,loam);
                    for(int k=-4;k<=4;k++)Box(p+V(1.94f,3,k*.23f),.06f,.91f-.11f*(k%3),.06f,ink);
                    continue;
                }
                var center=p+V(.32f,2.55f,0);
                // Narrow feet, a high broad collar and a separate mask.
                // The woven surface follows the taper around the embalmed body.
                float Radius(float y)=>.239f+.14f*SmoothStep(0,1,InverseLerp(-1.54f,.1f,y))
                    +.094f*Exp(-8*(y-.59f)*(y-.59f))-.158f*SmoothStep(0,1,InverseLerp(.61f,1.15f,y));
                for(int layer=0;layer<3;layer++)
                {
                    float off=(2-layer)*.18f;
                    Vector3 Band(float h,float angle)
                    {
                        float r=Radius(h)+off;
                        return center+V(.48f-off+.31f*Cos(angle),h,(r+.024f*Cos(h*32))*Sin(angle));
                    }
                    for(int k=0;k<30;k++)
                    {
                        float h=-1.65f+k*.093f;
                        for(int q=0;q<9;q++)
                        {
                            float a=q*PI/9-PI/2,d=a+PI/9;
                            var tint=layer==0?lapis:layer==1?(k%3==0?green:ochre):(k%2==0?silk:limestone);
                            b.Face(Band(h,a),Band(h+.09f,a),Band(h+.09f,d),Band(h,d),tint);
                        }
                    }
                }
                for(int side=-1;side<=1;side+=2)
                {
                    var edge=center+V(.68f,.74f,.39f*side);
                    b.Pole(edge,center+V(.82f,-.85f,-.24f*side),.072f,.051f,ochre,7);
                    b.Pole(center+V(.37f,1.33f,.22f*side),edge,.17f,.098f,lapis,10,sun);
                }
                Egg(center+V(.52f,1.186f,0),.24f,.37f,.264f,ochre,15);
                Egg(center+V(.737f,1.126f,0),.071f,.102f,.044f,limestone,9);
                for(int side=-1;side<=1;side+=2)
                {
                    Egg(center+V(.739f,1.24f,.101f*side),.024f,.027f,.057f,ink,9);
                    b.Pole(center+V(.742f,1.26f,.09f*side),center+V(.673f,1.29f,.186f*side),.014f,.011f,ink,5);
                }
                Box(center+V(.725f,1.01f,0),.041f,.026f,.098f,loam);
                Box(center+V(.476f,-1.694f,0),1.14f,.156f,1.28f,loam);
                Amphora(p+V(1.39f,.77f,1.36f),1.2f,ochre);
            }
            for(int k=0;k<5;k++)
            {
                var at=V(644,-15,565+k*9);
                Box(at,17,.23f,8.83f,loam);
                Box(at+V(0,2.32f,-4.31f),18,5.12f,.89f,basalt,true);
                for(int j=-9;j<=9;j++)
                {
                    float z=j*.408f;
                    Pillar(at+V(-9,0,z),5.64f,.052f,.048f,C(0x783d2d),6);
                }
                Block(parent,at+V(-9,2.84f,0),V(.16f,5.62f,8.12f));
                for(int j=0;j<4;j++)Box(at+V(-9,j*1.58f+.25f,0),.115f,.14f,8.38f,basalt);
                for(int j=0;j<30;j++)
                    b.Box(at+V(-6+(j%10)*.147f,1.48f+(j/10)*.46f,-3.829f),V(.047f,.36f,.06f),
                        j%3==0?limestone:ochre,Quaternion.Euler(0,0,j%5==4?72:3));
                var lantern=at+V(-9.41f,2,-3.73f);
                b.Pole(lantern,lantern+V(.64f,.1f,0),.08f,.09f,ink,7);
                Egg(lantern+V(0,-.19f,0),.21f,.31f,.23f,sun);
            }
            Batch("Vault · family niches and repurposed lockup");
        }
    }
}
