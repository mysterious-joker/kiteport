using System.Collections;
using System.IO;
using UnityEngine;
using static BayMesh;
using static BayIsland;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    internal Transform BreakfastOnCounter=>aurelia.BreakfastOnCounter;
    internal Vector3 PullEnd(int sign)=>aurelia.PullEnd(sign);
    sealed partial class BellTown
    {
        internal Transform BreakfastOnCounter=>openedBread;
        internal Vector3 PullEnd(int sign)=>morningPulls[sign>0?0:1].TransformPoint(V(0,0,.46f));
    }
}

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        // Read back the deformed forearm in world space, independently of
        // the shoulder solver. The origin is the centre of the palm mesh.
        internal Vector3 Palm(int sign)=>(sign<0?leftElbow:rightElbow).TransformPoint(V(sign*grip.x,grip.y,grip.z));
    }

    // End of the disposable street review only. Sample the normal schedule
    // and animation through production Update. No quest, pickup or save calls.
    IEnumerator DeliveryReview(System.Action<bool,string> check,string dir)
    {
        if(!testRun || !architectureCamera)yield break;
        var end=new WaitForEndOfFrame();
        var saved=Here;
        float clock=worldHours,angle=yaw,fov=eye.fieldOfView;
        var position=eye.transform.position;var look=eye.transform.rotation;
        bool visible=avatar.gameObject.activeSelf;
        var ada=townfolk[1];var board=bay.Breakfast;var cut=bay.BreakfastOnCounter;
        float maxDistance=0;
        void Hands()
        {
            var t=SmoothStep(0,1,InverseLerp(BreadReady,BreadLeft,Day));
            for(int side=-1;side<=1;side+=2)
            {
                var anchor=board.TransformPoint(V(side*.222f,.027f,-.052f-.038f*t));
                maxDistance=Max(maxDistance,Vector3.Distance(ada.Palm(side),anchor));
            }
        }
        void Lens(Vector3 from,Vector3 target,float field)
        {
            Place(V(from.x,4.16f,from.z),0);
            avatar.gameObject.SetActive(false);
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(target-from));
            eye.fieldOfView=field;
        }
        void Photo(string label)
        {
            var snap=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(dir,label+".png"),snap.EncodeToPNG());Destroy(snap);
            Debug.Log($"STREET {label} lens {eye.transform.position:F3} fov {eye.fieldOfView} time {Day:F4} Ada {ada.actor.position:F3} parcel {board.position:F3}");
        }
        try
        {
            // A three-quarter view from in front, off her walking line.
            var spot=BreadWalk(5.302f);
            Lens(spot+V(.74f,1.53f,1.497f),spot+V(0,1.318f,.27f),52);
            for(int i=0;i<20;i++){
                worldHours=5.302f-(20-i)/(30f*68);yield return end;
                Hands();
            }
            Photo("Ada");
            check(board.gameObject.activeInHierarchy && !cut.gameObject.activeInHierarchy &&
                (ada.actor.position-spot).sqrMagnitude<.0225f && maxDistance<.023f,
                $"Daybreak route and both palms on the board, max gap {maxDistance*1000:F1} mm");

            Lens(LinCounter+V(.455f,.631f,-1.64f),LinCounter+V(.246f,.367f,0),52);
            maxDistance=0;
            for(int i=0;i<37;i++){
                worldHours=5.716f-(37-i)/(30f*68);yield return end;
                if(i>=17)Hands();
            }
            Photo("Parcel");
            check(board.gameObject.activeInHierarchy && !cut.gameObject.activeInHierarchy && maxDistance<.03f &&
                Vector3.Distance(board.position,LinCounter)<.127f,
                $"Handing over the same loaf, max gap {maxDistance*1000:F1} mm");
            for(int i=0;i<6;i++){worldHours=6.17f;yield return end;}
            check(board.gameObject.activeInHierarchy && !cut.gameObject.activeInHierarchy &&
                Vector3.Distance(board.position,LinCounter)<.005f,"One wrapped loaf rests on Lin's counter");
            Lens(LinCounter+V(.733f,.444f,-.355f),LinCounter+V(-.036f,.051f,.045f),48);
            for(int i=0;i<8;i++){worldHours=12;yield return end;}
            Photo("Sliced");
            check(!board.gameObject.activeInHierarchy && cut.gameObject.activeInHierarchy &&
                Vector3.Distance(cut.position,LinCounter)<.005f,"At noon one sliced loaf replaces the parcel");

            Lens(V(6.59f,5.76f,-366.17f),V(8.03f,5.57f,-366.5f),53);
            for(int sign=1;sign>=-1;sign-=2)
            {
                maxDistance=0;
                for(int i=0;i<13;i++){
                    worldHours=(sign>0?18.391f:18.434f)-(13-i)/(30f*68);yield return end;
                    maxDistance=Max(maxDistance,Vector3.Distance(ada.Palm(sign),bay.PullEnd(sign)));
                }
                check(maxDistance<.026f,$"Ada's hand to moving shutter {sign}, max gap {maxDistance*1000:F1} mm");
            }
        }
        finally
        {
            worldHours=clock;Place(saved,angle);
            eye.transform.SetPositionAndRotation(position,look);eye.fieldOfView=fov;
            avatar.gameObject.SetActive(visible);
        }
    }
}
