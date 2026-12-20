using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Wave vector (radians/metre), amplitude and angular frequency. Use the
    // same phases for the three water components and the four hull samples.
    static Vector4 Swell(float x,float z,float amplitude)=>
        new(x,z,amplitude,Sqrt(9.81f*Sqrt(x*x+z*z)));
    static readonly Vector4[] SeaBands={
        Swell(.34f,.24f,.135f),Swell(-.27f,.64f,.062f),Swell(1.15f,.37f,.029f)
    };
    readonly Vector4[] courseTrack=new Vector4[32]; // x,z, strength and time of passage
    int trackCount;
    float seaTime,heel,trim,meanLevel,seaScale;
    bool backing;
    Material lagoonPaint;
    Mesh flatLagoon,swellGrid;
    Transform mainSheet,helm;

    // Keep a single uninterrupted ocean mesh. Only the patch near the boat
    // needs fine vertices. Outer rings reach beyond every possible camera.
    static Mesh SailingSurface()
    {
        const int dense=90;
        float[] bands={18.25f,18.55f,18.95f,19.45f,20.1f,21,22,23.5f,25,27,30,34,40,50,65,90,200,700,6500};
        int half=dense+bands.Length,n=half*2+1;
        float At(int i)=>Abs(i)<=dense?i*.2f:Sign(i)*bands[Abs(i)-dense-1];
        var points=new Vector3[n*n];
        var triangles=new int[(n-1)*(n-1)*6];
        int k=0;
        for(int z=0;z<n;z++)
        for(int x=0;x<n;x++)
        {
            int i=z*n+x;
            points[i]=V(At(x-half),0,At(z-half));
            if(x==0 || z==0)continue;
            triangles[k++]=i-n-1;triangles[k++]=i-1;triangles[k++]=i;
            triangles[k++]=i;triangles[k++]=i-n;triangles[k++]=i-n-1;
        }
        return new Mesh{name="Tangerine • local swell",vertices=points,triangles=triangles,
            bounds=new Bounds(Vector3.zero,V(13001,4,13001))};
    }

    void BeginSwell()
    {
        var surface=bay.oceanSurface;
        if(!swellGrid)
        {
            flatLagoon=surface.sharedMesh;
            swellGrid=SailingSurface();
            lagoonPaint=surface.GetComponent<MeshRenderer>().sharedMaterial;
            lagoonPaint.SetVectorArray("_SeaBands",SeaBands);
        }
        surface.sharedMesh=swellGrid;
        lagoonPaint.EnableKeyword("SAILING");
        trackCount=0;
        seaTime=0;
        trim=heel=meanLevel=0;
    }

    void EndSwell()
    {
        lagoonPaint.DisableKeyword("SAILING");
        bay.oceanSurface.sharedMesh=flatLagoon;
        bay.oceanSurface.transform.localPosition=Vector3.zero;
        trackCount=0;
    }

    float WaterAt(Vector3 p)
    {
        float y=0;
        foreach(var b in SeaBands)y+=b.z*Sin(p.x*b.x+p.z*b.y-seaTime*b.w);
        return y*seaScale;
    }

    void RecordCourse(Vector3 p,Vector3 ahead)
    {
        // Store a spatial trail, not one sample per render frame. Never drag
        // the entire wake around the pivot when the boat changes heading.
        float strength=SmoothStep(0,1,InverseLerp(.25f,11,Abs(mph)));
        var cut=p+ahead*(mph<0?-2.13f:2.47f);
        var point=new Vector4(cut.x,cut.z,strength,seaTime);
        while(trackCount>0 && seaTime-courseTrack[trackCount-1].w>3.65f)trackCount--;
        if(strength>0)
        {
            if(backing!=(mph<0))trackCount=0;
            backing=mph<0;
            if(trackCount<2 || Sqr(point.x-courseTrack[1].x)+Sqr(point.y-courseTrack[1].y)>.77f)
            {
                Array.Copy(courseTrack,0,courseTrack,1,Min(trackCount,courseTrack.Length-1));
                trackCount=Min(courseTrack.Length,trackCount+1);
            }
            courseTrack[0]=point;
        }
        lagoonPaint.SetInt("_TrackCount",trackCount);
        if(trackCount>1)lagoonPaint.SetVectorArray("_Track",courseTrack);
        lagoonPaint.SetVector("_Sail",new Vector4(p.x,p.z,seaTime,seaScale));
        lagoonPaint.SetVector("_Course",new Vector4(ahead.x,ahead.z,strength,Sign(mph)));
        static float Sqr(float value)=>value*value;
    }

    void FloatSloop(Vector3 pos,float dt)
    {
        seaTime+=dt;
        seaScale=(.78f+.56f*storm)*SmoothStep(0,1,seaTime/.85f);
        var bearing=Yaw(heading);
        Vector3 ahead=bearing*Vector3.forward,port=bearing*Vector3.left;
        float bow=WaterAt(pos+ahead*1.82f),stern=WaterAt(pos-ahead*1.82f);
        float left=WaterAt(pos+port*.83f),right=WaterAt(pos-port*.83f);
        float speed=Clamp01(Abs(mph)/16);
        // Sample across the waterplane and damp the short chop at speed.
        float ease=1-Exp(-dt*Lerp(10,6,speed));
        meanLevel=Lerp(meanLevel,(left+right+bow+stern)*.25f,ease);
        trim=Lerp(trim,Atan2(stern-bow,3.64f)*Rad2Deg-1.45f*speed,ease);
        heel=Lerp(heel,Atan2(right-left,1.66f)*Rad2Deg-speed*(2.2f+steering*6.4f),ease);
        pos.y=meanLevel+.038f*speed;
        var q=bearing*Quaternion.Euler(trim,0,heel);
        ride.SetPositionAndRotation(pos,q);
        mainSheet.localRotation=Yaw(-42+9*speed+steering*8+Sin(1.55f*seaTime)*1.6f);
        helm.localRotation=Quaternion.Euler(0,0,-steering*104);
        body.transform.SetPositionAndRotation(pos+q*V(-.48f,.322f,-1.51f),q);
        bay.oceanSurface.transform.position=V(Round(pos.x*5)*.2f,0,Round(pos.z*5)*.2f);
        RecordCourse(pos,ahead);
    }
}
