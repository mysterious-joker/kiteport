using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // The shutters and Ada's hands run on the same two short tracks. Positive
    // world Z corresponds to negative local X on this side of the street.
    internal static float BakeryShutter(float hour,int sign)
    {
        float start=sign>0?18.38f:18.423f;
        return SmoothStep(0,1,InverseLerp(start,start+.02f,hour))+
               1-SmoothStep(0,1,InverseLerp(4.74f,4.79f,hour));
    }
    internal static Vector3 BakeryGrip(float hour,int sign)=>
        V(8.03f,5.57f,-366.5f+sign*Lerp(1.43f,.12f,BakeryShutter(hour,sign)));

    sealed partial class BellTown
    {
        readonly Material GlassPane=new Material(Resources.Load<Shader>("AureliaGlass"));
        readonly System.Collections.Generic.List<(GameObject obj,Vector3 anchor,float distance)> smallwork=new();

        static void Immutable(Transform part)
        {
            // Decoration only. Colliders, dynamic actors and contact are handled separately.
            part.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
        }
        void DetailBatch(BayMesh b,string label,Transform frame,Vector3 center,float limit,bool shadows)
        {
            var model=b.Finish(label,frame,paint,false,shadows);
            Immutable(model);
            smallwork.Add((model.gameObject,center,limit));
        }

        readonly float[] morningValues={-1,-1};
        readonly Transform[] morningLeaves=new Transform[4];
        void DetailStreetTick(Vector3 p,float time,float hour,float daylight)
        {
            foreach(var batch in smallwork){
                float reach=batch.distance+(batch.obj.activeSelf?17:0);
                bool close=(p-batch.anchor).sqrMagnitude<reach*reach;
                if(batch.obj.activeSelf!=close)batch.obj.SetActive(close);
            }
            for(int k=0;k<2;k++){
                int s=k*2-1;
                float u=BakeryShutter(hour,-s);
                if(morningValues[k]==u)continue;
                morningValues[k]=u;
                // Each pair folds outwards like a book. The inner edge slides
                // on the rail, so Ada need never reach through a solid panel.
                float x=Lerp(1.43f,.12f,u);
                morningPulls[k].localPosition=V(3.5f+x*s,1.43f,-.43f);
                float a=Acos((1.59f-x)/1.49f)*Rad2Deg;
                var left=morningLeaves[k*2];
                left.localRotation=Yaw(-a*s);
                var right=morningLeaves[k*2+1];
                right.localPosition=V(3.5f+x*s,1.34f,-.43f);
                right.localRotation=Yaw(a*s);
            }
        }

        void BakerShutters(Transform house,BayMesh b)
        {
            foreach(float y in new[]{1.32f,2.93f})
                b.Pole(V(1.87f,y,-.43f),V(5.13f,y,-.43f),.026f,.026f,brass,8);
            for(int k=0;k<4;k++)
            {
                bool inner=(k&1)==1;
                int s=k<2?-1:1;
                float along=inner?s:-s;
                var m=new BayMesh{surface=FinishID.Oak};
                var blue=C(0x507a78);
                foreach(int i in signs)
                {
                    m.Box(V(along*(.37f+i*.315f),.79f,0),V(.103f,1.58f,.092f),blue);
                    m.Box(V(along*.37f,.79f+i*.738f,0),V(.59f,.104f,.071f),blue*.91f);
                }
                for(int j=0;j<15;j++)
                    m.Box(V(along*.37f,.145f+.091f*j,0),V(.57f,.106f,.028f),blue*(.91f+.09f*Cos(j)),Quaternion.Euler(-23,0,0));
                m.surface=FinishID.Iron;
                foreach(float y in new[]{.22f,1.32f})
                    m.Pole(V(along*.74f,y,0),V(along*.74f,y+.11f,0),.026f,.026f,ink,8);
                if(inner){
                    m.surface=FinishID.Brass;
                    // A swivel pull runs on the sliding edge, outside the leaf rotation.
                    var grip=new BayMesh{surface=FinishID.Brass};
                    grip.Pole(Vector3.zero,V(0,0,.46f),.021f,.021f,brass,8);
                    grip.Oval(V(0,0,.46f),V(.043f,.059f,.035f),brass);
                    var knob=grip.Finish("Return pull",house,paint);
                    morningPulls[k/2]=knob;
                }
                morningLeaves[k]=m.Finish("Folding kitchen blind",house,paint);
                morningLeaves[k].localPosition=V(3.5f+s*1.59f,1.34f,-.43f);
            }
        }
        readonly Transform[] morningPulls=new Transform[2];

        static void Joinery(BayMesh m,int s)
        {
            m.surface=FinishID.Oak;
            m.Box(V(0,1.55f,0),V(1.49f,3.1f,.074f),oak);
            foreach(int sign in signs)
                m.Box(V(.65f*sign,1.55f,0),V(.177f,3.1f,.145f),oak*.89f);
            foreach(float y in new[]{.122f,1.236f,2.78f,3.02f})
                m.Box(Up(y),V(1.24f,.22f,.14f),oak);
            for(int j=0;j<2;j++)
            {
                float y=j==0?.674f:2,h=j==0?.909f:1.327f;
                m.surface=FinishID.Oak;
                m.Box(Up(y),V(1.148f,h,.094f),cider*.86f);
                m.Box(Up(y),V(1.018f,h-.117f,.123f),oak);
                m.Box(Up(y),V(.914f,h-.217f,.152f),Color.Lerp(oak,cider,.22f));
                foreach(int k in signs){
                    var pin=V(0,y,.076f*k);
                    m.Box(pin,V(.32f,.32f,.038f),cider*.91f,Quaternion.Euler(0,0,45));
                    m.Box(pin,V(.255f,.255f,.049f),oak,Quaternion.Euler(0,0,45));
                }
            }
            m.surface=FinishID.Brass;
            foreach(int k in signs)
            {
                var pin=V(-s*.618f,1.218f,k*.082f);
                var a=Vector3.forward*k;
                m.Box(pin,V(.109f,.297f,.034f),C(0xb68443));
                m.Pole(pin,pin+a*.09f,.046f,.021f,brass,12);
                m.Oval(pin+a*.102f,V(.053f,.053f,.041f),brass,12,7);
                m.Pole(pin-Up(.093f),pin+a*.022f-Up(.093f),.014f,.012f,ink,7);
                m.Box(V(0,.087f,.091f*k),V(1.369f,.115f,.02f),C(0xba8749));
                foreach(float y in new[]{.49f,2.54f})
                    m.Box(V(s*.514f,y,.082f*k),V(.383f,.035f,.022f),C(0xb48644));
            }
            m.surface=FinishID.Auto;
        }

        static void ShopCanvas(BayMesh m,float w,Color roof)
        {
            m.surface=FinishID.Linen;
            for(int stripe=0;stripe<17;stripe++)
            {
                Color c=stripe%2==0?roof:bone;
                for(int j=0;j<=6;j++)
                {
                    float u=j/6f;
                    float x=(stripe+u-8.5f)*w/17;
                    float sag=Sin(u*PI);
                    var n=V(.067f*Cos(u*PI),1,-.26f).normalized;
                    var awning=V(x,3.38f-.037f*sag,-2.35f);
                    var scallop=awning-Up(.187f+sag*.143f);
                    var front=V(.28f*Cos(u*PI),0,-1).normalized;
                    int i=m.Point(V(x,3.998f,-.146f),n,c*.87f);
                    m.Point(V(x,3.71f-.049f*sag,-1.215f),n,c,.096f);
                    m.Point(awning,n,c,.074f);
                    m.Point(awning,front,c*.876f,.074f);
                    m.Point(scallop,front,c,.38f);
                    m.Point(scallop-Up(.033f),front,C(0xd9ae74),.38f);
                    if(j>0){
                        m.Quad(i-6,i,i+1,i-5);m.Quad(i-5,i+1,i+2,i-4);
                        m.Quad(i-3,i+3,i+4,i-2);m.Quad(i-2,i+4,i+5,i-1);
                    }
                }
            }
            m.surface=FinishID.Brass;
            m.Pole(V(-w*.5f,3.3f,-2.29f),V(w*.5f,3.3f,-2.29f),.035f,.035f,brass,7);
            foreach(int k in signs){
                m.Pole(V(k*2,3.637f,-2.438f),V(k*2,4.33f,-.28f),.034f,.037f,ink,7);
                m.Pole(V(k*w*.484f,3.314f,-2.29f),V(k*w*.484f,3.921f,-.14f),.046f,.046f,ink,7);
            }
            m.surface=FinishID.Auto;
        }

        // A single transparent draw per house. The two solid frames define
        // shadows and contact. The thin pane keeps the view through the room.
        void Rebate(BayMesh m,BayMesh panes,Vector3 p,float w,float yaw,Color sash,bool replaced,bool open=false)
        {
            Quaternion q=Yaw(yaw);
            Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
            m.surface=FinishID.Oak;
            foreach(int s in signs)
            {
                m.Box(P(s*w*.5f,0,0),V(.157f,2.32f,.44f),oak,q);
                m.Box(P(s*(w*.5f-.093f),0,-.092f),V(.075f,2.15f,.126f),sash,q);
                m.Box(P(s*(w*.5f-.112f),0,.115f),V(.042f,2.1f,.052f),cider,q);
                m.Box(P(s*w*.18f,0,0),V(.042f,2.11f,.072f),sash,q);
                m.Box(P(0,s*1.07f,0),V(w+.23f,.12f,.49f),oak,q);
            }
            m.Box(P(0,.54f,0),V(w,.064f,.103f),oak,q);
            m.Box(P(0,1.16f,-.11f),V(w+.48f,.129f,.73f),sash,q);
            m.surface=FinishID.Stone;
            m.Box(P(0,-1.08f,-.072f),V(w+.44f,.119f,.73f),C(0xe4c9a0),q*Quaternion.Euler(-5,0,0));
            m.Box(P(0,-1.16f,-.28f),V(w+.29f,.052f,.23f),sand,q);
            m.surface=FinishID.Brass;
            m.Box(P(0,.55f,.064f),V(.121f,.066f,.04f),brass,q);
            m.Pole(P(0,.55f,.08f),P(.08f,.58f,.11f),.017f,.012f,brass);
            m.surface=FinishID.Auto;
            for(int i=0;i<3;i++)
            {
                float x0=w*(i==0?-.5f:i==1?-.18f:.18f);
                float x1=w*(i==0?-.18f:i==1?.18f:.5f);
                var tint=(replaced && i==2)?C(0xc7deed):C(0x85b0a9);
                float low=open?.54f:-1.03f;
                panes.Face(P(x0,low,0),P(x0,1.02f,0),P(x1,1.02f,0),P(x1,low,0),tint);
            }
        }
    }
}
