using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        sealed class Ox
        {
            public Transform root,face,tail,body;
            public readonly Transform[] upper=new Transform[4],lower=new Transform[4];
            public readonly MeshFilter[] fur=new MeshFilter[3];
            public int lod=-1;
        }
        readonly Ox[] cattle=new Ox[7];
        readonly Mesh[,] wool=new Mesh[2,5];
        Transform herdEye;
        void PastureOx()
        {
            var data=Resources.Load<TextAsset>("SkyOx");
            using(var b=new System.IO.BinaryReader(new System.IO.MemoryStream(data.bytes))){
                for(int lod=0;lod<2;lod++)for(int part=0;part<5;part++){
                    int n=b.ReadInt32(),f=b.ReadInt32();
                    var cloth=new BayMesh{surface=FinishID.Linen};
                    Vector3 Point()=>V(b.ReadSingle(),b.ReadSingle(),b.ReadSingle());
                    for(int i=0;i<n;i++){
                        var v=Point();var normal=Point();
                        var color=new Color32(b.ReadByte(),b.ReadByte(),b.ReadByte(),b.ReadByte());
                        cloth.Point(v,normal,color,color.a/255f);
                    }
                    for(int i=0;i<f;i++)cloth.Tri(b.ReadUInt16(),b.ReadUInt16(),b.ReadUInt16());
                    var prototype=cloth.Scenery("Wool • shared",root,chisel);
                    wool[lod,part]=prototype.GetComponent<MeshFilter>().sharedMesh;
                    prototype.gameObject.SetActive(false);
                    Object.Destroy(prototype.gameObject);
                }
            }
            for(int i=0;i<cattle.Length;i++){
                var ox=cattle[i]=new Ox();
                var baseT=ox.root=new GameObject(i==6?"Mist carrier":"Cloud ox").transform;
                baseT.SetParent(root,false);
                baseT.localScale=Vector3.one*(i==6?11.6f:i==2?.635f:.86f+i*.041f);
                Transform Bone(string label,int part,Vector3 pivot){
                    var go=new GameObject(label);var t=go.transform;
                    t.SetParent(baseT,false);t.localPosition=pivot;
                    if(i!=6)go.layer=6;
                    var filter=go.AddComponent<MeshFilter>();filter.sharedMesh=wool[1,part];
                    if(part<3)ox.fur[part]=filter;
                    go.AddComponent<MeshRenderer>().sharedMaterial=chisel;
                    return t;
                }
                ox.body=Bone("Mantle",0,Vector3.zero);
                ox.face=Bone("Lunar horns",1,V(0,1.49f,1.18f));
                ox.tail=Bone("Switch",2,V(0,1.69f,-1.485f));
                var live=LivingBody.Attach(baseT,V(0,1.28f,-.022f),.712f,3.11f,2,i!=6);
                live.Add(V(0,1.43f,1.41f),.446f,1.33f,2);
                live.Add(V(0,1.76f,1.31f),.191f,2.14f,0);
                for(int j=0;j<4;j++){
                    ox.upper[j]=Bone("Haunch",3,Vector3.zero);
                    ox.lower[j]=Bone("Pastern",4,Vector3.zero);
                    live.Add(V(j%2==0?-.45f:.45f,.514f,j<2?-.97f:.81f),.154f,1.021f,1);
                }
            }
        }
        void Migrate(float t,float gust)
        {
            if(!herdEye && Camera.main)herdEye=Camera.main.transform;
            var camera=herdEye?herdEye.position:Vector3.zero;
            for(int i=0;i<cattle.Length;i++){
                var ox=cattle[i];
                bool elder=i==6;
                float a=t*.058f+i*PI/3;
                var forward=V(-12*Sin(a),0,6.5f*Cos(a));
                ox.root.SetPositionAndRotation(elder?V(1155,242,-1495):V(1075+12*Cos(a),246,-1432+6.5f*Sin(a)),elder?Yaw(-27):Quaternion.LookRotation(forward));
                float d2=(camera-ox.root.position).sqrMagnitude;
                int lod=d2<(elder?210*210:32*32)?0:1;
                if(lod!=ox.lod){
                    for(int k=0;k<3;k++)ox.fur[k].sharedMesh=wool[lod,k];
                    ox.lod=lod;
                }
                float cadence=t*.76f+i, speed=elder?0:forward.magnitude*.058f/ox.root.localScale.x;
                float shift=.033f*Sin(cadence*4*PI);
                ox.body.localPosition=Up(elder?.026f*Sin(.39f*t):shift);
                ox.body.localRotation=Quaternion.Euler(0,0,1.62f*Sin(cadence*PI*2));
                float dip=SmoothStep(0,1,Clamp01(.54f+.72f*Sin(.428f*t+1.69f*i)))*(1-gust);
                ox.face.localPosition=V(0,1.49f-.431f*dip+shift,1.18f+.095f*dip);
                ox.face.localRotation=Quaternion.Euler(43*dip-8.7f*gust,8*Cos(t*.68f+i),4*Sin(.46f*t+i));
                ox.tail.localRotation=Quaternion.Euler(0,0,21*Sin(1.79f*t+i)+gust*13);
                for(int j=0;j<4;j++){
                    float u=Repeat(cadence+(j%2)*.5f+(j<2?.18f:0),1);
                    float lift=Max(0,Sin((u-.61f)/.39f*PI));
                    if(u<.61f)lift=0;
                    float z=speed/.76f*(u<.61f?.305f-u:SmoothStep(-.305f,.305f,(u-.61f)/.39f));
                    var hip=V(j%2==0?-.45f:.45f,1+(elder?0:shift),j<2?-.97f:.8f);
                    var heel=hip+V(0,-hip.y+(elder?0:.141f*lift),z);
                    var knee=(hip+heel)*.5f+V(0,0,(j<2?-1:1)*(.053f+(elder?0:.154f*lift)));
                    void PlaceBone(Transform part,Vector3 first,Vector3 last){
                        part.localPosition=first;
                        part.localRotation=Quaternion.FromToRotation(Vector3.down,last-first);
                        part.localScale=V(1,Vector3.Distance(first,last)*2,1);
                    }
                    PlaceBone(ox.upper[j],hip,knee);
                    PlaceBone(ox.lower[j],knee,heel);
                }
            }
        }
    }
}
