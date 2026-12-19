using System;
using System.Collections;
using UnityEngine;
using static BayMesh;

public sealed partial class Fernwake
{
    IEnumerator CoachChecks(Action<bool,string> expect,Func<string,IEnumerator> photo)
    {
        if(!ride||model!=1)yield break;
        var start=ride.position;var orientation=ride.rotation;
        float face=heading,view=yaw,tilt=pitch,day=worldHours,rain=storm;
        bool papaya=false;
        foreach(Color32 c in car.chassis.Find("Enamel and polished trim").GetComponent<MeshFilter>().sharedMesh.colors32)
            if(c.r==255 && c.g==116 && c.b==17){papaya=true;break;}
        expect(papaya,"papaya pigment on the exterior mesh");
        worldHours=15;storm=0;
        yield return photo("Papaya");
        if(RoadFloor(V(-950,5.16f,-557),out var shade,1))
        {
            StartDriveAt(shade.point,0,Yaw(0));
            yaw=heading-148;pitch=8;worldHours=16.32f;
            yield return photo("PapayaShade");
        }
        if(RoadFloor(V(-970,5.16f,-560),out var city,1))
        {
            StartDriveAt(city.point,90,Yaw(90));
            yaw=heading+153;pitch=5;
            worldHours=17.49f;storm=.97f;
            yield return photo("PapayaRain");
            worldHours=21;storm=0;
            yield return photo("PapayaCity");
        }
        StartDriveAt(start,face,orientation);
        yaw=view;pitch=tilt;worldHours=day;storm=rain;
    }

    IEnumerator RoyalChecks(Action<bool,string> expect,Func<string,IEnumerator> photo)
    {
        var actor=actors[8];var station=actor.position;var facing=actor.rotation;
        var start=Here;var stage=progress.leaves;
        bool locale=Words.Chinese,overlay=hud;
        float day=worldHours,rain=storm,fov=eye.fieldOfView,arm=desiredZoom,oldYaw=yaw,oldPitch=pitch;
        expect(Resources.Load<Shader>("Cameo").isSupported,"layered portrait shader");
        Show(Page.Explore);Place(station+V(-3.3f,.1f,0),90);
        hud=false;worldHours=11.8f;storm=.22f;pitch=0;zoom=desiredZoom=2.44f;
        for(int i=0;i<6;i++)yield return null;
        yield return photo("VeyStreet");
        var streetFace=eye.WorldToViewportPoint(actor.Find("Coat/Portrait").position);
        var explorerFace=eye.WorldToViewportPoint(Here+Vector3.up*1.25f);
        expect(streetFace.z>0 && Mathf.Abs(streetFace.x-explorerFace.x)>.085f,
            "Both characters visible before speaking "+streetFace+" "+explorerFace);
        Interact();
        expect(page==Page.Talk && encounter==8,"Vey greets returning visitor");
        if(page==Page.Talk && encounter==8)
        {
            Words.Set(false);
            for(int i=0;i<10;i++)yield return null;
            var head=actor.Find("Coat/Portrait");
            var target=eye.WorldToViewportPoint(head.position);
            expect(target.z>.2f && target.y>.57f && target.y<.87f && Mathf.Abs(target.x-.5f)<.1f,
                "Vey is framed above text "+target);
            yield return photo("Vey");
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-bayActing")>=0){
                string destination=System.IO.Path.Combine(Application.temporaryCachePath,"KiteportChecks","Dialogue");
                System.IO.Directory.CreateDirectory(destination);
                for(int j=0;j<144;j++){
                    if(j==72)Words.Set(true);
                    yield return new WaitForEndOfFrame();
                    var frame=ScreenCapture.CaptureScreenshotAsTexture();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(destination,j.ToString("D4")+".jpg"),frame.EncodeToJPG(92));
                    Destroy(frame);
                }
            }
            Words.Set(true);
            yield return photo("VeyCN");
            expect(progress.leaves==stage && page==Page.Talk && encounter==8,"portrait switch keeps quest progress");
            // Inspect exactly the same rig under the chapel lights. This
            // isolated lighting test never changes her playable station.
            Place(V(-14,4.16f,-308),0);
            actor.position=V(-14,4.14f,-305);
            worldHours=18.2f;storm=0;
            yield return null;yield return null;
            yield return photo("VeyWarm");
            expect(bay.InAureliaRoom(Here),"portrait in chapel interior");
        }
        Words.Set(locale);
        Show(Page.Explore);
        actor.SetPositionAndRotation(station,facing);
        Place(start,oldYaw);
        worldHours=day;storm=rain;eye.fieldOfView=fov;desiredZoom=zoom=arm;pitch=oldPitch;hud=overlay;
    }
}
