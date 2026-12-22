using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// Two small trading communities on opposite stretches of the old route.
// Structural work and footings stay in the scene. Only ornaments are range gated.
sealed class CrossingArt
{
    readonly Transform world;
    readonly Material paint,shine;
    BayMesh frame,trim,light,roof;
    static readonly Color gold=C(0xfec058), glint=C(0xffdd96), bone=C(0xffdfbf), cream=C(0xffe6c9),
        leaf=C(0x578d53), oak=C(0x573827), grain=C(0xac6943), dark=C(0x232743), lake=C(0x22bebf),
        pine=C(0x1b5744), mist=C(0x54ffe3), crimson=C(0xb12e46), sky=C(0x2986a1), blue=C(0x165389),
        tile=C(0x0c6878), teal=C(0x239579), plum=C(0x732749), indigo=C(0x112662);
    static readonly int[] sides={-1,1};
    static Vector3 U(float h)=>Vector3.up*h;
    void Block(Vector3 p,Vector3 size,Quaternion q=default,bool floor=false)
    {
        BayIsland.Block(world,p,size,q);
        world.GetChild(world.childCount-1).gameObject.layer=floor?3:6;
    }
    public CrossingArt(Transform parent,Material surface,Material ink){world=parent;paint=surface;shine=ink;}
    public void District(int i,Vector3 p,out GameObject details,out GameObject west,out GameObject east)
    {
        frame=new();trim=new();light=new();roof=new();
        string title=i==0?"Rowanweald":"Saffron Court";
        var a=new BayMesh();var b=new BayMesh();
        if(i==0)Grove(p,a,b);else Court(p,a,b);
        var core=frame.Finish(title,world,paint);
        roof.Finish(title+" roof",core,paint,true).gameObject.layer=6;
        details=trim.Finish(title+" instruments",core,paint,false,false).gameObject;
        if(i==1) BayIsland.SaffronInlays(details.transform,p);
        light.Finish(title+" lanterns",details.transform,shine,false,false).gameObject.layer=6;
        west=a.Finish(title+" west",core,shine,false,false).gameObject;
        east=b.Finish(title+" east",core,shine,false,false).gameObject;
    }

    // Stacked bands with a hand-set profile. Seam vertices follow one curve,
    // allowing woven scallops and pointed ceramic ribs without tears.
    void Shell(Vector3 p,float r,float h,bool tree)
    {
        const int n=64,rows=15;
        Vector3 Cut(int i,int j)
        {
            float t=j/(float)rows,angle=2*PI*i/n,flute=Cos(8*angle);
            float radius=tree?Pow(1-t,1.8f)*(1+.11f*flute):
                Sqrt(1-t*t)*(1+.19f*Sin(t*PI)-.33f*t*t)*(1+.013f*Cos(16*angle));
            float y=tree?t+.115f*flute*(1-t)*(1-t):t;
            return p+Ring(angle)*(r*radius)+U(h*y);
        }
        for(int i=0;i<n;i++)
        {
            bool seam=i%8==0;
            for(int j=0;j<rows;j++)
            {
                Color c=tree?Color.Lerp(pine,teal,j*.062f):Color.Lerp(tile,sky,j*.059f);
                if(!tree && (i%8==4 || j==1 || j==12))c=gold;
                if(!tree && (i+j)%5==0)c=Color.Lerp(c,lake,.49f);
                var left=Cut(i,j);var right=Cut(i+1,j);
                // The upper pole is a triangle, with the last radial edge converging.
                if(j==rows-1)
                {
                    var v=Cut(i,j+1);
                    int start=roof.Point(left,Vector3.up,c);
                    roof.Point(right,Vector3.up,c);roof.Point(v,Vector3.up,c);
                    roof.Tri(start,start+1,start+2);
                }
                else roof.Face(left,right,Cut(i+1,j+1),Cut(i,j+1),c);
                if(j==0)frame.Pole(left,right,r*.024f,r*.024f,tree?grain:gold,5);
                if(seam)frame.Pole(left,Cut(i,j+1),.078f,.063f,tree?grain:cream,5);
            }
            if(seam)
            {
                var tip=Cut(i+4,0);
                trim.Pole(tip,tip-U(.67f),.033f,.017f,gold,5);
                trim.Oval(tip-U(.91f),V(.21f,.31f,.21f),glint,8,4);
                light.Oval(tip-U(.91f),V(.23f,.33f,.23f),glint,7,4);
            }
        }
        var needle=p+U(h);
        frame.Pole(needle-U(.35f),needle+U(2.3f),.23f,.022f,gold);
        frame.Oval(needle+U(.59f),Vector3.one*.338f,gold,10,6);
    }
    void Knot(Vector3 p,float size,Quaternion turn)
    {
        // Trefoil with alternating bands passing above and below one another.
        Vector3 At(float t)
        {
            float a=t*2*PI;
            return p+turn*V(Sin(a)+2*Sin(2*a),Cos(a)-2*Cos(2*a),-.48f*Sin(3*a))*(size*.334f);
        }
        for(int k=0;k<96;k++)trim.Pole(At(k/96f),At((k+1)/96f),.053f*size,.053f*size,gold,5);
        for(int k=0;k<32;k++)
        {
            Vector3 Point(int n)=>p+turn*V(Cos(n*PI/16),Sin(n*PI/16),0)*(size*1.1f);
            trim.Pole(Point(k),Point(k+1),size*.036f,size*.036f,glint,5);
        }
    }
    void Tree(Vector3 p,float h,int seed)
    {
        var trunk=Vector3.right*(Sin(seed*17.3f)*h*.061f);
        var fork=p+trunk+U(.45f*h);
        frame.Pole(p-U(1),fork,h*.071f,h*.036f,oak,9,grain);
        Block(Vector3.Lerp(p,fork,.5f),V(.086f*h,.452f*h,.086f*h),Quaternion.FromToRotation(Vector3.up,fork-p));
        Color crown=seed%4==2?C(0x9da740):seed%7==0?C(0xcf7c31):leaf;
        for(int j=0;j<6;j++)
        {
            var dir=Ring(j*2.4f+seed);
            var knee=p+dir*(h*.112f)+U(h*.041f);
            trim.Pole(p+U(.21f*h),knee,.043f*h,.023f*h,oak,5);
            trim.Pole(knee,p+dir*h*.218f-U(.22f),h*.023f,.087f,grain,5);
            var split=fork+dir*(.145f*h)+U(.092f*h);
            var tip=split+dir*(.07f*h)+U(h*(.132f+.036f*j));
            frame.Pole(fork-U(.53f),split,h*.031f,h*.017f,grain,6);
            frame.Pole(split,tip,h*.017f,h*.009f,grain,5);
            frame.Oval(tip,V(.18f,.117f,.17f)*h,crown*(.86f+.056f*j),9,4,.26f,.58f);
            var leafEnd=tip+dir*h*.091f-U(h*.058f);
            trim.Oval(leafEnd,V(.116f,.099f,.122f)*h,crown*1.14f,7,4,.35f,.74f);
            var cord=leafEnd-U(h*(.12f+.032f*(j%3)));
            trim.Pole(leafEnd,cord,.041f,.019f,pine,4);
            for(int k=0;k<5;k++)trim.Oval(Vector3.Lerp(leafEnd,cord,k*.2f),V(.18f,.32f,.18f),leaf,5,3,.28f,.62f);
            light.Oval(cord,V(.089f,.23f,.089f),j%2==0?glint:mist,6,4);
        }
    }
    void Bower(Vector3 p,float r,float angle,bool hall)
    {
        float h=hall?6.7f:4.72f;
        var q=Yaw(angle);
        Shell(p+U(h),r*1.27f,hall?8.9f:5.26f,true);
        // The first bay is open. Every second bay is a view through the woods.
        for(int i=0;i<8;i++)
        {
            float a=i*PI/4+PI/8;
            Vector3 Dir(float alpha)=>q*V(Sin(alpha),0,-Cos(alpha));
            var v=p+Dir(a)*r;
            var next=p+Dir(a+PI/4)*r;
            var width=(next-v).magnitude;
            var rotation=q*Yaw(-(i+1)*45);
            frame.Pole(v-U(.16f),v+U(h+.59f),.31f,.19f,oak);
            Block(v+U(h*.5f),V(.48f,h,.48f));
            for(int k=0;k<14;k++)
            {
                float a0=k*PI/5,a1=(k+1)*PI/5;
                trim.Pole(v+Ring(a0)*.28f+U(.3f+k*.245f),v+Ring(a1)*.28f+U(.545f+k*.245f),.044f,.034f,gold,5);
            }
            var peak=(v+next)*.5f+U(h-.36f);
            frame.Pole(v+U(h*.55f),peak,.134f,.19f,grain,6);
            frame.Pole(next+U(h*.55f),peak,.134f,.19f,grain,6);
            if(i==7)
            {
                Knot(peak-Dir(a+PI/8)*.03f-U(.91f),hall?1.24f:.75f,q);
                continue;
            }
            if(i==3 || i==1 && hall || i==5 && hall)continue;
            for(int row=0;row<4;row++)
                frame.Box((v+next)*.5f+U(.146f+.316f*row),V(width,.3f,.24f),row==3?grain:oak,rotation);
            Block((v+next)*.5f+U(.62f),V(width,1.24f,.24f),rotation);
            trim.Box((v+next)*.5f+U(1.28f),V(width,.042f,.29f),gold,rotation);
        }
        // Woven rows of wooden flooring, petals, carved centre inlay.
        for(int j=-8;j<=8;j++)
        {
            float x=r*j*.107f;
            float length=2*Sqrt(.8836f*r*r-x*x);
            trim.Box(p+V(x,.016f,0),V(.106f*r,.052f,length),j%3==0?grain:C(0x915135));
        }
        Knot(p+U(.084f),1.02f,Quaternion.Euler(90,0,0));
        var bench=p+q*V(0,.53f,r*.5f);
        trim.Box(bench,V(r*.92f,.11f,1.1f),grain,q);
        Block(bench-U(.23f),V(r*.92f,.57f,1.1f),q);
        foreach(int s in sides)
        {
            trim.Box(bench+q*V(.392f*r*s,-.29f,0),V(.11f,.49f,.85f),oak,q);
            for(int j=0;j<3;j++)
                trim.Box(bench+q*V(s*.82f,.116f+.109f*j,0),V(.42f,.092f,.51f),j==1?bone:teal,q*Yaw(j*12));
        }
    }
    void Grove(Vector3 p,BayMesh west,BayMesh east)
    {
        Bower(p,6.13f,0,true);
        Bower(p+V(-15,0,-13.5f),4.2f,-63,false);
        Bower(p+V(15,0,-16),4.5f,70,false);
        // The eastern bower is now the spring cottage in BayOrchard.Grove.
        // The living frame and the two receiving trees are supplied by
        // CanopyWalk. Keep the evidence and both of its animated routes here.
        foreach(int s in sides)
        {
            var magic=s<0?west:east;
            for(int j=0;j<3;j++)
            for(int k=0;k<32;k++)
            {
                Vector3 Route(float t)=>p+V(s*(2+9*t)+.5f*Sin(j+11*t),.11f+j*.147f+13*t*t*t*Pow(t,4),-8+11*t+.75f*Sin(15*t+j));
                var a=Route(k/32f);var b=Route((k+1)/32f);
                frame.Pole(a,b,.104f,.092f,oak,5);
                magic.Pole(a+U(.077f),b+U(.077f),.082f,.067f,s<0?gold:mist,5);
                if(k%2==0)magic.Oval(a+U(.28f),V(.15f,.27f,.17f),s<0?gold:mist,6,4);
            }
            for(int j=0;j<8;j++)
            {
                var place=p+V(s*(5.8f+.26f*Sin(j)),0,-7.1f-j*3.37f);
                trim.Oval(place,V(1.35f,.28f,1.96f),leaf,9,4,.29f);
                for(int k=0;k<12;k++)
                {
                    var bloom=place+Ring(k*1.9f)*(.37f+.064f*k)+U(.42f+.135f*Cos(k));
                    trim.Pole(bloom-U(.46f),bloom,.032f,.021f,pine,4);
                    trim.Oval(bloom,V(.132f,.075f,.13f),k%3==1?bone:glint,6,3,.25f,.7f);
                }
            }
        }
        var harp=p+V(-1.92f,0,-11);
        frame.Pole(harp,harp+U(.89f),.63f,.44f,grain);
        Block(harp+U(.73f),V(.83f,1.51f,.72f));
        for(int k=0;k<27;k++)
        {
            Vector3 Curve(float a)=>harp+V(.56f*Sin(a)+.2f*Cos(a),1.4f+.851f*Cos(a),0);
            frame.Pole(Curve(k*2*PI/27),Curve((k+1)*2*PI/27),.096f,.072f,k%4==0?gold:grain,7);
        }
        for(int i=-3;i<=3;i++)
        {
            var a=harp+V(-.13f+i*.098f,.88f,0);
            light.Pole(a,a+V(.27f,1.33f-.021f*i*i,0),.019f,.014f,mist,5);
        }
        for(int k=0;k<24;k++)
        {
            var foot=p+V(.21f*Cos(k*.98f),0,-7.4f-k*1.31f);
            trim.Oval(foot,V(1.96f,.043f,.85f),k%2==0?C(0xac9972):C(0xc0ae83),9,4,.13f);
        }
        // Paired lanterns carry the route across Aurelia's eastern bank and the highway.
        for(int n=0;n<23;n++)
        {
            float x=n<11?65+11*n:279+Max(0,n-16)*9;
            float z=n<11?-424+3*Sin(n): -481-(n-11)*17;
            var v=BayIsland.Ground(x,z);
            if(Abs(z+560)<16)continue;
            frame.Pole(v-U(.85f),v+U(1.56f),.13f,.093f,grain,7);
            frame.Oval(v+U(1.72f),V(.27f,.36f,.27f),gold,6,4);
            light.Oval(v+U(1.72f),V(.28f,.37f,.28f),mist,6,4);
        }
    }
    void Star(Vector3 p,Quaternion q,float scale)
    {
        for(int i=0;i<16;i++)
        {
            Vector3 Point(int n)=>p+q*V(Sin(n*PI/8),Cos(n*PI/8),0)*scale*(n%2==0?1:.49f);
            trim.Pole(Point(i),Point(i+1),.037f*scale,.037f*scale,gold,5);
        }
        trim.Pole(p,p+q*V(0,0,.083f),.21f*scale,.21f*scale,lake,8);
    }
    void Arch(Vector3 from,Vector3 to,float high)
    {
        float w=(to-from).magnitude;
        var side=(to-from)/w;
        var front=Vector3.Cross(Vector3.up,side);
        var q=Quaternion.LookRotation(front);
        var top=from+U(high);
        for(int i=0;i<24;i++)
        {
            Vector3 ArchEdge(float t)
            {
                float u=Abs(t*2-1);
                return top+side*(w*t)-U(.45f+w*(1-Sqrt(Max(0,1-u)))*.55f);
            }
            var a=ArchEdge(i/24f);var b=ArchEdge((i+1)/24f);
            var c=top+side*(w*i/24);var d=top+side*(w*(i+1)/24);
            frame.Face(a,b,d,c,i%3==0?blue:tile);
            frame.Pole(a,b,.208f,.218f,i%2==0?bone:glint,6);
            trim.Pole(a-U(.174f),b-U(.174f),.091f,.092f,blue,6);
            if(i%3==0)
            {
                var centre=(a+b+c+d)*.25f;
                trim.Box(centre,V(.22f,.22f,.12f),mist,q*Quaternion.Euler(0,0,45));
            }
        }
        frame.Pole(top,top+side*w,.225f,.225f,gold,7);
        frame.Pole(from,top,.411f,.289f,cream,11);
        for(int j=0;j<4;j++)
        {
            float y=j==0?.02f:j==1?.48f:j==2?high*.61f:high-.4f;
            frame.Pole(from+U(y),from+U(y+.39f),.528f,.531f,j%2==0?indigo:gold,10);
        }
        Block(from+U(.5f*high),V(.72f,high,.72f),q);
    }
    void Cupola(Vector3 p,float r,float h)
    {
        for(int k=0;k<8;k++)
        {
            float a=PI*(k+.5f)/4;
            Arch(p+Ring(a)*r,p+Ring(a+PI/4)*r,h);
        }
        frame.Pole(p+U(h-.07f),p+U(h+.87f),r*1.01f,r*1.01f,tile,8);
        frame.Pole(p+U(h+.81f),p+U(h+1.06f),r*1.021f,r*1.026f,gold,8);
        Block(p+U(h+.5f),V(1.66f*r,1,r*1.66f));
        Shell(p+U(h+1.06f),r*.907f,1.33f*r,false);
        for(int j=0;j<3;j++)
            frame.Pole(p+U(.018f*j),p+U(.018f*(j+1)),r*(1-j*.073f),r*(1-j*.073f),j==1?tile:cream,16);
    }
    void Spire(Vector3 p)
    {
        frame.Pole(p-U(.27f),p+U(14),1.3f,.82f,bone,16);
        Block(p+U(7.13f),V(1.81f,14.26f,1.81f));
        for(int i=0;i<8;i++)
        {
            var s=p+U(1.47f*i);
            frame.Pole(s,s+U(.29f),1.34f-i*.039f,1.34f-i*.039f,i%2==0?sky:blue,16);
        }
        frame.Pole(p+U(12.11f),p+U(13.04f),1.012f,1.73f,tile,16);
        frame.Pole(p+U(13.04f),p+U(13.42f),1.73f,1.73f,gold,16);
        frame.Pole(p+U(15.3f),p+U(18.14f),1.74f,.075f,blue,16);
        for(int j=0;j<8;j++)
        {
            var a=p+Ring(j*PI*.25f)*1.47f;
            frame.Pole(a+U(13.35f),a+U(15.45f),.121f,.096f,gold,6);
        }
        light.Oval(p+U(14.43f),V(.74f,.89f,.74f),glint);
    }
    void Awnings(Vector3 p,int j)
    {
        var cloth=j%2==0?crimson:plum;
        foreach(int side in sides)
        foreach(int end in sides)
        {
            var post=p+V(side*2.26f,0,end*2.43f);
            frame.Pole(post,post+U(side<0?4.11f:3.23f),.093f,.086f,grain,6);
        }
        var counter=p+V(1.5f,.62f,0);
        frame.Box(counter,V(1.15f,1.24f,4.57f),grain);
        Block(counter,V(1.15f,1.25f,4.57f));
        for(int i=0;i<10;i++)
        {
            for(int u=0;u<6;u++)
            {
                Vector3 Corner(int x,int z)
                {
                    float t=x/6f;
                    return p+V(5.15f*(t-.5f),4.15f-.94f*t-.42f*Sin(PI*t),.509f*(z-5));
                }
                trim.Face(Corner(u,i),Corner(u,i+1),Corner(u+1,i+1),Corner(u+1,i),i%2==0?cloth:cream);
            }
            trim.Box(p+V(2.56f,2.93f,(i-4.5f)*.51f),V(.076f,.52f,.51f),i%2==0?gold:cloth);
            var item=counter+V(.264f*Sin(i*6.73f),.617f,(i-4.5f)*.41f);
            trim.Pole(item,item+U(.299f),.148f,.207f,bone,6);
            trim.Oval(item+U(.291f),V(.196f,.135f,.197f),i%2==0?gold:crimson,6,4,.14f);
        }
        light.Oval(p+V(1.5f,2.6f,0),V(.145f,.32f,.144f),glint);
    }
    void CypressWalk(Vector3 foot,float h,int seed)
    {
        // Ascending sprays catch sunlight on the outer branchlets. Keep
        // gaps in the foliage around the canal-side trellis posts.
        var top=foot+V(.18f*Sin(seed),h,.17f*Cos(seed));
        frame.Pole(foot,top,.171f,.017f,oak,9);
        for(int j=0;j<88;j++){
            float t=j/100f+.035f;
            var axis=Ring(j*2.398f+.92f*seed);
            var right=Vector3.Cross(Vector3.up,axis);
            float width=h*(.19f+.035f*Sin(j+seed))*Pow(1-t,.44f);
            var root=Vector3.Lerp(foot,top,t);
            var end=root+axis*width+U(h*.145f);
            var twig=Vector3.Lerp(root,end,.57f);
            var color=Color.Lerp(pine,leaf,.093f+.32f*t+.174f*Sin(4.7f*j+seed));
            for(int k=-1;k<=1;k++){
                var tip=end+right*k*.239f+U(.41f+.18f*Sin(k+j));
                var n=(axis+U(.31f)).normalized;
                var reach=twig+right*k*.19f;
                float span=.22f+.24f*Abs(Sin(.71f*j));
                var a=frame.Point(root,n,pine*.53f);
                frame.Point(reach-right*span,n,color*.76f,.193f);
                frame.Point(tip,n,color*1.23f,.34f);
                frame.Point(reach+right*span,n,color,.24f);
                frame.Quad(a,a+1,a+2,a+3);
                if(k==0)continue;
                trim.Pole(root,twig,.037f,.019f,oak,4);
                for(int l=0;l<6;l++){
                    var at=Vector3.Lerp(twig,tip,.144f*l);
                    var side=right*.137f*(l%2==0?-1:1);
                    var b=trim.Point(at,n,color,.033f*l);
                    trim.Point(at+axis*.048f+side,n,color*.94f,.036f*l);
                    trim.Point(at+axis*.128f+1.48f*side+U(.341f),n,color*1.27f,.204f);
                    trim.Tri(b,b+1,b+2);
                }
            }
        }
        for(int j=0;j<94;j++){
            var d=Ring(j*2.398f+seed);
            var tangent=Vector3.Cross(Vector3.up,d);
            var baseP=foot+d*(.39f+.92f*Abs(Cos(1.69f*j)));
            var tip=baseP+U(.54f+.26f*Sin(j*1.3f))+d*.26f;
            var c=Color.Lerp(pine,leaf,.61f+.29f*Cos(j*13));
            int k=trim.Point(baseP,d,c*.53f);
            trim.Point(tip-tangent*.155f-U(.241f),d,c,.11f);
            trim.Point(tip,d,c*1.23f,.23f);
            trim.Point(tip+tangent*.155f-U(.267f),d,c,.12f);
            trim.Quad(k,k+1,k+2,k+3);
        }
    }

    void Court(Vector3 p,BayMesh west,BayMesh east)
    {
        Cupola(p,8.73f,7.63f);
        // A rug of interlocking enamel stars and a smaller corresponding
        // constellation above the observer.
        for(int k=0;k<16;k++)
        {
            var a=Ring(k*PI/8);var b=Ring((k+1)*PI/8);
            var colour=k%2==0?sky:tile;
            trim.Face(p+U(.063f)+a*4.3f,p+U(.063f)+a*6.34f,p+U(.063f)+b*6.34f,p+U(.063f)+b*4.3f,colour);
            trim.Pole(p+U(.074f)+a*4.3f,p+U(.074f)+b*4.3f,.031f,.031f,gold,4);
            trim.Pole(p+U(.074f)+a*6.34f,p+U(.074f)+b*6.34f,.031f,.031f,gold,4);
            Star(p+U(.094f)+(a+b)*2.67f,Quaternion.Euler(90,0,0),.78f);
            var lamp=p+U(7.06f)+a*3.78f;
            trim.Pole(lamp,lamp+U(.54f),.029f,.029f,gold,5);
            light.Oval(lamp,V(.151f,.22f,.151f),glint,8,4);
        }
        Star(p+U(7.495f),Quaternion.Euler(90,0,0),3.2f);
        Cupola(p+V(11.8f,0,14),4.99f,5.62f);
        Cupola(p+V(-11.8f,0,14),4.99f,5.62f);
        foreach(int s in sides)
        {
            Spire(p+V(s*11.7f,0,-4.8f));
            var jets=s<0?west:east;
            for(int j=0;j<5;j++)
            {
                var tree=p+V(s*9.5f,0,-17-5.47f*j);
                float h=6.27f+1.6f*Cos(j*3.55f);
                CypressWalk(tree,h,j*5+s);
                Block(tree+U(h*.45f),V(.91f,.81f*h,.91f));
                if(j<4)
                {
                    var fence=p+V(s*9.5f,.56f,-19.74f-5.47f*j);
                    trim.Box(fence,V(1.2f,1.124f,4),leaf);
                    Block(fence,V(1.12f,1.124f,4));
                }
                var outlet=p+V(s*4.6f,.123f,-17-5.47f*j);
                for(int n=0;n<5;n++)
                for(int u=0;u<9;u++)
                {
                    Vector3 Drop(float t)=>outlet+Ring(n*2*PI/5)*(t*.814f)+U((8.98f+j*.4f)*t*(1-t));
                    jets.Pole(Drop(u/9f),Drop((u+1)/9f),.047f,.051f,mist,4);
                }
            }
            for(int section=0;section<2;section++)
            {
                float len=section==0?4:28;
                var run=p+V(4.6f*s,0,section==0?-8:-30);
                frame.Box(run+U(.035f),V(2.06f,.064f,len),sky);
                for(int j=0;j<len*3;j++)
                {
                    var cut=run+V(.38f*Sin(j*6.645f),.073f,(j+.5f)/3-len*.5f);
                    trim.Box(cut,V(.74f+.25f*Sin(j),.009f,.041f),j%4==0?mist:lake,Yaw(Cos(j)*16));
                }
                foreach(int side in sides)
                    frame.Box(run+V(side*1.104f,.088f,0),V(.19f,.172f,len),side==s?bone:blue);
            }
            for(int k=0;k<7;k++)
            {
                var inset=p+V(2.61f*s,.023f,-9.11f-k*5.24f);
                Star(inset,Quaternion.Euler(90,0,0),.61f);
                frame.Box(inset+V(.55f*s,0,0),V(.18f,.04f,5.24f),gold);
            }
        }
        for(int k=0;k<4;k++)Awnings(p+V(-15,0,-18-6.12f*k),k);
        for(int k=0;k<4;k++)
        {
            var c=p+V(15.34f,0,-19.13f-k*5.71f);
            var next=p+V(15.34f,0,-24.84f-k*5.71f);
            Arch(c,next,4.8f);
            frame.Pole(next,next+U(4.8f),.41f,.291f,bone,8);
            frame.Box(c+V(0,.18f,-2.83f),V(5.1f,.35f,4.95f),pine);
            for(int j=0;j<6;j++)
                trim.Oval(c+V(1.67f*Sin(j*4.9f),.41f,-.6f-.689f*j),V(.631f,.274f,.548f),j%3==0?gold:crimson,7,4,.26f);
        }
        var vessel=p+V(-1.92f,0,-11);
        frame.Pole(vessel,vessel+U(.89f),.62f,.44f,blue,12);
        frame.Pole(vessel+U(.89f),vessel+U(1.16f),.43f,.868f,cream,18);
        frame.Pole(vessel+U(1.16f),vessel+U(1.19f),.852f,.829f,lake,18);
        Block(vessel+U(.6f),V(1.13f,1.21f,1.13f));
        Star(vessel+U(1.2f),Quaternion.Euler(90,0,0),.522f);
        var zodiac=p+V(0,2.32f,4.71f);
        for(int j=0;j<4;j++)
        {
            var q=Quaternion.Euler(j*26,j*31,j*37);
            for(int n=0;n<48;n++)
            {
                Vector3 Arc(float t)=>zodiac+q*V(2.1f*Sin(t*PI/24),2.1f*Cos(t*PI/24),0);
                frame.Pole(Arc(n),Arc(n+1),.037f,.039f,j%2==0?gold:tile,5);
                if(n%6==0)light.Oval(Arc(n),Vector3.one*.14f,glint,6,4);
            }
        }
        frame.Pole(zodiac-U(2.32f),zodiac-U(1.81f),1.2f,.983f,blue,16);
        frame.Oval(zodiac,Vector3.one*.56f,gold,20,10);
        Block(zodiac-U(.181f),V(2.71f,4.39f,2.54f));
        Bridge();
    }
    void Bridge()
    {
        // A shallow hump-backed stone crossing on the western approach.
        // The road deck is terrain, the parapets are obstacles, and the river
        // stays open below the main arch for a small sailing boat.
        Vector3 At(float t)=>V(161+155*t,5.035f+3*t+6.45f*Sin(PI*t),537);
        for(int i=0;i<20;i++)
        {
            Vector3 a=At(i/20f),b=At((i+1)/20f);
            var q=Quaternion.LookRotation(b-a);
            float len=(b-a).magnitude;
            var mid=(a+b)*.5f;
            var deck=mid-q*U(.534f);
            var size=V(6.9f,1.068f,len+.061f);
            frame.Box(deck,size,i%2==0?bone:C(0xe0cda8),q);
            Block(deck,size,q,true);
            foreach(int s in sides)
            {
                var rail=mid+q*V(s*3.31f,.49f,0);
                frame.Box(rail,V(.29f,.97f,len+.051f),bone,q);
                frame.Box(rail+U(.521f),V(.342f,.116f,len+.048f),blue,q);
                Block(rail,V(.29f,1.07f,len+.051f),q);
                if(i%2==1)
                {
                    var post=rail+q*V(0,-.5f,-len*.5f);
                    frame.Pole(post,post+U(2.31f),.198f,.147f,blue,7);
                    light.Oval(post+U(2.42f),V(.27f,.425f,.27f),gold,7,4);
                }
            }
            if(i%4==0 && i>0 && (a.x<240 || a.x>301))
            {
                frame.Pole(a-U(12),a-U(.89f),2.371f,1.12f,grain,8);
                Block(a-U(6.436f),V(2.51f,11,2.53f));
            }
        }
    }
}
