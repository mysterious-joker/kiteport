using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Each errand owns its path and its clock. Visibility only changes the mesh.
    // Distant walkers share a three-piece rig. Up to twelve close residents borrow
    // a full face, two hands, a rain canopy and gait from a reusable local pool.
    enum Errand { Guest, Clerk, Parcel, Ferry, Market, Photo, Busker, Porter, Crossing, Skater, Shopper, Reader, Scribe }
    sealed class Outing
    {
        public Vector3[] path;
        public float[] distance;
        public float start,finish,phase,length,speed,wait;
        public Errand kind;
        public int slot;
        public Transform far;
        public Vector3 current,heading;
        public bool moving,near,local,returning;
        public float stride,settled;
        public Bounds area;
        public bool Working(float hour)=>start<finish?hour>=start && hour<finish:hour>=start||hour<finish;
        public void Sample(float t)
        {
            float total=length/speed;
            float cycle=Repeat(t+phase,total*2+wait*2);
            returning=cycle>=total+wait;
            float elapsed=returning?cycle-total-wait:cycle;
            moving=elapsed<total;
            float step=Min(length,elapsed*speed);
            stride=moving?speed:0;
            if(local && total>2)
            {
                // Wait at the counter, pick up the basket, turn and walk back.
                // Reserve part of each stop for acceleration and braking.
                const float ease=.56f;
                moving=elapsed<total+ease;
                float remain=total+ease-elapsed;
                settled=Max(0,-remain);
                stride=speed*Clamp01(Min(elapsed,remain)/ease);
                step=elapsed<ease?speed*elapsed*elapsed/(2*ease):
                    remain<ease?length-speed*Pow(Max(0,remain),2)/(2*ease):speed*(elapsed-ease*.5f);
            }
            if(returning)step=length-step;
            int k=1;
            while(k<distance.Length-1 && distance[k]<step)k++;
            current=Vector3.Lerp(path[k-1],path[k],InverseLerp(distance[k-1],distance[k],step));
            heading=(path[k]-path[k-1])*(returning?-1:1);heading.y=0;heading.Normalize();
            if(!moving && local)
            {
                if(kind==Errand.Scribe)heading=returning?Vector3.back:Vector3.forward;
                if(kind==Errand.Reader && returning)heading=Vector3.right;
                if(slot==6)heading=returning?Vector3.right:Vector3.forward;
                if(slot==7)heading=returning?Vector3.forward:Vector3.back;
                if(slot==4 && returning)heading=Vector3.left;
                if(slot==8 && returning)heading=Vector3.left;
            }
            if(local && !moving && kind!=Errand.Clerk)
            {
                // Finish the errand before turning back toward the first leg.
                float pivot=SmoothStep(0,1,InverseLerp(wait-1.43f,wait-.56f,settled));
                var back=(returning?path[1]-path[0]:path[path.Length-2]-path[path.Length-1]);
                float turn=Vector3.SignedAngle(heading,back,Vector3.up);
                heading=Yaw(pivot*turn)*heading;
            }
            if(kind==Errand.Crossing){
                // Walk only in the all-red and cross-street windows. Both kerbs
                // remain occupied while the east-west lights are green.
                float u=Repeat(t,64);
                returning=u>=32;u=Repeat(u,32);
                float f=InverseLerp(13.7f,30.3f,u);
                moving=f>0 && f<1;
                stride=moving?speed:0;
                heading=returning?Vector3.back:Vector3.forward;
                current=Vector3.Lerp(path[0],path[1],returning?1-f:f);
            }
        }
    }
    readonly List<Outing> rounds=new();
    const int Faces=12;
    readonly Outing[] castAt=new Outing[Faces];
    readonly Figure[] walkers=new Figure[Faces];
    readonly GameObject[] canopies=new GameObject[Faces],parcels=new GameObject[Faces],cases=new GameObject[Faces];
    readonly Transform[] distant=new Transform[Faces];
    void PlanRoutes()
    {
        void Go(Errand kind,float open,float close,float pace,float pause,params Vector3[] line)
        {
            int n=rounds.Count;
            var way=new Outing{kind=kind,path=line,start=open,finish=close,phase=Repeat(n*37.437f,89f),speed=pace,
                distance=new float[line.Length],slot=n%Faces,wait=pause,area=new Bounds(line[0],Vector3.one)};
            for(int i=1;i<line.Length;i++){
                way.area.Encapsulate(line[i]);
                way.length+=Vector3.Distance(line[i-1],line[i]);
                way.distance[i]=way.length;
            }
            rounds.Add(way);
        }
        Vector3 Beach(float z,float side)=>V(-1632+5*Sin(.024f*z)+side,5.044f,z);
        // Each hotel's visitors cross its real central opening, then turn
        // toward reception. The rails and awning piers frame this clear lane.
        float[] xs={-1617,-1615,-1614,-1617,-1618,-1615};
        float[] zs={-88,-135,-200,-271,-345,-402};
        for(int j=0;j<xs.Length;j++)
        {
            var lobby=V(xs[j],5.147f,zs[j]);
            Go(Errand.Guest,0,24,1.24f,7.4f,lobby+V(-4.14f,-.122f,10),lobby+V(-4.14f,-.122f,0),
                lobby+V(-3.15f,0,0),lobby+V(5.79f,0,0),lobby+V(5.79f,0,-8.19f));
            Go(Errand.Clerk,6.1f,23.5f,.8f,5,lobby+V(8.38f,0,-11.1f),lobby+V(8.38f,0,-6.8f));
            Go(Errand.Photo,6,1,1.17f,4,lobby+V(-3.48f,-.09f,-13.8f),lobby+V(-3.48f,-.09f,-1.1f));
            // A group on the public path, seaward of the planted kerb.
            for(int i=0;i<4;i++){
                float side=-11.25f-i*.74f;
                int s=i%2==0?-1:1;
                Go(i==0?Errand.Skater:Errand.Guest,i<2?5:15,i==2?2:23.8f,i==0?3.02f:1.06f+i*.19f,2+i,
                    Beach(zs[j]+s*22,side),Beach(zs[j],side),Beach(zs[j]-s*22,side));
            }
        }
        // Morning deliveries, canal walk, boat festival, marina and evening queue.
        Go(Errand.Parcel,5,10,1.22f,6,V(-1604,5.1f,-114),V(-1619,5.1f,-114),V(-1620.5f,5.1f,-93));
        Go(Errand.Busker,7,2,.19f,16,V(-1621.5f,5.07f,-91),V(-1621.9f,5.07f,-91));
        Go(Errand.Photo,6,2,1.02f,9,V(-1615,5.04f,-167),V(-1621.5f,5.04f,-167),V(-1621.5f,5.04f,-138));
        Go(Errand.Ferry,5,1,1.29f,7,V(-1615,5.04f,-316),V(-1623,5.04f,-316),V(-1624,5.04f,-344));
        for(int k=0;k<5;k++){
            float off=k*.66f;
            Go(Errand.Ferry,0,24,1.31f+.08f*k,7+k,V(-1724,1.016f,-463.57f-off),V(-1803,1.016f,-463.57f-off),
                V(-1815,1.05f,-464.7f+.24f*k),V(-1823,1.06f,-464.7f+.24f*k));
            Go(Errand.Guest,6,1,1.06f+.06f*k,3+k,V(-1849+off,5.16f,-785),V(-1849+off,5.16f,-766),
                V(-1849+off,5.16f,-741));
            // Guests follow the two brass borders of the lobby inlay. Keep
            // the middle clear in both directions, even when all five arrive
            // at dusk. Queue alongside the lounge or desk, off the lift axis.
            var hotel=BayIsland.Maris;
            float side=k%2==0?1:-1;
            float lane=side*(1.57f+.69f*(k/2));
            float z=-21.3f-.57f*(k/2);
            Go(Errand.Guest,k<2?5:16,2,.77f+.25f*k,8-k,
                hotel+V(side*(12.6f-off),.01f,z),
                hotel+V(lane+.88f*side,.02f,z),
                hotel+V(lane,.02f,z+1.3f),
                hotel+V(lane,.02f,-6.25f),
                hotel+V(3.8f*side,.02f,-4.38f+.87f*(k/2)),
                hotel+V(4.75f*side,.02f,-4.38f+.87f*(k/2)));
        }
        Go(Errand.Clerk,0,24,.25f,8,Curator+V(-.35f,0,-.83f),Curator+V(.27f,0,-.83f));
        Go(Errand.Clerk,0,24,.29f,9,Rostrum+V(-1,.02f,-.73f),Rostrum+V(-1,.02f,.64f));
        Go(Errand.Photo,0,24,.87f,4,Salon+V(-7,0,3.88f),Salon+V(-2.83f,0,3.88f));
        Go(Errand.Photo,0,24,1.05f,3,YachtDeck+V(-3.69f,0,-5),YachtDeck+V(-3.69f,0,1.54f));
        Go(Errand.Clerk,0,24,.67f,3,YachtDeck+V(-1.1f,0,1.38f),YachtDeck+V(1.29f,0,1.38f));
        Go(Errand.Crossing,0,24,1.45f,4,V(-1145.5f,5.08f,-573.1f),V(-1145.5f,5.08f,-546.9f));
        for(int s=-1;s<=1;s+=2)
        for(int i=0;i<9;i++){
            int r=i%3,c=i/3;
            float x=-1510+c*140,z=-546.91f+r*.66f;
            Go(Errand.Guest,s==1?5:15,2,1.27f+.092f*r,4+i%5,V(x-50,5.108f,z),V(x+45,5.108f,z),V(x+45,5.108f,z+s*.53f));
        }
        for(int i=0;i<9;i++)
        {
            var p=BayIsland.ArcadeFront(1);
            var q=p+V(-16+.78f*i,0,3.4f);
            Go(Errand.Photo,17.8f,2.3f,.35f,.8f+i,q,q+V(.35f,0,.27f));
            Go(Errand.Guest,i<5?0:17.2f,i<5?24:2.4f,1.13f+.09f*i,4+i,
                p+V(-34,0,5.16f+.44f*(i%4)),p+V(26,0,5.16f+.44f*(i%4)));
        }
        // Spice stalls, the cloth lane, lamps on the lake and a firewood yard.
        for(int i=0;i<6;i++){
            int side=i%2==0?1:-1;
            float k=i/2;
            Go(Errand.Market,6,22,1.05f+.16f*i,4+k,V(597,7.038f,482+.56f*i),V(620+side*(7+k*7.8f),7.038f,482+.56f*i),
               V(620+side*(7+k*7.8f),7.038f,486.2f));
            Go(Errand.Clerk,5,20,.52f,8,V(620+side*(7+k*7.8f),7.068f,488.78f),V(621+side*(7+k*7.8f),7.068f,488.78f));
            Go(Errand.Porter,5,21,.96f+.14f*i,3+k,V(633+.65f*i,32.04f,1102),V(633+.65f*i,32.04f,1121),V(641,32.04f,1121));
            float n=k+1;
            float stall=15.1f+1.62f*Sin(1.81f*n+side*.74f)+.89f*Cos(.95f*n+side*1.43f);
            float counter=64+14*n+1.62f*Sin(n*3.18f+.83f*side);
            Go(Errand.Market,5,23,1.03f+.11f*i,3+k,V(1250+side*(5+k),9.06f,56),V(1250+side*(5+k),9.06f,counter),
                V(1250+side*(stall-4.52f),9.06f,counter));
            Go(Errand.Clerk,5,1,.51f,3+i,V(1250+side*(stall-3.69f),9.04f,counter-1.12f),V(1250+side*(stall-3.69f),9.04f,counter+1.12f));
            Go(Errand.Market,5,1,1.02f+.11f*i,7,V(335+side*(1+.67f*k),8.08f,505),V(335+side*(1+.67f*k),8.08f,536));
        }
        // Each of the twelve neighbours has a particular job. One casting
        // slot per person prevents changes of face as the camera pans around.
        void Town(int id,Errand kind,float open,float close,float pace,float pause,params Vector3[] line)
        {
            Go(kind,open,close,pace,pause,line);
            var path=rounds[rounds.Count-1];
            path.slot=id;path.local=true;
        }
        Vector3 Shop(float x,float z)=>V(x,Abs(x)>5?4.081f:4.055f,z);
        Vector3 Square(float x,float z)=>V(x,4.079f,z);
        Vector3 Lane(float x,float z)=>V(x,4.026f,z);
        Vector3 Reading(float x,float z)=>BayIsland.Stacks(x,.023f,z);
        Vector3 Court(float x,float z)=>V(x,14.166f,z);
        Town(0,Errand.Shopper,6,20,1.1f,10,Shop(-6.78f,-337),Shop(-2.81f,-337),
            Shop(-2.81f,-363),Shop(6.73f,-363));
        Town(1,Errand.Shopper,7,18,1.33f,6,Shop(6.84f,-337),Shop(2.58f,-337),
            Shop(2.58f,-350),Shop(6.94f,-350));
        Town(2,Errand.Shopper,6,22,1.14f,12,Shop(-6.68f,-358),Shop(-1.78f,-358),Shop(-1.78f,-329.47f),
            Lane(-18.97f,-329.47f),Lane(-30.67f,-329.47f),Lane(-30.67f,-325.91f));
        // A reader comes from the fountain, walks through the actual door,
        // pauses at the west stacks, then takes the same book to the desk.
        Town(3,Errand.Reader,8,21,.99f,17,Square(-4,-318),Square(-23.84f,-318),
            Lane(-23.84f,-308.26f),Lane(-27.62f,-308.26f),Reading(-.26f,-.42f),Reading(-.26f,.48f),
            Reading(-.26f,1.53f),Reading(-5.11f,1.53f),Reading(-5.11f,7.31f),Reading(-6.04f,7.31f));
        Town(4,Errand.Guest,6.7f,23,1.34f,12,Square(4.43f,-317.75f),Square(18,-317.75f),Square(22.1f,-316.09f),Square(26.8f,-316.09f),
            Square(28.5f,-319),V(30.6f,4.17f,-319),V(32.84f,4.17f,-319),
            // Cross the north return window beside the bentwood chairs,
            // between the two settings, and pause for the view of the square.
            V(35.19f,4.17f,-316.52f),V(35.19f,4.17f,-313.06f),
            V(33.12f,4.17f,-313.06f),V(31.63f,4.17f,-313.06f),
            V(31.04f,4.17f,-313.75f));
        Town(5,Errand.Scribe,7,20,.76f,18,Court(-3.38f,-260),Court(-2.04f,-260),
            Court(-2.04f,-257.57f),Court(-2.04f,-255.39f),Court(-3.5f,-255.39f));
        Town(6,Errand.Guest,0,24,1.06f,11,Court(-3.42f,-266.05f),Court(-1.48f,-266.05f),
            Court(-1.48f,-262.47f),Court(-3.53f,-262.47f));
        Town(7,Errand.Guest,7,23,1.2f,6,Square(-15.36f,-312.4f),Square(-15.36f,-316.96f),
            Square(-4.51f,-316.96f),Square(-3.16f,-314.62f),Square(.65f,-313.44f),
            Square(3.35f,-314.61f),Square(4.61f,-317.12f),Square(10.2f,-317.12f));
        Town(8,Errand.Shopper,6.4f,22,1.19f,9,Lane(-43,-330.86f),Lane(-23.64f,-330.86f),
            Lane(-23.64f,-325.89f));
        for(int i=0;i<3;i++)
        {
            var a=V(-23-8.17f*i,4.022f,-323.21f);
            Town(9+i,Errand.Clerk,6+i*.48f,22.8f+i*.35f,.76f+i*.038f,6+i*2.7f,a+Vector3.left*1.12f,a+Vector3.right*.92f);
        }
        // The dry dock stairs, rooftop and return alley exist on the same
        // continuous surfaces. Keep through movements away from shop doors.
        Go(Errand.Porter,5.8f,17.5f,1.17f,4,V(-1524,5.12f,-1073.5f),V(-1497.5f,5.12f,-1073.5f),V(-1497.5f,5.12f,-1071.4f));
        Go(Errand.Clerk,11,2,.73f,8,V(-1507.7f,9.4f,-1058.83f),V(-1502,9.4f,-1058.83f));
        Go(Errand.Parcel,6.3f,16.8f,.97f,6,V(20.22f,2.05f,3.1f),V(20.22f,2.05f,18.6f),V(21.86f,2.05f,19));
        Go(Errand.Market,7.4f,19.9f,1.16f,9,V(21.82f,2.05f,11.3f),V(21.79f,2.05f,4.01f),V(22.03f,2.05f,3.2f));
    }
}
