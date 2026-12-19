using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // East facing pier extension. The original walkway ends at -1808.
    // The public room, private bay and deck are contiguous walkable meshes.
    void HarbourArt()
    {
        var m=new BayMesh();var art=new BayMesh();var gilding=new BayMesh();
        var p=Salon;
        var shell=C(0xffedd3);var coral=C(0xc95a46);var seaGreen=C(0x277c7e);
        m.Box(p+V(2,-.31f,0),V(24,.62f,16),teak);
        m.Box(p+V(16,-.29f,0),V(5.3f,.57f,5.3f),teak);
        m.Box(p+V(0,5.25f,0),V(21,.54f,16),shell);
        m.Box(p+V(0,4.92f,0),V(20.4f,.19f,15.67f),seaGreen);
        m.Box(p+V(-9.65f,2.56f,0),V(.62f,5.23f,15.5f),bluePaint);
        for(int i=0;i<24;i++)art.Box(p+V(0,.009f,-7.66f+.666f*i),V(19.33f,.02f,.638f),i%2==0?C(0xb1754b):C(0xc28455));
        for(int i=-2;i<=2;i++)
        for(int j=-1;j<=1;j+=2)
        {
            var b=p+V(i==2 && j==1?6.7f:i*4.61f,0,j*7.4f);
            m.Pole(b+Vector3.down*21,b+Vector3.up*4.98f,.34f,.22f,shell,12);
            for(int l=0;l<4;l++)art.Pole(b+Vector3.up*(4.21f+l*.136f),b+Vector3.up*(4.3f+l*.136f),.267f,.29f,bronzeTrim,15);
            art.Pole(b+V(.72f,3.74f,0),b+V(.72f,5,0),.029f,.029f,bluePaint);
            gilding.Oval(b+V(.72f,3.66f,0),V(.25f,.35f,.25f),C(0xffd583),10);
        }
        for(int j=-1;j<=1;j+=2)
        {
            m.Box(p+V(j==1?6.7f:9.3f,2.43f,j*5),V(.49f,4.83f,4.67f),seaGreen);
            for(int i=-5;i<=5;i++)art.Box(p+V(j==1?6.99f:9.59f,2.43f,j*5+i*.36f),V(.17f,4.84f,.069f),bronzeTrim);
        }
        m.Box(p+V(9.48f,4.24f,0),V(.64f,1.48f,6.3f),bluePaint);
        Sign(transform,p+V(9.816f,4.29f,0),-90,.52f,"Flying Fish   /   Auctions","飞鱼   /   拍卖厅");
        m.Box(Curator+V(0,.54f,0),V(2.28f,1.08f,.79f),teak);
        m.Box(Curator+V(0,1.11f,0),V(2.37f,.1f,.87f),bronzeTrim);
        Sign(transform,Curator+V(0,.79f,.41f),180,.246f,"Mira","米拉");
        m.Box(Rostrum+V(0,.49f,0),V(1.11f,.98f,2.73f),bluePaint);
        art.Box(Rostrum+V(0,1,0),V(1.22f,.17f,2.88f),bronzeTrim);
        art.Box(Rostrum+V(0,1.1f,.76f),V(.49f,.065f,.82f),shell,Yaw(-14));
        art.Pole(Rostrum+V(.32f,1.114f,-.49f),Rostrum+V(-.22f,1.14f,-.41f),.028f,.039f,teak);
        art.Pole(Rostrum+V(-.22f,1.14f,-.55f),Rostrum+V(-.22f,1.14f,-.28f),.085f,.085f,walnutWood);
        Sign(transform,Rostrum+V(.57f,.55f,0),-90,.245f,"Bids   /   Sales","竞价   /   寄售");
        m.Box(p+V(-5,2.11f,-2.62f),V(8.81f,4.22f,.28f),coral);
        Sign(transform,p+V(-3.7f,3.69f,-2.475f),180,.393f,"Private viewing   →","私人展室   →");
        for(int j=0;j<3;j++)
        {
            var b=p+V(-7+2.46f*j,.52f,5.22f);
            m.Box(b,V(1.76f,1.05f,1.66f),bluePaint);
            art.Box(b+Vector3.up*.55f,V(1.82f,.08f,1.74f),bronzeTrim);
            if(j==0)Tiara(art,b+V(0,.59f,0),2);
            if(j==1)Seascape(art,b+V(0,1.09f,0),false);
            if(j==2)for(int k=0;k<3;k++){
                var a=b+V((k-1)*.42f,.91f,0);
                art.Box(a,V(.38f,.56f,.074f),C(k==0?0x0b8357:k==1?0x161c25:0x7d39ad),Quaternion.Euler(10,0,0));
                art.Box(a+V(0,.12f,-.082f),V(.28f,.093f,.06f),bronzeTrim);
            }
        }
        for(int j=0;j<2;j++)
        for(int k=-1;k<=1;k++)
        {
            var b=p+V(2.6f+2.6f*j,0,2+k*1.36f);
            m.Box(b+V(0,.46f,0),V(.68f,.15f,.74f),seaGreen);
            m.Box(b+V(.34f,.78f,0),V(.13f,.68f,.74f),seaGreen);
            art.Pole(b,b+Vector3.up*.42f,.084f,.067f,bronzeTrim);
            art.Oval(b,V(.31f,.054f,.31f),bluePaint);
        }
        m.Finish("Flying Fish • sales pavilion",transform,bay.paint,true);
        art.Finish("Paint chips & auction register",transform,bay.paint);
        gilding.Finish("Salt lamps",transform,lightInk);
        YachtArt();
        for(int i=0;i<3;i++)
        {
            var floor=Exhibits[i];
            var podium=new BayMesh();var show=new BayMesh();var disputed=new BayMesh();
            for(int j=-1;j<=1;j++)
            {
                var b=floor+V(j*1.32f,0,0);
                podium.Pole(b,b+Vector3.up*1.03f,.59f,.43f,bluePaint,18);
                podium.Pole(b+Vector3.up*1.01f,b+Vector3.up*1.09f,.57f,.56f,bronzeTrim,18);
                var item=b+Vector3.up*1.09f;
                var obj=j==(i==1?-1:0)?disputed:show;
                if(i==0)Tiara(obj,item,j+1);
                if(i==1)Seascape(obj,item+Vector3.up*.49f,j==0,j==1);
                if(i==2){
                    obj.Pole(item,item+Vector3.up*.41f,.24f,.16f,teak,14);
                    obj.Oval(item+V(0,.49f,0),V(.11f,.18f,.23f),bronzeTrim,14,7);
                    for(int k=0;k<=j;k++)obj.Box(item+V(-.045f+.098f*k,.156f,-.213f),V(.035f,.31f,.04f),walnutWood,Quaternion.Euler(9,0,11*k-5));
                }
            }
            podium.Finish("Viewing stands",transform,bay.paint,true);
            show.Finish("The lender's collection",transform,bay.paint);
            loans[i]=disputed.Finish("Disputed loan",transform,bay.paint);
        }
    }
    void YachtArt()
    {
        var p=YachtDeck;
        var m=new BayMesh();var rail=new BayMesh();var lamp=new BayMesh();
        var white=C(0xfff2d6);var green=C(0x237278);
        m.Oval(p+Vector3.down*1.81f,V(5.6f,1.59f,10.81f),bluePaint,30,10);
        m.Box(p+Vector3.down*.31f,V(10.05f,.62f,16.4f),white);
        // Gentle rise from quayside to aft boarding platform.
        m.Box(p+V(0,-.59f,-10.45f),V(4,.13f,5.59f),teak,Quaternion.Euler(-11.5f,0,0));
        for(int j=0;j<=38;j++)rail.Box(p+V(0,.007f,-7.94f+.414f*j),V(10.04f,.021f,.389f),C(j%2==0?0xbc8759:0xcf9f6c));
        for(int k=-1;k<=1;k+=2){
            var side=p+Vector3.right*4.98f*k;
            for(int j=-4;j<=4;j++)rail.Pole(side+V(0,0,j*2),side+V(0,.85f,j*2),.044f,.032f,white);
            m.Box(side+V(0,.457f,0),V(.107f,.924f,16.1f),white);
            rail.Pole(side+V(0,.93f,-8),side+V(0,.93f,8),.051f,.051f,teak);
        }
        m.Box(p+V(0,2.47f,4.66f),V(9.81f,.26f,6.31f),white);
        for(int i=0;i<13;i++)
            m.Box(p+V(3.28f,.1f+.2f*i,-4.05f+.438f*i),V(2,.216f,.46f),teak);
        for(int x=-1;x<=1;x+=2){
            var b=p+V(4.26f*x,0,6.94f);
            m.Pole(b,b+Vector3.up*4.85f,.16f,.13f,white,15);
            lamp.Oval(b+Vector3.up*5,V(.21f,.33f,.21f),bronzeTrim);
        }
        m.Pole(p+V(0,2.55f,6.88f),p+V(0,10,6.88f),.11f,.068f,white,13);
        m.Box(p+V(0,4.63f,6.88f),V(8.76f,.19f,1.74f),green);
        m.Box(Balcony+V(0,.53f,1.04f),V(1.79f,1,.68f),bluePaint);
        lamp.Box(Balcony+V(0,1.046f,1.04f),V(1.74f,.041f,.62f),C(0xbdf5ee));
        Sign(transform,p+V(3.61f,-.31f,-8.24f),0,.38f,"Linnet","红雀号");
        m.Finish("Linnet • charity viewing",transform,bay.paint,true);
        rail.Finish("Waxed hull",transform,bay.paint);
        lamp.Finish("Inspection light",transform,lightInk);
    }
    static void Tiara(BayMesh m,Vector3 p,int stamp)
    {
        const int count=36;
        for(int k=0;k<count;k++)
        {
            var d=Ring(k*2*PI/count);
            var next=Ring((k+1)*2*PI/count);
            var a=p+d*.344f;var b=p+next*.344f;
            m.Pole(a,b,.033f,.033f,bronzeTrim,6);
            m.Pole(a+Vector3.up*.108f,b+Vector3.up*.108f,.042f,.042f,bronzeTrim,6);
            if(k%3==1){
                m.Pole(a,a+Vector3.up*.254f,.072f,.009f,bronzeTrim,7);
                m.Oval(a+Vector3.up*.254f,Vector3.one*.041f,C(0x46cac8),8,5);
            }
        }
        // Enamel lining at the back of the band, readable from the deck above.
        var pin=p+V(0,.147f,.279f);
        var enamel=C(0x163446);var solder=C(0xffdf9a);
        m.Oval(pin,V(.133f,.133f,.019f),bronzeTrim,16,8);
        m.Oval(pin+Vector3.back*.013f,V(.118f,.118f,.015f),enamel,16,8);
        var mark=pin+Vector3.back*.034f;
        if(stamp==0){
            Vector3 Tip(int j)=>mark+V(.095f*Sin(j*PI*.8f),.095f*Cos(j*PI*.8f),0);
            for(int j=0;j<5;j++)m.Pole(Tip(j),Tip(j+1),.009f,.009f,solder,5);
        }else if(stamp==1){
            m.Oval(mark,V(.089f,.089f,.009f),solder,20,8);
            m.Oval(mark+V(.037f,.02f,-.01f),V(.076f,.076f,.008f),enamel,20,8);
        }else for(int j=-1;j<=1;j++)
            m.Box(mark+Vector3.up*(j*.039f),V(.164f,.013f,.006f),solder);
    }
    static void Seascape(BayMesh m,Vector3 p,bool reverse,bool blank=false)
    {
        m.Box(p,V(1.245f,.94f,.093f),bronzeTrim);
        m.Box(p+V(0,0,-.054f),V(1.15f,.85f,.024f),C(0xf7a472));
        m.Oval(p+V(.069f,.067f,-.091f),V(.198f,.198f,.016f),C(0xffe2ac),16,8);
        m.Box(p+V(0,-.21f,-.118f),V(1.15f,.41f,.014f),bluePaint);
        if(!blank){
            var foot=p+V(reverse?.35f:-.35f,0,-.158f);
            m.Box(foot,V(.093f,.75f,.024f),C(0xf0efe8));
            m.Box(foot+Vector3.up*.22f,V(.15f,.16f,.026f),C(0xce4d32));
        }
    }
}
