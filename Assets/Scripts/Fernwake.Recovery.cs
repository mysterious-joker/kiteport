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

    // U is a local manoeuvre. The current street, the player's view and the
    // vehicle stay together. Map travel has its own explicit control.
    const float NudgeLimit=2.5f, NudgeRise=.55f;

    bool RecoveryPad(Vector3 at,out Vector3 p)
    {
        p=at;
        if(!GroundAt(at,out var floor) || floor.point.y<.03f ||
            !SupportsCar(floor,model) || Abs(floor.point.y-at.y)>NudgeRise)return false;
        p=floor.point;
        if(Max(Abs(p.x),Abs(p.z))>=Boundary || (p-Here).sqrMagnitude>NudgeLimit*NudgeLimit)return false;
        var facing=Quaternion.FromToRotation(Vector3.up,floor.normal)*Yaw(heading);
        if(Blocked(p,facing,model) || !ExitSpot(p,heading,out _))return false;
        for(int i=0;i<4;i++)
        {
            Vector3 hub=p+facing*V(i%2==0?-car.track:car.track,0,i<2?car.axle:-car.axle);
            if(!GroundAt(hub,out var wheel) || !SupportsCar(wheel,model) ||
                wheel.point.y<0 || Abs(wheel.point.y-hub.y)>.34f)return false;
        }
        // Only leave a small steering margin. Requiring a second car length
        // in both directions made every ordinary parking space look unsafe.
        for(int end=-1;end<=1;end+=2)
        {
            var clearance=p+facing*V(0,0,end*.46f);
            if(!GroundAt(clearance,out var surface) || surface.point.y<0 || !SupportsCar(surface,model) ||
                Abs(surface.point.y-clearance.y)>.34f || Blocked(surface.point,facing,model))return false;
        }
        return true;
    }

    bool NudgePath(Vector3 to)
    {
        var from=Here;
        var delta=to-from;
        if(delta.sqrMagnitude>NudgeLimit*NudgeLimit || Abs(delta.y)>NudgeRise)return false;
        // The wheels must stay on the same connected deck, even where two
        // roads stack, or where the shoulder drops away at a bridge edge.
        int count=CeilToInt(delta.magnitude/.19f);
        var last=from;
        for(int step=1;step<=count;step++)
        {
            var at=Vector3.Lerp(from,to,step/(float)count);
            if(!GroundAt(at,out var hit) || !SupportsCar(hit,model) || hit.point.y<0 ||
                Abs(hit.point.y-at.y)>.25f || Abs(hit.point.y-last.y)>.24f)return false;
            var rotation=Quaternion.FromToRotation(Vector3.up,hit.normal)*Yaw(heading);
            if(Blocked(hit.point,rotation,model) || !HasFooting(hit.point,rotation,model))return false;
            last=hit.point;
        }
        // Cast as well as sampling: even a thin fence between two valid poses
        // must stop a nudge. Start inside the body so backing off a rail works.
        var extents=V(car.track,.38f,car.axle);
        return !Physics.BoxCast(from+ride.up*.76f,extents,delta.normalized,ride.rotation,
            delta.magnitude,WorldMask,QueryTriggerInteraction.Ignore);
    }

    void RecoverCar()
    {
        if(!ride || Afloat)return;
        if(eventType!=0 || InTestDrive)
        {
            Notice(Words.Pair("E   End this drive before using recovery","按 E 结束本次驾驶后再脱困"));
            return;
        }
        if(driftingCraft)
        {
            Notice(model==43?Words.Pair("E   Leave the vehicle and swim","按 E 下车游泳"):
                Words.Pair("Release Q to land first","请先松开 Q 降落"));
            return;
        }
        if(Abs(mph)>.1f){Notice("Brake to a stop before recovering the car");return;}
        if(RecoveryPad(Here,out _))
        {
            Notice(Words.Pair("Clear to drive   /   E   Park and exit","车辆周围畅通   /   E   停车下车"));
            return;
        }

        // Try the smallest correction first, along the wheel tracks before
        // trying the sides. Never move to a saved point or snap to a highway.
        var face=Yaw(heading);
        for(int i=1;i<=4;i++)
        for(int j=0;j<8;j++)
        {
            var axis=j switch{
                0=>Vector3.back,1=>Vector3.forward,2=>Vector3.left,3=>Vector3.right,
                _=>V(j%2==0?-1:1,0,j<6?-1:1).normalized
            };
            if(!RecoveryPad(Here+face*axis*(i*.6f),out var p) || !NudgePath(p))continue;

            // Keep the live camera, cockpit, suspension, power and route.
            mph=steering=steerAngle=driftAngle=rejectedGrade=0;
            lean=squat=bounce=travelSpeed=0;
            FitAxles(p,0,true);
            body.transform.SetPositionAndRotation(p,face);
            axleMark=p-ride.forward*car.axle;
            Notice(Words.Pair("Freed nearby   /   E   Park and exit","已在原地附近脱困   /   E   停车下车"));
            return;
        }
        Notice(Words.Pair("No safe space here   /   M   Choose a stop","附近没有安全空位   /   按 M 选择前往地点"));
    }
}
