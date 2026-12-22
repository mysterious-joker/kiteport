using System;
using System.IO;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // Opt-in camera study using the real meshes, lighting, story poses and local settings.
    bool castCloseup;
    IEnumerator CastStudy(Action<bool,string> check,string folder)
    {
        if(!testRun)yield break;
        castCloseup=true;
        string output=Path.Combine(folder,"Cast"+Application.version);
        Directory.CreateDirectory(output);
        var end=new WaitForEndOfFrame();
        Time.captureFramerate=30;
        Show(Page.Explore);welcome=false;hud=false;architectureCamera=true;
        bool movie=Array.IndexOf(Environment.GetCommandLineArgs(),"-castMovie")>=0;
        void Capture(string label,bool jpg=false){
            var shot=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(output,label+(jpg?".jpg":".png")),jpg?shot.EncodeToJPG(95):shot.EncodeToPNG());
            Destroy(shot);
        }
        void Lens(Vector3 center,Vector3 direction,float distance,float fov){
            eye.fieldOfView=fov;
            eye.transform.SetPositionAndRotation(center+direction*distance,Quaternion.LookRotation(-direction));
        }
        foreach(int i in new[]{-1,8,5,7,9,2,3,4,6,10,11,12,13,14}){
            if(movie && i!=8 && i!=5)continue;
            bool player=i<0;
            var person=player?null:i<10?castRig[i]:townfolk[i-10];
            Transform who=player?body.transform:person.actor;
            var clock=i==7?19.75f:11.8f;
            time=2;worldHours=clock;storm=0;SetLight();
            Show(Page.Explore);
            if(player)Place(V(-1.7f,4.1f,-358),0);
            else Place(who.position+who.forward*2.4f,0);
            avatar.gameObject.SetActive(player);
            for(int j=0;j<16;j++){worldHours=clock;yield return end;}
            var dir=who.forward;
            var pivot=player?Here+Vector3.up*1.272f:who.Find("Coat/Portrait").position+Vector3.up*.018f;
            string label=player?"Explorer":(i<10?"Story":"Local")+i;
            if(movie){
                Directory.CreateDirectory(Path.Combine(output,label));
                encounter=i;Show(Page.Talk);
                Lens(pivot,dir,.85f,35);
                for(int tick=0;tick<122;tick++){
                    yield return end;
                    if(tick>=2)Capture($"{label}/{tick-2:D4}",true);
                }
                Show(Page.Explore);
                continue;
            }
            check(who.gameObject.activeInHierarchy,"visible "+label+" "+who.name);
            foreach(int angle in new[]{0,38,87,180}){
                if(i>=10 && angle>=87)continue;
                if(angle==180)Lens(who.position+Vector3.up*(player?.76f:i==8?.64f:.91f),
                    (Yaw(14)*dir+Vector3.up*.085f).normalized,i==8?2.48f:3,40);
                else Lens(pivot,Yaw(angle)*dir,.807f,32);
                worldHours=clock;
                yield return end;
                Debug.Log($"PORTRAIT {label} {angle} camera {eye.transform.position:F3} {eye.fieldOfView}");
                Capture(label+"-"+angle);
            }
            if(i==5 || i==8){
                encounter=i;Show(Page.Talk);
                Lens(pivot,dir,.85f,35);
                for(int j=0;j<26;j++)yield return end;
                Capture(label+"-speech");
                Show(Page.Explore);
            }
        }
    }
}
