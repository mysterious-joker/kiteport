using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    readonly struct CoastLeg
    {
        public readonly Vector3 p;
        public readonly string prompt;
        public CoastLeg(float x,float z,string en,string zh,float y=5.14f)
        {p=V(x,y,z);prompt=Pair(en,zh);}
    }
    static readonly CoastLeg[] coastRun={
        new(-1627,-203,"South · lifeguard lane","向南 · 救生塔小径"),
        new(-1634,-387,"Follow the palms","沿棕榈大道前行"),
        new(-1657,-559,"Pass the wheel","经过摩天轮"),
        new(-1628,-690,"Slow down · turn right onto the bridge","减速 · 右转上桥"),
        new(-1713,-684,"Over the north causeway","驶过北堤桥",10),
        new(-1831,-695,"Left at the island","到岛上左转"),
        new(-1839,-762,"Follow the canal past the showroom","沿运河驶过车行"),
        new(-1835,-828,"Left at the lighthouse","在灯塔处左转"),
        new(-1713,-840,"Take the south causeway","走南堤桥",10),
        new(-1538,-832,"Downtown · straight across the lights","经过红绿灯，直行进入市中心"),
        new(-1412,-832,"Slow down · turn right up the ramp","减速 · 右转上坡道"),
        new(-1409,-889,"Up to the roof","驶往屋顶",17),
        new(-1409,-931,"Park on the roof · hold Space","在屋顶停车 · 按住空格",23.1f)
    };
    int coast=-1;
    void GarageTick(float dt)
    {
        bay.chronosField=ClockField;
        bay.SignatureTick(Here,time,Day,storm);
        CrewTick(dt);
        bool nearby=At(Starling,showFloor?227:195);
        if(showFloor!=nearby){showFloor=nearby;Arrange();}
        if(eventType!=0){RaceTick(dt);return;}
        if(InTestDrive)
        {
            if(page==Page.Explore && (loanTime-=dt)<=0)ReturnDemo();
            return;
        }
        if(coast<0 || ride==null || Afloat || !At(coastRun[coast].p,coast==coastRun.Length-1?12:17))return;
        if(coast<coastRun.Length-1){coast++;return;}
        if(Abs(mph)>.5f)return;
        int purse=Purse(0);
        coast=-1;progress.coastRuns++;progress.coins=(int)System.Math.Min((long)progress.coins+purse,int.MaxValue);
        LogEvent("coast",6,2,"Delivered the first road report from the rooftops of Meridian.","在子午港的屋顶交付了第一份试车报告。");
        Chime();Save();Notice(Pair("Coast run complete   /   +"+purse+" coins","海岸试车完成   /   +"+purse+" 金币"));
    }
    void GarageRibbon()
    {
        if(eventType!=0){RaceRibbon();return;}
        if(ride && model>=42 && !InTestDrive)PowerRibbon();
        if(InTestDrive)
        {
            int seconds=CeilToInt(loanTime);
            Hint(Pair("Test drive  "+seconds+" s    /    E  Return to Starling Key","剩余试驾 "+seconds+" 秒    /    E  返回椋鸟岛"),height-138,540,amber);return;
        }
        if(coast<0)return;
        var leg=coastRun[coast];
        var delta=leg.p-Here;
        int distance=RoundToInt(delta.magnitude);
        float bearing=DeltaAngle(ride?heading:yaw,Atan2(delta.x,delta.z)*Rad2Deg);
        string arrow=distance<10?"":Abs(bearing)<22?"↑":Abs(bearing)>154?"↓":bearing>0?"→":"←";
        string tail="    "+arrow+"    "+distance+" m     "+(coast+1)+" / "+coastRun.Length;
        Hint(Pair(leg.prompt+tail,Zh(leg.prompt)+tail),height-138,635,mint);
    }
}
