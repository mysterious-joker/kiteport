using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    readonly TrailRenderer[] slip=new TrailRenderer[3];
    Transform seal;
    float bankAngle,stampTime=-100;
    Vector3 stampPosition;
    void MakeCurrents()
    {
        var mat=new Material(Resources.Load<Shader>("Mistral"));
        for(int i=0;i<3;i++)
        {
            var t=new GameObject("Fine silk").AddComponent<TrailRenderer>();
            t.transform.SetParent(bay.root,false);
            t.sharedMaterial=mat;
            t.minVertexDistance=.09f;
            t.time=.39f+.09f*i;
            t.startColor=i==0?new Color(.52f,.91f,1,.6f):new Color(1,.73f,.31f,.73f);
            t.endColor=new Color(.5f,.8f,1,0);
            t.startWidth=i==0?.126f:.049f;
            t.endWidth=.004f;
            t.numCornerVertices=3;
            t.emitting=false;
            t.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            slip[i]=t;
        }
        var m=new BayMesh();
        for(int i=0;i<96;i++)
        {
            float v=i*PI/48;
            var a=Ring(v);
            var b=Ring(v+PI/48);
            m.Pole(a,b,.006f,.006f,C(0xffcf74),4);
            if(i%8<6)m.Pole(a*.85f,b*.85f,.009f,.007f,C(0x88cfff),4);
            if(i%8==0)m.Pole(a*.88f,a*1.14f,.019f,.003f,C(0xffd16e),5);
            // A single folded wave moving inward through the rings.
            float r=.67f-.31f*Abs(Sin(v*2));
            float s=.67f-.31f*Abs(Sin((v+PI/48)*2));
            m.Pole(a*r,b*s,.009f,.008f,C(0xc2e9ff),4);
        }
        seal=m.Finish("A measure of air",bay.root,lightInk,false,false);
    }
    void Imprint()
    {
        stampTime=time;
        stampPosition=Here+Vector3.up*.087f;
        if(Physics.Raycast(Here+Vector3.up*.2f,Vector3.down,out var h,2,WorldMask))
        {
            seal.rotation=Quaternion.FromToRotation(Vector3.up,h.normal);
            stampPosition=h.point+h.normal*.06f;
        }
        else seal.rotation=Quaternion.identity;
        seal.position=stampPosition;
    }
    void CurrentStep(float dt)
    {
        float age=Clamp01((time-stampTime)/1.67f);
        seal.gameObject.SetActive(age<1);
        if(age<1)seal.localScale=V(.3f+2.2f*Sqrt(age),1,.3f+2.2f*Sqrt(age))*(1-SmoothStep(0,1,InverseLerp(.73f,1,age)));
        float flow=Clamp01(velocity.magnitude*.06f)*flightBlend;
        Shader.SetGlobalVector("_Zephyr",new Vector4(Here.x,Here.y,Here.z,flow+Max(0,1-age*1.6f)));
        if(!flying)bankAngle=MoveTowards(bankAngle,0,dt*120);
        for(int i=0;i<3;i++)
        {
            var t=slip[i];
            float a=time*4.1f+i*2.0944f;
            Vector3 p=Here+body.transform.rotation*V(.2f*Cos(a),.34f+.17f*Sin(a),-.09f);
            if((t.transform.position-p).sqrMagnitude>25)t.Clear();
            t.transform.position=p;
            t.emitting=flying && flow>.32f;
        }
    }
}
