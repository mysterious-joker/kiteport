using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    readonly Transform[] stalk=new Transform[8], produce=new Transform[8], sample=new Transform[3],
        treasures=new Transform[3], loans=new Transform[3], auctionArt=new Transform[2];
    readonly TextMesh[] shelfTags=new TextMesh[3], casts=new TextMesh[3];
    static readonly Color teak=C(0x835039), bronzeTrim=C(0xffc779), walnutWood=C(0x432838), bluePaint=C(0x19465d);
    void TradeVisuals()
    {
        var t=Trades;
        for(int i=0;i<8;i++)
        {
            if(!stalk[i])continue;
            int state=t.beds[i];
            stalk[i].gameObject.SetActive(state!=0);
            stalk[i].localScale=Vector3.one*(state switch{1=>.26f,2=>.54f,4=>.79f,_=>1f});
            produce[i].gameObject.SetActive(state is 3 or 5);
        }
        for(int i=0;i<3;i++)
        {
            int d=t.digs[i];
            sample[i].gameObject.SetActive(d>=2);
            shelfTags[i].gameObject.SetActive(d==2||d==3);
            casts[i].gameObject.SetActive(d>3);
            treasures[i].gameObject.SetActive(d<2);
            loans[i].gameObject.SetActive(t.job<i || t.job==i && t.step!=3 || (t.handovers&(1<<i))!=0);
        }
        for(int i=0;i<2;i++)auctionArt[i].gameObject.SetActive(t.lots[i]==3);
    }
    void GardenArt()
    {
        var m=new BayMesh();var planks=new BayMesh();
        // A bird-post letter box at the garden turn, its flag visible from the bridge.
        var p=LetterBox;
        m.Pole(p-Vector3.up*.1f,p+Vector3.up*1.75f,.078f,.06f,teak);
        m.Box(p+V(0,1.02f,0),V(.69f,.46f,.52f),C(0xad3b38));
        m.Box(p+V(.35f,1.11f,0),V(.04f,.07f,.37f),walnutWood);
        m.Box(p+V(.36f,1.105f,0),V(.15f,.024f,.29f),C(0xffebcf),Quaternion.Euler(0,0,-11));
        m.Oval(p+V(.44f,1.086f,0),Vector3.one*.037f,C(0x972844));
        m.Pole(p+V(-.38f,1.22f,0),p+V(.38f,1.22f,0),.26f,.26f,C(0xdf5832),16);
        m.Box(p+V(0,1.67f,0),V(.15f,.41f,2.56f),bluePaint);
        Sign(transform,p+V(.079f,1.68f,0),-90,.254f,"Letters   /   P","信箱   /   P");
        m.Box(p+V(0,2.08f,0),V(.15f,.37f,2.56f),teak);
        Sign(transform,p+V(.079f,2.08f,0),-90,.229f,"Garden  →","后院  →");
        // The path goes around the outside of the garage, leaving its doors and
        // street frontage free. Crops have no walk-blocking proxy above their beds.
        for(int i=0;i<29;i++){
            var a=V(-7-i,4.008f,-368.45f+.31f*Sin(.26f*i));
            m.Oval(a,V(.62f,.042f,.63f),C(i%2==0?0xd3ac87:0xc69c7b),8,4,.1f);
        }
        p=BackGarden;
        for(int j=-1;j<=1;j+=2){
            var post=p+V(j,0,0);
            m.Pole(post,post+Vector3.up*2.1f,.074f,.074f,teak);
            m.Box(p+V(0,2.16f,.28f*j),V(2.79f,.12f,.74f),C(0x276364),Quaternion.Euler(j*29,0,0));
        }
        planks.Box(p+V(0,1.22f,0),V(2.28f,1.14f,.16f),teak);
        for(int j=0;j<3;j++)m.Box(p+V((j-1)*.68f,1.08f,-.109f),V(.52f,.58f,.03f),C(0xf8dda4),Quaternion.Euler(0,0,j*7-6));
        Sign(transform,p+V(0,1.61f,-.09f),0,.227f,"Seed exchange","换种小站");
        var drum=p+V(1.76f,0,0);
        m.Pole(drum,drum+Vector3.up*1.07f,.42f,.51f,teak,18);
        for(int j=0;j<=2;j++)m.Pole(drum+Vector3.up*(.11f+.43f*j),drum+Vector3.up*(.16f+.43f*j),.45f+.04f*j,.45f+.04f*j,walnutWood,16);
        m.Oval(drum+Vector3.up*1.073f,V(.48f,.02f,.48f),C(0x339bb0));
        for(int i=0;i<8;i++)
        {
            var bed=BedPoint(i);
            planks.Box(bed+V(0,.18f,0),V(1.94f,.39f,2.13f),teak);
            m.Box(bed+V(0,.39f,0),V(1.73f,.04f,1.93f),C(0x583725));
            var edge=bed+V(i<4?-1.04f:1.04f,.49f,0);
            m.Box(edge,V(.084f,.32f,1.67f),bluePaint);
            Sign(transform,edge+Vector3.right*(i<4?-.046f:.046f),i<4?90:-90,.171f,CropName(i),Zh(CropName(i)));
            if(i==2){
                for(int k=0;k<7;k++)
                for(int l=-1;l<=1;l++)planks.Box(bed+V(1.25f,.145f+.29f*k,.72f*l+.12f*(k%2)),V(.27f,.275f,.699f),C(k%3==0?0xcc8750:0xeaa167));
            }
            if(i==7){
                for(int j=-1;j<=1;j+=2)
                for(int k=-1;k<=1;k+=2){
                    var leg=bed+V(j,0,k);
                    m.Pole(leg,leg+Vector3.up*2.57f,.061f,.051f,bluePaint);
                }
                for(int k=-3;k<=3;k++)m.Box(bed+V(k*.36f,2.57f,0),V(.364f,.044f,2.65f),C(k%2==0?0x246a81:0x9fe4db));
            }
            GrowSample(i,bed+Vector3.up*.42f);
        }
        for(int i=0;i<3;i++)
        {
            p=HomeShelf(i);
            planks.Box(p+V(0,.5f,0),V(2.25f,1,1.27f),bluePaint);
            m.Box(p+V(0,.99f,0),V(2.31f,.08f,1.37f),bronzeTrim);
            sample[i]=CarveTreasure(i,p+V(0,1.05f,0));
            shelfTags[i]=Sign(transform,p+V(0,.71f,-.65f),0,.211f,"Study   ·   "+TreasureName(i),"原件   ·   "+Zh(TreasureName(i)));
            casts[i]=Sign(transform,p+V(0,.71f,-.65f),0,.211f,"Cast   ·   "+TreasureName(i),"翻模   ·   "+Zh(TreasureName(i)));
        }
        planks.Box(V(-35.8f,5.48f,-348.5f),V(7,2.96f,.21f),walnutWood);
        var print=new BayMesh();Seascape(print,V(-35.32f,6.09f,-348.72f),false);
        auctionArt[1]=print.Finish("September Sea",transform,bay.paint);
        var brass=new BayMesh();Tiara(brass,V(-37.48f,5.04f,-349.3f),2);
        auctionArt[0]=brass.Finish("The stage crown",transform,bay.paint);
        m.Finish("Kitchen garden • records of travel",transform,bay.paint);
        planks.Finish("Pine planters",transform,bay.paint,true);
    }
    void GrowSample(int i,Vector3 bed)
    {
        var stem=new BayMesh();var fruit=new BayMesh();
        var leaf=C(0x498447);
        Color skin=C(i switch{0=>0xe84231,1=>0x94ffe7,2=>0xf8ad36,3=>0xccacff,4=>0x42ffeb,5=>0xffac86,6=>0xf17b42,_=>0xb2f0ff});
        if(i is 0 or 1 or 5)
        {
            var bend=V(.139f,.88f,0);
            stem.Pole(Vector3.zero,bend,.115f,.074f,teak);
            for(int j=0;j<11;j++)
            {
                var dir=Ring(j*2.4f);
                var tip=dir*(.76f-.039f*j)+V(0,1.28f+.112f*j,0);
                stem.Pole(bend,tip,.062f,.014f,teak);
                stem.Oval(tip,V(.44f,.31f,.54f),i==5?C(j%2==0?0xe68578:0xffcca2):leaf*(.82f+.25f*(j%3)),11,6,.15f,.42f);
                tip+=V(0,-.29f,0)+dir*.109f;
                fruit.Oval(tip,V(.13f,.142f,.13f),skin,13);
                if(i==1)fruit.Oval(tip+V(0,.121f,0),V(.08f,.115f,.08f),skin);
                fruit.Pole(tip+V(0,.115f,0),tip+V(.04f,.33f,0),.019f,.01f,teak);
            }
        }
        else for(int j=0;j<9;j++)
        {
            var pos=Ring(2.41f*j)*(.072f*j);
            var h=Vector3.up*(.48f+.51f*Cos(.14f*j)+.18f*Sin(j*15));
            if(i==2){
                stem.Oval(pos+h*.44f,V(.15f,h.y*.58f,.16f),C(0x3d916a),11,7);
                for(int k=0;k<9;k++)stem.Pole(pos+h*.68f,pos+h*.77f+Ring(k*.698f)*.193f,.027f,.003f,bronzeTrim,5);
            }
            else if(i==4){
                for(int k=0;k<11;k++){
                    var a=pos+Ring(j+ k*.51f)*.19f+h*k*.147f;
                    var b=pos+Ring(j+(k+1)*.51f)*.19f+h*(k+1)*.147f;
                    stem.Pole(a,b,.023f,.018f,C(0x293c67),6);
                    fruit.Oval(b,V(.052f,.095f,.047f),skin,7,4);
                }continue;
            }
            else stem.Pole(pos,pos+h,i==6?.073f:.029f,.044f,leaf);
            if(i==6){
                fruit.Oval(pos+h,V(.234f,.16f,.234f),skin,12);
                fruit.Oval(pos+h*.93f,V(.257f,.052f,.257f),C(0xffffff),12);
            }else for(int k=0;k<6;k++)fruit.Pole(pos+h,pos+h+Ring(k*PI/3)*.159f+Vector3.up*.22f,.049f,.008f,skin,5);
        }
        stalk[i]=stem.Finish("Local cuttings",transform,bay.paint);
        stalk[i].position=bed;
        produce[i]=fruit.Finish("First fruit",stalk[i],i is 1 or 3 or 4 or 7?lightInk:bay.paint);
    }
}
