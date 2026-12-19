using static Words;

public sealed partial class Fernwake
{
    bool evidence;
    int hintLevel;
    (string fact,string theory,string question,string nudge,string solution) Dossier(int id)
    {
        if(LeafCount==10)return (
            Revealed?Pair("The beam came from the open stone pages.","光束来自展开的石页。"):progress.clockProof?Pair("Time runs slower inside the tower. A year is missing from the record.","钟楼内时间流得更慢。记录里少了一整年。"):Pair("The last stone has no writing.","最后一块石头上没有字。"),
            Revealed?Pair("The binding may also be a shipyard.","书脊也许是一座船坞。"):Pair("Oren’s lost fraction of a second may be a door.","奥伦丢失的十二分之一秒也许是一扇门。"),
            Pair("Who left that thirteenth mark?","谁留下了第十三道刻度？"),
            Pair("Look at the bright tooth on the brass wheel.","留意黄铜轮上发亮的齿。"),
            HomeTarget==BayIsland.AureliaClock && progress.watchSet?Pair("The right watch in the tower has fallen behind.","塔里那只表在右边，走慢了。"):HomeTarget==BayIsland.AureliaClock && progress.clockRepair==1?Pair("Reseat the tooth. Return to Oren for the paired watch.","把轮齿装正，再找奥伦借配对的表。"):HomeClue);
        if(id==2 && progress.rootRequest)return (
            progress.blooms==0?Pair("Three vents have closed.","三个风口关闭了。"):FlowerLog((progress.blooms&4)!=0?2:(progress.blooms&2)!=0?1:0),
            Pair("The vents may share a single breath.","几个风口也许共用一条气道。"),
            Pair("How does fresh air reach the houses?","新鲜空气从哪里进屋？"),
            Pair("Warm soup steam comes from inside the house.","热汤冒出的蒸汽来自屋里。"),
            Pair("G at all three vents. Tell Tavi to clear the southern intake.","在三个风口按 G，告诉塔维清理南面的进风口。"));
        if(id==5)return (
            progress.windLeads!=0?Pair("The witnesses point to Jian’s bridge.","目击者的线索指向简师父的钟桥。"):Pair("The leaf and the water rise together.","水和叶子一同升起。"),
            Pair("The carving might decide what counts as down.","石刻也许决定了哪个方向是下。"),
            Pair("Why is the flag still?","为什么旗子没有动？"),
            Pair("Follow the arrow, then compare the drops with the flag.","顺着箭头看，对比水滴和旗子的动静。"),
            Pair("After five pages, see Jian. Turn the stone until the arrow points up. Choose the direction of falling.","集齐前五页后找简师父。转动石刻至箭头朝上，选择下落的方向。"));
        if(id==8 && progress.expedition)return (
            (progress.iceEvidence&1)!=0?Pair("8 December. The companion returned alone in split-heeled boots.","12月8日，同伴穿裂跟靴独自返回。"):Pair("The Board reported a spring accident.","理事会称事故发生在春季。"),
            Pair("The spring report could be false.","春季的报告可能是伪造的。"),
            Pair("Who bolted the door?","是谁闩上了门？"),
            Pair("Vey knows her brother’s signal.","薇雅认得哥哥的暗号。"),
            Pair("Inspect both sites. Three knocks mean lock up. They sealed it from within.","检查两处痕迹。敲三下表示锁门。他们从里面封住了门。"));
        if(id==7)return (
            Pair("The fragment powers the hospital.","石片为医院供电。"),
            Pair("Could water turn the old dynamos?","能用水流带动老发电机吗？"),
            Pair("Can the ward stay lit?","病房能一直亮着灯吗？"),
            Pair("The canals still carry water from the ice wall.","运河仍然引来冰墙的融水。"),
            Pair("Use G at the tablets above the Hanging Gardens. Return to Sen after dark.","在空中花园顶部的石板旁按 G，天黑后回去找沈博士。"));
        return (Lead(id),Pair("The same curve keeps appearing in different hands.","同一道弧线在不同人的笔下反复出现。"),
            Pair("Why does the clasp still carry Asha’s voice?","为什么书扣里还有阿莎的声音？"),
            id==4?Pair("The bells and stars tell the same story.","钟声和星星说的是同一件事。"):Pair("Follow the gold bearing in the stone book. Ask the local witness.","跟随石书的金色方位标记，向当地人打听。"),
            id==4?Pair("South to north, three stars, one, two.","从南向北依次为三星、一星、二星。"):id==1?Pair("G, then Reed, Tide, Star.","按 G，然后依次按芦苇、潮汐、星辰。"):Lead(id));
    }
}
