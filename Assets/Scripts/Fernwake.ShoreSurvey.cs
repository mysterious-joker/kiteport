using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;
using static BayMesh;
using static UnityEngine.Mathf;

// Developer-only shot list. The same coordinates run against both revisions.
// Motion benchmarks don't read back a frame or encode images while timing.
public sealed partial class Fernwake
{
    IEnumerator ShoreSurvey(Action<bool,string> check,string folder,string sheet)
    {
        if(!testRun)yield break;
        var end=new WaitForEndOfFrame();
        string label=Path.GetFileNameWithoutExtension(sheet);
        string dir=Path.Combine(folder,"Shore-"+label);
        Directory.CreateDirectory(dir);
        Debug.Log("SHORE FOLDER "+dir);
        bool blue=Array.IndexOf(Environment.GetCommandLineArgs(),"-blue")>=0;
        var hour=blue?18.30f:12;
        Show(Page.Explore);welcome=false;hud=false;
        worldHours=hour;time=0;storm=0;SetLight();
        void Snap(string name,bool still=true)
        {
            var tex=ScreenCapture.CaptureScreenshotAsTexture();
            try{File.WriteAllBytes(Path.Combine(dir,name+(still?".png":".jpg")),still?tex.EncodeToPNG():tex.EncodeToJPG(92));}
            finally{Destroy(tex);}
        }
        int count=0;
        foreach(var line in File.ReadAllLines(sheet))
        {
            if(string.IsNullOrWhiteSpace(line)||line.StartsWith("#"))continue;
            var a=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            float F(int k)=>float.Parse(a[k],CultureInfo.InvariantCulture);
            Vector3 P(int k)=>V(F(k),F(k+1),F(k+2));
            string id=a[1];
            if(a[0]=="view")
            {
                Time.captureFramerate=30;
                var p=P(2);var d=P(5)-p;
                Place(p-Vector3.up*1.4f,Atan2(d.x,d.z)*Rad2Deg);
                architectureCamera=true;
                avatar.gameObject.SetActive(false);
                eye.transform.SetPositionAndRotation(p,Quaternion.LookRotation(d));
                eye.fieldOfView=a.Length>8?F(8):56;
                for(int j=0;j<8;j++){worldHours=hour;yield return end;}
                Snap(id+(blue?"-Dusk":""));count++;
                avatar.gameObject.SetActive(true);architectureCamera=false;
            }
            if(a[0]=="bench")
            {
                Time.captureFramerate=0; worldHours=hour;
                var start=P(2);var stop=P(5);var d=stop-start;
                Place(start,Atan2(d.x,d.z)*Rad2Deg);
                flying=true;pitch=F(8);zoom=desiredZoom=3.4f;
                for(int pass=0;pass<2;pass++)
                {
                    var frames=new float[120];long peak=0;
                    for(int j=-18;j<frames.Length;j++)
                    {
                        body.transform.position=Vector3.Lerp(start,stop,Max(j,0)/119f);
                        yield return null;
                        if(j>=0)frames[j]=1000*Time.unscaledDeltaTime;
                        peak=Math.Max(peak,Profiler.GetTotalAllocatedMemoryLong());
                    }
                    Array.Sort(frames);
                    Debug.Log($"SHORE PERF {id} {pass} median={frames[59]:F2} p95={frames[113]:F2} max={frames[119]:F2} over50={Array.FindAll(frames,x=>x>50).Length} peakMiB={peak/1048576f:F2}");
                }
                flying=false;
            }
            if(a[0]=="walk")
            {
                Time.captureFramerate=24;time=0;worldHours=hour;
                Place(P(2),F(5));pitch=F(6);zoom=desiredZoom=3.15f;
                for(int j=0;j<20;j++)yield return end;
                int frame=0;
                bool record=Array.IndexOf(Environment.GetCommandLineArgs(),"-shoreFilm")>=0;
                Directory.CreateDirectory(Path.Combine(dir,id));
                void Record(){if(record)Snap(id+"/"+frame.ToString("D5"),false);frame++;}
                walkingKeep=true;int n=7;bool ok=true;
                while(n<a.Length)
                {
                    string mode=a[n++];
                    if(mode=="sail"){
                        walkingKeep=false;keepAxis=Vector3.zero;
                        var origin=Here;float seconds=F(n++);float travel=F(n++);
                        Mount(2);
                        if(!Afloat){ok=false;break;}
                        for(int j=0;j<seconds*24 && Afloat;j++){
                            Drive(1,0,false,1f/24);yaw=heading;
                            yield return end;Record();}
                        var run=(Here-origin).magnitude;
                        Debug.Log($"SHORE SAIL {origin:F2} to {Here:F2} travel {run:F2}");
                        ok=Afloat && run>travel;
                        Dismount(true);walkingKeep=true;
                        if(!ok)break;
                        continue;
                    }
                    if(mode=="face"){
                        float bearing=F(n++),tilt=F(n++),length=F(n++);
                        keepAxis=Vector3.zero;
                        for(int j=0;j<length*24;j++){
                            yaw=MoveTowardsAngle(yaw,bearing,4);
                            pitch=MoveTowards(pitch,tilt,1.25f);
                            yield return end;Record();}
                        continue;
                    }
                    var dest=P(n);n+=3;
                    bool air=mode=="fly",dive=mode=="dive";
                    if(air){walkingKeep=false;progress.leaves|=32;flying=true;}
                    float best=10000;int stuck=0;
                    quickKeep=mode=="run";
                    for(int j=0;j<2500;j++)
                    {
                        var dir3=dest-Here;float rise=dir3.y;dir3.y=0;float distance=dir3.magnitude;
                        float error=distance+(air||dive?Abs(rise):0);
                        if(distance<(air?2.3f:dive?.75f:.32f) && (!(air||dive)||Abs(rise)<(air?3:1)))break;
                        if(error<best-.12f){best=error;stuck=0;}
                        if(++stuck>39 || j==2499){ok=false;break;}
                        if(distance>.6f)yaw=MoveTowardsAngle(yaw,Atan2(dir3.x,dir3.z)*Rad2Deg,4.7f);
                        keepAxis=distance>.32f?dir3.normalized:Vector3.zero;
                        if(air || dive)diveAxis=Abs(rise)<.65f?0:rise>0?1:-1;
                        if(air){Fly(Quaternion.Inverse(Yaw(yaw))*keepAxis,false,1f/24);
                            if(!flying){ok=false;break;}}
                        yield return end;Record();
                    }
                    Debug.Log($"SHORE LEG {id} {mode} at {Here:F2} to {dest:F2} swim={swimming} flight={flying} frames={frame}");
                    if(!ok)break;
                }
                check(ok,$"route {id} ended at {Here:F2} frames {frame}");
                walkingKeep=false;keepAxis=Vector3.zero;quickKeep=false;diveAxis=0;flying=false;
            }
        }
        Time.captureFramerate=0;Debug.Log("SHORE DONE stills "+count);
    }
}
