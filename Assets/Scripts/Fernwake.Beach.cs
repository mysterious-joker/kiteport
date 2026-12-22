using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    readonly Figure[] beachCrew=new Figure[10];

    sealed partial class Figure
    {
        Transform cycleCrank,cycleFront,cycleRear,ceramic;
        static readonly Vector3 chainRing=V(0,.339f,.282f);
        public void CyclingKit(Material paint)
        {
            var iron=C(0x374457);var chrome=C(0xbac5b9);
            var m=new BayMesh();
            m.Pole(V(-.104f,0,0),V(.104f,0,0),.074f,.074f,iron,14);
            foreach(int s in both)
            {
                var pedal=V(.092f*s,.137f*s,0);
                m.Pole(V(.089f*s,0,0),pedal,.012f,.012f,chrome,8);
                m.Pole(pedal,pedal+V(s*.091f,0,0),.016f,.016f,iron,8);
                var wheel=new BayMesh();
                for(int i=0;i<12;i++)
                {
                    float angle=i*PI/6;
                    wheel.Pole(V(.019f*(i%2==0?-1:1),0,0),V(0,.348f*Sin(angle),.348f*Cos(angle)),.0038f,.0038f,chrome,5);
                }
                wheel.Pole(V(-.024f,0,0),V(.024f,0,0),.048f,.048f,iron,12);
                var hub=wheel.Finish("Spokes",actor,paint);
                hub.localPosition=V(0,.369f,.28f+.6f*s);
                if(s>0)cycleFront=hub;else cycleRear=hub;
            }
            cycleCrank=m.Finish("Chainring and pedals",actor,paint);
            cycleCrank.localPosition=chainRing;
        }
        public void Pedal(float t)
        {
            float angle=t*6.5f;
            var crank=Quaternion.Euler(angle*Rad2Deg,0,0);
            cycleCrank.localRotation=crank;
            cycleRear.localRotation=cycleFront.localRotation=Quaternion.Euler(t*(5.84f/.37f)*Rad2Deg,0,0);
            float height=.984f+.004f*Sin(angle*2);
            var pivot=Vector3.up*.907f;
            body.localRotation=Quaternion.Euler(42+1.4f*Sin(angle*2),0,2.3f*Sin(angle));
            pelvis.localPosition=V(0,height-.907f,0);
            body.localPosition=pivot-body.localRotation*pivot+pelvis.localPosition;
            head.localRotation*=Quaternion.Euler(-33,0,0);
            foreach(int s in both)
            {
                var ankle=chainRing+crank*V(.13f*s,.137f*s,0)+V(0,.157f,-.112f);
                Plant(s<0?leftHip:rightHip,s<0?leftKnee:rightKnee,s<0?leftBoot:rightBoot,ankle,height,s);
                Reach(s,StreetGrip(V(s*.211f,1.049f,.697f)));
            }
        }

        public void SeatAtCafe()
        {
            var m=new BayMesh();
            m.Pole(V(0,-.047f,0),V(0,.036f,0),.036f,.049f,snow,18);
            m.Pole(V(0,.035f,0),V(0,.037f,0),.042f,.042f,C(0x583327),18);
            Strand(m,snow,.006f,.006f,V(.044f,.021f,0),V(.083f,.032f,0),V(.084f,-.024f,0),V(.038f,-.024f,0));
            ceramic=m.Finish("Espresso",body,finish);
        }
        public void Coffee(float t)
        {
            float sip=SmoothStep(0,1,Clamp01(2.3f*Cos(.78f*t+role)-1.25f));
            float height=.595f;
            pelvis.localPosition=V(0,height-.907f,0);
            body.localPosition+=V(0,height-.907f,-.008f);
            foreach(int s in both)
            {
                var ankle=V(.156f*s,.14f,.307f+s*.079f);
                Plant(s<0?leftHip:rightHip,s<0?leftKnee:rightKnee,s<0?leftBoot:rightBoot,ankle,height,s);
            }
            ceramic.localPosition=Vector3.Lerp(V(.113f,1.162f,.334f),V(.014f,1.566f,.175f),sip);
            ceramic.localRotation=Quaternion.Euler(-21*sip,0,0);
            Reach(1,ceramic.localPosition+V(.066f,0,0));
            Reach(-1,V(-.191f,1.066f,.311f));
            head.localRotation*=Quaternion.Euler(4+5*sip,Sin(t*.65f)*14*(1-sip),0);
        }
        public void SupportBoard()
        {
            Reach(1,StreetGrip(V(.389f,1.183f,.156f)));
        }
    }

    void CrewTick(float dt)
    {
        StreetTick(dt);
        ShoreService(dt);
        for(int i=0;i<beachCrew.Length;i++)
        {
            bool bike=i<2,surf=i==2||i==3,cash=i==7;
            bool on=cash || (bike||surf?Day>6 && Day<19:Day>7 && Day<10.6f || Day>16 && Day<22);
            Vector3 position;
            float facing;
            if(bike)
            {
                float phase=Repeat(time*5.84f+i*91,560);
                float z=-58-PingPong(phase,280);
                position=V(-1632+5*Sin(.024f*z)-6.66f,5.18f,z);
                facing=(phase<280?180:0)+6.8f*Cos(.024f*z);
            }
            else if(surf)
            {
                float u=Repeat(time*1.21f+i*17,41);
                position=V(-1643-PingPong(u,20.5f),5,-164+i%2*3.1f);
                if(GroundAt(position,out var ground))position.y=ground.point.y;
                facing=u<20.5f?-90:90;
            }
            else if(cash){position=V(-1876.42f,5.15f,-763);facing=90;}
            else
            {
                float z=i>=8?-194.84f:i==6?-93.16f:-82.84f;
                float side=i%2==0?1:-1;
                position=V(i>=8?-1615.54f:-1618.54f,5.142f,z+.822f*side);
                facing=side>0?180:0;
            }
            bool show=on && At(position,82);
            if(!show)
            {
                if(beachCrew[i]!=null && beachCrew[i].actor.gameObject.activeSelf)
                    beachCrew[i].actor.gameObject.SetActive(false);
                continue;
            }
            if(beachCrew[i]==null)
            {
                beachCrew[i]=Neighbor(i>=8?i-5:i==1?3:i,cash?"Concierge":bike?"Cyclist":surf?"Surfer":"Patron",position,facing,guest:!cash);
                if(surf)
                {
                    var board=new BayMesh();
                    board.Oval(V(.389f,.901f,.032f),V(.084f,.297f,1.311f),C(i==2?0x1fb6a3:0xed6161),19,9);
                    board.Oval(V(.403f,.902f,.03f),V(.079f,.082f,1.301f),C(0xffe8bb),12,6);
                    board.Pole(V(.433f,.924f,-.874f),V(.659f,.922f,-1.04f),.119f,.016f,C(0xfbf1d7));
                    board.Finish("Longboard",beachCrew[i].actor,bay.paint);
                }
                else if(bike)
                {
                    var m=new BayMesh();
                    var dark=C(0x2d363f);var c=C(0xee7f4c);
                    void Tube(Vector3 a,Vector3 b,float r,Color hue)=>m.Pole(a,b,r,r,hue,6);
                    var saddle=V(0,.909f,.046f);var stem=V(0,.948f,.697f);
                    var gear=V(0,.339f,.282f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var p=V(0,.369f,.28f+.6f*s);
                        Tube(p,gear,.021f,c);Tube(p,s>0?stem:saddle,.024f,dark);
                        for(int j=0;j<24;j++)
                        {
                            Vector3 Rim(int k)=>p+V(0,.354f*Sin(k*PI/12),.354f*Cos(k*PI/12));
                            Tube(Rim(j),Rim(j+1),.021f,dark);

                        }
                    }
                    Tube(saddle,gear,.023f,c);Tube(saddle,stem,.026f,c);Tube(gear,stem,.029f,c);
                    Tube(stem,stem+Vector3.up*.108f,.022f,dark);
                    Tube(stem+V(-.247f,.101f,0),stem+V(.247f,.101f,0),.024f,dark);
                    m.Oval(saddle,V(.117f,.034f,.133f),dark,14,8);
                    m.Finish("Shore cycle",beachCrew[i].actor,bay.paint);
                    beachCrew[i].CyclingKit(bay.paint);
                }
                else if(!cash){
                    beachCrew[i].SeatAtCafe();
                    var personBody=beachCrew[i].actor.GetComponent<LivingBody>();
                    personBody.Seated();personBody.mobile=false;
                }
                if(bike){
                    var cyclist=beachCrew[i].actor.GetComponent<LivingBody>();
                    cyclist.Add(V(0,.4f,0),.19f,1.72f);
                }
            }
            var person=beachCrew[i];
            person.actor.gameObject.SetActive(true);person.actor.SetPositionAndRotation(position,Yaw(facing));
            person.Perform(dt,cash && At(position,4),surf?1:0);
            if(bike)person.Pedal(time+i);else if(surf)person.SupportBoard();else if(!cash)person.Coffee(time+i);
        }
    }
}
