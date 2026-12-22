using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

internal sealed partial class Lionwind
{
    // Short, memorable changes in material on each return. The south-facing
    // panels sit against the masonry instead of occupying the narrow treads.
    void Landings()
    {
        Color basalt=C(0x35363a), flax=C(0xddc298), verdigris=C(0x296765);
        Color[] ribbons={basalt,oak,slate,imperial,jadeSilk};
        for(int i=0;i<5;i++){
            float y=levels[i],mid=(y+levels[i+1])*.5f;
            var ribbon=ribbons[i];
            foreach(int side in Mirror){
                var center=V(26*side,mid,47.72f);
                void Slat(float x,float h,float z,float w,float rise,float d,Color tone)=>
                    Box(center+V(x,h,-z),w,rise,d,tone);
                if(i<2){
                    for(int row=0;row<7;row++){
                        float seam=row%2==0?-.11f:.11f;
                        for(int k=-3;k<=3;k++){
                            float x=k*1.07f+seam;
                            Slat(x,.204f+row*.433f,.02f,1.051f,.417f,.076f,
                                Color.Lerp(rockwork,sill,.12f+.24f*Sin(k*101+row*63)));
                        }
                    }
                }else{
                    Slat(0,.49f,.043f,7.4f,.963f,.128f,oak);
                    for(int k=-5;k<=5;k++){
                        Slat(.656f*k,.52f,.108f,.58f,.679f,.052f,clay);
                        Slat(.656f*k,.52f,.136f,.46f,.564f,.04f,umber);
                    }
                    Slat(0,1,.12f,7.48f,.084f,.2f,brasswork);
                    Slat(0,.062f,.118f,7.51f,.124f,.19f,basalt);
                }
                // A seam of the same colour is inlaid beside each corridor.
                if(i>0)foreach(int k in Mirror){
                    var p=V(14.54f*side,y+.025f,38+k*1.06f);
                    Box(p,28.96f,.018f,.18f,ribbon);
                    Box(p+V(0,.011f,.12f*k),28.96f,.021f,.023f,brasswork);
                }
                Slat(0,1.843f,.157f,2.02f,2.293f,.086f,i<2?dusk:brasswork);
                Slat(0,1.843f,.205f,1.9f,2.19f,.039f,ribbon);
                var rose=center+V(0,1.94f,-.242f);
                int n=i==0?3:i==1?6:i==2?8:i==3?12:16;
                b.Pole(rose,rose+Vector3.back*.071f,.556f,.557f,i<2?rockwork:lead,32);
                for(int a=0;a<n;a++){
                    Quaternion q=Quaternion.Euler(0,0,a*360f/n);
                    var p=rose+q*V(0,.448f,-.099f);
                    var end=rose+q*V(0,.76f,-.099f);
                    b.Pole(p,end,.076f,.008f,i<2?flax:brasswork,6);
                    Blob(p,.059f,.058f,.034f,cap,6);
                }
                var face=rose+V(0,0,-.11f);
                Blob(face,.27f,.27f,.114f,i==0?lead:brasswork,16);
                Blob(face+V(-.06f,.06f,-.067f),.12f,.12f,.058f,fire,8);
                for(int k=0;k<=i;k++)Slat(.156f*(k-i*.5f),1.033f,.251f,.059f,.27f,.035f,flax);
                // Caged wick lights sit above the walking surface.
                foreach(int k in Mirror){
                    var p=center+V(k*1.44f,1.65f,-.295f);
                    b.Pole(p,p+V(0,.18f,.31f),.058f,.079f,basalt,7);
                    Post(p,.092f,.113f,.173f,lead,6);
                    Post(p+V(0,.092f,0),.38f,.112f,.126f,fire,6);
                    Post(p+V(0,.463f,0),.161f,.189f,.034f,lead,6);
                    for(int e=-1;e<=1;e+=2)Post(p+V(.127f*e,.082f,0),.4f,.019f,.019f,brasswork,5);
                }
                Detail("Watch lights · "+i,center,35);
            }
        }
    }
}
