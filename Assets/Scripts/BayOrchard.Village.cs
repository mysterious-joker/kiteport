using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        void HearthCraft(int id,Vector3 p,Quaternion q,Color tone)
        {
            Vector3 At(float x,float y,float z)=>p+q*V(x,y,z);
            frame.surface=FinishID.Oak;
            for(int k=-2;k<=2;k++){
                float span=2*Sqrt(15.52f-k*k*1.69f);
                frame.Box(At(1.3f*k,3.79f,0),V(.164f,.276f,span),timber,q);
            }
            frame.Box(At(0,3.68f,0),V(7.96f,.213f,.31f),oak,q);
            // Arched masonry and the lighter joint behind the rain barrels.
            close.surface=FinishID.Stone;
            for(int i=0;i<=18;i++){
                float a=PI*i/18;
                var v=At(1.687f*Cos(a),2.07f+1.42f*Sin(a),3.853f);
                close.Box(v,V(.254f,.327f,.303f),Color.Lerp(cream,rock,Pick(.21f,.69f)),q*Quaternion.Euler(0,0,90+a*Rad2Deg));
            }
            for(int k=0;k<2;k++){
                int s=k*2-1;
                for(int i=0;i<7;i++)close.Box(At(s*1.68f,.14f+i*.294f,3.841f),V(.338f,.275f,.329f),Color.Lerp(cream,rock,Pick(.21f,.69f)),q);
                frame.surface=FinishID.Oak;
                for(int i=0;i<4;i++){
                    var a=At(s*1.87f,.236f,3.23f);
                    var end=a+q*Yaw(s*61)*V(0,0,.24f*i);
                    frame.Box(end+Up(.89f),V(.093f,2.13f-.061f*i,.231f),Color.Lerp(tone,timber,.54f),q*Yaw(s*61));
                }
            }
            // Rush mat, hanging herbs, lamp and ash rakes.
            close.surface=FinishID.Linen;
            for(int i=0;i<20;i++){
                float r=1.46f-.064f*i;
                close.Pole(At(0,.038f+.001f*i,.017f),At(0,.039f+.001f*i,.017f),r,r,i%4==0?tone:C(0xd6b670),28);
            }
            for(int i=0;i<13;i++){
                var a=At((i-6)*.314f,3.69f,.14f);
                var end=a-Up(i==6?.81f:Pick(.13f,.43f));
                close.Pole(a,end,.016f,.013f,oak,5);
                if(i==6)Lantern(end-Up(.64f));
                else for(int j=0;j<4;j++){
                    var v=end+Ring(j*1.57f)*.101f-Up(.15f);
                    close.Pole(end,v,.022f,.056f,i%2==0?leaf:straw,6);
                    close.Pole(v,v-Up(.21f),.056f,.004f,i%2==0?leaf:straw,6);
                }
            }
            for(int s=-1;s<=1;s+=2){
                var pos=At(1.21f*s,.07f,-2.76f);
                close.Pole(pos,pos+Up(.549f),.295f,.351f,timber,13);
                close.Pole(pos+Up(.543f),pos+Up(.58f),.36f,.36f,brass,13);
                for(int i=0;i<6;i++){
                    var a=pos+Ring(i*2.4f)*.194f+Up(.521f);
                    close.Pole(a,a+Ring(i*2.4f)*.22f+Up(Pick(.19f,.64f)),.061f,.061f,oak,7);
                }
            }
            // A covered garden workplace by the lane. The resident approaches
            // from beside the sill, leaving the route to the hearth clear.
            var rack=CapDoor(id)+V((id%2==0?449.2f:456.8f)-CapDoor(id).x,0,1.08f);
            var orient=Yaw(id%2==0?90:-90);
            var axis=orient*Vector3.right;
            frame.Box(rack+Up(.486f),V(1.28f,.091f,.56f),oak,orient);
            for(int s=-1;s<=1;s+=2){
                var a=rack+axis*.52f*s;
                frame.Box(a+Up(.25f),V(.091f,.501f,.47f),timber,orient);
            }
            Solid(rack+Up(.26f),V(1.28f,.53f,.56f),orient);
            for(int i=-2;i<3;i++){
                var a=rack+axis*(.227f*i)+Up(.529f);
                close.surface=FinishID.Porcelain;
                if(id%3==1){
                    close.Pole(a,a+Up(.13f),.079f,.099f,tone);
                    close.Pole(a+Up(.131f),a+Up(.185f),.11f,.081f,cream);
                }else if(id%3==2){
                    close.Box(a+Up(.098f),V(.202f,.196f,.286f),cream,orient);
                    close.Box(a+Up(.099f),V(.067f,.204f,.299f),tone,orient);
                }else{
                    close.Pole(a,a+Up(.16f),.048f,.037f,cream,6);
                    Bonnet(close,a+Up(.17f),.124f,.117f,tone,i,12);
                }
            }
        }
    }
}
