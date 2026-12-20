using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static BayIsland;

public sealed partial class Fernwake
{
    // Developer-only, fixed-rate visual inspection of the live town scene.
    // The production walkers, doors, lighting and water all run during each shot.
    IEnumerator TownReel(string folder)
    {
        if(!testRun)yield break;
        string output=Path.Combine(folder,"Town-"+Application.version);
        Directory.CreateDirectory(output);
        Show(Page.Explore);welcome=false;hud=false;Words.Set(true);
        Time.captureFramerate=24;
        architectureCamera=true;avatar.gameObject.SetActive(false);
        Place(V(-5,4.1f,-351),0);
        for(int i=0;i<Faces+2;i++)StreetTick(1/24f);
        var path=rounds.Find(p=>p.local && p.slot==0);
        for(int tick=0;tick<3500;tick++)
        {
            worldHours=9.05f+tick*.05f/68;
            path.Sample(worldHours*68);
            if(path.returning && path.current.z> -355.7f && path.heading.z>.9f)break;
        }
        for(int k=0;k<12;k++)yield return null;
        int count=0;
        var frame=new WaitForEndOfFrame();
        void Lens(Vector3 from,Vector3 target,float fov)
        {
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(target-from));
            eye.fieldOfView=fov;
        }
        for(int shot=0;shot<6;shot++)
        {
            if(shot==1)Place(V(1,4.1f,-324),0);
            if(shot==2)Place(Stacks(.32f,.05f,1.73f),270);
            if(shot==3)Place(Stacks(.1f,4.05f,12.79f),270);
            if(shot==4)Place(V(0,14.18f,-266),0);
            if(shot==5){worldHours=20.2f;Place(Stacks(0,.06f,6.42f),270);}
            avatar.gameObject.SetActive(false);SetLight();
            for(int k=0;k<6;k++)yield return null;
            int length=shot==0 || shot==2?96:84;
            for(int n=0;n<length;n++)
            {
                float u=SmoothStep(0,1,n/(length-1f));
                switch(shot)
                {
                    case 0:
                        Lens(path.current+V(1.42f-3.03f*u,1.33f,3.39f),path.current+V(0,1.03f,0),44);
                        break;
                    case 1:
                        Lens(V(2.41f-5.27f*u,6.04f+u*1.36f,-324.86f),V(0,6.01f,-318),56);
                        break;
                    case 2:
                        Lens(Stacks(-.77f+1.33f*u,1.79f+1.19f*u,1.06f+5.1f*u),Stacks(.16f,4.51f,12.71f),74);
                        break;
                    case 3:
                        if(n==12)bay.ShowReadersSky(true);
                        Lens(Stacks(-.56f+.94f*u,5.74f+.38f*u,10.4f-2.11f*u),Stacks(0,6.53f,14.51f),66);
                        break;
                    case 4:
                        Lens(V(-.63f+1.71f*u,16.22f+.15f*u,-269.27f+5.39f*u),V(.74f+1.13f*u,17.65f,-254.8f),68);
                        break;
                    case 5:
                        Lens(Stacks(4.86f-2.66f*u,5.93f+u*.7f,12.4f),Stacks(-.52f,4.67f,5.27f),74);
                        break;
                }
                yield return frame;
                var image=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(output,$"frame{count++:D4}.jpg"),image.EncodeToJPG(94));
                Destroy(image);
            }
        }
        Debug.Log("TOWN REEL "+count+" frames");
    }
}
