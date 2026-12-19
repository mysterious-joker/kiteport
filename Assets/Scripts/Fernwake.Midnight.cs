using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    static readonly int[] ContractPay={3000,6000,12000};
    static string ExhibitName(int i)=>i switch{
        0=>Pair("Yacht crowns","游艇上的冠冕"),1=>Pair("Maris 22","海澜酒店 22 楼"),_=>Pair("Private gallery","私人画廊")};
    static string Drawing(int job)=>job switch{
        0=>Pair("Charity show aboard Linnet. The orphanage lent one crown. Its maker hid a crescent patch inside the band. The other two are stage pieces. Bring the loan back to Mira at the end of the pier.",
                "红雀号慈善展有三顶冠冕。孤儿院借出的那顶，工匠曾在内环补过一弯新月。其余都是道具。请把原件交给栈桥尽头的米拉。"),
        1=>Pair("Maris, floor 22. The pilot's lost enamel chart was painted from a ship. From the sea, her lighthouse was to the LEFT of the rising sun. Mirrors reverse that view.",
                "海澜酒店 22 楼。领航员丢失的珐琅画是在船上画的。从海上看，灯塔在朝阳左侧。镜子里的位置恰好相反。"),
        _=>Pair("Private room, south end of the sales pavilion. The foundry's ledger predates the third casting. Compare all three stamps with the page from Maris. Look for the die that cracked during the second pour.",
                "拍卖厅南侧私人展室。铸坊账本记在第三次浇铸之前。把三枚印章与海澜酒店带回的纸页比一比，找出第二次浇铸时开裂的那枚。")};

    void Letter()
    {
        var t=Trades;
        int job=t.job;
        if(job>=3){
            Ask(Pair("Mira's casebook","米拉的案卷"),Pair($"All three claims settled. Trust {t.goodwill}. The gallery keeps your reports. You can inspect the disputed casting at auction.",
                $"三起纠纷都已结案。信任度 {t.goodwill}。画廊保留了你的调查报告。拍卖会上还能查看那件有争议的铸品。"),_=>Guide(2),Pair("Visit the auction","前往拍卖厅"));return;
        }
        string title=ExhibitName(job);
        int pay=ContractPay[job];
        if(t.step==0)
        {
            string brief=Drawing(job);
            Ask(title,Pair(brief+$"    Fee {pay}",Zh(brief)+$"    酬金 {pay}"),
                n=>{if(n==1 && t.step==0){
                    t.step=1;t.guide=1;
                    StampTrade("accept."+job,At(LetterBox,2)?16:6,2,"I took Mira's case. P shows the way to "+title+".","我接下了米拉的委托。按 P 前往"+Zh(title)+"。");
                }},Dismiss,Pair("Take the case","接下委托"));return;
        }
        if(t.step==3)
        {
            if(!At(Curator,2.45f)){
                Ask(title,Pair("Deliver the sealed case to Mira on the pier. She can release the item to its owner or keep it on public loan.","送到栈桥上的米拉手里。她会按你的决定归还原主或续借展出。"),_=>Guide(1),Pair("Find Mira","去找米拉"));return;
            }
            Ask(title,Pair($"Same fee either way, {pay}. Return the original now for trust, or extend the public loan with the lender's consent. The choice is permanent.",
                $"两种方式的酬金均为 {pay}。现在归还原件可获得信任，也可以征得原主同意后继续展出。无法撤销。"),n=>{
                    if(n==0 || t.step!=3 || t.job!=job || progress.paid.Contains("claim."+job))return;
                    if(n==1)t.goodwill++;else t.handovers|=1<<job;
                    t.job++;t.step=t.method=t.guide=0;
                    Credit("claim."+job,pay);
                    StampTrade("claim."+job,6,2,title+(n==1?"  ·  Returned":"  ·  Public loan")+"  +"+pay,
                        Zh(title)+(n==1?"  ·  已归还":"  ·  续借展出")+"  +"+pay);
                },Retract,Pair("Return","归还原主"),Pair("Public loan","续借展出"));return;
        }
        Ask(title,Drawing(job),n=>{
            if(n==0)Guide(1);
            if(n==1)
            {
                Ask(Pair("Borrower's register","借展登记簿"),
                    Pair("Mira can give you a staff pass. What will you compare with the maker's drawing?",
                         "米拉能给你一张工作证。你要拿什么与制作者的图纸比对？"),a=>{
                        if(a!=1){Notice(Pair("A reserve price tells us nothing about who made it.","拍卖底价无法证明出自谁手。"));return;}
                        t.method=1;t.step=2;Guide(1);
                        Notice(Pair("Staff pass issued. Use it at the cases.","已领取工作证，可在展柜前使用。"));
                    },Pair("Asking price","报价"),Pair("Workshop marks","工坊留下的痕迹"));
            }
        },Pair("Mark viewing","标记展厅"),Pair("Ask for a pass","申请工作证"),Dismiss);
    }
    void UpperView()
    {
        var t=Trades;
        if(t.job!=0 || t.step!=1){
            Ask(ExhibitName(0),Pair("The mirrors throw light onto the underside of the crowns. Check your letters for disputed loans.","镜子照亮了冠冕的内侧。借展争议写在信里。"),null);return;
        }
        t.step=2;t.method=2;Save();
        Ask(ExhibitName(0),Pair("From above, I see a crescent in the middle case. The left crown has a star, the right a plain seam. The maker drew a crescent.",
            "从上面看，中间展柜的补丁像一弯月。左边是星，右边是直缝。工匠画的是月牙。"),null);
    }
    void InspectWork(int i)
    {
        var t=Trades;var title=ExhibitName(i);
        if(t.job>i){
            Ask(title,(t.handovers&(1<<i))!=0?Pair("On loan with permission. The lender's name now hangs beside the work.","已获授权续展，藏品旁标着原主的名字。"):
                Pair("The lender asked us to keep this space empty until the next charity show.","原主要求将这处位置留空，直到下次慈善展。"),null);return;
        }
        if(i!=t.job || t.step==0 || t.step==3){
            Ask(title,Pair("Loans and returns are handled by Mira at the west end of the marina pier.","借展和归还都由码头栈桥西端的米拉负责。"),_=>Guide(2),Pair("Mark auction","标记拍卖厅"));return;
        }
        if(t.step==1)
        {
            var text=i==0?Pair("Move round the steward to the raised light table. Or use Echo, or ask Mira for a pass. Her drawing shows a crescent repair inside the original.",
                "绕过管家，走上高处的透光台。也可用回声，或向米拉申请工作证。图纸上的原件内侧有月牙补丁。"):Drawing(i);
            Ask(title,text,n=>{
                if(n==2)return;
                if(n==1)
                {
                    if(!ReadLeaf(0)){Notice(Pair("No Echo yet. Use the physical clue.","还不会读回声，试试展厅里的线索。"));return;}
                    if(!SpendSpirit(6))return;
                    t.method=3;
                }
                else if(i==0){Notice(Pair("Climb beside the starboard rail to the mirrors.","沿右舷登上镜台。"));return;}
                else t.method=2;
                t.step=2;Save();InspectWork(i);
            },i==0?Pair("Look upstairs","去楼上看"):i==1?Pair("Tilt mirror","转动镜子"):Pair("Lay the rubbing","叠放拓片"),
               Surging?Pair("Echo   ·   Free","回声   ·   免费"):Pair("Echo   −6","回声   −6"),Dismiss);
            return;
        }
        var report=i switch{
            0=>Pair("The hidden patches, from the left, are a star, a crescent and a plain seam. The original has a crescent. Which case shall I seal?",
                    "补丁从左到右是星形、月牙、直缝。原件有月牙。我该封存哪一件？"),
            1=>Pair("The mirror shows the lighthouse to the RIGHT of the sun. The direct view must be reversed. Which panel records the pilot's view?",
                    "镜中的灯塔在太阳右侧，直接看应当相反。哪块画板记录了领航员的视角？"),
            _=>Pair("The first die is smooth. The second has a hairline split, the third a chip. The ledger drawing shows a hairline but no chip. Match the impression.",
                    "第一枚完好，第二枚有细裂，第三枚缺了一角。账本上的印痕有细裂，没有缺角。哪一枚吻合？")};
        Ask(title,report,n=>{
            if(n!=(i==1?0:1)){
                Ask(title,Pair("The steward blocks the case. Compare the concealed mark, not the price tag.","管家合上了展柜。再比比暗记，别受标价影响。"),_=>InspectWork(i),Pair("Compare again","重新比对"));return;}
            t.step=3;t.guide=1;
            StampTrade("proof."+i,6,0,"I sealed the original. Return the case to Mira.","我封存了原件。回去找米拉。");
        },i==1?Pair("Tower left","塔在左"):Pair("First","第一件"),i==1?Pair("Tower right","塔在右"):Pair("Second","第二件"),i==1?Pair("No tower","没有塔"):Pair("Third","第三件"));
    }
}
