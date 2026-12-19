using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    const int ObstacleMask=1|(1<<6);
    const int WorldMask=ObstacleMask|(1<<3);
    const float Boundary=2000;
    Transform ride;
    readonly Transform[] fleet=new Transform[3],tires=new Transform[4];
    int model;
    bool Afloat=>ride!=null && model==2;
    float heading,steering,mph,wheelRoll,diveAxis;
    AudioSource motor;

    Transform Launch()
    {
        var m=new BayMesh();
        var canvas=C(0xfff3cd);
        m.Oval(V(0,.05f,0),V(1.12f,.6f,2.84f),C(0x165c74),16,6);
        m.Oval(V(0,.31f,0),V(1.13f,.21f,2.86f),C(0xee622f),16,5);
        m.Oval(V(0,.49f,0),V(1.07f,.11f,2.63f),C(0xd49d68),16,5);
        m.Pole(V(0,.47f,.52f),V(0,5.68f,.52f),.075f,.052f,C(0x512d27));
        m.Pole(V(0,1.5f,.52f),V(1.53f,1.52f,-1.73f),.056f,.048f,C(0x713921));
        for(int j=0;j<12;j++)
        {
            Vector3 Sail(float h,float s)=>V((1-h)*(1.52f*s+.31f*Sin(PI*s)),1.52f+4*h,.52f-2.25f*s*(1-h));
            for(int i=0;i<5;i++)
            {
                float a=j/12f,b=(j+1)/12f,c=i/5f,d=(i+1)/5f;
                m.Face(Sail(a,c),Sail(b,c),Sail(b,d),Sail(a,d),j%6<2?C(0xfa6328):canvas);
            }
        }
        m.Face(V(0,5,.56f),V(.14f,1,.64f),V(0,.9f,2.46f),V(-.13f,2.6f,1.75f),canvas);
        return m.Finish("Tangerine sloop",bay.root,bay.paint);
    }

    void StartMotor()
    {
        if(motor==null)
        {
            var samples=new float[24000];
            for(int i=0;i<samples.Length;i++)
            {
                float x=2*PI*i/samples.Length;
                float phase=54*x+.12f*Sin(13*x);
                samples[i]=(.32f*Sin(phase)+.26f*Sin(2*phase)+.12f*Sin(4*phase)+
                        .058f*Sin(7*phase)+.043f*Sin(8*phase))*(.78f+.18f*Sin(27*x));
            }
            motor=gameObject.AddComponent<AudioSource>();
            motor.clip=AudioClip.Create("Intake",samples.Length,1,24000,false);
            motor.clip.SetData(samples,0);motor.loop=true;
        }
        motor.volume=0; motor.Play();
    }
    bool RoadFloor(Vector3 at,out RaycastHit hit)=>Physics.Raycast(at+V(0,1.35f,0),Vector3.down,out hit,3.6f,1<<3) &&
        hit.normal.y>.83f && hit.point.y>.08f;
    bool Blocked(Vector3 p,Quaternion q,bool boat)=>Physics.CheckBox(p+V(0,.78f,0),
        V(1.02f,.52f,boat?2.5f:2.19f),q,boat?WorldMask:ObstacleMask,QueryTriggerInteraction.Ignore);
    void Mount(int kind)
    {
        bool boat=kind==2;
        Vector3 pos=Here;
        if(boat)
        {
            if(!swimming || Here.y< -2){Notice("Swim at the surface to raise the sail");return;}
            pos.y=0;
        }
        else
        {
            if(swimming || !RoadFloor(pos,out var hit)){Notice("Find a level stretch of road");return;}
            pos=hit.point;
        }
        if(Blocked(pos,Yaw(yaw),boat)){Notice("Move into a wider space");return;}
        if(building)SetBuild(false);
        model=kind;
        if(fleet[kind]==null)fleet[kind]=boat?Launch():bay.SportsCar(kind,C(kind==0?0x1ed6d0:0xfa3d16));
        ride=fleet[kind];ride.gameObject.SetActive(true);
        body.enabled=false;avatar.gameObject.SetActive(boat);
        heading=yaw; pitch=boat?14:10; ResetView();
        velocity=Vector3.zero;mph=steering=wheelRoll=0;
        swimming=wading=false; swimAmount=0;
        if(!boat)
        {
            for(int i=0;i<4;i++)tires[i]=ride.Find("Wheel"+i);
            StartMotor();
        }
        ride.SetPositionAndRotation(pos,Yaw(heading));
        body.transform.SetPositionAndRotation(pos+V(0,boat?.6f:0,0),Yaw(heading));
        Notice(boat?"Tangerine   /   W to catch the wind":kind==0?"Tern GT    /    2 for Manta V12":"Manta V12    /    1 for Tern GT");
    }
    void Dismount()
    {
        if(ride==null)return;
        var p=ride.position;
        bool sea=Afloat;
        ride.gameObject.SetActive(false); ride=null;
        if(motor!=null)motor.Stop();
        avatar.gameObject.SetActive(true);
        float viewYaw=yaw,viewPitch=pitch;
        Place(sea?p-Vector3.up*.72f:p,heading);
        yaw=viewYaw; pitch=viewPitch;
        if(sea){swimming=true;Splash();}
    }
    bool TransportKeys(Keyboard k)
    {
        if(Inside||building)return false;
        if(ride==null)
        {
            if(k.cKey.wasPressedThisFrame||k.digit1Key.wasPressedThisFrame)Mount(0);
            else if(k.digit2Key.wasPressedThisFrame)Mount(1);
            else if(k.vKey.wasPressedThisFrame)Mount(2);
            return ride!=null;
        }
        if(k.eKey.wasPressedThisFrame||k.cKey.wasPressedThisFrame||k.vKey.wasPressedThisFrame)Dismount();
        else if(!Afloat && (k.digit1Key.wasPressedThisFrame||k.digit2Key.wasPressedThisFrame))
        {
            Dismount();Mount(k.digit1Key.wasPressedThisFrame?0:1);
        }
        return true;
    }

    // Kinematic bicycle model in metres and seconds. Keep each contact probe
    // under half a metre even on a slow frame at full throttle.
    void Drive(float throttle,float turn,bool brake,float dt)
    {
        bool sea=Afloat;
        float vmax=sea?16:model==0?42:59;
        float acceleration=sea?4:model==0?10:15;
        float goal=brake?0:throttle<0?throttle*(sea?4:9):throttle*vmax;
        float rate=brake||goal*mph<0?(sea?8:25):throttle==0?(sea?2:3):acceleration;
        mph=MoveTowards(mph,goal,rate*dt);
        steering=MoveTowards(steering,turn,dt*4);
        var pos=ride.position;
        var normal=ride.up;
        int n=CeilToInt(Abs(mph)*dt/.42f)+1;
        for(int i=0;i<n;i++)
        {
            float move=mph*dt/n;
            float delta=move*steering*(sea?5.3f:10.8f)/(1+Abs(mph)*(sea?.062f:.15f));
            var rot=Yaw(heading+delta);
            var next=pos+rot*V(0,0,move);
            bool valid=Abs(next.x)<Boundary && Abs(next.z)<Boundary;
            if(sea)
            {
                next.y=0;
                valid&=!Physics.CheckBox(next,V(.81f,.28f,2.24f),rot,WorldMask);
            }
            else if(RoadFloor(next,out var hit))
            {
                next.y=hit.point.y; normal=hit.normal;
                valid&=Abs(next.y-pos.y)<.68f;
            }
            else valid=false;
            if(!valid||Blocked(next,rot,sea)){mph=0;break;}
            pos=next;heading+=delta;
            wheelRoll=Repeat(wheelRoll+move/.345f*Rad2Deg,360);
        }
        if(sea)pos.y=.065f*Sin(time*2.4f);
        var q=sea?Yaw(heading)*Quaternion.Euler(Sin(time*2),0,2.6f*Sin(time*1.4f)-steering*5):
            Quaternion.FromToRotation(Vector3.up,normal)*Yaw(heading);
        ride.SetPositionAndRotation(pos,q);
        body.transform.SetPositionAndRotation(sea?pos+q*V(-.44f,.56f,-.72f):pos,Yaw(heading));
        if(!sea)
        {
            for(int i=0;i<4;i++)tires[i].localRotation=Quaternion.Euler(wheelRoll,i<2?steering*24:0,0);
            motor.pitch=Lerp(motor.pitch,.76f+Min(1,Abs(mph)/6)*(.65f+Repeat(Abs(mph),12)*.092f),dt*9);
            motor.volume=muted?0:.054f+.066f*Abs(throttle);
        }
    }
}
