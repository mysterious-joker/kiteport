using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static BayIsland;
using static Words;

public sealed partial class Fernwake
{
    string subject="",account="";
    string[] replies;
    System.Action<int> choice;
    int talkingTo=-1;
    void Ask(string who,string line,System.Action<int> decide,params string[] answers)
    {
        instrument=-1;subject=who;account=line;choice=decide;
        replies=answers.Length>0?answers:new[]{Pair("Back","返回")};
        Show(Page.Inquiry);
    }
    void Decide(int index)
    {
        if(page!=Page.Inquiry || index<0 || index>=replies.Length)return;
        var next=choice;choice=null;
        Show(Page.Explore);
        next?.Invoke(index);
    }
    void InquiryKey(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame)Show(Page.Explore);
        else if(replies.Length==1 && k.eKey.wasPressedThisFrame || k.digit1Key.wasPressedThisFrame)Decide(0);
        else if(k.digit2Key.wasPressedThisFrame)Decide(1);
        else if(k.digit3Key.wasPressedThisFrame)Decide(2);
    }
    void InquiryCard()
    {
        ReplayDrawing();
        TradeDiagram();
        if(choice==CompareHands)TwinWatches();
        float x=width*.5f-425,y=height-298;
        Plate(x,y,850,256,basalt,15);
        Text(x+30,y+20,670,32,subject,22,gilt,true);
        if(Button(x+730,y+18,92,30,"Esc")){Show(Page.Explore);return;}
        Paragraph(x+32,y+60,782,110,account,20,paper);
        float w=800f/replies.Length;
        for(int i=0;i<replies.Length;i++)
            if(Button(x+31+i*w,y+185,w-12,45,(i+1)+"    "+T(replies[i]),replies.Length==1)){Decide(i);return;}
    }
    readonly Figure[] townfolk=new Figure[8];
    static readonly Vector3[] jobs={AureliaWatch,AureliaBaker,AureliaHerbalist,AureliaBooks,AureliaCafe,AureliaLibrary,AureliaLens,AureliaShore};
    static readonly string[] names={Pair("Oren   /   Watchmaker","奥伦   /   钟表匠"),Pair("Ada   /   Daybreak","艾达   /   晨光面包房"),
        Pair("Rue   /   Herbalist & florist","芸香   /   花草师"),Pair("Lin   /   Dog Ear","林   /   折页书店"),
        Pair("Sol   /   Little Spoon","索尔   /   小勺咖啡馆"),Pair("Edda   /   Librarian","埃达   /   图书管理员"),
        Pair("Ivo   /   Astronomer","伊沃   /   天文学家"),Pair("Kes   /   Lake fisher","凯斯   /   湖畔渔人")};
    bool At(Vector3 p,float r=2.72f)=>(Here-p).sqrMagnitude<r*r;
    int noon=-1;
    float bellsAt=-100;
    int bells;
    void PrepareAurelia()
    {
        PrepareStudents();
        for(int i=0;i<jobs.Length;i++)
            townfolk[i]=Neighbor(i,names[i],jobs[i],jobs[i].x>0?-90:90,.94f+i%3*.046f,true);
        MakeTraces();
        MakeHomecoming();
        MakeCrossings();
        if(LeafCount==10)tracked=9;
        AureliaTime(0);
    }
    // Use the same route after a clock skip. The first part of the trip
    // and Ada's published delivery hours have not moved.
    static Vector3 BreadWalk(float hour)
    {
        float metres=Min(50.77f,Min(hour-5,8-hour)*68*1.08f);
        var p=metres<12?Vector3.Lerp(jobs[1],V(1,4.053f,-363),metres/12):
              metres<38?Vector3.Lerp(V(1,4.053f,-363),V(1,4.053f,-337),(metres-12)/26):
              metres<48.2f?Vector3.Lerp(V(1,4.053f,-337),V(-9.2f,4.15f,-337),(metres-38)/10.2f):
              metres<49.7f?Vector3.Lerp(V(-9.2f,4.15f,-337),V(-9.82f,4.15f,LinCounter.z),(metres-48.2f)/1.5f):
              Vector3.Lerp(V(-9.82f,4.15f,LinCounter.z),V(-10.89f,4.15f,LinCounter.z),(metres-49.7f)/1.07f);
        p.y=Abs(p.x)>7.79f?4.15f:Abs(p.x)>=4.9f?4.074f:4.053f;
        return p;
    }

    // Walk clear of the kneading bench, then slide each panel by its
    // actual brass pull. Stand off the sill by the length of a bent arm.
    static Vector3 BakeryDusk(float hour)
    {
        Vector3 Step(Vector3 from,Vector3 to,float a,float b)=>Vector3.Lerp(from,to,InverseLerp(a,b,hour));
        Vector3 AlongSill(int sign)=>V(8.41f,4.15f,BakeryGrip(hour,sign).z-.19f*sign);
        var door=V(8.94f,4.15f,-363);
        var start=jobs[1]+V(0,.025f,0);
        if(hour<18.312f)return Step(start,door,18.26f,18.312f);
        if(hour<18.352f)return Step(door,V(8.94f,4.15f,-365.26f),18.312f,18.352f);
        if(hour<18.373f)return Step(V(8.94f,4.15f,-365.26f),AlongSill(1),18.352f,18.373f);
        if(hour<18.403f)return AlongSill(1);
        if(hour<18.42f)return Step(AlongSill(1),AlongSill(-1),18.403f,18.42f);
        if(hour<18.447f)return AlongSill(-1);
        if(hour<18.464f)return Step(AlongSill(-1),V(8.94f,4.15f,-366.43f),18.447f,18.464f);
        if(hour<18.52f)return Step(V(8.94f,4.15f,-366.43f),door,18.464f,18.52f);
        return Step(door,start,18.52f,18.58f);
    }

    void AureliaTime(float dt)
    {
        bay.AureliaTick(Here,dt,time,Day,daylight,Stage>=1,Stage>=2,progress.leaves);
        bay.ClockRepaired(progress.clockRepair==2);
        TraceTime(dt);CrossingTick(dt);
        FinaleTime();
        StudentsHome(dt);
        if(!At(AureliaFountain,255))return;
        if(Day>=12 && Day<12.03f && noon!=DayNumber && Stage==0)
        {
            noon=DayNumber;bellsAt=time;bells=12;
        }
        if(bells>0 && time>=bellsAt){bellsAt=time+1.15f;bells--;Chime();}
        for(int i=0;i<townfolk.Length;i++)
        {
            var actor=townfolk[i].actor;
            bool baker=i==1 && Day>=5 && Day<8;
            bool gathering=film==AssemblyCut || Stage==5 && i==6;
            bool shutter=i==1 && Day>=18.26f && Day<18.58f && !gathering;
            bool atWindow=shutter && Day>=18.352f && Day<18.447f;
            bool settingDown=baker && Day>=5.681f && Day<BreadLeft;
            Vector3 place=jobs[i];
            if(gathering)
            {
                // Stay on the bank, clear of the slope to the fishing pier.
                place=AureliaShore+V(3.9f+1.6f*Sin(i*2),.021f,(i-3)*1.58f);
            }
            else if(i==7)place=AureliaShore+V(2.12f,.018f,-1.28f);
            else if(shutter)place=BakeryDusk(Day);
            else if(baker)
            {
                place=BreadWalk(Day);
                bay.PedestrianDoor(place);
            }
            else
            {
                place.y+=.025f;
                // Move between real work spots behind each counter. The long
                // rests leave time to bind a book or pour coffee. Quest owners
                // remain within reach from the same spot on the public side.
                float beat=Repeat(Day*68+i*14.31f,35+i*3.1f);
                float shift=SmoothStep(0,1,Clamp01(beat/2.3f))-SmoothStep(0,1,Clamp01((beat-12-i)/2.3f));
                place.z+=shift*(i switch{0=>.76f,1=>-1.14f,2=>.92f,3=>-.88f,4=>1.63f,5=>1.26f,_=>-.83f});
            }
            Vector3 walk=place-actor.position;
            bool active=At(place,78) || gathering;
            if(actor.gameObject.activeSelf!=active)actor.gameObject.SetActive(active);
            actor.position=place;
            bool carrying=baker && Day<BreadLeft && active && !gathering && At(LinCounter,49);
            if(baker && Day<BreadLeft && bay.Breakfast.gameObject.activeSelf!=carrying)
                bay.Breakfast.gameObject.SetActive(carrying);
            if(!active)continue;
            bool speaking=SpeakingToResident && talkingTo==i;
            bool moving=!gathering && !speaking && dt>.0001f && walk.sqrMagnitude>.0000001f && walk.sqrMagnitude<.16f;
            Vector3 face=gathering?AureliaLake-place:atWindow || settingDown?Vector3.left:speaking?Here-place:moving?walk:At(place,4)?Here-place:
                baker||i==7?Vector3.left:i==4?Vector3.right:(place.x>0?Vector3.left:Vector3.right);
            face.y=0;
            if(face.sqrMagnitude>.000001f)actor.rotation=Quaternion.Slerp(actor.rotation,Quaternion.LookRotation(face),dt==0?1:1-Exp(-dt*7));
            townfolk[i].Perform(dt,speaking,moving?walk.magnitude/(dt*1.35f):0,gathering);
            if(carrying)townfolk[i].CarryLoaves(bay.Breakfast,InverseLerp(BreadReady,BreadLeft,Day));
            if(atWindow)
            {
                int sign=Day<18.403f?1:Day>18.42f?-1:0;
                if(sign!=0)townfolk[i].DrawShutter(sign,Day);
            }
        }
        ContactShadows();
    }

    readonly Vector4[] neighbourFeet=new Vector4[4];
    // Near feet benefit from soft contact even when direct sun is blocked by a roof.
    void ContactShadows()
    {
        for(int i=0;i<4;i++)neighbourFeet[i]=new Vector4(0,0,0,361);
        void Include(Vector3 p)
        {
            float d=(p-Here).sqrMagnitude;
            if(d>=neighbourFeet[3].w)return;
            int index=3;
            while(index>0 && d<neighbourFeet[index-1].w){
                neighbourFeet[index]=neighbourFeet[index-1];index--;
            }
            neighbourFeet[index]=new Vector4(p.x,p.y,p.z,d);
        }
        foreach(var person in townfolk)if(person.actor.gameObject.activeSelf)Include(person.actor.position);
        foreach(var path in rounds)if(path.local && path.Working(Day))Include(path.current);
        Shader.SetGlobalVectorArray("_NeighbourFeet",neighbourFeet);
    }

    string InquiryPrompt(bool use)
    {
        if(use)talkingTo=-1;
        string Offer(string en,string zh,System.Action action)
        {
            if(use)action();
            return Pair("E    "+en,"E    "+zh);
        }
        if(At(WindStone,4) && !CanLift)return Offer("Turn the carved stone","转动石刻",Vane);
        if(ReadLeaf(0) && !ReadLeaf(8))
        {
            if(At(Tracks,4))return Offer("Examine the split heel","查看裂开的鞋跟",()=>IceTrace(1));
            if(At(IceSeam,4))return Offer("Listen under the ice    /    G","听冰下的声音    /    G",()=>IceTrace(2));
        }
        if(!At(AureliaFountain,145))return CrossingPrompt(use);
        if(At(V(-12,4,-363),2.7f))return Offer("Garage    /    Driving notes","车库    /    驾驶手记",()=>{Notes();TurnNotes(4);});
        if(At(AureliaBed,3.3f))return Offer("My bed","我的床",SleepAtHome);
        if(At(AureliaStudy,3.5f))return Offer("Read Asha’s journal","阅读阿莎的手记",Notes);
        if(At(AureliaDisplay,3.5f))return Offer("My collection","我的收藏",()=>Ask(Pair("The shelf we built","一起做的架子"),
            LeafCount==0?Pair("Asha left one shelf empty. “For the things you bring back yourself.”","阿莎留了一层空架子。「留给你亲手带回来的东西。」"):
            Pair($"{LeafCount} keepsakes. The last one still smells of the journey. Each is paired with a stone page.",$"已经有 {LeafCount} 件纪念品了。最近的一件还带着旅途的气息。每一件都对应一张石页。"),_=>OpenBook(FirstDisplayed()),Pair("Read the stone book","翻阅石书")));
        if(At(AureliaCat))return Offer("Pet Marmalade","摸摸橘酱",()=>{bay.PetMarmalade();progress.goodbye|=256;Save();Notice(Pair("Marmalade leans against your shin. The same old rumbling purr.","橘酱蹭了蹭你的小腿。还是那熟悉的呼噜声。"));});
        if(At(AureliaClock,3.8f))return Offer("Inspect the escapement","检查擒纵机构",Clockwork);
        if(At(AureliaFountain,4) && LeafCount==10)return Offer("Hold the binding above the fountain","在喷泉上方托起书脊",Fountain);
        if(At(AureliaVault,4) && Stage>=2)return Offer("The book-shaped recess","石书形状的凹槽",Vault);
        if(At(AureliaShore,5) && Stage==4)return Offer("Join the builders","和大家一起造船",LaunchWorks);
        for(int i=0;i<townfolk.Length;i++)if(At(townfolk[i].actor.position,3.4f))
        {
            if(use){talkingTo=i;NeighborTalk(i);}
            return "E    "+names[i];
        }
        return "";
    }
    int FirstDisplayed(){for(int i=9;i>0;i--)if(ReadLeaf(i))return i;return 0;}
    void NeighborTalk(int id)
    {
        LogEvent("resident."+id,16,1,"I visited "+names[id]+".","我去见了"+Zh(names[id])+"。");
        if(Stage==5)
        {
            progress.goodbye|=1<<id;Save();
            Ask(names[id],id switch{
                0=>Pair("Keep this watch. It runs a little slow. If I set it right, you’d have no reason to bring it back.","这块表你带走。它走得慢一点儿。要是修准了，你就没理由再拿回来了。"),
                1=>Pair("Two loaves. One for the flight. The other is the heel you always stole before the bread cooled.","给你两条面包。一条路上吃，另一条的面包跟儿，趁热掰吧。小时候你总偷偷掰走。"),
                2=>Pair("Your windowsill will be green when you come back. I have the spare key.","等你回来，窗台还会是绿的。备用钥匙在我这儿。"),
                3=>Pair("I left the next volume uncut. Come back and open it with me.","下册的书页我还没裁。等你回来一起拆。"),
                4=>Pair("Your table stays by the window. I’ll tell the regulars it’s reserved.","靠窗那张桌子给你留着。有人问，我就说有客人订了。"),
                5=>Pair("No return date on this loan. You can add the next chapter yourself.","这次借书没有归还期限。下一章，留给你来写。"),
                6=>Pair("When the sky goes dark, look behind you. The whole lake will be lit.","等天色暗下来，记得回头看。我们会把湖面点亮。"),
                _=>Pair("Knock on the hull if you hear us. Sound carries a long way over water.","听见我们就敲敲船壳。水面上，声音传得远。")},null);
            return;
        }
        if(id==0 || id==2 || id==7)
        {
            int lead=id==0?1:id==2?2:4;
            progress.windLeads|=lead;Save();
            string witness=id==0?Pair("A stranger once asked me to engrave a falling arrow upside down. Said it was Jian’s seal. Look by the bell bridge at the Court.","有个生客让我把下落的箭头倒着刻。说是简师父的印记。去天灯宫的钟桥看看。"):
                id==2?Pair("See the silver veins? Only grows under a ledge at the Court. This sprig floated up into my basket. Up!","看这银色的叶脉。它只长在天灯宫悬崖下。这一枝自己飘进我的篮子，往上飘的！"):
                Pair("A light crawled up the mountain above the Incense Steps. Even the spray went uphill. Ask Jian about his waterfall.","香云天阶上方的山里，有道光往上爬。连水花都在上山。去问问简师父那道瀑布吧。");
            if(id==0)
            {
                Ask(names[0],progress.clockRepair==0?Pair("A fraction of a second lost every day. My grandfather tried to repair that clock. So did his grandfather. Perhaps it was never broken.","每天都慢那么一丁点儿。我的祖父曾经尝试修好那座钟，他的祖父也是。也许它从来就没有坏过。"):
                    progress.clockRepair==1?Pair("The tower is northeast of the fountain. Check the brass wheel under the face.","钟楼在喷泉东北边。看看钟面下的黄铜轮。"):
                    Pair("One tooth fixed, still a twelfth of a beat short. Take my pocket watch into the tower once you can fly. I’ll keep its twin here.","轮齿修好了，还是少了十二分之一拍。学会飞行后，带上我的怀表去钟楼。另一只我留着。"),p=>{
                    if(p==1){Ask("The Wind Has No Direction",witness,null);return;}
                    if(progress.clockRepair==0)progress.clockRepair=1;
                    if(progress.clockRepair==2 && HaveFlight)progress.watchSet=true;
                    Save();Notice(Pair("Old clock tower    /    Northeast of the fountain","古钟楼    /    喷泉东北方向"));
                },progress.clockRepair==2 && HaveFlight?Pair("Synchronize watches","校准两只表"):Pair("Inspect the tower","去钟楼看看"),Pair("Ask about the stranger","打听陌生人"));
            }
            else Ask(names[id],witness,_=>Track(5,false),Pair("Follow the lead","追查线索"));
            return;
        }
        int item=id==1?0:id==3?2:3;
        string speech=id switch{
            1=>Pair("You still eat the crust first? Your mother always saved it for you. I take the first batch down the lane at five.","还爱先吃面包皮吗？你妈妈总留给你。每天五点，我就把第一炉送到街那头。"),
            3=>Pair("Your atlas still opens at the same place. A bridge between winter and sand. You drew that in the margin when you were six.","你的地图册摊开还是那一页，冰雪与黄沙间架了一座桥。六岁那年你把它画在页边上。"),
            4=>Pair("Same little spoon as always? We kept it behind the till for you.","还是用以前那把小勺子？一直给你收在柜台后面呢。"),
            5 when LeafCount<9=>progress.librarySky?Pair("Your mum would light every window before you got home. Go on, look at the last line under the swan.","你妈妈总赶在你回家前把窗边的灯全点亮。去看看天鹅下面的最后一行吧。"):
                Pair("I found your thumbprint in the old lending ledger. Straight back past the reading lamps. Take the stairs on the right to see what your mum made of it.","旧借阅簿里有你的小指印。沿着台灯往里走，书就在尽头。再从进门右手边的楼梯上去，看看你妈妈画了什么。"),
            5=>Pair("Thirteen marks on the clock, twelve strokes in the noon register. Even the oldest copy skips a leaf.","钟面十三道刻度，正午只记了十二响。最早的抄本也缺了一页。"),
            _=>Pair("The lake reflects one more star than I see through the lens. The last time that happened, Asha came running.","湖里比镜筒里多一颗星。上一次这样的时候，阿莎一路跑来找我。")};
        if(id==5 || id==6){Ask(names[id],speech,_=>Notes(),Pair("Compare notes","对照手记"));return;}
        Ask(names[id],speech,_=>{
            if(progress.coins<price[item]){Notice(Pair("Not enough coins","金币不足"));return;}
            progress.coins-=price[item];AddItem(item,1);Save();Chime();Notice(goods[item]+" added to your bag");
        },Pair($"Buy {goods[item]}   ·   {price[item]} coins",$"购买{Zh(goods[item])}   ·   {price[item]} 金币"));
    }
}
