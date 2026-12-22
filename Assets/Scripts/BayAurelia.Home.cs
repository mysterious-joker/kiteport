using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static readonly Color cherry=C(0x995a3a), marigold=C(0xe1ab62),
            flannel=C(0xffedcf), flax=C(0xd9bd92), piping=C(0xa44c3d), lapis=C(0x34486a);

        // Smooth patches keep the contact creases in the silhouette as well as
        // in the surface normal. U crosses the bed, V runs towards the sleeper's feet.
        static void Fabric(BayMesh m,int nx,int ny,System.Func<float,float,Vector3> pos,
            System.Func<float,float,Color> color,bool reverse=false)
        {
            // Measure the centre lines once, including folds, and unfold
            // the texture into cloth space. Crossing a crease must not reset
            // the warp/weft direction or introduce a screen-space seam.
            float width=0,depth=0;
            for(int i=0;i<nx;i++)width+=Vector3.Distance(pos(i/(float)nx,.5f),pos((i+1f)/nx,.5f));
            for(int j=0;j<ny;j++)depth+=Vector3.Distance(pos(.5f,j/(float)ny),pos(.5f,(j+1f)/ny));
            int first=-1;
            for(int j=0;j<=ny;j++)for(int i=0;i<=nx;i++)
            {
                float u=(float)i/nx,v=(float)j/ny;
                var du=pos(Min(1,u+.001f),v)-pos(Max(0,u-.001f),v);
                var dv=pos(u,Min(1,v+.001f))-pos(u,Max(0,v-.001f));
                var normal=Vector3.Cross(du,dv).normalized;
                var n=m.Point(pos(u,v),reverse?-normal:normal,color(u,v),new Vector2(u*width,v*(reverse?-depth:depth)),du);
                if(i==0 && j==0)first=n;
                if(i*j==0)continue;
                int a=first+(j-1)*(nx+1)+i-1;
                if(reverse)m.Quad(a,a+nx+1,n,a+1);
                else m.Quad(a,a+1,n,a+nx+1);
            }
        }

        // A thin, continuous tube for cord, binding and embroidery. One ring
        // per curve sample, with no hidden end caps inside the bends.
        static void Threading(BayMesh m,System.Func<float,Vector3> at,int steps,float r,Color tint)
        {
            Vector3 x=Vector3.up;
            const int facets=5;
            int start=0;
            for(int i=0;i<=steps;i++)
            {
                float u=i/(float)steps;
                var p=at(u);
                Vector3 axis=(at(Min(u+.001f,1))-at(Max(0,u-.001f))).normalized;
                if(Abs(Vector3.Dot(axis,x))>.99f)x=Abs(axis.x)>.95f?Vector3.forward:Vector3.right;
                x=Vector3.ProjectOnPlane(x,axis).normalized;
                var y=Vector3.Cross(axis,x);
                for(int k=0;k<facets;k++)
                {
                    float a=2*PI*k/facets;
                    var n=x*Cos(a)+y*Sin(a);
                    int v=m.Point(p+n*r,n,tint);
                    if(i==0&&k==0)start=v;
                    if(i==0)continue;
                    int b=start+(i-1)*facets+k,c=start+(i-1)*facets+(k+1)%facets;
                    m.Quad(b,c,c+facets,b+facets);
                }
            }
        }

        // Rolled double seams. The centre is pressed slightly lower than the
        // feather-filled edges; the pinches travel in from the corners.
        static void DownPillow(BayMesh m,Vector3 p,float w,float d,float h,Quaternion pose,Color cotton)
        {
            Vector3 Sheet(float u,float v,float side)
            {
                float x=2*u-1,z=1-2*v;
                float envelope=Max(0,(1-x*x)*(1-z*z));
                float ridge=Pow(envelope,.47f);
                float fold=Sin(x*41+z*16)*Pow(Abs(x),5)+Sin(x*19+z*27)*Pow(Abs(z),5);
                float depression=.21f*Exp(-5*(x*x+z*z));
                float y=h*((1-depression-.136f*fold)*ridge*side+.13f*x*z+.04f*fold);
                return p+pose*V(w*x*(.944f+.056f*z*z),y,d*z*(.912f+.088f*x*x));
            }
            foreach(int s in signs)
                Fabric(m,28,16,(u,v)=>Sheet(u,v,s),(u,v)=>cotton*(s>0?.91f+.09f*Sin(u*PI):.72f),s<0);
            foreach(float edge in new[]{0f,1f})
            {
                Threading(m,t=>Sheet(edge,t,1),14,.007f,flax);
                Threading(m,t=>Sheet(t,edge,1),24,.007f,flax);
            }
            foreach(float u in new[]{.11f,.14f})Threading(m,t=>Sheet(u,t,1),20,.0048f,piping);
        }

        static void Coverlet(BayMesh m,Vector3 bed)
        {
            // Width and length include cloth curling down around the foot
            // rail. The corner folds gather instead of stretching diagonally.
            m.surface=FinishID.Linen;
            var sea=C(0x397f87);var night=C(0x295269);
            Vector3 Batting(float u,float v)
            {
                float across=2*u-1;
                float side=SmoothStep(0,1,InverseLerp(.87f,1,Abs(across)));
                float over=SmoothStep(0,1,InverseLerp(.803f,1,v));
                float x=1.695f*across;
                if(Abs(across)>.8f)x=Mathf.Sign(across)*(1.356f+.199f*Sin((Abs(across)-.8f)*7.85f));
                float z=.525f-2.366f*Min(.735f,v)-.247f*Sin(Max(0,v-.735f)*5.928f);
                float stitch=Abs(Sin(PI*(10*u+7*v))*Sin(PI*(10*u-7*v)));
                float pleat=Sin(39*u+4*v)*.031f+Sin(66*u+2*v)*.012f;
                float edge=(1-over)*(.03f*Cos(12*u-.8f)*Sin(v*8+1)+.012f*Sin(27*u+v*4));
                float tuck=Max(over,side);
                float y=.856f+(.043f-.035f*tuck)*Pow(stitch,.55f)+edge-.505f*over-.281f*side*(1-.82f*over);
                y+=.058f*Exp(-270*(v-.081f)*(v-.081f))+.016f*Sin(15*u)*over;
                x+=side*.023f*Sin(v*29);
                z+=over*(pleat-side*.045f)+.015f*Sin(12*u+v*6);
                return bed+V(x,y,z);
            }
            Color Dyed(float u,float v)
            {
                float a=10*u+7*v,b=10*u-7*v;
                float score=Abs(Sin(PI*a)*Sin(PI*b));
                Color c=(FloorToInt(a)+FloorToInt(b))%2==0?sea:night;
                if(v<.085f)c=flax;
                if(v>.882f||u<.04f||u>.96f)c=lapis;
                if(Abs(v-.93f)<.013f||Abs(v-.892f)<.008f)c=marigold;
                return c*(.76f+.24f*Pow(score,.28f));
            }
            Fabric(m,100,70,Batting,Dyed);
            foreach(float v in new[]{0,.015f,.078f,.88f,.923f,.943f,.995f})
                Threading(m,u=>Batting(u,v),88,v<.07f?.012f:.007f,v<.07f?piping:marigold);
            // Cream thread embroidered onto the diamonds. One corner is
            // mended in red silk, the same colour as the stripe on Ada's linen.
            for(int j=0;j<6;j++)for(int i=0;i<9;i++)
            {
                float u=(i+1f)/10,v=(j+1f)/7;
                if((i+j)%2==0)continue;
                for(int k=0;k<4;k++)
                {
                    float a=PI*k*.5f;
                    var p=Batting(u,v);
                    var q=Batting(u+.013f*Sin(a),v+.019f*Cos(a));
                    m.Pole(p,q,.0051f,.003f,i==1&&j==4?piping:flax,5);
                }
            }
            for(int i=0;i<39;i++)
            {
                var p=Batting((i+.5f)/39,1);
                m.Pole(p,p-Up(.032f),.009f,.014f,marigold,6);
                m.Pole(p-Up(.031f),p+V(.009f*Sin(i),-.089f-.015f*Sin(6*i),0),.009f,.021f,flax,7);
            }
        }

        static void Turn(BayMesh m,Vector3 at,float scale,Color wood)
        {
            m.surface=FinishID.Oak;
            float[] radii={.055f,.064f,.05f,.033f,.045f,.047f,.036f,.053f,.058f,.043f};
            float[] y={0,.052f,.086f,.29f,.34f,.366f,.39f,.67f,.702f,.76f};
            for(int i=0;i<radii.Length-1;i++)
                m.Pole(at+Up(y[i]*scale),at+Up(y[i+1]*scale),radii[i]*scale,radii[i+1]*scale,wood,12);
            m.surface=FinishID.Brass;
            m.Pole(at+Up(.052f*scale),at+Up(.066f*scale),.065f*scale,.063f*scale,marigold,12);
        }

        static void LinenLamp(BayMesh m,Vector3 foot,float scale)
        {
            Vector3 Lamp(float y)=>foot+Up(scale*y);
            m.surface=FinishID.Brass;
            m.Pole(foot,Lamp(.029f),.139f*scale,.148f*scale,marigold,22);
            m.Pole(Lamp(.029f),Lamp(.062f),.142f*scale,.087f*scale,marigold,22);
            m.Pole(Lamp(.05f),Lamp(.551f),.021f*scale,.023f*scale,brass,12);
            m.surface=FinishID.Porcelain;
            Spin(m,foot,Quaternion.identity,C(0x24595c),28,
                (.068f*scale,.061f*scale),(.088f*scale,.073f*scale),(.109f*scale,.106f*scale),
                (.118f*scale,.162f*scale),(.114f*scale,.186f*scale),(.097f*scale,.207f*scale),
                (.062f*scale,.244f*scale),(.047f*scale,.263f*scale),(.042f*scale,.282f*scale),
                (.044f*scale,.308f*scale),(.054f*scale,.32f*scale),(.056f*scale,.33f*scale));
            m.surface=FinishID.Brass;
            Bead(m,Lamp(.121f),Quaternion.identity,.112f*scale,.004f*scale,marigold);
            Bead(m,Lamp(.315f),Quaternion.identity,.052f*scale,.005f*scale,marigold);
            for(int i=0;i<14;i++)
            {
                float a=i*PI/7;
                var axis=Ring(a);
                var across=Ring(a+PI*.5f);
                var p=Lamp(.178f)+axis*.119f*scale;
                var top=Lamp(.216f)+axis*.097f*scale;
                var bottom=Lamp(.141f)+axis*.117f*scale;
                m.Face(bottom,p+across*.014f*scale,top,p-across*.014f*scale,marigold);
            }
            m.surface=FinishID.Glow;
            m.Oval(Lamp(.52f),V(.064f,.099f,.064f)*scale,glow,12,8);
            m.surface=FinishID.Linen;
            for(int i=0;i<48;i++)
            {
                Vector3 Rib(int k,float y,float radius)=>Lamp(y)+Ring(k*PI/24)*((radius+(k%2)*.012f)*scale);
                m.Face(Rib(i,.39f,.251f),Rib(i+1,.39f,.251f),Rib(i+1,.72f,.164f),Rib(i,.72f,.164f),
                    i%2==0?C(0xdac0a7):C(0xe9cbb3));
            }
            foreach(float y in new[]{.391f,.715f})
                Threading(m,t=>Lamp(y)+Ring(t*2*PI)*((y<.5f?.258f:.171f)*scale),32,.012f*scale,piping);
            m.surface=FinishID.Auto;
        }

        static void Curtains(BayMesh m,int wall)
        {
            m.surface=FinishID.Brass;
            const float middle=16.667f;
            float x=7.58f*wall;
            var rod=V(x,3.35f,middle);
            m.Pole(rod-Vector3.forward*1.945f,rod+Vector3.forward*1.945f,.026f,.026f,marigold,10);
            foreach(int edge in signs)
            {
                m.Oval(rod+Vector3.forward*(edge*1.944f),Vector3.one*.072f,marigold,12,6);
                m.surface=FinishID.Linen;
                Vector3 Pleat(float u,float v)
                {
                    float tie=1-.78f*Exp(-58*(v-.65f)*(v-.65f));
                    float a=u*11*PI+.58f*Sin(v*4.3f+u*8);
                    float y=3.31f-2.58f*v+.037f*v*Cos(a*.73f);
                    return V(x-wall*(.025f+.088f*tie*Cos(a)),y,
                        middle+edge*(1.551f+(.26f-u)*tie*(.78f+.21f*Sin(v*7.9f))));
                }
                Fabric(m,48,25,Pleat,(u,v)=>{
                    float phase=u*11*PI+.58f*Sin(v*4.3f+u*8);
                    float recess=.5f-.5f*Cos(phase);
                    float fold=1-.29f*recess*recess-.119f*Exp(-687*(v-.648f)*(v-.648f));
                    return Color.Lerp(flannel,flax,.22f+.14f*Sin(34*u))*fold;
                },wall!=edge);
                Threading(m,v=>Pleat(.955f,v),32,.011f,piping);
                Threading(m,v=>Pleat(.922f,v),32,.007f,marigold);
                Threading(m,u=>Pleat(u,.952f),50,.015f,piping);
                m.surface=FinishID.Brass;
                for(int i=0;i<6;i++)
                {
                    var ring=V(x,3.343f,Pleat((i+.5f)/6,0).z);
                    Threading(m,t=>ring+DialPoint(PI*2*t)*.055f,12,.011f,marigold);
                }
                var mid=Pleat(1,.65f);
                Threading(m,t=>Pleat(t,.65f)-V(wall*.032f,.023f*Sin(t*PI),0),24,.022f,marigold);
                m.Pole(mid,mid-Up(.14f),.011f,.013f,marigold,8);
                m.Pole(mid-Up(.14f),mid-Up(.246f),.022f,.047f,marigold,10);
            }
        }

        static void Drawers(BayMesh m,Vector3 foot,float width,float depth,int count)
        {
            m.surface=FinishID.Oak;
            m.Box(foot+Up(.456f),V(width,.642f,depth),walnut);
            float ht=.6f/count;
            for(int i=0;i<count;i++)
            {
                var v=foot+V(0,.16f+ht*(.5f+i),-depth*.5f);
                float slip=i==count-1?.047f:0;
                m.surface=FinishID.Oak;
                if(slip>0)m.Box(v,V(width-.084f,ht-.038f,.08f),cherry);
                var edge=v-Vector3.forward*(slip+.018f);
                Board(m,edge,Quaternion.identity,width-.052f,ht-.018f,.045f,.016f,cherry);
                Board(m,edge-V(0,0,.028f),Quaternion.identity,width-.12f,ht-.062f,.027f,.011f,C(0x86513a));
                m.surface=FinishID.Brass;
                m.Pole(edge-V(0,0,.038f),edge-V(0,0,.046f),.044f,.038f,brass,14);
                m.Pole(edge-V(0,0,.049f),edge-V(0,0,.082f),.013f,.022f,marigold,11);
                m.Oval(edge-V(0,0,.088f),V(.027f,.026f,.021f),marigold,11,6);
            }
            foreach(int i in signs)foreach(int j in signs)
                BunFoot(m,foot+V(i*(width*.5f-.09f),.014f,j*(depth*.5f-.09f)),.071f);
            m.surface=FinishID.Oak;
            Board(m,foot+Up(.149f),Quaternion.identity,width+.014f,.041f,depth+.032f,.012f,cherry);
        }

        static void BunFoot(BayMesh m,Vector3 foot,float r)
        {
            m.surface=FinishID.Oak;
            Spin(m,foot,Quaternion.identity,walnut,14,
                (r*.78f,.002f),(r*.82f,.017f),(r*.74f,.032f),(r,.061f),
                (r*1.036f,.077f),(r,.093f),(r*.864f,.122f),(r*.61f,.14f));
            m.surface=FinishID.Brass;
            m.Pole(foot+Up(.013f),foot+Up(.024f),r*.83f,r*.83f,marigold,14);
        }

        // Twin arcs follow the bridge in the print above the bed.
        static void Headboard(BayMesh m,Vector3 centre)
        {
            m.surface=FinishID.Oak;
            m.Box(centre+V(0,.79f,1.27f),V(2.86f,1.11f,.182f),walnut);
            foreach(int side in signs)
            {
                m.surface=FinishID.Oak;
                var sc=centre+V(.705f*side,1.13f,1.18f);
                Board(m,sc,Quaternion.identity,1.29f,.451f,.078f,.016f,cherry);
                m.Box(sc-V(0,0,.036f),V(1.22f,.39f,.04f),walnut);
                var post=centre+V(1.405f*side,.013f,1.255f);
                Turn(m,post,1.55f,cherry);
                Turn(m,post+Up(1.16f),.72f,cherry);
                m.surface=FinishID.Brass;
                m.Pole(post+Up(1.66f),post+Up(1.73f),.076f,.084f,brass,14);
                m.Oval(post+Up(1.78f),V(.082f,.108f,.082f),marigold,18,8);
                Vector3 Arch(float t)=>sc+V(.6f*(2*t-1),.219f+.195f*Sin(t*PI),0);
                m.surface=FinishID.Oak;
                for(int i=0;i<24;i++)
                {
                    var a=Arch(i/24f);var b=Arch((i+1)/24f);
                    m.Face(a,b,V(b.x,sc.y+.208f,sc.z),V(a.x,sc.y+.208f,sc.z),cherry);
                }
                Threading(m,Arch,24,.043f,cherry);
                m.surface=FinishID.Brass;
                Threading(m,t=>Arch(t)-V(0,.051f,.019f),24,.011f,marigold);
                for(int j=0;j<7;j++)
                {
                    var start=sc+V((j-3)*.156f,.076f,-.071f);
                    float angle=(j-3)*.468f;
                    var axis=DialPoint(angle);
                    var mid=start+axis*.106f;
                    var cross=DialPoint(angle+PI*.5f)*.036f;
                    m.Face(start,mid-cross,start+axis*.218f,mid+cross,marigold);
                }
            }
        }

        // The family runner uses a sprig from the woodcut and a quiet
        // repeating star. Lay the stitches flat to avoid snagging the feet.
        static void HomeWeave(BayMesh m,Vector3 c,Color field)
        {
            m.surface=FinishID.Linen;
            var warm=Color.Lerp(field,marigold,.48f);
            var shade=field*.643f;
            void Stitch(Vector3 p,float a,float size,Color dye)
            {
                var dir=Ring(a)*size;
                var side=Ring(a+PI*.5f)*(.406f*size);
                m.Face(p-dir,p-side,p+dir,p+side,dye);
            }
            foreach(int s in signs)
            {
                float edge=s*2.164f;
                for(int k=-13;k<=13;k++)
                {
                    var centre=c+V(edge,.031f,k*.28f);
                    Stitch(centre,0,.128f,shade);
                    foreach(int j in signs)
                        Stitch(centre+V(.066f*j,.0009f,.047f),j*.86f,.069f,warm);
                }
                for(int k=-24;k<=24;k++)
                {
                    var start=c+V(k*.097f,.026f,s*4.369f);
                    var end=start+V(.014f*Sin(k),-.012f,s*(.079f+.016f*Sin(7*k)));
                    m.Face(start,end,end+V(.021f,0,0),start+V(.03f,0,0),flax);
                }
                m.Box(c+V(s*2.005f,.03f,0),V(.013f,.005f,8.28f),marigold);
                m.Box(c+V(s*1.975f,.03f,0),V(.023f,.005f,8.28f),shade);
            }
            for(int i=-2;i<=2;i++)for(int j=-5;j<=5;j++)
            {
                var den=c+V(i*.686f,.03f,j*.67f);
                for(int k=0;k<6;k++)
                {
                    float a=k*PI/3;
                    Stitch(den+Ring(a)*.091f,a,.073f,Color.Lerp(field,shade,.61f));
                }
                Stitch(den,0,.038f,warm);
            }
            m.surface=FinishID.Auto;
        }

        static void BedroomTrim(BayMesh m)
        {
            m.surface=FinishID.Oak;
            foreach(int s in signs)
            {
                var basePt=V(7.823f*s,0,14.736f);
                m.Box(basePt+Up(.136f),V(.102f,.249f,10.513f),walnut);
                m.Box(basePt+Up(.282f),V(.106f,.036f,10.513f),cherry);
                m.Box(basePt+Up(.838f),V(.13f,.062f,10.513f),cherry);
                m.Box(basePt+Up(.779f),V(.088f,.056f,10.513f),walnut);
                for(int k=0;k<13;k++)
                    m.Box(basePt+V(0,.516f,.834f*(k-6)),V(.069f,.445f,.063f),cherry);
                m.Box(V(4.97f*s,.116f,19.818f),V(5.74f,.198f,.108f),walnut);
                m.Box(V(4.97f*s,.23f,19.816f),V(5.74f,.04f,.112f),cherry);
            }
            m.surface=FinishID.Auto;
        }

        void MakeBed(Transform f,BayMesh b,BayMesh m)
        {
            var bed=V(5,0,18.14f);
            // The collision outer face sits just inside the hanging cloth.
            b.surface=FinishID.Oak;
            b.Box(bed+Up(.309f),V(2.88f,.347f,2.645f),walnut);
            b.surface=FinishID.Linen;
            b.Box(bed+Up(.621f),V(2.858f,.299f,2.605f),flannel);
            b.surface=FinishID.Auto;
            m.surface=FinishID.Oak;
            foreach(int i in signs)foreach(int j in signs)
                BunFoot(m,bed+V(1.316f*i,.014f,1.197f*j),.109f);
            m.surface=FinishID.Oak;
            Board(m,bed+V(0,.159f,-1.322f),Quaternion.identity,2.881f,.051f,.067f,.016f,cherry);
            m.Box(bed+V(0,.201f,-1.332f),V(2.872f,.008f,.019f),marigold);
            foreach(int side in signs)
                m.Box(bed+V(side*1.424f,.518f,0),V(.065f,.089f,2.647f),cherry);
            Headboard(m,bed);
            m.surface=FinishID.Linen;
            Coverlet(m,bed);
            foreach(int s in signs)
                DownPillow(m,bed+V(s*.667f,.968f+.017f*s,.826f),.632f,.329f,.194f,Quaternion.Euler(-17,4*s,s*3),flannel);
            DownPillow(m,bed+V(.49f,1.052f,.426f),.342f,.216f,.163f,Quaternion.Euler(-53,-12,-7),C(0xa34c4b));
            var bedside=bed+V(-2.11f,0,.57f);
            Block(f,bedside+Up(.43f),V(.886f,.86f,.967f));
            Drawers(m,bedside,.825f,.9f,3);
            m.surface=FinishID.Oak;
            m.Box(bedside+Up(.791f),V(.864f,.048f,.941f),cherry);
            Board(m,bedside+Up(.836f),Quaternion.identity,.887f,.053f,.965f,.02f,walnut);
            LinenLamp(m,bedside+Up(.863f),1);
            var story=bedside+V(.092f,.905f,-.351f);
            var spin=Yaw(-6)*Quaternion.Euler(0,0,-90);
            UsedBook(m,story,spin,.072f,.273f,.18f,lapis,FinishID.Linen);
            m.surface=FinishID.Linen;
            m.Box(story+V(.141f,.039f,.096f),V(.081f,.006f,.071f),marigold,Yaw(39));
            m.Box(story+V(.141f,.042f,.096f),V(.054f,.005f,.049f),lapis,Yaw(39));
            m.Box(story+V(.099f,0,-.024f),V(.017f,.006f,.063f),piping,Yaw(-6));
            Curtains(m,1);Curtains(m,-1);
            m.surface=FinishID.Auto;
        }

        // Asha's field sheets. The metal dividers rest on one corner, but
        // the opposite edge still remembers being rolled in a survey case.
        static void Survey(BayMesh m,Vector3 centre)
        {
            var q=Yaw(-12);
            Vector3 Pt(float u,float v)
            {
                float curl=Pow(u,10)*(.039f+.061f*(1-v));
                return centre+q*V(u-.48f-.027f*u*curl,.014f+curl+.007f*Sin(12*u+v),(.5f-v)*.755f);
            }
            m.surface=FinishID.Paper;
            m.Box(centre+Up(.002f),V(.947f,.004f,.722f),flax,Yaw(3));
            Fabric(m,28,12,Pt,(u,v)=>Color.Lerp(flax,flannel,Sin(PI*u)));
            // Cartographic linework and bearings follow the curvature.
            var pencil=C(0x70514b);
            for(int k=0;k<6;k++)
            {
                float v=.152f+k*.107f;
                Threading(m,t=>Pt(.051f+.883f*t,v)+Up(.001f),24,.0016f,C(0xbb8659));
                Threading(m,t=>Pt(.12f+k*.143f,.085f+t*.691f)+Up(.001f),10,.0016f,C(0xbb8659));
            }
            for(int k=0;k<4;k++)
                Threading(m,t=>Pt(.384f+Cos(t*PI*2)*(.153f+.013f*k+.028f*Sin(37*t)),.461f+Sin(t*PI*2)*(.209f+.019f*k+.036f*Sin(24*t)))+Up(.0018f),42,.0024f,pencil);
            Threading(m,t=>Pt(.49f+t*.493f,.39f+.02f*Sin(19*t)+.29f*t)+Up(.0024f),24,.006f,azureInk);
            for(int i=0;i<4;i++)
            {
                float u=.13f+i*.18f;float v=.53f-.27f*Sin(i*1.17f);
                var point=Pt(u,v)+Up(.004f);
                m.Pole(point,point+Up(.002f),.022f,.004f,piping,8);
                Threading(m,t=>Pt(.754f+t*(u-.754f),.68f+t*(v-.68f))+Up(.0026f),20,.0022f,piping);
            }
            // The surveyor's signature appears in matching blue ink.
            Threading(m,t=>Pt(.1f+t*.237f,.878f+.025f*Sin(36*t)+.021f*Cos(t*7))+Up(.002f),36,.0032f,azureInk);
            m.surface=FinishID.Brass;
            var pivot=centre+V(-.467f,.029f,-.146f);
            foreach(int i in signs)
            {
                var end=pivot+V(.125f+.058f*i,-.014f,-.146f+.054f*i);
                m.Pole(pivot,end,.012f,.007f,marigold,9);
                m.Pole(end,end+(end-pivot)*.21f,.007f,.001f,dark,6);
            }
            m.Pole(pivot-Up(.009f),pivot+Up(.009f),.032f,.032f,marigold,19);
            m.Pole(pivot,pivot+Up(.013f),.013f,.012f,ink,10);
            m.surface=FinishID.Auto;
        }
        static readonly Color azureInk=C(0x255977);
        static void StudyBooks(BayMesh m,Vector3 centre)
        {
            m.surface=FinishID.Oak;
            m.Box(centre+V(0,1.637f,.21f),V(4.847f,3.218f,.06f),walnut);
            foreach(float x in new[]{-2.391f,0f,2.391f})
            {
                m.Box(centre+V(x,1.637f,0),V(.07f,3.24f,.541f),cherry);
                m.Box(centre+V(x,1.637f,-.266f),V(.091f,3.24f,.038f),cider);
                m.Box(centre+V(x,1.637f,-.288f),V(.036f,3.24f,.013f),cherry);
            }
            var covers=new[]{lapis,cabernet,jade,C(0x834d37),C(0x396064),ink,C(0xc99254)};
            for(int k=0;k<=6;k++)
            {
                var shelf=centre+Up(.097f+.517f*k);
                m.surface=FinishID.Oak;
                m.Box(shelf,V(4.79f,.051f,.536f),cherry);
                m.Box(shelf-V(0,0,.267f),V(4.77f,.023f,.037f),cider);
                if(k==6)continue;
                foreach(int side in signs)
                {
                    float x=2.34f;
                    for(int n=0;n<14;n++)
                    {
                        int index=n+14*(k*2+(side+1)/2);
                        float w=.119f+.062f*Cos(index*6.78f);
                        float h=.344f+.082f*Sin(index*2.4f);
                        float depth=.352f+.048f*Sin(8*index);
                        Color cover=covers[(index*5+k)%covers.Length];
                        var q=Quaternion.Euler(0,0,n==13?side*15:0);
                        var basePt=shelf+V(side*(x-w*.5f),.029f+(n==13?.024f:0),-.219f+.024f*Sin(index*2));
                        Vector3 Spine(float y)=>basePt+q*Up(y*h);
                        m.surface=n%3==0?FinishID.Linen:FinishID.Leather;
                        m.Box(Spine(.5f)+V(0,0,depth*.5f),V(w,h,depth),cover,q);
                        m.surface=FinishID.Paper;
                        m.Box(Spine(.5f)+V(0,.003f,depth*.52f),V(w*.84f,h-.004f,depth*.864f),flax,q);
                        m.surface=FinishID.Brass;
                        foreach(float s in new[]{.09f,.74f,.91f})
                            m.Box(Spine(s),V(w*.977f,.008f,.008f),marigold,q);
                        m.Box(Spine(.544f),V(w*.517f,h*.094f,.011f),flax,q);
                        x-=w+.007f;
                        if(x<.407f)break;
                    }
                }
            }
            m.surface=FinishID.Oak;
            m.Box(centre+Up(3.261f),V(4.96f,.094f,.642f),cherry);
            m.Box(centre+Up(3.337f),V(5.03f,.057f,.704f),walnut);
            m.surface=FinishID.Auto;
        }

        void AshaDesk(Transform f,BayMesh m)
        {
            // Keep the shared scenery random sequence of the former two
            // shelves: 61 volumes with two draws per volume, twice.
            for(int i=0;i<244;i++)J();
            var basePt=V(-5,0,17.84f);
            var top=basePt+Up(.86f);
            Block(f,basePt+Up(.43f),V(3.54f,.86f,1.34f));
            foreach(int side in signs)Drawers(m,basePt+V(side*1.219f,0,0),.88f,1.123f,3);
            m.surface=FinishID.Oak;
            m.Box(top-Up(.07f),V(3.452f,.068f,1.264f),walnut);
            m.Box(top-Up(.036f),V(3.508f,.03f,1.301f),cider);
            Board(m,top-Up(.015f),Quaternion.identity,3.54f,.03f,1.34f,.012f,cherry);
            m.surface=FinishID.Leather;
            m.Box(top+Up(.002f),V(1.978f,.006f,1.092f),C(0x365154));
            // The leather is worn through to tan exactly where the
            // wrist rests. Feather the perimeter into the older finish.
            Fabric(m,40,28,(u,v)=>top+V((u-.5f)*1.977f,.006f,(.5f-v)*1.091f),
                (u,v)=>{
                    float wear=Exp(-86*(u-.71f)*(u-.71f)-153*(v-.86f)*(v-.86f));
                    return Color.Lerp(C(0x365154),C(0x97784d),wear*(.76f+.102f*Sin(139*u+33*v)));
                });
            foreach(int side in signs)
            {
                m.Box(top+V(0,.006f,side*.51f),V(1.917f,.003f,.008f),marigold);
                m.Box(top+V(side*.958f,.006f,0),V(.008f,.003f,1.019f),marigold);
            }
            Survey(m,top+V(-.132f,.008f,.037f));
            Cup(m,top+V(-1.271f,.001f,-.23f),true);
            LinenLamp(m,top+V(1.28f,0,.26f),1.09f);
            var well=top+V(.795f,.007f,.29f);
            m.surface=FinishID.Porcelain;
            m.Pole(well,well+Up(.094f),.076f,.069f,ink,8);
            m.Pole(well+Up(.092f),well+Up(.119f),.069f,.047f,azureInk,8);
            m.surface=FinishID.Brass;
            m.Pole(well+Up(.119f),well+Up(.143f),.052f,.052f,marigold,16);
            m.Pole(well+Up(.14f),well+Up(.145f),.037f,.037f,ink,16);
            m.Pole(well+Up(.127f),well+V(.103f,.44f,-.013f),.007f,.014f,cherry,12);
            m.surface=FinishID.Auto;
            var shelf=V(-5,0,19.44f);
            Block(f,shelf+Up(1.66f),V(4.89f,3.32f,.589f));
            StudyBooks(m,shelf);
        }
    }
}
