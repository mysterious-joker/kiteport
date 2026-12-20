using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        void Elm(BayMesh wood,BayMesh crown,Vector3 p,float height,Color leaf,bool narrow=false)
        {
            p.y-=.48f;
            var fork=p+V(J(-.38f,.38f),.47f*height,J(-.27f,.27f));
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
                crown.Oval(tip,V(.261f,.21f,.22f)*height,leaf*J(.78f,1.1f),8,5,.29f,.74f);
                crown.Oval(tip+d*(height*.117f),V(.17f,.14f,.18f)*height,leaf*J(.89f,1.18f),7,4,.25f,.91f);
            }
        }

        void Quarter()
        {
            var oakwood=new BayMesh();var green=new BayMesh();var craft=new BayMesh();var lamp=new BayMesh();
            foreach(int s in signs)
            {
                // The colours at the gate repeat in the flower garlands above the main street.
                for(int k=0;k<4;k++)
                {
                    float z=-367+12.63f*k;
                    var p=V(5.51f*s,4,z);
                    oakwood.Pole(p,p+Up(4.91f),.137f,.079f,ink,8);
                    lamp.Pole(p+Up(3.7f),p+V(-s*.76f,3.7f,0),.058f,.051f,brass,6);
                    Lantern(lamp,p+V(-s*.76f,3.09f,0));
                    lamp.Oval(p+Up(4.92f),Vector3.one*.149f,glow);
                    if(s<0 || k==0)continue;
                    for(int j=0;j<19;j++)
                    {
                        Vector3 Hang(float u)=>V(-5.5f+11*u,8.87f-.69f*Sin(PI*u),z);
                        var a=Hang(j/19f);
                        var b=Hang((j+1)/19f);
                        craft.Pole(a,b,.018f,.024f,oak,4);
                        var flag=(a+b)*.5f-Up(.41f+.18f*Sin(j*.75f));
                        craft.Face(a,b,flag,flag,j%3==0?brass:j%3==1?cabernet:jade);
                    }
                }
                for(int k=0;k<3;k++)
                {
                    var p=V(5.37f*s,4,-316.42f+7.32f*k);
                    oakwood.Pole(p,p+Up(2.42f),.127f,.112f,ink);
                    Lantern(lamp,p+Up(2.77f));
                }
                foreach(float z in new[]{-322.1f,-313.7f})
                {
                    var p=V(9.5f*s,4,z);
                    var offset=V(0,0,z< -318?-.31f:.31f);
                    oakwood.Box(p+Up(.55f),V(3.96f,.17f,.66f),cider);
                    oakwood.Box(p+Up(.92f)+offset,V(3.94f,.51f,.117f),oak);
                    foreach(int i in signs)
                        oakwood.Box(p+V(1.54f*i,.28f,0),V(.14f,.56f,.51f),ink);
                }
                foreach(float z in new[]{-369.5f,-324.01f,-296.4f})
                {
                    var p=V(s*(z< -340?8.6f:z> -301?25.2f:16.5f),4,z);
                    // Keep the rose window and clock face visible on the walk from the market.
                    if(z== -324.01f)p=V(20.73f*s,4,-320.59f);
                    if(s==1 && z< -354)p.x+=5;
                    if(z< -354)p.z-=1.81f;
                    Elm(oakwood,green,p,z< -354?8.62f:10.8f,s==1?C(0xaac235):C(0xe48262));
                }
                for(int k=0;k<9;k++)
                {
                    float z=-288+6.22f*k;
                    var p=Ground((21.34f+2.18f*Sin(k*.83f))*s,z);
                    Elm(oakwood,green,p,J(8,15),fern*.83f,true);
                }
            }
            // A florist’s handcart, a café terrace and irons holding the book stalls.
            var cart=V(5.16f,4.14f,-346.8f);
            oakwood.Box(cart+Up(.53f),V(1.4f,.35f,1.14f),cider);
            Flowerbox(craft,cart+V(0,.73f,.021f),1.51f,cabernet);
            foreach(int i in signs)Gear(craft,cart+V(0,.33f,.54f*i),.52f,oak);
            for(int i=0;i<3;i++)
            {
                var p=V(24.51f,4,-325+5.87f*i);
                oakwood.Pole(p,p+Up(3.33f),.093f,.071f,oak,8);
                oakwood.Pole(p+Up(.86f),p+Up(1.04f),1.23f,1.23f,cider,14);
                foreach(int s in signs)
                {
                    Cup(craft,p+V(.66f*s,1.04f,.31f*s));
                    oakwood.Pole(p+V(0,0,1.77f*s),p+V(0,.54f,1.77f*s),.39f,.44f,oak,8);
                }
                for(int k=0;k<16;k++)
                {
                    var a=p+Ring(k*PI/8)*2.26f+Up(2.91f);
                    var b=p+Ring((k+1)*PI/8)*2.26f+Up(2.91f);
                    var peak=p+Up(3.65f);
                    craft.Face(a,b,peak,peak,(k+i)%2==0?cabernet:bone);
                }
            }
            oakwood.Finish("Market elms and terrace",town,paint,true);
            green.Finish("Field maples",town,paint);
            lamp.Finish("The lamp lighter",town,warm);
            craft.Finish("The afternoon trade",town,paint);
        }

        void Mill(Vector3 p,int i)
        {
            var f=Frame("Wind mill",p,-64);
            var walls=new BayMesh();var canvas=new BayMesh();
            walls.Pole(V(0,-2,0),V(0,15,0),5.61f,3.52f,bone,16);
            walls.Pole(V(0,14.91f,0),V(0,20,0),5.17f,.011f,cabernet,16);
            walls.Pole(V(0,8,0),V(0,8.69f,0),5.06f,4.97f,oak,16);
            for(int k=0;k<9;k++)walls.Box(Ring(k*2*PI/9)*4.125f+Up(11),V(.91f,2,.39f),ink,Yaw(k*40));
            walls.Finish("Grinding house",f,paint,true);
            canvas.Pole(V(0,0,.53f),V(0,0,-.45f),1.21f,.81f,brass);
            for(int s=0;s<4;s++)
            {
                var q=Quaternion.Euler(0,0,24+90*s);
                canvas.Box(q*Up(6),V(.29f,12.11f,.44f),oak,q);
                canvas.Box(q*V(1,7.64f,0),V(2.07f,8.76f,.1f),bone,q);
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
            var dock=new BayMesh();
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
                else leaves.Oval(p,V(J(.91f,2.7f),J(.71f,1.61f),J(.77f,2.15f)),fern*J(.75f,1.22f),8,5,.25f,.51f);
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
                    Lantern(dock,pt+V(0,1.41f,1.89f*s));
                }
            }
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
                    leaves.Face(a-Up(.2f),a+V(.09f,-.2f,.041f),tip,tip,fern*J(.82f,1.47f));
                    if(k%3==1)leaves.Oval(tip,Vector3.one*.069f,k==4?bone:brass,6,3,.1f,.31f);
                }
            }
            stems.Finish("The fishing steps",town,paint,true);
            dock.Finish("Mooring lamps",town,warm);
            leaves.Finish("The wilder wood",town,paint,false,false);
            fireflies=lights.Finish("Lake fireflies",town,warm,false,false);
            cat=HomeCat();
            cat.position=AureliaCat;
            for(int i=0;i<ducks.Length;i++)ducks[i]=Mallard(i);
        }
    }
}
