using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    bool keepPlan,atCasement;
    bool resumedBelowKeep;
    string KeepRecoveryText=>Pair("Back on solid ground at Lionwind Keep.","已回到狮风堡的安全落脚点。");

    Vector3 KeepFoothold(ref float heading)
    {
        var p=progress.safe;
        if(progress.hasSafe && float.IsFinite(p.x+p.y+p.z) && Lionwind.Near(p) && !Lionwind.BelowFoundations(p)
            && Physics.Raycast(p+Vector3.up*.35f,Vector3.down,out var floor,.6f,WorldMask,QueryTriggerInteraction.Ignore)
            && floor.normal.y>.73f && !Lionwind.BelowFoundations(floor.point)
            && !Physics.CheckCapsule(floor.point+Vector3.up*.32f,floor.point+Vector3.up*1.2f,.28f,WorldMask,QueryTriggerInteraction.Ignore))
        {
            // At the west doorway a north/south view puts the camera inside
            // the jamb. Face along the corridor when recovering here.
            var local=floor.point-Lionwind.Origin;
            if(local.x>=-36 && local.x< -28 && Abs(local.y+5)<.2f && Abs(local.z-38)<1)
                heading=90;
            return floor.point+Vector3.up*body.skinWidth;
        }
        // Flat centre of the service landing, clear of the kitchen door and ramp.
        heading=90;
        return Lionwind.Origin+V(-35,-4.96f,38);
    }

    // Only used if a controller escapes below B2 or an old dive resumes there.
    // Place clears fall distance, swim and flight motion before the next step.
    void ReturnToKeep(float heading)
    {
        var point=KeepFoothold(ref heading);
        Place(point,heading);
        progress.safe=progress.lastFoot=Here;
        progress.hasSafe=progress.localResume=true;
        progress.wasDiving=false;
        progress.lastYaw=heading;
        glideLock=false;
        Notice(KeepRecoveryText);
    }
    float casementBlend;
    bool ByCasement=>At(Lionwind.Origin+V(0,12,25.45f),1.75f) && !flying && ride==null;
    void CasementView(float dt)
    {
        if(!ByCasement || velocity.sqrMagnitude>.05f || page!=Page.Explore)atCasement=false;
        casementBlend=MoveTowards(casementBlend,atCasement?1:0,1.58f*dt);
        if(casementBlend<=0)return;
        float u=SmoothStep(0,1,casementBlend);
        Transform view=eye.transform;
        var pos=Lionwind.Origin+V(0,13.94f,24.37f);
        var target=Lionwind.Origin+V(0,5.6f,-47);
        view.SetPositionAndRotation(Vector3.Lerp(view.position,pos,u),
            Quaternion.Slerp(view.rotation,Quaternion.LookRotation(target-pos),u));
        eye.fieldOfView=Lerp(eye.fieldOfView,73,u);
    }
    bool InPalace=>Lionwind.Near(Here) && (Here.y<13.9f || Abs(Here.x+1330)<30 && Here.z>629 && Here.z<653 && Here.y<31.45f);
    // Zero predates the lever. A previously completed investigation still has
    // the isolated line, even in saves that predate the observed bit.
    bool Braked=>progress.relayBrake==1 || progress.relayBrake==0 && (ResolvedStop(13) || (progress.observed&1<<13)!=0);
    void LionTick(float dt)
    {
        var site=bay.keep;var local=Here-Lionwind.Origin;
        site.Tick(time,dt,Here,Braked,Day);
        if(!Lionwind.Near(Here)){keepPlan=false;soundscape?.QuietKeep();return;}
        for(int j=0;j<3;j++)site.pins[j].localPosition=V(-2.28f+j*1.36f,7.11f,45.37f+(progress.reliefPin==j?.47f:0));
        soundscape?.WindPass(local,site.Speed,site.phase,InPalace,time,Day);
    }

    Vector3 GalleryWaypoint()
    {
        var o=Lionwind.Origin;
        var p=Here-o;
        if(Abs(p.x-10.5f)<2.62f && p.z>=-12.4f && p.z<11.5f && p.y<=.38f)
            return o+V(10.5f,-10,13);
        if(p.y> -8f || !Lionwind.Near(Here))return o+V(10.5f,0,-12.7f);
        if(p.z>11 && p.x>1.8f)return o+V(0,-10,13);
        if(p.z>3)return o+V(0,-10,2.6f);
        if(p.z> -2.5f && Abs(p.x)<2.5f)return o+V(p.x>0?4:-4,-10,Mathf.Min(p.z,2));
        if(p.z> -2.5f)return o+V(p.x>0?4:-4,-10,-4);
        return o+V(0,-10,-4);
    }

    void RelayControl()
    {
        bool held=Braked;
        string title=Pair("Relay L   /   Governor’s circuit","L 号中继   /   总督专线");
        string baseline=ResolvedStop(7)?
            Pair("Sen’s trace. The hum in my palm is steady. Something underneath keeps catching, like a skipped tooth. The brass cable leads to the east mill.",
                "跟沈博士的记录一样。手心里的嗡鸣很稳，底下却有东西一顿一顿的，像齿轮跳了齿。铜索通往东边的风车。"):
            Pair("One steady hum and a hitch I can barely feel. A brass line links this steel to the east mill. The millers use a separate shaft for flour.",
                "嗡鸣里夹着一点几乎察觉不到的停顿。铜索将钢剑和东边的风车相连，磨面粉的风车另有转轴。");
        if(!held){
            Ask(title,baseline,a=>{
                if(a!=0)return;
                progress.relayBrake=1;progress.finds|=1<<7;Discover(13);
                if(OpenStop==13 && (pin==13 || pin<0 && tracked<0)){pin=13;routePin=true;}
                LogEvent("lion.brake",13,0,"I pulled the brake on Relay L. The brass stair east of the sword leads under the paving.","我拉下了 L 号中继的刹闸。剑东侧的黄铜扶梯通到石板下方。");
                Save();Notice(Pair("East sails slowing   ·   Follow the brass stair down, east of the sword","东侧帆叶正在减速   ·   从剑东侧的铜扶梯下楼"));
            },Pair("Brake the east mill","停下东侧风车"),Pair("Leave it running","暂不制动"));return;
        }
        if(bay.keep.Speed>.01f){
            Notice(Pair("The east axle is slowing. Wait for the sails to stop.","东边的轮轴正在减速，等帆叶停稳。"));return;
        }
        ShowInstrument(13,title,ResolvedStop(13)?Conclusion(13):
            Pair("The brake takes the hum out of the line. Three knocks still rise through the stone. East of the sword, descend the brass stairs and turn left twice. Who made the recording?",
                 "制动后嗡鸣消失了，石头里却还传来三下敲击。走剑东侧的铜扶梯下去，向左转两次。是谁留下了记录？"),
            a=>{if(a==1){progress.relayBrake=2;Save();}else bay.keep.Replay();},
            Pair("Replay the knocks","重听三响"),Pair("Release brake","松开刹闸"));
    }

    void ReadSmokedGlass()
    {
        if(!Braked || bay.keep.Speed>.01f){
            Ask(Pair("Listening gallery","听音廊"),Braked?Pair("The stylus is settling. Give it a moment.","唱针还在晃，等它停稳。"):
                Pair("A continuous line hides the smaller strokes. The brake is beside the sword, or at the east mill. The west mill feeds the bakery.","细小的刻痕被连续的波纹盖住了。剑旁和东磨坊都有刹闸。西磨坊给面包房磨面。"),null);return;
        }
        bay.keep.Replay();
        string en="Three cuts in the glass. Tag 17, Miran, Vey’s brother. On 4 April the Board reported a fall through spring ice. Ask Vey in Winterglass about his signal.";
        string zh="玻璃上留下三道划痕。17 号铭牌属于米兰，薇雅的哥哥。理事会 4 月 4 日的报告称他在春天失足坠冰。去霜镜王国问薇雅这信号的意思。";
        if(!ResolvedStop(13))Observe(13,en,zh);
        ShowInstrument(13,Pair("17   /   Miran’s winter expedition","17   /   米兰的冬季考察"),
            ResolvedStop(2)?Pair("Miran’s three knocks. I know that signal now. Plate 17 and the Board’s 4 April report give two very different accounts of the same expedition.","米兰的三声敲击。现在我认得这个暗号了。17 号刻片和理事会 4 月 4 日的报告，对同一次考察给出了两种截然不同的说法。"):
            Pair("The east shaft is still. Three even strokes. Tag 17 belongs to Miran, Vey’s brother. The Board’s dispatch of 4 April says he fell through spring ice. Would an accident explain a repeated pattern?",
                 "东边的转轴停了。三道刻痕，间距相等。17 号铭牌属于薇雅的哥哥米兰。理事会 4 月 4 日的公文说他春天失足坠冰。意外能解释这反复出现的节奏吗？"),
            a=>{
                if(a==1){ReadSmokedGlass();return;}
                ResolveStop(13);ShowInstrument(13,PlaceLabel(13),Conclusion(13),null);
            },ResolvedStop(2)?Pair("File both records","保存两份记录"):Pair("Take both records to Vey","带两份记录去找薇雅"),Pair("Compare again","重新比对"));
    }
    string LionPrompt(bool use)
    {
        var p=Here-Lionwind.Origin;
        if(ByCasement)
        {
            if(use)atCasement=!atCasement;
            if(atCasement)return Pair("E    Step back   /   East mill on the left, grain on the right","E    退后   /   左边是试验风车，右边是磨坊");
            return Pair("E    Look down at the sword and both mills","E    凭窗俯瞰庭剑与两座风车");
        }
        if((Here-Relics[7].p).sqrMagnitude<30 && Abs(p.y)<2.6f || (p-Lionwind.Lever).sqrMagnitude<10){
            if(use)RelayControl();
            return Braked?Pair("E    Relay L   /   Replay or release","E    L 号中继   /   重播或松闸"):Pair("E    Feel the hum   /   Test brake","E    感受嗡鸣   /   试刹闸");
        }
        if((p-Lionwind.Recorder).sqrMagnitude<14){
            if(use)ReadSmokedGlass();
            return Pair("E    Compare the glass and dispatch","E    比对玻璃刻痕与公文");
        }
        if((p-V(0,6,45)).sqrMagnitude<16){
            if(use)Ask(Pair("Bréval   /   Storm drill","布雷瓦尔   /   风暴演习"),
                Pair("When the stone lions called, the millers shortened sail. Engineers later fitted the same pass with a steel line. Move the brass marker along the warning route.",
                    "石狮低吼时，磨坊主便收帆。后来工程师沿着这条预警路线架设了钢索。挪动地图上的铜标，看看它的走向。"),
                a=>{progress.reliefPin=a;Save();},Pair("Gate","城门"),Pair("Sword","庭剑"),Pair("Mill","风车"));
            return Pair("E    Trace the old warning line","E    查看旧预警线");
        }
        if((p-V(0,12,46)).sqrMagnitude<14){
            if(use)Ask(Pair("Expedition archive   /   receipt","考察档案   /   收条"),
                Pair("Issued to Miran, Winterglass. One smoked plate, No. 17. The duplicate is kept in the listening gallery under the court. A smaller hand has drawn two lions in the margin.",
                     "霜镜王国，米兰领用。烟熏玻璃片一块，编号 17。副本留存于剑庭下方的听音廊。页边有人用稚嫩的笔触画了两头狮子。"),null);
            return Pair("E    Read the expedition receipt","E    阅读考察收条");
        }
        return LionLifeFocus(use);
    }

    void KeepHud()
    {
        var p=Here-Lionwind.Origin;
        float x=width-267;
        if(p.z< -32 && Abs(p.x)<26 && p.z> -81)
            Text(x,117,257,30,Pair("Low call   ·   stone lions","低沉的风声   ·   石狮"),15,paper,true);
        if(Braked && p.x*p.x+p.z*p.z<195)
        {
            Plate(x,145,244,44,basalt,10);
            Text(x+13,150,130,34,bay.keep.Speed>.01f?Pair("Coasting","减速中"):Pair("Steel","钢剑"),16,paper,true);
            for(int i=0;i<3;i++)
            {
                bool hit=bay.keep.Speed<=.01f && bay.keep.phase>=i*.72f;
                Disc(x+147+32*i,167,hit?8:4,hit?gilt:sea);
            }
        }
        Plate(x,77,243,33,basalt,10);
        Text(x+14,77,218,33,Pair("O    Keep plan","O    堡内平面图"),15,gilt,true);
        if(!keepPlan)return;
        float w=366;x=width-w-22;float y=197;
        Plate(x,y,w,358,basalt,14);
        string title=p.y< -7?"B2":p.y< -2?"B1":p.y<4?"G":p.y<10?"1F":p.y<16?"2F":"▲";
        Text(x+17,y+10,334,32,Pair(title+"    /    Lionwind    ·    N ↑",title+"    /    狮风堡    ·    北 ↑"),19,gilt,true);
        void Plan(float a,float z,float dx,float dz,Color c)=>Fill(new Rect(x+183+a*2.5f,y+217-(z+dz)*2.35f,dx*2.5f,dz*2.35f),c);
        Plan(-30,24,60,24,sea);Plan(-9,49,18,18,sea);
        foreach(int s in LionwindSigns){
            Plan(s*31-7,-24,14,48,sea);
            Plan(s*26-4,40,8,8,gilt);
        }
        Plan(8,-11,5,24,gilt);Plan(-7,-6,14,14,patina);Plan(-1,-35,2,35,paper);
        Disc(x+183,y+217,4,gilt);
        var at=new Vector2(x+183+Clamp(p.x,-63,63)*2.5f,y+217-Clamp(p.z,-35,70)*2.35f);
        Disc(at.x,at.y,6,paper);Line(at,at+new Vector2(Aim.x,-Aim.z)*14,3,paper);
        string rooms=p.y< -7?Pair("Cistern  ·  Listening gallery  ·  Vault","蓄水池  ·  听音廊  ·  金库"):p.y< -2?Pair("Bakery  ·  Cellar  ·  Kitchens","面包房  ·  酒窖  ·  厨房"):p.y<4?Pair("Chapel  ·  Sword  ·  Mess","礼拜堂  ·  庭剑  ·  餐厅"):p.y<10?Pair("Ballroom  ·  Audience  ·  Council","舞厅  ·  谒见厅  ·  议事室"):p.y<16?Pair("Library  ·  Study  ·  Archive","图书馆  ·  书房  ·  档案室"):Pair("Rafters  ·  Clock  ·  Signal terrace","屋架  ·  钟室  ·  信号台");
        Text(x+14,y+302,336,24,rooms,15,paper,true,TextAnchor.MiddleCenter);
        Text(x+14,y+327,336,20,Pair("Gold stairs   ·   East stair to the gallery","金色为楼梯   ·   剑东侧下至听音廊"),14,gilt,true,TextAnchor.MiddleCenter);
    }
    static readonly int[] LionwindSigns={-1,1};
}
