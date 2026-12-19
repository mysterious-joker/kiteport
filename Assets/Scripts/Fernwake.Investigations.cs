using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    static readonly Vector3 WindStone=V(1077.9f,215.1f,-1033), Tracks=V(451,32.19f,1223), IceSeam=V(438,32.19f,1234);
    string WindClue=>Pair("Walk north from the main court to the start of the bell bridge. Follow the rising leaves. Turn the stone with E and look for the dry inscription.","从正殿向北，到钟桥桥头。跟随逆风而上的叶子，按 E 转石，设法让铭文露出水面。");
    string IceClue=>progress.iceEvidence==3?
        Pair("Return to Princess Vey at the throne. Did the expedition fall in, or seal the chamber?","回到王座旁找薇雅公主。考察队是落水了，还是封住了密室？"):
        Pair("West of the palace, investigate the tracks with E and sound the glowing seam with G. Either order works.","去王宫西边的冰镜湖。按 E 查脚印，按 G 探听发光的冰缝，先后不限。");
    string FlowerLog(int id)=>id switch{
        0=>Pair("South vent   /   Ribbon barely pulls inward. Salt blocks the intake.","南风口   /   丝带微弱地向内飘。盐壳堵住入口。"),
        1=>Pair("Middle vent   /   The warm breath smells of soup.","中风口   /   热气里有汤的香味。"),
        _=>Pair("North vent   /   The cap exhales. The salt is on the outside.","北风口   /   菌盖在呼气，盐在外侧。")};
    string WindTruth=>Pair("Gravity is simply a rule written into this world. Once you understand who wrote it, you may begin to understand how to change it.","「重力，不过是被写进这个世界的一条法则。当你明白是谁写下了它，你便会明白，该如何改写它。」");
    string[] NewOptions()
    {
        if(encounter==5 && HaveFlight)return new[]{"Read again",Pair("Repeat the lesson","重温这一课")};
        if(ReadLeaf(encounter))return null;
        if(encounter==9 && (LeafCount<9 || OpenStop>=0 || progress.focused==0))
            return new[]{OpenStop>=0 || LeafCount<9?Pair("Show remaining lead","查看未结的线索"):Pair("Focus through the gap","沿空位对焦")};
        if(encounter==3 && NeedBell)return new[]{Pair("Find the plinth","找钟座")};
        if(encounter==2 && progress.blooms==7)return new[]{Pair("Seal the salt out","封住有盐的风口"),Pair("Clear the southern intake","清理南面的进风口"),Pair("Seal the warm vent","堵住热风口")};
        if(encounter==5 && (progress.leaves&31)==31 && !CanLift)return new[]{Pair("Find the inverted falls","寻找倒流的瀑布")};
        if(encounter==8 && ReadLeaf(6) && ReadLeaf(7))
        {
            if(!progress.expedition || progress.iceEvidence!=3)return new[]{Pair("Investigate the lake","去冰镜湖调查")};
            return sequence==0?new[]{Pair("They drowned","他们溺水了"),Pair("They closed it from within","他们从里面封住了门")}:
                new[]{Pair("Keep the seal","维持封印"),Pair("Open a narrow channel","开一道窄缝")};
        }
        return null;
    }
    string NewSpeech()
    {
        if(ReadLeaf(encounter))
        {
            if(encounter==8 && progress.iceChoice>0)return progress.iceChoice==1?
                Pair("I skated out and read him a whole story. I did the wolf's voice, too. The seal stayed shut. Up on Bellflower, there's a bell hiding in the wind. Want to hear it?","我滑过去给哥哥念了整整一个故事，还学了狼叫。封印好好的。铃花冰川的风里也藏着一声钟响，想去听听吗？"):
                Pair("I heard Gran singing through the crack. She still gets the last bit wrong! The Board heard it too. I'm taking first watch. Try the listening horn up on Bellflower.","我听见奶奶在冰缝里唱歌啦。最后一句还是唱错了！理事会也听见了。今晚我先守着，你去铃花冰川试试听音筒吧。");
            if(encounter==9 && !Revealed)return Pair("The last sheet is blank on my side too. Do you remember the clock we used to set our watches by?","我这边看到的最后一页也是空的。还记得我们常用来对表的那座钟吗？");
            return null;
        }
        if(encounter==3)return NeedBell?BellLead:progress.currentGate==3?
            Pair("That cherry sprig is Sayo’s. She casts bells in Petalfall. You followed the turn instead of cutting across our nursery. I’ll teach you to breathe with the tide. Here’s what my children found inside a lens.","这枝樱花是落樱乡铸钟师小夜的印。你跟着洋流拐弯，没从育儿室抄近路。我教你潮息吧。这片石头，是孩子们在透镜里发现的。"):
            Pair("The Board cut through the nursery hunting this stone. Can you find the safe way around? Follow three streams through the rings, then touch the bell post west of the last one.","理事会为了找石片，挖穿了我们的育儿室。你能绕开它吗？顺着三道洋流穿过圆环，再去摸摸最后一环西边的钟座。");
        if(encounter==1 && progress.translated)return Pair("Asha’s clasp projects the echo above the lock. Reed → Tide → Star. A wrong press leaves the other seals lit.","阿莎的书扣把回声投在石锁上。芦苇→潮汐→星辰。按错时，已经点亮的印不会熄灭。");
        if(encounter==7 && Day>=6 && Day<19)return Pair("Meet me after dark. Step outside and press N to advance to my shift.","天黑来见我吧。出去按 N 就能等到我值班。");
        if(encounter==7)return progress.backup?
            Pair("I've recorded the baseline. Even with our intake isolated, a second beat comes through. Relay L, Lionwind mill. Our reserve wheel is running. Shall I move the wards over? No interruption.","基线录好了。隔离输入后仍有第二道节拍。L号中继，狮风堡风车。备用轮已启动。把病房切过去吗？不会断电。"):
            Pair("Hear that second beat under my test hum? Relay L, Lionwind mill. The page powers the wards. We can use the Gardens’ spare wheel. Otherwise nurses have hand pumps ready for a seven-minute outage.","测试嗡鸣下面还有节拍。L号中继，狮风堡风车。石页给病房供电。可以接空中花园的备用轮，否则会停电七分钟，护士已备好手泵。");
        if(encounter==9 && (LeafCount<9 || OpenStop>=0)){
            int left=0;foreach(var b in Journey)if(!ResolvedStop(b.port))left++;
            return Pair($"The lens is out of focus. Missing {9-LeafCount} leaves and {left} local findings.  "+AimText(),$"镜片尚未对焦。缺{9-LeafCount}页，另有{left}项调查未结。"+Zh(AimText()));
        }
        if(encounter==9 && progress.focused==0)return Pair("The twelve bearings are worn bright. The silent gap in the lake recording gives a thirteenth line. Align the telescope there.","十二条刻线磨得发亮。借星湖录音里无声的空位指向第十三条线。沿它校准望远镜。");
        if(encounter==2 && progress.blooms==7)return Pair("The caps are breathing, but only just. Salt on both ends, soup steam in the middle. We have one brush. Where do we use it so the whole row gets fresh air?","菌屋总算能喘气了，可气还很微弱。两头有盐，中间冒着汤的热气。咱们只有一把刷子，刷哪儿才能让整排屋子都换上新鲜空气？");
        if(encounter==5 && (progress.leaves&31)==31 && !CanLift)return Pair("The warden calls it bad weather. I have yet to see a storm lift a stone and leave a silk flag alone. Go north to the bell bridge. Find out what the water obeys.","守门人说是风大。老夫倒没见过哪阵风，能吹起石头，却吹不动一面绢旗。往北去钟桥吧，看看那水究竟听谁的。");
        if(encounter==8 && ReadLeaf(6) && ReadLeaf(7))
        {
            if(!progress.expedition)return ResolvedStop(20)?Pair("You heard the twelve too? I counted on both hands. Had to borrow two toes! They say my brother fell through the west lake in spring. Check the tracks. I'll read the ice.","你也听见十二声了？我两只手都数完了，还得借两根脚趾！他们说哥哥开春时掉进了西边的冰镜湖。你去找脚印，我来读冰层。"):
                ResolvedStop(19)?Pair("You got the flowers to sing! Did you hear a bell under the wind? My brother taught me to listen for it. They say he fell through the lake in spring. Look west for his tracks.","你让冰花唱歌啦！听见风里的钟声了吗？是哥哥教我听的。他们说他开春时掉进了冰镜湖。去西边找找他的脚印吧。"):
                Pair("They say ice remembers every sound. Even my hiccups. The Board says my brother fell through the west lake in spring. I don't think so. You find his tracks. I'll read the winters.","听说冰记得所有声音，连我打嗝都记得。理事会说哥哥开春时掉进了西边的冰镜湖。我才不信。你找脚印，我来数数冰里有几个冬天。");
            if(progress.iceEvidence!=3)return IceClue;
            if(sequence==0)return Pair("The Board wrote April. Our log says 8 December. His partner wore the split heel. My brother and I knocked twice to enter, three times to lock up. Three from below, then his bolt. Did the ice break?","理事会说是四月，日志却写着十二月八日。裂跟靴是同伴的。我和哥哥从小敲两下进门，三下锁门。下方三响，随后是内闩。真是冰破了吗？");
            return Pair("They sealed the Choir away from the Board’s receivers. My brother is safe. I could hear his voice again if we pierced the ice… but others could listen too. He stayed to guard that bolt. His list says Bellflower, cylinder 17.","他们封住密室，是怕理事会偷听和声众。哥哥平安就好。凿开一道缝，我就能再听听他的声音……可别人也能听见。他留下守着内闩。清单写着铃花冰川，17号刻筒。");
        }
        if(encounter==9 && LeafCount==9)return Pair("Little star. A pressure fold broke the amber. The binding let go by design. Each shore had to consent. I have enough charge to send a single signal, or we can stay on the line a little longer. What do you want to do?","小星星，压力褶皱震裂了琥珀。装订机关按设计松开了。它要每一方都点头。剩下的电够发一次信号，或者咱们再多聊一会儿。你想怎么做？");
        return null;
    }
    bool Investigate(int i,int pick)
    {
        if(i==9 && (OpenStop>=0 || LeafCount<9)){FollowLead();return true;}
        if(i==9 && progress.focused==0){
            progress.focused=1;Save();Chime();return true;
        }
        if(i==2 && progress.blooms==7)
        {
            if(pick!=1){response=Pair("Cover that opening and the rafters start to creak. The south flower draws air in. The north one breathes out. We need both.","刚堵上，房梁就吱呀响。南边吸气，北边呼气。两个口都得通。");return true;}
            progress.airSolved=true;
        }
        if(i==5 && (progress.leaves&31)==31 && !CanLift)
        {
            progress.jianSent=true;Save();Track(5,false);return true;
        }
        if(i==8 && ReadLeaf(6) && ReadLeaf(7))
        {
            if(!progress.expedition || progress.iceEvidence!=3){progress.expedition=true;LogEvent("vey",2,2,"Vey doubts the report. We split the work. She reads winters, I look for the tracks.","薇雅不信那份报告。我们分好了工，她读冰层，我找脚印。");Save();Track(8,false);return true;}
            if(sequence==0)
            {
                if(pick==0)response=Pair("No broken edge. The prints go both ways. Count the knocks again. Three, all from below.","没有碎冰，脚印有去有回。再数数那三声，全是从下面传来的。");
                else sequence=1;
                return true;
            }
            progress.iceChoice=pick+1;Restore(8);return true;
        }
        return false;
    }
    void IceTrace(int bit)
    {
        progress.iceEvidence|=bit;
        if(bit==1)LogEvent("prints",2,0,"Two sets of tracks. The split heel came back.","两行脚印。裂跟的靴子走回来了。");
        else LogEvent("knocks",2,0,"Three knocks from under the ice.","冰下传来三声敲击。");
        if(progress.expedition){tracked=8;pin=-1;}
        pulseAt=time;pulseOrigin=Here;
        Save();
        if(bit==2){soundscape?.GateCall(3);Chime();}
        Ask(bit==1?Pair("Under the first snow","初雪之下"):Pair("The seam","冰缝"),
            bit==1?Pair("8 Dec · expedition log. ‘I go down by choice. My partner, split heel, goes back alone.’ The hatch is intact. The split heel returns. Someone swept the latch clear.","12月8日考察日志：「我自愿下去。穿裂跟靴的同伴独自返回。」舱盖完好，裂跟脚印折返，锁闩上的雪被人仔细扫净。"):
            Pair("Three measured knocks. An inside bolt slides home. Through the stone you can hear a man teaching a child the same three knocks.","三下不紧不慢的叩击。接着内闩落下。隔着石头，你听见一个男人在教小孩敲同样的三下。"),null);
    }
    void Vane()
    {
        string facing=progress.vane switch{
            0=>Pair("The carved point faces down. Water covers the lower writing.","石刻尖端向下，水流盖住了下方的字。"),
            1=>Pair("A quarter turn. The water falls sideways, but the lowest strokes are still wet.","转过四分之一圈，水横着落下。最下面的笔画仍然沾水。"),
            _=>Pair("Drops climb into the upper cup. The dry cuts read “Even the stone follows the point.” What changed?","水珠升入上盏。干燥的刻痕写着「石亦随锋」。改变的是什么？")};
        Ask("The Wind Has No Direction",facing,pick=>{
            if(pick==0){progress.vane=(progress.vane+1)%3;Save();Vane();return;}
            if(pick==1){Ask("The Wind Has No Direction",Pair("The pennant never moved. Watch the suspended stones as the point turns.","旗子纹丝不动。转动石刻，再看看悬石。"),_=>Vane(),Pair("Try again","再试一次"));return;}
            progress.flowRead=true;Save();
            if(!progress.jianSent || (progress.leaves&31)!=31){
                Observe(8,"Still silk. Both water and stone fell along the arrow. Show Jian the first five leaves.","绢旗没动。水石都沿箭头落下。带前五页见简师父。");
                Ask("The Wind Has No Direction",Pair("The test holds. Take the first five leaves to Jian at the south gate.","试验成功。带前五页到南门找简师父。"),null);return;
            }
            Ask(Pair("Master Jian","简师父"),WindTruth,_=>{
                progress.liftLesson=true;Save();Track(5,false);BeginFilm(LessonCut,true);
            },Pair("Lift a single leaf","托起一片叶子"));
        },progress.vane==2?new[]{Pair("Turn again","再转一次"),Pair("The wind changed","风向变了"),Pair("The direction of falling","下落的方向变了")}:new[]{Pair("Turn the stone","转动石刻")});
    }
}
