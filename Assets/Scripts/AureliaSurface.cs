using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

// Local atlas, in metres. RG encodes a positive-Y tangent normal; B is a
// multiplier on linear reflectance and A perceptual roughness. No sRGB import.
internal sealed class AureliaSurface : System.IDisposable
{
    const int N=512, Layers=8, Side=1536;
    readonly byte[] contact=new byte[Side*Side];
    // Five counter-height contact masks, each with a gutter for filtered sampling.
    readonly byte[] bench=new byte[512*1024];
    readonly Material paint, craft;
    static readonly Vector3[] counters={
        new(11.61f,5.15f,-365.83f),new(11.61f,5.15f,-350),new(11.61f,5.15f,-337),
        new(-11.61f,5.15f,-337),new(38.6f,5.21f,-319)};
    void CastOntoBench(Vector3 p)
    {
        int row=p.x>28?4:p.x<0?3:p.z< -357?0:p.z< -344?1:2;
        var delta=p-counters[row];
        if(delta.y<.004f||delta.y>.135f||Abs(delta.z)>2.12f||Abs(delta.x)>.68f)return;
        int x=RoundToInt(256+delta.z*110),y=RoundToInt(100+200*row+delta.x*110);
        int k=x+512*y;
        if(bench[k]>=202)return;
        for(int a=-7;a<=7;a++)
        for(int b=-7;b<=7;b++){
            int n=k+a+512*b;
            byte value=(byte)(216/(1+.085f*(a*a+b*b)+delta.y*6));
            if(bench[n]<value)bench[n]=value;
        }
    }
    public AureliaSurface(Material paint,Material craft)
    {
        this.paint=paint;this.craft=craft;
        var source=Resources.Load<TextAsset>("AureliaSurfaces");
        var maps=new Texture2DArray(N,N,Layers,TextureFormat.RGBA32,true,true){
            name="Aurelia • chisel, lathe and loom",filterMode=FilterMode.Trilinear,anisoLevel=4,wrapMode=TextureWrapMode.Repeat};
        var bytes=source.GetData<byte>();
        for(int i=0;i<Layers;i++)maps.SetPixelData(bytes,0,i,i*N*N*4);
        maps.Apply(true,true);
        Debug.Log($"AURELIA finish array {maps.graphicsFormat} {maps.width}x{maps.height}x{maps.depth} mips={maps.mipmapCount} oak={bytes[N*N*4]},{bytes[N*N*4+1]}");
        Shader.SetGlobalTexture("_AureliaMaps",maps);
        Resources.UnloadAsset(source);
        BayMesh.groundPrint=this;
    }

    // Capture contact patches during construction only, before close props
    // discard CPU vertices. Restrict the print to furniture feet and trunks.
    internal void Print(Transform root,Material material,List<Vector3> points)
    {
        if(material!=paint && material!=craft)return;
        var xform=root.localToWorldMatrix;
        int last=-1;
        foreach(var local in points){
            var p=xform.MultiplyPoint3x4(local);
            if(p.y>=5.154f && p.y<5.346f)CastOntoBench(p);
            if(p.y<4.184f || p.y>4.49f)continue;
            int x=RoundToInt((p.x+64)*12),y=RoundToInt((p.z+398)*12);
            if(x<5||y<5||x>=Side-5||y>=Side-5)continue;
            int k=x+y*Side;if(k==last||contact[k]>246)continue;
            last=k;
            for(int j=-4;j<=4;j++)
            for(int i=-4;i<=4;i++){
                int a=k+i+j*Side;
                byte val=(byte)(249/(1+.32f*(i*i+j*j)));
                if(contact[a]<val)contact[a]=val;
            }
        }
    }

    public void Dispose()
    {
        BayMesh.groundPrint=null;
        var occlusion=new Texture2D(Side,Side,TextureFormat.R8,true,true){
            name="Aurelia • static foot contact",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        occlusion.SetPixelData(contact,0);
        occlusion.Apply(true,true);
        Shader.SetGlobalTexture("_AureliaContact",occlusion);
        var benches=new Texture2D(512,1024,TextureFormat.R8,true,true){
            name="Aurelia • tools on counters",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        benches.SetPixelData(bench,0);
        benches.Apply(true,true);
        Shader.SetGlobalTexture("_Worktops",benches);
    }

    // Per facade, not per prop. Keep the physical window position when a
    // drawer, curtain or wheel moves in its own coordinate system.
    internal static void Bind(Transform room,Vector2 halfAndDepth,Material paint,Material craft)
    {
        if(halfAndDepth.x<=0)return;
        var prop=new MaterialPropertyBlock();
        var pos=room.position;var dir=room.forward;
        prop.SetVector("_StreetDoor",new Vector4(pos.x,pos.z,dir.x,dir.z));
        prop.SetVector("_RoomBox",new Vector4(halfAndDepth.x,halfAndDepth.y,pos.y,1));
        foreach(var r in room.GetComponentsInChildren<MeshRenderer>(true))
            if(r.sharedMaterial==paint || r.sharedMaterial==craft)r.SetPropertyBlock(prop);
    }
}
