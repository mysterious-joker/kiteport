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
    readonly BayCars[] garage=new BayCars[2];
    Transform sloop;
    BayCars car=>garage[model];
    bool cockpit;
    float externalFov,externalNear,lean,squat,bounce,travelSpeed,steerAngle,revs,impactDelay;
    int model;
    bool Afloat=>ride!=null && model==2;
    float heading,steering,mph,wheelRoll,diveAxis;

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

    bool RoadFloor(Vector3 at,out RaycastHit hit)=>Physics.Raycast(at+V(0,1.35f,0),Vector3.down,out hit,3.6f,1<<3) &&
        hit.normal.y>.83f && hit.point.y>.08f;

    bool Blocked(Vector3 p,Quaternion q,int kind)
    {
        if(kind==2)
            return Physics.CheckBox(p+V(0,.78f,0),V(1.02f,.52f,2.5f),q,WorldMask,QueryTriggerInteraction.Ignore);
        float height=kind==1?.53f:.718f;
        float length=kind==1?2.33f:2.81f;
        return Physics.CheckBox(p+q*V(0,.159f+height,0),V(1.018f,height,length),q,
                                ObstacleMask,QueryTriggerInteraction.Ignore);
    }

    int ParkedNearby()
    {
        if(ride!=null || swimming || Inside || building || flying)return -1;
        int found=-1;
        float distance=1.54f;
        for(int i=0;i<2;i++)
        {
            var auto=garage[i];
            if(auto==null || !auto.parked.enabled || !auto.root.gameObject.activeInHierarchy)continue;
            var p=auto.root.InverseTransformPoint(Here);
            if(Abs(p.y)>1.25f)continue;
            float d=Max(Abs(p.x)-auto.halfWidth,Abs(p.z)-auto.halfLength);
            if(d<distance){distance=d;found=i;}
        }
        return found;
    }
    string ParkedPrompt()
    {
        int i=ParkedNearby();
        return i<0?null:"E    Enter "+garage[i].name;
    }

    void Mount(int kind)
    {
        bool boat=kind==2;
        Vector3 pos=Here;
        float face=yaw;
        bool swap=ride!=null;
        if(swap)
        {
            if(Afloat || boat || kind==model)return;
            if(Abs(mph)>.65f){Notice("Brake to a stop before switching cars");return;}
            face=heading;
        }
        bool board=!boat && ParkedNearby()==kind;
        if(board)
        {
            pos=garage[kind].root.position;
            face=garage[kind].root.eulerAngles.y;
        }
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
        var previous=boat?null:garage[kind];
        if(previous!=null)previous.parked.enabled=false;
        if(Blocked(pos,Yaw(face),kind))
        {
            if(previous!=null)previous.parked.enabled=true;
            Notice("Move into a wider space");return;
        }
        if(swap)
        {
            if(cockpit)ToggleCockpit();
            ride.gameObject.SetActive(false);
        }
        if(building)SetBuild(false);
        model=kind;
        if(boat)
        {
            if(!sloop)sloop=Launch();
            ride=sloop;
        }
        else
        {
            garage[kind]??=new BayCars(bay,kind==1);
            ride=car.root;
            car.SetParked(false);
            StartMotor();
        }
        ride.gameObject.SetActive(true);
        body.enabled=false;avatar.gameObject.SetActive(boat);
        yaw=heading=face; pitch=boat?14:10;ResetView();
        velocity=Vector3.zero;mph=steering=wheelRoll=0;
        lean=squat=bounce=travelSpeed=steerAngle=revs=impactDelay=0;
        swimming=wading=false; swimAmount=0;
        ride.SetPositionAndRotation(pos,Yaw(heading));
        body.transform.SetPositionAndRotation(pos+V(0,boat?.6f:0,0),Yaw(heading));
        Notice(boat?"Tangerine   /   W to catch the wind":car.name+"    /    K   Cockpit");
    }

    bool ExitSpot(out Vector3 exit)
    {
        // Prefer the driver's door. If it's against a wall, try the other side
        // and then the bumpers. Keep the whole capsule on dry ground.
        for(int i=0;i<6;i++)
        {
            var offset=i<4?V(i%2==0?-1.62f:1.62f,0,i<2?.17f:-1.05f):
                       V(0,0,(car.halfLength+.68f)*(i==4?-1:1));
            var at=ride.position+Yaw(heading)*offset;
            if(!RoadFloor(at,out var floor) || Abs(floor.point.y-Here.y)>.94f)continue;
            var p=floor.point;
            if(Physics.CheckCapsule(p+V(0,.37f,0),p+V(0,1.21f,0),.32f,ObstacleMask,
                                    QueryTriggerInteraction.Ignore))continue;
            if(Physics.Linecast(Here+Vector3.up,p+Vector3.up,ObstacleMask,QueryTriggerInteraction.Ignore))continue;
            exit=p;return true;
        }
        exit=ride.position;return false;
    }

    // Map travel must always be able to release the driver. If every door
    // is boxed in, return the car to the garage rather than strand the player.
    void Dismount(bool fromKey=false)
    {
        if(ride==null)return;
        if(fromKey && !Afloat && Abs(mph)>.65f){Notice("Hold Space to stop, then E to park");return;}
        bool sea=Afloat;
        Vector3 exit=ride.position;
        bool canPark=!sea && ExitSpot(out exit);
        if(fromKey && !sea && !canPark){Notice("Leave space beside a door to get out");return;}
        if(cockpit)ToggleCockpit();
        if(canPark)car.SetParked(true);
        else ride.gameObject.SetActive(false);
        ride=null;
        StopMotor();
        avatar.gameObject.SetActive(true);
        float viewYaw=yaw,viewPitch=pitch;
        Physics.SyncTransforms();
        Place(sea?exit-Vector3.up*.72f:exit,heading);
        yaw=viewYaw; pitch=viewPitch;
        if(sea){swimming=true;Splash();}
    }

    void ToggleCockpit()
    {
        if(ride==null || Afloat)return;
        cockpit=!cockpit;
        if(cockpit)
        {
            externalFov=eye.fieldOfView;
            externalNear=eye.nearClipPlane;
            eye.fieldOfView=75;
            eye.nearClipPlane=.033f;
        }
        else
        {
            eye.fieldOfView=externalFov;
            eye.nearClipPlane=externalNear;
        }
        car.Cockpit(cockpit);
        car.Pose(mph,steering,wheelRoll,steerAngle,revs,lean,squat,bounce,false,time);
        cameraReady=false;
    }

    bool CockpitView()
    {
        if(!cockpit || ride==null || Afloat)return false;
        // Keep the driver's eyes fixed relative to their seat on slopes.
        // A manual look remains independent of steering until the player resets.
        var seat=car.chassis;
        float relative=freeLook || recentering?DeltaAngle(heading,yaw):0;
        var look=seat.rotation*Quaternion.Euler(Clamp(pitch-6,-47,53),relative,0);
        eye.transform.SetPositionAndRotation(seat.TransformPoint(car.driver),look);
        cameraReady=true;
        return true;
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
        if(k.eKey.wasPressedThisFrame||k.cKey.wasPressedThisFrame||k.vKey.wasPressedThisFrame)Dismount(true);
        else if(!Afloat && k.kKey.wasPressedThisFrame)ToggleCockpit();
        else if(!Afloat && (k.digit1Key.wasPressedThisFrame||k.digit2Key.wasPressedThisFrame))
            Mount(k.digit1Key.wasPressedThisFrame?0:1);
        return true;
    }

    // Kinematic bicycle model in metres and seconds. Keep each contact probe
    // under half a metre even on a slow frame at full throttle.
    void Drive(float throttle,float turn,bool brake,float dt)
    {
        bool sea=Afloat;
        float previousSpeed=mph;
        float vmax=sea?16:model==0?42:59;
        float acceleration=sea?4:model==0?8.65f:15;
        float goal=brake?0:throttle<0?throttle*(sea?4:9):throttle*vmax;
        bool stopping=brake || goal*mph<0;
        float resistance=sea?2:1.25f+mph*mph*.00093f;
        float rate=stopping?(sea?8:model==0?16:22):throttle==0?resistance:acceleration;
        mph=MoveTowards(mph,goal,rate*dt);
        steering=MoveTowards(steering,turn,dt*(sea?4:model==0?3.65f:5.1f));
        float speed=Abs(mph);
        // Ample lock for parking and a progressively shallower steering angle
        // at speed to keep the driver in the lane on short keyboard taps.
        float curve=sea?5.3f/(1+speed*.062f):Min((model==0?10.1f:12.5f)/(1+speed*.081f),
            (model==0?17.4f:21.5f)*Rad2Deg/Max(1,speed*speed));
        steerAngle=sea?0:Rad2Deg*Atan(steering*curve*Deg2Rad*car.axle*2);
        var pos=ride.position;
        var normal=ride.up;
        int n=CeilToInt(speed*dt/.42f)+1;
        bool impact=false;
        for(int i=0;i<n;i++)
        {
            float move=mph*dt/n;
            float delta=move*steering*curve;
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
                rot=Quaternion.FromToRotation(Vector3.up,normal)*rot;
            }
            else valid=false;
            if(!valid || Blocked(next,rot,model))
            {
                mph=0;impact=true;break;
            }
            pos=next;heading+=delta;
            if(!sea)wheelRoll=Repeat(wheelRoll+move/car.tyreRadius*Rad2Deg,360);
        }
        if(sea)pos.y=.065f*Sin(time*2.4f);
        else normal=Vector3.Slerp(ride.up,normal,1-Exp(-17*dt));
        var q=sea?Yaw(heading)*Quaternion.Euler(Sin(time*2),0,2.6f*Sin(time*1.4f)-steering*5):
            Quaternion.FromToRotation(Vector3.up,normal)*Yaw(heading);
        float rise=pos.y-ride.position.y;
        ride.SetPositionAndRotation(pos,q);
        body.transform.SetPositionAndRotation(sea?pos+q*V(-.44f,.56f,-.72f):pos,Yaw(heading));
        if(sea)return;
        float load=Clamp((mph-previousSpeed)/Max(.001f,dt),-22,22);
        float rateTilt=1-Exp(-(model==0?6.6f:9.5f)*dt);
        lean=Lerp(lean,steering*(model==0?3.2f:1.68f)*Clamp01(speed*.086f),rateTilt);
        squat=Lerp(squat,-load*(model==0?.153f:.078f),rateTilt);
        travelSpeed+=(-178*bounce-20*travelSpeed)*dt;
        bounce=Clamp(bounce+travelSpeed*dt-Clamp(MoveTowards(rise-ride.forward.y*mph*dt,0,.004f),-.022f,.022f),-.044f,.038f);
        MotorSound(throttle,stopping,impact,previousSpeed,dt);
        car.Pose(mph,steering,wheelRoll,steerAngle,revs,lean,squat,bounce,stopping||impact,time);
    }
}
