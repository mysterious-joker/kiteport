using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using static Words;

// All grants live on the scene instance. SaveData, PlayerPrefs and the normal
// adventure file never carry a developer flag or any of the granted items.
public sealed partial class Fernwake
{
    enum DeveloperView { Kit, Leave, Arts, Watches }
    DeveloperView developerView;
    bool developerMode;
    int developerCar;
    Keyboard developerKeyboard;
    readonly char[] developerPin=new char[6];
    int developerDigits;
    enum PinError { None, Short, Wrong, Save }
    PinError developerError;

    // Keep powers independent from knowledge, milestones and the final gate.
    bool CanEcho=>developerMode || ReadLeaf(0);
    bool CanFrost=>developerMode || progress.frost;
    bool CanResonate=>developerMode || progress.reefSong;
    bool TideBreathing=>developerMode || ReadLeaf(3);
    bool FullFlight=>developerMode || HaveFlight;
    bool SledAvailable=>developerMode || ResolvedStop(19);
    bool FreeCasting=>developerMode || Surging;

    void ChangeDeveloperPage(Page next)
    {
        ClearDeveloperPin();
        DetachDeveloperInput();
        developerView=DeveloperView.Kit;
        if(next!=Page.Developer || developerMode)return;
        developerKeyboard=scriptedKeys??Keyboard.current;
        if(developerKeyboard!=null)developerKeyboard.onTextInput+=DeveloperDigit;
    }
    void DetachDeveloperInput()
    {
        if(developerKeyboard!=null)developerKeyboard.onTextInput-=DeveloperDigit;
        developerKeyboard=null;
    }
    void ClearDeveloperPin()
    {
        Array.Clear(developerPin,0,developerPin.Length);
        developerDigits=0;
        developerError=PinError.None;
    }
    void DeveloperDigit(char key)
    {
        if(developerMode || page!=Page.Developer || key<'0' || key>'9' || developerDigits>=developerPin.Length)return;
        developerError=PinError.None;
        developerPin[developerDigits++]=key;
    }
    void EraseDigit()
    {
        if(developerDigits>0)developerPin[--developerDigits]='\0';
        developerError=PinError.None;
    }
    void UnlockDeveloper()
    {
        if(page!=Page.Developer || developerMode)return;
        if(developerDigits!=developerPin.Length){developerError=PinError.Short;return;}
        // Offline convenience gate. Keep the six characters out of preferences, saves and logs.
        using var hash=SHA256.Create();
        var input=Encoding.ASCII.GetBytes(developerPin);
        ClearDeveloperPin();
        var digest=BitConverter.ToString(hash.ComputeHash(input)).Replace("-","");
        Array.Clear(input,0,input.Length);
        if(digest!="ECF12FC9652889356FAF56A0F3FE4226611867FBDF654905E31D9EF7AED962F0"){developerError=PinError.Wrong;return;}
        if(!TrySave()){developerError=PinError.Save;return;}
        if(DeveloperTrial)developerTrialFile=saveFile;
        saveFile=null;
        developerMode=true;
        DetachDeveloperInput();
        RefillDeveloper();
        foreach(int id in CoastCar.Order)if(!OwnCar(id))progress.fleet.Add(id);
        foreach(int id in PaintFor)if(id>=0 && !Trades.paint.Contains(id))Trades.paint.Add(id);
        // Keep occupied keys. Fill gaps only, without duplicating an assignment.
        foreach(int id in new[]{1,6,48,3,4}){
            int key=FindKey(-1);
            if(key!=0 && FindKey(id)==0)SetKey(key,id);
        }
        developerCar=Array.IndexOf(CoastCar.Order,CarKey(1));
        if(developerCar<0)developerCar=0;
        Chime();
    }
    void RefillDeveloper()
    {
        if(!developerMode)return;
        RefillBoth();
        progress.coins=Math.Max(progress.coins,9999999);
        void Supply(ref int count)=>count=Math.Max(count,999);
        Supply(ref progress.apples);Supply(ref progress.pears);Supply(ref progress.fruit);
        Supply(ref progress.loaves);Supply(ref progress.bouquets);Supply(ref progress.books);
        Supply(ref progress.tea);Supply(ref progress.lumber);Supply(ref Trades.soil);
    }
    void BrowseDeveloperCars(int step)
    {
        int n=CoastCar.Order.Length;
        developerCar=(developerCar+n+step)%n;
    }
    void AssignDeveloperCar(int key)
    {
        if(!developerMode || key<1 || key>3)return;
        int id=CoastCar.Order[developerCar],old=FindKey(id);
        if(old==key || !OwnCar(id))return;
        if(old!=0)SetKey(old,CarKey(key));
        SetKey(key,id);
        Chime();
    }
    void RequestDeveloperExit()
    {
        if(!developerMode)return;
        Show(Page.Developer);
        developerView=DeveloperView.Leave;
    }
    void LeaveDeveloperMode()
    {
        if(!developerMode || developerView!=DeveloperView.Leave || resetting)return;
        if(DeveloperTrial)developerTrialResume=developerTrialFile;
        ReloadAdventure(false);
    }
    void DeveloperKeys(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame){
            if(developerView==DeveloperView.Watches)developerView=DeveloperView.Arts;
            else if(developerView!=DeveloperView.Kit)developerView=DeveloperView.Kit;
            else Show(Page.Menu);
            return;
        }
        if(!developerMode){
            if(k.backspaceKey.wasPressedThisFrame)EraseDigit();
            if(k.deleteKey.wasPressedThisFrame)ClearDeveloperPin();
            if(k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)UnlockDeveloper();
            return;
        }
        if(developerView==DeveloperView.Leave){
            if(k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)LeaveDeveloperMode();
            return;
        }
        if(developerView!=DeveloperView.Kit)return;
        if(k.leftArrowKey.wasPressedThisFrame)BrowseDeveloperCars(-1);
        if(k.rightArrowKey.wasPressedThisFrame)BrowseDeveloperCars(1);
        if(k.digit1Key.wasPressedThisFrame)AssignDeveloperCar(1);
        if(k.digit2Key.wasPressedThisFrame)AssignDeveloperCar(2);
        if(k.digit3Key.wasPressedThisFrame)AssignDeveloperCar(3);
    }

    void DeveloperPanel()
    {
        float x=width*.5f-279,y=height*.5f-239;
        const TextAnchor center=TextAnchor.MiddleCenter;
        if(developerView==DeveloperView.Leave){
            Plate(x-30,y+114,618,242,paper,24);
            Text(x,y+134,558,40,Pair("Leave developer mode?","退出开发者模式？"),25,ink,true);
            Text(x,y+180,558,64,Pair("This discards everything since you unlocked the session and reloads your regular adventure from its last checkpoint.",
                "开启模式后的所有改动都会丢弃。游戏将重新读取开启前的正常存档。"),18,ink);
            if(Button(x,y+274,216,49,Pair("Cancel   /   Esc","取消   /   Esc"),true))developerView=DeveloperView.Kit;
            if(Button(x+228,y+274,330,49,Pair("Discard and reload   /   Enter","放弃改动并读取存档   /   Enter")))LeaveDeveloperMode();
            return;
        }
        if(developerView==DeveloperView.Arts){
            Plate(x-30,y-26,618,530,paper,24);
            Text(x,y,558,40,Pair("Abilities and tools","能力与工具"),27,ink,true);
            void Row(int index,string title,string how){
                float top=y+55+index*35;
                Text(x,top,187,32,title,16,sea,true);
                Text(x+193,top,365,32,how,16,ink);
            }
            Row(0,Pair("Echo Reading","读取回声"),Pair("Release G near a trace.","在回声痕迹旁松开 G。"));
            Row(1,Pair("Wind Weaving","织风"),Pair("Use E at the glacier vanes. Choose Weave wind.","在冰川风标旁按 E，选择织风。"));
            Row(2,Pair("Frostpath","凝冰路"),Pair("Release G while swimming at the surface.","在开阔水面游泳时松开 G。"));
            Row(3,Pair("Tide Breathing","潮息"),Pair("Hold Shift underwater. Space rises, Q dives.","水下按住 Shift 加速，空格上浮，Q 下潜。"));
            Row(4,Pair("Weight Shifting","移重"),Pair("Use E by the hanging stones at Incense Steps.","在香云天阶的两块悬石旁按 E。"));
            Row(5,Pair("Wingless Flight","御空"),Pair("Press T outdoors. Use Space, Q and Shift.","户外按 T，空格升，Q 降，Shift 加速。"));
            Row(6,Pair("Living Resonance","生灵共鸣"),Pair("Press E beside the spotted ray at the reef.","在礁石旁靠近斑点鳐，按 E 听礁歌。"));
            Row(7,Pair("Starlight Refraction","星光折射"),Pair("Choose Refract at the lake star chart.","在借星湖的星图前选择折光。"));
            Row(8,Pair("Time Comparison","时间对照"),Pair("Play the two watches below.","点击下方的按钮，对照两只表。"));
            Row(9,Pair("Building","建造"),Pair("Press H for the meadow, then B to build.","按 H 前往草甸，再按 B 建造。"));
            if(Button(x,y+427,230,48,Pair("Back   /   Esc","返回   /   Esc")))developerView=DeveloperView.Kit;
            if(Button(x+242,y+427,316,48,Pair("Compare clocks","对照两只表"),true)){developerView=DeveloperView.Watches;comparisonAt=Time.unscaledTime;}
            return;
        }
        if(developerView==DeveloperView.Watches){
            float row=height-454;
            Plate(x-30,row-175,618,430,paper,24);
            Text(x,row-162,558,40,Pair("Time comparison   /   Practice","时间对照   /   练习"),22,ink,true,center);
            TwinWatches();
            if(Button(x,row+175,270,48,Pair("Replay","重播")))comparisonAt=Time.unscaledTime;
            if(Button(x+288,row+175,270,48,Pair("Back   /   Esc","返回   /   Esc"),true))developerView=DeveloperView.Arts;
            return;
        }
        Plate(x-30,y-26,618,530,paper,24);
        Text(x,y,386,40,Pair("Developer mode","开发者模式"),29,ink,true);
        if(Button(x+400,y,158,38,Pick("F2   简体中文","F2   English")))Set(!Chinese);
        if(!developerMode){
            Text(x,y+45,558,58,Pair("Enter the six-digit password. We’ll save your adventure first. Anything you do in this session disappears when you leave or quit.",
                "请输入六位密码。开启前会先保存正常进度。退出模式或关闭游戏后，试玩期间的所有改动都会丢弃。"),17,ink);
            for(int i=0;i<developerPin.Length;i++){
                float px=x+110+i*58;
                Plate(px,y+111,48,46,basalt,12);
                if(i<developerDigits)Disc(px+24,y+134,7,gilt);
                else if(i==developerDigits)Plate(px+11,y+146,26,2,patina,1);
            }
            string status=developerError switch{
                PinError.Wrong=>Pair("Incorrect password. Try again.","密码错误，请重试。"),
                PinError.Short=>Pair("Enter all six digits.","请输入完整的六位密码。"),
                PinError.Save=>Pair("Couldn’t save your adventure. Mode stays off.","无法保存正常进度，开发者模式未开启。"),
                _=>Pair("Type or tap the numbers below","可使用键盘或下方数字键")};
            Text(x,y+164,558,26,status,16,developerError==PinError.None?sea:BayMesh.C(0x9c3024),true,center);
            for(int n=0;n<12;n++){
                int digit=n==10?0:n+1;
                string label=n==9?Pair("Clear","清空"):n==11?Pair("Delete","退格"):digit.ToString();
                if(!Button(x+68+(n%3)*144,y+201+(n/3)*51,134,43,label))continue;
                if(n==9)ClearDeveloperPin();
                else if(n==11)EraseDigit();
                else DeveloperDigit((char)('0'+digit));
            }
            if(Button(x,y+427,210,48,Pair("Cancel   /   Esc","取消   /   Esc")))Show(Page.Menu);
            if(Button(x+222,y+427,336,48,Pair("Unlock   /   Enter","开启   /   Enter"),true))UnlockDeveloper();
            return;
        }
        Text(x,y+46,558,30,Pair("Temporary session   ·   Saving is off","临时试玩中   ·   不保存进度"),17,sea,true);
        Plate(x,y+87,558,111,basalt,16);
        Text(x+18,y+95,521,29,Pair($"{progress.coins:N0} coins     /     {ArtsKnown} arts     /     {CoastCar.Order.Length} cars",
            $"{progress.coins:N0} 金币     /     {ArtsKnown} 项能力     /     {CoastCar.Order.Length} 辆车"),18,gilt,true);
        Text(x+18,y+127,521,25,Pair("T   Fly      G   Echo or Frostpath      B   Build      V   Sail","T   飞行      G   回声或凝冰路      B   建造      V   扬帆"),16,paper,true);
        Text(x+18,y+158,521,25,Pair("Free casting and flight   ·   All seeds, supplies, paints and sled","施法与飞行免消耗   ·   全部种子、物资、车漆与雪橇"),15,mint);
        if(Button(x,y+211,273,40,Pair("Refill vitals and supplies","补满生命、灵力与物资"))){RefillDeveloper();Chime();}
        if(Button(x+285,y+211,273,40,Pair("Abilities and tools","能力与工具")))developerView=DeveloperView.Arts;
        Text(x,y+265,558,24,Pair("Choose a car, then select the key to assign it to.","先选车，再点击下方车位或按 1–3 分配。"),15,sea,true);
        if(Button(x,y+298,54,42,"←"))BrowseDeveloperCars(-1);
        if(Button(x+504,y+298,54,42,"→"))BrowseDeveloperCars(1);
        int selection=CoastCar.Order[developerCar];
        Text(x+60,y+299,438,40,$"{developerCar+1:D2}   /   "+T(CoastCar.Fleet[selection].Name),19,ink,true,center);
        for(int i=1;i<=3;i++){
            int id=CarKey(i);
            if(Button(x+(i-1)*189,y+351,180,43,i+"   "+T(CoastCar.Fleet[id].Name),id==selection))AssignDeveloperCar(i);
        }
        if(Button(x,y+427,205,48,Pair("Leave mode","退出开发者模式")))RequestDeveloperExit();
        if(Button(x+217,y+427,155,48,Pair("Settings","设置")))Show(Page.Menu);
        if(Button(x+384,y+427,174,48,Pair("Play","开始试玩"),true))Show(Page.Explore);
    }
}
