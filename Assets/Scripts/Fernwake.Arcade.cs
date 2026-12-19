using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    readonly Figure[] concessionaires=new Figure[2];
    readonly float[] doorTravel=new float[2];
    bool InBoutique=>Here.x< -800 && (InArcade(Here-BayIsland.ArcadeFront(0))||InArcade(Here-BayIsland.ArcadeFront(1)));
    static bool InArcade(Vector3 d)=>Abs(d.x)<7.3f && d.z<0 && d.z>-14.4f && d.y>-.24f && d.y<4.59f;

    void BoutiqueTick(float dt)
    {
        for(int i=0;i<2;i++)
        {
            var p=BayIsland.ArcadeFront(i);
            var d=Here-p;
            bool was=bay.arcadeGoods[i].activeSelf;
            bool nearby=d.sqrMagnitude<(was?150*150:112*112);
            if(was!=nearby)bay.arcadeGoods[i].SetActive(nearby);
            if(!nearby && doorTravel[i]<=0 && concessionaires[i]==null)continue;
            int item=1+2*i;
            bool service=Open(item);
            bool inside=InArcade(d);
            bool approaching=Abs(d.x)<2.7f && Abs(d.z)<(doorTravel[i]>0?6.1f:4.7f) && d.y<3.5f;
            // A visitor can always leave, including just after closing time.
            bool release=approaching && (service||inside||doorTravel[i]>0 && d.z<.62f);
            float t=MoveTowards(doorTravel[i],release?1:0,dt*(release?3.7f:1.84f));
            if(t!=doorTravel[i])
            {
                doorTravel[i]=t;
                var offset=Vector3.right*(.805f+1.655f*SmoothStep(0,1,t));
                for(int s=0;s<2;s++)
                    bay.arcadeDoors[i,s].localPosition=offset*(s*2-1)+V(0,0,.093f);
            }
            if(nearby && concessionaires[i]==null)
            {
                concessionaires[i]=Neighbor(i==0?2:4,hosts[item],p+V(0,.02f,-10.88f),0);
                var hit=concessionaires[i].actor.gameObject.AddComponent<CapsuleCollider>();
                hit.center=V(0,.883f,0);hit.height=1.77f;hit.radius=.246f;
            }
            var who=concessionaires[i];
            if(who==null)continue;
            bool present=nearby && service;
            if(who.actor.gameObject.activeSelf!=present)who.actor.gameObject.SetActive(present);
            if(!present)continue;
            who.Perform(dt,inside && page==Page.Inquiry);
            var to=Here-who.actor.position;to.y=0;
            float angle=inside?Clamp(Atan2(to.x,to.z)*Rad2Deg,-62,62):0;
            who.actor.rotation=Quaternion.Slerp(who.actor.rotation,Yaw(angle),1-Exp(-6*dt));
        }
    }

    string BoutiquePrompt(bool use)
    {
        for(int i=0;i<2;i++)
        {
            var d=Here-BayIsland.ArcadeFront(i);
            bool inside=InArcade(d);
            if(!inside && !(Abs(d.x)<8 && d.z>=0 && d.z<7 && Abs(d.y)<3))continue;
            int item=1+2*i;
            if(!Open(item))
            {
                string closed=Pair("Closed    /    "+Hours(item),"已打烊    /    "+Hours(item));
                if(use)Notice(closed);
                return closed;
            }
            if(!inside)return i==0?Pair("Walk in    /    Wildflower","欢迎光临    /    野花坊"):
                Pair("Walk in    /    Juniper Tea","欢迎光临    /    杜松茶馆");
            if(Abs(d.x)>4.27f || d.z> -6 || d.z< -10.4f)
                return Pair("Meet the owner at the counter","到柜台找店主");
            if(use)
            {
                Ask(i==0?Pair("Poppy    /    Wildflower","波比    /    野花坊"):Pair("Clover    /    Juniper Tea","可萝    /    杜松茶馆"),
                    i==0?Pair("Feel those petals. They stay cool all day, even here. The morning train brings them down from Winterglass.",
                        "摸摸这些花瓣。就算在这儿晒上一整天，它们还是凉的。每天清早，头班列车都会从霜镜王国捎来一车。"):
                        Pair("A little dried peel makes the jasmine sing. Bring me your mandarins and I’ll pay you for the whole basket.",
                        "茉莉花茶里加一小片陈皮，香气一下就出来了。你要是有橘子，我整篮都收。"),
                    pick=>{Trade(pick==0,item);Notice(shopNote);},
                    i==0?Pair("Wild bouquet    /    120 coins","野花花束    /    120 枚金币"):Pair("Jasmine tea    /    60 coins","茉莉花茶    /    60 枚金币"),
                    Pair("Sell mandarins ("+progress.fruit+")","卖出橘子（"+progress.fruit+"）"));
            }
            return i==0?Pair("E    Talk to Poppy","E    与波比交谈"):Pair("E    Talk to Clover","E    与可萝交谈");
        }
        return "";
    }

    IEnumerator BoutiqueChecks(Action<bool,string> expect,Func<string,IEnumerator> photo)
    {
        const float dt=1/30f;
        for(int i=0;i<2;i++)
        {
            var p=BayIsland.ArcadeFront(i);
            Place(p+V(0,.08f,5.48f),180);
            for(int lap=0;lap<2;lap++)
            {
                for(int n=0;n<135 && Here.z>p.z-7.19f;n++)
                {
                    BoutiqueTick(dt);Physics.SyncTransforms();
                    Move(Vector3.back,false,false,dt);
                }
                expect(!Inside && InBoutique && body.isGrounded && Here.z<p.z-6 && bay.root.gameObject.activeSelf,
                    "walk through shop door "+i+" round "+lap+" "+Here);
                if(lap==0)
                {
                    int item=1+i*2,old=Count(item);
                    yield return photo(i==0?"Wildflower":"Juniper");
                    Interact();
                    expect(page==Page.Inquiry,"in-place service "+i);
                    if(page==Page.Inquiry)Decide(0);
                    expect(Count(item)==old+1,"buy in the real city "+i);
                    yaw=0;cameraReady=false;
                    if(i==0)yield return photo("WildflowerStreet");
                    yaw=180;cameraReady=false;
                }
                for(int n=0;n<140 && Here.z<p.z+5.46f;n++)
                {
                    BoutiqueTick(dt);Physics.SyncTransforms();
                    Move(Vector3.forward,false,false,dt);
                }
                expect(!Inside && !InBoutique && Here.z>p.z+4.8f && body.isGrounded,
                    "return to the original street "+i+" "+Here);
            }
        }
    }
}
