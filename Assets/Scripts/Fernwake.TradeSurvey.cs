using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    Transform CarveTreasure(int i,Vector3 p)
    {
        var m=new BayMesh();var cyan=C(0x34c7bd);
        m.Pole(Vector3.zero,Vector3.up*.088f,.38f,.34f,bluePaint,20);
        if(i==0){
            m.Oval(V(0,.269f,0),V(.217f,.211f,.29f),cyan,14,9);
            m.Oval(V(0,.289f,-.228f),V(.164f,.138f,.16f),bronzeTrim,14,7);
            for(int k=0;k<8;k++){
                int s=k%2==0?-1:1;
                m.Pole(V(s*.115f,.31f,.082f*k-.32f),V(s*.446f,.646f,.093f*k-.36f),.066f,.027f,k<4?bronzeTrim:cyan,6);
            }
        }
        else if(i==1)
        {
            for(int j=-6;j<=6;j++)
            {
                var dir=V(Sin(j*.212f),Cos(j*.212f),.083f);
                m.Pole(new Vector3(0,.139f,.033f),dir*.49f+Vector3.up*.135f,.044f,.069f,j%2==0?C(0xffb1ba):C(0xfceacf),9);
            }
            m.Oval(V(0,.29f,-.117f),Vector3.one*.157f,C(0xe1fff0),16);
        }
        else for(int s=-1;s<=1;s+=2){
            Vector3 Point(int k)=>V(s*.069f*k,.083f+k*.053f,.145f*Sin(k*.53f));
            for(int j=0;j<7;j++){
                m.Pole(Point(j),Point(j+1),.078f-.007f*j,.068f-.007f*j,cyan,9);
                if(j%2==1)m.Pole(Point(j),Point(j)+V(-s*.074f,.377f,.03f),.038f,.004f,C(0xb5efff));
            }
        }
        var root=m.Finish("Excavation • "+TreasureName(i),transform,bay.paint);
        root.position=p;return root;
    }
    void DigArt()
    {
        for(int i=0;i<3;i++)
        {
            var m=new BayMesh();var p=DigNotes[i];var cache=Caches[i];
            m.Box(p+Vector3.up*.31f,V(.94f,.62f,.82f),teak);
            m.Box(p+V(.08f,.64f,0),V(.69f,.022f,.667f),C(0xffdea0),Yaw(-7));
            m.Pole(p+V(-.39f,.734f,.128f),p+V(.363f,.734f,.18f),.071f,.071f,bronzeTrim,14);
            m.Box(cache+Vector3.up*.14f,V(1.25f,.41f,.85f),walnutWood);
            for(int k=-1;k<=1;k+=2)m.Box(cache+V(k*.48f,.15f,0),V(.098f,.47f,.91f),bronzeTrim);
            if(i==1)
            {
                // A tide pilot works suspended above the seabed. Tie the find
                // to the floor of the workshop, away from the bell's clapper.
                for(int k=-1;k<=1;k+=2)
                for(int j=-1;j<=1;j+=2){
                    var foot=cache+V(.5f*k,0,.29f*j);
                    var anchor=foot+V(.51f*k,-6.1f,.43f*j);
                    m.Pole(anchor,foot,.046f,.036f,bronzeTrim,6);
                    m.Oval(anchor,V(.32f,.27f,.49f),teak,9,5);
                    m.Pole(foot,foot+V(0,4.1f,0),.017f,.013f,C(0x539b99));
                    m.Oval(foot+V(0,4.14f,0),V(.14f,.21f,.14f),C(0xaee5ec));
                }
            }
            treasures[i]=CarveTreasure(i,cache+Vector3.up*.37f);
            m.Finish("Restoration survey",transform,bay.paint);
        }
        var wreck=new BayMesh();var b=DigNotes[1];
        Vector3 Rib(float side,int k,int plank)
            =>b+V(side*(1.28f+.23f*plank)*Cos(k*.113f),-1.84f+.31f*plank+.024f*k*k+k*.068f,k*.759f);
        for(int k=-8;k<9;k++){
            for(int side=-1;side<=1;side+=2)
            for(int j=0;j<6;j++)
            {
                var p=Rib(side,k,j);
                if(k%2==0)wreck.Pole(p,Rib(side,k,j+1),.169f,.142f,walnutWood,6);
                if(k<8 && (k+j*7)%11!=0 && !(side==1 && j>2 && k<=2 && k>=-3))
                    wreck.Pole(p,Rib(side,k+1,j),.17f,.17f,teak,6);
            }
        }
        wreck.Pole(b+V(-1,-1.93f,1),b+V(-5,3.54f,3.7f),.231f,.127f,teak);
        wreck.Pole(b+V(-4,1.85f,1.43f),b+V(-4,1.99f,4.26f),.095f,.091f,teak);
        wreck.Finish("Wreck • broken tender",transform,bay.paint,true);
    }
}
