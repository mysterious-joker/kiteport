using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    IEnumerator PortraitTrial(System.Action<bool,string> check,System.Func<string,IEnumerator> photo)
    {
        if(!testRun)yield break;
        var original=Here;
        var saved=progress;
        float arm=desiredZoom,heading=yaw,angle=pitch,fov=eye.fieldOfView,clock=worldHours,weatherNow=storm;
        bool oldHud=hud,oldFlight=flying;
        progress=JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(saved));
        Show(Page.Explore);
        hud=false;
        worldHours=11.8f;storm=.22f;
        var hold=new WaitForEndOfFrame();
        void Snap(string name)
        {
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            var output=Path.Combine(Application.temporaryCachePath,"KiteportChecks");
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,name+".png"),frame.EncodeToPNG());
            Destroy(frame);
        }
        void Frame(Vector3 focus,Vector3 offset,float lens)
        {
            eye.transform.SetPositionAndRotation(focus+offset,Quaternion.LookRotation(-offset));
            eye.fieldOfView=lens;
        }
        var princess=actors[8];
        var head=princess.Find("Coat/Portrait");
        Place(princess.position+princess.forward*3,0);
        for(int i=0;i<4;i++)yield return null;
        check(head && head.position.y-princess.position.y<1.19f && head.position.y-princess.position.y>1,
            "Vey's child rig and portrait scale");
        for(int i=0;i<5;i++)
        {
            yield return null;
            castRig[8].Perform(.32f,i>0);
            head.Find("Gaze").localScale=Vector3.one;
            castRig[8].Smile(i==0?0:.88f,i==2?.87f:0);
            head.localRotation=i==3?Quaternion.Euler(-17,21,4):Quaternion.identity;
            Frame(head.position+Vector3.up*.05f,princess.forward*1.14f,43);
            if(i==4)Frame(princess.position+Vector3.up*.695f,Yaw(-15)*princess.forward*2.12f+Vector3.up*.23f,42);
            yield return hold;
            Snap(new[]{"VeyNeutral","VeySmile","VeySpeaking","VeyLook","VeyWinterCoat"}[i]);
        }
        foreach(int a in new[]{0,45,85})
        {
            yield return null;
            Frame(Here+Vector3.up*1.255f,Yaw(a)*body.transform.forward*1.14f,43);
            yield return hold;
            Snap("Explorer"+a);
        }
        foreach(int station in new[]{2,3,4,5,6,7,9})
        {
            var person=actors[station];
            Place(person.position+person.forward*3,0);
            for(int j=0;j<3;j++)yield return null;
            person.Find("Coat/Portrait/Gaze").localScale=Vector3.one;
            Frame(person.Find("Coat/Portrait").position+Vector3.up*.01f,Yaw(18)*person.forward*1.12f,43);
            yield return hold;
            Snap("Speaker"+station);
        }
        eye.fieldOfView=fov;
        Place(CatHome+V(1,0,-3),0);
        for(int j=0;j<4;j++)yield return null;
        SpiritTick(.05f);
        var cat=lanternCat;
        check(Resources.Load<Shader>("PawShade").isSupported,"Paw contact shader");
        check(cat && cat.actor==BayCreatureMotion.Actor.Cat,"A domestic tabby in Petalfall");
        // Sample the rendered pad bones on the arch, paving, garden, porch and staircase.
        float error=0;
        var perches=new[]{V(-403,11.97f,-798),V(-403,11.12f,-807),BayIsland.CatGarden,
            V(-464,9.08f,-844.8f),LanternPath[LanternPath.Length-1]+Vector3.up*.24f,V(507,BayIsland.IncenseHeight(507),-1160)};
        // Stop the approach stride first. A swinging paw is deliberately
        // clear of the ground for part of its step. Probe both phases.
        for(int frame=0;frame<6;frame++)cat.TrackCat(0,0,1/30f);
        foreach(var point in perches)
        {
            cat.transform.SetPositionAndRotation(point,Yaw(85));
            cat.TrackCat(0,0,0);
            cat.CatPose(time);
            error=Max(error,cat.PawError());
        }
        check(error<.018f,"Tabby paw height error across arch, garden, porch, steps: "+error.ToString("F4"));
        float raised=0;
        var slope=perches[1];
        for(int i=0;i<24;i++)
        {
            cat.transform.SetPositionAndRotation(slope+Vector3.forward*(i/30f),Quaternion.identity);
            cat.TrackCat(1,0,1/30f);cat.CatPose(time);
            raised=Max(raised,cat.PawError());
        }
        check(raised>.04f && raised<.055f,"Measured swing height on koi arch "+raised);
        for(int frame=0;frame<6;frame++)cat.TrackCat(0,0,1/30f);
        for(int i=0;i<5;i++)
        {
            yield return null;
            var p=i==0?CatHome:LanternPath[LanternPath.Length-1]+Vector3.up*.24f;
            cat.transform.SetPositionAndRotation(p,Yaw(166));
            // Restart the natural rest cycle after a stride, then sample
            // its poses at absolute offsets independent of frame timing.
            cat.TrackCat(1,0,.16f);
            cat.TrackCat(0,-8,i switch{0=>.16f,1=>2,2=>6,3=>13.7f, _=>20});
            cat.CatPose(time);
            if(i==3)check(cat.PadSpread()<.01f,"Yoru stretches with all paws on the same porch board");
            Frame(cat.transform.position+V(0,.22f,.015f),V(.91f,.208f,-.83f),35);
            yield return hold;
            Snap(new[]{"YoruDay","YoruPorch","YoruWashing","YoruStretch","YoruNap"}[i]);
        }

        const float dt=1/30f;
        eye.fieldOfView=fov;
        void Steps(float x,float zOffset=0,float height=0,float dir=90)
        {
            Place(V(x,BayIsland.IncenseHeight(x)+height,-1160+zOffset),dir);
            Physics.SyncTransforms();
        }
        void Rest()
        {
            for(int n=0;n<28;n++)Move(Vector3.zero,false,false,dt);
        }
        for(int i=0;i<4;i++)
        {
            int sign=(i&1)==0?1:-1;
            bool run=i>1;
            Steps(sign==1?285:820,i<2?0:3*sign,.08f,90*sign);
            float gap=0;
            for(int j=0;j<5800 && (sign>0?Here.x<820:Here.x>285.5f);j++)
            {
                Move(Vector3.right*sign,run,false,dt);
                gap=Max(gap,Abs(Here.y-BayIsland.IncenseHeight(Here.x)));
            }
            check((sign>0?Here.x>=820:Here.x<=285.5f) && gap<.22f,
                $"Incense Steps {(run?"run":"walk")} {(sign>0?"up":"down")} max error {gap:F3}m {Here}");
        }
        int crossed=0;
        for(int i=1;i<13;i++)
        {
            int sign=i%2==0?1:-1;
            Steps(285+i*41,8.5f*sign,.09f,sign==1?180:0);
            for(int j=0;j<64;j++)Move(Vector3.forward*-sign,false,false,dt);
            if(BayIsland.OnIncenseSteps(Here) && Abs(Here.z+1160)<1)crossed++;
        }
        check(crossed==12,"Side approaches via twelve landings "+crossed);
        Steps(551,0,8);
        descending=flying=true;
        for(int i=0;i<180 && flying;i++)Fly(Vector3.zero,false,dt);
        check(!flying && body.isGrounded && BayIsland.OnIncenseSteps(Here),"Land from flight on the seventh flight "+Here);
        float launch=Here.y,apex=launch;
        for(int j=0;j<46;j++)
        {
            Move(Vector3.right,false,j==0,dt);
            apex=Max(apex,Here.y);
        }
        Rest();
        check(apex>launch+1 && body.isGrounded && BayIsland.OnIncenseSteps(Here),"Jump onto the next steps "+Here);
        var mark=Here;
        for(int j=0;j<120;j++)Move(Vector3.zero,false,false,dt);
        check((Here-mark).magnitude<.08f,"Hold position between landings "+Here);
        Save();
        Place(original,heading);
        for(int j=0;j<7;j++)yield return null;
        ReadProgress();
        if(progress.onStair)Place(progress.stair,progress.stairYaw);
        Rest();
        check(progress.onStair && (mark-Here).magnitude<.11f && body.isGrounded && Abs(DeltaAngle(yaw,90))<1,
            "Resume at the same stair after leaving the area "+Here);
        pitch=-14;zoom=desiredZoom=4.78f;cameraReady=false;
        yield return photo("IncenseClimb");
        yaw=-90;pitch=26;cameraReady=false;
        yield return photo("IncenseValley");

        // Both wings rise a further 31 metres above the Court itself.
        foreach(int side in new[]{-1,1})
        {
            Place(V(1122,215.07f,-1160+75*side),90);
            for(int j=0;j<695 && Here.x<1193;j++)Move(Vector3.right,false,false,dt);
            Rest();
            check(Here.x>=1193 && Abs(Here.y-246)<.2f && body.isGrounded,"High court terrace "+side+" "+Here);
            for(int j=0;j<520 && Here.x>1122;j++)Move(Vector3.left,true,false,dt);
            Rest();
            check(Here.x<=1122 && Abs(Here.y-215)<.2f && body.isGrounded,"Descent from terrace "+side+" "+Here);
        }
        Place(V(-489,9,-784),0);
        yield return null;
        Frame(V(-489,10.13f,-781),V(.88f,.17f,-2.73f),44);
        yield return hold;
        Snap("PetalfallKeeper");
        progress=saved;
        Place(original,heading);
        worldHours=clock;storm=weatherNow;eye.fieldOfView=fov;
        hud=oldHud;zoom=desiredZoom=arm;pitch=angle;flying=oldFlight;
        cameraReady=false;Save();
    }
}
