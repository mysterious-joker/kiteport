using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // One ring buffer, one draw. Check the surface under each sole and
    // tyre separately. Leave the atlas or cross a bridge without drawing
    // a connecting line between unrelated stretches of ground.
    const int TraceLimit=144;
    readonly Vector3[] traceVertices=new Vector3[TraceLimit*4];
    readonly Vector4[] traceData=new Vector4[TraceLimit*4];
    Mesh imprints;
    MeshRenderer traces;
    Vector3 axleMark;
    int traceCount;
    float sole=1, wetBoots, lastMark=-30;
    bool dirtyMarks;

    void OpenTrail()
    {
        var obj=new GameObject("Windblown tracks");
        obj.transform.SetParent(bay.root,false);
        imprints=new Mesh{name="Tracks in sand and snow"};
        imprints.MarkDynamic();
        obj.AddComponent<MeshFilter>().sharedMesh=imprints;
        traces=obj.AddComponent<MeshRenderer>();
        traces.sharedMaterial=new Material(Resources.Load<Shader>("Impressions"));
        traces.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        int[] indices=new int[TraceLimit*6];
        for(int i=0;i<TraceLimit;i++)
        {
            int a=6*i,p=i*4;
            indices[a]=p;indices[a+1]=p+1;indices[a+2]=p+2;
            indices[a+3]=p;indices[a+4]=p+2;indices[a+5]=p+3;
        }
        imprints.vertices=traceVertices;
        imprints.triangles=indices;
    }
    static bool SoftBed(Vector3 p)
        =>p.y<1.62f || p.z>848 || p.x>295 && p.z> -370 || p.x< -1646 && p.z> -1100 && p.z< -30;
    void PrintAt(Vector3 p,Vector3 direction,int type,float length)
    {
        if(!GroundAt(p,out var h) || h.normal.y<.72f || h.point.y<.015f || Abs(h.point.y-p.y)>.39f)return;
        if(type!=1 && h.collider.name!="Continental shelf" && h.collider.name!="Trails and tidal flats" &&
            h.collider.name!="Fernwake shoreline transition")return;
        if(!imprints)OpenTrail();
        Vector3 centre=h.point+h.normal*.012f;
        Vector3 axis=Vector3.ProjectOnPlane(direction,h.normal).normalized;
        Vector3 across=Vector3.Cross(h.normal,axis)*(type==2?.172f:.115f);
        Vector3 along=axis*(length*.5f);
        int start=4*(traceCount++%TraceLimit);
        lastMark=Time.time;
        for(int j=0;j<4;j++)
        {
            float u=j<2?-1:1,v=(j==0 || j==3)?-1:1;
            traceVertices[start+j]=centre+across*u+along*v;
            traceData[start+j]=new Vector4(u,v,lastMark,type);
        }
        dirtyMarks=true;
    }
    void Footfall()
    {
        sole=-sole;
        if(wading || swimming || !SoftBed(Here) && time>wetBoots)return;
        var step=body.transform;
        PrintAt(Here+step.right*(.101f*sole),step.forward,time<wetBoots?1:0,.343f);
    }
    void WheelPrints()
    {
        var now=ride.position-ride.forward*car.axle;
        var span=now-axleMark;
        float distance=span.magnitude;
        if(distance<.46f)return;
        axleMark=now;
        if(distance>3.5f || now.y<.02f || !SoftBed(now))return;
        var centre=now-span*.5f;
        var width=ride.right*car.track;
        PrintAt(centre-width,span,2,distance+.024f);
        PrintAt(centre+width,span,2,distance+.024f);
    }
    void DrawTracks()
    {
        if(swimming || wading)wetBoots=time+6;
        if(!traces)return;
        traces.enabled=!Inside && Time.time-lastMark<20;
        if(!dirtyMarks)return;
        imprints.SetVertices(traceVertices);
        imprints.SetUVs(0,traceData);
        imprints.RecalculateBounds();
        dirtyMarks=false;
    }
}
