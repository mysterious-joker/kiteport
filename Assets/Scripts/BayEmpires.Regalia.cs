using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class AncientCoast
    {
        void Throat(float x,float span,float high)
        {
            // Full-depth returns close the wedge between pylon and inclined
            // walls, even looking backwards through the side entrance.
            Box(V(x,7+high+1,502.54f),span*2+2.72f,2.1f,8.2f,loam,true);
            for(int s=-1;s<=1;s+=2)
            {
                Box(V(x+s*(span+.94f),7+high*.46f,502.62f),1.88f,high+1.15f,8.62f,umber,true);
                for(int i=0;i<6;i++)
                {
                    for(int j=0;j<5;j++)
                        Box(V(x+s*(span+.13f),7+(i+.5f)*high/6,499.29f+j*1.59f),
                            .30f,high/6-.018f,1.575f,(i+j)%3==0?stone:limestone*.87f);
                }
                for(int i=0;i<3;i++)
                {
                    var p=V(x+s*(span-.046f),7,499.68f+3.08f*i);
                    Box(p+V(0,high*.5f,0),.16f,high,.36f,lapis);
                    foreach(float h in new[]{.32f,.46f,high-.45f,high-.19f})
                        Box(p+V(0,h,0),.18f,.06f,.385f,whitegold);
                    if(s==1)Box(V(x,7+high-.11f,p.z),span*2,.25f,.46f,stone);
                }
            }
            for(int i=0;i<13;i++)Box(V(x,7+high-.079f,498.98f+i*.575f),span*2,.1f,.554f,stone*.78f);
        }

        // A continuous carved silhouette, narrow at the ankles and flared at
        // the shoulders. All the inlays use the same contour as the lid.
        void RoyalRest()
        {
            var center=V(620,-15,591);
            for(int i=0;i<5;i++)
            {
                float w=4.58f-i*.37f,d=6.51f-i*.26f;
                Box(center+V(0,.115f+i*.22f,0),w,.226f,d,i%2==0?basalt:lapis,true);
                Box(center+V(0,.21f+i*.22f,0),w+.041f,.048f,d+.034f,i==4?lapis:i%2==0?sun:bronze);
            }
            for(int j=0;j<17;j++)
            {
                var p=center+V((j-8)*.219f,.53f,-3.164f);
                Box(p,.14f,.44f,.065f,j%2==0?sun:blue);
                Coin(p-V(0,.06f,.032f),.047f,.036f,ink);
            }
            // Hollow-carved lower case. A gilt seam and a long painted apron
            // carry the shoulders down into the plinth under the mask.
            float Radius(float t)=>.68f+.32f*Exp(-14*(t-.24f)*(t-.24f))-.205f*t;
            for(int k=0;k<48;k++)
            {
                Vector3 P(int j,float y,float rim)
                {
                    float a=PI*(j%48)/24;
                    float t=(1+Cos(a))*.5f;
                    float breadth=Pow(Max(0,Abs(Sin(a))-.00001f),.39f)*Mathf.Sign(Sin(a))*(Radius(t)+rim+.14f);
                    return center+V(breadth,Lerp(1.05f,1.53f+1.15f*(1-t),y),Cos(a)*(2.427f+rim));
                }
                for(int r=0;r<8;r++)
                {
                    float h=r/8f,end=h+.125f,lip=r is 1 or 6?.096f:.046f;
                    var dye=r switch{1 or 6=>sun,0 or 7=>lapis,_=>k%3==1?blue:k%3==2?lapis:bronze};
                    b.Face(P(k,h,lip),P(k+1,h,lip),P(k+1,end,lip),P(k,end,lip),dye);
                    if(r is 1 or 6)foreach(float u in new[]{h,end})
                        b.Face(P(k,u,.046f),P(k+1,u,.046f),P(k+1,u,lip),P(k,u,lip),ochre);
                }
                var a0=P(k,1,.046f);var a1=P(k+1,1,.046f);
                b.Face(a0,a1,V(center.x,a1.y,a1.z),V(center.x,a0.y,a0.z),ink);
                if(k%2==0)Egg(P(k,.5f,.043f),.066f,.091f,.061f,whitegold);
            }
            Block(parent,center+V(0,1.77f,-.99f),V(2.08f,1.53f,2.66f));
            Vector3 At(float t,float a)
            {
                float r=Radius(t);
                return center+V(r*Sin(a),1.49f+1.19f*(1-t)+.56f*Cos(a)*r,4.54f*t-2.25f);
            }
            for(int j=0;j<60;j++)
            for(int i=0;i<32;i++)
            {
                float t=j/60f,u=(j+1)/60f,a=i*PI/16,c=a+PI/16;
                var color=j<14?(i%2==0?lapis:sun):j<26?(j%3==0?sun:j%3==1?bronze:lapis):
                    i%8==0 || j%9==0?whitegold:(i+j/9)%3==0?ochre:sun;
                b.Face(At(t,a),At(u,a),At(u,c),At(t,c),color);
            }
            Egg(At(1,0)-V(0,.19f,0),.46f,.22f,.31f,sun,18);
            var head=center+V(0,2.64f,-2.194f);
            // The lappets flare around the chin and lie against the case.
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Flap(int a,int j)
                {
                    float u=a*.1f, v=j/21f;
                    return head+V(s*(.492f+.41f*u+.245f*Sin(PI*v)-.116f*v),
                        .47f-1.48f*v-.26f*u*Pow(v,3),-.36f-.41f*v-.079f*Sin(PI*u)+.096f*u);
                }
                for(int j=0;j<21;j++)
                for(int k=0;k<10;k++)
                    b.Face(Flap(k,j),Flap(k+1,j),Flap(k+1,j+1),Flap(k,j+1),k is 0 or 9?whitegold:j%2==0?lapis:sun);
            }
            // A striped nemes, inlaid kohl, a uraeus and a braided beard.
            Egg(head+V(0,.09f,.076f),.87f,.69f,.72f,lapis,24);
            Egg(head+V(0,.16f,-.23f),.558f,.61f,.46f,sun,24);
            Egg(head+V(0,.095f,-.687f),.068f,.153f,.077f,whitegold,15);
            Egg(head+V(0,.008f,-.695f),.098f,.044f,.077f,ochre,12);
            Egg(head+V(0,-.114f,-.644f),.143f,.034f,.039f,loam,16);
            Egg(head+V(0,-.152f,-.633f),.127f,.024f,.035f,ochre,16);
            Egg(head+V(0,-.315f,-.522f),.165f,.077f,.072f,sun,14);
            for(int i=0;i<9;i++)
                Egg(head+V(0,-.364f-.069f*i,-.526f-i*.022f),.109f,.061f,.101f,i%2==0?lapis:sun,14);
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<11;i++)
                {
                    var p=head+V(side*(.705f+.021f*i),.42f-.098f*i,-.14f+.018f*i);
                    b.Pole(p+V(-side*.244f,0,0),p+V(side*.197f,0,0),.123f,.072f,i%2==0?sun:lapis,10);
                }
                var eye=head+V(.226f*side,.209f,-.637f);
                Egg(eye,.176f,.083f,.036f,ink,14);
                Egg(eye-V(0,0,.026f),.119f,.057f,.024f,silk,14);
                Egg(eye-V(0,0,.05f),.052f,.056f,.017f,ink,14);
                b.Pole(eye+V(.095f*side,.02f,0),eye+V(.279f*side,.058f,.091f),.033f,.008f,ink,6);
                b.Pole(eye+V(-.14f*side,.139f,0),eye+V(.185f*side,.15f,.088f),.036f,.024f,ink,6);
                b.Pole(head+V(0,.63f,-.518f),head+V(.896f*side,.53f,-.138f),.065f,.038f,whitegold);
                var palm=center+V(-.27f*side,2.88f,-.68f);
                b.Pole(center+V(side*.79f,2.49f,.08f),palm,.153f,.131f,sun,10);
                Egg(palm,.164f,.153f,.14f,whitegold,12);
                b.Pole(palm+V(.67f*side,-.35f,.76f),palm+V(-side*.35f,.2f,-.43f),.049f,.041f,blue,8);
                for(int k=0;k<6;k++)Egg(palm+V(side*.112f*k,-.058f*k,.128f*k),.053f,.052f,.057f,sun);
                // Rows of lotus petals on the apron.
                for(int k=0;k<10;k++)
                {
                    var from=center+V(side*(.178f+.105f*k),1.13f,-1.91f);
                    b.Pole(from,from+V(side*.059f,.052f,.533f),.054f,.003f,k%2==0?sun:blue,6);
                }
                Jackal(center+V(side*3.92f,0,-1.18f),side);
                for(int k=0;k<3;k++)Amphora(center+V(side*3.63f,0,.32f+k*.76f),.96f+.25f*k,k==1?bronze:ochre);
            }
            Egg(head+V(0,.767f,-.5f),.146f,.28f,.11f,whitegold,14);
            Egg(head+V(0,.839f,-.614f),.069f,.114f,.048f,bronze,14);
            Wings(V(620,-9.52f,606.28f),1.17f);
        }

        void Jackal(Vector3 p,int sign)
        {
            Box(p+V(0,.41f,0),1.92f,.82f,2.68f,ink,true);
            Box(p+V(0,.81f,0),2,.093f,2.76f,sun);
            Box(p+V(0,.57f,0),1.962f,.097f,2.70f,bronze);
            var nose=p+V(0,3.49f,-.53f);
            Egg(p+V(0,1.76f,.29f),.68f,.955f,.831f,ink,16);
            b.Pole(p+V(0,1.38f,.16f),nose,.725f,.394f,ink,16);
            Egg(nose,.587f,.596f,.73f,ink,18);
            b.Pole(nose+V(0,-.16f,-.38f),nose+V(sign*.08f,-.34f,-1.283f),.374f,.161f,ink,12);
            for(int i=0;i<5;i++)
                Pillar(nose+V(0,-.61f-i*.089f,.17f),.084f,.617f+.021f*i,.592f+.021f*i,i%2==0?sun:lapis,16);
            for(int s=-1;s<=1;s+=2)
            {
                var tip=nose+V(.533f*s,1.39f,.026f);
                b.Pole(nose+V(.339f*s,.19f,0),tip,.245f,.022f,ink,9);
                b.Pole(nose+V(.36f*s,.31f,-.123f),tip,.108f,.008f,sun,6);
                Egg(nose+V(.357f*s,.048f,-.514f),.136f,.046f,.063f,whitegold,12);
                var paw=p+V(s*.387f,.915f,-.897f);
                b.Pole(paw,paw+V(0,1.373f,.56f),.165f,.237f,ink,12);
                Egg(paw,.237f,.123f,.385f,ink,12);
                for(int i=-1;i<=1;i++)Egg(paw+V(.099f*i,.006f,-.329f),.046f,.044f,.063f,bronze);
            }
            Block(parent,p+V(0,2.37f,0),V(1.31f,3.5f,1.96f));
        }
    }
}
