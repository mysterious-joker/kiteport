using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// IDs are stable in AureliaSurface.hlsl. Existing islands keep the original vertex layout.
public enum FinishID { Auto, Oak, Stone, Plaster, Brass, Porcelain, Linen, Slate, Leaf, Bread, Paper, Iron, Glow, Paving, Leather, Copper, Soil, Water }

// A color-painted mesh per scenery batch, rather than an object per leaf or brick.
public sealed class BayMesh
{
    internal static AureliaSurface groundPrint;
    readonly List<Vector3> positions = new(), normals = new();
    readonly List<Color32> colors = new();
    readonly List<int> indices = new();
    // Optional meter coordinates travel with each board, even on a swinging shutter.
    List<Vector4> chart, tangents;
    public FinishID surface;
    Vector3 boardAxis;
    void FinishPoint(Vector2 uv,Vector3 tangent)
    {
        if(chart==null){
            chart=new List<Vector4>(positions.Count+64);
            tangents=new List<Vector4>(positions.Count+64);
            for(int j=1;j<positions.Count;j++){chart.Add(Vector4.zero);tangents.Add(new Vector4(1,0,0,1));}
        }
        chart.Add(new Vector4(uv.x,uv.y,(int)surface,1));
        tangents.Add(new Vector4(tangent.x,tangent.y,tangent.z,1));
    }
    public int Point(Vector3 pos,Vector3 normal,Color color,Vector2 uvInMeters,Vector3 tangent,float sway=0)
    {
        color.a=sway;
        positions.Add(pos);colors.Add(color);normals.Add(normal);
        FinishPoint(uvInMeters,tangent.normalized);
        return positions.Count-1;
    }

    public static Color C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
    public static Vector3 Ring(float angle) => new(Sin(angle), 0, Cos(angle));
    public static Vector3 V(float x, float y, float z) => new(x,y,z);
    public static Quaternion Yaw(float angle) => Quaternion.Euler(0,angle,0);

    public int Point(Vector3 pos, Vector3 normal, Color color, float sway = 0)
    {
        color.a = sway;
        positions.Add(pos);
        colors.Add(color);
        normals.Add(normal);
        if(surface!=FinishID.Auto){
            var u=boardAxis-normal*Vector3.Dot(boardAxis,normal);
            if(u.sqrMagnitude<.00001f)u=Vector3.Cross(Abs(normal.y)>.92f?Vector3.forward:Vector3.up,normal);
            u.Normalize();
            FinishPoint(new Vector2(Vector3.Dot(pos,u),Vector3.Dot(pos,Vector3.Cross(normal,u))),u);
        }
        else if(chart!=null){chart.Add(Vector4.zero);tangents.Add(new Vector4(1,0,0,1));}
        return positions.Count-1;
    }

    public void Tri(int a, int b, int c)
    {
        indices.Add(a); indices.Add(b); indices.Add(c);
    }

    public void Quad(int a,int b,int c,int d)
    {
        Tri(a,b,c); Tri(a,c,d);
    }

    public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d, Color col)
    {
        Vector3 n = Vector3.Cross(b-a,c-a).normalized;
        int k = Point(a,n,col);
        Point(b,n,col); Point(c,n,col); Point(d,n,col);
        Quad(k,k+1,k+2,k+3);
    }

    public void Box(Vector3 p, Vector3 size, Color col, Quaternion rot = default)
    {
        if (rot.Equals(default(Quaternion))) rot = Quaternion.identity;
        Vector3 a = rot * Vector3.right * (size.x*.5f);
        Vector3 b = rot * Vector3.up * (size.y*.5f);
        Vector3 c = rot * Vector3.forward * (size.z*.5f);
        void Pair(Vector3 x,Vector3 y,Vector3 z)
        {
            Face(p+z-x-y,p+z+x-y,p+z+x+y,p+z-x+y,col);
            Face(p-z+x-y,p-z-x-y,p-z-x+y,p-z+x+y,col);
        }
        if(surface!=FinishID.Auto)boardAxis=(size.x>=size.y && size.x>=size.z?a:size.y>size.z?b:c).normalized;
        Pair(a,b,c); Pair(b,c,a); Pair(c,a,b);
        boardAxis=Vector3.zero;
    }

    public void Pole(Vector3 a,Vector3 b, float r, float top, Color col,int segments = 9, Color? tip = null)
    {
        Vector3 axis = (b-a).normalized;
        Vector3 x = Vector3.Cross(axis, Abs(axis.y)>.95f ? Vector3.forward : Vector3.up).normalized;
        Vector3 z = Vector3.Cross(axis,x);
        if(surface!=FinishID.Auto){
            // A seam with a repeated vertex keeps grain continuous around a post.
            float length=Vector3.Distance(a,b);
            int start=positions.Count;
            for(int i=0;i<=segments;i++){
                float t=2*PI*i/segments,across=t*(r+top)*.5f;
                var n=x*Cos(t)+z*Sin(t);
                var along=(axis*length+n*(top-r)).normalized;
                var norm=(n*length+axis*(r-top)).normalized;
                Point(a+n*r,norm,col*.91f,new Vector2(0,-across),along);
                Point(b+n*top,norm,tip??col,new Vector2(length,-across),along);
                if(i>0){int j=start+i*2;Quad(j-2,j,j+1,j-1);}
            }
            int cap=positions.Count;
            for(int i=0;i<segments;i++){
                float t=2*PI*i/segments;
                var n=x*Cos(t)+z*Sin(t);
                Point(a+n*r,-axis,col*.91f);Point(b+n*top,axis,tip??col);
                if(i>1){Tri(cap,cap+2*i,cap+2*i-2);Tri(cap+1,cap+2*i-1,cap+2*i+1);}
            }
            return;
        }
        int k = positions.Count;
        for(int i=0;i<segments;i++)
        {
            float theta=2*PI*i/segments;
            Vector3 n=x*Cos(theta)+z*Sin(theta);
            Vector3 norm = (n + axis*((r-top)/Max(.0001f,(b-a).magnitude))).normalized;
            Point(a+n*r,norm,col*.91f); Point(b+n*top,norm,tip ?? col);
        }
        for(int i=0;i<segments;i++)
        {
            int j=k+2*i, m=k+2*((i+1)%segments);
            Quad(j,m,m+1,j+1);
            if(i>0 && i<segments-1) { Tri(k,m,j); Tri(k+1,j+1,m+1); }
        }
    }

    public void Oval(Vector3 center, Vector3 radius, Color col, int n=10, int rows=6, float lump=0, float wind=0)
    {
        int k=positions.Count;
        for (int j=0;j<=rows;j++)
        {
            float phi=PI*(j/(float)rows-.5f), y=Sin(phi);
            for(int i=0;i<n;i++)
            {
                Vector3 dir = Ring(2*PI*i/n + (j%2)*.17f)*Cos(phi) + Vector3.up*y;
                float mult=1+lump*Sin(i*53.3f+j*23.9f+center.x*3.4f)*Cos(phi);
                var normal=V(dir.x/radius.x,dir.y/radius.y,dir.z/radius.z).normalized;
                Point(center+Vector3.Scale(radius,dir)*mult,normal,col*(.91f+.105f*y),wind);
                if(j==0) continue;
                int a=k+(j-1)*n+i,b=k+(j-1)*n+(i+1)%n;
                Quad(a,b,b+n,a+n);
            }
        }
    }

    // Opt-in only. The depth soundings, build plots and presence checks
    // inspect colliders on the CPU. Only discard decorative copies.
    internal Transform Scenery(string name,Transform parent,Material mat,bool solid=false,bool shadows=true)
    {
        var t=Finish(name,parent,mat,solid,shadows);
        if(!solid)t.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
        return t;
    }

    public Transform Finish(string name, Transform root, Material mat, bool solid=false, bool shadows=true)
    {
        groundPrint?.Print(root,mat,positions);
        var mesh = new Mesh { name = name, indexFormat = positions.Count>65534 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(positions); mesh.SetNormals(normals); mesh.SetColors(colors);
        if(chart!=null){mesh.SetUVs(0,chart);mesh.SetTangents(tangents);}
        mesh.SetTriangles(indices,0);
        var obj=new GameObject(name);
        obj.transform.SetParent(root,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=mat;
        if(!shadows) renderer.shadowCastingMode=ShadowCastingMode.Off;
        if(solid) obj.AddComponent<MeshCollider>().sharedMesh=mesh;
        return obj.transform;
    }
}
