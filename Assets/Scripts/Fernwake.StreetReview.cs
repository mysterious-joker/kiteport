using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;
using static UnityEngine.Mathf;
using static BayMesh;
using static BayIsland;

public sealed partial class Fernwake
{
    // Same player, lighting and lens on both revisions. No editor cameras or baked images.
    IEnumerator StreetReview(Action<bool,string> check,string folder)
    {
        if(!testRun)yield break;
        bool Flag(string s)=>Array.IndexOf(Environment.GetCommandLineArgs(),s)>=0;
        bool dusk=Flag("-blue"),filmOut=Flag("-streetMovie"),walk=filmOut||Flag("-streetPerf");
        string dir=Path.Combine(folder,"Town"+Application.version,dusk?"Dusk":"Noon");
        Directory.CreateDirectory(dir);
        var end=new WaitForEndOfFrame();
        Show(Page.Explore);welcome=false;hud=false;Words.Set(Flag("-streetCN"));
        Time.captureFramerate=30;
        float hour=dusk?18.33f:12;
        Place(AureliaSpawn,0);zoom=desiredZoom=4.05f;
        time=0;worldHours=hour;SetLight();storm=dusk?1:0;
        for(int k=0;k<(dusk?114:25);k++){worldHours=hour;yield return end;}
        if(!walk){
            architectureCamera=true;
            IEnumerator Frame(string label,Vector3 from,Vector3 target,float fov=56,float clock=-1)
            {
                Place(V(from.x,from.y>14?14.2f:4.2f,from.z),0);
                avatar.gameObject.SetActive(false);
                eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(target-from));eye.fieldOfView=fov;
                for(int i=0;i<16;i++){worldHours=clock<0?hour:clock;yield return end;}
                var snap=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir,label+".png"),snap.EncodeToPNG());Destroy(snap);
                Debug.Log($"STREET {label} {from:F3} {target:F3} fov {fov} time {Day:F3} rain {storm:F2} {Screen.width}x{Screen.height}");
            }
            yield return Frame("Bridge",V(-1.83f,5.62f,-380),V(.7f,6.21f,-354));
            yield return Frame("Lane",V(.52f,5.64f,-359.3f),V(2.65f,6.07f,-338));
            yield return Frame("Square",V(4.6f,5.63f,-327.3f),V(-3,6.44f,-318));
            yield return Frame("Cafe",V(35.25f,5.63f,-314.03f),V(30,5.18f,-315.18f));
            yield return Frame("Library",Stacks(-1.5f,1.55f,1.82f),Stacks(.13f,1.28f,3.72f));
            yield return Frame("Room",V(-22,5.6f,-354.8f),V(-26,5.15f,-353));
            yield return Frame("Cup",V(33.94f,5.31f,-313.94f),V(33.47f,5.08f,-314.21f),50);
            yield return Frame("Chair",V(31.65f,5.48f,-316.55f),V(32.36f,4.75f,-314.6f));
            yield return Frame("Window",V(35.25f,5.63f,-314.03f),V(30,5.18f,-315.18f),56,dusk?18.25f:16.98f);
            yield return Frame("Sol",V(31.8f,5.68f,-316.7f),V(35.1f,5.26f,-319));
            yield return Frame("Oren",V(10.48f,5.67f,-337.22f),V(11.30f,5.14f,-337.75f));
            yield return Frame("Watch",V(9.22f,5.62f,-336.8f),V(12.55f,5.4f,-337.8f));
            yield return Frame("Leaves",V(6.22f,5.41f,-353.5f),V(7.83f,5.48f,-353.1f));
            yield return Frame("Fountain",V(1.31f,5.49f,-321.66f),V(.9f,5.02f,-320.06f));
            yield return Frame("Books",V(-9.18f,5.67f,-337),V(-12.41f,5.44f,-335.63f));
            yield return Frame("Bread",V(9.47f,5.57f,-363),V(12.98f,5.34f,-364.86f));
            yield return Frame("Flowers",V(9.56f,5.61f,-349.2f),V(12.1f,5.21f,-350.34f));
            yield return Frame("Study",V(-23.61f,5.56f,-362.42f),V(-25.84f,4.96f,-363));
            yield return Frame("Chapel",V(-14.16f,5.61f,-309.1f),V(-13.3f,7,-301.83f));
            yield return Frame("Crown",V(0,15.66f,-267),V(.47f,17.03f,-256));
            yield return Frame("Shore",V(-45,5.55f,-329),V(-65,5.71f,-342));
            yield return Frame("Street",V(3.12f,5.62f,-346.4f),V(7.87f,6,-337.9f));
            yield return Frame("Porch",V(-5.52f,5.6f,-366.8f),V(6,6,-362.4f));
            yield return Frame("Linen",V(-24.92f,5.52f,-354.52f),V(-26,4.8f,-353.68f));
            yield return Frame("Shutter",V(6.53f,5.65f,-366.18f),V(8.03f,5.66f,-366.5f),69,18.391f);
            yield return Frame("Closed",V(6.53f,5.65f,-366.18f),V(8.03f,5.66f,-366.5f),69,18.447f);
            yield return Frame("Raking",V(35.25f,5.63f,-314.03f),V(30,5.18f,-315.18f),56,16.64f);
            yield return Frame("Nave",V(-14.16f,5.61f,-309.1f),V(-13.3f,5.28f,-301.83f),56,16.15f);
            // Find an afternoon in the guest's actual timetable. Do not move the actor.
            var guest=rounds.Find(r=>r.local && r.slot==4);
            float best=float.MaxValue, crossing=0;
            if(guest!=null){
                for(int j=0;j<7;j++)for(int tick=-260;tick<261;tick++){
                    float clock=j*24+16.64f+tick/2040f;
                    guest.Sample(clock*68);
                    float score=(guest.current-V(31.27f,4.17f,-313.48f)).sqrMagnitude+.00003f*tick*tick;
                    if(score<best){best=score;crossing=clock;}
                }
                Vector3 seat=V(34.87f,5.53f,-315.46f),sugar=V(31.82f,5.13f,-314.33f);
                yield return Frame("Sun",seat,sugar,58,crossing-2.25f/68);
                yield return Frame("Passer",seat,sugar,58,crossing);
                check(guest.current.x<32 && guest.current.z> -314.1f,"customer at the north window "+guest.current);
            }
            yield return DeliveryReview(check,dir);
            yield break;
        }
        yield return StreetWalk(check,dir,end,filmOut,hour);
    }

    IEnumerator StreetWalk(Action<bool,string> check,string folder,WaitForEndOfFrame end,bool record,float hour)
    {
        var samples=new List<double>(2300);
        var movie=Path.Combine(folder,"Walk");
        if(record)Directory.CreateDirectory(movie);
        double last=Time.realtimeSinceStartupAsDouble;long peak=0;
        int frame=0;bool failed=false;
        void Measure(){
            if(record){
                var image=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(movie,$"{frame:D5}.jpg"),image.EncodeToJPG(93));Destroy(image);
            }
            var now=Time.realtimeSinceStartupAsDouble;
            samples.Add(1000*(now-last));last=now;
            if(frame++%10==0)peak=Math.Max(peak,Profiler.GetTotalAllocatedMemoryLong());
        }
        void Report(string name){
            samples.Sort();int n=samples.Count;if(n==0)return;
            Debug.Log($"STREET PERF {name} n={n} ms median={samples[n/2]:F2} p95={samples[n*95/100]:F2} max={samples[n-1]:F2} over50={samples.FindAll(t=>t>50).Count} peakMiB={peak/1048576f:F1}");
            samples.Clear();peak=0;
        }
        IEnumerator To(float x,float z,bool run=false){
            if(failed)yield break;
            for(int n=0;n<330;n++){
                var delta=V(x-Here.x,0,z-Here.z);
                if(delta.magnitude<.25f)yield break;
                quickKeep=run && delta.magnitude>1.7f;
                keepAxis=delta.normalized;
                float target=Atan2(delta.x,delta.z)*Rad2Deg;
                if(delta.magnitude>.65f)yaw=MoveTowardsAngle(yaw,target,Min(5.25f,Abs(DeltaAngle(yaw,target))*.16f));
                if(!record)worldHours=hour;
                yield return end;Measure();
            }
            failed=true;check(false,"blocked "+Here+" towards "+x+" "+z);
        }
        IEnumerator Turn(float target){
            keepAxis=Vector3.zero;
            for(int i=0;i<38&&!failed;i++){
                yaw=MoveTowardsAngle(yaw,target,4.7f);if(!record)worldHours=hour;
                yield return end;Measure();
            }
        }
        // Benchmarks hold hour, weather and crowd phase; films run the normal local clock.
        if(record)worldHours=hour>17?17.78f:11.6f;
        walkingKeep=true;pitch=6;zoom=desiredZoom=3.2f;
        yield return To(0,-363,true);yield return To(10,-363);yield return Turn(135);
        yield return To(4,-363);yield return To(4,-350,true);yield return To(10,-350);yield return Turn(62);
        yield return To(4,-350);yield return To(4,-337,true);yield return To(10,-337);yield return Turn(90);
        yield return To(-10,-337,true);yield return Turn(-55);yield return To(-4,-337);yield return To(-4,-328,true);
        yield return To(5,-328);yield return To(6,-316.18f);yield return To(27,-316.18f,true);
        yield return To(28,-319);yield return To(32,-319);yield return Turn(15);
        yield return To(28,-319);yield return To(27,-316.18f);yield return To(5,-316.18f,true);yield return To(4,-315);yield return To(-6,-315);yield return To(-23,-315,true);
        yield return To(-23,-308);yield return To(-31.25f,-308);yield return Turn(-90);
        yield return To(-23,-308);yield return To(-23,-315);yield return To(-6,-315,true);yield return To(-4.1f,-330,true);
        yield return To(-3,-350,true);yield return To(-3,-358);yield return To(-19,-358,true);
        yield return To(-19,-353);yield return To(-24,-353);yield return Turn(-90);
        keepAxis=Vector3.zero;walkingKeep=false;
        check(!failed && At(AureliaBed,1) && !swimming,"bridge to home on foot "+Here);
        Report(record?"record":"walk");
        if(record)yield break;
        Place(AureliaSpawn,0);
        for(int i=0;i<140;i++){yaw+=14;yield return end;Measure();}
        Report("turn");
        progress.leaves|=32;
        for(int j=0;j<2;j++){
            Place(V(1,54,-616),0);flying=true;pitch=13;launchVertical=0;
            for(int i=0;i<206;i++){Fly(Vector3.forward,true,1/30f);yield return end;Measure();}
            Report("flight"+j+" "+Here);
        }
    }
}
