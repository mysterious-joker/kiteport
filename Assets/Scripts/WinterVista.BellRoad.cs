using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    void AlpineLanterns()
    {
        // Mark the last stretch of the windward path. The two cables stay
        // outside the tent openings and all three recording stations.
        foreach(int side in sides){
            Vector3 End(int i)=>Horn+V(side*(4.46f+.53f*Cos(i*3.81f)),0,-29.35f+i*5.63f);
            for(int i=0;i<5;i++){
                var p=End(i);
                m.surface=FinishID.Oak;
                m.Pole(p,p+up*2.82f,.108f,.08f,bark,9);
                m.Pole(p+up*2.71f,p+up*2.86f,.092f,.09f,gold);
                Stop(p+up*1.37f,V(.212f,2.8f,.212f));
                var arm=p+V(-.59f*side,2.37f,0);
                m.Pole(arm,p+V(.24f*side,2.37f,0),.061f,.072f,cedar);
                m.Pole(arm,p+up*2.78f,.022f,.025f,wood);
                m.Pole(arm,arm-up*.34f,.019f,.017f,steel);
                WarmLantern(m,arm-up*.97f,.556f);
                for(int j=0;j<7;j++){
                    float a=j*2*PI/7;
                    var b=p+Ring(a)*Brush(.34f,.54f);
                    m.surface=FinishID.Stone;
                    m.Oval(b,V(.32f,Brush(.22f,.52f),.343f),flint,7,4,.28f);
                    m.Oval(b+up*.264f,V(.31f,.177f,.31f),snow,8,4,.21f);
                }
                if(i==4)continue;
                Vector3 Hemp(float t)=>Vector3.Lerp(p,End(i+1),t)+up*(1.118f-.319f*Sin(t*PI));
                for(int j=0;j<18;j++){
                    var a=Hemp(j/18f);var b=Hemp((j+1)/18f);
                    m.surface=FinishID.Linen;
                    m.Pole(a,b,.027f,.027f,honey,6);
                    if(j%2==0){
                        Color dye=j%3==0?crimson:green;
                        int u=m.Point(a,Vector3.right,dye);
                        m.Point(b,Vector3.right,dye);
                        m.Point((a+b)*.5f+V(.13f,Brush(-.46f,-.31f),.06f),Vector3.right,dye,.76f);
                        m.Tri(u,u+1,u+2);
                    }
                }
            }
            // Stitched flaps follow the precise slope and length of the
            // original canvas. Hardware is set into the timber posts.
            var ridge=Horn+V(0,4.61f,-3.79f);
            m.surface=FinishID.Linen;
            for(int i=0;i<24;i++){
                var a=ridge+V(side*i*.196f,-.0523f*i,0);
                var b=ridge+V(side*(i+1)*.196f,-.0523f*(i+1),0);
                var c=crimson;
                m.Face(a,b,b-up*.267f,a-up*.24f,c);
                m.Pole(a-up*.203f,b-up*.203f,.02f,.02f,gold,5);
                m.Pole(a-up*.065f,b-up*.065f,.016f,.016f,linen,5);
                m.Oval(a+up*.133f,V(.153f,.112f,.191f),snow,7,5,.15f);
                if(i%4==2)m.Pole(a+up*.136f,a-up*Brush(.24f,.54f),.053f,.003f,frost,7,glass);
            }
            m.surface=FinishID.Copper;
            var end=Horn+V(side*4.4f,0,-3);
            for(int i=0;i<8;i++){
                var stem=end+up*(.33f+i*.357f);
                m.Pole(stem,stem+up*.056f,.129f,.132f,gold,12);
            }
            // Brass catches low light against the chipped leather cases.
            foreach(int s in sides){
                var p=Horn+V(3.746f*side,.57f,1.57f*side+s*.622f);
                m.Box(p+V(0,.227f,0),V(.989f,.036f,.088f),gold);
                m.Pole(p+V(-.512f*side,0,0),p+V(-.59f*side,0,0),.047f,.034f,brassTint,9);
            }
        }
        m.surface=FinishID.Slate;
        for(int j=0;j<33;j++){
            float x=1.16f*Sin(.183f*j)+.138f*(j%2==0?-1:1);
            var toe=Horn+V(x,.001f,-20.9f+.525f*j);
            m.Oval(toe,V(.084f,.007f,.132f),C(0x96bdcf),9,4,.14f);
            m.Box(toe+V(0,.002f,-.19f),V(.111f,.009f,.083f),C(0x96bdcf),Yaw(10*Cos(j*.183f)));
        }
        m.surface=FinishID.Auto;
    }

    static readonly Color brassTint=C(0xc49752);
    void ProcessionalWay()
    {
        // The brass studs and frost-smoothed stone follow the existing 18 m
        // road. All surfaces here are thin finish coats. No new navigation
        // mesh, curbs, or collision across doors or exploration paths.
        var iceGrey=C(0x95b4ce);
        m.surface=FinishID.Paving;
        for(int j=0;j<127;j++){
            float z=1045+2*j;
            for(int k=-2;k<=2;k++){
                Color bed=Color.Lerp(iceGrey,frost,Brush(.26f,.75f));
                m.Box(V(620+2.985f*k,32.046f,z),V(2.96f,.051f,1.97f),bed);
            }
        }
        foreach(int side in sides){
            // Running brass thread and transverse herringbone in the last bay.
            m.surface=FinishID.Brass;
            for(int j=0;j<16;j++){
                var p=V(620+side*7.56f,32.073f,1052+16*j);
                m.Box(p,V(.086f,.018f,15.95f),brassTint);
                m.Box(p+V(.171f*side,0,0),V(.021f,.018f,15.95f),brassTint);
            }
            for(int j=0;j<22;j++){
                var p=V(620+side*4.481f,32.079f,1274+j);
                m.Box(p,V(.052f,.015f,.603f),brassTint,Yaw(37*side));
                m.Box(p+V(0,0,.471f),V(.052f,.015f,.603f),brassTint,Yaw(-37*side));
            }
            for(int j=0;j<11;j++){
                var p=V(620+side*10.7f,32,1057+j*14);
                m.surface=FinishID.Copper;
                foreach(float h in new[]{.93f,1.12f,3.71f,4.22f,4.29f})
                    m.Pole(p+up*h,p+up*(h+.063f),.348f,.344f,brassTint,9);
                m.Pole(p+up*4.82f,p+up*4.926f,.806f,.831f,gold,12);
                m.Pole(p+up*6.381f,p+up*6.575f,.994f,1.04f,gold,12);
                m.surface=FinishID.Iron;
                for(int i=0;i<6;i++){
                    var radial=Ring(i*PI/3);
                    m.Pole(p+up*4.89f+radial*.729f,p+up*6.53f+radial*.957f,.051f,.063f,steel,7);
                    var icicle=p+up*6.55f+radial*1.108f;
                    m.Pole(icicle,icicle-up*Brush(.31f,1.33f),.063f,.002f,glass,6,frost);
                }
                if(j%2==0){
                    for(int i=0;i<7;i++){
                        var a=p+Ring(i*2.613f)*.89f;
                        m.Oval(a,V(Brush(.31f,.77f),Brush(.12f,.5f),Brush(.36f,.83f)),snow,8,4,.14f);
                    }
                    continue;
                }
                var tab=p+V(-2.047f*side,4.224f,0);
                m.Pole(tab,p+up*4.224f,.051f,.059f,steel,8);
                m.Oval(tab,Vector3.one*.126f,gold,9,5);
                m.Pole(tab,p+up*4.887f,.027f,.032f,gold,7);
                m.surface=FinishID.Linen;
                for(int i=0;i<10;i++){
                    var top=tab+V(side*(.14f+i*.131f),-.039f,.078f*Sin(i*1.58f));
                    var next=tab+V(side*(.14f+(i+1)*.131f),-.039f,.078f*Sin((i+1)*1.58f));
                    var normal=V(0,0,-1);
                    Color dye=i==0||i==9?gold:i==1||i==8?glass:steel;
                    int k=m.Point(top,normal,dye);
                    m.Point(next,normal,dye);
                    m.Point(next-up*(2.28f-.11f*Abs(i-4)),normal,dye,.32f);
                    m.Point(top-up*(2.28f-.11f*Abs(i-5)),normal,dye,.32f);
                    m.Quad(k,k+1,k+2,k+3);
                }
            }
            // Trim the original lodge gables directly on their existing
            // planes. No second walls over the doors or moving shutters.
            for(int j=0;j<4;j++){
                var p=V(620+side*(j==1?47:39+j*5),32,1090+j*38);
                var rot=Yaw(90*side);
                Vector3 LodgePoint(float x,float y,float z)=>p+rot*V(x,y,z);
                var apex=LodgePoint(0,13.21f,-6.23f);
                m.surface=FinishID.Oak;
                foreach(int s in sides){
                    m.Pole(apex,LodgePoint(s*8,7.94f,-6.23f),.171f,.166f,fir,8);
                    m.Pole(LodgePoint(s*5,7.93f,-6.23f),LodgePoint(s*3.81f,10.65f,-6.23f),.127f,.117f,cedar);
                }
                m.Box(LodgePoint(0,7.884f,-6.23f),V(15.93f,.184f,.31f),fir,rot);
                LodgeWindow(m,LodgePoint(0,9.84f,-6.17f),rot,1.05f);
            }
        }
        // Survey compass at the foot of the throne, without a new clue.
        var rose=V(620,32.083f,1287);
        for(int j=0;j<48;j++){
            float theta=j*PI/24;
            var radial=Ring(theta);
            var tangent=Ring(theta+PI*.5f);
            m.surface=FinishID.Brass;
            m.Pole(rose+radial*2.83f,rose+Ring(theta+PI/24)*2.83f,.026f,.026f,gold,6);
            m.Pole(rose+radial*2.676f,rose+radial*(j%6==0?2.42f:2.55f),.019f,.014f,brassTint,6);
            if(j%3!=0)continue;
            var point=rose+radial*(j%6==0?2.39f:1.41f);
            var baseP=rose+radial*.83f;
            foreach(int sign in sides){
                m.surface=sign==1?FinishID.Brass:FinishID.Slate;
                var sideP=baseP+tangent*(.153f*sign);
                m.Face(rose+radial*.13f,sideP,point,baseP+up*.016f,sign==1?brassTint:steel);
            }
        }
        m.surface=FinishID.Auto;
    }
}
