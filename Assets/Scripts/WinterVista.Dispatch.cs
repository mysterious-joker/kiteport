using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

// The snow vendor works the open south end of the stall. The old porter
// path, north market exit, Anja and doorway into the soup kitchen stay clear.
public sealed partial class Fernwake
{
    Figure winterCook,winterBuyer,winterRunner;
    Transform warmParcel,returnParcel;
    void WinterDispatch(float dt)
    {
        var at=V(641.6f,32.04f,1104.36f);
        if(!At(at,103)){
            if(winterCook!=null){
                WinterRange(winterCook.actor.gameObject,false);
                WinterRange(winterBuyer.actor.gameObject,false);
                WinterRange(winterRunner.actor.gameObject,false);
            }
            return;
        }
        if(winterCook==null){
            winterCook=Neighbor(3,"Winterglass • bread cart",at,270,1.02f,guest:true);
            winterBuyer=Neighbor(1,"Winterglass • early shopper",at,90,.96f,guest:true);
            winterRunner=Neighbor(6,"Winterglass • pantry run",at,90,1.06f,guest:true);
            warmParcel=winterCook.MarketBasket();
            returnParcel=winterRunner.MarketBasket();
            warmParcel.gameObject.SetActive(true);
            returnParcel.gameObject.SetActive(true);
        }
        foreach(var c in winterShift){
            var f=c==0?winterBuyer:c==1?winterCook:winterRunner;
            WinterRange(f.actor.gameObject,true);
        }
        float cycle=Repeat(time,26);
        float Move(float from,float to)=>SmoothStep(0,1,InverseLerp(from,to,cycle));
        float pickup=Move(8.61f,9.93f);
        float delivery=Move(.5f,7.71f)-Move(11.71f,18.96f);
        float turn=Move(10.63f,11.7f)-Move(24.04f,25.24f);
        float rate=Abs(Sin(PI*InverseLerp(.5f,7.71f,cycle)))+Abs(Sin(PI*InverseLerp(11.71f,18.96f,cycle)));
        float open=Move(3.27f,7.51f)-Move(11.86f,16.24f);
        var vendor=at+V(.461f+(1-open)*3.12f,0,0);
        var buyer=at+V(-.461f-4.08f*(1-delivery),0,0);
        winterCook.actor.SetPositionAndRotation(vendor,Yaw(270-180*(Move(11.08f,11.84f)-Move(17.3f,18.28f))));
        winterBuyer.actor.SetPositionAndRotation(buyer,Yaw(90+180*turn));
        winterCook.Perform(dt,cycle>7.69f&&cycle<9,.88f*Sin(PI*open),true);
        winterBuyer.Perform(dt,cycle>9.7f&&cycle<10.63f,rate*.73f,true);
        // Hand contact is in world coordinates across the grip exchange.
        bool showing=cycle<20 || cycle>24.1f;
        WinterRange(warmParcel.gameObject,showing);
        if(showing){
            winterCook.PassBread(warmParcel,winterBuyer,cycle>22?0:pickup);
        }
        float t=Repeat(time+4.71f,21);
        float travel=SmoothStep(0,1,InverseLerp(0,8.65f,t))-SmoothStep(0,1,InverseLerp(10.4f,19.03f,t));
        float about=SmoothStep(0,1,InverseLerp(9,10,t))-SmoothStep(0,1,InverseLerp(19.52f,20.56f,t));
        winterRunner.actor.SetPositionAndRotation(V(645.69f,32.045f,1105.34f+9.76f*travel),Yaw(180*about));
        winterRunner.Perform(dt,false,1.17f*Sin(PI*travel),true);
        winterRunner.CarryMarket();
    }
    static readonly int[] winterShift={0,1,2};

    sealed partial class Figure
    {
        public void PassBread(Transform item,Figure to,float f)
        {
            var q=Quaternion.Slerp(body.rotation,to.body.rotation*Yaw(180),f);
            var carrier=Vector3.Lerp(body.TransformPoint(V(0,1.069f,.396f)),to.body.TransformPoint(V(0,1.069f,.396f)),f);
            // Basket mesh is authored in body coordinates on the original rig.
            var scale=item.lossyScale.x;
            item.SetPositionAndRotation(carrier-q*V(0,1.069f,.396f)*scale,q);
            foreach(int s in both){
                var grip=carrier+q*V(.218f*s,.032f,0)*scale;
                if(f<.98f)Reach(s,body.InverseTransformPoint(grip));
                if(f>.02f)to.Reach(-s,to.body.InverseTransformPoint(grip));
            }
        }
    }
}
