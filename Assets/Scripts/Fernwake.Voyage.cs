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
    // Preserve slot 2 for the sloop in map scripts and saved key bindings.
    readonly BayCars[] garage=new BayCars[CoastCar.Fleet.Length];
    Transform sloop;
    BayCars car=>loaner??garage[model];
    bool cockpit;
    float externalFov,externalNear,lean,squat,bounce,travelSpeed,steerAngle,revs,impactDelay;
    int model;
    bool Afloat=>ride!=null && model==2;
    bool Offroad=>ride!=null && (model==3 || model==44);
    float driftAngle,contactRumble,rejectedGrade;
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

    static bool GroundAt(Vector3 at,out RaycastHit hit)=>
        Physics.Raycast(at+V(0,1.18f,0),Vector3.down,out hit,4.8f,1<<3,QueryTriggerInteraction.Ignore);

    static bool RoadFloor(Vector3 at,out RaycastHit hit,int kind=0)=>GroundAt(at,out hit) &&
        hit.normal.y>((kind==3 || kind==44)?.53f:.68f) && hit.point.y>-.035f;

    static bool HasFooting(Vector3 p,Quaternion facing,int kind)
    {
        // The centre line alone is inadequate when summoning at a roof edge,
        // bridge abutment or the lip of a ravine.
        int contacts=0;
        float axle=CoastCar.Fleet[kind].axle;
        for(int i=0;i<4;i++)
        {
            var hub=p+facing*V(i%2==0?-.89f:.89f,0,i<2?axle:-axle);
            if(GroundAt(hub,out var hit) && Abs(hit.point.y-hub.y)<(kind==3?.87f:.62f))contacts++;
        }
        return contacts>=3;
    }

    bool Blocked(Vector3 p,Quaternion q,int kind)
    {
        if(kind==2)
            return Physics.CheckBox(p+V(0,.78f,0),V(1.02f,.52f,2.5f),q,WorldMask,QueryTriggerInteraction.Ignore);
        // Trim the corners of the swept volume and clear kerbs. A full-height
        // box would snag balconies above the bonnet and poles at the corners.
        float clearance=kind==3?.39f:.217f;
        var tune=CoastCar.Fleet[kind];
        float width=tune.Race?1.063f:kind==3?1.076f:1.005f;
        float length=tune.length-.006f;
        float belt=tune.Race?.76f:kind==3?1.278f:1.012f;
        bool Box(float x,float z,float bottom,float top)=>Physics.CheckBox(
            p+q*V(0,(bottom+top)*.5f,0),V(x,(top-bottom)*.5f,z),q,ObstacleMask,QueryTriggerInteraction.Ignore);
        return Box(width,length-.264f,clearance,belt) || Box(width-.22f,length,clearance,belt)
            || Box(width-.102f,tune.Race?1.36f:kind==3?2.04f:1.89f,belt,kind==3?2.209f:tune.canopy+.04f);
    }

    int ParkedNearby()
    {
        if(ride!=null || swimming || Inside || building || flying)return -1;
        int found=-1;
        float distance=1.54f;
        for(int i=0;i<garage.Length;i++)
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
        return i<0?null:Words.Pair("E    Enter "+garage[i].name,"E    驾驶"+CoastCar.Fleet[i].zh);
    }

    void Mount(int kind)
    {
        if(InTestDrive){Notice(Words.Pair("E   Return the demonstration car","E   归还试驾车"));return;}
        bool boat=kind==2;
        if(!boat && !OwnCar(kind))
        {
            if(ride!=null && !Afloat)
            {
                Notice(Words.Pair("Empty slot    /    Stop and press U to recover this car","空车位    /    停稳后按 U 让当前车辆脱困"));
                return;
            }
            Notice(Words.Pair("Empty slot    /    Assign a car at home or at Starling Key","空车位    /    在家中车库或椋鸟岛车行分配座驾"));return;
        }
        Vector3 pos=Here;
        Vector3 surface=Vector3.up;
        float face=yaw;
        bool swap=ride!=null;
        if(swap)
        {
            if(Afloat || boat || kind==model || driftingCraft)return;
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
            if(swimming || !RoadFloor(pos,out var hit,kind)){Notice("Find open, dry ground");return;}
            pos=hit.point;
            surface=hit.normal;
        }
        var previous=boat?null:garage[kind];
        bool wasParked=previous!=null && previous.parked.enabled;
        if(wasParked)previous.parked.enabled=false;
        var facing=Quaternion.FromToRotation(Vector3.up,surface)*Yaw(face);
        if(Blocked(pos,facing,kind) || !boat && !board && !HasFooting(pos,facing,kind))
        {
            if(wasParked)previous.parked.enabled=true;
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
            bool paint=Trades.paint.Contains(kind);
            if(garage[kind]!=null && garage[kind].edition!=paint){garage[kind].Release();garage[kind]=null;}
            garage[kind]??=new BayCars(bay,kind,paint);
            ride=car.root;
            car.SetParked(false);
            StartMotor();
        }
        ride.gameObject.SetActive(true);
        body.enabled=false;avatar.gameObject.SetActive(boat);
        StartDriveAt(pos,face,facing);
        Notice(boat?"Tangerine   /   W to catch the wind":Words.Pair(car.name+"    /    K   Cockpit",CoastCar.Fleet[model].zh+"    /    K   驾驶舱"));
    }

    void StartDriveAt(Vector3 pos,float face,Quaternion facing)
    {
        driftingCraft=false;liftCharge=7;groundCooldown=0;
        bool boat=Afloat;
        yaw=heading=face; pitch=boat?14:10;ResetView();
        velocity=Vector3.zero;mph=steering=wheelRoll=0;
        lean=squat=bounce=travelSpeed=steerAngle=revs=impactDelay=0;
        driftAngle=contactRumble=rejectedGrade=0;
        swimming=wading=false; swimAmount=0;
        ride.SetPositionAndRotation(pos,facing);
        if(!boat)
        {
            FitAxles(pos,0,true);
            car.Pose(0,0,0,0,0,0,0,0,false,time);
        }
        body.transform.SetPositionAndRotation(pos+V(0,boat?.6f:0,0),Yaw(heading));
        if(!boat)
        {
            axleMark=pos-ride.forward*car.axle;
            RememberRoad(true);
        }
    }

    bool ExitSpot(Vector3 position,float angle,out Vector3 exit)
    {
        // Prefer the driver's door. If it's against a wall, try the other side
        // and then the bumpers. Keep the whole capsule on dry ground.
        for(int i=0;i<6;i++)
        {
            var offset=i<4?V(i%2==0?-1.62f:1.62f,0,i<2?.17f:-1.05f):
                       V(0,0,(car.halfLength+.68f)*(i==4?-1:1));
            var at=position+Yaw(angle)*offset;
            if(!RoadFloor(at,out var floor,model) || Abs(floor.point.y-position.y)>(Offroad?1.73f:1.16f))continue;
            var p=floor.point;
            if(Physics.CheckCapsule(p+V(0,.37f,0),p+V(0,1.21f,0),.32f,ObstacleMask,
                                    QueryTriggerInteraction.Ignore))continue;
            if(Physics.Linecast(position+Vector3.up,p+Vector3.up,ObstacleMask,QueryTriggerInteraction.Ignore))continue;
            exit=p;return true;
        }
        exit=position;return false;
    }

    // Map travel must always be able to release the driver. If every door
    // is boxed in, return the car to the garage rather than strand the player.
    void Dismount(bool fromKey=false)
    {
        if(ride==null)return;
        if(InTestDrive){ReturnDemo();return;}
        if(driftingCraft && model==43)
        {
            driftingCraft=false;LeaveWaterCar(ride.position);return;
        }
        if(driftingCraft && fromKey){RecoverCar();return;}
        if(fromKey && !Afloat && Abs(mph)>.65f){Notice("Hold Space to stop, then E to park");return;}
        bool sea=Afloat;
        Vector3 exit=ride.position;
        bool canPark=!sea && ExitSpot(ride.position,heading,out exit);
        if(fromKey && !sea && !canPark){Notice("No safe exit    /    U   Recover car    /    M   Map");return;}
        if(cockpit)ToggleCockpit();
        if(canPark)
        {
            var door=ride.InverseTransformPoint(exit);
            int side=door.x<0?-1:1;
            bool open=fromKey && car.Sport && Abs(door.x)>1 &&
                !Physics.CheckBox(ride.TransformPoint(V(side*1.08f,1.49f,.19f)),
                    V(.359f,.947f,1.14f),ride.rotation,ObstacleMask,QueryTriggerInteraction.Ignore);
            car.SetParked(true);
            if(open)StartCoroutine(car.RaiseDoor(side));
        }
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
            if(k.cKey.wasPressedThisFrame||k.digit1Key.wasPressedThisFrame)Mount(progress.carOne);
            else if(k.digit2Key.wasPressedThisFrame)Mount(progress.carTwo);
            else if(k.digit3Key.wasPressedThisFrame)Mount(progress.carThree);
            else if(k.vKey.wasPressedThisFrame)Mount(2);
            return ride!=null;
        }
        if(!Afloat && k.uKey.wasPressedThisFrame && !InTestDrive)RecoverCar();
        else if(k.eKey.wasPressedThisFrame||k.cKey.wasPressedThisFrame||k.vKey.wasPressedThisFrame)Dismount(true);
        else if(!Afloat && k.kKey.wasPressedThisFrame)ToggleCockpit();
        else if(!Afloat && (k.digit1Key.wasPressedThisFrame||k.digit2Key.wasPressedThisFrame||k.digit3Key.wasPressedThisFrame))
            Mount(k.digit1Key.wasPressedThisFrame?progress.carOne:k.digit2Key.wasPressedThisFrame?progress.carTwo:progress.carThree);
        return true;
    }

    // The steering and collision sweep use the centre contact. Average all
    // four tyre heights for the sprung mass, so individual terrain triangles
    // and bridge seams don't jerk the view through large angles.
    void FitAxles(Vector3 pos,float dt,bool snap=false)
    {
        var yawOnly=Yaw(heading);
        float track=car.track;
        float y=pos.y;
        float Height(int side,int axle)
        {
            var offset=V(side*track,0,axle*car.axle);
            var at=pos+ride.rotation*offset;
            if(!GroundAt(at,out var hit) || Abs(hit.point.y-at.y)>1.06f)return at.y-y;
            return hit.point.y-y;
        }
        float fl=Height(-1,1),fr=Height(1,1),rl=Height(-1,-1),rr=Height(1,-1);
        float roll=(fr+rr-fl-rl)/(4*track);
        float pitchSin=(fl+fr-rl-rr)/(4*car.axle);
        var normal=yawOnly*V(-roll,Sqrt(Max(.22f,1-roll*roll-pitchSin*pitchSin)),-pitchSin).normalized;
        if(!snap)normal=Vector3.Slerp(ride.up,normal,1-Exp(-(Offroad?15:21)*dt));
        var rotation=Quaternion.FromToRotation(Vector3.up,normal)*yawOnly;
        float lift=Clamp((fl+fr+rl+rr)*.25f,-.025f,Offroad?.22f:.125f);
        ride.SetPositionAndRotation(pos,rotation);
        float shock=0;
        void Contact(int i,int side,int axle,float ground)
        {
            float deflection=ground-(rotation*V(side*track,0,axle*car.axle)).y;
            car.Contact(i,deflection);
            shock=Max(shock,Abs(deflection-lift));
        }
        Contact(0,-1,1,fl);Contact(1,1,1,fr);Contact(2,-1,-1,rl);Contact(3,1,-1,rr);
        contactRumble=Lerp(contactRumble,Clamp01(shock*6),snap?1:1-Exp(-12*dt));
        car.lift=lift;
    }

    void WashOut(Vector3 p)
    {
        if(InTestDrive){ReturnDemo();return;}
        if(model==43)
        {
            driftingCraft=true;mph=Clamp(mph,-9,12);
            ride.SetPositionAndRotation(V(p.x,-.75f,p.z),Yaw(heading));
            body.transform.SetPositionAndRotation(ride.position,Yaw(heading));Splash();return;
        }
        LeaveWaterCar(V(p.x,-.79f,p.z));
    }
    void LeaveWaterCar(Vector3 p)
    {
        // Enter directly at the waterline. An exit-space test here could
        // strand a driver in shallow surf with every door underwater.
        if(cockpit)ToggleCockpit();
        ride.gameObject.SetActive(false);
        ride=null;
        StopMotor();
        avatar.gameObject.SetActive(true);
        float facing=yaw;
        Place(p,heading);
        yaw=facing;pitch=8;
        swimming=true;swimAmount=1;
        velocity=Yaw(heading)*Vector3.forward*Clamp(mph*.2f,-2.4f,3.7f);
        mph=vertical=driftAngle=0;
        Burst();Splash();
        Notice("Car recovered    /    Call it again on dry land");
    }

    // Kinematic bicycle, in metres and seconds. Slip rotates the velocity
    // away from the nose under trail braking and decays as grip returns.
    void Drive(float throttle,float turn,bool brake,float dt)
    {
        if(!ride || dt<=0)return;
        if(ClockField)dt*=.4f;
        if(PilotCraft(throttle,turn,brake,dt))return;
        var tune=CoastCar.Fleet[model];
        bool sea=Afloat,sport=!sea&&tune.Race,trail=Offroad;
        if(throttle*rejectedGrade<=0 || brake || Abs(turn)>.01f)rejectedGrade=0;
        else throttle=0;
        float previousSpeed=mph;
        float vmax=sea?16:tune.top;
        float acceleration=sea?4:tune.run;
        float goal=brake?0:throttle<0?throttle*(sea?4:trail?12:9):throttle*vmax;
        bool stopping=brake || goal*mph<0;
        float resistance=sea?2:tune.Electric?4.34f:1.25f+mph*mph*.00093f;
        float rate=stopping?(sea?8:tune.brake):throttle==0?resistance:acceleration;
        float incline=ride.forward.y*Sign(goal);
        if(!sea && !stopping && goal!=0 && incline>.39f)
        {
            float climbing=InverseLerp(.39f,.88f,incline);
            rate*=1-climbing*(trail?.19f:model==13?.38f:.65f);
            goal*=1-climbing*(trail?.29f:model==13?.48f:.72f);
        }
        mph=MoveTowards(mph,goal,rate*dt);
        float speed=Abs(mph);
        bool reversing=turn*steering<0;
        bool onIce=model==45 && Here.z>955 && Here.x>0;
        bool onSand=model==44 && Here.x>328 && Here.z>225 && Here.z<887;
        float rack=sea?4:turn==0?10.8f:reversing?13:model>=4?tune.turn*.45f:sport?9.8f:trail?8.5f:7.7f;
        steering=MoveTowards(steering,turn,dt*rack);
        float slide=sea?0:steering*InverseLerp(6,21,speed)*(brake?(sport?22:trail?12:15):sport?3.8f:2.1f);
        driftAngle=Lerp(driftAngle,onIce?0:onSand?.25f*slide:slide,1-Exp(-(brake?7:4.85f)*dt));
        float wheelbase=sea?1:car.axle*2;
        float lockDeg=trail?39:sport?36:37;
        float cornering=sea?5.3f:tune.turn*(onIce?1.4f:1);
        float parking=Tan(lockDeg*Deg2Rad)*Rad2Deg/wheelbase;
        float curve=sea?5.3f/(1+speed*.062f):
            Min(parking/(1+.027f*speed+.0017f*speed*speed),cornering*Rad2Deg/Max(1,speed*speed));
        if(brake && !sea)curve*=1.19f;
        steerAngle=sea?0:Rad2Deg*Atan(steering*curve*Deg2Rad*wheelbase);
        var pos=ride.position;
        int n=Max(1,CeilToInt(speed*dt/.32f));
        bool impact=false;
        for(int i=0;i<n && speed>0;i++)
        {
            float move=mph*dt/n;
            float delta=move*steering*curve;
            var rot=Yaw(heading+delta);
            var next=pos+Yaw(heading+delta*.5f-driftAngle)*V(0,0,move);
            bool valid=Abs(next.x)<Boundary && Abs(next.z)<Boundary;
            if(eventType!=0 && !CityCourse(next)){EndRace(false);return;}
            if(sea)
            {
                next.y=0;
                valid&=!Physics.CheckBox(next,V(.81f,.28f,2.24f),rot,WorldMask);
            }
            else if(GroundAt(next,out var hit))
            {
                next.y=hit.point.y;
                float rise=next.y-pos.y;
                bool shallows=next.y<0 && !BayIsland.DryVault(next) && rise<=0 && pos.y<.66f;
                bool steady=Abs(rise)<(trail?.58f:.392f)+Abs(move)*(trail?1.72f:1.12f);
                bool supported=shallows || steady && SupportsCar(hit,onSand?3:model);
                if(!supported && rise>=0 && throttle*move>0)rejectedGrade=Sign(move);
                valid&=supported;
                rot=Quaternion.FromToRotation(Vector3.up,hit.normal)*rot;
            }
            else if(pos.y<.55f && !BayIsland.DryVault(next) && Physics.Raycast(next+Vector3.up,Vector3.down,out var below,
                     72,1<<3,QueryTriggerInteraction.Ignore) && below.point.y< -1.1f)
            {
                // A shallow ledge can end over deep water (harbour steps).
                // Check rails at the actual lip instead of at the seabed.
                if(valid && !Blocked(next,rot,model)){WashOut(next);return;}
                valid=false;
            }
            else valid=false;
            if(!valid || Blocked(next,rot,model))
            {
                // Unwind against the actual blocked direction rather than
                // trying the same wedged steering angle on every frame.
                // Rebound only from geometry. Reversing a little on a rejected slope
                // leaves room for the throttle to re-accelerate every other frame.
                if(valid && !sea && !Blocked(pos,ride.rotation,model))
                {
                    var retreat=pos-Yaw(heading)*V(0,0,Sign(move)*Min(.156f,speed*.012f));
                    if(GroundAt(retreat,out var floor) && Abs(floor.point.y-pos.y)<.38f &&
                        SupportsCar(floor,model) && !Blocked(floor.point,ride.rotation,model))pos=floor.point;
                }
                mph=driftAngle=0;impact=true;break;
            }
            pos=next;heading+=delta;
            if(!sea && pos.y<-(trail?1.04f:.85f) && !BayIsland.DryVault(pos)){WashOut(pos);return;}
            if(!sea)wheelRoll=Repeat(wheelRoll+move/car.tyreRadius*Rad2Deg,360);
        }
        if(sea)
        {
            pos.y=.065f*Sin(time*2.4f);
            var q=Yaw(heading)*Quaternion.Euler(Sin(time*2),0,2.6f*Sin(time*1.4f)-steering*5);
            ride.SetPositionAndRotation(pos,q);
            body.transform.SetPositionAndRotation(pos+q*V(-.44f,.56f,-.72f),Yaw(heading));
            return;
        }
        float climb=pos.y-ride.position.y;
        FitAxles(pos,dt);
        RememberRoad(false);
        WheelPrints();
        body.transform.SetPositionAndRotation(pos,Yaw(heading));
        float load=Clamp((mph-previousSpeed)/Max(.001f,dt),-22,22);
        float rateTilt=1-Exp(-tune.damping*dt);
        float gravity=Clamp01(speed*speed*curve*Deg2Rad/cornering);
        lean=Lerp(lean,steering*(trail?4.8f:sport?1.88f:3.2f)*gravity,rateTilt);
        squat=Lerp(squat,-load*(trail?.208f:sport?.078f:.153f),rateTilt);
        travelSpeed+=(-(74+12*tune.damping)*bounce-(12+tune.damping)*travelSpeed)*dt;
        float kink=climb-ride.forward.y*mph*dt;
        bounce=Clamp(bounce+travelSpeed*dt-Clamp(MoveTowards(kink,0,.004f),-.022f,.022f),-.044f,.038f);
        MotorSound(throttle,stopping,impact,previousSpeed,dt);
        car.Pose(mph,steering,wheelRoll,steerAngle,revs,lean,squat,bounce,stopping||impact,time);
    }
}
