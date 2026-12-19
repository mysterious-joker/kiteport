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
        0=>Pair("South vent   /   The salt film cracks. Air rushes in.","南风口   /   盐壳开裂，空气涌入。"),
        1=>Pair("Middle vent   /   The warm breath smells of soup.","中风口   /   热气里有汤的香味。"),
        _=>Pair("North vent   /   The cap exhales. The salt is on the outside.","北风口   /   菌盖在呼气，盐在外侧。")};
    string WindTruth=>Pair("Gravity is simply a rule written into this world. Once you understand who wrote it, you may begin to understand how to change it.","「重力，不过是被写进这个世界的一条法则。当你明白是谁写下了它，你便会明白，该如何改写它。」");
    string[] NewOptions()
    {
        if(encounter==5 && HaveFlight)return new[]{"Read again",Pair("Repeat the lesson","重温这一课")};
        if(ReadLeaf(encounter))return null;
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
        if(encounter==2 && progress.blooms==7)return Pair("The caps are breathing, but only just. Salt on both ends, soup steam in the middle. We have one brush. Where do we use it so the whole row gets fresh air?","菌屋总算能喘气了，可气还很微弱。两头有盐，中间冒着汤的热气。咱们只有一把刷子，刷哪儿才能让整排屋子都换上新鲜空气？");
        if(encounter==5 && (progress.leaves&31)==31 && !CanLift)return Pair("The warden calls it bad weather. I have yet to see a storm lift a stone and leave a silk flag alone. Go north to the bell bridge. Find out what the water obeys.","守门人说是风大。老夫倒没见过哪阵风，能吹起石头，却吹不动一面绢旗。往北去钟桥吧，看看那水究竟听谁的。");
        if(encounter==8 && ReadLeaf(6) && ReadLeaf(7))
        {
            if(!progress.expedition)return ResolvedStop(20)?Pair("You heard the twelve too? I counted on both hands. Had to borrow two toes! They say my brother fell through the west lake in spring. Check the tracks. I'll read the ice.","你也听见十二声了？我两只手都数完了，还得借两根脚趾！他们说哥哥开春时掉进了西边的冰镜湖。你去找脚印，我来读冰层。"):
                ResolvedStop(19)?Pair("You got the flowers to sing! Did you hear a bell under the wind? My brother taught me to listen for it. They say he fell through the lake in spring. Look west for his tracks.","你让冰花唱歌啦！听见风里的钟声了吗？是哥哥教我听的。他们说他开春时掉进了冰镜湖。去西边找找他的脚印吧。"):
                Pair("They say ice remembers every sound. Even my hiccups. The Board says my brother fell through the west lake in spring. I don't think so. You find his tracks. I'll read the winters.","听说冰记得所有声音，连我打嗝都记得。理事会说哥哥开春时掉进了西边的冰镜湖。我才不信。你找脚印，我来数数冰里有几个冬天。");
            if(progress.iceEvidence!=3)return IceClue;
            if(sequence==0)return Pair("Spring ice is clear. The white layer over those prints is the first snow of winter. And my brother always knocked twice to be let in, three times to lock up. What really happened?","春冰清透，盖住脚印的白层却是入冬的第一场雪。哥哥从小敲两下是叫我开门，敲三下，是让我锁好。那晚到底发生了什么？");
            return Pair("They sealed the Choir away from the Board’s receivers. My brother is safe. I could hear his voice again if we pierced the ice… but others could listen too. The page is yours either way.","他们封住密室，是怕理事会偷听和声众。哥哥平安就好。凿开一道缝，我就能再听听他的声音……可别人也能听见。无论你怎么选，石页都归你。");
        }
        if(encounter==9 && LeafCount==9)return Pair("Little star. The binding opened by design. Each shore had to consent. I have enough charge to send a single signal, or we can stay on the line a little longer. What do you want to do?","小星星，书扣是自己打开的。它要每一方都点头。剩下的电够发一次信号，或者咱们再多聊一会儿。你想怎么做？");
        return null;
    }
    bool Investigate(int i,int pick)
    {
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
            bit==1?Pair("The boot with the split heel comes back from the hole. A layer of white ice covers both tracks. No broken edge. Someone swept snow over a latch.","鞋跟裂开的那双靴子从洞口走了回来。两行脚印都压在白冰之下。冰缘完整，门闩上有人扫过一层雪。"):
            Pair("Three measured knocks. A sliding bolt. Through the stone you can hear a man teaching a child the same three knocks.","三下不紧不慢的叩击。接着是落闩声。隔着石头，你听见一个男人在教小孩敲同样的三下。"),null);
    }
    void Vane()
    {
        if(!progress.jianSent){Ask("The Wind Has No Direction",Pair("A leaf climbs the cliff. Master Jian at the southern gate of the Court may know why.","一片叶子爬上了悬崖。天灯宫南门的简师父也许知道缘由。"),null);return;}
        string facing=progress.vane switch{
            0=>Pair("The carved point faces down. Water covers the lower writing.","石刻尖端向下，水流盖住了下方的字。"),
            1=>Pair("A quarter turn. The water falls sideways, but the lowest strokes are still wet.","转过四分之一圈，水横着落下。最下面的笔画仍然沾水。"),
            _=>Pair("Drops climb into the upper cup. The dry cuts read “Even the stone follows the point.” What changed?","水珠升入上盏。干燥的刻痕写着「石亦随锋」。改变的是什么？")};
        Ask("The Wind Has No Direction",facing,pick=>{
            if(pick==0){progress.vane=(progress.vane+1)%3;Save();Vane();return;}
            if(pick==1){Ask("The Wind Has No Direction",Pair("The pennant never moved. Watch the suspended stones as the point turns.","旗子纹丝不动。转动石刻，再看看悬石。"),_=>Vane(),Pair("Try again","再试一次"));return;}
            progress.flowRead=true;Save();
            Ask(Pair("Master Jian","简师父"),WindTruth,_=>{
                progress.liftLesson=true;Save();Track(5,false);BeginFilm(LessonCut,true);
            },Pair("Lift a single leaf","托起一片叶子"));
        },progress.vane==2?new[]{Pair("Turn again","再转一次"),Pair("The wind changed","风向变了"),Pair("The direction of falling","下落的方向变了")}:new[]{Pair("Turn the stone","转动石刻")});
    }
}
