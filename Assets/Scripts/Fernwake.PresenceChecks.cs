using System;
using System.Collections;
using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    // Isolated controller exercises. Contact comes from the actual actor and
    // player colliders. The accelerated section uses the usual crowd solver.
    IEnumerator PresenceChecks(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        if(!testRun)yield break;
        welcome=false;hud=false;Show(Page.Explore);worldHours=11;SetLight();
        var end=new WaitForEndOfFrame();
        int people=0,animals=0;
        foreach(var n in LivingBody.scene){
            if(n.human)people++;else animals++;
        }
        Debug.Log($"PRESENCE registered {people} actors and {animals} animal roots");
        check(!Physics.GetIgnoreLayerCollision(2,LivingBody.Layer),"player and living layers interact");
        foreach(var id in new[]{8,5,3}){
            var target=actors[id];
            var actor=target.GetComponent<LivingBody>();
            var toward=id==3?Vector3.forward:Vector3.right;
            Vector3 origin=target.position-toward*1.86f;
            Place(origin,90);
            for(int j=0;j<4;j++)yield return end;
            if(id==3){
                body.enabled=false;body.transform.position=target.position-toward*1.86f;body.enabled=true;swimming=true;
            }
            Physics.SyncTransforms();
            float distance=0;CollisionFlags flag=0;
            for(int k=0;k<12;k++){
                flag|=body.Move(toward*.234f);
                distance=Vector3.Dot(target.position-Here,toward);
            }
            float limit=actor.shape.radius*target.lossyScale.x+body.radius;
            check((flag&CollisionFlags.Sides)!=0 && distance>=limit-.081f && distance<limit+.14f,
                $"direct approach at station {id} stopped {distance:F3} m, combined radius {limit:F3} m");
            if(id==8){
                encounter=8;Show(Page.Talk);yield return end;
                var was=Here;body.Move(toward*.34f);
                check(actor.shape.enabled && Vector3.Dot(Here-was,toward)<.055f,"speaking character stays solid");
                Show(Page.Explore);
                Place(origin,90);flying=true;pitch=0;velocity=Vector3.right*22;
                Fly(Vector3.forward,true,1/12f);
                check(Here.x<target.position.x-.245f,"low flight stops at Vey "+Here);
            }
        }
        const float dt=1/30f;
        Place(V(-.84f,4.11f,-351),0);
        for(int k=0;k<5;k++)yield return end;
        var near=Neighbor(3,"Crossing test",V(-.845f,4.08f,-348),180,guest:true);
        var second=Neighbor(4,"Passing test",V(-.87f,4.08f,-354),0,guest:true);
        var left=near.actor;var right=second.actor;
        float low=10,personal=10,step=0;
        var prior=left.position;
        for(int k=0;k<=120;k++){
            UnposeCrowd();
            left.position=V(-.845f,4.08f,-348-k*.05f);
            right.position=V(-.87f,4.08f,-354+k*.05f);
            ShareStreet(dt);
            step=Max(step,(prior-left.position).magnitude);
            prior=left.position;
            low=Min(low,LevelPath(left.position-right.position).magnitude);
            personal=Min(personal,LevelPath(left.position-Here).magnitude,LevelPath(right.position-Here).magnitude);
        }
        check(low>.45f && personal>.467f && step<.27f && left.position.z< -353 && right.position.z> -349,
            $"two walkers pass the player and each other, min centres {low:F3} m, player {personal:F3} m, max step {step:F3} m");
        left.gameObject.SetActive(false);right.gameObject.SetActive(false);
        Place(V(1,4.11f,-353),0);Mount(3);
        if(ride){
            left.gameObject.SetActive(true);left.position=ride.position+ride.forward*6;
            Physics.SyncTransforms();
            var start=ride.position;
            for(int k=0;k<50;k++)Drive(1,0,false,dt);
            float gap=ride.InverseTransformPoint(left.position).z;
            check(ride && (ride.position-start).magnitude>1 && gap>2.1f && gap<3.3f && Abs(mph)<1,
                $"Wrangler stops before a pedestrian, separation {gap:F3}, speed {mph:F2}");
            left.gameObject.SetActive(false);Dismount();
        }else check(false,"Wrangler mounted");
        Destroy(left.gameObject);Destroy(right.gameObject);
        Place(V(-1623,5.12f,-98),18);
        int count=0;float minimum=20;
        for(int i=0;i<88;i++){
            yield return end;
            foreach(var a in neighbours)if(a.human && a.mobile){
                int seen=0;
                foreach(var b in neighbours)if(b.human && Abs(a.rest.y-b.rest.y)<.81f && a!=b){
                    seen++;
                    minimum=Min(minimum,(a.transform.position-b.transform.position).magnitude);
                }
                count=Max(count,seen+1);
            }
        }
        check(count>2 && minimum>.425f,$"Solana nearby pedestrians {count}, closest pair {minimum:F3} m");
        yield return photo("SharingSolana");
        Place(BayIsland.AureliaCat+Vector3.forward*1.08f,180);
        for(int i=0;i<4;i++)yield return end;
        for(int j=0;j<12;j++)body.Move(Vector3.back*.105f);
        float catGap=Here.z-BayIsland.AureliaCat.z;
        check(catGap>.24f && catGap<.73f,"Marmalade occupies the step "+catGap.ToString("F3"));
        Place(V(0,4.13f,-353),0);yield return end;
        var bounds=new Bounds(Here,Vector3.zero);
        foreach(var renderer in avatar.GetComponentsInChildren<Renderer>()){
            bounds.Encapsulate(renderer.bounds);
            if(renderer.bounds.max.y>Here.y+1.72f || renderer.bounds.min.y<Here.y-.15f)
                Debug.Log($"PRESENCE check renderer {renderer.name} {renderer.bounds}");
        }
        check(bounds.size.y>1.25f && bounds.size.y<1.89f,"avatar height "+bounds.size.y);
    }
}
