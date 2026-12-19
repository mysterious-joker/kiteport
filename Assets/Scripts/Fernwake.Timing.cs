using System.Collections;
using UnityEngine;
using UnityEngine.Profiling;

public sealed partial class Fernwake
{
    IEnumerator Benchmark()
    {
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayTraverse")>=0)
        {
            yield return Traverse();
            Application.Quit(0);
            yield break;
        }
        for(int loop=0;loop<3;loop++)
        foreach(int port in new[]{0,6,8,2})
        {
            Visit(port);
            for(int i=0;i<14;i++)yield return null;
            float[] frames=new float[60];
            for(int i=0;i<frames.Length;i++)
            {
                yaw+=2;
                yield return null;
                frames[i]=Time.unscaledDeltaTime*1000;
            }
            System.Array.Sort(frames);
            Debug.Log($"ROUTE {loop} {port} {frames[29]:F1} {frames[56]:F1} {frames[59]:F1} {Profiler.GetTotalAllocatedMemoryLong()/1048576}");
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayWalk")>=0)
            yield return TownWalk((ok,msg)=>Debug.Log((ok?"WALK PASS ":"WALK FAIL ")+msg),null,true);
        Application.Quit(0);
    }
}
