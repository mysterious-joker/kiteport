using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    const int Flights=13;
    const float FootX=285, ProcessionZ=-1160, Rise=203f/Flights;
    const float Run=41, RestPad=2.5f, SlopeRun=Run-2*RestPad;

    public static float IncenseHeight(float x)
    {
        float d=Clamp(x-FootX,0,Flights*Run);
        int flight=Min(Flights-1,FloorToInt(d/Run));
        return 12+Rise*(flight+Clamp01((d-flight*Run-RestPad)/SlopeRun));
    }

    public static bool OnIncenseSteps(Vector3 p)=>p.x>=FootX && p.x<=FootX+Run*Flights &&
        Abs(p.z-ProcessionZ)<6 && Abs(p.y-IncenseHeight(p.x))<.217f;

    void IncenseSteps()
    {
        var stone=new BayMesh{surface=FinishID.Paving};
        var wall=new BayMesh{surface=FinishID.Brass};
        var posts=new BayMesh{surface=FinishID.Oak};
        var slab=new BayMesh();
        var ivory=C(0xd7d5c8);var celadon=C(0x57918a);var jade=C(0x1e5861);var bronze=C(0xffbf4a);
        Vector3 At(float x)=>V(x,IncenseHeight(x),ProcessionZ);

        // A single manifold walk surface shares each vertex across a change
        // of slope. Rendering a separate riser per step keeps the historic
        // silhouette without a thousand capsule contacts. The bevel along
        // both edges meets the lower trail at the lateral approaches.
        float previous=0;
        void Cross(float x,bool first=false)
        {
            var p=At(x);
            for(int j=0;j<4;j++)
            {
                bool bank=j==0||j==3;
                float z=(j<2?-1:1)*(bank?10:6);
                int k=slab.Point(p+V(0,bank?-1.224f:.032f,z),Vector3.up,ivory);
                if(!first && j>0)slab.Quad(k-5,k-4,k,k-1);
            }
            if(!first)
            {
                var start=At(previous);
                foreach(int side in new[]{-1,1})
                {
                    var a=V(0,.032f,6*side);
                    var b=V(0,-1.224f,10*side);
                    if(side>0)stone.Face(start+a,start+b,p+b,p+a,celadon);
                    else stone.Face(start+b,start+a,p+a,p+b,celadon);
                }
            }
            previous=x;
        }

        void Stripe(Vector3 p,float run,float width,Color tint){
            var r=Vector3.right*(run*.5f);var w=Vector3.forward*(width*.5f);
            wall.Face(p-r-w,p-r+w,p+r+w,p+r-w,tint);
        }
        void Landing(float x,float length)
        {
            var p=At(x+length*.5f);
            stone.Box(p-Vector3.up*.264f,V(length,.56f,12),ivory);
            foreach(int side in new[]{-1,1})
            {
                stone.Box(p+V(0,.029f,side*5.62f),V(length,.011f,.212f),jade);
            }
            if(length<Run*.08f)return;
            stone.Box(p+V(0,.025f,0),V(2.04f,.026f,2.04f),jade,Yaw(45));
            stone.Box(p+V(0,.035f,0),V(1.86f,.017f,1.86f),bronze,Yaw(45));
            stone.Box(p+V(0,.04f,0),V(1.74f,.019f,1.74f),celadon,Yaw(45));
            for(int j=0;j<8;j++)
            {
                var d=Ring(j*.25f*PI);
                stone.Pole(p+V(0,.057f,0),p+V(0,.057f,0)+d*(j%2==0?.891f:.611f),.051f,.016f,ivory,6);
            }
        }

        Cross(FootX-.45f,true);
        Landing(FootX-.45f,RestPad+.45f);
        for(int flight=0;flight<Flights;flight++)
        {
            float start=FootX+flight*Run+RestPad;
            Cross(start);
            Cross(start+SlopeRun);
            const int count=84;
            const float tread=SlopeRun/count;
            for(int j=0;j<count;j++)
            {
                var p=At(start+(j+.5f)*tread);
                stone.Box(p-Vector3.up*.191f,V(tread+.0004f,.392f,12),j%2==0?ivory:C(0xd4caba));
                // Dress the steps in place. The single hidden bed generated
                // by Cross() and the two contact posts stay unchanged.
                for(int s=-1;s<=1;s+=2){
                    var edge=p+V(0,.013f,s*4.82f);
                    wall.surface=FinishID.Stone;
                    Stripe(edge,tread-.019f,1.46f,j%6==0?jade:celadon);
                    wall.surface=FinishID.Brass;
                    Stripe(edge+V(0,.004f,-s*.647f),tread-.039f,.064f,bronze);
                }
                wall.surface=FinishID.Stone;
                for(int k=-2;k<=2;k++)
                    Stripe(p+V(0,.009f,k*2f+(j%2==0?.32f:-.54f)),tread-.002f,.016f,C(0x897d6f));
                // Short risers and inlaid nosings run north/south, exactly
                // perpendicular to the slope. The old step was rotated 90°.
                if(j%7==0)stone.Box(p+V(-.173f,.005f,0),V(.079f,.012f,11.89f),bronze);
            }
            foreach(int side in new[]{-1,1})
            {
                var mid=At(start+SlopeRun*.5f);
                var q=Quaternion.FromToRotation(Vector3.right,V(SlopeRun,Rise,0));
                float len=V(SlopeRun,Rise,0).magnitude;
                stone.Box(mid+V(0,-.162f,5.8f*side),V(len,.505f,.369f),jade,q);
                stone.Box(mid+V(0,.103f,5.8f*side),V(len,.033f,.127f),bronze,q);
                for(int j=0;j<2;j++)
                {
                    var foot=At(start+4+j*28)+V(0,0,side*5.81f);
                    posts.Pole(foot-Vector3.up*.213f,foot+Vector3.up*.46f,.38f,.29f,jade,8);
                    posts.Pole(foot,foot+Vector3.up*2.84f,.144f,.103f,C(0xa13a24),8);
                    stone.Pole(foot+Vector3.up*2.81f,foot+Vector3.up*3.53f,.384f,.343f,bronze,8);
                    stone.Pole(foot+Vector3.up*3.52f,foot+Vector3.up*3.79f,.588f,.143f,jade,8);
                    stone.Oval(foot+Vector3.up*3.86f,Vector3.one*.121f,bronze,10,6);
                    wall.surface=FinishID.Brass;
                    foreach(float y in new[]{.49f,.63f,1.87f,2.65f,2.81f})
                        wall.Pole(foot+Vector3.up*y,foot+Vector3.up*(y+.081f),y<1?.189f:.157f,y<1?.18f:.153f,bronze,10);
                    var head=foot+Vector3.up*2.79f;
                    wall.Pole(head,head+Vector3.up*.091f,.44f,.471f,jade,8);
                    wall.Pole(head+Vector3.up*.68f,head+Vector3.up*.761f,.618f,.61f,jade,8);
                    wall.surface=FinishID.Glow;
                    wall.Pole(head+Vector3.up*.103f,head+Vector3.up*.66f,.404f,.417f,C(0xffc466),8);
                    wall.surface=FinishID.Brass;
                    for(int k=0;k<8;k++){
                        var radial=Ring(k*PI/4);
                        var a=head+radial*.421f;
                        var b=head+radial*.426f+Vector3.up*.721f;
                        wall.Pole(a,b,.027f,.025f,jade,6);
                        if(k%2==0)continue;
                        var eave=b+radial*.297f+Vector3.up*.088f;
                        wall.Pole(b,eave,.047f,.038f,jade,6);
                        wall.Pole(eave,eave-Vector3.up*.198f,.011f,.011f,bronze,5);
                        wall.Pole(eave-Vector3.up*.198f,eave-Vector3.up*.303f,.041f,.085f,bronze,8);
                    }
                    stone.surface=FinishID.Paving;
                }
            }
            Landing(start+SlopeRun,flight==Flights-1?RestPad+.45f:RestPad*2);
        }
        Cross(FootX+Flights*Run+.45f);
        var bed=slab.Finish("Incense Steps • uninterrupted bed",root,paint,true,false);
        bed.gameObject.layer=TerrainLayer;
        bed.GetComponent<MeshRenderer>().enabled=false;
        var trim=new Material(Resources.Load<Shader>("Aurelia")){name="Pilgrim • limestone and bronze"};
        stone.Finish("Incense Steps • limestone and jade",root,trim,false,false);
        wall.Finish("Incense Steps • keeper lamps",root,trim).gameObject.layer=6;
        posts.Finish("Incense Steps • lanterns",root,trim,true);
    }
}
