using System.Collections;
using System.IO;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    IEnumerator ReviewSailing(Action<bool,string> expect,Func<string,IEnumerator> photo,string folder)
    {
        float sky=worldHours,weatherNow=storm,lens=zoom;
        bool overlay=hud;
        hud=false;worldHours=15.4f;storm=0;
        var grid=swellGrid;
        expect(swimming && bay.oceanSurface.sharedMesh==flatLagoon &&
            !lagoonPaint.IsKeywordEnabled("SAILING"),"dismount restores swimmer and lagoon");
        Visit(4);Mount(2);
        expect(Afloat && trackCount==0 && grid==bay.oceanSurface.sharedMesh &&
            lagoonPaint.IsKeywordEnabled("SAILING"),"V reuses a clean wave grid");
        if(!Afloat)yield break;
        var start=ride.position;
        zoom=desiredZoom=5.55f;
        bool capture=Array.IndexOf(Environment.GetCommandLineArgs(),"-baySail")>=0;
        string frames=Path.Combine(folder,"Sailing");
        if(capture)Directory.CreateDirectory(frames);
        float low=1,high=-1;
        const float dt=1/30f;
        for(int i=0;i<345;i++)
        {
            Drive(i<165?1:0,i>=86 && i<126?.56f:0,i>=165,dt);
            float y=ride.position.y;low=Min(low,y);high=Max(high,y);
            yaw=heading+Lerp(54,-58,SmoothStep(0,1,i/232f));
            pitch=Lerp(10,29,SmoothStep(0,1,i/176f));
            zoom=desiredZoom=Lerp(5.55f,9.8f,SmoothStep(0,1,(i-56)/123f));
            if(i==0)cameraReady=false;
            Follow(dt);
            if(i==0)yield return photo("Tangerine");
            if(i==109)
            {
                expect(trackCount>8 && Abs(mph)>11 && Abs(steering)>.3f,"wake history on a powered turn");
                yield return photo("SailTurn");
            }
            if(i==160)yield return photo("SailWake");
            if(capture)
            {
                yield return new WaitForEndOfFrame();
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(frames,i.ToString("D4")+".jpg"),frame.EncodeToJPG(92));
                Destroy(frame);
            }
        }
        expect(high-low>.10f && high-low<.9f && (ride.position-start).magnitude>50 &&
            Abs(heading)>6,"hull moved, turned and sampled swell "+(high-low));
        expect(mph==0 && trackCount==0,"wake dissipates after stopping");
        yield return photo("SailStill");
        zoom=desiredZoom=4.4f;yaw=heading-117;pitch=9;cameraReady=false;yield return photo("SailBow");
        storm=1;pitch=-38;cameraReady=false;
        for(int j=0;j<50;j++)Drive(1,0,false,dt);
        Follow(dt);
        expect(eye.transform.position.y>.64f,"low sailing camera stays clear of storm crests");
        for(int j=0;j<96;j++)Drive(-1,0,false,dt);
        bool connected=backing && trackCount>2;
        for(int j=1;j<trackCount;j++)
        {
            var segment=courseTrack[j]-courseTrack[j-1];
            connected&=segment.x*segment.x+segment.y*segment.y<2.25f;
        }
        expect(connected && mph<0,"reversing never draws a wake through the boat");
        Dismount(true);
        expect(swimming && !Afloat && Abs(Here.y+.72f)<.15f && trackCount==0,"V returns to surface swimming");
        hud=overlay;worldHours=sky;storm=weatherNow;zoom=desiredZoom=lens;
    }
}
