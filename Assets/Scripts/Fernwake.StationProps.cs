using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    readonly Transform[] inlet=new Transform[3], litWay=new Transform[3];
    Transform loosePlate;
    float lanternStart=-50;
    void MakeStationProps()
    {
        Color brass=C(0xc78a39),edge=C(0xffd989),iron=C(0x264045),cedar=C(0x81432c), turquoise=C(0x2b9f98);
        var plate=new BayMesh();
        plate.Box(Vector3.zero,V(.62f,.036f,.63f),iron);
        plate.Box(V(0,.031f,0),V(.56f,.04f,.57f),brass);
        for(int j=0;j<4;j++){
            var p=Ring(.7854f+j*PI*.5f)*.33f;
            plate.Pole(p,p+V(0,.063f,0),.025f,.024f,edge,8);
        }
        for(int j=-1;j<=1;j++)plate.Box(V(j*.102f,.06f,0),V(.049f,.022f,j==1?.291f:.094f),iron);
        loosePlate=plate.Finish("Oren • paired brass",bay.root,bay.paint);
        loosePlate.position=FirstEcho;
        // Lathed bell wall with visible return rim. No clapper inside the casting.
        var bell=new BayMesh();
        var skirt=new[]{new Vector2(.08f,1.57f),new Vector2(.24f,1.52f),new Vector2(.31f,1.41f),
            new Vector2(.36f,1.1f),new Vector2(.38f,.91f),new Vector2(.423f,.85f),new Vector2(.47f,.79f),
            new Vector2(.545f,.762f),new Vector2(.554f,.72f),new Vector2(.49f,.71f),new Vector2(.31f,.92f),new Vector2(.21f,1.39f)};
        for(int j=0;j<40;j++)
        for(int h=1;h<skirt.Length;h++){
            Vector3 Lathe(int a,int b)=>Ring(a*PI/20)*skirt[b].x+Vector3.up*skirt[b].y;
            bell.Face(Lathe(j,h),Lathe(j+1,h),Lathe(j+1,h-1),Lathe(j,h-1),h>=10?iron:h is 4 or 8?edge:h is 3 or 6?turquoise:brass);
        }
        foreach(int s in new[]{-1,1}){
            var t=V(.72f*s,1.72f,0);
            for(int i=-1;i<=1;i+=2)bell.Pole(V(t.x,-.14f,.48f*i),t,.091f,.082f,cedar,8);
            bell.Box(V(t.x,.17f,0),V(.19f,.14f,1.28f),iron);
        }
        bell.Box(V(0,1.67f,0),V(1.76f,.15f,.16f),cedar);
        bell.Pole(V(0,1.72f,0),V(0,1.51f,0),.097f,.077f,brass,16);
        bell.Box(V(.68f,1.28f,-.23f),V(.38f,.32f,.033f),C(0xffedcd));
        for(int i=0;i<5;i++)bell.Box(V(.67f,1.38f-i*.049f,-.252f),V(i==4?.11f:.23f,.009f,.012f),iron);
        Transform rack=bell.Finish("Ferry repairs · 07:10",bay.root,bay.paint);
        var site=BayGaugeGround+V(1.42f,0,0);
        site.y=BayIsland.Height(site.x,site.z);
        rack.position=site;
        BayIsland.Block(rack,V(0,1,0),V(1.65f,1.59f,.75f));
        for(int i=0;i<3;i++)
        {
            // Salt adheres to both ends. The settling motes and pennants give the direction.
            var tell=new BayMesh();
            for(int j=0;j<7;j++)
                tell.Oval(Ring(j*2.4f)*.16f+V(0,j*.05f,0),Vector3.one*(.027f+.015f*Cos(3*j)),edge,8,5);
            inlet[i]=tell.Finish("Breath of the nursery",bay.root,lightInk,false,false);
            var fins=new BayMesh();
            for(int j=0;j<=32;j++){
                float a=PI*j/32;
                var p=V(Cos(a)*3.54f,Sin(a)*3.54f,0);
                fins.Pole(p,p*.94f,.047f,.033f,edge,7);
                if(j%4==0)fins.Oval(p,V(.12f,.12f,.09f),turquoise,8,6);
            }
            litWay[i]=fins.Finish("Pilot's lights",bay.root,lightInk,false,false);
            litWay[i].position=Currents[i];
        }
    }
    void SignalMotion()
    {
        if(!loosePlate)return;
        float f=Repeat(time,3.7f);
        float beat=f<.16f || f>.39f && f<.55f || f>.77f && f<1.5f?1:0;
        loosePlate.localRotation=Quaternion.Euler(ReadLeaf(0) && !progress.bridgeEcho?6*beat:0,0,0);
        for(int i=0;i<3;i++){
            float u=Repeat(time*(i==0 && !progress.airSolved?.48f:1),1);
            float d=i==0?1-u:u;
            inlet[i].position=Roots[i]+V(.18f*Sin(time*5+i),.33f+d*(i==1?1.49f:.88f),.2f);
            litWay[i].gameObject.SetActive(ResolvedStop(4) && time-lanternStart>i*.67f && At(Currents[i],155));
        }
    }
}
