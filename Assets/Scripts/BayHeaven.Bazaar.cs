using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        readonly System.Collections.Generic.List<Transform> silks=new();

        void Pennon(Vector3 foot,float length,float h)
        {
            mass.surface=FinishID.Oak;
            mass.Pole(foot,foot+Up(h),.071f,.039f,cedar,9);
            orn.Pole(foot+Up(h),foot+Up(h+.36f),.118f,.006f,bronze,10);
            var m=new BayMesh{surface=FinishID.Linen};
            Vector3 Tab(float t,float v)=>V(t*length,.22f*Sin(t*8)-v*(.675f-.41f*t)-.5f*t,.23f*Sin(t*9));
            for(int i=0;i<18;i++)
            {
                float t=i/18f,q=(i+1)/18f;
                m.Face(Tab(t,0),Tab(t,.071f),Tab(q,.071f),Tab(q,0),gold);
                m.Face(Tab(t,.071f),Tab(t,.93f),Tab(q,.93f),Tab(q,.071f),cherry);
                m.Face(Tab(t,.93f),Tab(t,1),Tab(q,1),Tab(q,.93f),gold);
            }
            var flag=m.Scenery("Windward • red streamer",root,chisel);
            silks.Add(flag);flag.position=foot+Up(h);
        }

        void Yurt(Vector3 p,float radius,Color edging,bool laden)
        {
            int parts=30;
            float Angle(int k)=>2*PI*k/parts;
            Vector3 Rim(int i,float y,float fraction=1)=>p+Ring(Angle(i))*radius*fraction+Up(y);
            mass.surface=orn.surface=FinishID.Linen;
            var height=2.48f+.12f*radius;
            for(int j=0;j<parts;j++)
            {
                if(j>=2 && j<parts-2){
                    var a=Rim(j,0);var b=Rim(j+1,0);
                    var c=Rim(j+1,height,.944f);var d=Rim(j,height,.944f);
                    mass.Face(a,b,c,d,j%3==0?vellum:moon);
                    mass.Face(d-Ring(Angle(j))*.055f,c-Ring(Angle(j+1))*.055f,b-Ring(Angle(j+1))*.055f,a-Ring(Angle(j))*.055f,j%3==0?straw:vellum);
                    // Separate the lining from the dyed panels. A stitched star
                    // and its woven border sit on the front face of each bay.
                    Vector3 Stitch(float edge,float y){
                        var q=Vector3.Lerp(Rim(j,y,1-y*.056f/height),Rim(j+1,y,1-y*.056f/height),edge);
                        return q+Ring(Angle(j)+PI/parts)*.014f;
                    }
                    float band=j%2==0?1.52f:1.74f;
                    orn.Face(Stitch(.1f,band),Stitch(.5f,band-.68f),Stitch(.9f,band),Stitch(.5f,band+.68f),edging);
                    for(int i=0;i<8;i++){
                        float a0=i*PI*.25f;
                        var ray=Stitch(.5f+.26f*Sin(a0),band+.31f*Cos(a0));
                        var pin=Stitch(.5f,band);
                        var bias=Ring(Angle(j)+PI/parts)*.019f;
                        orn.Pole(pin+bias,ray+bias,.027f,.005f,bronze,4);
                    }
                    if(j%2==0){
                        var tie=Stitch(.25f,2.5f);
                        orn.Pole(tie,tie+Up(.2f),.016f,.014f,bronze,5);
                        orn.Pole(tie-Up(.207f),tie,.062f,.013f,cherry,7);
                    }
                    orn.Pole(a,d,.038f,.032f,cedar,6);
                    for(int k=0;k<4;k++){
                        float y=k==0?.29f:height-.26f+.11f*(k-1);
                        float r=1.011f-y*.056f/height;
                        orn.Face(Rim(j,y,r),Rim(j+1,y,r),Rim(j+1,y+.081f,r),Rim(j,y+.081f,r),k%2==0?edging:bronze);
                    }
                    if(j%2==0){
                        var point=Rim(j,0,1.21f);
                        orn.Pole(point,d,.019f,.016f,straw,5);
                        orn.Pole(point,point+Up(.17f),.048f,.038f,cedar,6);
                    }
                }
                Vector3 Dome(int i,int k)
                {
                    var t=k*PI*.1f;
                    return Rim(i,height+.57f*radius*Sin(t),.157f+.88f*Cos(t));
                }
                for(int k=0;k<5;k++)
                {
                    var a=Dome(j,k);var b=Dome(j+1,k);var c=Dome(j+1,k+1);var d=Dome(j,k+1);
                    mass.Face(a,b,c,d,k==0||k==4?edging:j%3==0?vellum:moon);
                    mass.Face(d-Up(.045f),c-Up(.045f),b-Up(.045f),a-Up(.045f),cedar);
                    if(j%2==0)orn.Pole(a,d,.032f,.032f,bronze,5);
                    if(k!=0)continue;
                    var m=(a+b)*.5f;
                    var n=(c+d)*.5f;
                    var front=(m-p-Up(height)).normalized*.018f;
                    orn.Face(Vector3.Lerp(a,d,.5f)+front,m+front,Vector3.Lerp(b,c,.5f)+front,n+front,gold);
                    orn.Pole(a,b,.04f,.04f,cedar,6);
                }
            }
            var crown=p+Up(height+.57f*radius);
            orn.Pole(crown,crown+Up(.72f),radius*.19f,.065f,bronze,24);
            mass.surface=orn.surface=FinishID.Oak;
            foreach(int s in sides){
                var a=Rim(s*2,0);
                mass.Pole(a,a+Up(height),.129f,.108f,cedar,10);
                var b=a+Up(height-.37f);
                orn.Pole(b,b+Up(.28f),.162f,.162f,bronze,9);
                var trunk=p+V(s*radius*.46f,.33f,-radius*.43f);
                mass.Box(trunk,V(radius*.65f,.66f,.87f),cedar);
                orn.Box(trunk+Up(.36f),V(radius*.65f+.05f,.09f,.91f),tea);
                if(laden)for(int i=0;i<5;i++){
                    var pan=trunk+V((i-2)*radius*.11f,.41f,0);
                    float r=radius*.051f;
                    orn.surface=FinishID.Porcelain;
                    orn.Pole(pan,pan+Up(.28f),r*.78f,r,moon,12);
                    orn.Pole(pan+Up(.28f),pan+Up(.354f),r,r*.72f,bronze,12);
                }
                else orn.Oval(trunk+Up(.48f),V(radius*.318f,.123f,.42f),edging,14,7);
            }
            mass.Pole(p,p+Up(.04f),radius*.64f,radius*.64f,edging,32);
            orn.surface=FinishID.Linen;
            for(int j=0;j<32;j++){
                var a=Rim(j,.041f,.56f);var b=Rim(j+1,.041f,.56f);
                var da=Ring(Angle(j));var db=Ring(Angle(j+1));
                orn.Face(a,b,b-db*.18f,a-da*.18f,j%2==0?gold:moon);
            }
        }

        void Caravan(Vector3 p)
        {
            mass.surface=orn.surface=FinishID.Oak;
            mass.Box(p+Up(.91f),V(1.74f,.36f,2.84f),cedar);
            for(int i=0;i<9;i++)
                orn.Box(p+V(0,1.07f,.31f*i-1.26f),V(1.76f,.071f,.306f),tea);
            foreach(int s in sides){
                var c=p+V(s*1.011f,.723f,0);
                orn.Pole(c,c+Vector3.right*.18f*s,.18f,.09f,bronze,9);
                for(int j=0;j<20;j++){
                    Vector3 Rim(int k)=>c+V(0,Cos(k*.1f*PI),Sin(k*.1f*PI))*.661f;
                    orn.Pole(Rim(j),Rim(j+1),.067f,.067f,cedar,6);
                    if(j%2==0)orn.Pole(c,Rim(j),.054f,.029f,tea,5);
                }
                mass.Pole(p+V(s*.73f,.81f,1.16f),p+V(s*.73f,.072f,3.26f),.072f,.063f,cedar,6);
                for(int i=0;i<4;i++)
                    orn.Box(p+V(s*.82f,1.23f+.145f*i,0),V(.12f,.131f,2.82f),i%2==0?cedar:tea);
            }
            mass.surface=FinishID.Linen;
            for(int i=0;i<8;i++){
                var sack=p+V((i%2-.5f)*.74f,1.49f+.57f*(i/6),.8f-(i%6/2)*.79f);
                mass.Oval(sack,V(.39f,.44f,.42f),straw,10,6,.075f);
                orn.Pole(sack+Up(.383f),sack+Up(.518f),.051f,.143f,vellum,8);
                orn.Pole(sack+Up(.355f),sack+Up(.417f),.102f,.108f,cherry,8);
            }
        }

        // The long hoods cantilever past the counter; the posts are on the
        // stall side, keeping the steps and through-traffic clear.
        void GrainAwning(Vector3 foot,int side,Color dye,bool fruit)
        {
            Vector3 A(float x,float y,float z)=>foot+V(x*side,y,z);
            mass.surface=orn.surface=FinishID.Oak;
            foreach(int s in sides){
                var baseP=A(.15f,0,1.34f*s);
                var beam=baseP+Up(3.72f);
                mass.Pole(baseP,beam,.107f,.092f,cedar,12);
                orn.Pole(beam,A(-2.13f,3.18f,1.34f*s),.101f,.085f,tea,9);
                orn.Pole(beam-Up(.86f),A(-1,3.45f,1.34f*s),.097f,.073f,cedar,8);
                orn.Pole(beam-Up(.9f),beam-Up(.81f),.124f,.126f,bronze,9);
                var tassel=A(-1.94f,3.17f,1.34f*s);
                orn.Pole(tassel,tassel-Up(.286f),.012f,.01f,bronze,6);
                orn.surface=FinishID.Glow;
                orn.Oval(tassel-Up(.41f),V(.123f,.196f,.123f),C(0xffb154),12,7);
                orn.surface=FinishID.Brass;
                for(int j=0;j<8;j++){
                    var rim=tassel-Up(.41f)+Ring(j*PI/4)*.128f;
                    orn.Pole(tassel-Up(.23f),rim,.008f,.01f,bronze,4);
                    orn.Pole(tassel-Up(.579f),rim,.008f,.01f,bronze,4);
                }
                orn.Pole(tassel-Up(.57f),tassel-Up(.63f),.082f,.037f,cherry,8);
                orn.Pole(tassel-Up(.63f),tassel-Up(.82f),.015f,.032f,cherry,6);
            }
            mass.surface=orn.surface=FinishID.Linen;
            Vector3 Hood(float u,float v)=>A(.45f-2.48f*u,3.93f-.612f*u-.19f*Sin(u*PI)-.148f*Cos(v*PI*.5f)+.028f*Sin(v*PI*21),v*1.84f);
            for(int i=0;i<28;i++){
                float a=i/14f-1,b=a+1f/14f;
                for(int j=0;j<7;j++){
                    float x=j/7f,y=x+1/7f;
                    mass.Face(Hood(x,a),Hood(x,b),Hood(y,b),Hood(y,a),i%7<2?vellum:dye);
                }
                var c=Hood(1,a);var d=Hood(1,b);
                var f=c-Up(i%2==0?.13f:.33f);var g=d-Up(i%2==0?.33f:.13f);
                orn.Face(c,d,g,f,dye);
                orn.Pole(f,g,.021f,.021f,bronze,6);
            }
            for(int n=-2;n<=2;n++){
                var p=A(-.36f,2.91f+Sin(n*2)*.216f,.4f*n);
                orn.Pole(p,p+Up(.83f),.013f,.012f,cedar,5);
                var q=p-Up(.64f);
                orn.Pole(q,p,.146f,.176f,n==0?cherry:n%2==0?ochre:malachite,10);
                orn.Pole(q+Up(.05f),q+Up(.086f),.154f,.155f,gold,10);
                orn.Pole(q+Up(.51f),q+Up(.546f),.171f,.172f,gold,10);
            }
            mass.surface=orn.surface=FinishID.Oak;
            mass.Box(A(-.22f,.44f,0),V(.82f,.88f,2.72f),cedar);
            mass.Box(A(-.24f,.901f,0),V(.922f,.092f,2.87f),tea);
            for(int i=-7;i<=7;i++)orn.Box(A(-.64f,.472f,i*.178f),V(.06f,.733f,.169f),i%3==0?cedar:tea);
            for(int i=-1;i<=1;i++){
                var tray=A(-.23f,.951f,.844f*i);
                for(int k=0;k<4;k++)orn.Pole(tray+Up(.05f*k),tray+Up(.05f*k+.045f),.318f+.016f*k,.322f+.016f*k,k%2==0?straw:tea,16);
                for(int j=0;j<14;j++){
                    var r=Sqrt(j/14f);
                    var plum=tray+Ring(j*2.4f)*(.296f*r)+Up(.314f-.132f*r);
                    var c=fruit?i==0?ochre:i==1?lichen:cherry:vellum;
                    orn.Oval(plum,V(.09f,.098f,.086f),c*(.91f+.122f*Cos(i+j)),9,5);
                    orn.Pole(plum+Up(.093f),plum+V(.04f,.109f,.016f),.024f,.007f,fruit?green:gold,5);
                }
            }
        }

        void MarketAscent()
        {
            NewShelf();
            var basePoint=V(1075,215.027f,-1223.5f);
            var high=V(1075,229,-1298);
            Vector3 p=basePoint;
            // Skirt the peach trees. The ramp rises in two runs, with real
            // stalls facing one another across the flat midway landing.
            void Table(float run,float rise)
            {
                var d=V(0,rise,-run);var c=p+d*.5f;
                var rotation=Quaternion.LookRotation(d);
                float w=rise==0?23:9.61f;
                mass.surface=orn.surface=FinishID.Paving;
                mass.Box(c-rotation*Up(.48f),V(w,.96f,d.magnitude+.032f),C(0xe0d8c2),rotation);
                if(rise==0) {
                    if(p.y>216)mass.Box(c-Up(3.81f),V(w,7.48f,run),C(0x826150));
                }else{
                    int n=RoundToInt(rise/.158f);
                    for(int j=0;j<n;j++){
                        var q=p+d*((j+.5f)/n);
                        orn.Box(q-Up(.096f),V(w,.211f,run/n+.005f),j%3==0?pearl:C(0xe8d3af));
                        if(j%4==0)orn.Box(q+V(0,.016f,.12f),V(w,.014f,.066f),bronze);
                    }
                    mass.Box(c-rotation*Up(4.6f),V(w-.17f,7.3f,d.magnitude),cedar,rotation);
                    foreach(int s in sides){
                        var e=c+V(s*(w*.5f-.22f),.52f,0);
                        mass.Box(e,V(.43f,1.32f,d.magnitude),indigo,rotation);
                        orn.Box(e+Up(.749f),V(.51f,.149f,d.magnitude),bronze,rotation);
                        int posts=CeilToInt(run/2.44f);
                        for(int j=0;j<=posts;j++){
                            var q=p+d*(j/(float)posts)+V(s*(w*.5f-.22f),0,0);
                            orn.Box(q+Up(.73f),V(.58f,1.53f,.58f),cherry);
                            orn.Pole(q+Up(1.51f),q+Up(1.78f),.32f,.04f,bronze,8);
                        }
                    }
                }
                p+=d;
            }
            Table(8,0);
            Table(19,6.973f);
            Table(15,0);
            Table(20,7);
            Table(13,0);
            foreach(int s in sides)
            {
                TeaLodge(basePoint+V(6.78f*s,.003f,-4),1.02f,-90*s,false);
                var market=V(1075+6.94f*s,222,-1258);
                Yurt(market,3.74f,s>0?malachite:cherry,true);
                Pennon(market+V(s*3.43f,0,3.89f),3.77f,7.8f);

                Yurt(high+V(7.55f*s,0,s<0?7.34f:8.1f),s<0?3.74f:4.03f,s<0?indigo:cherry,true);
                Pennon(high+V(2.8f*s,0,2.83f),5.1f,7.2f);
            }
            Caravan(V(1072,222,-1261));
            GrainAwning(V(1078.68f,222,-1256.63f),1,malachite,false);
            GrainAwning(V(1071.56f,222,-1257.46f),-1,cherry,true);
            GrainAwning(V(1078.97f,229,-1289.81f),1,cherry,true);
            GrainAwning(V(1070.86f,229,-1291.08f),-1,indigo,true);
            // Carpenters hang dyed streamers at two pitches between masts.
            // Even at full sag the lowest band clears the road by five metres.
            for(int k=0;k<2;k++){
                var pole=V(1075,229,-1294.03f+k*6.93f);
                foreach(int s in sides)mass.Pole(pole+V(s*5,0,0),pole+V(s*5,8.72f+s*.88f,0),.109f,.075f,tea,10);
                Vector3 Ribbon(float u)=>pole+V(5*u,5.42f+.88f*u+2.8f*u*u,.18f*Sin(u*6));
                for(int j=-13;j<13;j++){
                    var a=Ribbon(j/13f);var b=Ribbon((j+1)/13f);var tip=(a+b)*.5f-Up(.47f+.19f*Sin(j*2));
                    orn.Pole(a,b,.023f,.023f,straw,5);
                    orn.Face(a,b,tip,tip,j%3==0?bronze:j%2==0?malachite:cherry);
                }
            }
            for(int i=0;i<10;i++){
                var beam=V(1064.16f+i*2.4f,225.52f,-1285.69f);
                if(Abs(beam.x-1075)<4.9f)continue;
                orn.Box(beam,V(.44f,6.96f,.56f),cedar);
                orn.Box(beam+Up(3.02f),V(2.41f,.23f,.81f),red);
                orn.Box(beam+Up(2.68f),V(.53f,.32f,.79f),gold);
            }
            // Viaduct spans the entire southern road at least twelve metres
            // above the carriageway. It never shares that road's collision.
            RopeSpan(high+V(0,.025f,1),V(1075,246.038f,-1400),2.21f,3.96f,0,22);
            // A timber support beneath the highest trading deck.
            foreach(int s in sides)
            {
                mass.Pole(high+V(9*s,-15,2),high+V(9*s,-.3f,2),.96f,.79f,cedar,10);
                mass.Pole(high+V(9*s,-14,2),high+V(9*s,-.3f,12),.66f,.69f,cedar,9);
            }
            EndShelf("Lotus Market • caravan stair");
        }
    }
}
