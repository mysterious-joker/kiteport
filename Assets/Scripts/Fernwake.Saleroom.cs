using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    static string TreasureName(int i)=>i switch{
        0=>Pair("Sun scarab","日轮圣甲虫"),1=>Pair("Pilot's nacre","领航员的珠母"),_=>Pair("Glass antler","琉璃鹿角")};
    static readonly int[] FindValue={2100,4900,12800};
    static Vector3 HomeShelf(int i)=>V(-34+2.3f*i,4,-349.3f);
    void Rubbing(int i)
    {
        var t=Trades;
        if(t.digs[i]>1){Shelf(i);return;}
        var clue=i switch{
            0=>Pair("The torn plan marks a scarab west of this tube, below the sealed niches. The intact half of the wing points up to the sun.",
                    "残图上，卷筒西侧墓龛下方标着圣甲虫。完好的半翼朝上，指向太阳。"),
            1=>Pair("The wreck's manifest lists a shipment to the shell repair shop northeast. A pilot marked its catch with the tide just before high water. The line climbs.",
                    "沉船货单上写着东北方的贝壳修理铺。领航员在锁扣上标出满潮前的位置。潮线正在升高。"),
            _=>Pair("A ranger sketched two antlers behind the icefall. The hollow tine, with a perfect circle in its heart, is a key. The solid one anchors the arch.",
                    "护林员画了冰瀑后的两枝鹿角。中心有圆孔的空心枝是钥匙，实心枝支撑着拱顶。")};
        Ask(TreasureName(i),clue,n=>{
            if(n==0){t.digs[i]=1;t.guide=4+i;StampTrade("sketch."+i,DigPort[i],0,clue,Zh(clue));}
        },Pair("Keep the sketch","收好残图"),Dismiss);
    }
    void Recess(int i)
    {
        var t=Trades;string title=TreasureName(i);
        if(t.digs[i]==0){
            Ask(title,Pair("A broken brass cap. I need the matching drawing from the survey tube.","黄铜盖断成了两半。测绘卷筒里的残图能告诉我该怎么办。"),_=>Guide(i+4),Pair("Find drawing","寻找残图"));return;
        }
        if(t.digs[i]>1){Shelf(i);return;}
        var action=i switch{
            0=>Pair("The scarab has a loose wing. Match the intact half. The sun is above the niches.","圣甲虫一侧翅膀松动了。让它和完好的半边对齐，太阳在壁龛上方。"),
            1=>Pair("A float slides along three tide marks. The sketch shows rising water.","浮标沿三条潮线滑动。图上画的是涨潮。"),
            _=>Pair("The ring fits the core of a tine. One tine carries the arch, the other has a round hole.","圆环能扣进角枝。一枝托着拱顶，另一枝中间有圆孔。")};
        Ask(title,action,n=>{
            if(n==2)return;
            if(n!=(i==1?0:1)){
                Ask(title,Pair("It catches halfway. Compare the shape with your drawing in L.","卡住了。打开 L，对照残图上的形状。"),_=>Recess(i),Pair("Try again","再试一次"));return;}
            t.digs[i]=2;t.guide=0;
            StampTrade("found."+i,DigPort[i],4,title+" recovered. Choose its future on the garden shelf at home.", "找到了"+Zh(title)+"。回家后可在花园展台决定它的去向。");
            Shelf(i);
        },i==0?Pair("Lower wing","压低翅膀"):i==1?Pair("Lift float","抬高浮标"):Pair("Solid tine","实心枝"),
          i==0?Pair("Raise wing","抬高翅膀"):i==1?Pair("Lower float","压低浮标"):Pair("Hollow tine","空心枝"),Dismiss);
    }
    void Shelf(int i)
    {
        var t=Trades;int state=t.digs[i];string title=TreasureName(i);
        if(state<2)
        {
            var site=i switch{0=>Pair("Sun Kings' Road, side gallery","太阳王大道的陵墓侧室"),1=>Pair("Pearl Sanctuary, sunken hull","珍珠圣殿的沉船"),_=>Pair("Icefall below the pass","山口下的冰瀑")};
            Ask(title,Pair("A brass survey tube. "+site+".","在"+Zh(site)+"找黄铜测绘卷筒。"),_=>Guide(4+i),Pair("Follow trail","追踪线索"));return;
        }
        if(state>2){
            string summary=state switch{
                3=>Pair("The original rests in my garden.","原件留在我的花园。"),5=>Pair("The museum holds the original. This is my study copy.","原件已捐给博物馆，我留了一件研究用的复制品。"),
                6=>ReturnNote(i),8=>Pair("My consignment is ready to settle at the Flying Fish.","飞鱼拍卖厅有一笔委托款等我领取。"),
                _=>Pair("Sold. A cast remains on my garden shelf.","已售出，花园展台保留了复制品。")};
            Ask(title,summary,_=>{if(state==8)Guide(2);},state==8?Pair("Mark auction","标记拍卖厅"):Dismiss);return;
        }
        int value=FindValue[i];
        Ask(title,Pair($"Sale value {value}. One decision per original. Keep it at home, or leave a labeled cast and pass it on. You may also consign it on the pier. All choices count toward mastery.",
                       $"售价 {value}。每件原品只能处置一次。可在家收藏，也可留下有标记的复制品，把原件送走。码头还可寄售。任何选择都计入精通。"),n=>{
            if(n==0)ChooseFate(i,3);
            if(n==1)ChooseFate(i,4);
            if(n==2)Ask(title,Pair($"A museum gift earns trust and {value/2}. Returning it earns two trust and a family letter. A consignment is paid on collection.",
                    $"捐赠可得信任与 {value/2} 补助。归还可得两点信任和一封家书。寄售需到拍卖厅领取款项。"),k=>{
                    if(k==2)Guide(2);else ChooseFate(i,5+k);
                },Pair("Donate","捐赠"),Pair("Return","归还"),Pair("Mark auction","标记拍卖厅"));
        },Pair("Exhibit","在家收藏"),Pair("Sell","出售"),Pair("Other paths","其他去向"));
    }
    static string ReturnNote(int i)=>i switch{
        0=>Pair("The stonemason writes, ‘That little beetle was the first thing my mother carved without a guide.’","石匠来信写道：“那只小甲虫，是妈妈第一次不用样板刻出来的。”"),
        1=>Pair("The pilot sends a pressed fan of kelp. ‘My sister's initials under the hinge. I knew it.’","领航员寄来一片压平的海藻：“合页下面是妹妹的名字。我就知道。”"),
        _=>Pair("A child writes, ‘The old stag is whole again. We left a lantern out for you.’","孩子来信：“老鹿终于完整了。我们给你留了一盏灯。”")};
    void ChooseFate(int i,int state)
    {
        int due=state==4?FindValue[i]:state==5?FindValue[i]/2:0;
        var decision=state switch{3=>Pair("Keep original","保留原件"),4=>Pair("Sell original","出售原件"),5=>Pair("Donate","捐赠"),_=>Pair("Return","归还")};
        ConfirmTrade(TreasureName(i),Pair($"Permanent decision. {decision}. Payment {due}. Other options close.",
            $"确认{Zh(decision)}，获得 {due} 金币。其他去向将永久关闭。"),decision,()=>{
                if(Trades.digs[i]!=2)return;
                Trades.digs[i]=state;Trades.guide=0;
                Trades.goodwill+=Max(0,state-4);
                if(due>0)Credit("find."+i,due);
                string note=state==6?ReturnNote(i):Pair(TreasureName(i)+"   ·   "+decision+"   +"+due,Zh(TreasureName(i))+"   ·   "+Zh(decision)+"   +"+due);
                StampTrade("fate."+i,DigPort[i],4,note,Zh(note));
            });
    }

    // Lot states are 0 available, 1 funded, 2 won, 3 collected. Consignment
    // occupies relic state 8 until settled and is never listed among player bids.
    static readonly int[] PaintFor={-1,-1,4,6,1};
    static readonly int[] Reserves={440,1350,1100,2400,2750};
    static string LotName(int i)=>i switch{
        0=>Pair("Lot 01   ·   The third crown","拍品 01   ·   第三顶冠冕"),1=>Pair("Lot 02   ·   September Sea","拍品 02   ·   九月海"),
        2=>Pair("M240i   ·   Scarab green","M240i   ·   甲虫绿"),3=>Pair("S680   ·   Onyx & gold","S680   ·   黑曜金"),_=>Pair("750S   ·   Violet tide","750S   ·   紫潮")};
    void SalesRoom()
    {
        var t=Trades;
        int open=Array.FindIndex(t.lots,x=>x is 1 or 2);
        int consigned=Array.IndexOf(t.digs,8);
        Ask(Pair("Flying Fish   /   Auctions","飞鱼拍卖厅"),Pair($"Wallet {progress.coins}    Escrow {t.escrow}    Trust {t.goodwill}. A 10% fee applies to winning bids and successful sales. Works, antiques and three numbered car finishes.",
            $"余额 {progress.coins}    托管 {t.escrow}    信任 {t.goodwill}。成交后买卖双方各付 10% 佣金。画作、古物与三款限量车漆。"),
            n=>{if(n==0)Lot(open>=0?open:0);
                else if(n==1)Consign(consigned>=0?consigned:Array.IndexOf(t.digs,2));},
                open>=0?Pair("My bid","我的出价"):Pair("Inspect lots","查看拍品"),consigned>=0?Pair("Collect sale","领取售款"):Pair("Consign","寄售"),Dismiss);
    }
    void Consign(int i)
    {
        if(i<0){Ask(Pair("Consignment","寄售"),Pair("Only unassigned finds from the three surveys qualify. Your book and vehicles stay with you.","只收三次考察中还没决定去向的藏品。石书与车均不可寄售。"),_=>TradeBoard(),Pair("Survey map","考察地图"));return;}
        var t=Trades;int gross=FindValue[i]+(t.goodwill>=2?1000:500),fee=gross/10,net=gross-fee;
        if(t.digs[i]==8)net=t.proceeds;
        if(t.digs[i]==8){
            ConfirmTrade(TreasureName(i),Pair($"Sold for the guaranteed net of {net}. My replica stays home.",$"已售出，保底净收益 {net}。家中留有复制品。"),Pair("Collect","收款"),()=>{
                if(t.digs[i]!=8 || progress.paid.Contains("find."+i))return;
                t.digs[i]=7;t.proceeds=t.guide=0;
                Credit("find."+i,net);
                StampTrade("settle."+i,6,5,TreasureName(i)+"   ·   Net +"+net,Zh(TreasureName(i))+"   ·   净收入 +"+net);
            });return;
        }
        Ask(TreasureName(i),Pair($"Firm offer {gross} less {fee} fee. Guaranteed net {net}. The buyer takes the original now. All other outcomes close. Return to this desk to collect.",
            $"报价 {gross}，佣金 {fee}，保底到手 {net}。买家立即取走原件，其他去向关闭。回此柜台收款。"),n=>{
            if(n==1 && t.digs[i]==2 && t.proceeds==0){
                t.digs[i]=8;t.proceeds=net;
                StampTrade("consign."+i,6,5,"Sale confirmed. Collect "+net+" at the auction desk.","成交。请到拍卖台领取 "+net+" 金币。");
            }
            if(n==2){for(int j=1;j<=3;j++){int k=(i+j)%3;if(t.digs[k]==2){Consign(k);return;}}}
        },Retract,Pair("Consign","确认寄售"),Pair("Next find","下一件"));
    }
    void Lot(int i)
    {
        var t=Trades;string name=LotName(i);
        int next=(i+1)%t.lots.Length;
        if(t.lots[i]==3){
            Ask(name,Pair("Collected. This edition has closed.","已取走，此编号不再出售。"),_=>Lot(next),Pair("Next lot","下一件"));return;
        }
        if(t.lots[i]==1){
            int bid=t.escrow;
            Ask(name,Pair($"Held {bid}, fee included. Withdraw now for a full refund or call the sale. A higher house bid releases your funds.",
                $"含佣金已托管 {bid}。现在可撤回全部款项，或落槌。若对方出价更高，将全额退回。"),n=>{
                if(n==0||t.lots[i]!=1)return;
                bool win=n==2 && bid>=Reserves[i]*11/10;
                t.lots[i]=win?2:0;
                if(!win){progress.coins=(int)Math.Min(int.MaxValue,(long)progress.coins+bid);if(n==2)t.challenged|=1<<i;}
                t.escrow=0;Save();Chime();
                Notice(win?Pair("Hammer down. Collect at the desk.","成交。请回柜台领取。"):n==1?Pair("Withdrawn. Funds released.","已撤回，托管款原路退回。"):Pair("Outbid. Full refund. Try the upper limit.","被人超过，已全额退回。试试最高限额。"));
            },Dismiss,Pair("Withdraw","撤回"),Pair("Call the sale","落槌"));return;
        }
        if(t.lots[i]==2){
            ConfirmTrade(name,Pair("Paid in full. Collect once. Artwork goes to the garden and the finish goes on the car at next summon.","款已付清。艺术品会陈列在花园，车漆在下次召唤时生效。"),Pair("Collect","领取"),()=>{
                if(t.lots[i]!=2)return;
                t.lots[i]=3;
                if(i>=2 && !t.paint.Contains(PaintFor[i]))t.paint.Add(PaintFor[i]);
                StampTrade("lot."+i,6,5,name+"   ·   Collected",Zh(name)+"   ·   已领取");
            });return;
        }
        int top=Reserves[i],bidLimit=top*11/10;
        bool known=(t.authenticated&(1<<i))!=0;
        string label=known?EvidenceForLot(i):i==0?Pair("Ancient crown? The plain seam resembles a stage crown on Linnet.","古老冠冕？笔直的接缝很像红雀号上的道具。"):i==1?Pair("Signed linocut. Check the edition.","有签名的版画，请检查版号。"):Pair("Paint only. Vehicle required.","仅车漆，须已拥有相应车型。");
        Ask(name,Pair($"{label}\nBid limit {top} plus fee {top/10}. Maximum debit {bidLimit}. Check provenance before bidding. No resale.",
            $"{Zh(label)}\n上限 {top}，另加佣金 {top/10}，最多扣 {bidLimit}。出价前建议查验来源。不得转售。"),n=>{
            if(n==2){Lot(next);return;}
            if(n==0){t.authenticated|=1<<i;Save();Lot(i);return;}
            if(i>=2 && !OwnCar(PaintFor[i])){Notice(Pair("Own the matching car first.","请先拥有对应车型。"));return;}
            Ask(name,Pair($"Wallet {progress.coins}. A rival has left a sealed bid. Choose a ceiling. If you win, this is what you pay. If you lose, pay nothing.",
                $"余额 {progress.coins}。对手已密封投标。选择出价上限，中标按该金额支付，落标全额退款。"),k=>{
                    if(k==0)return;
                    int price=k==1?top-100:top;
                    int fee=price/10,cost=price+fee;
                    if(progress.coins<cost){Notice(Pair("Insufficient funds","余额不足"));return;}
                    ConfirmTrade(name,Pair($"Hold {price} + {fee} fee. Wallet {progress.coins} → {progress.coins-cost}. Return to call the sale. No further charges.",
                        $"托管 {price}，另含佣金 {fee}。余额 {progress.coins} → {progress.coins-cost}。回柜台落槌，无后续收费。"),Pair("Fund bid","托管出价"),()=>{
                        if(t.lots[i]!=0 || t.escrow!=0 || progress.coins<cost)return;
                        t.escrow=cost;t.lots[i]=1;progress.coins-=cost;Save();Chime();
                        Notice(Pair("Bid held. Return to call the sale.","款项已托管，回柜台落槌。"));
                    });
                },Retract,(top-100).ToString(),top.ToString());
        },Pair("Inspect","鉴定"),Pair("Bid","出价"),Pair("Next lot","下一件"));
    }
    static string EvidenceForLot(int i)=>i switch{
        0=>Pair("Replica. Fresh silicone in the seam bears this year's theatre seal. Worth 120 for the brass.","仿品。接缝内的新硅胶上有今年的剧团印章。黄铜仅值 120。"),
        1=>Pair("Print 2/8. Both halves of the artist's blind stamp align. Insured for 1,650.","版号 2/8。艺术家的两半钢印吻合。保额 1,650。"),
        _=>Pair("Factory swatch, numbered 1/1. Finish goes on the same model at next summon.","原厂色板，编号 1/1。下次召唤时给对应车型上漆。")};
}
