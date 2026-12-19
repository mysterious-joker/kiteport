using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public Transform[] SnowLodges=>distantRealms.lodges;
    public void LodgeTick(Vector3 here,float dt)=>distantRealms.Lodging(here,dt);
    public static int LodgePlan(int slot)=>5+slot%7%2;

    sealed partial class DistantRealms
    {
        public readonly Transform[] lodges=new Transform[14];
        readonly Transform[,] sliders=new Transform[14,2];
        readonly GameObject[] lodgeStock=new GameObject[14];
        readonly Transform[] rooms=new Transform[2];
        readonly float[] travel=new float[14];
        int built;
        bool snowClose=true;

        public void Lodging(Vector3 here,float dt)
        {
            bool outside=Abs(here.x-620)>288 || Abs(here.z-1145)>258;
            if(!snowClose && outside)return;
            snowClose=!outside;
            for(int i=0;i<lodges.Length;i++)
            {
                var r=lodges[i];
                Vector3 d=r.InverseTransformPoint(here);
                bool near=d.sqrMagnitude<(lodgeStock[i].activeSelf?155*155:126*126);
                if(lodgeStock[i].activeSelf!=near)lodgeStock[i].SetActive(near);
                bool want=Abs(d.x)<2.7f && Abs(d.z+6)<(travel[i]>0?5.6f:4.2f) && d.y<4;
                float t=MoveTowards(travel[i],want?1:0,dt*(want?3.45f:1.8f));
                if(t==travel[i])continue;
                travel[i]=t;
                for(int k=0;k<2;k++)
                    sliders[i,k].localPosition=V((k*2-1)*(.809f+1.607f*SmoothStep(0,1,t)),0,-6.339f);
            }
        }

        // Retain the street's roofline but physically notch each ground
        // floor. Window muntins stay decorative over a transparent collider.
        void Lodge(Vector3 center,Quaternion q,Color wood)
        {
            int i=built++;
            int variant=LodgePlan(i)-5;
            var host=lodges[i]=new GameObject("Winterglass • guest lodge").transform;
            host.SetParent(frame,false);
            host.SetLocalPositionAndRotation(center+Up(.111f),q);
            void Wall(float x,float y,float z,float w,float h,float d,Color c)
                =>body.Box(center+q*V(x,y,z),V(w,h,d),c,q);
            Wall(0,.016f,0,16.11f,.189f,12.19f,C(0xb3784c));
            Wall(0,6.611f,0,16,2.778f,12,wood);
            Wall(0,2.61f,5.82f,16,5.23f,.36f,wood);
            Wall(0,4.365f,-6,3.26f,1.72f,.34f,wood);
            Wall(0,3.52f,-6.184f,3.63f,.126f,.148f,gold);
            var a=variant==0?blue:green;
            foreach(int sign in sides)
            {
                Wall(7.82f*sign,2.64f,0,.36f,5.28f,12,wood);
                Wall(sign*4.817f,.438f,-6,6.381f,.875f,.34f,stone);
                Wall(sign*4.817f,4.553f,-6,6.381f,1.382f,.34f,wood);
                Wall(sign*2.073f,2.37f,-6,.911f,3.018f,.34f,wood);
                Wall(sign*7.44f,2.37f,-6,1.13f,3.018f,.34f,wood);
                Block(host,V(4.706f*sign,2.263f,-6),V(4.39f,3,.192f));
                for(int j=0;j<=3;j++)
                {
                    var p=center+q*V((2.49f+1.457f*j)*sign,2.377f,-6);
                    detail.Box(p,V(.086f,3.06f,.307f),gold,q);
                }
                var cross=center+q*V(4.706f*sign,2.773f,-6);
                detail.Box(cross,V(4.39f,.092f,.315f),wood,q);
                detail.Box(center+q*V(sign*4.706f,.881f,-6.21f),V(4.66f,.123f,.803f),snow,q);
                for(int j=0;j<10;j++)
                {
                    int h=2*j+3;
                    detail.Box(center+q*V(8.03f*sign,.33f*h,0),V(.15f,.53f,11.96f),wood*1.24f,q);
                }
                for(int j=0;j<4;j++)
                {
                    float x=(2.49f+j*1.67f)*sign;
                    var beam=center+q*V(x,5.113f,0);
                    detail.Box(beam,V(.211f,.291f,11.63f),wood*.7f,q);
                }
                // Winter shutters slide on exterior runners. Each has a solid
                // panel, a small viewing slot, copper hardware and a handle.
                var panel=new BayMesh();
                panel.Box(V(0,.955f,0),V(1.607f,1.91f,.174f),a);
                panel.Box(V(0,2.96f,0),V(1.607f,.91f,.174f),a);
                foreach(float x in new[]{-.697f,.697f})
                    panel.Box(V(x,2.2f,0),V(.21f,.619f,.168f),a);
                foreach(float y in new[]{.25f,1.841f,2.56f,3.205f})
                    panel.Box(V(0,y,0),V(1.61f,.084f,.19f),gold);
                panel.Pole(V(-.592f*sign,1.17f,-.153f),V(-.592f*sign,1.69f,-.153f),.039f,.039f,gold,6);
                var door=sliders[i,(sign+1)/2]=panel.Finish("Hand-painted shutter",host,paint);
                door.localPosition=V(.809f*sign,0,-6.339f);
                var obstacle=door.gameObject.AddComponent<BoxCollider>();
                obstacle.center=V(0,1.708f,0);obstacle.size=V(1.613f,3.416f,.18f);
                var lantern=center+q*V(1.95f*sign,2.765f,-6.422f);
                detail.Pole(lantern,lantern+Up(.683f),.19f,.23f,light,8);
                detail.Pole(lantern+Up(.677f),lantern+Up(1),.295f,.038f,gold,8);
            }
            // Bake each of the two original furniture sets once. Clones
            // share mesh data, retain their original furniture collisions and
            // can be culled independently of the floor and shell.
            if(!rooms[variant])
            {
                var obj=new GameObject("Lodging");
                obj.transform.SetParent(host,false);
                obj.AddComponent<BayRooms>().LodgeInterior(5+variant,paint);
                rooms[variant]=obj.transform;
                lodgeStock[i]=obj;
            }
            else lodgeStock[i]=UnityEngine.Object.Instantiate(rooms[variant].gameObject,host,false);
        }
    }
}

public sealed partial class Fernwake
{
    int LodgeAt(out Vector3 local)
    {
        local=Vector3.zero;
        if(Abs(Here.x-620)>119 || Abs(Here.z-1145)>93 || Here.y<31.9f || Here.y>37.28f)return -1;
        for(int i=0;i<bay.SnowLodges.Length;i++)
        {
            local=bay.SnowLodges[i].InverseTransformPoint(Here);
            if(Abs(local.x)<7.82f && local.z> -5.93f && local.z<5.85f)return i;
        }
        return -1;
    }
    bool InLodge=>LodgeAt(out _)>=0;

    string LodgePrompt(bool use)
    {
        int i=LodgeAt(out var d);
        if(i<0 || flying || ride!=null)return "";
        if((new Vector2(d.x+4.06f,d.z+.25f)).sqrMagnitude<3.27f)
        {
            if(use)
            {
                if(seated)Stand();
                else
                {
                    riseAt=Here;seated=true;velocity=Vector3.zero;body.enabled=false;
                    var floor=bay.SnowLodges[i];
                    body.transform.SetPositionAndRotation(floor.TransformPoint(V(-4.06f,.048f,-.62f)),floor.rotation*Yaw(180));
                }
            }
            return seated?"E    Stand up":"E    Sit on the sofa";
        }
        if(d.z<-.52f || Abs(d.x)>2.56f)
            return Words.Pair("Winterglass lodge    /    Rest beside the bed","霜镜旅舍    /    到床边休息");
        if(use)Ask(Words.Pair("Winterglass lodge","霜镜旅舍"),
            Words.Pair("Your room is ready. You can rest here until morning, or leave something from your travels.",
                       "房间已经收拾好了。你可以睡到明早，也可以摆上一件旅途中的纪念品。"),
            pick=>{if(pick==0)Rest();else {shopNote="";Show(Page.Bag);}},
            Words.Pair("Sleep until 08:30","睡到早上八点半"),Words.Pair("Open bag","打开背包"));
        return "E    Rest or furnish the house";
    }
    IEnumerator LodgeChecks(Action<bool,string> expect,Func<string,IEnumerator> photo)
    {
        const float dt=1/30f;
        for(int i=0;i<bay.SnowLodges.Length;i++)
        {
            var lodge=bay.SnowLodges[i];
            Place(lodge.TransformPoint(V(0,0,-8)),lodge.eulerAngles.y);
            bool sprint=(i%3)!=1;
            for(int k=0;k<84 && lodge.InverseTransformPoint(Here).z<.44f;k++)
            {
                bay.LodgeTick(Here,dt);Physics.SyncTransforms();
                Move(lodge.forward,sprint,false,dt);
            }
            expect(InLodge && !Inside && body.isGrounded && LodgeAt(out var d)==i && d.z>0,"lodge "+i+" "+Here);
            Interact();
            expect(page==Page.Inquiry,"bed access "+i);
            if(page==Page.Inquiry)Show(Page.Explore);
            if(i==1){yield return photo("WinterLodge");yaw+=180;cameraReady=false;yield return photo("WinterWindow");}
            for(int k=0;k<105 && lodge.InverseTransformPoint(Here).z> -8.5f;k++)
            {
                bay.LodgeTick(Here,dt);Physics.SyncTransforms();
                Move(-lodge.forward,sprint,false,dt);
            }
            expect(!InLodge && !Inside && Here.y<33,"walk back to village "+i);
        }
    }
}
