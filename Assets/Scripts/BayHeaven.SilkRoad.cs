using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        // Offerings are lashed on the outside of the cables, so the entire
        // clear width of the tested collision bed remains available.
        void BridgeOfferings(Vector3 foot,Vector3 outer,int index,bool terminal)
        {
            orn.surface=FinishID.Brass;
            var p=foot+Up(1.31f);
            orn.Pole(p,p+Up(.049f),.104f,.116f,bronze,8);
            orn.Pole(p+Up(.049f),p+Up(.124f),.126f,.019f,indigo,8);
            orn.Oval(p+Up(.142f),Vector3.one*.037f,bronze,7,4);
            var ring=p-Up(.36f);
            orn.Pole(ring-outer*.111f,ring+outer*.132f,.042f,.047f,bronze,7);
            orn.surface=FinishID.Linen;
            if(terminal || index%6==1){
                var pole=foot+outer*.13f;
                var lamp=pole+Up(1.85f);
                orn.Pole(pole,lamp,.043f,.043f,cedar,8);
                orn.Pole(lamp-Up(.16f),lamp-Up(.064f),.057f,.059f,bronze,8);
                orn.Pole(lamp-Up(.026f),lamp+Up(.062f),.136f,.161f,cherry,9);
                orn.surface=FinishID.Glow;
                orn.Oval(lamp+Up(.207f),V(.156f,.198f,.156f),C(0xffb249),12,7);
                orn.surface=FinishID.Brass;
                for(int k=0;k<8;k++){
                    var radial=Ring(k*PI/4);
                    var lo=lamp+radial*.101f+Up(.041f);
                    var mid=lamp+radial*.16f+Up(.207f);
                    orn.Pole(lo,mid,.014f,.012f,cedar,4);
                    orn.Pole(mid,lo+Up(.327f),.011f,.014f,cedar,4);
                }
                orn.Pole(lamp+Up(.36f),lamp+Up(.392f),.161f,.244f,cherry,8);
                orn.Pole(lamp+Up(.392f),lamp+Up(.526f),.244f,.018f,indigo,8);
                orn.Oval(lamp+Up(.549f),Vector3.one*.042f,gold,6,4);
            }
            if(index%3==1 || terminal){
                var knot=ring+outer*.166f;
                var sideways=Vector3.Cross(Vector3.up,outer);
                for(int i=0;i<2;i++){
                    var a=knot-Up(.11f*i)-sideways*.056f;
                    var b=a+sideways*.108f;
                    var v=outer*.21f-Up(.57f)-sideways*.097f;
                    var c=i==0?cherry:straw;
                    int start=vines.Point(a,outer,c);
                    vines.Point(b,outer,c);
                    vines.Point(b+v,outer,c,.73f);
                    vines.Point(a+v,outer,c,.73f);
                    vines.Quad(start,start+1,start+2,start+3);
                }
            }
            orn.surface=FinishID.Oak;
        }

        void MountainFlowers(Vector3 p,float radius,int count)
        {
            for(int j=0;j<count;j++){
                float angle=j*2.39996f;
                var foot=p+Ring(angle)*(radius*Sqrt((j+1f)/count));
                var bud=foot+Up(.27f+.37f*Abs(Sin(j*1.39f)))+Ring(1.77f*j)*.16f;
                vines.Pole(foot,bud,.013f,.007f,lichen,4);
                var dye=j%5==0?C(0xff7355):j%3==0?moon:C(0xf4b450);
                for(int k=0;k<5;k++){
                    var r=Ring(angle+k*PI*.4f);
                    var t=Vector3.Cross(r,Vector3.up);
                    var a=Vector3.Lerp(foot,bud,k*.133f)+r*.014f;
                    var b=a+Up(.11f)+r*.18f;
                    vines.Face(a,b+t*.039f,b+r*.045f,b-t*.039f,k%2==0?lichen:green);
                    var tip=bud+r*.109f+Up(.05f+.017f*Cos(j+k));
                    vines.Face(bud,tip+t*.046f,tip+r*.06f,tip-t*.046f,dye);
                }
                vines.Oval(bud+Up(.012f),V(.049f,.042f,.049f),straw,6,4);
            }
        }
        void ThresholdGarden(Vector3 p,Vector3 forward,float extent)
        {
            var r=Vector3.Cross(Vector3.up,forward);
            var orientation=Quaternion.LookRotation(forward);
            for(int j=0;j<extent/.684f;j++){
                var tile=p+forward*(j*.684f+.34f);
                orn.surface=FinishID.Paving;
                for(int k=-1;k<=1;k++){
                    var a=tile+r*k*.944f;
                    orn.Box(a+Up(.003f),V(.919f,.042f,.657f),j%3==0?C(0xb3a289):C(0xcbb799),orientation);
                }
                foreach(int side in sides)
                {
                    var verge=tile+r*(1.61f*side);
                    orn.Box(verge+Up(.005f),V(.191f,.051f,.662f),indigo,orientation);
                    orn.Box(verge+Up(.033f),V(.119f,.017f,.106f),bronze,orientation*Yaw(45));
                    if(j%4!=0)continue;
                    var x=tile+r*(2.72f*side);
                    MountainFlowers(x,.973f,21);
                    orn.Oval(x+r*(.43f*side),V(.562f,.224f,.764f),C(0x858471),8,4,.21f,.14f);
                }
            }
        }
        void TreeLine()
        {
            // Use the live ground height beneath each exposed root. Stay
            // outside all thirteen flights and the road to the entrance.
            foreach(float x in new[]{660,677,702,718,737,751,768,787,813}){
                for(int k=0;k<3;k++){
                    float px=x+2.9f*k;
                    float pz=-1175f-7*k-2.6f*Sin(x);
                    var basePoint=Ground(px,pz);
                    float h=11.7f+5.7f*Sin(.671f*x+k)+k*2.73f;
                    RidgePine(basePoint-Up(1.52f),h,RoundToInt(px));
                    orn.Oval(basePoint-Up(.76f),V(4.27f,3.83f,4.5f),C(0x606663),9,5,.226f);
                }
            }
        }
    }
}
