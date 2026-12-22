using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;
using W=WinterVista;

public sealed partial class Fernwake
{
    W winter;
    Figure sugarSeller;
    bool Sledding;
    float sledSpeed,guideStep,nextGust,looseSnow,bellWait;
    int bellSeat=-1,guideNode;
    static readonly Vector3[] Hooves={V(174,32,1437),V(174,32,1466),V(176,32,1468)};
    static readonly Vector3 IceEdge=V(286,32,1419);
    static string SnowKeeper=>Pair("Anja   /   Snow market","安雅   /   雪市");
    static string BellHorn=>Pair("The white stag cylinder","白鹿刻筒");
    static string RedKite=>Pair("Beneath the borrowed sky","借来的星空下");
    void MakeWinter()
    {
        winter=new W(bay.root,bay.paint,lightInk);
        sugarSeller=Neighbor(7,SnowKeeper,W.Market,270,.98f);
        BayIsland.Block(bay.root,W.Market+V(0,.74f,0),V(.49f,1.46f,.49f));
        RestoreIce();
        WinterTick(0);
    }
    void RestoreIce()
    {
        bay.OpenSealDoor(ReadLeaf(1));
        looseSnow=SledAvailable?1:0;
        guideNode=progress.stagSafe?Hooves.Length:0;
        winter.rope.gameObject.SetActive(!progress.stagSafe);
        winter.deer.SetPositionAndRotation(progress.stagSafe?Hooves[^1]:W.Snare,Yaw(135));
        bellSeat=-1;
        for(int i=0;i<13;i++)winter.tones[i].gameObject.SetActive(i>0 && ResolvedStop(20));
        IceShapes(0);
    }
    void IceShapes(float dt)
    {
        float approach=dt==0?1:1-Exp(-dt*7);
        for(int i=0;i<2;i++)
        {
            int turn=i==0?progress.windWest:progress.windEast;
            var t=winter.vanes[i];
            t.localRotation=Quaternion.Slerp(t.localRotation,Yaw((turn-1)*120),approach);
            for(int j=0;j<3;j++)
            {
                var sig=winter.signal[i,j].gameObject;
                if(sig.activeSelf!=(j<=turn))sig.SetActive(j<=turn);
            }
        }
        var wheel=winter.wheel;
        wheel.rotation=Quaternion.Slerp(wheel.rotation,Quaternion.Euler(0,0,180-progress.starWheel*90),approach);
        WinterRange(winter.sketch.gameObject,ResolvedStop(19));
        WinterRange(winter.sight.gameObject,bellSeat<0 && ResolvedStop(20));
        if(SledAvailable)looseSnow=MoveTowards(looseSnow,1,dt*.39f);
        WinterRange(winter.treads.gameObject,looseSnow>.12f);
        WinterRange(winter.powder.gameObject,looseSnow<1);
        winter.powder.position=V(-3.5f,-2.09f,-.39f)*SmoothStep(0,1,looseSnow);
    }
    static bool WinterRange(GameObject go,bool visible)
    {
        if(go.activeSelf!=visible)go.SetActive(visible);
        return visible;
    }
    void WinterTick(float dt)
    {
        if(BayIsland.DryVault(Here))bay.OpenSealDoor(ReadLeaf(1));
        bool camp=WinterRange(winter.details[0],At(W.Horn,480));
        bool lake=WinterRange(winter.details[1],At(W.Chart,380));
        WinterRange(winter.details[2],At(W.Market,241));
        WinterRange(winter.details[3],At(W.Refuge,312));
        if(WinterRange(sugarSeller.actor.gameObject,At(W.Market,97)))sugarSeller.Perform(dt,page==Page.Inquiry && subject==SnowKeeper);
        WinterDispatch(dt);
        if(!camp && !lake)return;
        IceShapes(dt);
        if(!Sledding && !At(winter.sled.position,50))winter.sled.SetPositionAndRotation(W.Sled,Yaw(-90));
        if(At(W.Horn,118))
        {
            nextGust-=dt;
            if(nextGust<=0)
            {
                nextGust=Lerp(12,6,storm)+Sin(time*2);
                soundscape?.IceFlute(storm>.74f?1:0,.102f*Clamp01(1.18f-(Here-W.Horn).magnitude*.009f));
            }
        }
        if(!lake)return;
        if(bellSeat>=0 && At(W.Chart,61))
        {
            bellWait-=dt;
            if(bellWait<=0)
            {
                bellWait=1.15f;bellSeat++;
                if(bellSeat==13)
                {
                    bellSeat=-1;
                    Notice(Pair("Thirteen    /    The hammer falls in silence.","第十三下   /   钟锤落下，四周寂静。"));
                }
                else{winter.tones[bellSeat].gameObject.SetActive(true);Chime();}
            }
        }
        if(At(W.Spring,80))
        {
            winter.steam.rotation=Yaw(4*time);
            winter.steam.localScale=V(1,1.1f+storm*.3f+.17f*Sin(time*1.72f),1);
        }
        winter.mugs.localScale=V(1,1+.24f*Sin(time*2.1f),1);
        if(At(winter.deer.position,46))LeadStag(dt);
    }
    void LeadStag(float dt)
    {
        var t=winter.deer;
        var target=progress.stagSafe && guideNode<Hooves.Length?Hooves[guideNode]:t.position;
        bool walking=At(t.position,11) && (t.position-target).sqrMagnitude>.015f;
        Vector3 dir=(walking?target:Here)-t.position;dir.y=0;
        if(walking || progress.stagSafe)
        {
            if(dir.sqrMagnitude>.01f)t.rotation=Quaternion.Slerp(t.rotation,Quaternion.LookRotation(dir),1-Exp(-dt*7));
            if(walking)
            {
                guideStep+=dt*7;
                t.position=Vector3.MoveTowards(t.position,target,dt*3.58f);
                if((target-t.position).sqrMagnitude<=.015f)guideNode++;
            }
        }
        for(int i=0;i<4;i++)
        {
            float deg=walking?24*Sin(guideStep+(i==0||i==3?0:PI)):0;
            winter.legs[i].localRotation=Quaternion.Euler(deg,0,0);
        }
        t.localScale=V(1,1+.008f*Sin(time*2.4f),1);
    }
    void EndSled()
    {
        Sledding=false;sledSpeed=0;vertical=-2;velocity=Vector3.zero;
        if(At(IceEdge,96))
        {
            Notice(Pair("Blue fissure on the south shore    /    A dry pair of mittens to the east","南岸有一道蓝色冰隙，东边的木屋里有干手套。"));
            LogEvent("runners",19,4,"I took the old sled run down. The tracks stop on the ice.","坐旧雪橇滑下山，雪橇印在冰面上消失了。");
        }
    }
    bool SledRide(float dt)
    {
        if(!Sledding)return false;
        var t=winter.sled;
        if((Here-t.position).sqrMagnitude>16 || ride!=null || flying){EndSled();return false;}
        // The run is bounded. The controller stays on the live terrain and
        // stops on contact with a parked vehicle or any new obstruction.
        float x=Here.x;
        float accel=SmoothStep(0,1,InverseLerp(347,416,x));
        sledSpeed=MoveTowards(sledSpeed,4+21*accel,dt*8.7f);
        var from=W.Run(x);
        var next=W.Run(x-dt*sledSpeed);
        var goal=Quaternion.LookRotation((next-from).normalized);
        float turn=goal.eulerAngles.y;
        if(!freeLook)
        {
            yaw=LerpAngle(yaw,turn,1-Exp(-4*dt));
            pitch=Lerp(pitch,15,1-Exp(-2*dt));
        }
        body.Move(next-Here+V(0,-.12f,0));
        t.SetPositionAndRotation(Here,Quaternion.Slerp(t.rotation,goal,1-Exp(-11*dt)));
        body.transform.rotation=Yaw(turn);
        if(Here.x<=349 || dt>.001f && Here.x>=x-.001f && sledSpeed>1)EndSled();
        return true;
    }

    string WinterPrompt(bool use)
    {
        if(Sledding)return Pair("Space    /    Step off the sled","空格    /    下雪橇");
        if(Here.z<1040 || ride!=null || flying)return "";
        if(At(W.Desk,2.18f))
        {
            if(use)Ask(Pair("Vey’s field desk","薇雅的考察桌"),Pair("In a small, uneven hand. “The west mirror is for listening. The distant lake is for looking. If you find my red mitten, leave it with Anja!”","一行歪歪扭扭的小字。「西冰镜用来听。远处的借星湖用来看。要是你捡到我的红手套，就交给安雅！」"),null);
            return Pair("E    Vey’s notebook","E    薇雅的笔记");
        }
        if(At(W.Soup,2.47f))
        {
            if(use)
            {
                progress.health=100;
                Save();Chime();Notice(Pair("Hot broth   /   Health restored","热汤暖身   /   生命已恢复"));
            }
            return Pair("E    Soup by the fire   /   Free","E    炉边喝汤   /   免费");
        }
        if(At(W.Horn,3.8f))
        {
            if(use)PlayCylinder();
            return Pair("E    Wind the scratched cylinder","E    转动划痕斑驳的刻筒");
        }
        for(int i=0;i<2;i++)
            if(At(W.Vane(i),3.4f))
            {
                if(use)TurnIce(i);
                return i==0?Pair("E    West vane","E    西风标"):Pair("E    East vane","E    东风标");
            }
        if(At(winter.sled.position,2.62f) && winter.sled.position.x>354)
        {
            if(use)
            {
                if(!SledAvailable)Notice(Pair("Snow binds the runners. The listening horn is under red canvas to the east.","雪封住了滑条。东边的红帐篷里有只听音筒。"));
                else
                {
                    Sledding=true;sledSpeed=0;freeLook=recentering=false;
                    velocity=Vector3.zero;vertical=0;
                }
            }
            return SledAvailable?Pair("E    Sled down to the lake","E    乘雪橇滑到湖边"):Pair("E    Check the buried sled","E    查看被埋的雪橇");
        }
        if(At(W.Chart,5))
        {
            if(use)TurnStars();
            return Pair("E    Turn the brass star chart","E    转动黄铜星盘");
        }
        if(At(IceEdge,5) || At(V(302,32,1458),12))
        {
            if(use)
            {
                LogEvent("kite",20,0,"On the lake, a kite with a red eye points north. Our sky has no such stars.","湖里那只红眼风筝朝北。我们的天上没有这样的星。");
                Ask(Pair("A kite in the ice","冰中的风筝"),Pair("The red eye points north. In the fissure on the south shore a second kite waits, engraved in brass. Its shorter wing points east.","红眼朝北。南岸的冰隙里，还有一只刻在黄铜上的风筝。它的短翼指向东。"),null);
            }
            return Pair("E    Read the reflection","E    细看星影");
        }
        if(At(W.Spring,5.5f))
        {
            if(use)
            {
                RefillBoth();Chime();
                LogEvent("mineral",20,4,"Under the frozen falls, warm water brings back my strength and spirit.","冰瀑下的温泉让我恢复了生命和灵力。");
                Notice(Pair("The mineral spring restores health and spirit.","温泉恢复了生命和灵力。"));
            }
            return Pair("E    Bathe in the hidden spring","E    泡一泡隐泉");
        }
        if(At(winter.deer.position,3) && !progress.stagSafe)
        {
            if(use)LooseStag();
            return Pair("E    Help the white stag","E    解救白鹿");
        }
        if(At(W.Refuge,4.2f))
        {
            if(use)Ask(Pair("Dry mittens","烘干的手套"),progress.stagSafe?
                Pair("Two little hoof prints in the spilled sugar. Somebody has been back for seconds.","打翻的糖上有两枚小蹄印。有人回来添第二杯了。"):
                Pair("The surveyor left tea steeping. A wet note says, “Count the hoof prints on the southwest shore. The prints end at a red survey line.”","测量员走时，壶里还泡着茶。湿漉漉的纸条上写着：「去西南岸数数蹄印。蹄印尽头有根红色测量绳。」"),null);
            return Pair("E    Warm your hands","E    捧杯暖手");
        }
        if(At(W.Lookout,4))
        {
            if(use)
            {
                if(daylight>.4f)Notice(Pair("Come back after dusk. N changes the hour.","天暗了再来吧。按 N 可切换昼夜。"));
                else
                {
                    LogEvent("curtain",19,4,"On the east rim, the lights fold as if the wind turned a page.","东崖上的极光折了起来，仿佛风翻了一页书。");
                    yaw=-26;pitch=-29;
                    Notice(storm>.75f?Pair("Between gusts the sky turns violet.","雪暂歇，天幕泛起紫色。"):Pair("The lights fold inward like a page.","极光像书页一样向内折去。"));
                }
            }
            return Pair("E    Aurora overlook","E    观赏极光");
        }
        if(At(W.Market,3.52f))
        {
            if(use)Ask(SnowKeeper,Pair("Grandmother says the ice remembers every sound it hears. Vey asked if it would remember silence, too. She left a note at the red tent northeast of the castle.","祖母说，冰听过的声音，永远不会忘。薇雅偏问，它记不记得寂静。她在城堡东北的红帐篷里留了笔记。"),
                i=>{
                    if(i!=0)return;
                    if(progress.coins<160){Notice(Pair("A star pear costs 160 coins.","星梨要160 枚金币。"));return;}
                    progress.coins-=160;progress.pears++;
                    LogEvent("snowpear",2,5,"Anja wraps each star pear in last summer’s leaves.","安雅用去年夏天的叶子包星梨。");
                    Chime();Notice(Pair("Anja wraps a star pear for the road.","安雅包好一颗星梨，给你路上吃。"));Save();
                },Pair("Star pear  /  160 coins","星梨  /  160 枚金币"),Pair("Just looking","先逛逛"));
            return Pair("E    Snow market    /    Anja","E    雪市    /    安雅");
        }
        return "";
    }
}
