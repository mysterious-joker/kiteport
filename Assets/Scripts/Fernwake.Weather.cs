using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Transform precipitation;
    float storm,streetWet;
    void Weather(float dt)
    {
        if(precipitation==null)
        {
            var weather=new BayMesh();
            var gen=new System.Random(214);
            float Sample()=>(float)gen.NextDouble()*28;
            for(int i=0;i<1500;i++)
            {
                var p=V(Sample(),Sample(),Sample());
                int k=weather.Point(p,V(-1,-1,0),Color.white);
                weather.Point(p,V(1,-1,0),Color.white);
                weather.Point(p,V(1,1,0),Color.white);
                weather.Point(p,V(-1,1,0),Color.white);
                weather.Quad(k,k+1,k+2,k+3);
            }
            var mat=new Material(Resources.Load<Shader>("Spray"));
            mat.SetFloat("_Mode",2);
            precipitation=weather.Finish("Passing showers",transform,mat,false,false);
            precipitation.GetComponent<MeshFilter>().sharedMesh.bounds=new Bounds(Vector3.zero,Vector3.one*5000);
        }
        float interval=progress.leaves==CompleteBook?39:87;
        float eventTime=Repeat(time+interval-12,interval);
        if(eventTime<2.38f && daylight<.07f && storm<.3f && ReadLeaf(0))
        {
            float angle=Floor((time+interval-12)/interval)*2.4f;
            Shader.SetGlobalVector("_Afterfall",new Vector4(eventTime/2.38f,Sin(angle),Cos(angle),progress.leaves==CompleteBook?2:1));
        }
        else Shader.SetGlobalVector("_Afterfall",Vector4.zero);
        bool winter=Here.z>852;
        float pressure=Sin(.023f*time+.0023f*Here.z+.0013f*Here.x-1)+.24f*Cos(.1f*time);
        float shower=SmoothStep(0,1,InverseLerp(.45f,1,pressure));
        if(winter)shower=.48f+.52f*shower;
        else if(Here.x< -1300 && Here.z<0 && Here.z> -1100)shower=SmoothStep(0,1,1-Abs(Day-15.5f)/.32f);
        else if(Here.x>300 && Here.z> -500)shower=0;
        storm=MoveTowards(storm,shower,dt*.29f);
        streetWet=Max(storm,MoveTowards(streetWet,0,dt*.006f));
        float evening=SmoothStep(0,1,InverseLerp(17.48f,18.24f,Day))*(1-SmoothStep(0,1,InverseLerp(18.49f,19.34f,Day)));
        Shader.SetGlobalVector("_AureliaAir",new Vector4(streetWet,evening,Day,daylight));
        bool show=!BayIsland.DryVault(Here) && storm>.01f && Here.y> -1.6f && !(Abs(Here.x+740)<12 && Here.z>58 && Here.z<280);
        if(precipitation.gameObject.activeSelf!=show)precipitation.gameObject.SetActive(show);
        Shader.SetGlobalVector("_Storm",new Vector4(storm,winter?1:0,0,0));
        if(show)MaskRoofs();
        sun.intensity*=1-storm*.38f;
    }

    List<Bounds> roofs;
    readonly Vector4[] roofMin=new Vector4[12],roofMax=new Vector4[12];
    void MaskRoofs()
    {
        roofs??=bay.Shelters();
        int n=0;
        foreach(var roof in roofs)
        {
            if(roof.SqrDistance(eye.transform.position)>18*18)continue;
            roofMin[n]=roof.min; roofMax[n]=roof.max;
            if(++n==roofMin.Length)break;
        }
        Shader.SetGlobalFloat("_RoofCount",n);
        if(n==0)return;
        Shader.SetGlobalVectorArray("_RoofMin",roofMin);
        Shader.SetGlobalVectorArray("_RoofMax",roofMax);
    }
}

public sealed partial class BayIsland
{
    // Buildings have orthogonal plans. Cache their envelopes once, keeping
    // storms visible beyond the glass as the camera crosses a threshold.
    static Bounds Cover(Transform floor,float width,float height,float depth,float offset=0)
    {
        var d=floor.rotation*V(width,height,depth);
        return new Bounds(floor.TransformPoint(V(0,height*.5f,offset)),V(Abs(d.x),height+.8f,Abs(d.z)));
    }
    public List<Bounds> Shelters()
    {
        var list=new List<Bounds>();
        for(int i=0;i<9;i++)list.Add(i==7?Cover(shopFloor[i],15,6.8f,15):Cover(shopFloor[i],2*halfShop[i],3.72f,7));
        foreach(var lodge in SnowLodges)list.Add(Cover(lodge,16,5.3f,12));
        for(int i=0;i<2;i++)list.Add(new Bounds(ArcadeFront(i)+V(0,2.3f,-7.2f),V(14.65f,5.4f,14.44f)));
        var castle=Lionwind.Origin;
        list.Add(new Bounds(castle+V(0,8.7f,36),V(60,18,24)));
        // Only the strips below the signal stairs remain exposed at the top.
        list.Add(new Bounds(castle+V(0,26.9f,58),V(18,6.2f,18)));
        list.Add(new Bounds(castle+V(0,20.7f,36),V(40,6.8f,12)));
        list.Add(new Bounds(castle+V(0,19,28),V(59,3.4f,4)));
        list.Add(new Bounds(castle+V(0,-5.15f,18),V(65,10.3f,61)));
        list.Add(new Bounds(castle+V(0,5,-35),V(25,10,10)));
        foreach(int side in new[]{-1,1}){
            list.Add(new Bounds(castle+V(28*side,3,-2),V(20,6,44)));
            list.Add(new Bounds(castle+V(76*side,9,-59+8*side),V(12,18,12)));
        }
        aurelia.AppendRoofs(list);
        AppendWinterRoofs(list);
        AppendCoastRoofs(list);
        return list;
    }
    sealed partial class BellTown
    {
        public void AppendRoofs(List<Bounds> list)
        {
            foreach(var r in rooms)list.Add(Cover(r.frame,r.size.x*2,5.1f,r.size.y,r.size.y*.5f));
        }
    }
}
