using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    readonly float[] distanceAt=new float[Faces];
    readonly Outing[] lastAt=new Outing[Faces];
    readonly Transform[] instruments=new Transform[Faces];
    readonly Transform[] rollers=new Transform[Faces];
    void FitOut(int slot)
    {
        int role=slot%8;
        var figure=walkers[slot]=Neighbor(role,"Market guest",Here,0,.916f+.027f*(slot%5),guest:true);
        var actor=figure.actor;
        var canopy=new BayMesh();var wheel=new BayMesh();
        var strings=new BayMesh();var blades=new BayMesh();
        var side=V(-.33f,2.15f,.17f);
        canopy.Pole(side,side-Vector3.up*1.13f,.017f,.014f,walnutWood,7);
        for(int i=0;i<12;i++)
        {
            var a=Ring(i*PI/6);var b=Ring((i+1)*PI/6);
            var shade=i%2==0?C(0xffe7b6):slot%2==0?C(0xbe5244):C(0x397784);
            var l=side+a*.817f-Vector3.up*.237f;var r=side+b*.817f-Vector3.up*.237f;
            canopy.Face(side+b*.027f,side+a*.027f,l,r,shade);
            canopy.Face(r,l,side+a*.027f,side+b*.027f,shade*.77f);
            canopy.Pole(l,r,.016f,.016f,bronzeTrim,6);
        }
        canopies[slot]=canopy.Finish("Hotel parasol",actor,bay.paint).gameObject;
        parcels[slot]=figure.MarketBasket().gameObject;
        var tint=C(slot%2==0?0xb8533e:0x177075);
        wheel.Box(V(.43f,.311f,-.35f),V(.302f,.57f,.329f),tint,Quaternion.Euler(14,0,0));
        for(int j=-1;j<=1;j+=2){
            var h=V(.43f+j*.106f,.577f,-.297f);
            wheel.Pole(h,h+V(0,.337f,.124f),.018f,.018f,bronzeTrim);
            wheel.Oval(V(h.x,.058f,-.441f),V(.054f,.06f,.059f),bluePaint);
            wheel.Box(V(h.x,.311f,-.35f),V(.042f,.58f,.342f),bronzeTrim,Quaternion.Euler(14,0,0));
        }
        wheel.Pole(V(.324f,.914f,-.173f),V(.536f,.914f,-.173f),.021f,.021f,walnutWood,8);
        cases[slot]=wheel.Finish("Valet bag",actor,bay.paint).gameObject;
        var centre=V(.131f,1.14f,.339f);
        strings.Oval(centre,V(.243f,.235f,.082f),teak,14);
        strings.Oval(centre+V(0,0,.085f),V(.103f,.104f,.011f),walnutWood,14);
        strings.Pole(centre,centre+V(-.546f,.256f,0),.062f,.042f,teak);
        for(int j=-2;j<=2;j++)strings.Pole(centre+V(.14f,.012f*j,.103f),centre+V(-.549f,.261f+.006f*j,.073f),.003f,.003f,bronzeTrim,5);
        instruments[slot]=strings.Finish("Salt air lute",actor,bay.paint);
        blades.Oval(V(0,.018f,0),V(.161f,.027f,.513f),C(0xcc4e38),14);
        for(int j=-1;j<=1;j+=2)blades.Pole(V(-.144f,.017f,.343f*j),V(.144f,.017f,.343f*j),.064f,.064f,walnutWood);
        rollers[slot]=blades.Finish("Boardwalk skate",actor,bay.paint);
    }
    Transform DistantGuest(int id)
    {
        int i=id%6;
        if(distant[i])return Instantiate(distant[i],transform);
        var jacket=new BayMesh();
        var hue=C(i switch{0=>0x29717a,1=>0xf9e5bb,2=>0xab6041,3=>0xb15478,4=>0x398695,_=>0x454361});
        var skin=C(i%3==0?0xbe794f:0xf3b693);
        jacket.Pole(V(0,.826f,0),V(0,1.391f,0),.147f,.188f,hue,7);
        jacket.Oval(V(0,1.609f,0),V(.129f,.167f,.144f),skin,7,4);
        jacket.Oval(V(0,1.69f,-.021f),V(.142f,.14f,.157f),walnutWood,8,4);
        for(int j=-1;j<=1;j+=2)
            jacket.Pole(V(.145f*j,1.34f,0),V(.231f*j,.871f,.08f),.086f,.055f,hue,6);
        var person=distant[i]=jacket.Finish("Market silhouette",transform,bay.paint,false,false);
        var leg=new BayMesh();
        leg.Pole(Vector3.zero,V(0,-.79f,0),.104f,.068f,bluePaint,6);
        leg.Oval(V(0,-.816f,.034f),V(.072f,.063f,.113f),walnutWood,8,4);
        var pivot=leg.Finish("Stride",person,bay.paint,false,false);
        pivot.localPosition=V(-.098f,.88f,0);
        Instantiate(pivot,person).localPosition=V(.098f,.88f,0);
        return person;
    }
    void StreetTick(float dt)
    {
        if(rounds.Count==0)PlanRoutes();
        for(int i=0;i<Faces;i++){distanceAt[i]=float.MaxValue;castAt[i]=null;}
        bay.crossingOccupied=false;
        foreach(var path in rounds)
        {
            bool near=path.Working(Day) && path.area.SqrDistance(Here)<175*175;
            if(!near)
            {
                if(path.far && path.far.gameObject.activeSelf)path.far.gameObject.SetActive(false);
                continue;
            }
            path.Sample(path.local && Stage!=5?worldHours*68:time);
            if(path.local)bay.PedestrianDoor(path.current);
            if(path.kind==Errand.Crossing && path.moving)bay.crossingOccupied=true;
            float ds=(Here-path.current).sqrMagnitude;
            path.near=ds<157*157;
            int slot=path.slot;
            // Keep the full local cast through the street-to-room sightline.
            // Hysteresis prevents a person swapping detail every step at the cutoff.
            float range=path.local?(lastAt[slot]==path && walkers[slot]!=null && walkers[slot].actor.gameObject.activeSelf?64:54):39;
            if(ds<range*range && ds<distanceAt[slot])
            {
                castAt[slot]=path;distanceAt[slot]=ds;
            }
        }
        bool created=false;float musician=99;
        foreach(var path in rounds)
        {
            if(!path.near)continue;
            path.near=false;
            int i=path.slot;
            bool close=castAt[i]==path;
            if(close && walkers[i]==null){
                if(!created){FitOut(i);created=true;}else close=false;
            }
            var facing=Quaternion.LookRotation(path.heading);
            var pos=path.current;
            if(path.kind==Errand.Busker)musician=Vector3.Distance(Here,pos);
            if(path.kind==Errand.Clerk && !path.moving){
                if(At(pos,4) && (pos-Here).sqrMagnitude>.09f)facing=Yaw(Atan2(Here.x-pos.x,Here.z-pos.z)*Rad2Deg);
                else if(pos.z>480 || pos.x<10 && pos.x>-100)facing=Yaw(180);
                else if(pos.x< -1800)facing=Yaw(pos.z< -466?0:90);
                else if(pos.x< -1000)facing=Yaw(-90);
            }
            if(pos.x< -1600 && pos.z> -420 && pos.x> -1670 && GroundAt(pos,out var soil))pos.y=Max(pos.y-.17f,soil.point.y);
            if(close)
            {
                if(path.far && path.far.gameObject.activeSelf)path.far.gameObject.SetActive(false);
                var g=walkers[i];var p=g.actor;
                if(!p.gameObject.activeSelf)p.gameObject.SetActive(true);
                if(lastAt[i]==path)facing=Quaternion.Slerp(p.rotation,facing,1-Exp(-8*dt));
                lastAt[i]=path;
                p.SetPositionAndRotation(pos,facing);
                bool task=path.kind==Errand.Scribe ||
                    path.kind==Errand.Reader && (path.returning || !path.moving) ||
                    path.local && i==4 && !path.moving && !path.returning;
                if(task)g.PrepareProp();
                g.Perform(dt,false,path.stride/1.35f,!task);
                bool bag=path.kind==Errand.Guest && pos.z<0 && pos.x< -1390 && i%2==0;
                bool parcelsOut=path.kind==Errand.Shopper ?
                    (path.returning?path.moving || path.settled<1.4f:!path.moving && path.settled>path.wait-2.12f):
                    path.kind is Errand.Porter or Errand.Parcel || path.kind==Errand.Market && path.returning;
                bool strings=path.kind==Errand.Busker;
                Toggle(parcels[i],parcelsOut);Toggle(cases[i],bag);
                Toggle(instruments[i].gameObject,strings);Toggle(rollers[i].gameObject,path.kind==Errand.Skater);
                if(parcelsOut)g.CarryMarket();
                else if(bag || strings)g.CarryTravelGear(bag,strings,time);
                bool rain=storm>.28f && path.kind==Errand.Guest && pos.z<0 && (pos.x< -500 || path.local && pos.y<4.1f)
                    && !(Abs(pos.x+1614)<6 && pos.z> -427) && Abs(pos.z+465)>14;
                Toggle(canopies[i],rain);
                if(rain)g.OpenParasol();
                continue;
            }
            if(!path.far)path.far=DistantGuest(i);
            var actor=path.far;
            if(!actor.gameObject.activeSelf)actor.gameObject.SetActive(true);
            actor.SetPositionAndRotation(pos,facing);
            float s=path.moving?Sin(time*5.91f+path.phase)*23:0;
            actor.GetChild(0).localRotation=Quaternion.Euler(s,0,0);
            actor.GetChild(1).localRotation=Quaternion.Euler(-s,0,0);
        }
        for(int i=0;i<Faces;i++)if(walkers[i]!=null && castAt[i]==null)Toggle(walkers[i].actor.gameObject,false);
        soundscape?.Busking(dt,musician);
        static void Toggle(GameObject obj,bool show){if(obj.activeSelf!=show)obj.SetActive(show);}
    }
}
