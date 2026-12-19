using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class BayIsland
{
    static float CrossingGrade(float x,float z,float h)
    {
        if(x<90 || x>406)return h;
        if(z>448 && z<615)
        {
            h=Lerp(h,8,Patch(x,z,313,357,480,583,17));
            // Carve the approaches below the bridge. Never fill the channel.
            if(Abs(z-537)<20 && x>149 && x<328)
            {
                float u=Clamp01((x-161)/155);
                float ceiling=5+3*u+4.8f*Sin(u*PI);
                h=Lerp(h,Min(h,ceiling),Patch(x,z,161,316,529,545,12));
            }
            return h;
        }
        if(z> -349 || z< -720)return h;
        // The orchard walk descends to road height on each side of the salt road.
        float west=Patch(x,z,117,201,-441,-399,12);
        float lane=Patch(x,z,268,290,-540,-470,24);
        float east=Range(z,-686,-580,28)*Range(x+.54f*(z+580),268,290,26);
        h=Lerp(h,4+3*Line(x,136,186),west);
        h=Lerp(h,4.82f+2.18f*Line(z,-540,-488),lane);
        h=Lerp(h,4.82f+7.18f*Line(-z,580,679),east);
        return Lerp(h,7,Patch(x,z,185,289,-499,-400,34));
    }
}

public sealed partial class Fernwake
{
    static readonly Vector3[] GuildHalls={V(238,7,-451),V(335,8,550)};
    readonly Figure[] stewards=new Figure[2];
    readonly GameObject[,] boughs=new GameObject[2,2];
    readonly GameObject[] fittings=new GameObject[2];
    static Vector3 Witness(int i)=>GuildHalls[i]+V(1.36f,.06f,.39f);
    static Vector3 Instrument(int i)=>GuildHalls[i]+V(-1.92f,.18f,-11);
    int Promise(int i)=>i==0?progress.canopyPact:progress.waterOath;
    static string StewardName(int i)=>i==0?Pair("Mael  ·  Elven graft keeper","梅尔  ·  精灵接枝师"):Pair("Soraya  ·  Water astronomer","索拉雅  ·  水历官");
    void MakeCrossings()
    {
        Pair("Rowanweald","花楸林");Pair("Saffron Court","藏红花庭");
        var walk=new CrossingArt(bay.root,bay.paint,lightInk);
        for(int i=0;i<2;i++)
        {
            walk.District(i,GuildHalls[i],out fittings[i],out boughs[i,0],out boughs[i,1]);
            stewards[i]=Neighbor(i==0?8:6,StewardName(i),Witness(i),208,i==0?1.04f:1);
            stewards[i].GuildDress(i==0,bay.paint);
            BayIsland.Block(bay.root,Witness(i)+V(0,.86f,0),V(.48f,1.7f,.47f));
            UpdatePact(i);
        }
        CrossingTick(0);
    }
    sealed partial class Figure
    {
        public void GuildDress(bool grove,Material surface)
        {
            var veil=new BayMesh();var circlet=new BayMesh();
            var dye=grove?C(0x246d60):C(0x8e305a);
            // An open mantle falls from the shoulders, trimmed with a gilt selvedge.
            for(int row=0;row<=13;row++)
            for(int k=0;k<=30;k++)
            {
                float u=row/13f;
                float a=(k/30f-.5f)*3.53f+PI;
                float r=.20f+.057f*u+.01f*Cos(15*a);
                var v=V(r*Sin(a),1.476f-u*(1.116f+.086f*Cos(a*4)),-.078f-u*.142f+.136f*Cos(a));
                int index=veil.Point(v,Ring(a),k==0||k==30||row==12?gold:row==1?pearl:dye*(.93f+.14f*Sin(15*a)));
                if(k>0 && row>0)veil.Quad(index-32,index-1,index,index-31);
            }
            for(int j=0;j<28;j++)
            {
                Vector3 Band(float k)=>V(.13f*Sin(k*PI/14),.095f+.014f*Sin(k*PI/7),.126f*Cos(k*PI/14));
                circlet.Pole(Band(j),Band(j+1),.008f,.008f,gold,5);
                if(j%2==0)circlet.Oval(Band(j)+V(0,.007f,0),V(.012f,.016f,.012f),jade,7,4);
            }
            foreach(int s in both)
            {
                var from=V(s*.088f,1.46f,-.062f);var to=V(s*.173f,1.345f,.14f);
                veil.Pole(from,to,.071f,.04f,dye);
                veil.Pole(to,V(0,1.254f,.196f),.018f,.007f,gold,7);
                if(grove)
                {
                    circlet.Pole(V(.084f*s,-.019f,.011f),V(.18f*s,.067f,-.036f),.041f,.001f,skin,7);
                    for(int j=0;j<7;j++)
                    {
                        var twig=V(.036f*s,.077f,.114f);
                        var end=V((.076f+j*.015f)*s,.183f+.025f*Cos(j*4.8f),.061f-j*.017f);
                        circlet.Pole(twig,end,.009f,.001f,gold,5);
                        circlet.Oval(end,V(.014f,.022f,.018f),j%2==0?dye:jade,6,4);
                    }
                }
                else
                {
                    for(int j=0;j<3;j++)
                    {
                        var point=V(s*(.097f+j*.018f),.048f,-.06f);
                        var tip=point+V(s*.03f,-.38f-j*.051f,-.04f);
                        circlet.Pole(point,tip,.047f,.024f,dye);
                        circlet.Oval(tip,V(.017f,.033f,.018f),gold,7,4);
                    }
                }
            }
            if(!grove)
            {
                circlet.Oval(V(0,.126f,-.034f),V(.152f,.091f,.15f),dye,18,9,.07f);
                circlet.Oval(V(0,.077f,.125f),V(.026f,.042f,.031f),jade,8,5);
            }
            veil.Oval(V(0,1.255f,.195f),V(.034f,.051f,.027f),jade,9,6);
            veil.Finish("Guild mantle",body,surface);
            circlet.Finish("Guild crest",head,surface);
        }
    }
    void UpdatePact(int i)
    {
        for(int j=0;j<2;j++)boughs[i,j].SetActive(Promise(i)==j+2);
    }
    void CrossingTick(float dt)
    {
        for(int i=0;i<2;i++)
        {
            var person=stewards[i].actor;
            bool visible=At(GuildHalls[i],fittings[i].activeSelf?188:165);
            if(fittings[i].activeSelf!=visible)fittings[i].SetActive(visible);
            if(person.gameObject.activeSelf!=visible)person.gameObject.SetActive(visible);
            if(!visible)continue;
            var aim=Here-person.position;aim.y=0;
            var target=aim.sqrMagnitude>.25f && aim.sqrMagnitude<21?Quaternion.LookRotation(aim):Yaw(208);
            person.rotation=Quaternion.Slerp(person.rotation,target,1-Exp(-dt*6));
            stewards[i].Perform(dt,page==Page.Inquiry && subject==person.name);
        }
    }
    string CrossingPrompt(bool use)
    {
        for(int i=0;i<2;i++)
        {
            bool forest=i==0;
            if(At(Instrument(i),3.3f))
            {
                if(use)
                {
                    int site=i;
                    if(Promise(site)>0) {Ask(StewardName(site),Promise(site)>1?Conclusion(17+site):Pair("Take your observation to the hall just north.","把观察结果带到北边的大厅。"),null); }
                    else
                    {
                        string title=StewardName(site);
                        ShowInstrument(17+site,title,forest?
                            Pair("The wind keeps the silk strip moving. A note comes from the split branch. Can the wind alone sustain it?","风一直吹动丝带。断枝发出长音。光靠风也能发声吗？"):
                            Pair("The engraved star holds still. Its reflection slips. A thread of saffron leaks out under the rim.","刻星不动，倒影却在滑。一缕藏红花丝从碗沿下渗出。"),_=>{
                            ShowInstrument(17+site,title,forest?Pair("Silence. The silk is still flying.","声音停了，丝带还在飘。"):Pair("The reflection settles on the engraved star. A maker’s mark appears beneath it.","倒影落在刻星上，星下露出工匠印记。"),_=>{
                                if(forest)progress.canopyPact=1;else progress.waterOath=1;
                                var note=forest?("The root sings again. Tell Mael in the hall to the north.","接回树根又响了。告诉北厅的梅尔。"):("The crack let water escape. Show Soraya under the northern dome.","水从裂缝渗走了。去北边穹顶下找索拉雅。");
                                pulseAt=time;pulseOrigin=Instrument(site);Chime();
                                Observe(17+site,note.Item1,note.Item2);Notice(Pair(note.Item1,note.Item2));
                            },forest?Pair("Touch the root again","重新接上树根"):Pair("Trace the mark","拓下印记"));
                        },forest?Pair("Lift the branch","抬起树枝"):Pair("Cover the crack","捂住裂缝"));
                    }
                }
                return forest?Pair("E    Pluck the harp of roots","E    拨动根弦"):Pair("E    Test the silver bowl","E    检查银碗");
            }
            if(At(Witness(i),3.65f))
            {
                if(use)HearCase(i);
                return forest?Pair("E    Speak with Mael","E    与梅尔交谈"):Pair("E    Speak with Soraya","E    与索拉雅交谈");
            }
        }
        return "";
    }
    void HearCase(int i)
    {
        bool wood=i==0;
        string who=StewardName(i);
        if(Promise(i)==0)
        {
            Ask(who,wood?Pair("Aurelia needs warning of storms. The mushroom nurseries need sleep. They hear the same song. Our elders blame the wind. Try the harp just south of this hall and tell me how the song travels.","奥蕾莉亚要听风暴预警，菌村的孩子却要睡觉。两边听见的都是同一首歌。长老说是风传的。你去敞厅南边试试树琴，听听歌声究竟走的是哪条路。"):
                Pair("The Sun Kings lent us their canal. The Garden clocks tell us when to irrigate. Now my reflected star sets an hour early. The market blames the sky. Examine the bowl just south of here.","太阳王借给我们水渠，空中花园的钟告诉我们何时灌溉。如今水里的星早落了一个时辰，集市的人都怪天。去南边看看那只银碗吧。"),null);
            return;
        }
        if(Promise(i)>=2){AfterOath(i);return;}
        string query=wood?Pair("What carries the warning when the cut branch sings?","断枝唱歌的时候，是什么在传信？"):
            Pair("Should I send a new sky chart to Babylon, or mend the instrument?","我该给巴比伦寄一张新星图，还是修好仪器？");
        Ask(who,query,pick=>{
            if(pick!=(wood?1:0))
            {
                Ask(who,wood?Pair("Wind moved the leaves. Only contact brought back the sound.","风吹得动树叶，可只有接在一起，歌声才会回来。"):
                    Pair("The engraved star is exact. Only the reflection changed as the bowl leaked.","星位刻得没错。漏水时，只有倒影在变。"),_=>HearCase(i),Pair("Reconsider","再想想"));
                return;
            }
            Ask(who,wood?Pair("So the roots carry a pulse, just as the stone does. One graft, two paths. Join the western bough to warn Aurelia, or the eastern one to send a lullaby south? I will walk the other road myself.","原来树根也像石头那样传递脉动。一枝活穗，两条路。接西枝，给奥蕾莉亚报信，还是接东枝，给南边送去摇篮曲？另一条路我亲自走。"):
                Pair("One slow bowl almost rewrote our calendar. The canal can feed one fountain tonight. Cool the western market, or bring water to the young cypresses in the east? The others must wait for dawn.","一只漏水的碗，险些改了我们的历法。今夜的水只够开一座泉。给西市降温，还是浇东园的小柏树？另一边要等到天亮。"),
                side=>{
                    if(wood)progress.canopyPact=2+side;else progress.waterOath=2+side;
                    UpdatePact(i);ResolveStop(17+i);Save();Chime();AfterOath(i);
                },wood?Pair("West · Storm warning","西枝 · 风暴预警"):Pair("West · Night market","西侧 · 夜市"),
                  wood?Pair("East · Lullaby","东枝 · 摇篮曲"):Pair("East · Cypress garden","东侧 · 柏园"));
        },wood?Pair("The passing wind","掠过的风"):Pair("Mend the bowl","补好银碗"),
          wood?Pair("Roots in contact","相接的树根"):Pair("Redraw the sky","重绘星图"));
    }
    void AfterOath(int i)
    {
        string result=i==0?Promise(i)==2?
            Pair("The western bough is lit. The watchmaker has time to board the windows. I’ll take the lullaby to the children tonight.","西枝亮了。钟表匠来得及钉好窗户。今夜我去给孩子们唱摇篮曲。"):
            Pair("The eastern bough is lit. Listen. The children are asleep. Tell the watchmaker I’ll bring the warning myself.","东枝亮了。听，孩子们睡着了。告诉钟表匠，预警由我亲自去送。"):
            Promise(i)==2?Pair("See the western jets? The weavers can work through the night. My sons will carry buckets to the garden.","看西边的水柱。织工今晚可以赶工了。我的儿子们会提水去柏园。"):
            Pair("Mist on the eastern grove. The trees have another summer. We’ll move the looms into the shade of the dome.","雾气升起来了。东园的树又能熬过一个夏天。我们把织机搬进穹顶下的阴凉处吧。");
        Ask(StewardName(i),result,null);
    }
    System.Collections.IEnumerator CrossingChecks(System.Action<bool,string> expect,System.Func<string,System.Collections.IEnumerator> photo)
    {
        var at=Here;float angle=yaw,tilt=pitch,dist=zoom,hour=worldHours;
        bool oldHud=hud,locale=Chinese;int pact=progress.canopyPact,oath=progress.waterOath;
        for(int i=0;i<2;i++)
        {
            string mark=i==0?"Rowanweald":"Saffron";
            if(i==0)progress.canopyPact=0;else progress.waterOath=0;
            hud=false;worldHours=i==0?14:18.65f;
            Place(GuildHalls[i]+V(0,.17f,-20),0);pitch=-8;zoom=desiredZoom=6;
            CrossingTick(.1f);Physics.SyncTransforms();
            yield return photo(mark);
            Place(GuildHalls[i]+V(0,.17f,-11),0);
            Interact();
            expect(page==Page.Inquiry && Promise(i)==0,mark+" evidence before speaking");
            Decide(0);Decide(0);
            for(int n=0;n<97;n++)body.Move(V(0,-.05f,.1f));
            Interact();
            expect(At(Witness(i),3) && body.isGrounded && page==Page.Inquiry,mark+" walk through open hall "+Here);
            Decide(i==0?0:1);Decide(0);
            expect(Promise(i)==1 && page==Page.Inquiry,mark+" wrong hypothesis is reversible");
            Decide(i==0?1:0);
            Words.Set(i==0);
            yield return photo(mark+"Pact");
            Decide(i);
            expect(Promise(i)==2+i && boughs[i,i].activeSelf && !boughs[i,1-i].activeSelf,mark+" local choice");
            Decide(0);
            var snapshot=JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(saveFile));
            expect((i==0?snapshot.canopyPact:snapshot.waterOath)==2+i,mark+" saved resolution");
            Place(GuildHalls[i]+V(0,.2f,-5),0);pitch=-5;zoom=desiredZoom=4;
            yield return photo(mark+"Hall");
            Place(GuildHalls[i]+V(0,.17f,-1),0);Interact();Decide(0);
            expect(Promise(i)==2+i,mark+" revisit");
        }
        // Follow the new pedestrian span all the way from the canal quarter.
        Place(V(159,5.2f,537),90);
        for(int i=0;i<1000 && Here.x<325;i++)body.Move(V(.18f,-.07f,0));
        expect(Here.x>318 && Here.y>7.89f && body.isGrounded,"Canal quarter to Saffron Court on foot "+Here);
        Words.Set(locale);
        progress.canopyPact=pact;progress.waterOath=oath;
        UpdatePact(0);UpdatePact(1);worldHours=hour;hud=oldHud;
        Place(at,angle);pitch=tilt;zoom=desiredZoom=dist;CrossingTick(0);Save();
    }
}
