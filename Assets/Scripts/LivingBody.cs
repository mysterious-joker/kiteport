using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

// Dedicated layer: solid to the player's controller and vehicle hulls, excluded
// from ground, ledge, camera and door probes. Only the proxy uses this layer.
[DisallowMultipleComponent]
internal sealed class LivingBody : MonoBehaviour
{
    internal const int Layer=26,Mask=1<<Layer;
    internal static readonly List<LivingBody> scene=new(256);
    [SerializeField] internal CapsuleCollider shape;
    [SerializeField] internal bool human,mobile,swimmer;
    [SerializeField] internal Transform gaze;
    internal Vector3 rest,offset,previous,facing;
    internal float alert,radius,height;
    internal bool primed;
    void OnEnable(){ scene.Add(this);primed=false;offset=Vector3.zero; }
    void OnDisable(){scene.Remove(this);}
    internal static LivingBody Person(Transform root,bool walks,bool swims=false)
    {
        var result=Attach(root,new Vector3(0,.884f,0),.247f,1.757f,1);
        result.gaze=root.Find("Coat/Portrait");
        result.human=true;result.mobile=walks;result.swimmer=swims;
        return result;
    }
    internal static LivingBody Attach(Transform root,Vector3 center,float radius,float height,int axis=2,bool moving=false,bool floats=false)
    {
        var result=root.gameObject.AddComponent<LivingBody>();
        var proxy=new GameObject("Personal space"){layer=Layer}.transform;
        proxy.SetParent(root,false);
        result.shape=result.Add(center,radius,height,axis,proxy);
        result.mobile=moving;result.swimmer=floats;
        return result;
    }
    internal CapsuleCollider Add(Vector3 center,float radius,float length,int axis=2,Transform parent=null)
    {
        var c=(parent?parent:shape.transform).gameObject.AddComponent<CapsuleCollider>();
        c.direction=axis;c.center=center;c.radius=radius;c.height=length;
        return c;
    }
    internal void Seated()
    {
        shape.center=new Vector3(0,.606f,.04f);
        shape.height=1.21f;
        shape.radius=.279f;
        Add(new Vector3(0,.24f,.158f),.219f,.69f,0);
    }
    internal void Measure()
    {
        float scale=Abs(transform.lossyScale.x);
        radius=scale*(shape.direction==1?shape.radius:Min(shape.height*.5f,shape.radius*1.65f));
        height=(shape.center.y+(shape.direction==1?shape.height*.5f:shape.radius))*scale;
    }
}
