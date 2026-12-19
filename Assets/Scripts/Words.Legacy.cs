using System;
using System.Collections.Generic;

public static partial class Words
{
    // The original English text remains the key, including the spacing used by the HUD.
    static void Old(Dictionary<string,string> d)
    {

        // Cars and streets
        d["Ridgeback   /   Alpine bronze"]="山脊四驱   /   高山古铜";
        d["McLaren   /   Star silver"]="迈凯伦   /   星辉银";
        d["Rolls-Royce   /   Midnight blue"]="劳斯莱斯   /   午夜蓝";
        d["PALMA"]="棕榈";
        d["AZURE"]="蔚蓝";
        d["COVE"]="海湾";
        d["SOLA"]="晴日";
        d["VENUS"]="金星";
        d["LUX"]="华光";
        d["MARLIN"]="旗鱼";
        d["VISTA"]="远景";
        d["OASIS"]="绿洲";
        d["AURA"]="流光";
        d["SAND"]="金沙";
        d["ARCO"]="拱廊";
        d["LIDO"]="海滨";
        d["TIDE"]="潮汐";
        d["LUMEN"]="明辉";
        d["P"]="停车";
        d["SURF"]="浪潮";
        d["LIFT"]="电梯";
        d["LOBBY"]="大堂";
        d["MARIS"]="海澜";
        d["SONAR"]="声呐";
        d["BASALT"]="玄武岩";
        d["PAGE"]="石页";
        d["CANNA"]="美人蕉";
        d["COFFEE"]="咖啡";
        d["BREW"]="手冲";
        d["CAKE"]="蛋糕";
        d["COAST"]="海岸";
        d["BEACON"]="灯塔";
        d["SUNSET"]="日落";
        d["PARK"]="公园";
        d["PORT"]="港湾";
        d["SOL"]="朝阳";
        d["NEON"]="霓虹";
        d["Left"]="左";
        d["Right"]="右";

        // Volleyball
        d["Beach volley    /    Serve from the south court"]="沙滩排球    /    到南场发球";
        d["Five returns    /    3 coins"]="成功回球五次    /    获得 3 枚金币";
        d["E    Return now"]="E    立即回球";
        d["Reach the mint ring"]="跑向薄荷绿的圆环";
        d["Watch for the return"]="留意对方回球";

        // Court, bay and coastal neighborhoods
        d["En • tea keeper"]="茶屋主人 · 恩";
        d["Court archivist"]="天宫典籍官";
        d["The regent"]="摄政王";
        d["Bay overlook"]="海湾观景台";
        d["Harbour market"]="港口集市";
        d["Hearth Meadow"]="炉边草甸";
        d["Fern Falls"]="蕨谷瀑布";
        d["Cedar Springs"]="杉林温泉";
        d["Blossom River"]="花溪";
        d["Sunstone Cape"]="日石岬";
        d["Starfish Isle"]="海星岛";
        d["Clocktower Gardens"]="钟楼花园";
        d["Wildwood cottage"]="幽林小屋";
        d["Wildwood Frontier"]="幽林边境";
        d["Otter Pier"]="水獭码头";
        d["Fernwake Bay"]="蕨湾";
        d["Meridian"]="子午港";
        d["Atelier garden walk"]="艺苑花径";
        d["Beacon Plaza"]="灯塔广场";
        d["Prism Row"]="棱镜街";
        d["Atelier Mile"]="艺廊大道";
        d["Terrace Gardens"]="台地花园";
        d["ATELIER"]="艺廊";
        d["PRISM"]="棱镜";
        d["NOVA"]="新星";
        d["CAFE"]="咖啡馆";

        // The guardian, shop signs and regions
        d["The little star turns west, then waits for you."]="小星星朝西转去，停下来等你。";
        d["E    Follow the five-tailed star"]="E    跟随五尾星";
        d["A kettle sings behind the paper screens."]="纸拉门后传来水壶的轻鸣。";
        d["E    Listen with the little star"]="E    和小星星一起听";
        d["Sunloaf Bakery"]="麦阳面包房";
        d["Wildflower"]="野花坊";
        d["Tidepool Books"]="潮池书店";
        d["Juniper Tea"]="杜松茶馆";
        d["Oak & Brass"]="橡木与黄铜";
        d["Seaglass House"]="海琉璃小筑";
        d["Woodland Cottage"]="林间小屋";
        d["Bay Museum"]="海湾博物馆";
        d["Cedar Springs Inn"]="杉林温泉旅店";
        d["Counterflow Falls"]="逆流瀑布";
        d["Midnight Trench"]="午夜海沟";
        d["Pearl Sanctuary"]="珍珠圣殿";
        d["Winterglass"]="霜镜王国";
        d["The Singing Vault"]="鸣音石窟";
        d["Lionwind Keep"]="狮风堡";
        d["Bronze Strait"]="青铜海峡";
        d["Hanging Gardens"]="空中花园";
        d["River of Meltwater"]="融冰河";
        d["The Jade Oasis"]="翡翠绿洲";
        d["Sun Kings’ Road"]="太阳王大道";
        d["Copper Plains"]="赤铜草原";
        d["Neon Mile"]="霓虹大道";
        d["Port Meridian"]="子午港";
        d["Kestrel Pass"]="红隼山口";
        d["Court of Lanterns"]="天灯宫";
        d["Incense Steps"]="香云天阶";
        d["Ember Caldera"]="余烬火山口";
        d["Petalfall"]="落樱乡";
        d["Sporelight"]="萤蕈林";
        d["Seven Wells"]="七井城";
        d["Glassback Pass"]="琉脊山口";
        d["Meridian Coast"]="子午海岸";
        d["The last sunrise"]="最后的日出";
        d["Crucible"]="熔炉";
        d["Star core"]="星核";
        d["The Winter Divide"]="凛冬之壁";

        // Flight and discoveries
        d["Rise near the surface to take flight"]="浮到水面附近再起飞";
        d["Master Jian teaches flight at the Court of Lanterns"]="去天灯宫找简师父学飞行";
        d["Landing    /    Space to rise again"]="正在降落    /    按空格键重新升起";
        d["Space   Rise    /    Q   Descend    /    Shift   Soar    /    T   Land"]="空格键   上升    /    Q   下降    /    Shift   疾飞    /    T   降落";
        d["Open the sun seal"]="开启太阳封印";
        d["Under the ships, five cuts cross the unworked bedrock."]="船底下，未经雕凿的基岩上横着五道刻痕。";
        d["Read the garden tablets"]="读花园石碑";
        d["An inscription traces every canal to a frozen gate."]="沿着碑文所绘的水道追溯，所有运河都通向同一扇冰封的闸门。";
        d["Turn the orrery"]="转动行星仪";
        d["A pearl turns. A ray falls from an empty patch of sky."]="珍珠一转，一束光便从空无一物的天际落下。";
        d["Lift the pearl"]="托起珍珠";
        d["A submerged bell answers from beyond the trench."]="海沟的另一边，水下传来一声钟响。";
        d["Touch the ice throne"]="触摸冰晶王座";
        d["The throne is warm. A tiny sun burns under its seat."]="王座竟是暖的。座下燃着一轮小小的太阳。";
        d["Read the jade altar"]="读玉坛上的铭文";
        d["The first archivist drew the light. The margin above it is blank."]="第一任典籍官画下了那束光。光的上方，一片空白。";
        d["Ring the cloud bell"]="敲响云钟";
        d["Across the pass, lanterns flicker in reply."]="山口的另一头，灯笼明灭，仿佛在回应。";
        d["Grasp the sword"]="握住剑柄";
        d["The blade sings when the windmills turn."]="风车转动时，剑身也随之低吟。";
        d["Examine the totem"]="查看图腾";
        d["Herd trails mark a river that vanished long ago."]="兽群的足迹勾勒出一条早已消失的河流。";
        d["Search the fountain"]="搜寻喷泉";
        d["A merchant hid a purse inside a brass fish."]="商人把钱袋藏进了黄铜鱼的肚子。";
        d["Sound the temple bell"]="敲响寺钟";
        d["The last note hangs in the bamboo."]="最后一缕余音在竹林里久久不散。";
        d["Listen to the crystal"]="聆听水晶";
        d["You hear a tide rolling beneath the forest."]="你听见林地之下有潮水翻涌。";
        d["Inspect the star core"]="查看星核";
        d["The stone holds the last light of an extinct star."]="石中留着一颗已熄灭的恒星最后的光。";
        d["Strike the tuning stone"]="敲击定音石";
        d["The cascade falls silent for a heartbeat. The vault hums."]="瀑布忽然静了一瞬。石窟里响起一阵低鸣。";

        // Stone book and navigation
        d["Ahead"]="正前方";
        d["A debt of eighteen seconds"]="借来的十八秒";
        d["The return wheel turns backwards. Asha put my hand to the axle once. I remember the cold. She was smiling.\n\nIru has finished her inscription. Press G while swimming at the surface to borrow a raft of ice. In eighteen seconds the river takes its heat back."]="回流轮倒着转。阿莎有一次把我的手按在轮轴上。我还记得那股寒意。那时她正笑着。\n\n伊露刻完了铭文。游到水面时按 G，向河流借一张冰筏。十八秒后，河水就要取回它的热量。";
        d["Iru writes in salt. Warm the margin with your hand and another map appears.\n\nWhere the glacier meets the western end of the ice wall, the tide pilots built a wheel. Its paddles turn even when the river freezes. What turns them?"]="伊露以盐为墨。用掌心暖一暖页边，另一幅地图便浮现出来。\n\n在冰川与冰墙西端交汇的地方，领潮人造了一架水轮。河面封冻，轮叶却仍转个不停。推动它的是什么？";
        d["IRU'S MAP"]="伊露的地图";
        d["PEARL SANCTUARY"]="珍珠圣殿";
        d["Back to the leaf"]="返回石页";
        d["Read the salt map"]="读盐绘地图";
        d["FRACTURED STONE"]="石页残片";
        d["Borrowed ice   /   G"]="借冰术   /   G";
        d["Iru’s second lesson"]="伊露的第二课";
        d["Asha's field notes"]="阿莎的考察笔记";
        d["The listening vessel"]="聆听之舟";
        d["All ten leaves are home. The last drawing is a vessel. The sky remains yours to explore."]="十张石页已全部归位。最后一幅图画的是一艘船。天空仍在等你去探索。";
        d["You can stand, jump or launch into flight from the ice. Cast again in open water when it melts."]="你可以站在冰上、跳跃或起飞。等冰融化后，游到开阔的水面再施法。";
        d["Follow the river north past the last road bridge between the Hanging Gardens and the desert. Swim up to the great wheel and press G."]="沿河向北，过了空中花园与沙漠之间最后一座公路桥，游到大水轮边按 G。";
        d["Follow the river"]="沿河追踪";
        d["Follow bearing"]="追踪方位";
        d["Visit nearby stop"]="前往附近站点";
        d["Watch the reply"]="回看回信";
        d["Listen to the Choir"]="聆听和声众";
        d["The other shore"]="彼岸";
        d["‹   Previous"]="‹   上一页";
        d["Next   ›"]="下一页   ›";
        d["J   Close"]="J   合上";
        d["Esc"]="Esc";
        d["1 strike   /   One star"]="一声钟响   /   一颗星";
        d["Count the stars or play the bell"]="数星星或听钟声";
        d["G   Replay bell"]="G   再听一遍";
        d["G   Play bell"]="G   听钟声";
        d["J   The Second Sky"]="J   第二重天";
        d["L   Field journal"]="L   考察手记";
        d["Within reach"]="就在身旁";

        // Reply and ice
        d["For two million years, the last ship of the sounders waited for an answer."]="两百万年来，探声者最后一艘船一直在等一封回信。";
        d["It came from a child on a hill above the sea."]="回信来自海边山丘上的一个孩子。";
        d["On the far side of the dark, a light blinked twice."]="黑暗的另一端，有一束光闪了两下。";
        d["I kept the line open. I had forgotten the sound of her laugh."]="我没有挂断。我竟已忘了她的笑声。";
        d["We counted to three together, the way we used to."]="我们像从前那样，一起数到三。";
        d["On the fourth beat, the mountain sang."]="第四拍，群山唱了起来。";
        d["THE REPLY"]="回信";
        d["STAY ON THE LINE"]="别挂断";
        d["Esc    Skip"]="Esc    跳过";
        d["Borrowed ice    /    18 seconds until thaw"]="借冰术    /    距融化还有 18 秒";
        d["The wheel speaks the language of the tide pilots"]="水轮说的是领潮人的语言";
        d["Move clear of the melting ice to cast again"]="离融化的冰远一点再施法";
        d["The ice needs open water"]="请在开阔的水面施展借冰术";

        // HUD, map and inventory
        d["Fernwake Crossing"]="蕨湾航线";
        d["Exit"]="离开";
        d["M  Map"]="M  地图";
        d["I  Bag"]="I  背包";
        d["Menu"]="菜单";
        d["Energized"]="精力充沛";
        d["WASD   Move     /     Two fingers   Look     /     E   Interact     /     M   World atlas"]="WASD   移动     /     双指滑动   转动视角     /     E   互动     /     M   世界地图";
        d["K I T E P O R T      /      M E R I D I A N"]="风 筝 港      /      子 午 港";
        d["World atlas"]="世界地图";
        d["Backpack"]="背包";
        d["Pip’s ferry"]="皮普的渡船";
        d["Mode   /   Pin"]="模式   /   标记";
        d["Mode   /   Travel"]="模式   /   前往";
        d["Clear pin"]="清除标记";
        d["Choose a local stop to travel."]="选择要前往的本地站点。";
        d["Choose a destination to follow its bearing. Orange shows your position."]="选择目的地，沿指示方向前进。橙点是你的位置。";
        d["Choose a destination to visit, or switch to Pin to navigate there yourself."]="选择目的地直接前往，也可以切换到标记模式，自己找路。";
        d["Look out for the calf on our way to the market."]="去集市的路上，留意水里的那只小长颈龙。";
        d["I can take you back to Otter Pier."]="我可以送你回水獭码头。";
        d["E    Board ferry"]="E    上船";
        d["Stay here"]="留在这里";
        d["Eat"]="吃掉";
        d["Read"]="阅读";
        d["Drink"]="喝掉";
        d["Place at home"]="摆在家里";
        d["A giant of the floodplains"]="洪泛平原上的巨兽";
        d["Its long tail balanced the weight of its neck."]="它靠修长的尾巴平衡沉重的脖颈。";
        d["From the ferry, watch how the calf turns with its parent."]="坐渡船时，留意小长颈龙是怎么跟着妈妈转弯的。";
        d["Step back"]="退后";
        d["A hot soak and a night under the cedars."]="泡一池热汤，在杉林下睡上一夜。";
        d["Sleep until 08:30, or put something in the room."]="睡到 08:30，或给屋里添点摆设。";
        d["Stay overnight    ·    5 coins"]="住一晚    ·    5 枚金币";
        d["Sleep until morning"]="睡到明早";
        d["You need 5 coins."]="需要 5 枚金币。";
        d["Open bag"]="打开背包";

        // Controls and preferences
        d["WASD   Move     Shift   Run     Space   Jump     E   Interact"]="WASD   移动     Shift   奔跑     空格键   跳跃     E   互动";
        d["Swipe or drag to look. Pinch to zoom. R to recenter."]="滑动或拖动调整视角，双指开合缩放，按 R 回正。";
        d["L   Journal    J   Book    G   Echo    T   Fly    1–3   Cars    K   View    V   Sail"]="L  手记    J  石书    G  回响    T  飞行    1–3  召车    K  视角    V  扬帆";
        d["Swipe right → look left"]="向右滑 → 向左看";
        d["Swipe right → look right"]="向右滑 → 向右看";
        d["Swipe up → look down"]="向上滑 → 向下看";
        d["Swipe up → look up"]="向上滑 → 向上看";
        d["Sound off"]="声音已关";
        d["Sound on"]="声音已开";
        d["Music"]="音乐";
        d["Leave building"]="离开建筑";
        d["Back to overlook"]="返回观景台";
        d["U    Recover car"]="U    车辆脱困";
        d["Wait until morning"]="等到早晨";
        d["Resume"]="继续游戏";
        d["Save and quit"]="保存并退出";

        // Life around the bay
        d["Milk bread"]="牛奶面包";
        d["Wild bouquet"]="野花花束";
        d["Field guide"]="野外图鉴";
        d["Jasmine tea"]="茉莉花茶";
        d["Oak bench"]="橡木长椅";
        d["Bruno"]="布鲁诺";
        d["Poppy"]="波比";
        d["Rin"]="凛";
        d["Clover"]="可萝";
        d["Bamboo"]="小竹";
        d["Warm rolls from the morning oven."]="早晨刚出炉的面包卷，还带着热气。";
        d["Bring some colour to either house."]="放在任意一间小屋里，添一抹亮色。";
        d["Read about the bay and its wildlife."]="了解海湾风物与野生动物。";
        d["A floral blend with a hint of citrus."]="花香中透着一丝柑橘的清甜。";
        d["A hand-carved bench for your home."]="一张适合摆在家里的手雕长椅。";
        d["Mandarin grove"]="橘树林";
        d["A new morning    /    08:30"]="新的一天    /    08:30";
        d["Always open"]="全天营业";
        d["E    Stand up"]="E    起身";
        d["E    Sit on the sofa"]="E    坐在沙发上";
        d["E    Step outside"]="E    出门";
        d["E    Rest or furnish the house"]="E    休息或布置房间";
        d["E    Examine the skeleton"]="E    查看骨架";
        d["E    Visit the baths"]="E    去泡温泉";
        d["bed"]="床边";
        d["exhibit"]="展品前";
        d["bath"]="浴池边";
        d["counter"]="柜台前";
        d["F   Keep climbing    /    Shift   Faster"]="F   继续攀爬    /    Shift   加速";
        d["W / S   Drive or reverse    /    E   Exit    /    U   Recover car    /    K   View"]="W / S   前进或倒车    /    E   下车    /    U   车辆脱困    /    K   切换视角";
        d["WASD   Fly    /    Space   Rise    /    Q   Descend    /    Shift   Soar    /    T   Land"]="WASD   飞行    /    空格键   上升    /    Q   下降    /    Shift   疾飞    /    T   降落";
        d["Enjoying a mandarin"]="正在吃橘子";
        d["E    Feed a hornback"]="E    喂角背龙";
        d["E    Greet a hornback"]="E    和角背龙打招呼";
        d["E    Pick mandarins"]="E    摘橘子";
        d["Talk to Pip"]="和皮普说话";
        d["Ferry to Otter Pier"]="乘船去水獭码头";
        d["G   Raise ice    /    Q   Dive    /    Shift   Faster    /    V   Sail"]="G   借冰    /    Q   下潜    /    Shift   加速    /    V   扬帆";
        d["Q   Dive    /    Space   Rise    /    Shift   Faster    /    V   Sail"]="Q   下潜    /    空格键   上浮    /    Shift   加速    /    V   扬帆";
        d["1   Saloon    /    2   Hypercar    /    3   Off-road    /    M   Atlas"]="1   轿车    /    2   超跑    /    3   越野车    /    M   地图";
        d["B    Build here"]="B    在此建造";
        d["It sniffs your bag for mandarins."]="它嗅着你的背包，想找橘子吃。";
        d["The hornback takes a mandarin."]="角背龙叼走了一个橘子。";
        d["3 mandarins    /    Sell at the market"]="3 个橘子    /    可以拿去集市卖";
        d["Closed for the day. Come back tomorrow."]="今天打烊了，明天再来吧。";
        d["You can sell mandarins here for coins."]="可以在这里卖橘子换金币。";
        d["Pick the orange fruit on the small trees."]="去小树上摘橙黄色的果子吧。";
        d["Longnecks wade on the sandbank under the arch."]="石拱下的沙洲上，有长颈龙在涉水。";
        d["Take this to Seaglass House or the cottage."]="带到海琉璃小筑或林间小屋摆放吧。";
        d["The house already has one."]="屋里已经有一个了。";
        d["Refreshed! Run faster for two minutes."]="神清气爽！奔跑速度提升两分钟。";

        // The Second Sky
        d["The falling lake"]="坠落的湖";
        d["The breathing wood"]="会呼吸的森林";
        d["A borrowed sky"]="借来的天空";
        d["The price of light"]="光的代价";
        d["The reply"]="回信";
        d["The clasp"]="书扣";
        d["The first rain"]="第一场雨";
        d["A house with roots"]="生了根的屋子";
        d["The drowned road"]="沉没的街道";
        d["A bell without a tongue"]="无舌钟";
        d["The law of weight"]="重量之律";
        d["Eighteen coins"]="十八枚金币";
        d["The night shift"]="夜班";
        d["Names in the ice"]="冰中之名";
        d["A sky for two"]="两个人的天空";
        d["The lake had no shore. It curved around a moon small enough to cross on foot. Beneath the amber, ten stones lay bound with a strip of dark metal. When the moon came home, the binding opened like a hand.\n\nIn the margin, in your mother's cramped writing, one word. RUN."]="那座湖没有岸。它环绕着一颗小小的卫星，步行就能走到另一头。琥珀底下，十片石头用一道暗色金属束在一起。卫星归来时，那道书箍像手掌般张开。\n\n页边挤着母亲写的一个字。跑！";
        d["We were born in the wind. Each of us was a pattern of pressure. Our youngest children took a century to sing their names.\n\nWhen the second sun began to strip our sky away, we called out. Beyond the dark someone heard. The answer arrived as a needle of light."]="我们生于风中。每一个人，都是气压起伏的一种纹路。我们最年幼的孩子，要花一百年才能唱完自己的名字。\n\n第二颗太阳开始剥去我们的天空时，我们发出了呼救。有人在黑暗的另一端听见了。一缕针尖般的光送来了回音。";
        d["A root drinks twice. Once from rain, once from the old pressure caught in the stone. We grew our houses around the mouths of the vents. Some evenings the rafters sing.\n\nA child asked me to mend a leak. When I reached the roof I found a new flower, crying salt."]="根须饮两次水。一次饮雨，一次汲取石中封存的古老压力。我们的房子绕着风口生长。有些傍晚，房梁会唱歌。\n\n一个孩子请我补一处漏。我爬上屋顶，却见一朵新开的花，流着咸咸的泪。";
        d["Below the guardian's feet, we sweep the streets with our tails. My great-grandmother once walked them. Her windows are our nurseries.\n\nFollow the cold current west. The waterfall hides a hall of tuning stones. Stand by the great wheel and let it hear you."]="守护神脚下，我们用尾巴扫过街道。我的曾祖母曾用双脚走过这里。如今她的窗里养着我们的幼儿。\n\n随寒流向西。瀑布背后藏着一座满是定音石的殿堂。站到大水轮边，让它听见你。";
        d["A bell with no tongue is silent until a mountain moves. The founder hung three of them over the fault and wrote down every note.\n\nAn apprentice copied the first measure into the gates. The rest became the lullaby your mother used to hum as she put away her charts."]="山不动，无舌钟便不响。铸钟人在断层上方悬了三口这样的钟，记下每一个音。\n\n学徒把第一小节刻在门上。余下的谱子成了摇篮曲，你母亲收起星图时，总会轻轻哼唱。";
        d["When a mountain rises, the burden passes down through the seam. A thousand miles below the court, an ember sinks.\n\nMaster Jian pressed one maple leaf into the old imperial register. In the space between them he wrote, ‘Ask the ground to remember you.’"]="山峦隆起时，重量沿地缝向下传递。天宫之下千里，一粒余烬正在下沉。\n\n简师父把一片枫叶夹进旧时的御册。在叶与纸之间，他写道：“且让大地记住你。”";
        d["Kos erased the price. In the space it left he wrote the names of the children sleeping over the vents. His youngest was one of them.\n\nInside the folded receipt you find a rubbing of the Board's seal. Its seven lines match the scars in your clasp."]="科斯抹去价钱，在空白处写下睡在风口上方的孩子们的名字。最小的那个是他的女儿。\n\n折起的收据里夹着理事会印章的拓本。七道线纹，恰好吻合你书扣上的七道刻痕。";
        d["The coin slipped from his hand. A second coin rang out beneath the counter. The shop was wired to the Board's listening engine.\n\nKos put a finger to his lips and wrapped the stone in a drawing of the old generators."]="金币从他手中滑落。柜台底下，另一枚金币也响了一声。店里接着理事会的窃听器。\n\n科斯竖指示意你噤声，拿旧发电机的图纸把石页包了起来。";
        d["For seven minutes the city saw the stars. On the ward roofs the nurses took turns pumping air by hand. The Board called it a fault. Sen signed her own name and yours.\n\nUnder the dead dynamo, the stone kept singing."]="那七分钟，全城都看见了星星。病房楼顶，护士们轮流用手泵送气。理事会说是故障。沈博士签下了她和你的名字。\n\n停转的发电机下，石页仍在歌唱。";
        d["The canal gates opened. From the garden terraces to the coast, a hundred wheels began to turn. The hospital lights never flickered.\n\nSen sent the design to every harbour. The Board lost its monopoly before dawn."]="运河开闸，从花园台地到海岸，百座水轮相继转动。医院的灯连闪都没闪一下。\n\n沈博士把图纸送去了每个港口。天还没亮，理事会的垄断就结束了。";
        d["The beam made the air remember its own shape. Dust gathered along its seams until there were mountains. For a million years the ocean fell as rain.\n\nWe did not vanish. We were the shape the dust gathered around. We are your ground. We are still here."]="那束光让空气记起自己的形状。尘埃沿着缝隙积聚，直到山脉隆起。一百万年里，海洋以雨的模样落下。\n\n我们没有消失。尘埃依着我们的形状聚拢。我们就是你们脚下的土地。我们一直都在。";
        d["Send the reply. It was the book that lit the sky. The Sounders left us one last gift. Its plans are here, engraved across the ten backs of the leaves.\n\nA light crosses the dark. Another answers. Through the clasp, Asha laughs. ‘Did you see it too?’"]="寄出回信。点亮天空的是这本书。探声者给我们留了最后一件礼物。图纸就在这里，横贯十张石页的背面。\n\n一道光穿过黑暗。另一道光回应了它。书扣里传来阿莎的笑声。“你也看见了吗？”";
        d["Keep the line open. Asha counts to three. This time another voice counts with her. It takes a long time to finish the last note.\n\nThe same pages that once lit our sky join into the hull of a ship. There will be time to build it together."]="别挂断。阿莎数到三。这一次，有另一个声音陪她一起数。最后一个音，唱了好久才结束。\n\n曾经点亮天空的石页，如今合成了船身。我们还有时间，一起把它造好。";

        // Lessons
        d["Echo   /   G"]="回响   /   G";
        d["Translation   /   G near old stone"]="解读   /   在古石旁按 G";
        d["Bloom   /   G opens the canopy"]="绽放   /   按 G 展开树冠";
        d["Tide swimming   /   Hold Shift"]="逐潮游   /   按住 Shift";
        d["Gate music   /   Seek Master Jian"]="门上的乐谱   /   寻访简师父";
        d["Flight   /   T, Space, Q and Shift"]="御空   /   T、空格键、Q 和 Shift";
        d["A witness from Seven Wells"]="七井城的证人";
        d["The Board has your name"]="理事会记下了你的名字";
        d["Meridian has an independent grid"]="子午港建起了独立电网";
        d["The guardian's testimony"]="守护者的证词";
        d["A reply has left Neral"]="一封回信已离开尼拉尔";
        d["Asha's line remains open"]="与阿莎的通话仍在继续";

        // Conversations
        d["The houses are singing again. Ring the clasp with G to hear the flowers answer."]="屋子又唱起歌了。按 G 让书扣鸣响，听听花儿怎么回答。";
        d["The great ray has stopped circling. I think she was looking for a way home."]="那只大鳐鱼终于不再绕圈了。我猜，她一直在找回家的路。";
        d["Keep the horizon steady. The instruments above the eastern peak are waiting."]="稳住视线，平望天际。东峰之上，仪象正等着你。";
        d["My little one is safe. Tell Tavi I owe him the roof over our heads."]="我家小丫头平安无事。替我告诉塔维，有瓦遮头，全靠他了。";
        d["If anyone asks, you were buying saffron."]="要是有人问起，就说你来买藏红花。";
        d["We kept every patient breathing. Next time we build the reserve first."]="病人一个也没断气。下次得先把备用电源建好。";
        d["The gardens are sending us power. I put your mother's name on the switch."]="花园开始供电了。我把你母亲的名字写在了开关上。";
        d["My oath was to the people of this planet. Now I know how many there are."]="我曾立誓守护这颗星球的子民。直到今天，我才知道他们究竟有多少。";
        d["You sent it. Look beyond the gold rings, just above the horizon."]="你寄出去了。往金环外面看，就在地平线上方。";
        d["I'm still here. I can wait while you see the rest of our home."]="妈妈还在。你去好好看看咱们的家吧，我等你。";
        d["The inscription now lives in the stone binding. You can read it again."]="铭文已收进石书，随时可以重读。";
        d["Four years ago your mother Asha vanished on a survey flight. Now a stone has fallen out of the sky. The brass clasp she left you fits its broken edge.\n\n“Little star? If you hear this, keep the Board away from the book.”"]="四年前，你的母亲阿莎在一次勘测飞行中失踪。如今，一块石头从天而降。她留给你的黄铜书扣，正好嵌进了断口。\n\n“小星星？听得见吗？千万别让理事会拿到这本书。”";
        d["A channel runs from each seal to the stone. Three sounds still linger in the air. Press the seals in the order the clasp revealed."]="三枚印记各有一道凹槽通向石页。三个声音还在空中回荡。按书扣揭示的顺序按下印记。";
        d["The carvings are worn smooth. Your brass clasp vibrates against your palm. Try an echo beside the lock."]="雕纹已被磨平。掌心的黄铜书扣微微震动。试着在锁旁施展回响。";
        d["There! My daughter just lit the lamp in the tallest cap. Take this leaf. Asha told us someone would come with the other half of the clasp."]="看！最高那顶菌盖上的灯亮了，是我女儿！拿着这张石页。阿莎说过，会有人带着另一半书扣来找我们。";
        d["Our houses breathe through flowers along this path. Since the rain, three have closed. Wake them with an echo. Please. The little ones are still inside."]="我们的屋子全靠路边的花呼吸。那场雨后，有三朵合上了。能用回响唤醒它们吗？拜托你，孩子们还在屋里。";
        d["You listened to the current, even when it turned away from the shrine. I'll teach you to swim with it. Take the page our young found inside a lens."]="即使水流离开圣殿，你也听从了它。来，我教你逐潮而游。这是孩子们在一枚透镜里找到的石页，收下吧。";
        d["The Board dredged our nurseries for this stone. Before I trust you, follow the three currents in order. Swim through each ring, then return to me."]="理事会为找这块石头，挖遍了我们的育幼场。要我信你，就顺次跟着三股洋流，游过每一道光环，再来见我。";
        d["Walk north from the southern gate. How many stars were on the first arch? Press G for the bell clue, then choose 1, 2 or 3."]="从南门向北走。第一道门上有几颗星？按 G 听钟声找线索，再选 1、2 或 3。";
        d["The first gate answers. How many stars were on the middle gate? Choose the matching number below."]="第一道门回应了。中间那道门上有几颗星？选出相应的数字。";
        d["The second gate answers. Choose the number of stars on the last gate, nearest the shrine."]="第二道门也回应了。最后一道门离神社最近。选出那道门上的星星数。";
        d["Sayo has the fifth leaf in Petalfall. Count the stars on the three gates from south to north, then speak to her. Bring the leaf back for your first flight."]="第五张石页在落樱乡的小夜手里。由南向北，数清三道门上的星，再去见她。带回石页，为师便传你御空之术。";
        d["The court forbids a child to fly. Fortunately I have retired. Rise beside the bridge to our northern bell and pass through three golden circles. I'll take the blame."]="天宫有令，孩童不得御空。巧了，老夫早已辞官。沿桥往北，向云钟腾身而起，穿过三道金环。若有人追究，自有我担着。";
        d["Eighteen coins for this stone. Or tell me the truth about Sporelight. The Board says its vents are dead. My daughter lives under one of those roofs."]="一口价，十八枚金币。或者，拿萤蕈林的实情来换。理事会说那儿的风口都断了气。我女儿就住在那片屋檐下。";
        d["The Board owns this floor until sunset. Come back on my shift, after the neon comes on."]="日落前，这一层归理事会管。等霓虹灯亮起，我值夜班的时候再来。";
        d["The garden dynamo is online. You found my grandmother's design! I can take the page out without cutting the ward lights."]="花园发电机并网了。你找到了我外婆的设计！现在能取出石页了，病房的灯不会灭。";
        d["The page powers the hospital. I could pull it now. The nurses have hand pumps. Or wake the old dynamo with G at the top of the Hanging Gardens."]="医院靠这张石页供电。现在抽走它，护士就得用手泵。还有个办法，去空中花园顶层，按 G 唤醒旧发电机。";
        d["You sound like Asha. Before I open the ice, bring proof from the dealer at Seven Wells and the engineer in Meridian."]="你的语气真像阿莎。我可以打开冰层，但你得先带回七井城商人和子午港工程师的证据。";
        d["So you heard her in the Singing Vault. She is beneath us, charting the living sky inside the stone. I tried to stop her."]="原来你在鸣音石窟听见了她。她就在我们脚下，测绘岩石中活着的天空。我曾试图阻止她。";
        d["I swore to keep that book in pieces. It holds a plan to peel the ground away. Prove that Asha sent you and I will let you see it."]="我发过誓，绝不让石书复原。里面藏着一张剥离大地的图纸。若你能证明是阿莎派你来的，我就让你看。";
        d["Nine stones must agree before the lens can focus. Look for the broken edges in your book."]="九张石页须先共鸣，透镜才能聚焦。看看石书里还有哪些残缺的边缘。";
        d["I heard you, little star. The book broke on purpose. Each shore had to agree to answer. The diagram Vey fears is a ship, and we have one pulse of power. Send our reply or keep talking to me. Either way, I am so proud of you."]="小星星，妈妈听见了。石书是有意碎开的。每一方都得同意，才能回信。薇雅害怕的图纸画的是一艘船。能量只够发一次脉冲。你想寄出回信，还是再陪妈妈说说话？选哪一个，妈妈都为你骄傲。";

        // Choices
        d["Read again"]="重读石页";
        d["Fit the clasp"]="嵌上书扣";
        d["Star"]="星辰";
        d["Reed"]="芦苇";
        d["Tide"]="潮汐";
        d["Listen outside"]="去外面听";
        d["Take the leaf"]="收下石页";
        d["Find the flowers"]="去找花";
        d["Learn the tide"]="学习逐潮游";
        d["Enter the current"]="游进洋流";
        d["One star"]="一颗星";
        d["Two stars"]="两颗星";
        d["Three stars"]="三颗星";
        d["Begin the lesson"]="开始修习";
        d["Track Sayo in Petalfall"]="追踪落樱乡的小夜";
        d["Track the missing leaf"]="追踪缺失的石页";
        d["Tell Tavi's story"]="讲述塔维的故事";
        d["Pay 18 coins"]="付 18 枚金币";
        d["Wait outside"]="去外面等";
        d["Switch the supply"]="切换电源";
        d["Find the dynamo"]="寻找发电机";
        d["Cut power now"]="立即断电";
        d["Seek witnesses"]="寻找证人";
        d["Play the echo"]="播放回响";
        d["Show the seal"]="出示印章";
        d["Show the clasp"]="出示书扣";
        d["Find the leaves"]="寻找石页";
        d["Send a reply"]="寄出回信";
        d["Stay on the line"]="继续通话";

        // Port Meridian
        d["Maris   /   Ascending to 22"]="海澜酒店   /   正在上行至 22 楼";
        d["Maris   /   Descending to lobby"]="海澜酒店   /   正在下行至大堂";
        d["Lobby"]="大堂";
        d["22   Sky lounge"]="22 楼   云端酒廊";
        d["E    Call the lift"]="E    呼叫电梯";
        d["E    Return to lobby"]="E    返回大堂";
        d["E    Rise to the sky lounge"]="E    前往云端酒廊";
        d["Maris Hotel    /    Reception on the right    /    Lift straight ahead"]="海澜酒店    /    右侧是前台    /    正前方是电梯";
        d["A night at Maris costs six coins"]="海澜酒店每晚 6 枚金币";
        d["Morning at Maris    /    Run faster for 150 seconds"]="海澜的清晨    /    奔跑加速 150 秒";
        d["E    Stay until morning    /    6 coins"]="E    住到明早    /    6 枚金币";
        d["Still energized    /    Come back later"]="你还精力充沛    /    稍后再来吧";
        d["The cane latte costs two coins"]="甘蔗拿铁每杯 2 枚金币";
        d["Cane latte    /    Run faster for three minutes"]="甘蔗拿铁    /    奔跑加速三分钟";
        d["Canna    /    Already energized"]="美人蕉咖啡馆    /    你还精力充沛";
        d["E    Cane latte    /    2 coins"]="E    甘蔗拿铁    /    2 枚金币";
        d["Floor 22    /    Look for the instruments behind the lounge"]="22 楼    /    在酒廊后方寻找仪器";
        d["One note. The oldest basalt and the stone page ring together."]="同一个音。最古老的玄武岩与石页一同鸣响。";
        d["Basalt    /    Three pulses. Compare the page on the right."]="玄武岩    /    三次脉冲。和右侧的石页比较。";
        d["Stone page    /    Three pulses. Test the old basalt on the left."]="石页    /    三次脉冲。测一下左侧的古老玄武岩。";
        d["E    Sound the oldest basalt"]="E    让最古老的玄武岩发声";
        d["E    Sound the stone page"]="E    让石页发声";
        d["Turn around    /    Floor 22    /    Sea terrace and research lounge"]="请转身    /    22 楼    /    海景露台与研究厅";
        d["Turn around    /    Lobby    /    Neon Mile"]="请转身    /    大堂    /    霓虹大道";

        // Travel and cinematics
        d["Nightfall"]="夜幕降临";
        d["Morning"]="清晨";
        d["Open ocean    /    Turn back toward land"]="远海    /    请转向陆地方向";
        d["W    Glide to the light      /      Space    Rise      /      Q    Sink"]="W    滑向亮光      /      空格键    上升      /      Q    下降";
        d["K  I  T  E  P  O  R  T"]="风  筝  港";
        d["Neral, before there was ground"]="尼拉尔，尚无大地之时";
        d["In the oldest songs, the rain lasted a million years."]="最古老的歌谣里，那场雨下了一百万年。";
        d["Millions of years later, a lake fell out of the sky."]="数百万年后，一座湖从天而降。";
        d["Fernwake Bay     /     The morning of the fall"]="蕨湾     /     星陨之晨";
        d["Jian     /     That leaf. Can you keep it from touching the earth?"]="简师父     /     看那片叶子。你能让它不落地吗？";
        d["Close your eyes. Leave a little room under it."]="闭上眼。给它下头留一点空隙。";
        d["There. Now look beneath your feet."]="成了。现在，低头看看你的脚下。";
        d["Asha     /     All these years we watched the wrong shore."]="阿莎     /     原来这么多年，我们一直望错了方向。";
        d["Turn the last page towards the light."]="把最后一页翻向光。";
        d["It was the book. The light that made our world came from its pages."]="原来是这本书。创造我们世界的那束光，就来自它的书页。";

        // Home, save and recovery
        d["Bench"]="长椅";
        d["Lantern"]="灯笼";
        d["Flowers"]="花丛";
        d["Fence"]="篱笆";
        d["Boardwalk"]="木栈道";
        d["Could not read the save. Playing without saving."]="无法读取存档。本次游戏将不会保存。";
        d["Could not write the local save."]="无法写入本地存档。";
        d["Save folder is read-only."]="存档文件夹为只读。";
        d["Protected land   /   H to go to your meadow"]="保护区   /   按 H 前往自己的草甸";
        d["Plot full"]="地块已满";
        d["F   Place"]="F   放置";
        d["Occupied   /   Backspace to remove"]="此处已有物品   /   按退格键移除";
        d["Back on solid ground    /    E   Park and exit"]="车辆已回到平地    /    E   停车并下车";
        d["Brake to a stop before recovering the car"]="请先刹停，再使用车辆脱困";
        d["No clear landing nearby    /    M   Travel to a safe stop"]="附近没有安全的落脚点    /    M   选择安全站点前往";

        // Story and clues
        d["A voice in amber"]="琥珀里的声音";
        d["Sun Kings’ tomb"]="太阳王陵";
        d["The lock of three tides"]="三潮锁";
        d["Tavi   ·   Keeper of the vents"]="塔维   ·   守风人";
        d["Iru   ·   Tide pilot"]="伊露   ·   领潮人";
        d["Sayo   ·   Bell founder"]="小夜   ·   铸钟师";
        d["Master Jian   ·   Weigher of clouds"]="简师父   ·   称云使";
        d["Kos   ·   Dealer in lost things"]="科斯   ·   失物商人";
        d["Dr Sen   ·   Night engineer"]="沈博士   ·   夜班工程师";
        d["Vey   ·   Warden of the ice"]="薇雅   ·   守冰人";
        d["Sky observatory"]="云巅观星台";
        d["Asha   ·   The last survey"]="阿莎   ·   最后的勘测";
        d["Root flowers"]="根花";
        d["Look for the last signal above the court."]="到天灯宫上空寻找最后的信号。";
        d["This stone is back in the binding."]="这张石页已经归位。";
        d["The rain left a piece of amber at the Fernwake overlook. Hold it near your mother's clasp."]="雨后，蕨湾观景台上留下了一块琥珀。把它靠近母亲的书扣。";
        d["Something fell at the overlook. Approach the gold stone on the path and press E."]="有东西落在了观景台。走近路上的金色石头，按 E 查看。";
        d["Enter the largest pyramid from the south. By the three seals, press G to hear the order, then E."]="从南面进入最大的金字塔。在三枚印记旁按 G 听清顺序，再按 E。";
        d["Meet Tavi on the village path in Sporelight."]="去萤蕈林的村道上找塔维。";
        d["The three vents are open. Return to Tavi."]="三个风口都打开了。回去找塔维。";
        d["Stand near each of the three dim flowers on the path and press G. Follow the bearing."]="沿指引找到路上三朵黯淡的花，分别靠近后按 G。";
        d["Find the masked tide pilot above the sunken avenue."]="在沉没的大道上方寻找戴面具的领潮人。";
        d["Swim through the three turquoise rings in order. Q dives, Space rises. Follow the depth marker."]="依次游过三道青绿色光环。按 Q 下潜，空格键上浮，留意深度指示。";
        d["Return to Iru by the first arch."]="回到第一道拱门旁找伊露。";
        d["Read the stars on the three gates from south to north, then speak to Sayo at the shrine."]="从南往北数清三道门上的星星，再去神社找小夜。";
        d["Restore both leaves of the first two chapters and learn the bells of Petalfall first."]="先复原前两章的四张石页，再学会听辨落樱乡的钟声。";
        d["Meet Master Jian by the gate in the Court of Lanterns."]="去天灯宫门前拜见简师父。";
        d["Press T to lift off at the cloud bridge. Use Space and Q to fly through all three rings in order."]="在云桥旁按 T 起飞。用空格键和 Q 调节高度，依次穿过三道光环。";
        d["Seek Kos in the central aisle of the Seven Wells bazaar. A true story is worth more than money here."]="在七井城市集的中央走道找科斯。在这里，真事比金币值钱。";
        d["At the top of the Hanging Gardens, cast G beside the tablets to restart the canal dynamo."]="到空中花园顶层的石碑旁，按 G 重启运河发电机。";
        d["Visit Dr Sen by the Neon Mile dynamo at night. Press N to change the hour."]="入夜后，去霓虹大道的发电机旁找沈博士。按 N 切换昼夜。";
        d["Find Warden Vey at the ice throne. She will need proof of what happened in Meridian and Seven Wells."]="去冰晶王座找守冰人薇雅。她需要子午港和七井城两地的证据。";
        d["Restore the nine other leaves. Fly east from the cloud bell to the high observatory, 397 m above the sea."]="先复原其余九张石页。从云钟向东飞往海拔 397 米的云巅观星台。";
        d["G   Listen to the return wheel"]="G   聆听回流轮";
        d["G   Wake the root flower"]="G   唤醒根花";
        d["E   Inspect the fallen amber"]="E   查看坠落的琥珀";
        d["The stones sing in order    /    Reed     Tide     Star"]="石头依次鸣响    /    芦苇     潮汐     星辰";
        d["The canopy answers    /    Return to Tavi"]="树冠回应了    /    回去找塔维";
        d["A flower opens    /    Follow the next thread"]="花开了    /    跟随下一条线索";
        d["Water turns the old dynamo    /    Meridian has reserve power"]="水流带动了旧发电机    /    子午港有了备用电源";
        d["A second voice says your mother's name. Vey knows it."]="另一个声音念出了母亲的名字。薇雅认得这个声音。";
        d["Echo    /    The air is full of voices"]="回响    /    空气中满是人声";
        d["Press G to translate the cartouche"]="按 G 解读王名圈";
        d["That seal stays dark. Try the same position again. The clasp reads Reed, Tide, Star."]="这枚印记没有亮。在这一步再试一次。书扣显示的顺序是芦苇、潮汐、星辰。";
        d["Try that gate again. Choose the number of stars that matches the bell strikes."]="这道门再试一次。选出与钟响次数相同的星星数。";
        d["Reed is lit. Choose the second seal in the inscription."]="芦苇亮了。选出铭文里的第二枚印记。";
        d["Reed and Tide are lit. Choose the last seal."]="芦苇和潮汐亮了。选出最后一枚印记。";
        d["I can hear a lie, little one. Go and ask the keeper of Sporelight."]="孩子，假话我听得出来。去问问萤蕈林的守护人吧。";
        d["Eighteen coins, or bring me Tavi's account of the roots."]="要么拿十八枚金币来，要么去听塔维亲口说说那些树根。";
        d["Press N for the night shift"]="按 N 切换到夜班";
        d["The Board has forged that seal before. Show me the scratch on your clasp."]="理事会以前就伪造过那枚印章。让我看看你书扣上的刻痕。";
        d["Three currents joined    /    Return to Iru"]="三股洋流已汇合    /    回去找伊露";
        d["Lift mastered    /    Glide with W"]="学会腾空    /    按 W 向前滑翔";
        d["Glide mastered    /    Rise to the last ring"]="学会滑翔    /    升向最后一道光环";

        // Field journal
        d["Voyage"]="旅程";
        d["Bearings"]="方位";
        d["Natural history"]="自然志";
        d["Fieldwork"]="考察";
        d["Motor pool"]="车库";
        d["Memories"]="回忆";
        d["The jade altar"]="玉坛";
        d["The cloud bell"]="云钟";
        d["Singing Vault"]="鸣音石窟";
        d["The survey of Neral"]="尼拉尔考察录";
        d["S U R V E Y    O F    N E R A L"]="尼 拉 尔 考 察 录";
        d["Asha’s field journal"]="阿莎的考察手记";
        d["Beyond the observatory"]="观星台之外";
        d["The lines beneath the water"]="水下的纹路";
        d["Visitors at the edge of day"]="暮色中的访客";
        d["Letters in the rock"]="岩石里的字迹";
        d["Keys to the coast"]="海岸飞驰";
        d["Light caught in amber"]="封在琥珀里的光";
        d["The last survey"]="最后的勘测";
        d["Every leaf is home. What were the Sounders hoping to find on the far side of the second sky?"]="石页都已归位。探声者想在第二重天的彼岸找到什么？";
        d["Practice"]="修习";
        d["T to lift or land. Hold Shift to surge. Space and Q change altitude. Keep your gaze near the horizon for level flight."]="按 T 起飞或降落，按住 Shift 疾飞。空格键和 Q 调节高度。平望地平线，便能平稳飞行。";
        d["Press G near old inscriptions. Some stones answer only when you carry the right language."]="靠近古代铭文时按 G。有些石头，得学会它们的语言才会回应。";
        d["Where the first stone fell, a voice knows your name. Follow the amber light."]="在第一块石头坠落的地方，有个声音知道你的名字。循着琥珀色的光走。";
        d["J     Open the stone book"]="J     翻开石书";
        d["M     Unfold the map"]="M     展开地图";
        d["From ice to the coast"]="从冰川到海岸";
        d["Meltwater seeps under Winterglass. Follow the river beside the desert to the garden turbines and the bronze harbour."]="冰雪融水渗进霜镜王国地下。沿沙漠旁的河流走，能找到花园的涡轮机和青铜海港。";
        d["The north library"]="北藏书阁";
        d["En’s sister signed the rain register. Across the sky, a letter can take the form of a river."]="恩的姐姐在雨簿上签了名。在天上，一封家书也可以是一条河。";
        d["Look for En’s seal in the steam of the north library at the Court of Lanterns."]="去天灯宫北藏书阁，在蒸汽里找恩提过的壶印。";
        d["At night the lamps in Petalfall mark the way to a pot of tea. Follow the little keeper of the road."]="入夜后，落樱乡的灯火会把你引向一壶茶。跟紧那位小小的引路人。";
        d["M     Plot a course"]="M     规划路线";
        d["Collected rubbings"]="拓片收藏";
        d["No impression yet. Search the region for a place where the stone can speak."]="还没有拓片。在这一带找找能让石头开口的地方。";
        d["Close the archive"]="合上档案";
        d["Yoru   /   Petalfall"]="夜罗   /   落樱乡";
        d["Unknown tracks   /   Petalfall"]="陌生足迹   /   落樱乡";
        d["The five tails move like the points of a compass. Yoru knows an old path to the tea room."]="五条尾巴像罗盘指针一样转动。夜罗知道一条通往茶屋的古道。";
        d["Five tails, one shadow. Look near the path after eight in the evening. If you stop, the guide will wait for you."]="五条尾巴，一道影子。晚上八点过后，到小路附近找找。你停下，引路人也会停下来等你。";
        d["Hornbacks   /   Copper Plains"]="角背龙   /   赤铜草原";
        d["When one kneels to eat, look at the others. An orange on the ground does not stay there long."]="一只跪下进食时，看看其他几只的反应。地上的橘子可留不了多久。";
        d["Vents   /   Sporelight"]="风口   /   萤蕈林";
        d["The caps breathe in time with the children inside them. Tavi left a lamp on the highest roof."]="菌盖和屋里的孩子们一起呼吸。塔维在最高的屋顶上留了一盏灯。";
        d["A keeper tends three vent flowers. What happens to the village when they close?"]="守护人照料着三朵根花。它们合上时，村子会怎样？";
        d["A geologist’s rubbing"]="地质学家的拓片";
        d["Five small grooves, cut into untouched bedrock. Their spacing is strangely familiar."]="未经开凿的基岩上有五道浅槽。槽间的距离令人莫名熟悉。";
        d["Find the chamber under the Sun Kings’ road. Take a rubbing before the tide turns."]="找到太阳王大道下方的密室。在潮水转向前拓下石纹。";
        d["Sen’s laboratory"]="沈博士的实验室";
        d["I tested both samples myself on the 22nd floor of the Maris Hotel. Five crests. No delay between them. How can stone remember a note?"]="我在海澜酒店 22 楼亲自测了两份样品。五个波峰，没有时差。石头怎么会记得一个音？";
        d["A sliver of the page and a core from the oldest ocean floor resolved into the same lattice. Sen restarted the instrument twice."]="一小片石页与最古老的海床岩芯，测出的晶格完全一样。沈博士把仪器重启了两次。";
        d["The night engineer has ordered a second reading on a sample. No results yet."]="夜班工程师要求复测一份样品。结果还没出来。";
        d["On the reverse"]="背面";
        d["The pages opened. Light poured out. Even the ground beneath our feet carries that first impression. But who held the binding?"]="书页展开，光涌了出来。连我们脚下的大地都留着最初的印痕。可当时，是谁捧着这本书？";
        d["The Choir remembers the light. Nobody on Neral saw where it began."]="和声众记得那束光。尼拉尔却没有人见过它的源头。";
        d["A brass catch holds this sheet shut."]="一枚黄铜搭扣锁住了这一页。";
        d["1    /    Rolls-Royce"]="1    /    劳斯莱斯";
        d["An effortless coastal drive. Use K for the view over the bonnet. A and D steer, Space brakes and E parks when stationary."]="沿海岸从容巡游。按 K 切换到引擎盖视角。用 A 和 D 转向，空格键刹车，停稳后按 E 泊车。";
        d["2    /    Cosmic silver"]="2    /    星辉银";
        d["A low hybrid with active aero. Open up on the long salt road. Brake before a bend, then accelerate through the turn."]="低趴的混动超跑配有主动空气动力套件。去漫长的盐道上放开跑。入弯前减速，过弯时再加速。";
        d["3    /    Ridgeback"]="3    /    山脊四驱";
        d["Choose the high-clearance four-wheel drive for hills. Deep water returns the car to the garage. Swim to clear ground to call it back."]="上山就选这台高底盘四驱车。驶入深水，车会自动返回车库。游到开阔的陆地上，就能重新召车。";
        d["The survey reels"]="考察影像";
        d["Revisit a memory without moving your character. Press Space or Esc at any time to return."]="原地重温一段记忆。随时按空格键或 Esc 返回。";
        d["I      The falling lake     /     1 min 48 s"]="I      坠落的湖     /     1 分 48 秒";
        d["II     A maple leaf     /     18 s"]="II     一片枫叶     /     18 秒";
        d["II     Learn from Jian to unlock"]="II     向简师父学艺后解锁";
        d["III    The other shore     /     22 s"]="III    彼岸     /     22 秒";
        d["III    Restore all ten leaves to unlock"]="III    复原全部十张石页后解锁";
        d["‹    Back"]="‹    上一页";
        d["Next    ›"]="下一页    ›";
        d["L    Close"]="L    合上";

        // Driving, weather and travel
        d["Brake to a stop before switching cars"]="换车前请先刹停";
        d["Swim at the surface to raise the sail"]="游到水面才能扬帆";
        d["Find open, dry ground"]="找一片干燥开阔的地面";
        d["Move into a wider space"]="请挪到更宽敞的地方";
        d["Tangerine   /   W to catch the wind"]="橘子号   /   按 W 乘风前进";
        d["Hold Space to stop, then E to park"]="按住空格键刹停，再按 E 泊车";
        d["No safe exit    /    U   Recover car    /    M   Map"]="没有安全的下车点    /    U   车辆脱困    /    M   地图";
        d["Car recovered    /    Call it again on dry land"]="车辆已回收    /    上岸后可再次召车";
        d["Passing showers"]="阵雨";
        d["Clocktower landing"]="钟楼渡口";

        // The Ministry and the tea house share a correspondence.
        d["Share tea with En"]="与恩品茶";
        d["En   /   My sister still sends the rain."]="恩   /   姐姐还在给我捎雨呢。";
        d["En   /   Find my sister’s kettle seal in the north library."]="恩   /   去北藏书阁，找找我姐姐的壶印吧。";
        d["Unroll the rain register"]="展开雨簿";
        d["A seal in steam   /   For En, a river every spring."]="水汽中的印记   /   每年春天，寄一条河给恩。";
        d["One cup of rain sent below. One ounce of mountain lifted."]="降雨一盏，托山一两。";
        d["Ask the peach seller"]="询问卖桃人";
        d["Even the fruit is weighed before it can leave the sky."]="就连这桃子，下凡前也得过秤。";
        d["Listen to the regent"]="听摄政王说话";
        d["At dawn, we weigh the dreams the mountains had at night."]="每逢破晓，我们都会称一称群山昨夜的梦。";

        // Components of legacy messages. Never translate keys or state at the source.
        d["McLaren   /   Papaya orange"]="迈凯伦   /   木瓜橙";
        d["2    /    Papaya orange"]="2    /    木瓜橙";
        d["Return now"]="立即回球";
        d["J   Read the clue"]="J   查看线索";
        d["Echo"]="回响";
        d["Unexplored"]="尚未探索";
        d["Walk into the lift"]="走进电梯";
        d["Market closed"]="集市已打烊";
        d["TRANSLATED"]="已解读";
        d["THE SECOND SKY"]="第二重天";
        d["Your wild bouquet is in place."]="野花花束已摆好。";
        d["Your oak bench is in place."]="橡木长椅已摆好。";
        for(int n=0;n<=10;n++)
        {
            d[$"J   Stone book    {n}/10"]=$"J   石书    {n}/10";
            d[$"NERAL   /   {n:00}   OF   10   LEAVES"]=$"尼拉尔   /   石页   {n:00} / 10";
            d[$"THE SECOND SKY     /     LEAF   {n:00}"]=$"第二重天     /     第 {n:00} 页";
            for(int chapter=1;chapter<=5;chapter++)
                d[$"CHAPTER   {chapter}     /     {n} OF 10 LEAVES"]=$"第 {chapter} 章     /     石页 {n} / 10";
        }
        for(int n=0;n<=3;n++)
        {
            d[$"Current {n}"]=$"洋流 {n}";
            d[$"Wind ring {n}"]=$"风环 {n}";
            d[$"Current   {n} of 3"]=$"洋流   {n} / 3";
            d[$"GATE  {n}  OF  3"]=$"第 {n} 道门 / 共 3 道";
            if(n>1)d[$"{n} strikes   /   {n} stars"]=$"{n} 声钟响   /   {n} 颗星";
            d[$"Jian’s lesson  /  {n} of 3 rings. Rise with Space, then glide north along the bridge."]=$"简师父的课  /  已穿过 {n} 道风环，共 3 道。按空格键上升，再沿桥向北滑翔。";
        }
    }

    // Variable counters, bearings and assembled prompts retain their actual runtime values.
    // Every call back to Zh consumes a prefix or suffix, including nested prompts.
    static string Dynamic(string s)
    {
        const StringComparison cmp=StringComparison.Ordinal;
        bool Starts(string token)=>s.StartsWith(token,cmp);
        bool Ends(string token)=>s.EndsWith(token,cmp);
        int Find(string token)=>s.IndexOf(token,cmp);
        string After(string token)=>s.Substring(token.Length);
        string Before(string token)=>s.Substring(0,s.Length-token.Length);
        int i;
        if((i=Find("    /    Day "))>=0)
            return s.Substring(0,i)+"    /    第 "+s.Substring(i+"    /    Day ".Length)+" 天";
        if((i=Find(" km/h    /    WASD"))>0)
            return s.Substring(0,i)+" 公里/时    /    WASD   驾驶    /    空格键   刹车"+
                (Find("K   View")>=0?"    /    K   视角":"")+
                (Find("R   Face forward")>=0?"    /    R   视角回正":"")+"    /    E   离开";
        if(Starts("Look speed   "))return "视角灵敏度   "+After("Look speed   ");
        if(Starts("Crossing to "))return "正在驶向"+Zh(After("Crossing to "));
        if(Starts("R   Rotate") && Ends(" of 128"))
            return "R   旋转      /      退格键   移除      /      B   完成      /      "+
                Before(" of 128").Substring(s.LastIndexOf("      ",cmp)+6)+" / 128";
        const string missingLeaf="The edge of this page survives. Its pattern points to ";
        const string recover=".\n\nFind the missing stone to reveal the engraving.";
        if(Starts(missingLeaf) && Ends(recover))
            return "这一页只剩边角。残存的纹路指向"+Zh(Before(recover).Substring(missingLeaf.Length))+"。\n\n找回散失的石页，便可读出铭文。";
        const string lesson="Before I can teach you to fly, bring me the first five leaves. Find leaf ";
        if(Starts(lesson) && Ends(" next."))
        {
            i=Find(" at ");
            if(i>lesson.Length)return "欲学御空，先集齐前五张石页。去"+Zh(Before(" next.").Substring(i+4))+
                "找第 "+s.Substring(lesson.Length,i-lesson.Length)+" 张石页吧。";
        }

        const string serve="E    Serve to Soli    /    Five returns earn 3 coins    /    Best ";
        if(Starts(serve))return "E    发球给索莉    /    成功回球五次得 3 枚金币    /    最佳 "+After(serve);
        if(Starts("Rally    /    "))return After("Rally    /    ").Replace(" returns    /    Best "," 次回球    /    最佳 ");
        if(Starts("Rally "))return "回球 "+After("Rally ")+" 次";
        if(s.Length>3 && char.IsDigit(s[0]) && s[1]==' ' && s[2]==' ')
            return s[0]+"    "+Zh(s.Substring(3).TrimStart());
        if(Ends("    /    K   Cockpit"))return Zh(Before("    /    K   Cockpit"))+"    /    K   驾驶舱";
        if(Starts("E    Talk to "))return "E    与"+Zh(After("E    Talk to "))+"交谈";
        if(Starts("E    Enter "))return "E    驾驶 "+Zh(After("E    Enter "));
        if(Starts("E    Buy "))return "E    购买"+Zh(After("E    Buy "));
        if(Starts("E   "))return "E    "+Zh(After("E   ").TrimStart());
        if(Starts("Walk up to the "))return "走到"+Zh(After("Walk up to the "));
        if(Starts("Sold ") && Ends(" coins."))return "卖出 "+Before(" coins.").Substring(5).Replace(" mandarins for "," 个橘子，获得 ")+" 枚金币。";
        if(Starts("Sell fruit  ("))return "出售橘子（"+Before(")").Substring("Sell fruit  (".Length)+"）";
        if(Starts("Bring ") && (i=Find(" coins for "))>6)
            return "买"+Zh(Before(".").Substring(i+" coins for ".Length))+"需要 "+s.Substring(6,i-6)+" 枚金币。";
        if((i=Find(" added to your bag"))>0)return "已将"+Zh(s.Substring(0,i))+"放入背包。";
        if((i=Find(" mandarins     /     Sell"))>0)return s.Substring(0,i)+" 个橘子     /     卖给店主，每个 2 枚金币";
        if(Ends("    +12 coins"))return Zh(Before("    +12 coins"))+"    +12 枚金币";
        if((i=Find("   /   Closed   "))>0)return Zh(s.Substring(0,i))+"   /   已打烊，营业时间 "+s.Substring(i+"   /   Closed   ".Length);
        if((i=Find("    × "))>0 || (i=Find("    ·    "))>0)
            return Zh(s.Substring(0,i))+"    "+s[i+4]+" "+Zh(s.Substring(i+5).TrimStart());
        if((i=Find("   /   "))>0)return Zh(s.Substring(0,i).TrimEnd())+"    /    "+Zh(s.Substring(i+7).TrimStart());
        if(Ends(" coins") && char.IsDigit(s[0]))return Before(" coins")+" 枚金币";
        if((Find(" m")>0 && char.IsDigit(s[0])) || ((Starts("Left ")||Starts("Right ")) && Ends("°")))
            return s.Replace("Ahead","正前方").Replace("Left ","偏左 ").Replace("Right ","偏右 ").Replace(" m"," 米");
        return null;
    }
}
