using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine.Rendering;

// Import only at edit time. The player gets native skinned meshes and shared materials,
// without a runtime GLTF loader, any filesystem paths, or a dependency on Blender.
[ScriptedImporter(2,"neralrig")]
public sealed class AtelierImporter : ScriptedImporter
{
    const string ShaderPath="Assets/Resources/Atelier.shader";

    public override void OnImportAsset(AssetImportContext ctx)
    {
        ctx.DependsOnSourceAsset(ShaderPath);
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
        if(!shader)throw new InvalidDataException("Atelier shader missing");
        using var file=new BinaryReader(File.OpenRead(ctx.assetPath));
        int Count(int max)
        {
            int n=file.ReadInt32();
            if(n<0||n>max)throw new InvalidDataException("Invalid Atelier count "+n);
            return n;
        }
        Vector3 Point()=>new Vector3(file.ReadSingle(),file.ReadSingle(),file.ReadSingle());
        if(Encoding.ASCII.GetString(file.ReadBytes(4))!="NRL2")throw new InvalidDataException("Regenerate the Neral skin");
        var actor=new GameObject(Path.GetFileNameWithoutExtension(ctx.assetPath));
        var bones=new Transform[Count(64)];
        var bind=new Matrix4x4[bones.Length];
        for(int i=0;i<bones.Length;i++)
        {
            var name=Encoding.UTF8.GetString(file.ReadBytes(Count(96)));
            int parent=file.ReadInt32();
            var t=bones[i]=new GameObject(name).transform;
            t.SetParent(parent<0?actor.transform:bones[parent],false);
            t.position=Point();
            bind[i]=t.worldToLocalMatrix;
        }

        var maps=new byte[Count(32)][];
        for(int i=0;i<maps.Length;i++)maps[i]=file.ReadBytes(Count(32*1024*1024));
        var textures=new Dictionary<(int,bool),Texture2D>();
        var finishes=new Dictionary<(int,int,int),Material>();
        Texture2D Map(int i,bool linear)
        {
            if(textures.TryGetValue((i,linear),out var t))return t;
            t=new Texture2D(2,2,TextureFormat.RGBA32,true,linear);
            if(!t.LoadImage(maps[i]))throw new InvalidDataException("Cannot decode Atelier image "+i);
            t.name=actor.name+(linear?" Normal ":" Pigment ")+i;
            t.anisoLevel=4;t.filterMode=FilterMode.Trilinear;
            t.wrapMode=TextureWrapMode.Repeat;
            if(Mathf.IsPowerOfTwo(t.width) && Mathf.IsPowerOfTwo(t.height))
                EditorUtility.CompressTexture(t,TextureFormat.BC7,TextureCompressionQuality.Normal);
            t.Apply(false,true);
            textures.Add((i,linear),t);
            ctx.AddObjectToAsset(t.name,t);
            return t;
        }
        Material Finish()
        {
            int kind=Count(4),color=file.ReadInt32(),bump=file.ReadInt32();
            var key=(kind,color,bump);
            if(finishes.TryGetValue(key,out var existing))return existing;
            var mat=new Material(shader){name=actor.name+" finish "+kind+"."+color+"."+bump};
            if(color>=0)mat.SetTexture("_BaseMap",Map(color,false));
            if(bump>=0)mat.SetTexture("_BumpMap",Map(bump,true));
            mat.SetFloat("_Kind",kind);
            mat.SetFloat("_Roughness",kind switch {1=>.58f,2=>.49f,3=>.20f,4=>.29f,_=>.73f});
            mat.SetFloat("_Metallic",kind==4?.62f:0);
            finishes.Add(key,mat);
            ctx.AddObjectToAsset(mat.name,mat);
            return mat;
        }

        SkinnedMeshRenderer CreatePart(string name,bool facial)
        {
            int slots=Count(32);
            var mats=new Material[slots];
            var positions=new List<Vector3>();var normals=new List<Vector3>();var uv=new List<Vector2>();
            var colors=new List<Color32>();var weights=new List<BoneWeight>();
            var blink=new List<Vector3>();var speak=new List<Vector3>();var glance=new List<Vector3>();
            var indices=new int[slots][];
            for(int slot=0;slot<slots;slot++)
            {
                mats[slot]=Finish();
                int vertices=Count(1000000),corners=Count(3000000),start=positions.Count;
                for(int i=0;i<vertices;i++)
                {
                    positions.Add(Point());normals.Add(Point());uv.Add(new Vector2(file.ReadSingle(),file.ReadSingle()));
                    var tint=Point();colors.Add(new Color(tint.x,tint.y,tint.z,1));
                    int a=(int)file.ReadSingle(),b=(int)file.ReadSingle();
                    float t=file.ReadSingle();
                    if(t>.5f){(a,b)=(b,a);t=1-t;}
                    if(a<0||b<0||a>=bones.Length||b>=bones.Length||t<0||!float.IsFinite(t))
                        throw new InvalidDataException("Invalid skin binding in "+name);
                    weights.Add(new BoneWeight{boneIndex0=a,boneIndex1=b,weight0=1-t,weight1=t});
                    if(facial){blink.Add(Point());speak.Add(Point());glance.Add(Point());}
                }
                indices[slot]=new int[corners];
                for(int i=0;i<corners;i++)indices[slot][i]=start+Count(vertices-1);
            }
            var mesh=new Mesh{name=name,indexFormat=positions.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.SetVertices(positions);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetUVs(0,uv);
            mesh.bindposes=bind;mesh.boneWeights=weights.ToArray();
            mesh.subMeshCount=slots;
            for(int i=0;i<slots;i++)mesh.SetTriangles(indices[i],i,false);
            if(facial)
            {
                mesh.AddBlendShapeFrame("Blink",100,blink.ToArray(),null,null);
                mesh.AddBlendShapeFrame("Speech",100,speak.ToArray(),null,null);
                mesh.AddBlendShapeFrame("Look",100,glance.ToArray(),null,null);
            }
            mesh.RecalculateBounds();
            var child=new GameObject(name);
            child.transform.SetParent(actor.transform,false);
            var r=child.AddComponent<SkinnedMeshRenderer>();
            r.bones=bones;r.rootBone=actor.transform;r.sharedMesh=mesh;r.sharedMaterials=mats;
            r.quality=SkinQuality.Bone2;
            r.localBounds=new Bounds(Vector3.up*.5f,new Vector3(1.22f,1.12f,1.26f));
            r.shadowCastingMode=ShadowCastingMode.TwoSided;
            r.receiveShadows=true;
            ctx.AddObjectToAsset(name,mesh);
            return r;
        }
        var near=new Renderer[]{CreatePart("Costume",false),CreatePart("Expression",true)};
        var far=new Renderer[]{CreatePart("Distance costume",false),CreatePart("Distance expression",true)};
        if(file.BaseStream.Position!=file.BaseStream.Length)throw new InvalidDataException("Trailing data");
        var lod=actor.AddComponent<LODGroup>();
        lod.SetLODs(new[]{new LOD(.128f,near),new LOD(.005f,far)});
        lod.localReferencePoint=Vector3.up*.5f;lod.size=1.05f;
        ctx.AddObjectToAsset("Actor",actor);ctx.SetMainObject(actor);
    }
}
