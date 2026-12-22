using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // The scheduled pose is authoritative. Apply a local, constrained displacement
    // after posing. Never integrate it into tomorrow's delivery or a saved waypoint.
    readonly List<LivingBody> neighbours=new(56);
    static Vector3 LevelPath(Vector3 p){p.y=0;return p;}

    void UnposeCrowd()
    {
        foreach(var a in neighbours)
            if(a && a.isActiveAndEnabled && a.offset.sqrMagnitude>0 && (a.transform.position-a.previous).sqrMagnitude<.0001f)
                a.transform.position=a.rest;
    }

    void ShareStreet(float dt)
    {
        if(dt<=0)return;
        neighbours.Clear();
        foreach(var a in LivingBody.scene){
            var p=a.transform.position;
            if((p-Here).sqrMagnitude>27*27){a.primed=false;continue;}
            a.Measure();
            if(!a.primed || (p-a.rest).sqrMagnitude>6.25f){
                a.primed=true;a.previous=p;a.offset=Vector3.zero;a.rest=p;
            }
            Vector3 motion=LevelPath(p-a.rest);
            a.facing=motion.sqrMagnitude>.0000001f?motion.normalized:Vector3.zero;
            a.rest=p;
            neighbours.Add(a);
        }
        bool driving=ride && !Afloat;
        Vector3 look=LevelPath(driving?ride.forward*Sign(mph):velocity);
        float anticipation=driving?Clamp(Abs(mph)*.45f,1,9):Clamp(look.magnitude*.35f,0,2.7f);
        look.Normalize();
        Vector3 eyeLine=Here;
        foreach(var a in neighbours){
            var pos=a.rest;
            var from=LevelPath(pos-eyeLine);
            var desired=Vector3.zero;
            bool personal=eyeLine.y<pos.y+a.height && eyeLine.y+1.42f>pos.y;
            bool mayStep=a.mobile;
            if(a.transform==townfolk[1].actor && (Day>=5.65f && Day<=7.35f || Day>=18.35f && Day<=18.46f))
                mayStep=false;
            float bodyWidth=a.radius+.286f;
            var predicted=from-look*Clamp(Vector3.Dot(from,look),0,anticipation);
            bool close=personal && predicted.sqrMagnitude<Pow(bodyWidth+(driving?1.69f:.49f),2);
            if(close){
                a.alert=Min(1,a.alert+dt*6);
                if(mayStep){
                    var heading=a.facing.sqrMagnitude>.1f?a.facing:look;
                    if(driving || look.sqrMagnitude>.1f)heading=look;
                    Vector3 side=Vector3.Cross(Vector3.up,heading);
                    float cross=Vector3.Dot(from,side);
                    if(side.sqrMagnitude<.1f)side=from.sqrMagnitude>.001f?from.normalized:Vector3.right;
                    if(Abs(cross)>.11f?cross<0:Vector3.Dot(a.offset,side)<0)side=-side;
                    float clearance=bodyWidth+(driving?1.06f:.145f);
                    desired=side*Max(0,clearance-Abs(cross));
                    if(!driving && a.facing==Vector3.zero && from.sqrMagnitude>.02f)
                        desired=from.normalized*Clamp(clearance-from.magnitude,0,.41f);
                }
            }else a.alert=Max(0,a.alert-dt*2.1f);
            if(a.gaze && a.alert>.01f && personal && a.human && a.mobile){
                var local=a.transform.InverseTransformDirection(-from);
                float turn=Clamp(Atan2(local.x,Max(.18f,local.z))*Rad2Deg,-32,32);
                a.gaze.localRotation*=Quaternion.Euler(2.8f*a.alert,a.alert*turn,0);
            }
            if(!mayStep){
                a.previous=pos;a.offset=Vector3.zero;continue;
            }
            if(driving && personal){
                var local=ride.InverseTransformPoint(pos);
                float xLimit=1.12f+a.radius;
                if(Abs(local.x)<xLimit && Abs(local.z)<CoastCar.Fleet[model].length+.42f+a.radius)
                    desired=LevelPath(ride.right)*((local.x<0?-xLimit:xLimit)-local.x);
            }
            foreach(var b in neighbours){
                if(b==a || b.rest.y>pos.y+a.height || b.rest.y+b.height<pos.y)continue;
                var away=LevelPath(pos+desired-b.previous);
                float r=a.radius+b.radius+.155f;
                if(away.sqrMagnitude>=r*r)continue;
                if(away.sqrMagnitude<.0001f)away=(neighbours.IndexOf(a)<neighbours.IndexOf(b)?Vector3.right:Vector3.left)*.0001f;
                desired+=away.normalized*Max(.04f,r-away.magnitude);
            }
            float pace=driving?3.7f:close?1.93f:1.23f;
            desired=Vector3.ClampMagnitude(desired,driving?1.91f:1.04f);
            Vector3 next=pos+Vector3.MoveTowards(a.offset,desired,dt*pace);
            if(ClearStep(a,next,out var candidate))next=candidate;
            else if(desired.sqrMagnitude>.02f && ClearStep(a,pos+Vector3.MoveTowards(a.offset,-desired,dt*pace),out candidate))next=candidate;
            else next=a.previous;
            // A mover cannot push its capsule through a stationary visitor. Wait
            // in a pinch point instead of crossing through the player or a shop wall.
            if(personal && !driving && LevelPath(next-Here).sqrMagnitude<bodyWidth*bodyWidth){
                var away=LevelPath(next-Here).normalized;
                if(away.sqrMagnitude<.1f)away=Vector3.right;
                var back=Here+away*(bodyWidth+.015f);back.y=next.y;
                if(ClearStep(a,back,out candidate))next=candidate;
                else next=a.previous;
            }
            if(a.human && a.facing.sqrMagnitude>.1f){
                var facing=LevelPath(next-a.previous);
                if(facing.sqrMagnitude>.0001f && facing.sqrMagnitude<.14f)
                    a.transform.rotation=Quaternion.RotateTowards(a.transform.rotation,Quaternion.LookRotation(facing),Min(18,295*dt));
            }
            a.offset=next-pos;
            a.transform.position=next;
            a.previous=next;
        }
        Physics.SyncTransforms();
    }

    // Slide along obstructions instead of teleporting through them. Walkers can
    // cross a riser, never an absent floor. Use the original spline height indoors.
    static bool ClearStep(LivingBody a,Vector3 goal,out Vector3 result)
    {
        result=goal;
        Vector3 origin=a.previous;
        var move=goal-origin;
        float span=move.magnitude;
        if(span<.0001f)return true;
        float r=Min(a.radius,.248f)*.89f;
        var lo=origin+Vector3.up*(a.swimmer?0:r+.225f);
        var hi=origin+Vector3.up*(a.swimmer?.02f:Max(r+.23f,a.height-r-.042f));
        if(Physics.CapsuleCast(lo,hi,r,move/span,out var hit,span+.008f,ObstacleMask,QueryTriggerInteraction.Ignore)){
            var slide=Vector3.ProjectOnPlane(move,hit.normal);
            slide.y=0;
            if(slide.sqrMagnitude<.0001f || Physics.CapsuleCast(lo,hi,r,slide.normalized,
                slide.magnitude+.01f,ObstacleMask,QueryTriggerInteraction.Ignore))return false;
            result=origin+slide;
        }
        if(!a.swimmer && (result-a.rest).sqrMagnitude>.0025f){
            if(!Physics.Raycast(result+Vector3.up*.42f,Vector3.down,out var footing,.93f,WorldMask,QueryTriggerInteraction.Ignore)
                || footing.normal.y<.68f)return false;
            if(Abs(footing.point.y-result.y)>.094f)result.y=footing.point.y+.018f;
        }
        return true;
    }
}
