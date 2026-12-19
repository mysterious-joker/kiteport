using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using W=WinterVista;

public sealed partial class Fernwake
{
    bool recordPassages;
    string frames;
    int frameNo;

    void BeginPassage(string key)
    {
        recordPassages=testRun && Array.Exists(Environment.GetCommandLineArgs(),a=>a=="-bayWalkFilm" || key=="Pearl" && a=="-bayPearlFilm");
        if(!recordPassages)return;
        frames=Path.Combine(Application.temporaryCachePath,"KiteportChecks","Passages",key);
        Directory.CreateDirectory(frames);
        frameNo=0;
    }

    IEnumerator FilmFrame()
    {
        yield return new WaitForEndOfFrame();
        var image=ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(frames,frameNo++.ToString("D4")+".jpg"),image.EncodeToJPG(87));
        Destroy(image);
    }

    // Scripted controller input, never advance to an arbitrary ground sample.
    // Different strides accelerate this contact check and the optional review.
    IEnumerator CrossingOnFoot(List<Vector3> trail,Action<bool,string> check,string label,bool record)
    {
        int at=0,stopped=0;
        const float dt=1/30f;
        float distance=0;
        int ticks=0;
        for(int j=0;j<12400 && at<trail.Count;j++)
        {
            var delta=trail[at]-Here;delta.y=0;
            if(delta.magnitude<.47f){at++;continue;}
            yaw=LerpAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg,.125f);
            var last=Here;
            Move(delta.normalized,false,false,dt);
            float step=(Here-last).magnitude;
            distance+=step;ticks++;
            stopped=step<.004f?stopped+1:0;
            if(stopped>40)break;
            if(record && recordPassages && ticks%13==0)yield return FilmFrame();
            else if(j%660==0)yield return null;
        }
        check(at==trail.Count && !flying && !swimming,label+" on foot   "+at+"/"+trail.Count+
            "   "+RoundToInt(distance)+" m   "+RoundToInt(ticks*dt)+" s   "+Here);
    }

    IEnumerator CrossingSurvey(Action<bool,string> check)
    {
        var walk=new List<Vector3>{V(620,0,1256),V(660,0,1256),V(688,0,1249),V(727,0,1249)};
        for(int i=751;i<1191;i+=6)walk.Add(V(i,0,BayIsland.AlpineTurn(i)));
        walk.Add(V(1191,0,1410));
        walk.Add(W.Horn-V(0,0,2));
        Place(V(620,32.25f,1287),180);
        BeginPassage("Winter");
        zoom=desiredZoom=5.24f;pitch=3;
        yield return CrossingOnFoot(walk,check,"Throne to horn",true);
        if(recordPassages && (Here-W.Horn).sqrMagnitude<12)
        {
            for(int i=0;i<40;i++)
            {
                pitch=-26*Sin(i*PI/40);
                yield return FilmFrame();
            }
            yield return CrossingOnFoot(new List<Vector3>{W.Horn+V(0,0,-4.8f),W.Horn+V(-6,0,-4.8f),W.Sled+V(.1f,0,1.3f)},check,"Camp to runners",true);
            Interact();
            for(int j=0;j<1500 && Sledding;j++)
            {
                Move(Vector3.zero,false,false,1/30f);
                if(j%7==0)yield return FilmFrame();
            }
            if(Sledding)EndSled();
            pitch=9;
            var exit=new List<Vector3>{V(333,0,1436),V(315,0,1421),IceEdge,V(286,0,1461)};
            yield return CrossingOnFoot(exit,check,"Sled stop to instrument",true);
            for(int j=0;j<72;j++)
            {
                yaw+=5;pitch=-15*Sin(j*PI/72);
                yield return FilmFrame();
            }
        }
        walk.Reverse();
        Place(W.Horn-V(0,-.14f,2),180);
        walk.Add(V(620,0,1287));
        yield return CrossingOnFoot(walk,check,"Horn to throne",false);
        var track=new List<Vector3>();
        for(int i=350;i<=1170;i+=4)track.Add(W.Run(i));
        Place(W.Run(349)+Vector3.up*.14f,90);
        yield return CrossingOnFoot(track,check,"Lake trail uphill",false);
        track.Reverse();
        yield return CrossingOnFoot(track,check,"Lake trail downhill",false);
    }

    IEnumerator CoastPassage()
    {
        BeginPassage("Coast");
        var trail=RunSpline();
        Place(V(trail[0].x,5.18f,trail[0].z),180);
        worldHours=17.7f;pitch=1;zoom=desiredZoom=4.7f;
        int at=0;
        int stall=0;
        for(int j=0;j<6850 && at<trail.Count;j++)
        {
            var delta=trail[at]-Here;delta.y=0;
            if(delta.magnitude<1.16f){at++;continue;}
            yaw=LerpAngle(yaw,Atan2(delta.x,delta.z)*Rad2Deg,.21f);
            var last=Here;
            Move(delta.normalized,true,false,.048f);
            stall=(Here-last).sqrMagnitude<.0004f?stall+1:0;
            if(stall>142)break;
            if(j%12==0)yield return FilmFrame();
        }
        Debug.Log("Coastal recording reached stop "+at+" of "+trail.Count+"   "+Here);
    }
}
