using System;
using System.Collections;
using UnityEngine;
using static BayMesh;

public sealed partial class Fernwake
{
    IEnumerator VaultTrial(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        var home=Here;
        float face=yaw,angle=pitch,arm=desiredZoom,clock=worldHours;
        bool old=hud;
        hud=false;
        Show(Page.Explore);
        Place(V(620,7.15f,485),0);worldHours=11;pitch=6;zoom=desiredZoom=3;
        yield return photo("SunMarket");
        BeginPassage("Vault");
        for(int j=0;j<425 && Here.z<531;j++){Move(Vector3.forward,false,false,1/30f);if(recordPassages && j%5==0)yield return FilmFrame();}
        check(Here.y<0 && !swimming && !wading,"Dry descent into limestone "+Here);
        if(recordPassages)for(int i=0;i<56;i++){yaw=i*3.24f;pitch=6-i*.46f;yield return FilmFrame();}
        yaw=180;pitch=-20;cameraReady=false;
        yield return photo("BrightSlit");
        if(recordPassages)for(int i=0;i<56;i++){yaw=180+i*3.24f;pitch=-20+i*.64f;yield return FilmFrame();}
        yaw=0;pitch=16;cameraReady=false;
        for(int j=0;j<484 && Here.z<584;j++){Move(Vector3.forward,false,false,1/30f);if(recordPassages && j%5==0)yield return FilmFrame();}
        check(Here.z>583 && Here.y< -14 && !swimming && !wading,"Dry burial vault "+Here);
        pitch=0;cameraReady=false;
        yield return photo("Sarcophagus");
        Place(V(620,-14.86f,573.3f),-90);pitch=0;
        for(int j=0;j<231 && Here.x>592;j++)Move(Vector3.left,false,false,1/30f);
        check(Here.x<593 && !swimming,"Walk through side access to the cache "+Here);
        yield return photo("Linen");
        Place(V(632,-14.72f,574),85);pitch=0;
        yield return photo("Cells");
        Place(V(610,-14.84f,572.64f),180);
        bay.OpenSealDoor(ReadLeaf(1));Physics.SyncTransforms();
        for(int j=0;j<810 && Here.z>494;j++)Move(Vector3.back,false,false,1/30f);
        check(Here.z<495 && !swimming,"Guard passage back to daylight "+Here);
        Place(V(-490,-21.95f,181),0);
        swimming=true;swimAmount=1;pitch=0;diveAxis=0;
        BeginPassage("Pearl");
        for(int j=0;j<140 && Here.z<193;j++){Move(Vector3.forward,false,false,1/30f);if(recordPassages && j%5==0)yield return FilmFrame();}
        check(Here.z>192 && Here.z<195 && swimming,"Inside Iru’s home "+Here);
        yield return photo("PilotHome");
        if(recordPassages)for(int j=0;j<54;j++){yaw=j*3.35f;yield return FilmFrame();}
        yaw=180;cameraReady=false;
        yield return photo("PilotWindow");
        var lens=eye.transform.position;
        var pilot=actors[3].position;
        var offset=lens-pilot;
        check(offset.x*offset.x+offset.z*offset.z>1,"turn back towards south arch without clipping Iru "+lens);
        if(recordPassages){
            for(int j=0;j<72;j++){yaw=180+j*2.5f;yield return FilmFrame();}
        }
        for(int j=0;j<170 && Here.z<206;j++){Move(Vector3.forward,false,false,1/30f);if(recordPassages && j%5==0)yield return FilmFrame();}
        check(Here.z>205 && swimming,"Iru’s north arch "+Here);
        Place(V(-490,-21.98f,194.6f),0);swimming=true;pitch=0;
        diveAxis=1;
        for(int j=0;j<144 && Here.y< -6;j++)Move(Vector3.zero,false,false,1/30f);
        diveAxis=0;
        check(Here.y> -7 && swimming,"Ascend through the pilot’s gallery and roof "+Here);
        if(recordPassages && Array.IndexOf(Environment.GetCommandLineArgs(),"-bayWalkFilm")>=0)yield return CoastPassage();
        Place(home,face);worldHours=clock;hud=old;
        pitch=angle;zoom=desiredZoom=arm;
    }
}
