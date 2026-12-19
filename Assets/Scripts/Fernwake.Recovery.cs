using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    // A contour can be level in the direction of travel while the tyres
    // are on a cliff. Test across the grade independently of speed and dt.
    static bool SupportsCar(RaycastHit hit,int kind)
    {
        float limit=kind==3?.51f:.656f;
        if(hit.normal.y>=limit)return true;

        // Forgive one small kerb or narrow terrain seam, provided the
        // surface on BOTH sides is still a continuous, drivable grade.
        Vector3 side=Vector3.ProjectOnPlane(hit.normal,Vector3.up).normalized*.48f;
        if(!GroundAt(hit.point+side,out var a) || !GroundAt(hit.point-side,out var b))return false;
        return a.normal.y>=limit && b.normal.y>=limit &&
               Abs(a.point.y-hit.point.y)<.27f && Abs(b.point.y-hit.point.y)<.27f;
    }

    // Per drive, never stored in the player's save. Record only dry,
    // nearly level ground, then check it again when the driver requests it.
    readonly (Vector3 position,float yaw)[] safeRoad=new (Vector3,float)[12];
    int roadSamples;
    Vector3 lastProbe;
    void RememberRoad(bool first)
    {
        if(first)roadSamples=0;
        Vector3 p=ride.position;
        if(!first && (lastProbe-p).sqrMagnitude<25)return;
        lastProbe=p;
        if(!GroundAt(p,out var floor) || floor.normal.y<.93f || floor.point.y<.08f)return;
        safeRoad[roadSamples++%safeRoad.Length]=(floor.point,heading);
    }

    bool PlaceOnRoad(Vector3 point,float angle)
    {
        if((point-Here).sqrMagnitude<9 || !GroundAt(point,out var floor) ||
            Abs(point.y-floor.point.y)>.54f || floor.normal.y<.93f || floor.point.y<.08f)return false;
        Vector3 p=floor.point;
        var facing=Quaternion.FromToRotation(Vector3.up,floor.normal)*Yaw(angle);
        for(int i=0;i<4;i++)
        {
            Vector3 hub=p+facing*V(i%2==0?-car.track:car.track,0,i<2?car.axle:-car.axle);
            if(!GroundAt(hub,out var wheel) || wheel.normal.y<.84f ||
                wheel.point.y<0 || Abs(wheel.point.y-hub.y)>.29f)return false;
        }
        if(Blocked(p,facing,model) || !ExitSpot(p,angle,out _))return false;
        // The last point on a reverse manoeuvre can still be in the
        // original trap. Leave room to pull away in either direction.
        for(int end=-1;end<=1;end+=2)
        {
            var clearance=p+facing*V(0,0,end*3.6f);
            if(!GroundAt(clearance,out var surface) || surface.point.y<0 || surface.normal.y<.82f ||
                Abs(surface.point.y-clearance.y)>.68f || Blocked(surface.point,facing,model))return false;
        }

        if(cockpit)ToggleCockpit();
        StartDriveAt(p,angle,facing);
        Notice("Back on solid ground    /    E   Park and exit");
        return true;
    }

    void RecoverCar()
    {
        if(ride==null || Afloat)return;
        if(Abs(mph)>.65f){Notice("Brake to a stop before recovering the car");return;}
        for(int i=1;i<=Min(roadSamples,safeRoad.Length);i++)
        {
            var prior=safeRoad[(roadSamples-i)%safeRoad.Length];
            float distance=(prior.position-Here).sqrMagnitude;
            if(distance>=9*9 && distance<120*120 && PlaceOnRoad(prior.position,prior.yaw))return;
        }

        // This stone causeway isn't in the highway network. A freshly called
        // car has no drive history, and the nearest highway is across the bay.
        // Try a parallel, fully checked spot on this span before going inland.
        if(Abs(Here.x-BayIsland.BayBridgeX)<BayIsland.BayBridgeHalf &&
            Here.z>=BayIsland.BayBridgeSouth && Here.z<=BayIsland.BayBridgeNorth &&
            Abs(Here.y-BayIsland.TownDeck)<1)
        {
            float dir=Cos(heading*Deg2Rad)>=0?1:-1;
            for(int i=1;i<=4;i++)
            for(int side=-1;side<=1;side+=2)
            {
                float z=Here.z+dir*side*10*i;
                if(z<BayIsland.BayBridgeSouth+6 || z>BayIsland.BayBridgeNorth-6)continue;
                if(PlaceOnRoad(V(BayIsland.BayBridgeX,BayIsland.TownDeck,z),dir>0?0:180))return;
            }
        }

        // A car summoned on a hillside may have no history. Test nearby
        // highway lanes at deck height, including bridges above the ground.
        var from=Here;
        float nearest=180*180;
        Vector3 road=default,axis=default;
        foreach(var segment in BayIsland.Roads)
        {
            Vector3 delta=segment.b-segment.a;
            float fraction=Clamp01(Vector3.Dot(from-segment.a,delta)/delta.sqrMagnitude);
            var point=segment.a+fraction*delta;
            float d=(from-point).sqrMagnitude;
            if(d>=nearest)continue;
            nearest=d;road=point;axis=delta.normalized;
        }
        if(axis!=Vector3.zero)
        {
            if(Vector3.Dot(Yaw(heading)*Vector3.forward,axis)<0)axis=-axis;
            float face=Atan2(axis.x,axis.z)*Rad2Deg;
            var lateral=Vector3.Cross(Vector3.up,axis).normalized*3.8f;
            for(int i=0;i<=6;i++)
            {
                var at=road+axis*((i%2==0?1:-1)*((i+1)/2)*7);
                if(PlaceOnRoad(at+lateral,face) || PlaceOnRoad(at-lateral,face+180))return;
            }
        }
        // Last resort on remote trails outside the highway network.
        for(int ring=1;ring<=4;ring++)
        for(int j=0;j<12;j++)
        {
            var at=from+Ring(j*PI/6)*ring*5;
            if(Physics.Raycast(at+Vector3.up*3,Vector3.down,out var ground,12,1<<3,
                QueryTriggerInteraction.Ignore) && PlaceOnRoad(ground.point,heading))return;
        }
        Notice("No clear landing nearby    /    M   Travel to a safe stop");
    }
}
