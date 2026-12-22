using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Each crop has a permanent bed, named seed source and its own cycle.
    // Only moving in the world counts. Sleeping, N, loading and idle frames
    // yield no growth, and a ripe crop waits without stacking harvests.
    bool SeedAvailable(int i)=>developerMode || i<2 || Seen(SeedPorts[i]);
    static readonly int[] SeedPorts={16,16,1,19,11,8,11,20};
    static readonly int[] Seasons={145,211,400,611,486,752,382,866};
    static readonly int[] Prices={145,160,210,265,245,320,215,345};
    static string CropName(int i)=>i switch{
        0=>Pair("Medicinal apple","药用红苹果"),1=>Pair("Star pear","星梨"),2=>Pair("Desert gold cactus","金沙仙人掌"),3=>Pair("Crystal flower","水晶花"),
        4=>Pair("Luminous vine","辉光藤"),5=>Pair("Immortal peach","蟠桃"),6=>Pair("Lantern mushroom","灯笼菇"),_=>Pair("Ice flower","冰花")};
    static string Customer(int i)=>i switch{
        0=>Pair("Rue   ·   Dispensary","芸香   ·   药房"),1=>Pair("Sol   ·   Kitchen","索尔   ·   厨房"),_=>Pair("Ivo   ·   Research","伊沃   ·   研究所")};
    static readonly int[] SeedOrders={0,1,2,6,3,5,4,7};
    int OrderIndex{
        get{
            int count=0;
            foreach(int n in SeedOrders)if(SeedAvailable(n))count++;
            int due=Trades.orders%count;
            foreach(int n in SeedOrders)if((SeedAvailable(n)) && due--==0)return n;
            return 0;
        }
    }
    int PriceFor(int i)=>i==OrderIndex?Prices[i]+230:Prices[i];
    int CropDuration(int i)=>i==0 && (Trades.cultivated&1)==0?35:Seasons[i];
    Vector3 lastGardener;
    void TradePlay(float elapsed)
    {
        var t=Trades;
        float distance=(Here-lastGardener).sqrMagnitude;
        lastGardener=Here;
        if(distance<.04f*elapsed*elapsed || distance>100 || elapsed<=0)return;
        for(int i=0;i<t.beds.Length;i++)if(t.beds[i]==2)
        {
            t.growth[i]+=Min(elapsed,.12f);
            if(t.growth[i]<CropDuration(i))continue;
            t.beds[i]=3;
            TradeVisuals();
            if(i==OrderIndex)Notice(Pair("Ready in the garden   ·   "+CropName(i),"后院可采收   ·   "+Zh(CropName(i))));
        }
    }
    void GardenPost()
    {
        int i=OrderIndex;
        var t=Trades;string name=CropName(i);
        var order=Customer(t.orders%3);
        Ask(order,Pair($"Order for {name}  ·  {PriceFor(i)}. Sell from its bed. Seeds travel home when you visit a region. Bring me a harvest from all eight beds for 2,500. Soil packs speed up growth.",
            $"收购{Zh(name)}，出价 {PriceFor(i)}。在花床交货。到访各地即可带回种子。种齐八种，另奖 2,500。肥土能加快生长。"),n=>{
            if(n==0){
                ConfirmTrade(order,Pair($"One compost pack, 85 coins. Apply after watering for 60 active seconds of growth. Wallet {progress.coins}.",
                    $"肥土一包 85 金币。浇水后施肥，增加 60 秒生长进度。余额 {progress.coins}。"),Pair("Buy 85","购买 85"),()=>{
                    if(progress.coins<85){Notice(Pair("Insufficient funds","余额不足"));return;}
                    progress.coins-=85;t.soil++;Save();Chime();
                    Notice(Pair("Compost in shed   ·   "+t.soil,"工具棚的肥土   ·   "+t.soil));
                });
            }
            if(n==1){
                int count=0;for(int j=0;j<8;j++)if((t.cultivated&(1<<j))!=0)count++;
                if(count==8 && Credit("garden.all",2500)){
                    t.goodwill++;
                    StampTrade("all",16,2,"Eight harvests. My garden won the seed exchange prize. +2,500","八种作物都收获了。我的花园赢得了种子交换会大奖。+2,500");
                }else Notice(Pair($"Harvested species   {count}/8   ·   Orders {t.orders}",$"收获种类   {count}/8   ·   订单 {t.orders}"));
            }
        },Pair("Buy compost","购买肥土"),Pair("Prize   /   Progress","领奖与进度"),Dismiss);
    }
    void Tend(int i)
    {
        var t=Trades;
        var plant=CropName(i);
        int state=t.beds[i];
        if(state==0)
        {
            int port=SeedPorts[i];
            if(!SeedAvailable(i)){
                var where=PlaceLabel(port);
                Ask(plant,Pair("No seeds yet. Explore "+where+" to bring home a cutting.","还没有种子。去"+Zh(where)+"探索就能带回插条。"),null);return;
            }
            string bed=i==2?Pair("Warm wall","暖墙边"):i==7?Pair("Shade cloth","遮阳棚"):Pair("Raised bed","高畦");
            Ask(plant,Pair($"{bed}. Sow here for free. Water once, then explore. Harvest after {CropDuration(i)} seconds of travel.",
                $"{Zh(bed)}。免费播种，浇水一次后再去探险。累计移动 {CropDuration(i)} 秒就能收获。"),n=>{
                if(n!=0 || t.beds[i]!=0)return;
                t.beds[i]=1;t.growth[i]=0;
                StampTrade("sow."+i,16,4,"I planted "+plant+". Water this bed.","我种下了"+Zh(plant)+"。要给它浇水。");
            },Pair("Plant","种下"),Dismiss);return;
        }
        if(state==1 || state==2)
        {
            int left=CeilToInt(CropDuration(i)-t.growth[i]);
            var line=state==1?Pair("The soil is pale. The rain barrel is full.","土有些发白了。雨水桶满着呢。"):
                Pair($"{left} seconds of travel left. Resting doesn't grow crops. Compost packs left {t.soil}. One pack saves up to 60 seconds.",
                    $"还需移动 {left} 秒。睡觉不会让作物生长。剩余肥土 {t.soil} 包，每包最多缩短 60 秒。");
            Ask(plant,line,n=>{
                if(n!=0 || t.beds[i]!=state)return;
                if(state==2){
                    if(t.soil<1){Notice(Pair("Buy compost at the garden post.","可到后院订单架购买肥土。"));return;}
                    ConfirmTrade(plant,Pair("Use one compost pack?","使用一包肥土？"),Pair("Apply","施肥"),()=>{
                        if(t.beds[i]!=2||t.soil<1)return;
                        // At least one minute of a full season still requires actual travel.
                        float gain=Min(60,CropDuration(i)-t.growth[i]-Min(60,CropDuration(i)));
                        if(gain<=0){Notice(Pair("The roots need time. Walk a little.","根系还需要些时间。去走走吧。"));return;}
                        t.soil--;t.growth[i]+=gain;Save();Chime();
                    });return;
                }
                t.beds[i]=2;
                TradeVisuals();Save();Chime();
                Notice(Pair("Watered. Come back after exploring.","浇好了，探索后再回来看看。"));
            },state==1?Pair("Water","浇水"):Pair("Apply compost","施肥"),Dismiss);return;
        }
        if(state==3)
        {
            Ask(plant,Pair("Pick and keep the harvest here. You can decide what to do with it later.","采收后可先留在田边，稍后再决定如何使用。"),n=>{
                if(n!=0 || t.beds[i]!=3)return;
                t.beds[i]=4;t.cultivated|=1<<i;t.harvests++;
                StampTrade("crop."+i,16,4,"My first harvest   ·   "+plant,"第一次收获   ·   "+Zh(plant));
                Tend(i);
            },Pair("Harvest","采收"),Dismiss);return;
        }
        int value=PriceFor(i);
        string offer=i==OrderIndex?Customer(t.orders%3):Pair("Market stall","市集摊位");
        string use=i==0?Pair("Apple to bag","苹果装袋"):i==1?Pair("Pear to bag","星梨装袋"):i==5?Pair("Heal fully","恢复全部生命"):Pair("Spirit  +45","灵力  +45");
        Ask(plant,Pair($"{offer} offers {value} coins. A display keeps this bed occupied. You can retrieve it later.",
            $"{Zh(offer)}出价 {value} 金币。陈列时会占用花床，之后可以取回。"),n=>{
            if(t.beds[i]!=state)return;
            if(n==2){t.beds[i]=state==5?4:5;Save();TradeVisuals();return;}
            if(n==1){
                if(i==0)progress.apples++;
                else if(i==1)progress.pears++;
                else if(i==5)progress.health=100;
                else progress.spirit=Min(100,progress.spirit+45);
                t.beds[i]=0;Save();TradeVisuals();Chime();Notice(use);return;
            }
            ConfirmTrade(offer,Pair($"Sell {plant} for {value}? This uses the harvest.",$"以 {value} 金币卖掉本次收获的{Zh(plant)}？"),Pair("Sell","出售"),()=>{
                if(t.beds[i]!=state || value!=PriceFor(i))return;
                if(i==OrderIndex)t.orders++;
                t.beds[i]=0;
                progress.coins=(int)Math.Min(int.MaxValue,(long)progress.coins+value);
                StampTrade("first.sale."+i,16,2,plant+"    +"+value,Zh(plant)+"    +"+value);
            });
        },Pair("Sell   "+value,"出售   "+value),use,state==5?Pair("Take down","取下"):Pair("Display","陈列"));
    }
}
