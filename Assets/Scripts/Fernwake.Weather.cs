using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Transform precipitation;
    float storm;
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
        if(eventTime<2.38f && !Inside && daylight<.07f && storm<.3f && ReadLeaf(0))
        {
            float angle=Floor((time+interval-12)/interval)*2.4f;
            Shader.SetGlobalVector("_Afterfall",new Vector4(eventTime/2.38f,Sin(angle),Cos(angle),progress.leaves==CompleteBook?2:1));
        }
        else Shader.SetGlobalVector("_Afterfall",Vector4.zero);
        bool winter=Here.z>852;
        float pressure=Sin(.023f*time+.0023f*Here.z+.0013f*Here.x-1)+.24f*Cos(.1f*time);
        float shower=SmoothStep(0,1,InverseLerp(.45f,1,pressure));
        if(winter)shower=.48f+.52f*shower;
        else if(Here.x>300 && Here.z> -500)shower=0;
        storm=MoveTowards(storm,shower,dt*.29f);
        bool show=!Inside&&storm>.01f && Here.y> -1.6f && !(Abs(Here.x+740)<12 && Here.z>58 && Here.z<280);
        if(precipitation.gameObject.activeSelf!=show)precipitation.gameObject.SetActive(show);
        Shader.SetGlobalVector("_Storm",new Vector4(Inside?0:storm,winter?1:0,0,0));
        if(!Inside)sun.intensity*=1-storm*.38f;
    }
}
