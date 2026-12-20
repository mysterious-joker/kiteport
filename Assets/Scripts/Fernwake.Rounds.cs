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
    enum Errand { Guest, Clerk, Parcel, Ferry, Market, Photo, Busker, Porter, Crossing, Skater }
    sealed class Outing
    {
        public Vector3[] path;
        public float[] distance;
        public float start,finish,phase,length,speed,wait;
        public Errand kind;
        public int slot;
        public Transform far;
        public Vector3 current,heading;
        public bool moving,near;
        public Bounds area;
        public bool Working(float hour)=>start<finish?hour>=start && hour<finish:hour>=start||hour<finish;
        public void Sample(float t)
        {
            float total=length/speed;
            float cycle=Repeat(t+phase,total*2+wait*2);
            bool returning=cycle>=total+wait;
            float elapsed=returning?cycle-total-wait:cycle;
            moving=elapsed<total;
            float step=Min(length,elapsed*speed);
            if(returning)step=length-step;
            int k=1;
            while(k<distance.Length-1 && distance[k]<step)k++;
            current=Vector3.Lerp(path[k-1],path[k],InverseLerp(distance[k-1],distance[k],step));
            heading=(path[k]-path[k-1])*(returning?-1:1);heading.y=0;heading.Normalize();
            if(kind==Errand.Crossing){
                // Walk only in the all-red and cross-street windows. Both kerbs
                // remain occupied while the east-west lights are green.
                float u=Repeat(t,64);
                returning=u>=32;u=Repeat(u,32);
                float f=InverseLerp(13.7f,30.3f,u);
                moving=f>0 && f<1;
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
            Go(Errand.Guest,k<2?5:16,2,.77f+.25f*k,8-k,V(-1543+off,5.13f,-540),V(-1531+off*.48f,5.14f,-540),
                V(-1531+off*.48f,5.14f,-519),V(-1527,5.14f,-518));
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
            Go(Errand.Market,5,23,1.03f+.11f*i,3+k,V(1250+side*(5+k),9.06f,56),V(1250+side*(5+k),9.06f,78+14*k),
                V(1250+side*10.96f,9.06f,78+14*k));
            Go(Errand.Clerk,5,1,.51f,3+i,V(1250+side*11.43f,9.04f,77+14*k),V(1250+side*11.43f,9.04f,79+14*k));
            Go(Errand.Market,5,1,1.02f+.11f*i,7,V(335+side*(1+.67f*k),8.08f,505),V(335+side*(1+.67f*k),8.08f,536));
            // Six former coincident return trips now use separate lanes.
            // At each turn the innermost traveller has the longest walk.
            float lane=side*(1.9f+k*.94f),door=-334-k*7;
            Go(Errand.Market,6,22,1.02f+.087f*i,2+i,V(lane,4.052f,-365+k),V(lane,4.052f,door),
                V(side*6.8f,4.077f,door));
            // The city and desert share this pool. Modulo routing used the
            // same actors in side-by-side lanes, even at touching distance.
            rounds[rounds.Count-1].slot=i;
            float z=-331.65f+.66f*i;
            Go(Errand.Guest,4,24,1.11f+.093f*i,4,V(-16,4.023f,z),V(-41,4.023f,z));
            rounds[rounds.Count-1].slot=6+i;
        }
        for(int i=0;i<3;i++){
            var a=V(-23-8.17f*i,4.08f,-323.2f);
            Go(Errand.Clerk,6,24,.52f,4,a,a+V(1,0,0));
        }
    }
}
