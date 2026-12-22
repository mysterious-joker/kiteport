using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        void Elm(BayMesh wood,BayMesh crown,Vector3 p,float height,Color leaf,bool narrow=false,bool hero=false)
        {
            p.y-=.48f;
            var fork=p+V(J(-.38f,.38f),.47f*height,J(-.27f,.27f));
            if(hero){RootFlare(crown,p,fork,height);wood.surface=FinishID.Oak;}
            wood.Pole(p,fork,.066f*height,.032f*height,oak,8,cider);
            if(narrow)
            {
                Needles(crown,p,height,leaf,false,6);
                return;
            }
            for(int i=0;i<5;i++)
            {
                var d=Ring(i*2.39996f+height);
                var tip=fork+(d*J(.13f,.29f)+Up(J(.13f,.41f)))*height;
                wood.Pole(fork-Up(.4f),tip,.027f*height,.009f*height,cider,6);
                if(hero){
                    Maple(crown,fork-Up(.4f),tip,d,height,leaf*J(.766f,.911f),leaf*J(.93f,1.11f),i);
                    continue;
                }
                crown.Oval(tip,V(.261f,.21f,.22f)*height,leaf*J(.78f,1.1f),8,5,.29f,.74f);
                crown.Oval(tip+d*(height*.117f),V(.17f,.14f,.18f)*height,leaf*J(.89f,1.18f),7,4,.25f,.91f);
            }
            wood.surface=FinishID.Auto;
        }

        void Quarter()
        {
            var oakwood=new BayMesh();var green=new BayMesh();var craft=new BayMesh();var lamp=new BayMesh();var glass=new BayMesh();
            foreach(int s in signs)
            {
                // The colours at the gate repeat in the flower garlands above the main street.
                // The bridge post itself carries the pair at the first threshold.
                for(int k=1;k<4;k++)
                {
                    float z=-367+12.63f*k;
                    var p=V(5.51f*s,4,z);
                    oakwood.Pole(p,p+Up(4.91f),.137f,.079f,ink,8);
                    lamp.Pole(p+Up(3.7f),p+V(-s*.76f,3.7f,0),.058f,.051f,brass,6);
                    PostBase(lamp,p,3.69f);
                    StreetLamp(lamp,glass,p+V(-s*.76f,3.09f,0));
                    lamp.Pole(p+Up(3.19f),p+V(-s*.54f,3.69f,0),.038f,.037f,ink,7);
                    lamp.Pole(p+V(-s*.76f,3.566f,0),p+V(-s*.76f,3.73f,0),.034f,.027f,ink);
                    lamp.Oval(p+Up(4.92f),Vector3.one*.149f,glow);
                    if(s<0)continue;
                    for(int j=0;j<19;j++)
                    {
                        Vector3 Hang(float u)=>V(-5.5f+11*u,8.87f-.69f*Sin(PI*u),z);
                        var a=Hang(j/19f);
                        var b=Hang((j+1)/19f);
                        craft.Pole(a,b,.018f,.024f,oak,4);
                        var flag=(a+b)*.5f-Up(.41f+.18f*Sin(j*.75f));
                        Pennant(craft,a,b,flag,j%3==0?brass:j%3==1?cabernet:jade);
                    }
                }
                for(int k=0;k<3;k++)
                {
                    var p=V(5.37f*s,4,-316.42f+7.32f*k);
                    oakwood.Pole(p,p+Up(2.42f),.127f,.112f,ink);
                    PostBase(lamp,p,2.48f);
                    StreetLamp(lamp,glass,p+Up(2.77f));
                }
                foreach(float z in new[]{-322.1f,-313.7f})
                {
                    var p=V(9.5f*s,4,z);
                    Bench(craft,p,z< -318?1:-1);
                }
                foreach(float z in new[]{-369.5f,-324.01f,-296.4f})
                {
                    var p=V(s*(z< -340?8.6f:z> -301?25.2f:16.5f),4,z);
                    // Keep the rose window and clock face visible on the walk from the market.
                    if(z== -324.01f)p=V(20.73f*s,4,-320.59f);
                    if(s==1 && z< -354)p.x+=5;
                    if(s==1 && z== -296.4f)p=V(22.57f,4,-299.9f);
                    if(z< -354)p.z-=1.81f;
                    Elm(oakwood,green,p,z< -354?8.62f:10.8f,s==1?C(0xb3be46):C(0xd57844),false,true);
                }
                for(int k=0;k<9;k++)
                {
                    float z=-288+6.22f*k;
                    var p=Ground((21.34f+2.18f*Sin(k*.83f))*s,z);
                    Elm(oakwood,green,p,J(8,15),fern*.83f,true);
                }
            }
            Yards();
            // A florist’s handcart, a café terrace and irons holding the book stalls.
            var cart=V(5.16f,4.14f,-346.8f);
            oakwood.Box(cart+Up(.53f),V(1.4f,.35f,1.14f),cider);
            Flowerbox(craft,cart+V(0,.73f,.021f),1.51f,cabernet);
            foreach(int i in signs)Gear(craft,cart+V(0,.33f,.54f*i),.52f,oak);
            var terrace=new BayMesh();
            for(int i=0;i<3;i++)
            {
                var p=V(24.51f,i==0?4:4.066f,-325+5.87f*i);
                Bistro(terrace,p,0,false);
                Block(town,p+Up(.4f),V(1.75f,.79f,1.14f));
                foreach(int side in signs)
                    Block(town,p+V(0,.46f,.91f*side),V(.46f,.92f,.46f));
                CafeParasol(terrace,p,i);
            }
            Immutable(terrace.Finish("Outdoor service at Little Spoon",town,paint));
            oakwood.Finish("Market elms and terrace",town,paint,true);
            Immutable(green.Finish("Field maples",town,paint));
            glass.Finish("Square lamps • panes",town,GlassPane,false,false);
            lamp.Finish("The lamp lighter",town,warm);
            craft.Finish("The afternoon trade",town,paint);
        }

        void Mill(Vector3 p,int i)
        {
            var f=Frame("Wind mill",p,-64);
            var walls=new BayMesh();var canvas=new BayMesh();
            walls.surface=FinishID.Plaster;
            walls.Pole(V(0,-2,0),V(0,15,0),5.61f,3.52f,bone,16);
            walls.surface=FinishID.Slate;
            walls.Pole(V(0,14.91f,0),V(0,20,0),5.17f,.011f,cabernet,16);
            walls.surface=FinishID.Oak;
            walls.Pole(V(0,8,0),V(0,8.69f,0),5.06f,4.97f,oak,16);
            for(int k=0;k<9;k++)walls.Box(Ring(k*2*PI/9)*4.125f+Up(11),V(.91f,2,.39f),ink,Yaw(k*40));
            walls.Finish("Grinding house",f,paint,true);
            canvas.Pole(V(0,0,.53f),V(0,0,-.45f),1.21f,.81f,brass);
            for(int s=0;s<4;s++)
            {
                var q=Quaternion.Euler(0,0,24+90*s);
                canvas.surface=FinishID.Oak;
                canvas.Box(q*Up(6),V(.29f,12.11f,.44f),oak,q);
                canvas.surface=FinishID.Linen;
                canvas.Box(q*V(1,7.64f,0),V(2.07f,8.76f,.1f),bone,q);
                canvas.surface=FinishID.Oak;
                canvas.Box(q*V(2,7.64f,0),V(.08f,9.13f,.12f),cider,q);
                for(int k=0;k<9;k++)
                    canvas.Box(q*V(1,3.33f+1.04f*k,0),V(2.16f,.1f,.19f),cider,q);
            }
            mills[i]=canvas.Finish("Cloth sails",f,paint);
            mills[i].localPosition=V(0,13.61f,-5.79f);
        }

        void Lakeside()
        {
            var stems=new BayMesh();var leaves=new BayMesh();var lights=new BayMesh();
            var dock=new BayMesh();var glass=new BayMesh();
            Mill(Ground(-151,-304),0);
            Mill(Ground(-142,-372),1);
            // Hand-set sight lines across the water: the walk to the boat and
            // the gathering place on the shore are clear in both directions.
            for(int j=0;j<95;j++)
            {
                float a=2.4f*j;
                var p=Ground(-103+Cos(a)*J(46,57),-330+Sin(a)*J(59,77));
                if(p.y<2 || Abs(p.z+330)<16 || p.z< -367 && p.x> -82 ||
                    (p-V(-151,4,-304)).sqrMagnitude<225 || (p-V(-142,4,-372)).sqrMagnitude<225)continue;
                if(j%3==1)Elm(stems,leaves,p,J(7,14),j%4==0?C(0xe37f55):fern);
                else{
                    var size=V(J(.91f,2.7f),J(.71f,1.61f),J(.77f,2.15f));
                    var shade=fern*J(.75f,1.22f);
                    if(p.x< -88)leaves.Oval(p,size,shade,8,5,.25f,.51f);
                    else Hazel(dock,p,size,shade,j);
                }
            }
            for(int j=0;j<143;j++)
            {
                float x=J(49,145),z=J(-398,-253);
                if(Abs(x-65)<9 || Abs(z+319)<7 || z< -365 || x<54)continue;
                var p=Ground(x,z);
                if(p.y<1)continue;
                Elm(stems,leaves,p,J(9,22),Color.Lerp(jade,C(0x87ac45),J()),j%4!=0);
            }
            for(int i=0;i<74;i++)
            {
                float z=J(-438,-401);
                var p=Ground((i%2==0?-1:1)*J(11,103),z);
                if(p.x>0 && p.z< -419)continue;
                if(i%3!=1)Elm(stems,leaves,p,J(7,15),Color.Lerp(jade,fern,J()),true);
            }
            for(int j=0;j<23;j++)
            {
                float x=-56-j;
                var pt=V(x,.61f,-330);
                stems.Box(pt-Up(.09f),V(.986f,.18f,4.23f),j%2==0?oak:cider);
                foreach(int s in signs)
                {
                    if(j%5!=0)continue;
                    stems.Pole(pt+V(0,-9,1.89f*s),pt+V(0,1,1.89f*s),.17f,.17f,oak);
                    StreetLamp(dock,glass,pt+V(0,1.36f,1.89f*s));
                }
            }
            Landing(dock);
            Sedges(dock);
            var slope=Quaternion.LookRotation(V(-10,-3.42f,0));
            stems.Box(V(-52.2f,2.15f,-330),V(4.21f,.35f,10.81f),cider,slope);
            for(int i=0;i<431;i++)
            {
                var p=Ground(J(-67,65),J(-402,-288));
                if(p.y<0 || Abs(p.x)<3)continue;
                var q=p+Up(J(.63f,2.23f));
                if(i%3==0)lights.Oval(q,V(.035f,.054f,.036f),glow,5,3,.04f,.75f);
                if(p.y>4 || Abs(p.z+330)<6 || p.x> -45 && p.x<41 && p.z> -369)continue;
                for(int k=0;k<7;k++)
                {
                    var a=p+Ring(2.4f*k)*J(.08f,.41f);
                    var tip=a+V(J(-.18f,.18f),J(.19f,.71f),0);
                    var shade=fern*J(.82f,1.47f);
                    if(p.x< -42 && p.z> -386 && p.z< -291){
                        dock.surface=FinishID.Leaf;
                        dock.Pole(a-Up(.14f),tip,.012f,.007f,shade,4);
                        for(int j=0;j<3;j++){
                            var n=Ring(j*2.4f+k);
                            Blade(dock,a-Up(.066f),n*.218f+Up(.271f+.064f*Sin(i+j)),.039f,shade,.264f,-n+Up(.8f));
                        }
                        if(k%3==1)Floret(dock,tip,V(.44f,.68f,Cos(k)).normalized,.074f,k==4?bone:brass,6,i);
                        dock.surface=FinishID.Auto;
                    }else{
                        leaves.Face(a-Up(.2f),a+V(.09f,-.2f,.041f),tip,tip,shade);
                        if(k%3==1)leaves.Oval(tip,Vector3.one*.069f,k==4?bone:brass,6,3,.1f,.31f);
                    }
                }
            }
            stems.Finish("The fishing steps",town,paint,true);
            glass.Finish("Mooring lights • panes",town,GlassPane,false,false);
            Immutable(dock.Finish("Mooring lamps",town,warm));
            Immutable(leaves.Finish("The wilder wood",town,paint,false,false));
            fireflies=lights.Finish("Lake fireflies",town,warm,false,false);
            cat=HomeCat();
            cat.position=AureliaCat;
            for(int i=0;i<ducks.Length;i++)ducks[i]=Mallard(i);
        }
    }
}
