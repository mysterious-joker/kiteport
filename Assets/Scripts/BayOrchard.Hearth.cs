using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // One continuous profile, from stipe to lamellae to turned-under lip.
    // Ripple and tilt are evaluated once per spoke so the gills meet the skin.
    static void Bonnet(BayMesh m, Vector3 center,float radius,float height, Color tint,float offset,int folds)
    {
        float[] width={.001f,.38f,.54f,.67f,.84f,.977f,1,.94f,.85f,.73f,.6f,.48f,.32f,.16f,.001f};
        float[] rise={-.27f,-.245f,-.18f,-.09f,-.056f,-.055f,.011f,.104f,.18f,.34f,.57f,.74f,.89f,.97f,1};
        int n=width.Length;
        var chalk=C(0xffe6b3);
        for(int i=0;i<=folds*2;i++){
            float a=i*PI/folds;
            var d=Ring(a);var side=Ring(a+PI*.5f);
            float b=.098f*Sin(a*3+offset)+.042f*Sin(7*a+.3f)+.021f*Cos(11*a-offset);
            float wave=.088f*Sin(2*a+offset)+.039f*Sin(5*a+3*offset)+.017f*Sin(9*a);
            for(int j=0;j<n;j++){
                float r=width[j],u=Max(0,rise[j]),fold=i%2==1?1:0;
                float scallop=j>1&&j<=4?fold*.021f:0;
                float y=height*(u+Min(0,rise[j]))+radius*(r*wave-scallop);
                var p=center+Vector3.up*y+radius*(d*r*(1+b)+Ring(offset)*u*u*.19f);
                float delta=rise[Min(n-1,j+1)]-rise[Max(0,j-1)];
                float dr=width[Max(0,j-1)]-width[Min(n-1,j+1)];
                var normal=(Vector3.up*(dr*radius)+d*delta*height+(j>1&&j<=4?side*(fold-.5f)*radius*.4f:Vector3.zero)).normalized;
                var col=j<5?chalk*(.53f+.29f*fold+.08f*r):Color.Lerp(chalk,tint,Line(j,5,8))*(.94f+.12f*Sin(a*8)+.11f*Cos(3*a+u*3));
                int k=m.Point(p,normal,col,new Vector2(a*radius,radius*(j<6?r:1+u)),side);
                if(i>0&&j>0)m.Quad(k-n-1,k-1,k,k-n);
            }
        }
    }

    sealed partial class CanopyWalk
    {
        readonly Hazelkin[] neighbours=new Hazelkin[5];
        static readonly int[] barkTone={0xb55628,0x8a422b,0xb18a42,0x6c5868,0x9f3a2b,0x527e67};
        void SixGardens()
        {
            for(int i=0;i<6;i++){
                House(i);
                if(i<5)neighbours[i]=new Hazelkin(root,surface,"Sporelight • neighbours",4+i);
                if(i%2==1)Flush("Rain gardens • "+(i/2+1));
            }
            for(int j=0;j<112;j++){
                float z=-879+j*.658f,x=453+.62f*Sin(j*.134f);
                frame.surface=FinishID.Paving;
                for(int k=-2;k<=2;k++){
                    var p=V(x+.735f*k+.24f*(j%2),12,z);
                    frame.Oval(p,V(Pick(.419f,.535f),.056f,Pick(.35f,.42f)),Color.Lerp(C(0xc09570),C(0xe9c792),Pick(.1f,.9f)),8,4,.09f);
                }
                foreach(int s in sides){
                    var p=Soil(453+s*Pick(4.8f,10.5f),z);
                    bool skip=false;
                    for(int i=0;i<6;i++)skip|=(p-CapOrigin(i)).sqrMagnitude<31||Abs(CapDoor(i).z-z)<2.51f;
                    if(skip)continue;
                    if(j%7==2)Ginger(p,Pick(.68f,1.34f),j);
                    else BellTown.Spray(close,p,Pick(.22f,.76f),Color.Lerp(leaf,C(0xb9bf55),Pick(0,.7f)),j,11);
                    if(j%6!=0)continue;
                    for(int k=0;k<4;k++){
                        var a=p+Ring(k*2.4f)*.42f;
                        float h=Pick(.24f,.71f);
                        close.Pole(a,a+Up(h),.066f,.039f,cream,7);
                        Bonnet(close,a+Up(h),h*.46f,h*.29f,k==0?straw:C(0xb75927),k,10);
                    }
                }
            }
            Flush("The potters' path");
        }
        void House(int id)
        {
            var p=CapOrigin(id);var q=CapTurn(id);
            Vector3 At(float x,float y,float z)=>p+q*V(x,y,z);
            var tone=C(barkTone[id]);
            float high=6.28f+.93f*Sin(3.7f*id);
            float height=4.19f+1.05f*Cos(id*2.2f);
            float r=6.29f+.39f*Cos(id);
            var roofs=new BayMesh{surface=FinishID.Leather};
            var fixtures=new BayMesh{surface=FinishID.Oak};
            Bonnet(roofs,p+Up(high),r,height,tone,id*2.5f,86);
            int side=id%3==0?1:-1;
            for(int i=0;i<2+(id%2);i++){
                float s=i==0?side:-side;
                var foot=At(s*(i==2?4.07f:5.12f),0,i==0?1.71f:i==1?-1.84f:-3.66f);
                float h=i==0?4.26f:i==1?high+.56f:2.31f;
                var top=foot+q*V(.48f*s,h,.64f);
                var neck=Vector3.Lerp(foot,top,.79f)-Up(.41f);
                frame.surface=FinishID.Plaster;
                frame.Pole(foot-Up(.42f),neck,1.22f,.69f,cream,15);
                frame.Pole(neck,top,.69f,1.36f,cream,15);
                Solid(foot+Up(h*.5f),V(1.62f,h,1.67f));
                Bonnet(roofs,top,i==2?2.23f:3.63f,1.81f+.81f*Sin(id+i),Color.Lerp(tone,straw,i*.19f),id+i,41);
                for(int k=0;k<7;k++){
                    var a=foot+Ring(k*.89f);
                    var b=a+Ring(k*.89f)*Pick(.32f,1.58f);
                    if((b-p).sqrMagnitude<26)continue;
                    Limb(frame,neck,a,Soil(b.x,b.z)-Up(.26f),.193f,.39f,C(0xa98e61),5,9);
                    BellTown.Spray(close,b,.59f,leaf,k,12);
                }
            }
            Batch(roofs,"Dappled cap • rain shelter "+id,surface,true,true,true);
            // Dwarf limestone courses carry limewashed wattle. Actual open
            // glazing bays have a deep reveal and timber tracery on both faces.
            var tint=Color.Lerp(cream,C(0xfff8dc),.56f);
            frame.surface=FinishID.Oak;
            for(int i=-12;i<=12;i++){
                float x=i*.309f;
                frame.Box(At(x,-.022f,0),V(.302f,.12f,2*Sqrt(16-x*x)),Color.Lerp(oak,timber,Pick(.01f,.52f)),q);
            }
            fixtures.Pole(p+Up(3.92f),p+Up(high-.7f),4.08f,3.51f,timber,32,cream);
            for(int j=2;j<=22;j++){
                var turn=q*Yaw(j*15);var d=turn*Vector3.forward;
                var a=p+d*4;
                bool window=j==3||j==8||j==11||j==13||j==16||j==21;
                void Tile(float y,float w,float h,float deep,Color c)=>frame.Box(a+Up(y),V(w,h,deep),c,turn);
                frame.surface=FinishID.Plaster;
                if(!window)Tile(2.1f,1.09f,4.21f,.32f,tint);
                else{
                    Tile(.51f,1.09f,1.02f,.38f,tint);Tile(3.45f,1.1f,1.57f,.38f,tint);
                    frame.surface=FinishID.Oak;
                    Tile(1.01f,1.22f,.12f,.74f,timber);
                    Tile(2.68f,1.18f,.17f,.47f,timber);
                    Tile(1.84f,.057f,1.63f,.11f,oak);
                    Tile(1.91f,1.06f,.064f,.11f,oak);
                    Lantern(a+Up(1.08f)+d*.21f);
                }
                Solid(a+Up(2),V(1.11f,4,.32f),turn);
                var upright=p+turn*Yaw(-7.5f)*Vector3.forward*4.04f;
                frame.surface=FinishID.Oak;
                frame.Pole(upright,upright+Up(4.08f),.128f,.093f,timber,8);
                frame.Pole(upright+Up(3.24f),p+d*(r*.81f)+Up(high-.39f),.15f,.097f,oak,7);
                frame.Pole(upright+Up(3.32f),p+turn*Yaw(7.5f)*Vector3.forward*4.04f+Up(3.32f),.119f,.123f,timber,7);
                frame.surface=FinishID.Stone;
                for(int k=0;k<3;k++)
                    Tile(.111f+k*.25f,1.12f,.244f,Pick(.49f,.64f),Color.Lerp(rock,cream,Pick(.16f,.64f)));
                if(j%3==0){
                    var sill=p+d*4.52f;
                    for(int k=0;k<7;k++)Frond(close,sill,k*2.4f+j,Pick(.52f,1.18f),leaf,1.72f,1.33f);
                }
            }
            // Woven gallery wraps the threshold. Arc follows the lintel.
            frame.surface=FinishID.Oak;
            for(int j=0;j<15;j++){
                float a=j*PI/15,b=(j+1)*PI/15;
                Vector3 Arch(float t)=>At(1.52f*Cos(t),2.1f+1.25f*Sin(t),3.76f);
                frame.Pole(Arch(a),Arch(b),.176f,.174f,timber,9,oak);
                var v=Arch(a);var w=Arch(b);
                frame.Face(v,w,w+Up(4.12f+p.y-w.y),v+Up(4.12f+p.y-v.y),oak);
                var l=At((j-7)*.233f,3.96f,4.29f);
                frame.Box(l,V(.227f,.151f,2.32f),timber,q);
                var edge=l+q*V(0,.81f,1.07f);
                frame.Pole(l+q*V(0,0,1.07f),edge,.042f,.039f,oak,6);
                if(j<14)frame.Pole(edge,edge+q*V(.241f,0,0),.062f,.063f,timber,7);
                if(j%4==0)BellTown.Spray(close,edge-Up(.26f),.52f,leaf,j,16);
            }
            foreach(int s in sides){
                var post=At(1.54f*s,0,3.76f);
                frame.Pole(post,post+Up(2.21f),.21f,.16f,timber);
                frame.Pole(post+Up(2.15f),At(s*1.55f,3.98f,5.29f),.14f,.14f,oak);
                Lantern(At(s*1.77f,1.56f,4.17f));
                var vat=At(s*2.16f,0,4.34f);
                close.surface=FinishID.Copper;
                close.Pole(vat,vat+Up(.65f),.32f,.41f,C(0x816149),12);
                close.Pole(vat+Up(.61f),vat+Up(.68f),.45f,.446f,brass,16);
                close.Pole(vat+Up(.677f),vat+Up(.692f),.387f,.389f,jade,16);
                close.Pole(vat+Up(.72f),vat+Up(3.81f),.022f,.023f,brass,6);
                for(int k=0;k<13;k++){
                    var a=vat+Up(.81f+k*.238f);
                    close.Pole(a,a+Up(.09f),.032f,.083f,C(0x6c7751),7);
                }
            }
            for(int j=0;j<12;j++){
                var t=Vector3.Lerp(CapDoor(id),V(453,12,CapDoor(id).z-1),j/12f);
                frame.surface=FinishID.Paving;
                frame.Oval(t,V(.79f,.058f,1.1f),Color.Lerp(cream,rock,Pick(.15f,.46f)),9,4,.09f);
            }
            for(int j=0;j<34;j++){
                float a=2.4f*j+id;
                var v=p+Ring(a)*5+Up(high-.52f);
                if(j%3!=1)BellTown.Spray(frame,v,.82f,Color.Lerp(jade,leaf,Pick(.16f,.91f)),a,12);
            }
            // Warm hearth, curving benches, household stock, daybed and quilt.
            frame.surface=FinishID.Stone;
            fixtures.surface=FinishID.Stone;
            fixtures.Box(At(0,1.72f,-3.4f),V(1.64f,3.53f,.61f),rock,q);
            fixtures.Box(At(0,.13f,-2.96f),V(1.85f,.24f,1.13f),rock,q);
            fixtures.Box(At(0,1.44f,-3.1f),V(1.93f,.19f,.74f),oak,q);
            for(int j=0;j<9;j++){
                var a=At(0,2.17f+j*.61f,-3.51f);
                fixtures.Box(a,V(.91f,.602f,.89f),Color.Lerp(rock,cream,.31f+.12f*Sin(j)),q);
            }
            Batch(fixtures,"Vent house • interior "+id,surface,true,true,true);
            for(int j=0;j<10;j++){
                float y=.147f+j*.312f;
                foreach(int s in sides){
                    float x=(j<5?.71f:.309f)*s;
                    close.Box(At(x,y,-3.032f),V(j<5?.332f:.599f,.286f,.333f),Color.Lerp(rock,cream,Pick(.05f,.42f)),q);
                }
            }
            frame.Box(At(0,.73f,-3.05f),V(1.04f,1.26f,.19f),iron,q);

            for(int j=0;j<6;j++){
                var a=At((j-2.5f)*.132f,.342f,-2.776f+.075f*Sin(1.54f*j));
                close.Pole(a,a+q*V(-.064f,.16f,-.29f),.076f,.054f,timber,8,iron);
                shine.Oval(a+Up(.062f),V(.095f,.085f+.068f*Cos(j*1.36f),.084f),C(0xff5114),7,4);
                Cloth(a-Up(.24f),a+Up(.37f+.172f*Sin(j)),q*V(.119f,0,0),C(0xff9936),2);
            }
            for(int j=0;j<3;j++){
                frame.surface=FinishID.Oak;
                frame.Box(At(-2.94f,.79f+.51f*j,-.18f),V(1.01f,.098f,3.42f),oak,q);
                for(int k=0;k<8;k++){
                    var a=At(-2.81f,.841f+.51f*j,-1.58f+k*.385f);
                    var c=Color.Lerp(tone,cream,Pick(.04f,.78f));
                    close.surface=FinishID.Porcelain;
                    if(id%3==0){
                        close.Pole(a,a+Up(.224f),.096f,.14f,c);
                        close.Pole(a+Up(.224f),a+Up(.31f),.14f,.073f,c);
                        close.Pole(a+Up(.31f),a+Up(.34f),.073f,.085f,brass);
                    }else if(id%3==1){
                        close.Pole(a,a+Up(.214f),.08f,.035f,cream);
                        Bonnet(close,a+Up(.263f),.172f,.14f,c,k,9);
                    }else{
                        close.Box(a+Up(.173f),V(.35f,.355f,.292f),c,q);
                        close.Box(a+Up(.174f),V(.36f,.08f,.3f),cream,q);
                    }
                }
            }
            Solid(At(-2.94f,1,-.18f),V(1.01f,2.1f,3.42f),q);
            frame.Box(At(2.77f,.312f,.11f),V(1.25f,.62f,2.83f),timber,q);
            Solid(At(2.77f,.46f,.11f),V(1.25f,.94f,2.83f),q);
            frame.surface=FinishID.Linen;
            for(int i=0;i<16;i++){
                var a=At(2.78f,.661f,-1.16f+.165f*i);
                frame.Pole(a-q*Vector3.right*.59f,a+q*Vector3.right*.59f,.115f,.121f,i%5==0?cream:tone,9);
            }
            close.Oval(At(2.78f,.873f,-.91f),V(.39f,.18f,.39f),cream);
            Lantern(At(.59f,1.55f,-2.98f));
            HearthCraft(id,p,q,tone);

        }
        void HomeTick(float t){
            for(int i=0;i<neighbours.Length;i++){
                var door=CapDoor(i)+CapTurn(i)*V(i%2==0?-1.31f:1.31f,0,.8f);
                var at=V(i%2==0?448.8f:457.2f,12,CapDoor(i).z+1.08f);
                float a=Repeat(t*.038f+i*.237f,1);
                float f=Line(a,.08f,.43f)*(1-Line(a,.57f,.92f));
                var p=Vector3.Lerp(door,at,f);
                float bearing=Atan2(at.x-door.x,at.z-door.z)*Rad2Deg;
                neighbours[i].Act(p,bearing+180*(Line(a,.44f,.55f)+Line(a,.92f,1)),t,Line(f,.87f,.99f));
            }
        }
    }
}
