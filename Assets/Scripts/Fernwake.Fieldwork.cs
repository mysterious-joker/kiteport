using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    readonly Vector3[] orchards07={V(-7,4,-347),V(22,4,-326),V(21,0,-1),V(250,7,-468),V(593,32,1183),V(-453,9,-843)};
    readonly Transform[] crop=new Transform[6];
    Transform pulseRay,netCord,scaleArm,traceGlyph;
    static readonly Vector3 RayBed=V(-484,-21,203), FirstEcho=V(-3,4.12f,-378.5f);
    void MakeFieldTools()
    {
        var bronze=C(0xc28845);var gold07=C(0xffde91);var steel=C(0x163d47);
        for(int i=0;i<6;i++)
        {
            bool red=i%2==0;
            var p=orchards07[i];
            if(i==2)p=V(-12,BayIsland.Height(-12,-10),-10);
            orchards07[i]=p;
            var branch=new BayMesh();var fruitMesh=new BayMesh();
            Vector3 bend=V(.09f,1.04f,-.14f);
            if(i<2)branch.surface=FinishID.Oak;
            branch.Pole(Vector3.down*.32f,bend,.15f,.096f,C(0x674133));
            for(int j=0;j<7;j++)
            {
                var tip=Ring(2.4f*j)*(.62f+.15f*(j%2))+Vector3.up*(1.43f+j*.125f);
                branch.Pole(bend,tip,.075f,.019f,C(0x805136));
                if(i<2)BayIsland.OrchardSprig(branch,tip,j);
                else branch.Oval(tip+Vector3.up*.29f,V(.71f,.5f,.6f),j%2==0?C(0x27664b):C(0x75ac54),9,6,.21f,.44f);
                var stem=tip-Vector3.up*.25f;
                fruitMesh.Pole(tip,stem,.015f,.012f,bronze,5);
                fruitMesh.Oval(stem,V(.117f,.126f,.117f),red?C(0xf34d35):C(0x58ffef),12,7);
                if(!red)fruitMesh.Oval(stem+Vector3.up*.083f,V(.077f,.146f,.071f),C(0x98ffae),10,7);
                fruitMesh.Oval(stem+V(.05f,.036f,-.096f),V(.019f,.039f,.018f),gold07,6,4);
            }
            branch.Finish("The orchard",bay.root,i<2?bay.OrchardPaint:bay.paint,false,i<2).position=p;
            crop[i]=fruitMesh.Finish("Fruit",bay.root,red?bay.paint:lightInk,false,false);crop[i].position=p;
        }
        foreach(var gauge in new[]{BayGaugeGround,TideGauge,Weights})
        {
            var wood=new BayMesh();
            wood.Pole(Vector3.down*.2f,Vector3.up*1.5f,.13f,.073f,steel,9);
            wood.Pole(Vector3.up*1.24f,Vector3.up*1.41f,.31f,.31f,bronze,25);
            for(int j=0;j<13;j++)
            {
                var d=Ring(j*2*PI/13);
                wood.Pole(d*.25f+Vector3.up*1.416f,d*.295f+Vector3.up*1.416f,.014f,.012f,j==12?steel:gold07,6);
                wood.Box(V(.02f,.24f+.072f*j,-.112f),V(j%3==0?.16f:.066f,.019f,.021f),gold07);
            }
            var spindle=wood.Finish("The tide witness",bay.root,bay.paint);
            spindle.position=gauge;
            BayIsland.Block(spindle,Vector3.up*.75f,V(.27f,1.5f,.27f));
            if(gauge!=Weights)continue;
            var arm=new BayMesh();
            arm.Pole(Vector3.left,Vector3.right,.047f,.047f,bronze);
            for(int j=-1;j<=1;j+=2)
            {
                var t=Vector3.right*j*.93f;
                arm.Pole(t,t-Vector3.up*.52f,.015f,.015f,gold07);
                arm.Oval(t-Vector3.up*.54f,Vector3.one*(j<0?.22f:.146f),steel,13,7);
            }
            scaleArm=arm.Finish("Two unequal burdens",spindle,bay.paint);
            scaleArm.localPosition=Vector3.up*1.64f;
        }
        var fish=new BayMesh();
        for(int i=-1;i<=1;i+=2)
        {
            for(int k=0;k<22;k++)
            {
                Vector3 Point(int n,bool edge)
                {
                    float u=n/22f,v=Sin(PI*u);
                    return V(edge?i*Pow(Max(0,v),.81f)*1.24f:0,edge?-.14f*v:.23f*v,1.72f*(u-.5f)-(edge?.28f*v:0));
                }
                Vector3 a=Point(k,false),b=Point(k,true),c=Point(k+1,true),d=Point(k+1,false);
                fish.Face(a,b,c,d,k%4==1?C(0x73cacc):C(0x347198));
                fish.Face(d,c,b,a,C(0x97dce5));
            }
            fish.Oval(V(.128f*i,.179f,.29f),Vector3.one*.064f,steel);
            fish.Oval(V(.128f*i,.205f,.326f),Vector3.one*.035f,gold07);
        }
        fish.Pole(Vector3.back*.8f,V(0,.24f,-2.24f),.051f,.007f,steel);
        pulseRay=fish.Finish("Spotted harp ray",bay.root,bay.paint,false,false);
        LivingBody.Attach(pulseRay,Vector3.zero,.246f,1.64f,0,true,true);
        var net=new BayMesh();
        for(int j=0;j<4;j++)net.Pole(V(-.45f,.31f,.1f*j),V(.45f,-.27f,-.2f+j*.11f),.023f,.021f,C(0xe79336));
        netCord=net.Finish("Snagged line",pulseRay,bay.paint);
        var glimmer=new BayMesh();
        for(int j=0;j<40;j++)glimmer.Pole(Ring(PI*j/20)*.61f,Ring(PI*(j+1)/20)*.61f,.018f,.014f,gold07);
        for(int j=-1;j<=1;j+=2)glimmer.Pole(Vector3.forward*.4f,Vector3.right*.4f*j,.023f,.012f,C(0x8effdb));
        traceGlyph=glimmer.Finish("What the bridge heard",bay.root,lightInk,false,false);
        MakeStationProps();
        FieldLife();
    }
    void FieldLife()
    {
        SignalMotion();
        if(progress.pickedDay!=DayNumber){progress.pickedDay=DayNumber;progress.harvestMask=0;}
        for(int i=0;i<crop.Length;i++){
            bool available=(progress.harvestMask&(1<<i))==0;
            if(crop[i].gameObject.activeSelf!=available)crop[i].gameObject.SetActive(available);
        }
        scaleArm.localRotation=Quaternion.Euler(0,0,ResolvedStop(9)?0:15);
        pulseRay.position=RayBed+V(CanResonate?Sin(time*.6f):0,.42f+.26f*Sin(2*time),0);
        pulseRay.localRotation=Quaternion.Euler(4*Sin(time),20,7*Sin(time*2));
        netCord.gameObject.SetActive(!CanResonate);
        traceGlyph.gameObject.SetActive(CanEcho && (FreeCasting || !progress.bridgeEcho) && At(FirstEcho,42));
        traceGlyph.position=FirstEcho+Vector3.up*(.24f+.07f*Sin(4*time));
        traceGlyph.localRotation=Yaw(time*39);
    }
    void Snacks(float x,float y)
    {
        if(Button(x,y,221,42,Pair($"Red apple  ×{progress.apples}    +32 HP",$"红苹果 ×{progress.apples}   生命 +32"),progress.apples>0) && progress.apples>0 && progress.health<100)
        {progress.apples--;progress.health=Min(100,progress.health+32);Chime();Save();}
        if(Button(x+232,y,234,42,Pair($"Star pear  ×{progress.pears}    +45 spirit",$"星梨 ×{progress.pears}   灵力 +45"),progress.pears>0) && progress.pears>0 && progress.spirit<100)
        {progress.pears--;progress.spirit=Min(100,progress.spirit+45);Chime();Save();}
    }
    string TravelPrompt(bool use)
    {
        if(ride!=null || seated || building)return "";
        string p=WinterPrompt(use);if(!string.IsNullOrEmpty(p))return p;
        p=GaragePrompt(use);if(!string.IsNullOrEmpty(p))return p;
        p=TradePrompt(use);if(!string.IsNullOrEmpty(p))return p;
        if(CanEcho && At(FirstEcho,2.65f))
        {
            if(use)BridgeMemory();
            return Pair("E   Touch the brass plate   ·   • • —","E   触摸铜片   ·   • • —");
        }
        int mark=At(BayGaugeGround,2.45f)?0:At(TideGauge,3.3f)?6:At(Weights,3.3f)?9:-1;
        if(mark>=0){if(use)MeasureTide(mark);return mark==9?Pair("E   Two hanging stones","E   两块悬石"):Pair("E   Read tide marks","E   读潮痕");}
        if(At(RayBed,3.8f))
        {
            if(use)
            {
                if(CanResonate){progress.spirit=100;Chime();Save();}
                else Ask(Pair("A spotted ray","斑点鳐"),ReadLeaf(2)?Pair("A pulse of fear. A net is pinching its fin.","一阵恐惧。网线勒住了它的鳍。"):Pair("A line is caught on its fin.","网线缠住了鳍。"),n=>{
                    if(n>0)return;progress.reefSong=true;progress.spirit=100;FieldLife();soundscape?.GateCall(3);
                    LogEvent("ray",5,4,"The freed ray sang until my spirit filled.","脱困的鳐唱起歌，我恢复了灵力。");Save();
                },Pair("Untangle","解开"),Pair("Leave","离开"));
            }
            return CanResonate?Pair("E   Reef song   +100 spirit","E   礁歌   灵力 +100"):Pair("E   Inspect the line","E   查看网线");
        }
        if(At(BayIsland.CatGarden,2.8f))
        {
            if(use){progress.health=100;LogEvent("medicine",10,4,"The tabby slept beside a medicinal herb.","狸花猫睡在药草旁。");Save();Chime();}
            return Pair("E   Medicinal garden   +100 health","E   药圃   生命 +100");
        }
        for(int i=0;i<crop.Length;i++)if(At(orchards07[i],2.65f) && crop[i].gameObject.activeSelf)
        {
            if(use)
            {
                if(i%2==0)progress.apples+=2;else progress.pears+=2;
                progress.harvestMask|=1<<i;FieldLife();Save();Chime();
                Notice(Pair("I    Open your bag to eat","I   打开背包食用"));
            }
            return i%2==0?Pair("E    Red apples  ·  +32 health","E    摘红苹果  ·  生命 +32"):Pair("E    Star pears  ·  +45 spirit","E    摘星梨  ·  灵力 +45");
        }
        return "";
    }
}
