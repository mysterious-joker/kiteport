using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

// The wagon at the first crossing, the loading bay and the mill yard
// share wheelwright's hardware and the chalk, weave and metal of Aurelia.
public sealed partial class BayIsland
{
    internal void PlainsFire(float u)=>glade?.Firelight(u);

    sealed partial class CanopyWalk
    {
        Transform sparks;
        void TrialRoads()
        {
            Copper();Flush("Grass sea • three bends");
            Harbor();Flush("Port Meridian • dry dock workshops");
            MillYard();Flush("Lionwind • grist yard");
            Edges();
        }
        void Wagon(Vector3 p,float yaw)
        {
            Quaternion turn=Yaw(yaw);
            Vector3 P(float x,float y,float z)=>p+turn*V(x,y,z);
            frame.surface=close.surface=FinishID.Oak;
            Solid(P(0,.69f,0),V(2,1.46f,3.08f),turn);
            frame.Box(P(0,.72f,0),V(1.62f,.21f,2.97f),timber,turn);
            foreach(int s in sides)
            {
                Rod(frame,P(.43f*s,.68f,1),P(.57f*s,.49f,2.46f),.092f,oak);
                for(int k=0;k<3;k++)
                    frame.Box(P((.8f+.039f*k)*s,.85f+.218f*k,0),V(.09f,.19f,3.02f),oak*Pick(.79f,1.11f),turn);
                foreach(int i in sides)
                {
                    Rod(frame,P(s*.84f,.64f,i*1.33f),P(s*.96f,1.54f,i*1.33f),.1f,timber);
                    close.Box(P(s*.96f,1.4f,i*1.33f),V(.12f,.106f,.117f),iron,turn);
                    var hub=P(1.054f*s,.587f,i*.91f);
                    Vector3 Rim(int k,float r)=>hub+turn*V(0,r*Sin(k*PI/12),r*Cos(k*PI/12));
                    for(int k=0;k<24;k++)
                    {
                        Rod(frame,Rim(k,.535f),Rim(k+1,.535f),.087f,timber);
                        Rod(close,Rim(k,.579f),Rim(k+1,.579f),.034f,iron);
                        if(k%2==0)Rod(frame,hub,Rim(k,.515f),.063f,oak);
                    }
                    frame.Pole(P(0,.587f,i*.91f),hub,.066f,.094f,iron);
                    close.Pole(hub,hub+turn*V(s*.105f,0,0),.144f,.124f,brass,12);
                }
                frame.Box(P(0,.97f,s*1.464f),V(1.6f,.31f,.093f),timber,turn);
            }
            frame.surface=FinishID.Linen;
            for(int k=0;k<9;k++)
            {
                var at=P(k>5?0:(k%2-.5f)*.78f,k>5?1.51f:1.056f,(k>5?k-7:k/2-1)*.844f);
                frame.Oval(at,V(.423f,.293f,.453f),Color.Lerp(cream,C(0x9e8155),Pick(.04f,.71f)),11,6,.089f);
                frame.Pole(at+Up(.243f),at+V(.048f,.366f,0),.058f,.114f,cream,7);
                close.Pole(at+Up(.241f),at+Up(.287f),.075f,.074f,timber,7);
            }
            frame.surface=FinishID.Oak;
        }

        // Four folded blades per tuft. Lean changes with local slope, seed
        // heads are sparse, the base stays fixed in gusts.
        void Meadow(Vector3 p,float h,bool dry,int bloom)
        {
            close.surface=FinishID.Leaf;
            Color dark=dry?C(0x8c7239):C(0x304e2d), pale=dry?C(0xffcd65):C(0xbccc58);
            for(int i=0;i<14;i++)
            {
                float angle=i*2.4f+h*22;
                var foot=p+Ring(angle)*Pick(.024f,.469f);
                var tip=foot+Ring(angle)*h*Pick(.29f,1.023f)+Up(h*Pick(.43f,1.57f));
                var side=Ring(angle+1.571f)*h*.071f;
                var normal=(Vector3.up-Ring(angle)).normalized;
                var middle=Vector3.Lerp(foot,tip,.46f)+Up(h*.194f);
                var tint=Color.Lerp(dark,pale,Pick(.45f,.99f));
                int k=close.Point(foot-side,normal,dark);
                close.Point(middle-side,normal,tint*.82f,.23f);
                close.Point(middle+side,normal,tint,.23f);
                close.Point(foot+side,normal,dark);
                close.Point(tip,normal,tint,.63f);
                close.Quad(k,k+1,k+2,k+3);
                close.Tri(k+1,k+4,k+2);
            }
            if(bloom==0)return;
            for(int j=0;j<4;j++)
            {
                float a=j*2.4f;
                var at=p+Ring(a)*.326f+Up(h*Pick(1.25f,1.88f));
                close.Pole(p,at,.011f,.006f,dark,4);
                close.Oval(at,V(.04f,.052f,.039f),straw,6,3);
                for(int i=0;i<5;i++)
                {
                    var axis=Ring(i*1.257f+a)*.115f+Up(.041f+.035f*Cos(i+2*a));
                    var across=Vector3.Cross(Vector3.up,axis)*.33f;
                    close.Face(at-across*.29f,at+axis-across,at+axis+across,at+across*.29f,C(bloom));
                }
            }
        }
        void Caravan(Vector3 p,float r,float phase)
        {
            const int n=28;
            frame.surface=FinishID.Linen;
            Vector3 At(int k,float h,float f)=>p+Ring(k*2*PI/n)*r*f+Up(h);
            for(int k=0;k<n;k++)
            {
                var canvas=(k%2==0?cream:cream*.93f);
                if(k>=2 && k<n-2)
                {
                    frame.Face(At(k,0,1),At(k+1,0,1),At(k+1,2.49f,.968f),At(k,2.49f,.968f),canvas);
                    close.Face(At(k,.31f,1.008f),At(k+1,.31f,1.008f),At(k+1,.51f,1.008f),At(k,.51f,1.008f),C(0x973f26));
                    Solid((At(k,1.22f,1)+At(k+1,1.22f,1))*.5f,V(r*.23f,2.47f,.115f),Yaw((k+.5f)*360/n));
                    frame.Pole(At(k,0,.949f),At(k,2.45f,.942f),.039f,.028f,oak,5);
                }
                frame.Face(At(k,2.35f,1.094f),At(k+1,2.35f,1.094f),At(k+1,3.52f,.165f),At(k,3.52f,.165f),canvas);
                frame.Pole(At(k,2.35f,1.094f),At(k+1,2.35f,1.094f),.068f,.068f,timber,6);
                if(k%2==0)shine.Pole(At(k,2.35f,1.095f),At(k,3.54f,.165f),.018f,.012f,C(0xf2ac5c),4);
                if(k%4==0 && k!=0)close.Pole(At(k,2.35f,1.094f),At(k,0,1.31f),.018f,.012f,oak,5);
            }
            frame.Pole(p+Up(3.5f),p+Up(3.92f),r*.184f,.07f,C(0x863c30),18);
            frame.Pole(p+Up(3.83f),p+Up(5.8f),.049f,.024f,oak);
            Standard(p+Up(5.8f),phase);
            Lantern(p+V(-r*.48f,1.43f,r*.85f));
            var bench=p+V(0,.51f,-r*.52f);
            frame.surface=FinishID.Oak;
            frame.Box(bench,V(2,.102f,.74f),oak);
            Solid(bench-Up(.246f),V(2,.532f,.74f));
            foreach(int s in sides)
            {
                frame.Box(bench+V(.84f*s,-.281f,0),V(.14f,.498f,.62f),timber);
                frame.Oval(bench+V(.73f*s,.334f,0),V(.221f,.295f,.23f),C(0xba572e));
            }
            Lantern(bench+Up(.032f));
            frame.surface=FinishID.Linen;
            frame.Box(p+Up(.029f),V(1.86f,.037f,2.4f),C(0xae5039));
            foreach(int s in sides)close.Box(p+V(s*.83f,.053f,0),V(.055f,.016f,2.3f),straw);
        }
        void Standard(Vector3 p,float phase)
        {
            frame.surface=FinishID.Linen;
            for(int i=0;i<=13;i++)
            {
                float u=i/13f;
                var at=p+V(2.19f*u,-u*.43f+.16f*Sin(u*5),.32f*Sin(7*u+phase));
                int k=frame.Point(at,Vector3.back,C(0xc6371c),u);
                frame.Point(at-Up(.74f-.43f*u),Vector3.back,C(0xf5913f),u);
                if(i>0)frame.Quad(k-2,k-1,k+1,k);
            }
        }
        void Copper()
        {
            // Keep the last eight metres bare around the three-bend rubbing.
            var camp=V(-1270,16,-1350);
            frame.surface=FinishID.Soil;
            // The channel reproduces the recorder's three half-waves.
            // The gravel margins share its centre line. Both gradients end
            // eight metres south of the totem and the grass stays outside.
            float Channel(float i)=>1.85f*Sin(3*PI*i/55);
            float Width(float i)=>2.45f+.31f*Cos(i*.48f)+.113f*Sin(2.74f*i);
            Vector3 Bend(float i,float edge)=>camp+V(Channel(i)+edge,.018f,-63+i);
            Color ironSand=C(0xb07044), paleSand=C(0xedbd71);
            for(int i=0;i<55;i++)
            {
                float w=Width(i),v=Width(i+1);
                for(int band=0;band<=12;band++){
                    float f=band/6f-1;
                    for(int j=0;j<2;j++){
                        float iron=.46f+.27f*Sin(i*.24f+2*f)+.21f*Sin((i+j)*.71f+6*f)+.12f*Abs(f);
                        var q=Bend(i+j,(j==0?w:v)*f);
                        int k=frame.Point(q,Vector3.up,Color.Lerp(ironSand,paleSand,iron));
                        if(j==1&&band>0)frame.Quad(k-3,k-2,k,k-1);
                    }
                }
                foreach(int s in sides)
                {
                    float lane=s*.94f+.061f*Cos(i*.73f);
                    float next=s*.94f+.061f*Cos((i+1)*.73f);
                    frame.Face(Bend(i,lane-.069f)+Up(.009f),Bend(i+1,next-.069f)+Up(.009f),
                        Bend(i+1,next+.069f)+Up(.009f),Bend(i,lane+.069f)+Up(.009f),C(0xad714b));
                    for(int k=0;k<3;k++){
                        float u=i+.32f*k;
                        float q=Width(u);
                        var a=Bend(u,s*(q-.29f));
                        var d=Bend(u+.39f,s*(Width(u+.39f)-.29f));
                        var r=Vector3.right*(s*(.55f+.18f*Sin(2.74f*i+3*k)));
                        frame.Face(a+Up(.009f),d+Up(.009f),d+r-Up(.021f),a+r-Up(.021f),paleSand*(.94f+.06f*Cos(5*i+k)));
                    }
                }
            }
            // Two hoofprints, a split in each toe and a staggered stride.
            // A few old prints remain under the wagon's lighter running line.
            close.surface=FinishID.Soil;
            for(int i=0;i<87;i++){
                if(i%19>14)continue;
                float t=.619f*i;
                var p=Bend(t,.16f*(i%2==0?-1:1)+.37f*Sin(.29f*t));
                var q=Yaw(20*Cos(3*PI*t/55));
                foreach(int s in sides){
                    var a=p+q*V(.052f*s,.008f,.017f);
                    close.Oval(a,V(.041f,.008f,.103f),C(0x8a5037),6,3,.047f);
                    close.Oval(a+q*V(.023f*s,-.001f,-.113f),V(.043f,.022f,.034f),C(0xd29559),5,3);
                }
            }
            Wagon(camp+V(-9,0,-30),-8);
            Caravan(camp+V(-16,0,-34),3.5f,.1f);
            Caravan(camp+V(11,0,-24),3.86f,1.32f);
            Caravan(camp+V(19,0,-20),2.94f,2.12f);
            for(int i=0;i<8;i++)
            {
                var pole=camp+V((i%2==0?1:-1)*(4.96f+Abs(i-4)*.75f),0,-48+i*5);
                frame.Pole(pole,pole+Up(4.85f),.071f,.031f,timber,6);
                Standard(pole+Up(4.83f),i*.38f);
                Cloth(pole-Up(.51f),pole+Up(2.61f),V(6,.03f,.45f),C(0xe9bb8e),2);
            }
            for(int k=0;k<630;k++)
            {
                float z=Pick(-64,-6);
                float offset=Pick(3.1f,19);
                var p=camp+V(offset*(k%2==0?1:-1)+Sin((z+63)*.16f)*1.56f,0,z);
                if((p-(camp+V(-16,0,-34))).sqrMagnitude<14 || (p-(camp+V(11,0,-24))).sqrMagnitude<17
                    || (p-(camp+V(19,0,-20))).sqrMagnitude<10)continue;
                Meadow(p,Pick(.14f,.47f),true,k%19==0?0xffeca6:k%31==0?0xad9bfc:0);
            }
            // Tall oat bands break round each camp and the grazed strip
            // beneath the herd. A small independent seed keeps the rest of
            // the world's placement stable. The lee blades lean away from
            // the same gust used by the pole pennants and cloth awnings.
            var currents=new System.Random(152903);
            float Drift(float lo,float hi)=>Lerp(lo,hi,(float)currents.NextDouble());
            bool CampFoot(float x,float z)=>
                (x+16)*(x+16)+(z+34)*(z+34)<17.67f ||
                (x-11)*(x-11)+(z+24)*(z+24)<20.7f ||
                (x-19)*(x-19)+(z+20)*(z+20)<13.83f ||
                Abs(x+9)<1.84f && Abs(z+30)<2.47f;
            foreach(int strip in new[]{-1,0,1}){
                var grass=new BayMesh{surface=FinishID.Leaf};
                int count=strip==0?2950:2210;
                for(int i=0;i<count;i++){
                    float z=strip==0?Drift(-71,-7):Drift(-77,34);
                    float x=strip==0?Drift(-20,20):strip*Drift(20,63);
                    float path=Abs(x-Channel(63+z))-Width(63+z);
                    if(z< -7 && path<.44f || CampFoot(x,z) || z>0 && Abs(x)<35)continue;
                    float speck=PerlinNoise(.143f*x+.036f*z+14,.241f*z+81);
                    float field=PerlinNoise(.054f*x+.021f*z+21,.116f*z+74);
                    float density=.29f*speck+.71f*field;
                    if(density<.24f)continue;
                    float height=(.227f+1.18f*density*density)*Drift(.72f,1.36f)*Lerp(.65f,1,InverseLerp(.4f,3,path));
                    var foot=camp+V(x,-.037f,z);
                    var pigment=Color.Lerp(C(0x7f5728),C(0x687237),1.8f*(speck-.28f));
                    var seedColor=Color.Lerp(C(0xca732f),C(0xffec93),.54f*density+.46f*speck);
                    int stems=strip==0?4:3;
                    for(int j=0;j<stems;j++){
                        float turn=(j*2.4f+i*.77f)+1.74f*field;
                        var dir=Ring(turn);
                        var start=foot+dir*.079f;
                        var side=Ring(turn+PI*.5f)*Drift(.033f,.096f);
                        var end=start+(dir*Drift(.157f,.529f)+V(.185f,Drift(.73f,1.18f),.118f))*height;
                        var mid=Vector3.Lerp(start,end,.56f)+Up(.107f*height);
                        var normal=(Vector3.up-dir).normalized;
                        var k=grass.Point(start-side,normal,pigment*.66f);
                        grass.Point(start+side,normal,pigment*.68f);
                        grass.Point(mid+side*.61f,normal,pigment,.263f);
                        grass.Point(mid-side*.61f,normal,Color.Lerp(pigment,seedColor,.63f),.304f);
                        grass.Point(end,normal,seedColor,.71f);
                        grass.Quad(k,k+1,k+2,k+3);grass.Tri(k+3,k+2,k+4);
                        if(j!=0||speck<.54f)continue;
                        var tip=end+V(.094f,.247f,.038f)*height;
                        var seed=Vector3.Lerp(end,tip,.46f);
                        int a=grass.Point(end,normal,straw,.71f);
                        grass.Point(seed+side*.64f,normal,seedColor,.784f);
                        grass.Point(tip,normal,cream,.864f);
                        grass.Point(seed-side*.64f,normal,seedColor,.784f);
                        grass.Quad(a,a+1,a+2,a+3);
                    }
                }
                Batch(grass,"Copper • lee and windward oat beds",surface,false,false);
            }
            // Frayed shallows wrap the existing seasonal pool. Leave the
            // middle quiet for the reflection and grazing silhouettes.
            for(int i=0;i<118;i++){
                float a=Drift(-1.24f,1.24f)+(i%2==0?0:PI);
                var q=camp+V(32.3f*Cos(a),0,19+14.73f*Sin(a));
                close.surface=FinishID.Soil;
                close.Oval(q,V(Drift(.41f,1.32f),Drift(.168f,.617f),Drift(.46f,1.48f)),C(0xb3895f)*Drift(.66f,.98f),8,4,.21f);
                for(int j=0;j<8;j++){
                    var d=Ring(j*2.41f);
                    var foot=q+d*.53f;
                    var tip=foot+d*Drift(.11f,.48f)+Up(Drift(.69f,1.42f));
                    BayIsland.Blade(close,foot,Vector3.Lerp(foot,tip,.67f)+Up(.124f),tip,.093f,C(0x536135),C(0xb5ad48),.712f);
                }
            }
            var fire=new BayMesh{surface=FinishID.Glow};
            for(int i=0;i<94;i++)
            {
                var p=V(Pick(-1282,-1260),Pick(16.5f,21.9f),Pick(-1377,-1371));
                fire.Pole(p,p+V(.029f,.092f,0),.019f,.004f,C(0xff8241),4);
            }
            sparks=Batch(fire,"Embers • prologue only",lamp,false,false);
            sparks.gameObject.SetActive(false);
        }
        public void Firelight(float u)
        {
            bool active=u>=0&&u<1;
            Shader.SetGlobalFloat("_NeralCampGlow",active?2.85f*(1-u):0);
            if(sparks.gameObject.activeSelf!=active)sparks.gameObject.SetActive(active);
            if(active)sparks.localPosition=V(2*u,-2.45f*u,0);
        }
    }
}
