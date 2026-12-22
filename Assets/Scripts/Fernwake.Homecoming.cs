using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
using static BayMesh;
using static BayIsland;
using static Words;

public sealed partial class Fernwake
{
    // 0 lost time, 1 clock stopped, 2 gate open, 3 book seated, 4 page turned,
    // 5 waiting at the lake. Departure plays out of that returnable night.
    int Stage=>progress.homecoming;
    bool Revealed=>progress.leaves==CompleteBook && Stage>=4;
    string HomeTitle=>Stage==5?"One Last Night at Home":Stage==4?Pair("The keel of light","光之龙骨"):Pair("The Thirteenth Chime","第十三声钟响");
    Vector3 HomeTarget=>Stage switch{
        0 when progress.clockRepair==0 || progress.clockRepair==2 && !progress.watchSet=>AureliaWatch,
        0 when !progress.clockProof=>AureliaClock,
        0 or 1=>AureliaFountain,2 or 3=>AureliaVault,4=>AureliaShore,_=>AureliaBed};
    string HomeClue=>HomeTarget==AureliaWatch?
        Pair("Bring the empty page to Oren at Fine Time in Aurelia. Borrow the matching watch.","带空白石页去奥蕾莉亚的分秒钟表铺找奥伦。借来配对的怀表。"):
        HomeTarget==AureliaClock?Pair("Inspect the old clock inside the tower northeast of the fountain. Compare both watches.","走进喷泉东北面的古钟楼。检查古钟，对比两只怀表。"):
        Stage<2?Pair("Hold the stone book over the fountain in Aurelia. Look for the missing beat.","在奥蕾莉亚的喷泉上方托起石书。找出消失的那一拍。"):
        Stage<4?Pair("Cross the royal garden north of the square. Follow the passage inside Crown Hall and turn the last page yourself.","穿过广场北面的王家花园，沿王冠大厅的密道前行，亲手翻开最后一页。"):
        Stage==4?Pair("Meet the builders on the eastern shore of Aurelia’s lake, west of the square.","从广场往西，到奥蕾莉亚的湖东岸和造船人会合。"):
        Pair("Stay as long as you like. Say goodbye, pet Marmalade or visit your collection. Sleep in your bedroom when you are ready to leave.","想待多久都可以。和街坊道别，摸摸橘酱，看看收藏。准备好出发了，就回卧室睡一觉。");
    void HomeStep(int s)
    {
        progress.homecoming=s;LogHome(s);tracked=9;pin=-1;
        Save();Chime();
        pulseAt=time;pulseOrigin=Here;
        AureliaTime(0);
    }
    void Clockwork()
    {
        string name=Pair("Aurelia    /    Repair ledger","奥蕾莉亚    /    维修簿");
        if(progress.clockRepair==0)
        {
            Ask(name,Pair("One bright scar on the wheel. Oren keeps spare teeth in his shop on the east side of the lane.","轮上有一道亮痕。街东的钟表铺里，奥伦留了备用轮齿。"),null);return;
        }
        if(progress.clockRepair==1)
        {
            Ask(name,Pair("The pendulum swings evenly. A slip, always at the same bright scar. One tooth tilts away from the pallet. What needs adjusting?","钟摆匀速摆动。每到那道亮痕就滑一下。有一枚轮齿偏离了擒纵叉。该调哪里？"),i=>{
                if(i!=1){Ask(name,Pair("Now every beat is shorter. The slip is still there. You undo the change.","现在每一拍都短了，打滑的毛病还在。你把钟摆调了回来。"),null);return;}
                progress.clockRepair=2;Credit("clock.tooth",500);Save();Chime();
                Ask(name,Pair("Tooth reseated. Fee paid, 500 coins. The slip is gone. The day's loss is still 1/12 of a second. Oren underlined that twice.","轮齿已复位。工钱500枚金币。不再打滑。每天仍慢十二分之一秒。奥伦在最后一句下面画了两道线。"),null);
            },Pair("Shorten the pendulum","调短钟摆"),Pair("Reseat the tooth","装正轮齿"));
            return;
        }
        if(!progress.watchSet){Ask(name,Pair("Loss per day, 1/12 second. Oren suggests a second watch outside the tower. Ask him after your flight lesson.","每天慢十二分之一秒。奥伦想把另一只表放在塔外。学会御空后，去找他对表。"),null);return;}
        if(!progress.clockProof)
        {
            comparisonAt=Time.unscaledTime;
            Ask(name,Pair("Oren mirrors both watches in the brass. Here are their traces after a day, magnified 120 times. The left watch stayed in his shop. Which one lost time?","奥伦把两只表的走时投在铜镜上。这是一天后的对比，误差放大了一百二十倍。左边那只一直放在店里。哪只走慢了？"),
                CompareHands,Pair("The shop watch","店里的表"),Pair("The tower watch","塔里的表"),Pair("Neither","都没慢"));
            return;
        }
        Ask(name,LostTime,null);
    }
    void Fountain()
    {
        if(Charting){Ask(HomeTitle,Pair("There’s a gap in the chain of echoes. Follow the unfinished lead in your journal.","回声里还有空缺。看看手记里没解开的线索。"),_=>FollowLead(),Pair("Follow the echo","追踪回声"));return;}
        if(!progress.clockProof){Ask(HomeTitle,HomeClue,null);return;}
        if(Stage==0)
        {
            HomeStep(1);BeginFilm(BellCut,true);return;
        }
        if(Stage==1)HomeStep(2);
        Ask(HomeTitle,HomeClue,null);
    }
    void Vault()
    {
        if(Revealed){OpenBook(9);return;}
        if(Stage==2)
        {
            Ask(HomeTitle,Pair("Beneath the oldest mortar, a gas giant turns inside a cage of stars. Hundreds of faces have been chiselled away. The binding fits the only unbroken outline.","在最古老的灰浆之下，一颗气态巨行星在群星围成的笼中旋转。数百张面孔都被凿去。唯一完好的轮廓，恰好容得下书脊。"),
            _=>{HomeStep(3);Vault();},Pair("Place the stone book","放入石书"));return;
        }
        Ask(HomeTitle,Pair("Letters fill the empty stone, from the outer edge in. “For the children of the wind, a shore. For their children, a choice.” Your thumb rests beneath the last page.","字迹从边缘向内爬满空白的石页。「给风的孩子一片陆地。给他们的孩子一次选择。」你的拇指已经托住最后一页。"),
            _=>{HomeStep(4);BeginFilm(ReturnCut,true);},Pair("Turn the page","翻开最后一页"));
    }
    void LaunchWorks()
    {
        Ask(HomeTitle,progress.gridCut?
            Pair("Sen has come with the nurses. This time, she tells you, the ward has its own supply. No one has to sit in the dark for us to leave.","沈博士和护士们一起来了。她告诉你，这回病房有了独立电源。我们走的时候，不会再有人被留在黑暗里。"):
            Pair("Sen has brought the first blade from the canal dynamo. Tavi wrapped it in a living root. After all this time, we know what the drawings are for.","沈博士带来了运河发电机的第一片叶片。塔维用活根把它包好。这么久了，我们终于读懂了那些图纸。"),
            _=>BeginFilm(AssemblyCut,true),Pair("Raise the keel","升起龙骨"));
    }
    void SleepAtHome()
    {
        if(Stage!=5){Ask(Pair("Home","家"),Pair("The sheets smell of lavender. Morning light reaches this room first.","被褥有薰衣草的气味。清晨的第一缕光总是先落在这间屋里。"),p=>{if(p==0)BeginRest();else{Rest();RefillBoth();Save();}},Pair("Rest 30 minutes","小憩半小时"),"Sleep until morning");return;}
        Ask(HomeTitle,Pair("There is time for another walk. If you sleep now, we sail at dawn. Continue will bring you back to this night.","还可以再走一走。若现在入睡，天亮就启航。选择「继续旅程」可以回到今夜。"),i=>{
            if(i==0)return;
            if(!Checkpoint()){Notice(Pair("Unable to save the last night. Check available storage.","无法保存最后一夜，请检查可用空间。"));return;}
            BeginFilm(DepartureCut,true);
        },Pair("A little longer","再待一会儿"),Pair("Sleep and depart","入睡，黎明启航"));
    }
    bool Checkpoint()
    {
        if(developerMode)return true; // The last-night branch must stay in memory too.
        if(saveFile==null)return false;
        Save();
        try
        {
            string snapshot=saveFile+".last-night";
            string data=File.ReadAllText(saveFile);
            if(JsonUtility.FromJson<SaveData>(data)?.homecoming!=5)return false;
            File.WriteAllText(snapshot+".tmp",data);
            if(File.Exists(snapshot))File.Replace(snapshot+".tmp",snapshot,null);
            else File.Move(snapshot+".tmp",snapshot);
            return true;
        }
        catch(IOException){return false;}
        catch(System.UnauthorizedAccessException){return false;}
    }
}
