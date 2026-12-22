using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    static bool returnToBridge;
    bool ResetTrial=>testRun && Array.IndexOf(Environment.GetCommandLineArgs(),"-bayRestart")>=0;
    System.Collections.IEnumerator RestartCheck()
    {
        yield return null;
        if(film==Prologue){
            bool ready=At(BayIsland.AureliaSpawn,1) && !progress.watched && LeafCount==0 && progress.fleet.Count==1 && OwnCar(3) && progress.coins==1000 && progress.carOne==3 &&
                progress.carTwo==-1 && progress.carThree==-1 && progress.records.Count==0 && !HaveFlight;
            EndFilm();
            ready&=progress.watched && film==0 && page==Page.Explore;
            Debug.Log(ready?"BAY RESTART PASS":"BAY RESTART FAILED");
            System.IO.File.Delete(saveFile);
            Application.Quit(ready?0:1);
            yield break;
        }
        progress.coins=527;progress.leaves=63;progress.fleet.AddRange(new[]{0,1});progress.watched=true;Save();
        Show(Page.LastChance);
        if(!ClearAdventure()){Debug.LogError("BAY RESTART refused");Application.Quit(1);}
    }
    void CancelReset()=>Show(Page.Menu);
    bool ClearAdventure()
    {
        if(developerMode || page!=Page.LastChance || string.IsNullOrEmpty(saveFile))return false;
        string file=System.IO.Path.GetFullPath(saveFile);
        if(testRun)
        {
            if(System.IO.Path.GetDirectoryName(file)!=System.IO.Path.GetFullPath(Application.temporaryCachePath).TrimEnd('/') ||
               !System.IO.Path.GetFileName(file).StartsWith("fernwake-check-",StringComparison.Ordinal))return false;
        }
        else if(file!=ActiveProfile)return false;
        try
        {
            // A single whitelisted adventure only. Never remove player preferences or adjacent saves.
            System.IO.File.WriteAllText(file+".imported","reset");
            foreach(string ext in new[]{".before-import",".pre-0.8",".import.tmp",".tmp",".last-night.tmp",".last-night",".pre-0.5",".pre-0.6",".pre-0.7",""})
                System.IO.File.Delete(file+ext);
        }
        catch(Exception ex){Debug.LogWarning(ex.Message);return false;}
        if(testRun && !ResetTrial){NewAdventure();worldHours=9.5f;Place(BayIsland.AureliaSpawn,0);Show(Page.Explore);return true;}
        ReloadAdventure(true);
        return true;
    }
    void ReloadAdventure(bool fresh)
    {
        if(!testRun){
            PlayerPrefs.SetFloat("SwipeRate",sensitivity);PlayerPrefs.SetInt("ReverseX",reverseX?1:0);PlayerPrefs.SetInt("ReverseY",reverseY?1:0);
            PlayerPrefs.SetFloat("Music",musicVolume);PlayerPrefs.SetInt("Silent",muted?1:0);PlayerPrefs.Save();
        }
        returnToBridge=fresh;
        resetting=true;saveFile=null;
        if(nativeGestures){KitepadStop();nativeGestures=false;}
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    void SettingsExtra()
    {
        float x=(width-748)*.5f,y=(height-498)*.5f;
        Plate(x,y,748,498,basalt);
        bool help=page==Page.Help;
        Text(x+33,y+18,675,60,help?Pair("Controls & Help","操作与帮助"):Pair("Aurelia   /   Adventure 01","奥蕾莉亚   /   冒险存档 01"),28,gilt,true);
        if(help)
        {
            string[] rows={
                Pair("WASD   Walk    ·    Shift   Run    ·    Space   Jump    ·    Hold F to climb","WASD 行走    Shift 奔跑    空格 跳跃    按住 F 攀爬"),
                Pair("Two fingers   Look    ·    R   Centre    ·    Pinch   Zoom    ·    E   Interact","双指滑动转向    R 回正    捏合缩放    E 互动"),
                Pair("L   My journal & hints    ·    M   Routes and pins    ·    I   Food & goods","L 手记与提示    M 地图和标记    I 食物和物品"),
                Pair("1–3   Call a car    ·    U   Unstick    ·    E   Park    ·    K   Cockpit","1–3 召唤车位车辆    U 脱困    E 停车    K 驾驶舱"),
                Pair("Swim   Q dives, Space rises, V raises a sail. Shift swims faster.","游泳时按 Q 下潜，空格上浮，V 扬帆，Shift 加速。"),
                Pair("F2 or backtick   Language    ·    N   Change hour    ·    Tab   Hide HUD","F2 或反引号 切换语言    N 切换时段    Tab 隐藏界面"),
                developerMode?Pair("G   Free Echo on land or Frostpath on open water","G   陆地读回声，开阔水面凝冰。均免消耗。"):ReadLeaf(0)?Pair("J   Read stones    ·    G   Echo   6 spirit    ·    Frostpath   12 when learned","J 阅读石片    G 回声 6 灵力    解锁凝冰后消耗 12 灵力"):Pair("From the bridge, walk toward the towers. Look for the amber on the left.","从石桥朝钟楼走，留意路左发光的琥珀。"),
                developerMode?Pair("T   Free flight   ·   Space / Q   Rise / descend   ·   H then B   Build","T   自由飞行，免消耗    空格升 Q 降    H 到草甸后按 B 建造"):CanLift?Pair("T  Fly (12 needed, −3)   Space / Q   X  Breathe   P  Jobs","T 御空（需12，耗3）  空格升 Q降   X 调息   P 委托"):Pair("X   Catch Breath to 12    ·    P   Side jobs    ·    Eat fruit from your bag.","X 调息至12点    P 委托    打开背包食用水果。")};
            for(int j=0;j<rows.Length;j++)Text(x+37,y+81+j*40,673,38,rows[j],17,paper);
            if(Button(x+39,y+425,670,45,Pair("Back to settings","返回设置"),true))CancelReset();
            return;
        }
        bool final=page==Page.LastChance;
        Text(x+35,y+78,676,42,Pair($"Day {DayNumber}   ·   {LeafCount} fragments   ·   {progress.coins} coins   ·   fernwake-01.json",$"第 {DayNumber} 天   ·   {LeafCount} 块石片   ·   {progress.coins} 金币   ·   fernwake-01.json"),19,patina,true);
        Paragraph(x+35,y+135,665,136,Pair("Delete this Neral adventure, shared with Zilora 0.8.x? This erases checkpoints, autosaves, backups, quests, discoveries, journal, fragments, skills, money, purchases, buildings, cars and slots. Original Kiteport files and preferences stay.","《尼拉尔》与旧版 Zilora 0.8.x 共用这份存档。永久删除会清除检查点、自动存档、备份、任务记录、发现、手记、石片、能力、金币、已购物品、建造物、车辆及车位分配。保留最早的 Kiteport 存档与偏好设置。"),18,paper);
        Paragraph(x+35,y+286,661,90,final?Pair("This is the final confirmation. Adventure 01 cannot be restored. Esc cancels.","最后确认。删除后无法恢复存档 01。按 Esc 取消。"):Pair("Begin at the stone bridge with one Jeep and an empty journal. Esc cancels.","将从石桥重新开始，只有一辆越野车和一本空白手记。按 Esc 取消。"),18,gilt);
        if(Button(x+35,y+409,310,52,Pair("Cancel","取消"),true)){CancelReset();return;}
        if(!final){if(Button(x+412,y+409,289,52,Pair("Review reset","继续确认重置")))Show(Page.LastChance);}
        else if(Button(x+389,y+342,311,51,Pair("Delete Adventure 01 forever","永久删除存档 01")) && !ClearAdventure())
        {Show(Page.Explore);Notice(Pair("Could not reset this save.","无法重置此存档。"));}
    }
}
