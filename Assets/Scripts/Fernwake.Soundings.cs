using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    bool Reel=>System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-bayReel")>=0;
    IEnumerator PlayStudy(System.Func<string,IEnumerator> photo,bool premiere=false)
    {
        float[] marks=film==LessonCut?new[]{2f,4,6,9.1f,13.8f,17.5f}:film==ReturnCut?
            new[]{1.1f,9.5f,13.87f,15.04f,20}:new[]{2.9f,10.8f,23.5f,28,31.85f,33.35f,34,37.6f,42,49,54,59,65,71,76,81.6f,83.5f,86.6f,90.7f,94.2f,98,101,105,107.9f};
        string prefix=film==LessonCut?"Maple":film==ReturnCut?"Shore":"Birth";
        int index=0;
        bool show=Reel && (film!=Prologue || premiere);
        BayMixCheck monitor=null;
        int below=0,blocked=0;
        float low=1000;
        int last=-1;
        for(float t=0;t<Duration;t+=show?Min(.12f,Time.unscaledDeltaTime):.033333f)
        {
            ProjectFilm(t);
            if(show && premiere && !monitor && t>46.7f)monitor=eye.gameObject.AddComponent<BayMixCheck>();
            if(film==Prologue && !night.gameObject.activeSelf)
            {
                var p=eye.transform.position;
                float distance=p.y-BayIsland.Height(p.x,p.z);
                low=Min(low,distance);
                if(distance<0)below++;
                if(t<100 && Physics.CheckSphere(p,.13f,WorldMask,QueryTriggerInteraction.Ignore))
                {
                    if(last!=(int)t)Debug.LogWarning("BAY SHOT check "+t+" at "+p);
                    last=(int)t;
                    blocked++;
                }
            }
            if(index<marks.Length && t>=marks[index])
            {
                ++index;
                if(!premiere && film==Prologue && Reel)continue;
                yield return photo(prefix+index.ToString("00"));
            }
            else if(show)yield return null;
        }
        if(monitor)
        {
            monitor.Finish(System.IO.Path.Combine(Application.temporaryCachePath,"KiteportChecks","Overture.wav"));
            Destroy(monitor);
        }
        if(film==Prologue)Debug.Log("BAY SHOT below ground "+below+", near occluders "+blocked+", min clearance "+low);
        ProjectFilm(Duration);
    }
    IEnumerator Soundings(System.Action<bool,string> expect,System.Func<string,IEnumerator> photo)
    {
        // Use actual referenced triangle vertices so unused points in the
        // coarse grid can't make the seam test pass by accident.
        var connected=new HashSet<Vector3>();
        var border=new List<Vector3>();
        int strips=0,faces=0,inverted=0;
        var points=new List<Vector3>();
        var tris=new List<int>();
        foreach(var c in bay.root.GetComponentsInChildren<MeshCollider>())
        {
            bool strip=c.name=="Fernwake shoreline transition";
            if(!strip && c.name!="Trails and tidal flats" && c.name!="Continental shelf")continue;
            if(!c.bounds.Intersects(new Bounds(Vector3.zero,V(380,1000,380))))continue;
            c.sharedMesh.GetVertices(points);
            c.sharedMesh.GetTriangles(tris,0);
            if(strip)
            {
                strips++;border.AddRange(points);
                for(int i=0;i<tris.Count;i+=3)
                {
                    Vector3 a=points[tris[i]],b=points[tris[i+1]],d=points[tris[i+2]];
                    if(Vector3.Cross(b-a,d-a).y<=0)inverted++;
                    faces++;
                }
            }
            else foreach(int i in tris)connected.Add(points[i]);
        }
        int missing=0;
        foreach(var p in border)if(!connected.Contains(p))missing++;
        expect(missing==0 && strips==4 && faces==2160 && inverted==0,
            $"shared edges of all {strips} transition strips, {faces} faces, {missing} unmatched vertices and {inverted} inverted");
        bool roads=false;
        foreach(var c in bay.root.GetComponentsInChildren<MeshCollider>())
        {
            if(c.name!="Meridian • six boulevards")continue;
            c.sharedMesh.GetVertices(points);
            c.sharedMesh.GetTriangles(tris,0);
            float longest=0;
            for(int i=0;i<tris.Count;i+=3)
            for(int j=0;j<3;j++)
                longest=Max(longest,Vector3.Distance(points[tris[i+j]],points[tris[i+(j+1)%3]]));
            roads=longest>100 && longest<150;
        }
        expect(roads,"no oversized triangles in Meridian asphalt");
        int rays=0,lost=0;
        for(int i=-10;i<=10;i++)
        for(int k=0;k<107;k++)
        for(int axis=0;axis<2;axis++)
        for(int side=-1;side<=1;side+=2)
        {
            float cut=184*i+side*.017f,along=-1998+k*37.693f;
            var p=axis==0?V(cut,898,along):V(along,898,cut);
            if(!Physics.Raycast(p,Vector3.down,1200,1<<3,QueryTriggerInteraction.Ignore))lost++;
            rays++;
        }
        expect(lost==0,$"{lost} holes in {rays} vertical probes beside tile boundaries");
        Place(V(-174,5.04f,-11),-90);
        worldHours=13;pitch=12;cameraReady=false;zoom=desiredZoom=4;
        for(int i=0;i<158;i++)body.Move(V(-.123f,-.085f,0));
        expect(Here.x< -191 && Here.y>4,"walk from shore to shelf "+Here);
        yield return photo("WestJoin");
        Place(V(197,5.05f,-14),-103);ToggleLift();
        diveAxis=1;
        for(int i=0;i<29;i++)Fly(Vector3.forward,false,1/30f);
        diveAxis=0;pitch=31;cameraReady=false;zoom=desiredZoom=9;
        yield return photo("EastJoin");
        expect(Here.x<184 && flying,"fly over opposing join "+Here);
        Place(V(-490,-.87f,158),0);swimming=true;
        ToggleLift();
        diveAxis=1;
        for(int k=0;k<45;k++)Fly(Vector3.forward,true,1/30f);
        expect(flying && Here.y>19 && !swimming,"take off from surface "+Here);
        diveAxis=0;ToggleLift();
        for(int k=0;k<150 && flying;k++)Fly(Vector3.zero,false,1/30f);
        expect(swimming && !flying,"land in the strait "+Here);
        Place(BayIsland.Spawn,0);
        flightBlend=0;pitch=3;zoom=desiredZoom=4.35f;Follow(.1f);
        avatar.Pose(0,true,.0333f);
        var home=Here;
        Notes();
        TurnNotes(2);
        for(float t=0;t<.35f;t+=Time.unscaledDeltaTime)yield return null;
        yield return photo("Survey");
        TurnNotes(1);exhibits=true;
        for(float t=0;t<.35f;t+=Time.unscaledDeltaTime)yield return null;
        yield return photo("Rubbings");
        TurnNotes(5);
        BeginFilm(LessonCut);
        ProjectFilm(10);
        EndFilm();
        expect((Here-home).sqrMagnitude<.01f && !flying && page==Page.Explore,"skip a lesson replay without moving the player");
        BeginFilm(Prologue);
        ProjectFilm(31);
        expect(!bind.gameObject.activeSelf && !beam.gameObject.activeSelf,"no visible source at first light");
        EndFilm();
        expect(progress.watched && eye.cullingMask==savedLayers && !night.gameObject.activeSelf,"skip opening and restore camera");
        var saved=JsonUtility.ToJson(progress);
        BeginFilm(Prologue);
        yield return PlayStudy(photo);
        expect(film==0 && JsonUtility.ToJson(progress)==saved && (Here-home).sqrMagnitude<.01f,
            "opening replay hands back control with choices, time and position intact");

        // This is still the disposable test slot. Recreate the old JSON
        // schema and load it through exactly the same path used at launch.
        string legacy="{\"version\":2,\"coins\":67,\"dayNumber\":8,\"hour\":15.5,"+
            "\"leaves\":63,\"liftLesson\":true,\"windGate\":3,\"currentGate\":3,"+
            "\"home\":[{\"id\":5,\"kind\":0,\"position\":{\"x\":13,\"y\":6.5,\"z\":-32}}]}";
        File.WriteAllText(saveFile,legacy);
        ReadProgress();
        expect(!progress.watched && snapshotPending && HaveFlight && LeafCount==6,"load 0.4 flight save before first viewing");
        if(saveFile==null)yield break;
        worldHours=progress.hour+(progress.dayNumber-1)*24;
        BeginFilm(Prologue);EndFilm();
        Save();ReadProgress();
        expect(progress.watched && progress.coins==5444 && DayNumber==8 && progress.hour==15.5f &&
            progress.windGate==3 && progress.currentGate==3 && HaveFlight && progress.home.Count==1 &&
            progress.home[0].id==5,"skip first viewing and keep travel, inventory and home");
        string backup=saveFile+".pre-0.5";
        expect(File.Exists(backup) && File.ReadAllText(backup)==legacy,"retain original save byte for byte across two writes");
        if(File.Exists(backup))File.Delete(backup);
        string previous=saveFile+".pre-0.6";
        expect(File.Exists(previous) && File.ReadAllText(previous)==legacy,"0.6 migration preserves original");
        if(File.Exists(previous))File.Delete(previous);
        expect(File.ReadAllText(saveFile+".pre-0.7")==legacy,"0.7 archive contains unchanged legacy bytes");
        File.Delete(saveFile+".pre-0.7");
    }
}
