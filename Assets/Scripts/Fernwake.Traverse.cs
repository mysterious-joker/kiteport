using UnityEngine;
using System.IO;
using System.Collections;
using UnityEngine.Profiling;
using static BayMesh;

public sealed partial class Fernwake
{
    // Matched paths for the 0.6.0 and 0.7.0 players. Includes crossing detail radii.
    IEnumerator Traverse()
    {
        hud=false;
        string folder=Path.Combine(Application.temporaryCachePath,"KiteportChecks","Traversal-"+Application.version);
        Directory.CreateDirectory(folder);
        void Photo(string name)
        {
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,name+".png"),frame.EncodeToPNG());
            Destroy(frame);
        }
        var vey=actors[8];
        worldHours=11.8f;storm=.22f;
        Place(vey.position+Vector3.back*3,0);
        for(int n=0;n<8;n++)yield return null;
        foreach(int a in new[]{0,45,85})
        {
            yield return null;
            var face=vey.Find("Coat/Portrait");
            Vector3 centre=(face?face.position:vey.position+Vector3.up*1.68f*vey.localScale.x)+Vector3.up*.05f;
            var forward=Yaw(a)*vey.forward;
            eye.transform.SetPositionAndRotation(centre+forward*1.14f,Quaternion.LookRotation(-forward));
            eye.fieldOfView=43;
            yield return new WaitForEndOfFrame();
            Photo("Face"+a);
        }
        eye.fieldOfView=56;
        var from=new[]{V(-1633,5.2f,-88),V(-1720,125,-830),V(620,34,1080),V(428,173,1330)};
        var to=new[]{V(-1633,5.2f,-687),V(-1050,125,-830),V(620,34,1260),V(955,173,1480)};
        for(int pass=0;pass<2;pass++)for(int j=0;j<from.Length;j++)
        {
            worldHours=j==1?17.65f:11.8f;storm=0;
            Vector3 diff=to[j]-from[j];
            Place(from[j],Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg);
            flying=true;pitch=(j%2==1)?28:4;
            var frames=new float[120];
            for(int i=-12;i<120;i++)
            {
                body.transform.position=Vector3.Lerp(from[j],to[j],Mathf.Max(i,0)/119f);
                yield return null;
                if(i>=0)frames[i]=Time.unscaledDeltaTime*1000;
            }
            System.Array.Sort(frames);
            Debug.Log($"TRAVERSE {pass} {j} {frames[59]:F1} {frames[113]:F1} {frames[119]:F1} {Profiler.GetTotalAllocatedMemoryLong()/1048576}");
            if(pass==1){yield return new WaitForEndOfFrame();Photo("Route"+j);}
        }
    }
}
