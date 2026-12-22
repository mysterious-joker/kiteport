using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // An opt-in recording in the signed player. Only the first point is staged.
    // Steering uses world-space vectors as in Walk. No path following transform
    // and no teleport on obstruction. Reuse Move, Follow, Interact and Decide.
    bool walkingKeep,quickKeep;
    Vector3 keepAxis;
    IEnumerator LionWalk(Action<bool,string> check,string folder)
    {
        if(!testRun)yield break;
        bool filmOut=Array.IndexOf(Environment.GetCommandLineArgs(),"-lionFilm")>=0;
        var images=Path.Combine(folder,"SwordWalk");
        Directory.CreateDirectory(images);
        var o=Lionwind.Origin;
        var endFrame=new WaitForEndOfFrame();
        worldHours=10.65f;SetLight();welcome=false;hud=false;Words.Set(false);Show(Page.Explore);
        Place(o+V(0,.11f,-100),0);
        walkingKeep=true;pitch=1;zoom=desiredZoom=4.3f;Time.captureFramerate=24;
        for(int i=0;i<15;i++)yield return endFrame;
        int count=0;
        var times=new List<float>();
        float previous=Time.realtimeSinceStartup;
        bool stop=false;
        long peak=0;
        void Take()
        {
            if(filmOut){
                var image=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(images,count.ToString("0000")+".jpg"),image.EncodeToJPG(91));
                Destroy(image);
            }else{
                float now=Time.realtimeSinceStartup;
                times.Add(1000*(now-previous));previous=now;
                if(count%12==0)peak=Math.Max(peak,UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
            }
            count++;
        }
        IEnumerator Look(float bearing,float tilt,int frames)
        {
            if(stop)yield break;
            keepAxis=Vector3.zero;
            for(int j=0;j<frames;j++){
                yaw=MoveTowardsAngle(yaw,bearing,Min(4.4f,Abs(DeltaAngle(yaw,bearing))*.21f));pitch=Lerp(pitch,tilt,.18f);
                yield return endFrame;Take();
            }
        }
        IEnumerator To(float x,float z,float tilt=9,bool run=false,float end=.23f)
        {
            Vector3 delta=V(x,0,z);
            int blocked=0;
            quickKeep=run;
            while(!stop){
                var diff=o+delta-Here;diff.y=0;
                if(diff.magnitude<end)break;
                keepAxis=diff.normalized;
                if(diff.magnitude<1.35f)quickKeep=false;
                float dest=Atan2(diff.x,diff.z)*Rad2Deg;
                if(diff.magnitude>.7f)yaw=MoveTowardsAngle(yaw,dest,Min(6.4f,Abs(DeltaAngle(yaw,dest))*.18f));
                pitch=Lerp(pitch,tilt,.13f);
                var p=Here;
                yield return endFrame;Take();
                blocked=(Here-p).sqrMagnitude<.00017f?blocked+1:0;
                if(blocked>32 || count>4500 || page==Page.Recovery)
                {
                    stop=true;
                    check(false,"blocked on continuous passage at "+(Here-o)+" to "+delta+" frame "+count);
                }
            }
            keepAxis=Vector3.zero;
        }
        IEnumerator ReturnFlight(int side,bool down)
        {
            int a=(down?28:24)*side,b=(down?24:28)*side;
            yield return To(a,38);
            yield return To(a,46.86f,down?22:0);
            yield return To(b,46.86f,10);
            yield return To(b,38,down?20:0);
        }
        yield return To(-3,-86,-4,true);
        yield return To(0,-75,-4,true);
        yield return Look(-79,-8,36);
        yield return Look(-78,-8,16);
        yield return Look(70,-9,44);
        yield return Look(70,-9,18);
        yield return Look(0,-4,29);
        yield return To(2,-60,-5,true);
        yield return To(0,-37,-4,true);
        yield return To(0,-17,-7,true);
        yield return To(0,-4.3f,-7);
        yield return Look(0,-9,25);
        if(!stop){
            Interact();yield return Look(0,-9,52);Decide(0);hud=true;yield return Look(0,-3,110);hud=false;
            check(Braked&&bay.keep.Speed==0,"lever and isolated knocks on approach at "+count);
        }
        yield return To(-5,-4);
        yield return To(-14,9.8f,0,true);
        for(int j=1;j<=18;j++){
            Vector3 point=Lionwind.Curve(-1,j/18f);
            yield return To(point.x,point.z,-1,false,.3f);
        }
        yield return To(0,20.4f);
        yield return To(0,29);
        yield return Look(30,-4,42);
        yield return To(0,38);
        yield return To(-24,38,8,true);
        yield return ReturnFlight(-1,false);
        yield return To(0,38,6,true);
        yield return To(0,25.63f);
        yield return Look(180,7,18);
        if(!stop){
            Interact();yield return Look(180,7,68);
            check(atCasement,"inspect sword from above at "+count);
            Interact();yield return Look(180,7,17);
        }
        yield return To(0,38,4);
        yield return To(-24,38,10,true);
        yield return ReturnFlight(-1,false);
        yield return To(-16,38);yield return To(-16,58,0,true);
        yield return To(-7.8f,58);yield return To(-7.8f,51);
        yield return To(-5,51);yield return To(-5,65.72f,0);
        yield return Look(167,14,88);
        check(!stop && Abs(Here.y-o.y-30)<.3f,"continuous road to signal tower at "+count);
        yield return To(5,65.72f,10);
        yield return To(5,51,21);
        yield return To(7.8f,51);yield return To(7.8f,58);
        yield return To(16,58);yield return To(16,38,22,true);
        for(int i=0;i<5;i++)yield return ReturnFlight(1,true);
        yield return To(0,38,7,true);
        yield return To(0,8,5,true);
        yield return To(-4,3);
        yield return To(-4,-4.65f,2);
        yield return To(0,-4.65f,1);yield return To(0,-3.64f,1);
        yield return Look(0,2,19);
        if(!stop){
            bay.keep.Replay();
            yield return Look(-14,-39,102);
            yield return Look(0,14,23);
            Interact();yield return Look(0,14,108);Decide(0);
            check(ResolvedStop(13) && !swimming,"one shot to the gallery and report at "+count);
        }
        if(times.Count>0){
            times.Sort();
            Debug.Log($"LION CADENCE frames={times.Count} median={times[times.Count/2]:F2} p95={times[times.Count*95/100]:F2} max={times[^1]:F2} peakUnityMiB={peak/(1024f*1024f):F1}");
        }
        Debug.Log("LION WALK FRAMES "+count);
        walkingKeep=false;Time.captureFramerate=0;
    }
}
