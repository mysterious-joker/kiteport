using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // All ledger entries are part of the adventure snapshot. No PlayerPrefs, wall clock
    // or translated strings take part in resolving sales, growth or one-off rewards.
    [Serializable] public sealed class TradeData
    {
        public int guide, job, step, method, handovers, goodwill, harvests, orders, cultivated;
        public List<int> paint=new();
        public int[] digs=new int[3], lots=new int[5], beds=new int[8];
        public float[] growth=new float[8];
        public int escrow, proceeds, authenticated, challenged, soil;
    }
    TradeData Trades=>progress.trade??=new TradeData();
    bool LegendaryTreasures=>Array.TrueForAll(Trades.digs,d=>d>=3 && d!=8);
    static readonly Vector3 LetterBox=V(-6.61f,4.09f,-366.8f), BackGarden=V(-34,4,-366),
        Salon=V(-1825,1.04f,-465), Curator=Salon+V(8,0,-3.45f), Rostrum=Salon+V(-3,0,1),
        YachtDeck=V(-1816,2.09f,-444), Suite=BayIsland.Maris+V(-4,BayIsland.GalleryHeight,-10),
        Archive=Salon+V(-6.3f,0,-5), Balcony=YachtDeck+V(3.6f,2.6f,2.9f);
    static readonly Vector3[] Exhibits={YachtDeck,Suite,Archive};
    static readonly Vector3[] DigNotes={V(616,-15,571),V(-530,-38,216),V(172,32,1459)};
    static readonly Vector3[] Caches={V(591,-15,572),V(-490,-32,259),V(163,32,1471)};
    static readonly int[] DigPort={1,5,19};
    static Vector3 BedPoint(int bed)=>V(bed<4?-31.65f:-38.2f,4,-363.1f+3.2f*(bed%4));
    static string Dismiss=>Pair("Leave","离开");
    static string Retract=>Pair("Cancel","取消");
    void MakeTrade()
    {
        GardenArt();
        HarbourArt();
        DigArt();
        TradeVisuals();
    }
    string TradePrompt(bool use)
    {
        string Offer(string en,string zh,Action start)
        {
            if(use)start();
            return Pair("E    "+en,"E    "+zh);
        }
        if(At(LetterBox,1.95f))
            return Offer("Letters & local work    /    P","信箱与委托    /    P",Letter);
        if(At(Curator,2.45f))
            return Offer("Mira   ·   Keeper of disputed works","米拉   ·   藏品仲裁人",Letter);
        if(At(Rostrum,2.7f))
            return Offer("Flying Fish   ·   Auction room","飞鱼拍卖厅",SalesRoom);
        if(At(Balcony,2.5f))
            return Offer("Light table   ·   View the linings","透光台   ·   观察内衬",UpperView);
        if(At(BackGarden,2.45f))
            return Offer("Back garden   ·   Orders & supplies","后院   ·   订单与补给",GardenPost);
        if(At(BackGarden,18))
        {
            float nearest=2.06f;int bed=-1;
            for(int i=0;i<8;i++){
                float d=Vector3.Distance(Here,BedPoint(i));
                if(d<nearest){bed=i;nearest=d;}
            }
            if(bed>=0)return Offer(CropName(bed),Zh(CropName(bed)),()=>Tend(bed));
        }
        for(int i=0;i<3;i++)
        {
            int index=i;
            if(At(Exhibits[i],2.72f))
                return Offer("Viewing   ·   "+ExhibitName(i),"预展   ·   "+Zh(ExhibitName(i)),()=>InspectWork(index));
            if(At(DigNotes[i],2.9f))
                return Offer("Torn drawing","撕破的图纸",()=>Rubbing(index));
            if(At(Caches[i],2.65f))
                return Offer("Recess   ·   "+TreasureName(i),"暗格   ·   "+Zh(TreasureName(i)),()=>Recess(index));
            if(At(HomeShelf(i),1.85f))
                return Offer("Collection   ·   "+TreasureName(i),"收藏   ·   "+Zh(TreasureName(i)),()=>Shelf(index));
        }
        return "";
    }
    void TradeBoard()
    {
        Ask(Pair("P   /   Letters & local work","P   /   信件与委托"),
            Pair("These are optional. Pick a lead for directions. Your main investigation stays on the map.",
                 "有空时再去也行。选一条线索显示路线，主线仍保留在地图上。"),n=>{
                if(n==0){if(Trades.job<3)Guide(1);else Guide(2);}
                if(n==1)Ask(Pair("Torn drawings","残图"),Pair("Look for an old brass tube at each site.","找找这三处的旧黄铜卷筒。"),
                    i=>Guide(4+i),Pair("Royal gallery","王陵侧室"),Pair("Reef wreck","礁下沉船"),Pair("Icefall","冰瀑"));
                if(n==2)Ask(Pair("My routes","我的路线"),Pair("Home is in Aurelia. Walk west along the marina pier to reach the sales room.","家在奥蕾莉亚。沿码头向西走到底就是拍卖厅。"),
                    k=>Guide(k==0?3:k==1?2:0),Pair("Garden","后院"),Pair("Auction room","拍卖厅"),Pair("Hide marker","隐藏标记"));
            },Pair("Sealed letters","密函"),Pair("Treasure trails","寻宝"),Pair("Trade / Hide","交易或隐藏标记"));
    }
    void Guide(int id){Trades.guide=id;Save();}
    void TradeCompass()
    {
        if(building || sailing || page!=Page.Explore)return;
        var t=Trades;
        int k=t.guide;
        if(k<1||k>6)return;
        int i=k-4;
        var dest=k switch{
            1=>t.step==0?LetterBox:t.step==3 || t.job>=3?Curator:Exhibits[t.job],
            2=>Rostrum,3=>BackGarden,_=>t.digs[i]==0?DigNotes[i]:t.digs[i]==1?Caches[i]:t.digs[i]==8?Rostrum:HomeShelf(i)};
        string label=k switch{
            1=>t.step==0?Pair("Letter box","信箱"):t.step==3||t.job>=3?Pair("Mira","米拉"):ExhibitName(t.job),
            2=>Pair("Sales room","拍卖厅"),3=>Pair("Garden","后院"),_=>t.digs[i]==0?Pair("Drawing","残图"):TreasureName(i)};
        var d=dest-Here;
        int angle=RoundToInt(DeltaAngle(yaw,Atan2(d.x,d.z)*Rad2Deg));
        string arrow=Abs(angle)<9?"↑":angle>0?"→":"←";
        int metres=RoundToInt(d.magnitude);
        string suffix=$"    {arrow} {Abs(angle)}°"+(Abs(d.y)>6?(d.y>0?"   ↑":"   ↓")+RoundToInt(Abs(d.y)):"");
        float x=width-314, y=123;
        Plate(x,y,290,38,tint,15);
        Text(x+5,y,280,38,FrameLabel($"P    {label}   {metres} m{suffix}",$"P    {Zh(label)}   {metres}米{suffix}"),14,mint,true,TextAnchor.MiddleCenter);
        if(GUI.Button(new Rect(x,y,290,38),GUIContent.none,GUIStyle.none))Guide(0);
    }
    void ConfirmTrade(string title,string note,string button,Action act)
    {
        Ask(title,note,i=>{if(i==1)act();},Retract,button);
    }
    void StampTrade(string key,int port,int category,string en,string zh)
    {
        LogEvent("trade."+key,port,category,en,zh);
        Save();TradeVisuals();Chime();
        Notice(Pair(en,zh));
    }
}
