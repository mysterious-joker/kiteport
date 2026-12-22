using System.Collections.Generic;
using UnityEngine;

// One skeleton per instance. The main explorer and Jian's pupil can share
// the mesh and surface data without sharing a pose.
public sealed class AtelierRig : MonoBehaviour
{
    readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
    SkinnedMeshRenderer closeFace,distantFace;

    public static AtelierRig TryCreate(string character,Transform parent,float height)
    {
        var source=Resources.Load<GameObject>("Atelier"+character);
        if(!source)
        {
            Debug.LogError("Missing Atelier skin for "+character+". Using the previous model.");
            return null;
        }
        var actor=Instantiate(source,parent,false);
        var rig=actor.AddComponent<AtelierRig>();
        foreach(var t in actor.GetComponentsInChildren<Transform>())rig.joints[t.name]=t;
        rig.closeFace=rig.Pivot("Expression").GetComponent<SkinnedMeshRenderer>();
        rig.distantFace=rig.Pivot("Distance expression").GetComponent<SkinnedMeshRenderer>();
        float span=character=="Player"?.9643f:.9972f;
        actor.transform.localScale=Vector3.one*(height/(span*parent.lossyScale.y));
        return rig;
    }
    public Transform Pivot(string name)=>joints[name];
    public void Turn(string bone,float pitch,float yaw=0,float roll=0)
        =>joints[bone].localRotation=Quaternion.Euler(pitch,yaw,roll);

    Vector3 last=new Vector3(-2,-2,-2);
    public void Expression(float blink,float talk,float look)
    {
        void Set(int n,float value)
        {
            if(Mathf.Abs(value-last[n])<.001f)return;
            last[n]=value;
            closeFace.SetBlendShapeWeight(n,value*100);
            distantFace.SetBlendShapeWeight(n,value*100);
        }
        Set(0,Mathf.Clamp01(blink));Set(1,Mathf.Clamp01(talk));
        Set(2,Mathf.Clamp(look,-1,1)*(1-Mathf.Clamp01(blink)));
    }
}
