using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    readonly Figure[] beachCrew=new Figure[10];

    sealed partial class Figure
    {
        public void Pedal(float t)
        {
            float motion=Sin(t*6.5f);
            leftHip.localRotation=Quaternion.Euler(-22+18*motion,0,0);
            rightHip.localRotation=Quaternion.Euler(-22-18*motion,0,0);
            gesture.localRotation=Quaternion.Euler(-44,3,-4);
            support.localRotation=Quaternion.Euler(-42,4,1);
        }

        public void SeatAtCafe()
        {
            // Street guests share the town facial rig, but seated legs and
            // shoes turn around their actual knee positions.
            leftHip.gameObject.SetActive(false);rightHip.gameObject.SetActive(false);
            actor.Find("Hem and boots").gameObject.SetActive(false);
            var trousers=new BayMesh();
            foreach(int s in both)
            {
                var hip=V(.106f*s,.59f,0);
                var knee=V(.148f*s,.527f,.382f);
                var foot=V(.179f*s,.081f,.292f+s*.071f);
                trousers.Pole(hip,knee,.113f,.089f,navy,14);
                trousers.Oval(knee,V(.089f,.088f,.094f),navy,12,7);
                trousers.Pole(knee,foot,.077f,.066f,navy,14);
                trousers.Oval(foot+V(0,-.021f,.068f),V(.071f,.062f,.154f),ink,13,7);
                trousers.Pole(foot+V(0,.102f,0),foot+V(0,.123f,0),.077f,.073f,gold,10);
            }
            trousers.Finish("Linen slacks",actor,finish);
        }
        public void Coffee(float t)
        {
            float sip=SmoothStep(0,1,Max(0,Cos(t+role)));
            body.localPosition+=V(0,-.321f,-.032f);
            gesture.localRotation=Quaternion.Euler(-46-sip*16,0,3);
            support.localRotation=Quaternion.Euler(-42,0,-6);
            head.localRotation*=Quaternion.Euler(7+12*sip,Sin(t*.65f)*14,0);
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
                beachCrew[i]=Neighbor(i>=8?i-5:i==1?3:i,cash?"Concierge":bike?"Cyclist":surf?"Surfer":"Patron",position,facing);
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
                        var p=V(0,.361f,.28f+.6f*s);
                        Tube(p,gear,.021f,c);Tube(p,s>0?stem:saddle,.024f,dark);
                        for(int j=0;j<24;j++)
                        {
                            Vector3 Rim(int k)=>p+V(0,.354f*Sin(k*PI/12),.354f*Cos(k*PI/12));
                            Tube(Rim(j),Rim(j+1),.021f,dark);
                            if(j%2==0)Tube(p,Rim(j),.004f,C(0xbcddde));
                        }
                    }
                    Tube(saddle,gear,.023f,c);Tube(saddle,stem,.026f,c);Tube(gear,stem,.029f,c);
                    Tube(stem,stem+Vector3.up*.108f,.022f,dark);
                    Tube(stem+V(-.247f,.101f,0),stem+V(.247f,.101f,0),.024f,dark);
                    m.Finish("Shore cycle",beachCrew[i].actor,bay.paint);
                }
                else if(!cash)beachCrew[i].SeatAtCafe();
            }
            var person=beachCrew[i];
            person.actor.gameObject.SetActive(true);person.actor.SetPositionAndRotation(position,Yaw(facing));
            person.Perform(dt,cash && At(position,4),surf?1:0);
            if(bike)person.Pedal(time+i);else if(!surf && !cash)person.Coffee(time+i);
        }
    }
}
