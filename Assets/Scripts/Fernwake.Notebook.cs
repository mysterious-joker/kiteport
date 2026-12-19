using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    int logPage,category=-1;
    bool earliest;
    const int Rows=5;
    void OpenLog(){hintLevel=0;category=-1;earliest=false;logPage=0;Show(Page.FieldLog);}
    bool NotesInput(Keyboard k)
    {
        if(page is Page.Reset or Page.LastChance or Page.Help)
        {
            if(k.escapeKey.wasPressedThisFrame)CancelReset();
            return true;
        }
        if(page!=Page.FieldLog)return false;
        if(k.lKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)Show(Page.Explore);
        else if(k.mKey.wasPressedThisFrame)Show(Page.Map);
        else if(k.jKey.wasPressedThisFrame){Show(Page.Explore);Journal();}
        else if(k.rightArrowKey.wasPressedThisFrame)logPage++;
        else if(k.leftArrowKey.wasPressedThisFrame)logPage--;
        return true;
    }
    string Category(int k)=>k switch{
        0=>Pair("Clues","线索"),1=>Pair("People","人物"),2=>Pair("Quests","任务"),3=>Pair("Skills","本领"),
        4=>Pair("Discoveries","发现"),5=>Pair("Purchases","购物"),6=>Pair("Fragments","石片"),_=>Pair("All","全部")};
    void LogHud()
    {
        float x=width*.5f-492,y=height*.5f-302;
        Plate(x,y,984,604,basalt,21);
        Text(x+32,y+14,468,37,Pair("My personal journal","我的手记"),25,gilt,true);
        if(Button(x+565,y+17,190,33,Pair("Field notes & films","图鉴与回忆"))){Show(Page.Explore);Notes();return;}
        if(Button(x+770,y+17,104,33,Pair("M   Map","M   地图")))Show(Page.Map);
        if(Button(x+890,y+17,65,33,"Esc"))Show(Page.Explore);
        Fill(new Rect(x+25,y+62,934,102),C(0x183e46).linear,10);
        Text(x+39,y+69,555,27,Charting?Pair("Current lead   /   "+PlaceLabel(OpenStop),"当前线索   /   "+Zh(PlaceLabel(OpenStop))):LeafCount==10?HomeTitle:Destination(9),17,patina,true);
        Paragraph(x+39,y+102,640,56,AimText(),16,paper);
        if(Button(x+711,y+74,226,33,Pair("Follow lead","追踪线索"),true))FollowLead();
        if(Button(x+711,y+116,226,33,hintLevel==0?Pair("Gentle hint","简短提示"):hintLevel==1?Pair("Compare","对比"):hintLevel==2?Pair("Show reasoning","查看解法"):Pair("Hide hint","收起提示")))hintLevel=(hintLevel+1)%4;
        if(hintLevel>0)
        {
            var f=Dossier(NextLeaf);
            string line=hintLevel==1?f.nudge:f.solution;
            if(Charting && LeafFor(OpenStop)<0)line=hintLevel==1?
                Pair("Follow the bearing on foot. Look for a local instrument or inscription.","步行跟随方位，找找当地的仪器或刻文。"):JourneyHelp(OpenStop);
            if(!ReadLeaf(0))line=hintLevel==1?Pair("Look left as you cross the bridge.","过桥时往左看。"):Lead(0);
            if(Charting && ReadLeaf(0)){
                int j=NumberFor(OpenStop)-1;var q=Inquiries[j];var r=Journey[j];
                line=hintLevel==1?Pair(q.q,q.cn):hintLevel==2?Pair(q.test,q.testCn):Pair(r.result,r.resultZh);
            }
            Fill(new Rect(x+33,y+100,662,59),C(0x183e46).linear);
            Paragraph(x+39,y+102,640,56,line,16,gilt);
        }
        for(int n=-1;n<=6;n++)if(Button(x+26+(n+1)*117,y+178,111,32,Category(n),n==category)){category=n;logPage=0;}
        var records=progress.records;
        int count=0;
        foreach(var r in records)if(category<0||r.category==category)count++;
        int pages=Max(1,(count+Rows-1)/Rows);
        logPage=Clamp(logPage,0,pages-1);
        if(count==0)Paragraph(x+38,y+297,700,69,Pair("A blank page. I’ll write here when I have something to remember.","空白的一页。等有了值得记住的事，我就把它写下来。"),18,paper);
        int cursor=-Rows*logPage;
        for(int k=0;k<records.Count && cursor<Rows;k++)
        {
            var r=records[earliest?k:records.Count-1-k];
            if(category>=0 && category!=r.category)continue;
            if(cursor++<0)continue;
            float yy=y+218+(cursor-1)*63;
            Fill(new Rect(x+32,yy,912,1),new Color(.44f,.62f,.57f,.35f));
            string stamp=r.day==0?Pair("Earlier adventures","从前的旅程"):Pair($"Day {r.day}    {r.minute/60:00}:{r.minute%60:00}",$"第 {r.day} 天    {r.minute/60:00}:{r.minute%60:00}");
            Text(x+34,yy+4,186,26,stamp,14,gilt,true);
            Text(x+34,yy+29,188,24,PlaceLabel(r.port),14,patina,true);
            Paragraph(x+231,yy+6,550,50,Pair(r.en,r.zh),16,paper);
            if(r.category==6 && int.TryParse(r.key.Substring(5),out int leaf))
            { if(Button(x+812,yy+14,126,35,Pair("Read","阅读")))OpenBook(leaf); }
            else if(r.port>=0 && Button(x+812,yy+14,126,35,Pair("Pin","标记"))){pin=r.port;tracked=-1;routePin=false;Show(Page.Explore);}
        }
        if(Button(x+30,y+548,159,36,Pair("Latest","最近"),!earliest)){earliest=false;logPage=0;}
        if(Button(x+203,y+548,178,36,Pair("From the start","从头阅读"),earliest)){earliest=true;logPage=0;}
        if(logPage>0 && Button(x+645,y+548,97,36,"‹"))logPage--;
        Text(x+743,y+548,98,36,$"{logPage+1} / {pages}",15,paper,true,TextAnchor.MiddleCenter);
        if(logPage+1<pages && Button(x+842,y+548,97,36,"›"))logPage++;
    }

    string JourneyHelp(int id)=>id switch{
        17=>Pair("The cut branch stops singing when lifted off its root. Tell Mael about contact.","树枝离根就不响了。告诉梅尔，是接触在传信。"),
        18=>Pair("There is a leak in the bowl. Ask Soraya to repair the instrument.","水碗漏了。请索拉雅修仪器。"),
        20=>Pair("Descend through the shore fissure. Match the reflected stars, or use refraction.","从岸边冰隙往下走，对准星影，或试试折光。"),
        19=>Pair("Match the two vanes to the frost engraved on the cylinder. No timing required.","转动两片风向标，配合刻筒的霜纹，不用抢时间。"),
        9=>Pair("Shift weight off the lower pan. The high stone is already lighter.","减轻低盘的重量。高处的石头本来就轻。"),
        6 or 0=>Pair("Examine the gauge with E. Water running inland carries the sound first.","按 E 查看水尺。流向内陆的水最早带来声音。"),
        _=>Pair("Follow the lead to the carved object. Stand close and press E.","按追踪方位走到刻有图案的物件旁，按 E。")};

    void LearnStone(int n)
    {
        string[] en={"Echo Reading","Reading the seals","Living Resonance","Tide Breathing","Bell counting","Wingless Flight","The traders’ cipher","Reserve power","Ice memory","The survey bearing"};
        string[] zh={"读回声","解读封印","生灵共鸣","潮息","辨钟","御空","商旅暗语","备用能源","冰的记忆","测星方位"};
        LogEvent("skill."+n,Stations[n].port,3,"I learned "+en[n]+".","我学会了"+zh[n]+"。");
    }
    void LogHome(int stage)
    {
        var e=new[]{"","For the first time I heard a thirteenth bell.","The royal passage opened.","The binding fitted the recess.","I turned the last stone.","Tonight I can say goodbye."};
        var z=new[]{"","我第一次听见第十三声钟。","王宫密道打开了。","书嵌进了凹槽。","我翻开了最后一页石书。","今晚可以好好道别了。"};
        LogEvent("crown."+stage,16,2,e[stage],z[stage]);
    }
    int LastLeaf()
    {
        for(int j=progress.records.Count-1;j>=0;j--)
        {
            var r=progress.records[j];
            if(r.category==6 && r.day>0 && int.TryParse(r.key.Substring(5),out int n) && ReadLeaf(n))return n;
        }
        return FirstDisplayed();
    }
    void TurnStone(int sign)
    {
        for(int j=1;j<=10;j++){int id=(reading+j*sign+10)%10;if(ReadLeaf(id)){OpenBook(id);return;}}
    }
    float jewelAngle;
    void FirstShard(float x,float y)
    {
        Text(x,y+62,420,36,Pair("The first stone","第一块石片"),24,gilt,true);
        Vector2 mid=new(x+201,y+212);
        float a=Time.unscaledTime*.29f+jewelAngle;
        float w=117*Cos(a);
        for(int j=8;j>=0;j--)
            Engrave(mid+Vector2.right*(j*Sin(a)),w,90,0,j==0?patina:gilt,1);
        Vector2 tip=mid+new Vector2(81*Cos(a),-63);
        Line(mid,tip,4,gilt);
        Line(tip,mid+new Vector2(29*Cos(a),-69),4,gilt);
        Disc(mid.x+90*Cos(a),mid.y,6,patina);
        Disc(mid.x,mid.y,11,amber);
        Text(x,y+333,413,60,Pair("Echo Reading   /   G   ·   6 Spirit","读回声   /   G   ·   6 灵力"),19,patina,true);
        Paragraph(x,y+386,420,64,Pair("Mum’s bedtime rhythm! E at the bridge plate, a few steps back. It will still answer after the glow fades.","妈妈的晚安暗号！回头几步，按 E 触摸桥上铜片。光散了也能听。"),17,paper);
        if(Button(x,y+483,200,42,Pair("Turn in the light","迎光翻转")))jewelAngle+=1.8f;
        if(Button(x+214,y+483,180,42,Pair("J   Close","J   合上"),true))Show(Page.Explore);
    }
}
