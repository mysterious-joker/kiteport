using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

// Maison du Vent. Furniture is built in its own cabinetry frame, with -Z
// facing the visitor, so hinges, trim and collision travel together.
internal sealed partial class Lionwind
{
    sealed class Atelier
    {
        static readonly Color
            gilt=C(0xebb859), bronze=C(0xb87937), silk=C(0x1e594c), dark=C(0x193a38),
            sky=C(0x3d6279), red=C(0x9c2035), wine=C(0x610f24), ash=C(0x211d23),
            ebony=C(0x342528), wood=C(0x703826), cherry=C(0x995432), pine=C(0xb47c45),
            vellum=C(0xffedc3), wool=C(0xc7b597), alabaster=C(0xe9d3a8), silver=C(0x8a9aa5);
        static readonly int[] sides={-1,1};
        readonly Transform frame;
        internal readonly BayMesh m=new();
        internal Atelier(Transform parent) { frame=parent; }
        Quaternion rot=Quaternion.identity;
        Vector3 origin;
        Vector3 P(float x,float y,float z)=>origin+rot*V(x,y,z);
        void Set(Vector3 p,float yaw=0){origin=p;rot=Yaw(yaw);}
        void Timber(float x,float y,float z,float w,float h,float d,Color c,Quaternion q=default)
            =>m.Box(P(x,y,z),V(w,h,d),c,q.Equals(default(Quaternion))?rot:rot*q);
        void Rod(Vector3 a,Vector3 b,float r,float rt,Color c,int n=7)=>m.Pole(a,b,r,rt,c,n);
        void Post(float x,float y,float z,float h,float r,float top,Color c,int n=9)
            =>Rod(P(x,y,z),P(x,y+h,z),r,top,c,n);
        void Ball(float x,float y,float z,float w,float h,float d,Color c,int n=8)
        {
            bool sideways=Abs((rot*Vector3.right).x)<.5f;
            m.Oval(P(x,y,z),sideways?V(d,h,w):V(w,h,d),c,n,Max(3,n/2));
        }
        void Solid(float x,float y,float z,float w,float h,float d)
            =>BayIsland.Block(frame,P(x,y,z),V(w,h,d),rot);
        void Candle(float x,float y,float z,float h=.24f)
        {
            Post(x,y,z,.04f,.078f,.046f,bronze);
            Post(x,y+.04f,z,h,.035f,.031f,vellum,6);
            m.Pole(P(x,y+h+.041f,z),P(x+.017f,y+h+.163f,z),.038f,.002f,C(0xffb653),6);
        }

        // A lion mask cast in two tones of bronze. Repeated as escutcheons.
        void Mask(float x,float y,float z,float r)
        {
            for(int i=0;i<14;i++)
            {
                float a=i*PI/7;
                var u=P(x+r*.68f*Sin(a),y+r*.71f*Cos(a),z);
                var v=P(x+r*Sin(a+.15f),y+r*(Cos(a+.15f)-.07f),z+.09f*r);
                Rod(u,v,.245f*r,.027f*r,i%2==0?bronze:gilt);
            }
            Ball(x,y,z,r*.64f,r*.77f,r*.4f,gilt,12);
            foreach(int s in sides)
            {
                Ball(x+s*r*.51f,y+r*.47f,z-.1f*r,r*.19f,r*.21f,r*.14f,bronze);
                Ball(x+s*r*.22f,y+r*.14f,z-.4f*r,.09f*r,.057f*r,.04f*r,ash);
                Ball(x+s*r*.13f,y-r*.225f,z-.39f*r,.215f*r,.19f*r,.2f*r,alabaster);
            }
            Ball(x,y-r*.117f,z-r*.56f,.144f*r,.087f*r,.057f*r,ebony);
        }

        void Table(Vector3 p,float w,float d,bool plain=false)
        {
            Set(p);
            Solid(0,.413f,0,w,.826f,d);
            Timber(0,.774f,0,w,.107f,d,plain?pine:wood);
            Timber(0,.666f,0,w-.159f,.136f,d-.148f,plain?cherry:ebony);
            if(!plain)Timber(0,.732f,0,w+.025f,.025f,d+.025f,gilt);
            foreach(int s in sides)foreach(int t in sides)
            {
                float x=s*(w*.5f-.155f),z=t*(d*.5f-.155f);
                Post(x,0,z,.675f,.047f,.084f,plain?wood:cherry,plain?4:9);
                if(plain)continue;
                Post(x,.042f,z,.06f,.064f,.063f,bronze);
                Post(x,.539f,z,.061f,.091f,.097f,gilt);
            }
        }
        void Seat(Vector3 p,float yaw,Color c,bool throne=false)
        {
            Set(p,yaw);
            Solid(0,.341f,0,.65f,.675f,.68f);
            Solid(0,.883f,.31f,.658f,throne?1.18f:.69f,.103f);
            Timber(0,.432f,0,.672f,.105f,.68f,wood);
            Timber(0,.452f,0,.688f,.031f,.694f,gilt);
            Ball(0,.506f,0,.349f,.086f,.341f,c,10);
            foreach(int s in sides)
            {
                float x=.287f*s;
                foreach(int f in sides)
                {
                    Rod(P(x,0,.307f*f),P(x,.397f,.226f*f),.031f,.059f,wood);
                    Post(x,.015f,.307f*f,.061f,.041f,.041f,bronze,6);
                }
                Rod(P(x,.48f,.24f),P(x,throne?1.48f:1.075f,.36f),.04f,.044f,throne?gilt:wood);
                if(!throne)continue;
                Post(x,.525f,-.252f,.242f,.036f,.043f,bronze);
                Rod(P(x,.746f,-.29f),P(x,.746f,.327f),.07f,.062f,red);
                Ball(x,.75f,-.29f,.074f,.082f,.064f,gilt);
            }
            if(throne)
            {
                Rod(P(0,1.196f,.39f),P(0,1.196f,.304f),.404f,.409f,gilt,24);
                Rod(P(0,1.196f,.301f),P(0,1.196f,.272f),.363f,.34f,c,24);
                for(int i=0;i<20;i++)
                    Ball(.382f*Cos(i*PI*.1f),1.196f+.382f*Sin(i*PI*.1f),.301f,.013f,.013f,.014f,alabaster,5);
            }
            else
            {
                Timber(0,1,.339f,.688f,.201f,.081f,wood);
                Timber(0,1,.291f,.496f,.116f,.019f,c);
                Timber(0,1.092f,.34f,.681f,.031f,.089f,gilt);
            }
        }

        void Dispatch(float x,float y,float z,bool sealedLetter)
        {
            Timber(x,y+.011f,z,.42f,.021f,.293f,vellum);
            if(sealedLetter)
            {
                m.Face(P(x-.204f,y+.024f,z+.148f),P(x+.204f,y+.024f,z+.148f),
                       P(x+.015f,y+.028f,z-.017f),P(x-.015f,y+.028f,z-.017f),alabaster);
                Post(x,y+.027f,z,.009f,.041f,.039f,red,12);
                for(int j=-1;j<=1;j++)Post(x+.018f*j,y+.036f,z-.009f*Abs(j),.002f,.007f,.007f,bronze,5);
                return;
            }
            for(int k=0;k<5;k++)
                Timber(x-.019f,y+.023f,z+.11f-.029f*k,k==4?.11f:.317f-.041f*Sin(k),.002f,.006f,wood);
            var ink=P(x+.284f,y,z+.074f);
            Rod(ink,ink+Vector3.up*.107f,.073f,.045f,ash);
            Post(x+.284f,y+.098f,z+.074f,.017f,.058f,.061f,bronze);
            Vector3 Pen(float v)=>ink+rot*V(v*.22f,.087f+v*.457f,.048f*v);
            Rod(Pen(0),Pen(1),.009f,.004f,gilt);
            for(int i=2;i<11;i++)
            {
                var tip=Pen(i*.091f);
                var span=.064f*Sin(i*.281f);
                foreach(int s in sides)Rod(tip,tip+rot*V(span*s+.024f,.061f-.022f*s,.01f),.018f,.007f,s<0?wool:vellum,5);
            }
        }

        // Swags are lofted from the pin at the cornice to each heavy hem.
        void Fall(float x,float z,float h,float w,int side,Color cloth)
        {
            Vector3 Fold(int i,int j)
            {
                float u=i/20f,v=j/12f;
                float draw=1-.74f*Sin(PI*v);
                float bulge=.09f*Sin(PI*v*2)+.074f*Cos(u*PI*10);
                return P(x+side*w*(draw*(u-.5f)+.27f*Sin(PI*v)),
                         h*(1-v)+.046f*Cos(u*PI*6)*v,z+bulge);
            }
            for(int i=0;i<20;i++)
            {
                for(int j=0;j<12;j++)
                    m.Face(Fold(i,j),Fold(i+1,j),Fold(i+1,j+1),Fold(i,j+1),
                           i==0||j==5?gilt:cloth*(.88f+.12f*Cos(i*PI*.5f)));
                Rod(Fold(i,12),Fold(i+1,12),.018f,.018f,gilt,5);
            }
        }
        void Dais(Vector3 p)
        {
            Set(p);
            for(int i=0;i<2;i++)
            {
                Timber(0,i*.14f+.07f,0,3.29f-i*.31f,.14f,2.75f-i*.32f,ash);
                Timber(0,i*.14f+.108f,0,3.31f-i*.31f,.027f,2.77f-i*.32f,gilt);
            }
            Solid(0,.14f,0,3.3f,.28f,2.74f);
            Timber(0,.287f,0,2.86f,.02f,2.32f,wine);
            Timber(0,2.39f,.973f,2.94f,4.39f,.079f,wine);
            Timber(0,2.45f,.907f,2.29f,4.13f,.066f,red);
            Mask(0,3.155f,.785f,.586f);
            foreach(int s in sides)
            {
                Post(s*1.36f,.28f,.83f,4.08f,.093f,.07f,bronze,12);
                Fall(1.154f*s,-.636f,4.32f,.759f,s,red);
                Ball(s*1.347f,2.504f,-.815f,.073f,.088f,.079f,gilt);
                Rod(P(s*1.347f,2.5f,-.815f),P(s*1.347f,2.253f,-.815f),.027f,.106f,gilt,8);
            }
            Timber(0,4.402f,0,3.35f,.202f,2.29f,bronze);
            Timber(0,4.52f,0,3.43f,.059f,2.38f,gilt);
            for(int j=-1;j<=1;j++)
            {
                Vector3 Hem(int i,float v)
                {
                    float u=(i-8)*.068f;
                    return P(j*1.08f+u,4.32f-v*(.391f-1.053f*u*u),-1.07f+.035f*Cos(i*1.73f));
                }
                for(int i=0;i<16;i++)
                {
                    m.Face(Hem(i,0),Hem(i+1,0),Hem(i+1,1),Hem(i,1),i%2==0?red:wine);
                    Rod(Hem(i,1),Hem(i+1,1),.026f,.026f,gilt,5);
                }
                Rod(Hem(8,1),Hem(8,1)-Vector3.up*.151f,.014f,.054f,gilt);
            }
            Seat(p+V(0,.291f,0),0,wine,true);
        }

        // Aurora lifting the curtains around the four winds. Concentric
        // ochre and malachite borders suspend an armorial bronze chandelier.
        void Ceiling(Vector3 p,bool mural)
        {
            Set(p);
            if(mural)
            {
                foreach(var rim in new[]{(4.87f,.041f,bronze),(4.68f,.063f,silk),(4.34f,.078f,gilt),
                                         (4.25f,.092f,sky),(2.77f,.119f,alabaster),(2.62f,.134f,red),(2.48f,.148f,sky)})
                    Post(0,-rim.Item2,0,.064f,rim.Item1,rim.Item1,rim.Item3,56);
                for(int i=0;i<32;i++)
                {
                    float a=i*PI/16;
                    var u=Ring(a);var v=Ring(a+.195f);
                    var d=p-Vector3.up*.162f;
                    var tip=d+Ring(a+.098f)*(i%4==0?2.46f:1.94f);
                    m.Face(d+.91f*u,d+1.21f*Ring(a+.021f),tip,d+.91f*v,i%2==0?gilt:alabaster);
                    var knot=Ring(a)*4.516f;
                    Timber(knot.x,-.102f,knot.z,.121f,.031f,.121f,gilt,Yaw(45+a*Rad2Deg));
                }
                for(int i=0;i<8;i++)
                {
                    float a=i*PI/4;
                    Vector3 W(float u,float j)=>p+Ring(a+.8f*u)*(3.412f+Sin(u*PI*2)*.306f+j*Sin(u*PI))
                                            -Vector3.up*(.118f+.01f*j);
                    for(int k=0;k<16;k++)
                    {
                        float u=k/16f,v=(k+1)/16f;
                        m.Face(W(u,-.28f),W(u,.28f),W(v,.28f),W(v,-.28f),i%2==0?vellum:alabaster);
                        Rod(W(u,.28f),W(v,.28f),.032f,.032f,gilt,5);
                    }
                }
            }
            Post(0,-.22f,0,.17f,.34f,.47f,gilt,18);
            Post(0,-1.828f,0,1.648f,.061f,.032f,bronze);
            Ball(0,-1.789f,0,.351f,.316f,.351f,bronze,12);
            Post(0,-2.161f,0,.246f,.019f,.182f,gilt,9);
            int n=mural?12:8;
            for(int i=0;i<n;i++)
            {
                float a=i*PI*2/n;
                var u=Ring(a);var tip=p+u-Vector3.up*1.65f;
                Rod(p-Vector3.up*.301f,tip,.016f,.016f,gilt,5);
                Rod(tip,p+Ring(a+2*PI/n)-Vector3.up*1.65f,.055f,.044f,bronze);
                Rod(tip,p+.281f*u-Vector3.up*1.906f,.015f,.015f,gilt,5);
                Rod(tip,tip-Vector3.up*(i%2==0?.32f:.18f),.052f,.004f,vellum,5);
                Candle(u.x,-1.609f,u.z);
            }
        }

        void Hearth(Vector3 p,float yaw,bool cooking=false)
        {
            Set(p,yaw);
            Color c=cooking?wool:ash;
            Solid(0,.85f,0,2.412f,1.7f,1.04f);
            Timber(0,.782f,.315f,2.388f,1.564f,.282f,ash);
            Timber(0,.092f,-.164f,2.509f,.179f,1.262f,c);
            Timber(0,1.486f,0,2.381f,.291f,.959f,c);
            Timber(0,1.658f,0,2.507f,.1f,1.097f,cooking?pine:alabaster);
            foreach(int s in sides)
            {
                Timber(s*.975f,.767f,0,.409f,1.337f,.923f,c);
                for(int j=-1;j<=1;j++)
                    Post(s*.975f+j*.095f,.254f,-.461f,1.084f,.026f,.024f,cooking?pine:bronze);
                if(!cooking)Candle(s*1.029f,1.708f,0);
            }
            for(int i=-2;i<=2;i++)
            {
                var basePt=P(.23f*i,.243f,-.32f);
                Rod(basePt+V(.101f,.03f,-.024f),basePt+rot*V(-.125f,.056f,.36f),.074f,.08f,ebony);
                m.Oval(basePt+Vector3.up*.102f,V(.085f,.03f,.065f),C(0xe84b13),7,4);
                if(cooking)m.Pole(basePt,basePt+V(.031f,.305f+.14f*Sin(i*2),0),.111f,.008f,C(0xff8534),7);
            }
            if(cooking)
            {
                for(int i=0;i<8;i++)
                    Timber(0,1.818f+i*.16f,.069f,2.39f-.199f*i,.18f,.803f-.05f*i,Color.Lerp(ebony,wool,i*.132f));
                Rod(P(-.808f,1.101f,-.472f),P(.808f,1.101f,-.472f),.034f,.034f,ash);
                for(int i=-1;i<=1;i++)
                {
                    float x=i*.481f;
                    Rod(P(x,1.147f,-.472f),P(x,.758f,-.486f),.031f,.038f,ebony);
                    Rod(P(x,.69f,-.452f),P(x,.69f,-.54f),.202f,.203f,bronze,13);
                    Rod(P(x,.69f,-.54f),P(x,.69f,-.562f),.171f,.14f,cherry,13);
                }
            }
            else Mask(0,1.48f,-.511f,.177f);
        }

        void Cabinet(Vector3 p,float yaw,bool books,bool files=false)
        {
            Set(p,yaw);
            float h=books?3.17f:2.189f;
            Solid(0,h*.5f,0,2.91f,h,.796f);
            Timber(0,h*.5f,.254f,2.884f,h,.169f,ebony);
            foreach(int s in sides)
            {
                Timber(s*1.383f,h*.5f,0,.131f,h,.779f,wood);
                Post(s*1.383f,.15f,-.395f,h-.32f,.041f,.048f,bronze);
            }
            Timber(0,h,0,3.026f,.14f,.888f,cherry);
            Timber(0,h-.091f,0,2.953f,.035f,.813f,gilt);
            Timber(0,.074f,0,2.952f,.147f,.814f,wood);
            for(int j=0;j<(books?6:4);j++)
            {
                float y=.151f+.48f*j;
                Timber(0,y,0,2.771f,.066f,.797f,cherry);
                if(files)
                {
                    for(int k=-1;k<2;k++)
                    {
                        float x=k*.871f;
                        Timber(x,y+.242f,-.071f,.851f,.402f,.683f,j==1&&k==0?pine:wood);
                        Timber(x,y+.272f,-.419f,.211f,.091f,.026f,alabaster);
                        Rod(P(x-.062f,y+.133f,-.429f),P(x+.062f,y+.133f,-.429f),.018f,.018f,gilt);
                    }
                    continue;
                }
                if(books)
                {
                    for(int k=0;k<15;k++)
                    {
                        float x=k*.173f-1.207f;
                        float height=.346f+.048f*Cos(k*3.37f+j*2.8f);
                        Color c=((k+j*3)%5) switch {0=>sky,1=>red,2=>wood,3=>silk,_=>pine};
                        Timber(x,y+.034f+height*.5f,-.09f,.167f,height,.465f,c);
                        Timber(x,y+height-.054f,-.326f,.145f,.029f,.019f,gilt);
                    }
                }
                else for(int k=-3;k<=3;k++)
                {
                    float x=.352f*k,r=.114f+.021f*Sin(k*1.6f+j);
                    Post(x,y+.035f,-.153f,.286f,r,r*.79f,(k+j)%3==0?alabaster:cherry);
                    Post(x,y+.321f,-.153f,.054f,r*.84f,r*.652f,ebony);
                }
            }
        }

        void Panel(Vector3 p,float yaw,Color c,bool revealed=false)
        {
            Set(p,yaw);
            Timber(0,2.569f,0,3.667f,4.757f,.061f,wood);
            Timber(0,2.995f,-.043f,3.568f,3.803f,.053f,c);
            foreach(int s in sides)
            {
                Timber(1.643f*s,2.979f,-.079f,.036f,3.444f,.024f,gilt);
                Timber(0,2.979f+s*1.721f,-.079f,3.31f,.042f,.026f,gilt);
                Timber(s*.894f,.607f,-.041f,1.636f,.654f,.053f,cherry);
                Timber(s*.894f,.607f,-.072f,1.504f,.523f,.038f,wood);
                for(int t=-1;t<=1;t+=2)
                    Timber(1.57f*s,2.979f+t*1.621f,-.094f,.17f,.17f,.026f,bronze,Quaternion.Euler(0,0,45));
            }
            Timber(0,1.041f,-.046f,3.69f,.081f,.094f,gilt);
            if(!revealed)return;
            // A length of unfastened silk uncovers ashlar and the old splayed opening.
            for(int k=0;k<7;k++)
                for(int j=-1;j<=1;j++)
                    Timber(j*.693f+.315f*(k%2)-.201f,1.336f+k*.423f,-.099f,.678f,.411f,.056f,
                           Color.Lerp(wool,silver,.25f+.095f*Sin(k*13+j*9)));
            Timber(0,2.719f,-.145f,.481f,1.917f,.042f,ebony);
            Timber(0,2.734f,-.173f,.108f,1.807f,.036f,ash);
            Timber(0,2.491f,-.182f,.515f,.124f,.047f,ash);
            Timber(0,1.719f,-.228f,.924f,.153f,.403f,wool);
            for(int j=0;j<30;j++)
            {
                Vector3 Veil(int k,float u) {
                    float v=k/30f;
                    return P(-1.341f+u*(2.775f-1.998f*Sin(v*PI*.726f)),4.52f-v*3.39f,
                            -.424f+.072f*Sin(8*PI*u+v*4)-.11f*Sin(2*PI*v));
                }
                for(int k=0;k<18;k++)
                {
                    float a=k/18f,b=(k+1)/18f;
                    m.Face(Veil(j,a),Veil(j,b),Veil(j+1,b),Veil(j+1,a),k==17?gilt:c);
                }
            }
        }

        void Carpet(Vector3 p,float w,float d,Color c)
        {
            Set(p);
            Timber(0,.027f,0,w,.012f,d,c);
            foreach(int s in sides)
            {
                Timber(s*(w/2-.136f),.036f,0,.057f,.007f,d-.221f,alabaster);
                Timber(0,.036f,s*(d/2-.136f),w-.292f,.007f,.057f,alabaster);
                int n=Max(2,(int)(w/.473f));
                for(int j=0;j<n;j++)
                    Timber((j+.5f)*w/n-w/2,.036f,s*(d/2-.301f),.128f,.008f,.128f,bronze,Yaw(45));
            }
        }

        void Banquet(Vector3 p,bool uniform)
        {
            Table(p,1.94f,3.24f,uniform);
            if(!uniform)
            {
                Timber(0,.833f,0,1.987f,.009f,3.327f,vellum);
                Timber(0,.84f,0,.436f,.007f,3.345f,silk);
                foreach(int s in sides)
                {
                    Timber(.969f*s,.709f,0,.022f,.26f,3.285f,alabaster);
                    Timber(.973f*s,.601f,0,.024f,.041f,3.286f,gilt);
                    for(int j=-1;j<=1;j++)
                    {
                        float z=j*1.06f;
                        Post(.573f*s,.841f,z,.022f,.266f,.267f,bronze,16);
                        Post(.573f*s,.866f,z,.041f,.188f,.249f,vellum,16);
                        float f=z-.319f*s;
                        Post(.41f*s,.841f,f,.014f,.071f,.059f,gilt);
                        Post(.41f*s,.854f,f,.094f,.013f,.013f,gilt,5);
                        Post(.41f*s,.947f,f,.104f,.034f,.073f,red);
                        foreach(int side in sides)Timber(s*.632f,.857f,z+.302f*side,.287f,.023f,.024f,silver);
                    }
                }
                for(int k=-1;k<=1;k++)Candle(0,.845f,k*.91f);
                foreach(int s in sides)
                for(int j=-1;j<=1;j++)Seat(p+V(s*1.262f,0,j*1.06f),s*90,silk);
            }
            else
            {
                foreach(int s in sides)
                {
                    Timber(s*1.326f,.442f,0,.442f,.101f,3.07f,pine);
                    Solid(s*1.326f,.247f,0,.442f,.494f,3.07f);
                    foreach(int d in sides)Timber(s*1.326f,.2f,d*1.287f,.366f,.4f,.117f,wood);
                    for(int j=-1;j<=1;j++)
                    {
                        Post(.581f*s,.838f,j*1.02f,.106f,.131f,.211f,wood);
                        Post(.581f*s,.936f,j*1.02f,.009f,.177f,.176f,bronze);
                        Ball(.125f*s,.919f,j*1.02f,.124f,.094f,.22f,pine);
                    }
                }
            }
        }

        void SecondDesk(Vector3 p)
        {
            Table(p,2.61f,1.31f);
            Timber(-.154f,.837f,-.06f,1.516f,.018f,.808f,silk);
            Dispatch(-.246f,.847f,-.154f,false);
            Dispatch(.215f,.848f,.115f,true);
            Candle(-1.061f,.831f,.39f);
            for(int j=0;j<4;j++)
            {
                Timber(.899f,.857f+.083f*j,.014f,.372f,.073f,.518f,j%2==0?wine:dark,Yaw(7*j));
                Timber(.899f,.857f+.083f*j,.014f,.379f,.042f,.489f,alabaster,Yaw(7*j));
            }
            Seat(p+V(-.085f,0,-1.131f),180,silk);
        }

        // Short musicians' tribune with a real side stair and a square piano.
        void Tribune(Vector3 p)
        {
            Set(p);
            Timber(0,.551f,0,3.872f,1.102f,2.146f,wood);
            Timber(0,1.049f,0,3.921f,.068f,2.183f,gilt);
            Solid(0,.55f,0,3.874f,1.1f,2.142f);
            for(int j=0;j<6;j++)Timber(1.084f,.092f+j*.183f,3.091f-.367f*j,1.59f,.184f,.39f,cherry);
            var stair=Quaternion.Euler(26.565f,0,0);
            BayIsland.Block(frame,P(1.084f,.55f,2.18f)-stair*V(0,.091f,0),V(1.597f,.182f,2.48f),stair);
            for(int i=0;i<=7;i++)Post(-1.891f+i*.278f,1.1f,.985f,.832f,.033f,.024f,gilt);
            Timber(-.943f,1.938f,.985f,2.02f,.072f,.114f,cherry);
            Solid(-.943f,1.516f,.985f,2.032f,.831f,.094f);
            foreach(int s in sides)foreach(int j in sides)
                Post(-.823f+s*.765f,1.1f,-.236f+.206f*j,.553f,.053f,.081f,bronze);
            Timber(-.823f,1.742f,-.273f,1.814f,.293f,.623f,ebony);
            Timber(-.823f,1.793f,.075f,1.768f,.093f,.279f,cherry);
            Timber(-.823f,1.91f,-.5f,1.838f,.056f,.632f,wood,Quaternion.Euler(21,0,0));
            Solid(-.823f,1.561f,-.269f,1.82f,.922f,.661f);
            for(int k=0;k<30;k++)
            {
                float x=-1.632f+.055f*k;
                Timber(x,1.858f,.127f,.05f,.046f,.187f,vellum);
                if(k%7!=2&&k%7!=6)Timber(x+.024f,1.893f,.08f,.027f,.036f,.124f,ash);
            }
        }
        void Score(Vector3 p)
        {
            Set(p);
            Post(0,0,0,.041f,.217f,.179f,ebony);
            Post(0,.037f,0,1.043f,.024f,.021f,gilt);
            Solid(0,.5f,0,.414f,1,.366f);
            var q=Quaternion.Euler(-29,0,0);
            Timber(0,1.11f,0,.633f,.449f,.036f,wood,q);
            foreach(int s in sides)
            {
                var page=P(s*.136f,1.11f,0)+q*V(0,0,-.031f);
                m.Box(page,V(.251f,.376f,.009f),vellum,q);
                for(int i=0;i<4;i++)
                {
                    m.Box(page+q*V(0,.117f-.08f*i,-.008f),V(.209f,.009f,.007f),ash,q);
                    for(int j=-2;j<=2;j++)
                        m.Box(page+q*V(.044f*j,.113f-.08f*i+.014f*Sin(j+i),-.011f),V(.018f,.02f,.01f),ash,q);
                }
            }
        }

        void SetStateRoom(Vector3 center,int bay)
        {
            Ceiling(center+V(0,5.69f,0),bay==0||bay==-2);
            foreach(int s in sides)
            {
                foreach(int d in sides)
                    if(bay!=2*s)Panel(center+V(s*5.747f,0,d*3.502f),s*90,bay==0?wine:silk,bay==0&&s==-1&&d==1);
                Panel(center+V(s*3.411f,0,5.757f),0,bay==0?wine:silk);
            }
            Set(center);
            for(int i=-1;i<=1;i++)
            {
                if(i==0&&bay==0)continue;
                float u=i*4;
                Timber(u,5.078f,-5.496f,3.292f,.069f,.092f,gilt);
                foreach(int s in sides)Fall(u+1.077f*s,-5.504f,5.07f,.812f,s,bay==0?red:silk);
            }
            if(bay!=-2)Carpet(center,11.291f,2.672f,bay==0?red:dark);
            switch(bay)
            {
                case -2:
                    Tribune(center+V(-3.62f,0,-4.12f));
                    Score(center+V(-3,0,2.61f));
                    foreach(int s in sides)
                    {
                        Seat(center+V(4.91f,0,2.38f*s),90,wine);
                        Seat(center+V(4.91f,0,3.72f*s),90,wine);
                    }
                    break;
                case -1:
                    foreach(int s in sides)
                    {
                        Seat(center+V(s*4.838f,0,-3.112f),s*90,silk);
                        Seat(center+V(s*4.838f,0,2.256f),s*90,silk);
                        Table(center+V(s*3.62f,0,4.99f),2.39f,.773f);
                        foreach(int j in sides)Candle(.931f*j,.828f,0);
                        Ball(0,1.185f,0,.292f,.362f,.292f,sky,12);
                        Post(0,1.384f,0,.213f,.172f,.206f,gilt,12);
                    }
                    break;
                case 0:
                    Dais(center+V(3.272f,0,4.145f));
                    foreach(int s in sides)
                    {
                        Seat(center+V(s*4.755f,0,-2.515f),s*90,red,true);
                        Set(center+V(s*2.323f,0,-2.619f),180);
                        Timber(0,.439f,0,.962f,.879f,.962f,ash);
                        Timber(0,.901f,0,1.049f,.066f,1.049f,gilt);
                        Mask(0,.528f,-.484f,.259f);
                        // Small recumbent bronze lions glance over the doors.
                        Ball(0,1.101f,0,.192f,.196f,.398f,bronze,11);
                        Ball(0,1.293f,-.244f,.242f,.261f,.159f,bronze,9);
                        Mask(0,1.304f,-.371f,.212f);
                        foreach(int j in sides)Ball(j*.137f,.993f,-.297f,.075f,.064f,.196f,gilt);
                        Solid(0,.691f,0,1.019f,1.382f,1.01f);
                    }
                    break;
                case 1:
                    Hearth(center+V(-5.118f,0,3.461f),-90);
                    foreach(int s in sides)
                    {
                        Table(center+V(2.977f*s,0,-3.01f),1.003f,1.559f);
                        Dispatch(-.052f,.828f,.074f,false);
                        Seat(center+V(4.271f*s,0,-3.049f),s*90,silk);
                        Seat(center+V(2.063f*s,0,-2.854f),-s*90,silk);
                    }
                    Cabinet(center+V(3.492f,0,5.201f),0,true);
                    break;
                case 2:
                    Banquet(center+V(3.354f,0,2.937f),false);
                    Banquet(center+V(-3.354f,0,-2.988f),false);
                    Hearth(center+V(-5.12f,0,3.512f),-90);
                    Table(center+V(3.235f,0,-4.237f),2.64f,1.036f);
                    for(int j=-3;j<=3;j++)Post(j*.331f,.828f,0,.062f,.132f,.15f,vellum);
                    break;
            }
        }

        void Bed(Vector3 p,bool formal)
        {
            Set(p);
            float w=formal?2.056f:1.392f;
            Solid(0,.415f,0,w,.83f,2.589f);
            Solid(0,.851f,1.202f,w,1.702f,.159f);
            Timber(0,.349f,0,w,.201f,2.563f,wood);
            Timber(0,.394f,0,w+.032f,.024f,2.591f,gilt);
            Timber(0,.556f,0,w-.052f,.263f,2.39f,vellum);
            foreach(int s in sides)
            {
                Timber(0,s>0?1.011f:.648f,1.245f*s,w,s>0?1.308f:.632f,.137f,wood);
                Rod(P(-w*.511f,s>0?1.661f:.973f,s*1.252f),P(w*.511f,s>0?1.661f:.973f,s*1.252f),.077f,.077f,gilt);
                foreach(int d in sides)
                {
                    Post(s*w*.465f,0,d*1.183f,.35f,.052f,.087f,bronze);
                    if(!formal||d<0)continue;
                    Post(s*w*.456f,1.48f,1.197f,2.022f,.087f,.062f,bronze);
                }
                Ball(w*.229f*s,.759f,.786f,w*.236f,.147f,.358f,alabaster,10);
            }
            // Hand-quilted coverlet turns down over the sides of the mattress.
            Vector3 Sheet(int i,int j)
            {
                float u=(i-11)/11f;
                float tuck=Abs(Sin((i+j)*PI/5)*Sin((i-j)*PI/5));
                return P(u*w*.541f,.719f+.057f*tuck-.289f*Pow(u,12),.541f-1.697f*j/14);
            }
            for(int i=0;i<22;i++)for(int j=0;j<14;j++)
            {
                Color c=j==1||j==12?gilt:j==0?vellum:formal?silk:wine;
                m.Face(Sheet(i,j),Sheet(i+1,j),Sheet(i+1,j+1),Sheet(i,j+1),c);
            }
            if(!formal)return;
            Timber(0,3.468f,.873f,2.584f,.099f,1.012f,wood);
            Timber(0,3.401f,.873f,2.61f,.052f,1.076f,gilt);
            Mask(0,2.558f,1.117f,.407f);
            foreach(int s in sides)Fall(1.137f*s,.471f,3.41f,.587f,s,red);
        }

        void Screen(Vector3 p)
        {
            for(int j=-1;j<=1;j++)
            {
                Set(p+V(j*.797f,0,j==0?0:-.036f),j==0?-18:18);
                Timber(0,1.058f,0,.832f,1.949f,.079f,wood);
                Solid(0,1.032f,0,.846f,2.031f,.071f);
                Timber(0,1.072f,0,.698f,1.787f,.084f,wool);
                foreach(int s in sides)
                {
                    Post(s*.39f,0,0,2.079f,.058f,.042f,wood,6);
                    Ball(s*.39f,2.093f,0,.063f,.081f,.066f,gilt);
                }
            }
            Set(p,-18);
            Timber(0,1.98f,-.081f,.427f,.194f,.153f,silk);
            foreach(int s in sides)
            {
                Rod(P(s*.17f,1.991f,-.136f),P(s*.274f,1.271f,-.217f),.112f,.081f,silk);
                Rod(P(s*.274f,1.281f,-.217f),P(s*.282f,1.209f,-.225f),.082f,.085f,bronze);
            }
            for(int k=0;k<9;k++)
            {
                float u=k*.125f;
                Timber(0,1.89f-u, -.138f, .404f-.113f*Sin(PI*u)+.108f*u, .154f,.126f,silk);
                if(k<6)Ball(.022f,1.889f-u,-.214f,.024f,.028f,.019f,gilt,6);
            }
        }

        void Apartment(Vector3 c,int bay)
        {
            Ceiling(c+V(0,5.19f,0),false);
            Carpet(c,2.396f,9.922f,red);
            foreach(int s in sides)
            {
                if(bay==2*s)continue;
                Panel(c+V(5.739f*s,0,-3.657f),s*90,dark);
                Panel(c+V(5.739f*s,0,3.657f),s*90,dark);
            }
            switch(bay)
            {
                case -2:
                    foreach(int s in sides)
                    {
                        Cabinet(c+V(s*3.423f,0,5.264f),0,true);
                        if(s>0)Cabinet(c+V(s*5.226f,0,-3.518f),s*90,true);
                        if(s>0)Cabinet(c+V(s*5.226f,0,3.413f),s*90,true);
                        SecondDesk(c+V(s*2.982f,0,3.533f));
                        Seat(c+V(s*2.85f,0,-3.304f),0,silk,true);
                    }
                    break;
                case -1:
                    Bed(c+V(-3.396f,0,4.204f),true);
                    Hearth(c+V(5.115f,0,-3.636f),90);
                    SecondDesk(c+V(-3.462f,0,-2.604f));
                    Cabinet(c+V(3.422f,0,5.189f),0,false,true);
                    break;
                case 0:
                    SecondDesk(c+V(-3.132f,0,3.441f));
                    Hearth(c+V(-5.118f,0,3.663f),-90);
                    Cabinet(c+V(3.33f,0,5.249f),0,true);
                    Cabinet(c+V(5.273f,0,3.27f),90,false,true);
                    foreach(int s in sides)Seat(c+V(4.211f*s,0,-3.289f),s*90,red);
                    break;
                case 1:
                    Screen(c+V(3.318f,0,-3.443f));
                    Cabinet(c+V(3.31f,0,5.143f),0,false,true);
                    Table(c+V(-3.367f,0,4.946f),2.479f,.899f);
                    Ball(0,1.583f,.261f,.593f,.829f,.071f,gilt,20);
                    Ball(0,1.583f,.204f,.529f,.749f,.069f,silver,20);
                    foreach(int s in sides)Candle(.872f*s,.831f,.189f,.34f);
                    Seat(c+V(-3.37f,0,3.623f),180,red);
                    Hearth(c+V(-5.103f,0,-3.645f),-90);
                    break;
                case 2:
                    foreach(int s in sides)
                    {
                        Bed(c+V(3.379f*s,0,4.157f),false);
                        Table(c+V(s*4.83f,0,4.77f),.886f,1.042f);
                        Candle(0,.829f,.278f);
                    }
                    Hearth(c+V(-5.136f,0,-3.59f),-90);
                    SecondDesk(c+V(-3.445f,0,-2.88f));
                    break;
            }
        }

        void Rack(Vector3 p,float yaw)
        {
            Set(p,yaw);
            Solid(0,1.129f,0,2.683f,2.257f,.645f);
            Timber(0,.147f,0,2.708f,.279f,.643f,wood);
            Timber(0,1.495f,.077f,2.709f,.161f,.135f,cherry);
            foreach(int s in sides)Timber(1.282f*s,.93f,.215f,.133f,1.83f,.112f,wood);
            for(int i=-3;i<=3;i++)
            {
                float x=i*.36f;
                Rod(P(x,.241f,-.193f),P(x,1.989f,-.031f),.037f,.031f,wood);
                Post(x,1.84f,-.044f,.182f,.057f,.058f,gilt,7);
                Post(x,2.021f,-.044f,.291f,.093f,.001f,silver,4);
            }
        }
        void Shako(float x,float y,float z)
        {
            Post(x,y,z,.294f,.147f,.163f,ash,12);
            Ball(x,y+.011f,z-.104f,.149f,.019f,.141f,ebony);
            Post(x,y+.251f,z,.024f,.169f,.168f,bronze,12);
            Ball(x,y+.139f,z-.154f,.054f,.063f,.012f,gilt,7);
            Ball(x,y+.343f,z-.154f,.061f,.106f,.068f,red);
        }

        void Garrison(Vector3 c,int bay)
        {
            switch(bay)
            {
                case -2:
                    Ceiling(c+V(0,5.69f,0),false);
                    Carpet(c,2.582f,10.396f,wine);
                    Table(c+V(3.497f,0,4.497f),3.14f,1.398f);
                    for(int i=-4;i<=4;i++)Candle(.31f*i,.83f,.411f,.289f+.069f*Abs(i));
                    Set(c+V(3.497f,0,5.49f));
                    Timber(0,2.563f,0,2.384f,4.302f,.116f,wood);
                    Rod(P(0,2.974f,-.068f),P(0,2.974f,-.125f),1.093f,1.093f,gilt,32);
                    Rod(P(0,2.974f,-.128f),P(0,2.974f,-.19f),.972f,.972f,sky,32);
                    for(int i=0;i<12;i++)
                    {
                        float a=i*PI/6;
                        Rod(P(0,2.974f,-.201f),P(.93f*Sin(a),2.974f+.93f*Cos(a),-.201f),.117f,.017f,vellum);
                    }
                    foreach(int s in sides)
                    for(int j=0;j<3;j++)
                    {
                        Set(c+V(3.429f*s,0,-4.311f+j*1.162f));
                        Solid(0,.483f,0,3.21f,.925f,.611f);
                        Timber(0,.426f,0,3.224f,.116f,.651f,pine);
                        Timber(0,.676f,-.246f,3.224f,.467f,.099f,wood);
                        foreach(int t in sides)Timber(1.381f*t,.221f,0,.159f,.452f,.493f,wood);
                    }
                    Score(c+V(-3.44f,0,3.194f));
                    break;
                case -1:
                    Table(c+V(3,0,3.25f),2.69f,1.2f);
                    Dispatch(-.828f,.829f,.086f,true);
                    Candle(1.127f,.829f,.321f);
                    Cabinet(c+V(-3.514f,0,5.24f),0,false,true);
                    Cabinet(c+V(3.347f,0,5.24f),0,false,true);
                    Table(c+V(-3.496f,0,-3.761f),2.312f,.921f,true);
                    Shako(.581f,.83f,-.137f);
                    break;
                case 0:
                    foreach(int s in sides)
                    {
                        Rack(c+V(s*5.22f,0,-3.468f),s*90);
                        Table(c+V(s*3.178f,0,-3.429f),1.676f,1.146f,true);
                        Shako(.324f,.832f,.209f);
                        Candle(-.541f,.832f,-.268f);
                        Seat(c+V(3.181f*s,0,-2.218f),0,wool);
                    }
                    Hearth(c+V(-5.034f,0,3.528f),-90);
                    Bed(c+V(3.252f,0,3.967f),false);
                    break;
                case 1:
                    foreach(int s in sides)
                    {
                        Rack(c+V(s*5.211f,0,-3.417f),s*90);
                        Rack(c+V(s*5.211f,0,3.417f),s*90);
                        Cabinet(c+V(s*3.221f,0,5.184f),0,false,true);
                        Set(c+V(s*2.868f,0,-3.544f));
                        Solid(0,.362f,0,2.032f,.752f,1.251f);
                        Timber(0,.361f,0,2.027f,.721f,1.24f,pine);
                        foreach(int t in sides)Timber(t*.713f,.376f,0,.105f,.751f,1.261f,ebony);
                        for(int j=-1;j<=1;j++)Shako(.474f*j,.753f,0);
                    }
                    break;
                case 2:
                    foreach(int s in sides)
                    {
                        Banquet(c+V(s*3.491f,0,-3.337f),true);
                        Banquet(c+V(s*3.491f,0,3.337f),true);
                    }
                    break;
            }
        }

        // The baker works on the open mouth of a firebrick vault. The wall
        // around it is cut away, so the hearth glow remains inside the oven.
        void Oven(Vector3 p)
        {
            Set(p,180);
            Solid(0,1.272f,-.1f,3.232f,2.564f,2.096f);
            Timber(0,.398f,-.1f,3.168f,.797f,2.082f,cherry);
            Timber(0,.754f,-.281f,3.276f,.115f,2.304f,ash);
            Ball(0,1.611f,.071f,1.523f,1.047f,.863f,wool,14);
            Timber(0,1.301f,-.731f,2.697f,.986f,.427f,ebony);
            Timber(0,3.294f,.372f,1.046f,2.742f,.783f,wool);
            for(int i=0;i<12;i++)
            {
                float t=(i+.5f)*PI/12;
                Timber(.713f*Cos(t),1.176f+.713f*Sin(t),-1.022f,.284f,.173f,.257f,
                       i%2==0?pine:cherry,Quaternion.Euler(0,0,t*Rad2Deg));
            }
            foreach(int s in sides)
            {
                Timber(s*1.067f,1.149f,-.975f,.923f,.671f,.367f,cherry);
                for(int i=0;i<5;i++)Rod(P(s*(.289f+i*.197f),.866f,-.991f),P(s*(.31f+i*.19f),.864f,-1.267f),.064f,.061f,ash);
            }
            var tool=P(1.709f,0,-1.148f);
            Rod(tool,tool+V(.227f,2.257f,.158f),.042f,.031f,pine);
            Ball(1.666f,.442f,-1.19f,.343f,.387f,.037f,pine);
        }

        void Cask(Vector3 p)
        {
            Set(p);
            Solid(0,.567f,0,.961f,1.133f,.961f);
            Post(0,0,0,.563f,.424f,.509f,wood,12);
            Post(0,.563f,0,.568f,.509f,.424f,cherry,12);
            Post(0,1.127f,0,.027f,.404f,.404f,pine,12);
            for(int j=0;j<12;j++)
            {
                var r=Ring(j*PI/6);
                var mid=p+.51f*r+Vector3.up*.562f;
                Rod(p+.423f*r,mid,.007f,.008f,ebony,4);
                Rod(mid,p+.423f*r+Vector3.up*1.132f,.008f,.007f,ebony,4);
            }
            foreach(int s in sides)
            {
                Post(0,.532f+s*.401f,0,.073f,.463f,.461f,ash,12);
                Post(0,.529f+s*.142f,0,.062f,.506f,.501f,ash,12);
            }
        }

        void Service(Vector3 c,int bay)
        {
            switch(bay)
            {
                case -2:
                    Oven(c+V(-3,0,-4.7f));
                    Table(c+V(3.176f,0,-3.808f),2.935f,1.42f,true);
                    for(int j=-2;j<3;j++)
                    {
                        var loaf=C(0xd39144);
                        Ball(.471f*j,.976f,.171f,.172f,.144f,.396f,loaf,10);
                        for(int i=-1;i<=1;i++)
                            Ball(.471f*j,1.109f,.171f+i*.112f,.082f,.009f,.038f,alabaster);
                    }
                    Cabinet(c+V(3.36f,0,5.18f),0,false);
                    Cask(c+V(-4.728f,0,4.726f));
                    Cask(c+V(-3.419f,0,4.889f));
                    break;
                case -1:
                    foreach(int s in sides)
                    {
                        Cabinet(c+V(s*5.203f,0,3.416f),s*90,false);
                        Cabinet(c+V(s*5.203f,0,-3.416f),s*90,false);
                        Table(c+V(s*2.974f,0,-3.581f),1.904f,1.286f,true);
                        for(int j=-2;j<=2;j++)
                        {
                            Ball(.318f*j,.984f,-.149f,.167f,.218f,.185f,wool,9);
                            Post(.318f*j,1.09f,-.149f,.133f,.097f,.059f,wood);
                            Post(.318f*j,1.223f,-.149f,.062f,.05f,.089f,alabaster);
                        }
                    }
                    break;
                case 0:
                    foreach(int s in sides)foreach(int t in sides)
                    {
                        for(int i=0;i<3;i++)Cask(c+V(s*4.645f,0,t*(2.443f+1.083f*i)));
                        for(int j=0;j<2;j++)Cask(c+V(s*3.485f,0,t*(3.215f+1.085f*j)));
                        Set(c+V(2.433f*s,0,4.841f*t));
                        Post(0,0,0,.885f,.067f,.039f,ebony);
                        Candle(0,.885f,0);
                    }
                    break;
                case 1:
                    foreach(int s in sides)
                    {
                        Set(c+V(3.649f*s,0,-3.41f));
                        Post(0,0,0,.703f,.684f,1.037f,cherry,18);
                        Post(0,.652f,0,.071f,1.032f,1.057f,ebony,18);
                        Post(0,.716f,0,.014f,.963f,.96f,sky,18);
                        Solid(0,.369f,0,1.822f,.737f,1.822f);
                        Timber(0,.752f,0,.653f,.109f,1.689f,pine,Quaternion.Euler(14,0,0));
                        foreach(int j in sides)Post(j*1.528f,0,7.322f,2.806f,.059f,.062f,cherry);
                        Rod(P(-1.528f,2.633f,7.322f),P(1.528f,2.633f,7.322f),.025f,.024f,wool);
                        for(int j=0;j<31;j++)
                        {
                            Vector3 Linen(int i,float h)=>P(-1.36f+i*.086f,2.661f-h*(1.302f+.063f*Sin(i*.18f)),
                                                           7.322f+.089f*Sin(i)+h*.119f);
                            m.Face(Linen(j,0),Linen(j+1,0),Linen(j+1,1),Linen(j,1),j==2||j==28?sky:vellum);
                        }
                        Solid(0,2,7.322f,3.034f,1.341f,.188f);
                    }
                    break;
                case 2:
                    foreach(int s in sides)
                    {
                        Hearth(c+V(s*5.083f,0,-3.534f),s*90,true);
                        Table(c+V(3.332f*s,0,3.082f),2.914f,1.21f,true);
                        Post(0,.839f,0,.321f,.229f,.319f,bronze,12);
                        Post(0,1.156f,0,.067f,.349f,.063f,wood,12);
                        Post(0,1.226f,0,.084f,.046f,.041f,ebony);
                        for(int i=-1;i<=1;i++)
                            Ball(.94f,.918f,.201f*i,.168f,.079f,.092f,pine,9);
                        Dispatch(-.819f,.829f,-.071f,true);
                    }
                    break;
            }
        }

        public void Dress(Vector3 center,int bay)
        {
            if(center.y<0)Service(center,bay);
            else if(center.y<1)Garrison(center,bay);
            else if(center.y<8)SetStateRoom(center,bay);
            else Apartment(center,bay);
        }
    }

    // Keep solid furniture live. Only cull decorative renderers. A person
    // standing in the aligned enfilade can see to its far end. Approaching
    // from outside, preserve all the lit floors behind the actual casements.
    readonly Renderer[] furnished=new Renderer[20];
    void TickSalons(Vector3 local)
    {
        bool inside=Abs(local.x)<28 && local.z>25 && local.z<49;
        bool facade=local.z<49 && local.y<29 && local.y>-2;
        for(int i=0;i<furnished.Length;i++)
        {
            int floor=i/5;
            float dx=local.x-12*(i%5-2),dz=local.z-30;
            bool visible;
            if(inside)
                visible=local.y>=levels[floor+1]-1.54f && local.y<levels[floor+2]+.62f;
            else if(floor==0)
                visible=local.y<2 && dx*dx+dz*dz<37*37;
            else
                visible=facade && dx*dx+dz*dz<63*63;
            if(furnished[i].enabled!=visible)furnished[i].enabled=visible;
        }
    }

    void Salons()
    {
        string[] names={"Bakehouse","Stillroom","Cellar","Laundry","Kitchens",
            "Pass chapel","Orderly","Guard","Stores","Mess",
            "Musicians","Antechamber","Four winds","Salon","Banquet",
            "Library","Bedchamber","Study","Dressing","Visitors"};
        int room=0;
        foreach(float y in new[]{-5f,0,6,12})
        for(int bay=-2;bay<=2;bay++)
        {
            Vector3 center=V(12*bay,y,30);
            var kit=new Atelier(root);
            kit.Dress(center,bay);
            var r=kit.m.Finish("Bréval • "+names[room],root,paint,false,false).GetComponent<Renderer>();
            r.enabled=false;
            furnished[room++]=r;
        }
    }
}
