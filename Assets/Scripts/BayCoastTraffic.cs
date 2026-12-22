using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The same clock drives signal faces, stop-line decisions and clearance.
    // 0 = red, 1 = amber, 2 = green. The all-red interval clears the crossing.
    public static int Signal(float t,bool eastWest)
    {
        float phase=Repeat(t+(eastWest?0:16),32);
        return phase<11?2:phase<13?1:0;
    }

    public bool crossingOccupied;
    public int TrafficWaiting {get; private set;}
    public int TrafficMoving {get; private set;}
    public bool powerCut;
    readonly GameObject[] signalLamps=new GameObject[6];
    readonly List<CoastLane> lanes=new();
    float lastTraffic;
    public bool chronosField;
    int closedRoads;
    // Solana's timed events reserve only their actual streets. Keep other
    // lanes moving, along with the start and finish approaches. The relaxed
    // report run uses the public road with ordinary traffic throughout.
    bool Divert(Vector3 p)
    {
        if(closedRoads==0 || closedRoads==3)return false;
        if(Abs(p.z+830)<26 && p.x> -1625 && p.x< (closedRoads==1?-1384:-1124))return true;
        if(closedRoads==1)return false;
        return p.x> -1333 && p.x< -850 && p.z> -725 && p.z< -531 ||
            p.z> -861 && p.z< -531 && (Abs(p.x+1300)<29 || Abs(p.x+1160)<29);
    }
    public void CircuitTraffic(int eventType)
    {
        closedRoads=eventType;
        if(eventType==0)return;
        foreach(var lane in lanes)foreach(var driver in lane.drivers)
            if(driver.car.gameObject.activeSelf && Divert(driver.car.position))driver.car.gameObject.SetActive(false);
        Physics.SyncTransforms();
    }
    sealed class Motorist
    {
        public Transform car,brake,left,right;
        public float distance,speed,desired;
        public bool braking;
    }
    // Parallel lanes with circular corners. Distances increase in travel order,
    // including for the reverse direction. Each front bumper has one leader.
    sealed class CoastLane
    {
        readonly int index,sign;
        readonly float width,height,radius,turn;
        readonly Vector3 center;
        public readonly float length;
        public readonly List<(float line,bool eastWest)> signals=new();
        public readonly Motorist[] drivers;

        public CoastLane(int route,int direction,int count)
        {
            index=route;sign=direction;
            center=V(-1160,MetroGrade,-560);
            width=route==3 ? 756 : 840-280*route-26;
            height=route==3 ? 0 : 1080-270*route-26;
            radius=route==3?7.3f:13+direction*7.3f;
            turn=radius*PI*.5f;
            length=2*(width+height+2*turn);
            drivers=new Motorist[count];
            float at=0;
            for(int side=0;side<4;side++)
            {
                bool eastWest=side%2==0;
                float run=eastWest?width:height;
                if(index==3)
                {
                    if(eastWest)
                        for(int i=-2;i<=2;i++)
                            signals.Add((Repeat(direction*(at+width*.5f+140*i)-19.8f,length),true));
                }
                else
                {
                    int junctions=(eastWest?6:8)-2*route;
                    for(int i=1;i<=junctions;i++)
                    {
                        float d=(eastWest?140:135)*i-13;
                        float pos=direction>0?at+d:at+run-d;
                        signals.Add((Repeat(direction*pos-19.8f,length),eastWest));
                    }
                }
                at+=run+turn;
            }
        }

        public void Position(float distance,out Vector3 p,out Vector3 front,out int indicator)
        {
            float u=Repeat(distance*sign,length);
            int side=0;
            while(side<3)
            {
                float span=(side%2==0?width:height)+turn;
                if(u<=span)break;
                u-=span;side++;
            }
            float run=side%2==0?width:height;
            Vector3 dir=Ring((1-side)*PI*.5f);
            Vector3 outward=Vector3.Cross(Vector3.up,dir);
            float angle=Max(0,u-run)/radius;
            Vector3 normal=outward*Cos(angle)+dir*Sin(angle);
            p=center+outward*((side%2==0?height:width)*.5f)+dir*(Min(run,u)-run*.5f)+normal*radius;
            front=(dir*Cos(angle)-outward*Sin(angle))*sign;
            bool nearCorner=u>run || (sign>0?run-u:u)<18;
            indicator=nearCorner?-sign:0;
        }
    }

    void SignalPoles()
    {
        var heads=new BayMesh[6];
        for(int i=0;i<6;i++)heads[i]=new BayMesh();
        var frame=new BayMesh();
        var letters=new BayMesh();
        string[] avenues={"COAST","VISTA","LIDO","BEACON","LUMEN","SUNSET","PARK"};
        string[] streets={"PORT","SURF","SOL","COVE","NEON","AZURE","TIDE","AURA","PALMA"};
        var bright=new[]{C(0xff1828),C(0xffb422),C(0x00ff89)};
        for(int j=0;j<=8;j++)
        for(int i=0;i<=6;i++)
        for(int arm=0;arm<4;arm++)
        {
            bool eastWest=arm%2==1;
            Vector3 face=Ring(arm*PI*.5f);
            Vector3 right=Vector3.Cross(face,Vector3.up);
            var basePoint=V(-1580+140*i,5,-1100+135*j)+face*12.2f+right*12.2f;
            var high=basePoint+V(0,7.7f,0);
            var dark=C(0x182736);
            frame.Pole(basePoint,high,.158f,.113f,dark,6);
            frame.Pole(high,high-right*10.3f,.132f,.084f,dark,6);
            frame.Pole(basePoint,basePoint+V(0,1.46f,0),.29f,.21f,MGold,6);
            // Use a consistent cross-street name on all four approaches.
            var sign=high-right*7.1f+Vector3.up*.73f;
            frame.Box(sign,V(6.2f,1.31f,.21f),MStone,Yaw(arm*90));
            frame.Box(sign+face*.069f,V(6.04f,1.17f,.17f),C(0x106654),Yaw(arm*90));
            MWord(letters,sign+face*.188f,face,eastWest?avenues[i]:streets[j],MStone,.143f);
            for(int lane=0;lane<2;lane++)
            {
                var lamp=high-right*(4.8f+5*lane)-V(0,1.01f,0);
                var q=Yaw(arm*90);
                frame.Box(lamp,V(.94f,2.33f,.48f),MGold,q);
                frame.Box(lamp+face*.13f,V(.81f,2.23f,.34f),dark,q);
                for(int s=0;s<3;s++)
                {
                    Vector3 lens=lamp+V(0,.71f*(1-s),0)+face*.31f;
                    frame.Box(lens+V(0,.334f,0),V(.75f,.065f,.73f),dark,q);
                    frame.Pole(lens,lens+face*.076f,.31f,.3f,C(0x061824),10);
                    heads[(eastWest?0:3)+s].Pole(lens+face*.077f,lens+face*.12f,.269f,.276f,bright[s],10);
                }
            }
        }
        frame.Finish("Suspended signal heads",root,paint,true,false);
        letters.Finish("Meridian • street names",root,signalMaterial,false,false);
        for(int i=0;i<6;i++)
            signalLamps[i]=heads[i].Finish("Signal lens",root,signalMaterial,false,false).gameObject;
    }

    void TrafficFleet(int[] paintwork)
    {
        SignalPoles();
        var fleet=new Transform[paintwork.Length];
        for(int k=0;k<fleet.Length;k++)
        {
            var m=new BayMesh();
            bool minibus=k==4;
            Color coat=C(paintwork[k]);
            var road=CoastCar.Fleet[k switch{0=>4,1=>1,2=>3,3=>6,_=>17}];
            if(!minibus)new BayCars(road,m,coat);
            else
            {
                m.Box(V(0,.91f,0),V(2.05f,1.34f,4.83f),coat);
                m.Box(V(0,1.78f,-.06f),V(2,1.09f,4.64f),MGlass);
                m.Box(V(0,2.38f,-.06f),V(2.04f,.15f,4.72f),coat);
                for(int i=-2;i<=2;i++)m.Box(V(0,1.86f,i*1.14f-.07f),V(2.035f,1.04f,.115f),coat);
                m.Box(V(0,1.08f,0),V(2.07f,.23f,4.84f),C(0xff7952));
            }
            var head=new BayMesh();
            var stop=new BayMesh();
            for(int i=0;i<4;i++)
            {
                float r=minibus?.345f:road.radius;
                var p=minibus?MWheelPos(i):V((road.width-.135f)*(i%2==0?-1:1),r,road.axle*(i<2?1:-1));
                m.Pole(p-Vector3.right*.14f,p+Vector3.right*.14f,r,r,C(0x172333),10);
                m.Pole(p-Vector3.right*.16f,p+Vector3.right*.16f,r*.66f,r*.66f,MStone,8);
            }
            for(int s=-1;s<=1;s+=2)
            {
                if(!minibus && road.id==3)
                    head.Oval(V(.693f*s,.897f,road.length),V(.143f,.143f,.084f),MFrost,9,5);
                else head.Box(V(s*.583f,minibus?.433f:road.Race?.425f:.691f,minibus?2.43f:road.length),V(.38f,.121f,.08f),MFrost);
                stop.Box(V(s*.586f,.707f,minibus?-2.43f:-road.length),V(.44f,.144f,.069f),C(0xff142a));
            }
            var car=fleet[k]=m.Finish(minibus?"Coral shuttle":"Meridian motorist",root,paint);
            var hit=car.gameObject.AddComponent<BoxCollider>();
            hit.center=V(0,minibus?1.3f:road.canopy*.5f,0);hit.size=V(2,minibus?2.32f:road.canopy-.21f,minibus?4.73f:road.length*1.97f);
            head.Finish("Running lamps",car,signalMaterial,false,false);
            stop.Finish("Brakes",car,signalMaterial,false,false);
            for(int s=-1;s<=1;s+=2)
            {
                var lamp=new BayMesh();
                foreach(int end in new[]{-1,1})lamp.Box(V(.841f*s,.611f,(minibus?2.44f:road.length-.095f)*end),V(.125f,.13f,.15f),MGold);
                lamp.Finish(s<0?"Left":"Right",car,signalMaterial,false,false);
            }
            car.gameObject.SetActive(false);
        }
        int serial=0;
        for(int route=0;route<4;route++)
        for(int sign=-1;sign<=1;sign+=2)
        {
            if(route==3 && sign<0)continue;
            var lane=new CoastLane(route,sign,route==3?16:22-4*route);
            lanes.Add(lane);
            for(int k=0;k<lane.drivers.Length;k++)
            {
                var car=Object.Instantiate(fleet[(serial++ + k/4)%fleet.Length],root);
                lane.drivers[k]=new Motorist{car=car,brake=car.GetChild(1),left=car.GetChild(2),right=car.GetChild(3),
                    distance=(k+MR(.06f,.42f))*lane.length/lane.drivers.Length,desired=MR(10,15)};
            }
        }
    }

    void TrafficStep(float t,Vector3 eye)
    {
        TrafficWaiting=TrafficMoving=0;
        for(int i=0;i<6;i++)
        {
            bool active=Signal(t,i<3)==i%3;
            if(signalLamps[i].activeSelf!=active)signalLamps[i].SetActive(active);
        }
        float dt=Clamp(t-lastTraffic,0,.08f);lastTraffic=t;
        Vector3 explorer=Shader.GetGlobalVector("_ExplorerFoot");
        bool visible=eye.x< -350 && eye.z<380 && eye.z> -1500;
        bool sync=false;
        foreach(var lane in lanes)
        for(int i=0;i<lane.drivers.Length;i++)
        {
            var car=lane.drivers[i];
            var leader=lane.drivers[(i+1)%lane.drivers.Length];
            lane.Position(car.distance,out var p,out var dir,out var turn);
            float room=Repeat(leader.distance-car.distance,lane.length)-7.6f;
            float limit=turn==0?car.desired:8;
            float stop=10000;
            foreach(var (line,eastWest) in lane.signals)
            {
                float d=Repeat(line-car.distance,lane.length);
                if(d>56)continue;
                int light=Signal(t,eastWest);
                if(light==0 || light==1 && d>=car.speed*car.speed/12f)stop=Min(stop,d);
            }
            Vector3 offset=explorer-p;
            // Hold the east-west approach while a walker finishes the marked crossing.
            if(crossingOccupied && Abs(p.z+560)<10 && Abs(dir.x)>.95f){
                float gap=(-1145.5f-p.x)*dir.x;
                if(gap>0 && gap<52)stop=Min(stop,Max(0,gap-4.2f));
            }
            float forward=Vector3.Dot(offset,dir);
            if(Abs(offset.y)<3.6f && forward>0 && forward<54 && Abs(offset.z*dir.x-offset.x*dir.z)<3.8f)
                room=Min(room,forward-6);
            bool near=visible && (eye-p).sqrMagnitude<415*415 && !Divert(p);
            // Watch the lane for a parked car or a driver still clearing the
            // box. The tangent is only useful for a few metres in a bend.
            if(near && Physics.SphereCast(p+Vector3.up*1.12f+dir*3.84f,.94f,dir,out var obstacle,
                   turn==0?33:6,1|LivingBody.Mask,QueryTriggerInteraction.Ignore))
                room=Min(room,obstacle.distance-1.5f);
            room=Max(0,Min(room,stop));
            float desired=Min(limit,Sqrt(room*8.4f));
            if(chronosField)desired*=Lerp(.28f,1,InverseLerp(11,35,offset.magnitude));
            float speed=MoveTowards(car.speed,desired,(desired<car.speed?6.4f:3.1f)*dt);
            if(room<.002f)speed=0;
            if(speed==0 && stop<1)TrafficWaiting++;
            if(speed>.5f)TrafficMoving++;
            car.braking=speed<car.speed-.008f || speed<.6f;
            car.speed=speed;
            car.distance=Repeat(car.distance+Min(room,speed*dt),lane.length);
            if(!near)
            {
                if(car.car.gameObject.activeSelf)car.car.gameObject.SetActive(false);
                continue;
            }
            car.car.SetPositionAndRotation(p,Quaternion.LookRotation(dir));
            if(!car.car.gameObject.activeSelf)car.car.gameObject.SetActive(true);
            sync=true;
            bool blink=Repeat(t,.68f)<.36f;
            Lamp(car.left,blink && turn<0);
            Lamp(car.right,blink && turn>0);
            Lamp(car.brake,car.braking);
        }
        if(sync)Physics.SyncTransforms();

        static void Lamp(Transform lamp,bool value)
        {
            if(lamp.gameObject.activeSelf!=value)lamp.gameObject.SetActive(value);
        }
    }
}
