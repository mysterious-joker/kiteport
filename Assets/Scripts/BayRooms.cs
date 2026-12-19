using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// Furniture is anchored to its building and culled with the local
// stock. Street-facing walls and physical doors live in BayTown.Joinery.
public sealed class BayRooms : MonoBehaviour
{
    static readonly Color walnut=C(0x56312d), teak=C(0x995039), maple=C(0xd88a48),
        honey=C(0xf5b45b), brass=C(0xffd076), silk=C(0xfff4d7), paper=C(0xffe0aa),
        ink=C(0x293441), jade=C(0x267f75), sage=C(0x6c9b59), leaf=C(0xa7c74d),
        coral=C(0xe95e45), blossom=C(0xffabc1), china=C(0x5fc0bc), sky=C(0x95e6fc);
    static readonly Color[] swatches={coral, jade, C(0x335575), C(0x984860), C(0xb75829),
        C(0x367e9d), C(0x42775a), C(0x1d465b), C(0x485384)};
    static readonly Color[] goods={maple,coral,jade,china,honey,blossom,C(0xa63b42),C(0x456090)};

    int room;
    Color accent;
    BayMesh art;
    Mesh furnishings;
    void OnDestroy()
    {
        if(furnishings)Destroy(furnishings);
    }

    public void Furnish(int index,Material paint)
    {
        room=index;
        accent=swatches[index];
        art=new BayMesh();
        Lantern(V(-2.35f,index==7?4.39f:2.877f,1.014f));
        Lantern(V(2.35f,index==7?4.39f:2.877f,1.014f));
        if(index!=7)HarbourPrint(index);
        if(index<5) Store();
        else if(index<=6) Home();
        else if(index==7) Museum();
        else Bath();
        furnishings=art.Finish("Furnishings",transform,paint).GetComponent<MeshFilter>().sharedMesh;
        art=null;
    }

    void Solid(Vector3 center,Vector3 size) => BayIsland.Block(transform,center,size);
    void Box(Vector3 p,float x,float y,float z,Color c) => art.Box(p,V(x,y,z),c);
    void Egg(Vector3 p,float x,float y,float z,Color c,int sides=9) =>
        art.Oval(p,V(x,y,z),c,sides,sides/2+1);
    void Vase(Vector3 p,float h,float r,float upper,Color c,int sides=12) =>
        art.Pole(p,p+Vector3.up*h,r,upper,c,sides);

    void Lantern(Vector3 p)
    {
        art.Pole(p,V(p.x,4.68f,4.91f),.037f,.038f,walnut,6);
        Egg(p,.32f,.43f,.32f,C(0xffda76),14);
        for(int s=-1;s<=1;s+=2)
        {
            Vase(p+Vector3.up*(s*.39f-.034f),.068f,.2f,.2f,walnut);
            Vase(p+Vector3.up*(s*.22f),.024f,.28f,.28f,coral);
        }
        Vase(p-Vector3.up*.61f,.17f,.072f,.03f,coral);
    }

    // A framed, woven rug with a compass rose.
    void Carpet()
    {
        var p=V(0,.012f,-.77f);
        Box(p,4.9f,.02f,4.61f,accent);
        Box(p+Vector3.up*.014f,4.66f,.014f,4.37f,brass);
        Box(p+Vector3.up*.024f,4.55f,.011f,4.26f,accent*.76f);
        Vase(p+Vector3.up*.031f,.01f,.92f,.92f,brass,32);
        Vase(p+Vector3.up*.044f,.01f,.87f,.87f,accent,32);
        for(int i=0;i<8;i++)
        {
            var d=Ring(i*PI/4);
            var a=p+Vector3.up*.056f;
            var w=Vector3.Cross(d,Vector3.up)*.16f;
            art.Face(a+w,a+d*(i%2==0?1.15f:.74f),a-w,a,i%2==0?silk:honey);
        }
        Vase(p+Vector3.up*.063f,.016f,.18f,.18f,accent,12);
        // Feet rest on the carpet instead of sinking into the decoration.
        Solid(V(0,.016f,p.z),V(4.9f,.032f,4.61f));
    }

    // The local print studio supplies a different woodcut to each address.
    // The fishing boats, tide and sun advance across the series.
    void HarbourPrint(int index)
    {
        var center=V(0,index>=5?2.39f:2.59f,4.99f);
        float width=index==8?7.25f:3.88f;
        float height=index>=5?1.41f:1.028f;
        var skyColor=Color.Lerp(ink,accent,.65f);
        var water=Color.Lerp(jade,ink,.29f);
        Box(center,width+.22f,height+.17f,.12f,walnut);
        Box(center-V(0,0,.06f),width+.097f,height+.074f,.063f,honey);
        Box(center-V(0,0,.113f),width,height,.055f,skyColor);
        Vector3 P(float x,float y,float layer)=>center+V(x*width,y*height,-.15f-layer*.027f);
        var sun=P(.31f-.07f*index,.157f+.055f*Cos(index),0);
        float radius=.146f*width/3.98f;
        Egg(sun,radius/transform.localScale.x,radius,.016f,brass,20);
        for(int layer=0;layer<2;layer++)
        {
            float Ridge(float x)=>-.048f+.089f*Sin(x*16+index+layer*2)
                +.084f*Cos(x*33+layer*3)+.034f*Cos(x*73)-layer*.123f;
            for(int j=0;j<35;j++)
            {
                float x=j/35f-.5f,b=x+1/35f;
                art.Face(P(x,-.312f,1+layer),P(x,Ridge(x),1+layer),
                    P(b,Ridge(b),1+layer),P(b,-.312f,1+layer),layer==0?sage:water);
            }
        }
        Box(P(0,-.364f,3),width,.272f*height,.031f,ink);
        for(int j=0;j<22;j++)
            Box(P(.39f*Sin(j*6.019f+index),-.364f+.101f*Cos(j*7.218f),4),.069f+.217f*Abs(Sin(j)),.012f,.013f,j%4==0?honey:china);
        float x0=-.29f+.065f*index;
        art.Face(P(x0-.084f,-.17f,5),P(x0-.012f,.13f,5),P(x0,-.17f,5),P(x0,-.17f,5),silk);
        art.Face(P(x0+.007f,-.17f,5),P(x0+.011f,.056f,5),P(x0+.061f,-.17f,5),P(x0+.061f,-.17f,5),honey);
        Box(P(x0,-.224f,5),width*.201f,.083f,.017f,coral);
        for(int s=-1;s<=1;s+=2)
        {
            var pin=P(s*.463f,.419f,5);
            Egg(pin,.038f,.026f,.038f,brass);
        }
    }

    void Store()
    {
        Carpet();
        // The central counter leaves a clear walk on both sides.
        var p=V(0,0,2.29f);
        Solid(p+Vector3.up*.5f,V(5.06f,1,.88f));
        Box(p+Vector3.up*.49f,4.94f,.95f,.74f,accent);
        Box(p+Vector3.up*.085f,5,.17f,.81f,walnut);
        for(int i=-3;i<=3;i++)
        {
            var panel=p+V(i*.685f,.49f,-.38f);
            Box(panel,.63f,.57f,.051f,maple);
            Box(panel-Vector3.forward*.031f,.54f,.48f,.04f,accent*1.13f);
            art.Box(panel-Vector3.forward*.062f,V(.14f,.14f,.04f),brass,Quaternion.Euler(0,0,45));
        }
        Box(p+Vector3.up*.86f,5.02f,.074f,.85f,brass);
        Box(p+Vector3.up*.95f,5.09f,.12f,.89f,walnut);
        Box(p+Vector3.up*1.024f,5.11f,.058f,.91f,maple);

        // Brass register with a small till display, keys and coin drawer.
        var till=p+V(1.74f,1.053f,.02f);
        Box(till+V(0,.095f,0),.61f,.19f,.49f,walnut);
        Box(till+V(0,.27f,.09f),.59f,.31f,.31f,jade);
        Box(till+V(0,.363f,-.076f),.44f,.117f,.04f,brass);
        Box(till+V(0,.365f,-.1f),.38f,.078f,.025f,ink);
        for(int k=0;k<5;k++)
            Vase(till+V((k-2)*.092f,.19f,-.145f),.066f,.03f,.042f,silk,8);
        Vase(till+V(-.61f,0,-.09f),.05f,.16f,.16f,walnut);
        Egg(till+V(-.61f,.066f,-.09f),.14f,.11f,.14f,brass);
        Egg(till+V(-.61f,.174f,-.09f),.04f,.04f,.04f,walnut);
        if(room==0) BreadTray(p+V(-1.45f,1.053f,0));
        if(room==1) Flowers(p+V(-1.68f,1.053f,0),.81f,3);
        if(room==2) Stack(p+V(-1.54f,1.053f,0),5);
        if(room==3) Tea(p+V(-1.54f,1.053f,0));
        if(room==4) Tools(p+V(-1.53f,1.053f,0));

        for(int s=-1;s<=1;s+=2)
        {
            if(room==0 && s<0) Hearth(-3.94f);
            else Shelves(s*3.94f,room);
            var at=V(4.18f*s,0,.13f);
            if(room==3 || room==2 && s>0) Cafe(at);
            else if(room==4) Sofa(at,s>0?jade:coral);
            else
            {
                Table(at,2.19f,1.4f);
                if(room==0)
                {
                    BreadTray(at+V(0,.8f,.26f));
                    for(int j=0;j<4;j++) Cake(at+V(j*.45f-.68f,.8f,-.4f),j);
                }
                if(room==1) for(int i=-1;i<=1;i++) Flowers(at+V(i*.68f,.8f,.18f*Cos(i*3)),i==0?1.1f:.88f,i+1);
                if(room==2) for(int i=-1;i<=1;i++) Stack(at+V(.66f*i,.8f,.12f*i),4+i);
            }
            Flowers(V(s*4.95f,0,-3.4f),1.48f,s+2);
        }
    }

    void Table(Vector3 p,float w,float d)
    {
        Box(p+Vector3.up*.732f,w,.136f,d,maple);
        Box(p+Vector3.up*.62f,w-.06f,.102f,d-.06f,teak);
        for(int s=-1;s<=1;s+=2)
            for(int j=-1;j<=1;j+=2)
                Vase(p+V(s*(.5f*w-.16f),0,j*(.5f*d-.16f)),.67f,.064f,.106f,walnut,7);
        Solid(p+Vector3.up*.4f,V(w,.8f,d));
    }

    void Shelves(float x,int contents)
    {
        var p=V(x,0,4.31f);
        bool books=contents==2;
        var wood=books?teak:maple;
        var inside=Color.Lerp(walnut,accent,.21f);
        Solid(p+Vector3.up*1.6f,V(3.16f,3.2f,.91f));
        Box(p+V(0,1.58f,.36f),3.01f,3.15f,.16f,inside);
        Box(p+Vector3.up*.34f,3.12f,.68f,.86f,teak);
        for(int s=-1;s<=1;s+=2)
        {
            Box(p+V(s*1.5f,1.57f,0),.13f,3.14f,.91f,wood);
            Box(p+V(s*.71f,.36f,-.45f),1.32f,.47f,.052f,accent);
            Egg(p+V(s*.19f,.38f,-.51f),.058f,.058f,.058f,brass);
        }
        int rows=books?4:3;
        for(int i=0;i<=rows;i++)
        {
            float y=.71f+i*2.43f/rows;
            var shelf=p+Vector3.up*y;
            Box(shelf,3.18f,.117f,.94f,wood);
            if(i==rows) break;
            var basePoint=shelf+Vector3.up*.059f;
            if(books)
            {
                for(int j=0;j<16;j++)
                {
                    float h=.3f+.21f*Abs(Sin(i*4.61f+j*2.58f));
                    var b=basePoint+V((j-7.5f)*.172f,0,-.11f);
                    Box(b+Vector3.up*h*.5f,.164f,h,.58f,goods[(j*5+i*3)%8]);
                    Box(b+V(0,h*.77f,-.3f),.13f,.044f,.018f,paper);
                    Box(b+V(0,.065f,-.3f),.16f,.022f,.018f,brass);
                }
            }
            else if(contents==1)
            {
                for(int j=-1;j<=1;j++) Flowers(basePoint+Vector3.right*j*.86f,.62f,i+j+1);
            }
            else if(contents==0 && i==0) BreadTray(basePoint);
            else if(contents==4 && i==1) Tools(basePoint);
            else for(int j=-2;j<=2;j++)
            {
                var b=basePoint+Vector3.right*j*.54f;
                float h=.28f+.24f*Abs(Cos(j*4.3f+i));
                var glaze=goods[(j+2+i*2+contents)%8];
                Vase(b,h,.155f,.19f,glaze);
                Vase(b+Vector3.up*h,.072f,.21f,.21f,brass);
                Box(b+V(0,h*.51f,-.17f),.214f,.109f,.022f,silk);
                Egg(b+V(0,h+.082f,0),.055f,.06f,.055f,teak);
            }
        }
        Box(p+Vector3.up*3.24f,3.34f,.12f,1,walnut);
        for(int i=0;i<2;i++)
            Flowers(p+V(i==0?-1.13f:1.13f,3.3f,0),.78f,i);
    }

    void BreadTray(Vector3 p)
    {
        Box(p+Vector3.up*.042f,1.82f,.084f,.74f,teak);
        Box(p+Vector3.up*.091f,1.74f,.018f,.67f,silk);
        for(int i=-1;i<=1;i++)
        {
            var q=p+V(i*.55f,.2f,0);
            Egg(q,.253f,.145f,.286f,C(0xe8913c),12);
            for(int k=-1;k<=1;k++)
                art.Box(q+V(0,.141f-.016f*Abs(k),k*.12f),V(.23f,.015f,.043f),paper,Yaw(-19));
        }
    }
    void Cake(Vector3 p,int type)
    {
        Vase(p,.038f,.18f,.21f,silk);
        Vase(p+Vector3.up*.04f,.138f,.144f,.154f,type%2==0?honey:walnut);
        Vase(p+Vector3.up*.18f,.052f,.155f,.155f,type%2==0?blossom:silk);
        Egg(p+Vector3.up*.26f,.056f,.069f,.054f,coral);
    }
    void Stack(Vector3 p,int count)
    {
        for(int i=0;i<count;i++)
        {
            var rot=Yaw(8*Sin(i*8.72f));
            var b=p+V(0,.063f+i*.126f,0);
            art.Box(b,V(.54f,.122f,.44f),goods[(i+count)%8],rot);
            art.Box(b+rot*V(0,0,-.013f),V(.51f,.075f,.443f),silk,rot);
        }
    }
    void Flowers(Vector3 p,float size,int tint)
    {
        Vase(p,.32f*size,.155f*size,.231f*size,tint%2==0?coral:jade);
        Vase(p+Vector3.up*.29f*size,.078f*size,.248f*size,.247f*size,paper);
        for(int i=0;i<8;i++)
        {
            Vector3 d=Ring(2.4f*i);
            var stem=p+Vector3.up*.33f*size;
            var tip=stem+(d*(i==0?0:.27f)+Vector3.up*(.3f+.11f*Cos(i*2.66f)))*size;
            art.Pole(stem,tip,.019f*size,.012f*size,sage,5);
            art.Oval(stem+(d*.25f+Vector3.up*.117f)*size,V(.132f,.158f,.127f)*size,i%2==0?leaf:sage,7,4);
            Color petal=(tint+i)%3==0?silk:(tint+i)%3==1?blossom:coral;
            art.Oval(tip,Vector3.one*.093f*size,petal,8,4,.17f);
            art.Oval(tip+V(0,.047f,-.071f)*size,Vector3.one*.044f*size,brass,6,4);
        }
    }

    void Tea(Vector3 p)
    {
        Box(p+Vector3.up*.022f,1.18f,.044f,.69f,walnut);
        var kettle=p+V(.19f,.24f,.03f);
        Egg(kettle,.214f,.211f,.21f,china,12);
        art.Pole(kettle,kettle+V(-.364f,.159f,0),.105f,.041f,china);
        Vase(kettle+Vector3.up*.164f,.045f,.148f,.091f,silk);
        Egg(kettle+Vector3.up*.246f,.047f,.047f,.047f,brass);
        for(int i=0;i<10;i++)
        {
            Vector3 Rim(float t)=>kettle+V(.206f+.134f*Sin(t*PI/10),.125f*Cos(t*PI/10),0);
            art.Pole(Rim(i),Rim(i+1),.028f,.028f,china,6);
        }
        for(int s=-1;s<=1;s+=2)
        {
            var cup=p+V(-.336f,.044f,s*.167f);
            Vase(cup,.126f,.07f,.101f,silk);
            Vase(cup+Vector3.up*.126f,.006f,.081f,.081f,teak);
        }
    }

    void Tools(Vector3 p)
    {
        Box(p+Vector3.up*.146f,1.07f,.285f,.39f,accent);
        Box(p+Vector3.up*.281f,1,.027f,.32f,walnut);
        for(int s=-1;s<=1;s+=2)
            Box(p+V(.482f*s,.35f,0),.08f,.39f,.34f,maple);
        art.Pole(p+V(-.48f,.51f,0),p+V(.48f,.51f,0),.05f,.05f,maple);
        art.Pole(p+V(.15f,.25f,-.1f),p+V(.25f,.59f,-.1f),.041f,.042f,teak);
        art.Box(p+V(.25f,.59f,-.1f),V(.31f,.13f,.113f),ink,Quaternion.Euler(0,0,-17));
        for(int i=0;i<3;i++)
            art.Pole(p+V(-.35f+.1f*i,.28f,-.08f),p+V(-.43f+.15f*i,.45f+.06f*i,-.08f),.023f,.023f,brass);
    }

    void Cafe(Vector3 p)
    {
        Table(p,1.65f,1.35f);
        Tea(p+Vector3.up*.8f);
        for(int i=-1;i<=1;i+=2)
        {
            var foot=p+Vector3.forward*i*1.17f;
            Vase(foot,.43f,.19f,.24f,teak);
            Vase(foot+Vector3.up*.41f,.084f,.35f,.35f,maple);
            Egg(foot+Vector3.up*.51f,.336f,.085f,.336f,accent);
            Solid(foot+Vector3.up*.27f,V(.65f,.54f,.65f));
        }
    }

    void Sofa(Vector3 p,Color upholstery)
    {
        Solid(p+Vector3.up*.49f,V(2.36f,.99f,1.14f));
        Box(p+Vector3.up*.18f,2.33f,.29f,1.05f,walnut);
        Box(p+V(0,.71f,.39f),2.15f,.91f,.33f,upholstery);
        for(int i=-1;i<=1;i+=2)
        {
            Egg(p+V(.47f*i,.42f,-.11f),.58f,.19f,.53f,upholstery*1.23f);
            Egg(p+V(.49f*i,.82f,.22f),.52f,.41f,.2f,upholstery*1.17f);
            Box(p+V(1.06f*i,.47f,0),.25f,.53f,1.02f,upholstery);
            art.Box(p+V(.72f*i,.79f,-.11f),V(.47f,.49f,.18f),i==1?honey:silk,Quaternion.Euler(-15,0,15*i));
        }
    }

    void Hearth(float x)
    {
        var p=V(x,0,4.12f);
        Solid(p+Vector3.up*1.2f,V(2.83f,2.4f,1.56f));
        Box(p+V(0,3,.31f),2.1f,3.5f,.96f,teak);
        Box(p+Vector3.up*1.08f,2.63f,2.16f,1.28f,coral*.86f);
        Box(p+V(0,1.02f,-.66f),1.73f,1.52f,.12f,walnut);
        Box(p+V(0,1.02f,-.733f),1.45f,1.29f,.06f,ink);
        for(int i=-1;i<=1;i+=2)
            for(int k=0;k<6;k++)
                Box(p+V(i*1.08f,.2f+.33f*k,-.67f),.42f,.302f,.155f,(k%2==0?maple:teak));
        for(int i=-3;i<=3;i++)
        {
            float h=.54f+.24f*Sin(i*2.36f);
            var flame=p+V(i*.186f,.35f,-.79f);
            Vase(flame,h,.182f,.005f,coral,7);
            Vase(flame-Vector3.forward*.085f,h*.79f,.119f,.005f,brass,6);
        }
        Box(p+V(0,.15f,-.48f),2.73f,.31f,1.31f,teak);
        Box(p+Vector3.up*2.17f,2.89f,.21f,1.7f,walnut);
        Flowers(p+V(.89f,2.275f,-.43f),1,1);
        var clock=p+V(0,3.28f,-.23f);
        art.Pole(clock,clock-Vector3.forward*.12f,.61f,.61f,brass,24);
        art.Pole(clock-Vector3.forward*.13f,clock-Vector3.forward*.18f,.538f,.538f,silk,24);
        clock-=Vector3.forward*.19f;
        art.Pole(clock,clock+V(-.1f,.39f,0),.035f,.024f,ink);
        art.Pole(clock,clock+V(.23f,.12f,0),.035f,.024f,ink);
    }

    public void LodgeInterior(int index,Material paint)
    {
        room=index;
        accent=swatches[room];
        art=new BayMesh();
        Home();
        Lantern(V(-2.2f,3.51f,2.32f));
        Lantern(V(2.2f,3.51f,2.32f));
        furnishings=art.Finish("Winterglass • furnishings",transform,paint).GetComponent<MeshFilter>().sharedMesh;
        art=null;
    }

    void Home()
    {
        Carpet();
        var bed=V(0,0,3.07f);
        Solid(bed+Vector3.up*.448f,V(2.82f,.896f,2.55f));
        Box(bed+Vector3.up*.29f,2.81f,.5f,2.59f,teak);
        Box(bed+V(0,.67f,1.22f),2.8f,1.31f,.16f,maple);
        Box(bed+Vector3.up*.61f,2.67f,.34f,2.45f,silk);
        Box(bed+V(0,.77f,-.36f),2.7f,.31f,1.77f,accent);
        for(int k=0;k<3;k++)
            Box(bed+V(0,.93f,.31f-k*.094f),2.7f,.021f,.053f,silk);
        for(int s=-1;s<=1;s+=2)
        {
            Egg(bed+V(s*.61f,.87f,.81f),.57f,.177f,.345f,silk,14);
            Vase(bed+V(s*1.33f,0,1.21f),1.28f,.09f,.09f,teak);
            Egg(bed+V(s*1.33f,1.31f,1.21f),.13f,.13f,.13f,honey);
            Flowers(V(s*5.05f,0,-3.21f),1.37f,s+2);
        }
        if(room==6) Hearth(-3.93f);
        else Shelves(-3.93f,3);
        Shelves(3.93f,2);
        Sofa(V(-4.06f,0,-.25f),accent);
        Cafe(V(4.06f,0,-.25f));
    }

    void Bath()
    {
        var center=V(0,0,3.13f);
        Solid(center+Vector3.up*.46f,V(7.42f,.92f,2.55f));
        // Cypress bath with turned wooden hoops, turquoise ripples and a bamboo spout.
        for(int i=0;i<6;i++)
        {
            Box(center+V(0,.069f+i*.143f,0),7.44f,.134f,2.48f,i%2==0?maple:teak);
        }
        Box(center+Vector3.up*.87f,7.57f,.15f,2.59f,honey);
        Box(center+Vector3.up*.945f,7,.031f,2.04f,C(0x49b4ba));
        for(int i=0;i<32;i++)
        {
            var p=center+V(3*Sin(3.65f*i),.969f,.91f*Cos(i*4.3f));
            Box(p,.18f+.23f*Abs(Sin(i)),.012f,.043f,i%4==0?silk:sky);
        }
        var spout=center+V(2.24f,0,1.38f);
        Vase(spout,2.13f,.12f,.12f,sage);
        art.Pole(spout+V(0,2,.05f),spout+V(0,1.77f,-.94f),.12f,.12f,leaf);
        Vase(spout+V(0,.96f,-.93f),.79f,.085f,.071f,sky);
        for(int s=-1;s<=1;s+=2)
        {
            Flowers(V(4.98f*s,0,3.5f),2.36f,2);
            var bench=V(4.41f*s,0,-.14f);
            Table(bench,1.8f,1.08f);
            for(int j=0;j<4;j++)
            {
                Box(bench+V(.32f,.88f+j*.151f,0),.71f,.143f,.62f,j==1?china:silk);
                Box(bench+V(.51f,.88f+j*.151f,-.314f),.047f,.14f,.02f,accent);
            }
            Vase(bench+V(-.48f,.8f,0),.37f,.246f,.29f,maple);
            Vase(bench+V(-.48f,1.164f,0),.018f,.242f,.242f,walnut);
            Box(V(s*2.58f,.014f,-.61f),4.96f,.028f,3.67f,accent);
            Box(V(s*2.58f,.032f,-.61f),4.77f,.016f,3.53f,C(0xf1d592));
            for(int i=0;i<24;i++)
                Box(V(s*2.58f,.044f,-2.29f+i*.145f),4.77f,.008f,.024f,C(0xd1af72));
        }
    }

    void Museum()
    {
        Carpet();
        var p=V(0,0,3.02f);
        Box(p+Vector3.up*.23f,8.8f,.46f,2.46f,walnut);
        Box(p+Vector3.up*.47f,8.93f,.14f,2.56f,brass);
        Box(p+Vector3.up*.57f,8.82f,.104f,2.49f,accent);
        Box(p+V(0,.26f,-1.25f),1.13f,.21f,.08f,brass);
        Solid(p+Vector3.up*1.61f,V(8.93f,3.22f,2.56f));
        var bone=C(0xffedc4);
        void Joint(Vector3 q,float r) => Egg(p+q,r,r,r,bone,8);
        void Femur(Vector3 a,Vector3 b,float r)
        {
            art.Pole(p+a,p+b,.79f*r,.67f*r,bone,8);
            Joint(a,r);
        }
        // Longneck skeleton. A tapering string of vertebrae, curved ribs and
        // four articulated legs surround the central mounting rods.
        Vector3 Spine(float t)
        {
            float x=-4.12f+7.64f*t;
            float y=1.18f+1.02f*SmoothStep(0,1,InverseLerp(.03f,.45f,t))
                        +1.78f*SmoothStep(0,1,InverseLerp(.72f,1,t));
            return V(x,y,.17f*Sin(t*6.3f));
        }
        for(int i=0;i<47;i++)
        {
            var a=Spine(i/47f);
            var b=Spine((i+1)/47f);
            float r=.04f+.078f*SmoothStep(0,1,InverseLerp(0,.39f,i/47f));
            Femur(a,b,r);
            if(i<14 || i>36)continue;
            art.Pole(p+a,p+a+V(-.05f,.2f,.01f),.065f,.024f,bone,6);
        }
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<11;i++)
            {
                var a=Spine((21+i)/47f);
                float extent=.44f+.55f*Sin(PI*i/10);
                var b=a+V(-.07f,-.32f*extent,s*.47f*extent);
                var c=a+V(-.1f,-.73f*extent,s*.41f*extent);
                var d=a+V(-.03f,-.96f*extent,s*.054f*extent);
                art.Pole(p+a,p+b,.04f,.047f,bone);
                art.Pole(p+b,p+c,.047f,.039f,bone);
                art.Pole(p+c,p+d,.039f,.022f,bone);
            }
            for(int f=-1;f<=1;f+=2)
            {
                var hip=V(.16f+f*1.02f,2.07f,s*.39f);
                var knee=hip+V(-f*.16f,-.69f,s*.12f);
                var heel=knee+V(.22f*f+.1f*s,-.61f,0);
                Femur(hip,hip-Vector3.forward*s*.44f,.167f);
                Femur(hip,knee,.17f); Femur(knee,heel,.123f);
                Joint(heel,.123f);
                for(int j=-1;j<=1;j++)
                    Egg(p+heel+V(.09f,-.089f,j*.097f),.14f,.071f,.061f,bone);
            }
        }
        var head=p+Spine(1);
        Egg(head,.32f,.246f,.247f,bone,14);
        Egg(head+V(.28f,-.054f,0),.26f,.145f,.176f,bone,12);
        Egg(head+V(.04f,.05f,-.222f),.119f,.111f,.045f,walnut);
        Egg(head+V(.417f,-.052f,-.115f),.049f,.046f,.039f,walnut);
        art.Pole(head+V(-.02f,-.16f,0),head+V(.46f,-.27f,0),.086f,.036f,bone);
        for(int s=-1;s<=1;s+=2)
        {
            var stand=V(s*4.36f,0,-.97f);
            Vase(stand,.16f,1,1,walnut,16);
            Vase(stand+Vector3.up*.16f,.71f,.72f,.64f,accent,16);
            Vase(stand+Vector3.up*.87f,.124f,.82f,.82f,brass,16);
            Solid(stand+Vector3.up*.76f,V(1.66f,1.52f,1.66f));
            for(int i=0;i<6;i++)
            {
                var shard=stand+Ring(2.42f*i)*(.076f*i)+Vector3.up;
                float h=1.07f-.128f*i;
                Vase(shard,h,.142f,.195f,i%2==0?china:sky,6);
                Vase(shard+Vector3.up*h,.24f,.195f,.003f,silk,6);
            }
        }
    }
}
