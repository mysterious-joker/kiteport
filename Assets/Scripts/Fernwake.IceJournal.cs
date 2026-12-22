using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;
using W=WinterVista;

public sealed partial class Fernwake
{
    void LooseStag()
    {
        Ask(Pair("The survey line","测量绳"),
            Pair("The stag pulls back. Each time it does, the red cord tightens around its ankle. The other end is wrapped twice around a peg.","白鹿往后挣。每挣一下，红绳就在脚踝上勒紧一分。绳子的另一头在木桩上绕了两圈。"),
            i=>{
                if(i==0){Notice(Pair("It flinches. I need slack in the rope first.","白鹿一颤。得先让绳子松下来。"));return;}
                if(i==2)return;
                progress.stagSafe=true;guideNode=0;winter.rope.gameObject.SetActive(false);
                LogEvent("stag",20,4,"I freed a white stag from a survey line. It waited for me on the path to the frozen waterfall.","我解开了缠住白鹿的测量绳。它在通往冰瀑的路上等我。");
                Save();Chime();Notice(Pair("The stag looks back. Walk with it.","白鹿回头看着你。跟它走。"));
            },Pair("Pull at the hoof","拉蹄边的绳子"),Pair("Release the peg","松开木桩上的绳"),Pair("Leave it alone","先别惊动它"));
    }
    void PlayCylinder()
    {
        progress.frostNotes|=1;
        LogEvent("veynote",19,0,"Vey found a bell buried in the wind. The cylinder frosts three times on the west and twice on the east.","薇雅在风里听出了钟声。刻筒西侧结了三道霜，东侧两道。");
        Save();
        soundscape?.IceFlute(2,.17f);Chime();
        if(ResolvedStop(19))
        {
            Ask(BellHorn,storm>.74f?Pair("A gale reaches the outer petals. The recording gives up a whisper between notes. “The observatory was old when we cut this road.”","大风吹到了外层花瓣。录音的间隙里浮出一句低语。「我们凿出这条路的时候，那座观星台就已经很古老了。」"):
                Pair("The carved stag has a red line round one foot. In the valley, hoof prints lead west from the lake’s southern shore.","刻筒上的白鹿脚边刻着一道红线。山谷里，一行蹄印从湖南岸向西延伸。"),null);
            return;
        }
        Ask(Pair("17   /   Vey’s field notes   /   Under the wind","17号   /   薇雅的考察笔记   /   风声深处"),
            Pair("“They all wrote down wind. Slow it down. There’s a bell under it!” A white stag marks the handle. Three frost flowers form on the west rim and two on the east. Beyond the tent, two vanes feed the ice flowers.","「他们都记成风声。转慢点儿，底下藏着一声钟！」把手上刻着白鹿。西三朵，东两朵，霜花结在刻筒两端。帐篷外，一对风标把风送进冰花。"),
            i=>{if(i==0)TestFlowers();},
            Pair("Play against the ice","与冰花合奏"),Pair("Inspect the vanes","去看风标"));
    }
    void TurnIce(int i)
    {
        int count=1+(i==0?progress.windWest:progress.windEast);
        if(ResolvedStop(19))
        {
            soundscape?.IceFlute(count-1,.16f);
            Notice(Pair("The flowers sing back. The sled waits west of camp.","冰花应声低鸣。雪橇在营地西边等你。"));return;
        }
        void Turn(int pick)
        {
            if(pick==2)
            {
                if(!SpendSpirit(12))return;
                if(i==0)progress.windWest=2;else progress.windEast=1;
                pulseAt=time;pulseOrigin=W.Vane(i);
            }
            else
            {
                int n=(count+(pick==1?0:1))%3;
                if(i==0)progress.windWest=n;else progress.windEast=n;
            }
            int now=1+(i==0?progress.windWest:progress.windEast);
            soundscape?.IceFlute(now-1,.17f);
            Save();
            Notice(Pair($"Frost flowers    /    {now}    •    Listen again at the horn",$"霜花   /   {now} 朵    •    回听音筒试奏"));
        }
        string title=i==0?Pair("Western stem","西侧花茎"):Pair("Eastern stem","东侧花茎");
        string line=Pair($"{count} of 3 frost flowers. The vane catches a different hollow stem at each turn. Match both sides of the recording, then try the horn under the red tent.",
            $"已结出 {count} 朵霜花，最多三朵。风标每转一格，风就吹进另一根空心花茎。配好刻筒两侧的花纹，再回红帐篷试奏。");
        string left=Pair("Turn left","左转"),right=Pair("Turn right","右转");
        if(CanWeave && (developerMode || (progress.frostNotes&1)!=0) && count!=(i==0?3:2))Ask(title,line,Turn,left,right,FreeCasting?Pair("Weave wind  /  Free","织风  /  免消耗"):Pair("Weave wind  /  12","织风  /  12 灵力"));
        else Ask(title,line,Turn,left,right);
    }
    void TestFlowers()
    {
        int west=progress.windWest+1,east=progress.windEast+1;
        if(west!=3 || east!=2)
        {
            Ask(BellHorn,Pair($"The two patterns beat against each other. West shows {west} and east shows {east}. The old cylinder carries three in the west and two in the east. The vanes stand north of the tent.",
                $"两道波纹相互干扰。西侧 {west} 朵，东侧 {east} 朵。旧刻筒上是西三东二。风标在帐篷北边。"),null);return;
        }
        pulseAt=time;pulseOrigin=W.Horn;
        soundscape?.IceFlute(1,.28f);ResolveStop(19);
        Notice(Pair("A red-eyed kite sketch under the snow! Follow the runners west.","雪下露出红眼鸢星图！沿雪橇印往西。"));
    }

    void TurnStars()
    {
        if(ResolvedStop(20)){RingSeats();return;}
        bool refract=CanRefract && progress.starWheel!=2;
        string eyeName=progress.starWheel switch{
            0=>Pair("The red eye faces down. The reflected eye is at the top.","红眼朝下，星影的红眼在上方。"),
            1=>Pair("The red eye faces left. The reflected eye is at the top.","红眼朝左，星影的红眼在上方。"),
            2=>Pair("The two red eyes overlap. One wing is shorter than the other, just like the reflection.","两只红眼重叠，一边的翅膀短些，和星影一样。"),
            _=>Pair("The red eye faces right. The reflected eye is at the top.","红眼朝右，星影的红眼在上方。")
        };
        Ask(RedKite,eyeName,i=>{
            if(i==2)
            {
                if(progress.starWheel!=2)
                {
                    Notice(Pair("The two shadows split. Match the red eye and the short wing.","两道影子分开了。让红眼和短翼都重合。"));return;
                }
                RingSeats();return;
            }
            if(i==1 && refract)
            {
                if(!SpendSpirit(12))return;
                progress.starWheel=2;pulseOrigin=W.Chart;pulseAt=time;
            }
            else progress.starWheel=(progress.starWheel+(i==0?1:3))%4;
            Save();Chime();
            Notice(Pair("E    Check the two red eyes","E    核对两只红眼"));
        },Pair("Quarter turn right","右转四分之一圈"),refract?(FreeCasting?Pair("Refract  /  Free","折光  /  免消耗"):Pair("Refract  /  12","折光  /  12 灵力")):Pair("Quarter turn left","左转四分之一圈"),Pair("Release the hammer","放开钟锤"));
    }
    void RingSeats()
    {
        LogEvent("hammer",20,0,"The observatory names a bare hill where Aurelia stands. I know the first twelve bells. The empty seat sights the upper Court.","古观星台把奥蕾莉亚标作荒丘。前十二声钟，我都认得。空位指向天灯宫上方。");
        ResolveStop(20);bellWait=0;bellSeat=0;
        for(int i=1;i<13;i++)winter.tones[i].gameObject.SetActive(false);
        Notice(Pair("The map shows a bare hill where Aurelia stands. Count the lights.","星图上，奥蕾莉亚所在的地方还是荒丘。数数亮起的灯。"));
    }
}

sealed partial class BayAudio
{
    readonly AudioClip[] iceFlutes=new AudioClip[3];
    public void IceFlute(int i,float volume)
    {
        if(muted || !effects)return;
        if(!iceFlutes[i])
        {
            float note=i==0?98:i==1?146.83f:196;
            var wave=Mono(3.28f);
            Mode(wave,0,note,.53f,.84f,.47f);
            Mode(wave,.11f,note*2.001f,.32f,.78f,.41f);
            Mode(wave,.24f,note*2.016f,.18f,.71f,.5f);
            Mode(wave,.29f,note*3f,.071f,.68f,.62f);
            Mode(wave,.61f,note*4.93f,.036f,.62f,.34f);
            iceFlutes[i]=Space("Air through hollow ice",wave);
        }
        effects.PlayOneShot(iceFlutes[i],volume);
    }
}
