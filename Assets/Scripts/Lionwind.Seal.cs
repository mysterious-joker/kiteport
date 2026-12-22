using System.IO;
using UnityEngine;
using static BayMesh;

internal sealed partial class Lionwind
{
    // Tools/Art/lionwind.py exports a single 1.52 m casting. Vertex colours
    // are sRGB bytes. BayMesh reserves alpha for foliage displacement.
    void MountSeal()
    {
        const string asset="LionwindSeal";
        var seal=Resources.Load<TextAsset>(asset);
        if(!seal){Debug.LogError("Missing "+asset);return;}
        using var input=new BinaryReader(new MemoryStream(seal.bytes));
        if(input.ReadUInt32()!=0x3146574c)throw new InvalidDataException(asset);
        int n=input.ReadUInt16(),faces=input.ReadUInt16();
        var mesh=new BayMesh();
        for(int i=0;i<n;i++)
        {
            var p=V(input.ReadInt16(),input.ReadInt16(),input.ReadInt16())/32767f;
            var normal=V(input.ReadSByte(),input.ReadSByte(),input.ReadSByte()).normalized;
            var color=new Color32(input.ReadByte(),input.ReadByte(),input.ReadByte(),0);
            mesh.Point(p,normal,color);
        }
        for(int i=0;i<faces;i++)mesh.Tri(input.ReadUInt16(),input.ReadUInt16(),input.ReadUInt16());
        var mount=mesh.Finish("Relay L • Bréval wind rose",root,paint,false,false);
        mount.localPosition=V(0,-6.6f,-.26f);
        var renderer=mount.GetComponent<Renderer>();
        renderer.enabled=false;
        details.Add((renderer,mount.localPosition,37*37));
        Resources.UnloadAsset(seal);
    }
}
