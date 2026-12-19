using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    Transform shuttle;
    Transform[] riders;
    float shuttleSeconds;
    readonly Transform[] frontLeaves=new Transform[2];
    void MakeShuttle()
    {
        var m=new BayMesh();var lamps=new BayMesh();var panes=new BayMesh();
        var hull=C(0x1a7878);var roof=C(0xe85444);var cream=C(0xfff3d8);var glass=C(0x1d3549);
        m.Box(V(0,.41f,0),V(2.32f,.28f,7.54f),hull);
        m.Box(V(0,.893f,-.64f),V(2.3f,.74f,6.19f),cream);
        m.Box(V(0,2.666f,0),V(2.421f,.22f,7.55f),cream);
        m.Oval(V(0,2.792f,0),V(1.21f,.172f,3.79f),roof,24);
        m.Box(V(0,1.13f,3.525f),V(2.31f,1.31f,.384f),hull);
        m.Box(V(0,1.991f,3.49f),V(2.27f,1.17f,.132f),glass,Quaternion.Euler(-9,0,0));
        m.Box(V(0,2.571f,3.66f),V(1.95f,.346f,.223f),bluePaint);
        for(int s=-1;s<=1;s+=2){
            for(int k=-3;k<=1;k++){
                var a=V(s*1.12f,1.87f,.19f+k*1.09f);
                m.Box(a,V(.079f,1.38f,.094f),teak);
                m.Box(a+V(0,-.6f,.526f),V(.144f,.091f,1.055f),bronzeTrim);
                m.Box(a+V(-s*.345f,-.78f,.516f),V(.5f,.56f,.53f),roof);
                // Waiting passengers vary in height and paint. The boarding
                // actors below leave the cabin only when the doors are open.
                if(k%2==0){
                    m.Oval(a+V(-s*.42f,-.39f,.425f),V(.222f,.31f,.183f),k==0?bluePaint:hull);
                    m.Oval(a+V(-s*.42f,.047f,.425f),V(.119f,.157f,.15f),C(0xbc7956));
                    m.Oval(a+V(-s*.42f,.125f,.416f),V(.125f,.102f,.162f),walnutWood);
                }
            }
            for(int end=-1;end<=1;end+=2){
                var centre=V(1.04f*s,.414f,end*2.17f-.25f);
                m.Pole(centre-Vector3.right*.184f,centre+Vector3.right*.184f,.416f,.416f,C(0x1f242c),16);
                m.Pole(centre-Vector3.right*.2f,centre+Vector3.right*.2f,.255f,.255f,cream,16);
                lamps.Oval(V(.887f*s,.86f,3.732f*end),V(.14f,.12f,.064f),end>0?cream:roof);
            }
            m.Box(V(1.129f*s,1.855f,2.26f),V(.119f,1.35f,.139f),teak);
            m.Box(V(1.14f*s,1.51f,-3.57f),V(.195f,2.15f,.13f),teak);
            m.Box(V(.6f*s,1.533f,-3.612f),V(1.12f,2.13f,.168f),hull);
            lamps.Box(V(1.22f*s,2.67f,0),V(.048f,.064f,7.36f),bronzeTrim);
        }
        m.Box(V(0,.59f,3.81f),V(2.56f,.123f,.19f),cream);
        for(int i=-3;i<=3;i++)m.Box(V(0,1+.067f*i,3.736f),V(1.244f,.021f,.022f),bronzeTrim);
        shuttle=m.Finish("Number 12 • shore shuttle",transform,bay.paint);
        Sign(shuttle,V(0,2.569f,3.783f),180,.205f,"12 • SOLANA","12 路 • 晴湾");
        lamps.Finish("Running lamps",shuttle,lightInk);
        for(int i=0;i<2;i++){
            panes=new BayMesh();
            panes.Box(Vector3.zero,V(.082f,2.02f,.548f),hull);
            panes.Box(V(.05f,.361f,0),V(.038f,1.03f,.484f),glass);
            frontLeaves[i]=panes.Finish("Folding doors",shuttle,bay.paint);
        }
        riders=new Transform[3];
        for(int i=0;i<3;i++)riders[i]=DistantGuest(2*i+1);
        var fine=new BayMesh();
        for(int i=0;i<28;i++)
        {
            var p=V(-1621.15f,8.25f-.44f*Abs(Sin(i*PI/9)),-105+i*1.24f);
            fine.Oval(p,V(.088f,.141f,.089f),i%3==0?C(0xff9672):cream);
            if(i>0)fine.Pole(p,p+V(0,.44f*(Abs(Sin(i*PI/9))-Abs(Sin((i-1)*PI/9))),-1.24f),.012f,.012f,bronzeTrim);
        }
        fine.Finish("Solana • bulbs",transform,lightInk,false,false);
    }
    void ShoreService(float dt)
    {
        if(!shuttle)MakeShuttle();
        if(Here.x< -1870 || Here.x> -1370 || Here.z< -620 || Here.z>140)
        {
            shuttle.gameObject.SetActive(false);
            foreach(var r in riders)r.gameObject.SetActive(false);
            shuttleSeconds+=dt;
            return;
        }
        shuttle.gameObject.SetActive(true);
        // One clockwise loop with the two termini beyond the hotel row.
        // Reach the North Beach stop at second 26, close up at second 37.
        const float r0=3.52f;
        float u=Repeat(shuttleSeconds,97);
        float dwell=Clamp(u-26,0,11);
        float run=u-dwell;
        float z,x;
        float heading;
        if(run<26){z=-428+10*run;x=r0;heading=0;}
        else if(run<38.6f){z=-168+10*(run-26);x=r0;heading=0;}
        else if(run<43){float a=PI*(run-38.6f)/4.4f;z=-42+r0*Sin(a);x=r0*Cos(a);heading=-a*Rad2Deg;}
        else if(run<81.6f){z=-42-10*(run-43);x=-r0;heading=180;}
        else{float a=PI*(run-81.6f)/4.4f;z=-428-r0*Sin(a);x=-r0*Cos(a);heading=180-a*Rad2Deg;}
        var pos=V(-1632+5*Sin(.024f*z)+x,5.18f,z);
        var q=Yaw(heading+6.84f*Cos(.024f*z));
        var offset=Quaternion.Inverse(q)*(Here-pos);
        if(Abs(offset.x)>2.5f || offset.z<-.1f || offset.z>14 || Abs(offset.y)>3.5f || u>25.9f && u<37)
            shuttleSeconds+=dt;
        shuttle.SetPositionAndRotation(pos,q);
        float open=SmoothStep(0,1,Min(dwell,11-dwell));
        for(int i=0;i<2;i++)
            frontLeaves[i].localPosition=V(1.16f,1.56f,2.805f+(i*2-1)*(.278f+.52f*open));
        for(int i=0;i<3;i++)
        {
            var actor=riders[i];
            float s=dwell-.93f-1.59f*i;
            bool waiting=s>0 && s<6.44f;
            actor.gameObject.SetActive(waiting);
            if(!waiting)continue;
            actor.SetPositionAndRotation(pos+q*V(.81f,0,2.793f)+V(1.52f*s,.52f*(1-Clamp01(s))-.11f,0),Yaw(90));
            float stride=24*Sin(6.3f*s);
            actor.GetChild(0).localRotation=Quaternion.Euler(stride,0,0);
            actor.GetChild(1).localRotation=Quaternion.Euler(-stride,0,0);
        }
    }
}
