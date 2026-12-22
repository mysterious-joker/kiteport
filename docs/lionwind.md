# 18 · P13 · Lionwind Keep / 狮风堡

## 0.8.6 · West service landing / 西侧送货平台

If you saved while swimming under the keep, close the old player and choose **Continue** in 0.8.6. The game checks the last dry foothold inside the keep. If it lacks a floor or there is no room to stand, you return to the flat landing at the foot of the west ramp. This preserves health, inventory and investigation progress. A normal dive at Pearl Sanctuary still resumes underwater.

如果读档后发现自己在狮风堡地底游泳，请退出旧版，在 0.8.6 中选择**继续旅程**。游戏会检查堡内上一次安全落脚的位置。如果脚下没有地面或空间不足，就回到西侧坡道下方的平台。生命值、物品和调查进度都会保留。珍珠圣殿的正常潜水存档仍会在水下恢复。

The ramp is 6 m wide, while its B1 landing is 8 m wide. The missing 2 m at each end of the kitchen threshold was hidden from overhead probes by the courtyard paving. In 0.8.5, a walk from the doorway in either direction fell below B2 and set the dive flag. Both masonry walls now extend to the kitchen. Motion, saving and loading also guard against positions below the lowest dry deck.

The packaged player reproduced both falls and the underwater reload on a temporary 0.8.5 build with the test hook. The 0.8.6 check passed both walks and 180 runs and jumps at 15, 30 and 60 simulation steps per second. It checks the height along each route and rejects a rescue during a normal run. A synthetic 0.8.5 dive resumed at the kitchen door and loaded again with the same health, spirit, leaves, wallet and brake setting. Separate cases cover missing and obstructed footholds, a fall, flight, a legitimate B2 save and an open-water dive. These were scripted tests on disposable profiles.

## Construction drawing · 放线图

Dimensions in metres, north is +Z. The existing sword at (-1330,14,605) is the local origin. The arrival point remains 100 m south. A 1.50 m explorer uses a 1.46 m capsule, radius .28 m. Main doors are 2.5 m clear. The two service stair lanes are each wider than 3 m. Floors are .30 m thick. Sloped collision follows the stair nosings. An upper storey never closes over a flight.

| Local Y | West to east · 西 → 东 | Links |
|---|---|---|
| −10 | Cistern · vault · sealed postern / 蓄水池、金库、封死的后门 | Rock passage south to recorder directly under court / 岩道向南通往听音廊 |
| −5 | Bakery · pantry · cellar · laundry · kitchen / 面包房、储藏间、酒窖、洗衣房、厨房 | West delivery ramp / 西侧送货坡道 |
| 0 | Chapel · orderly room · guardroom · stores · mess / 礼拜堂、值勤室、卫兵室、军械库、士兵餐厅 | West and east stable wings, covered arcade, sword, descent on east / 两翼马厩、拱廊、剑与东侧下行梯 |
| +6 | Ballroom · antechamber · audience · salon · dining / 舞厅、前厅、谒见厅、沙龙、宴会厅 | Horseshoe stair at front, campaign council behind / 正面马蹄梯，后方军帐议事室 |
| +12 | Library · bedroom · study · dressing · guests / 图书馆、卧室、书房、更衣室、客房 | Expedition archive to north / 北面考察档案室 |
| +17.5 | Trusses · lookout · signal tower / 屋架、望台、信号塔 | Both stairs, with open landing from flight / 双梯相通，可飞行降落 |

The five 12 × 12 bays span X −30 to 30, Z 24 to 36. Door axes run along Z 30 and across the rear corridor at Z 38. Stairs at X ±24 and ±28 run Z 40–46, turn on a 2 m landing and return. Forecourt wings occupy X ±24 to ±38, Z −24 to 24. The first descent starts at X 10.5, Z −11. A second run turns west at Z 13 into the rock passage. The daylight grille is west of the coupling.

## Design references

The successive defensive circuits and separation of household and garrison draw on [Château de Joux](https://chateaudejoux.com/en/discover-the-chateau/1000-years-of-history/). The court stair interprets [Fontainebleau's horseshoe](https://www.chateaudefontainebleau.fr/en/become-a-patron-chateau-de-fontainebleau/completed-projects/the-horseshoe-staircase/). The field tent and library draw on [Malmaison's interiors](https://musees-nationaux-malmaison.fr/chateau-malmaison/en/architecture-and-decor). The Bréval household and Relay L belong to Neral.

## On foot · 步行路线

[Room plan · 宫堡平面图](lionwind/Plan.svg) / [Court section · 剑庭剖面](lionwind/Section.svg)

Press **O** for the local diagram. Follow the wheel ruts north over the dry ditch. At the sword, use **E**, then **1** to pull the brake. Watch for three pulses as the vibration in the steel becomes audible. The east test mill can operate the same brake. The west mill serves the bread ovens and keeps turning.

在堡内按 **O** 显示简图。沿车辙向北，过石桥进入剑庭。在剑旁按 **E**，再按 **1** 拉闸。也可以到东侧试验风车旁操作同一套刹闸。西磨坊仍在磨面粉，供给堡内的面包房。

- **Shortest investigation.** Enter the stair east of the blade from its south end. At the foot turn left, then left again. Walk around the coupling to the south side of the glass. Look up toward the west grille. Press **E** to compare plate 17 to the 4 April dispatch. Choose **1** to retain both, or **2** to repeat the comparison. The evidence leaves a question for Vey.
- **简短调查。** 从庭剑东侧的楼梯南端下楼，左转两次。绕到刻片南侧，抬头望向西边的格栅。按 **E** 对照 17 号刻片和 4 月 4 日的公文，按 **1** 带走记录或 **2** 重新比对。下一条线索与薇雅有关。
- **Long visit.** Ascend the horseshoe stair to the audience chamber. Turn into the back hall and use the return stair at either end. Press **E** at the central study window on the next floor. Facing south, the test mill is on the left. Go up once more, follow the ridge arrows to the square keep and cross the signal terrace. Reverse down the opposite stairs all the way to B2. From the middle of the cistern corridor go south to the listening gallery.
- **长线探索。** 经马蹄梯进入谒见厅，沿后廊走到任意一端，上楼到正中的书房，靠窗按 **E**。此时面朝南，左边是试验风车。继续上楼，循箭头前往方塔，穿过信号台，从另一侧一路下到地下二层。在蓄水池走廊中央往南走，即可到达听音廊。

## The watch and the signal

During the garrison years, scouts reported the first two notes of a gale from the pass. The millers heard them too. They came from two hollow stone throats carved above the gate. The warning gave them time to shorten sail. Later, under the Bréval governors, the engineers ran a mechanical line to the east mill. The west mill could keep the household fed during a test. Their most useful instrument still lies under the oldest stone in the court.

Miran / 米兰 is the local name introduced here for Vey’s brother. His expedition plate carries three even cuts. The Board calls it an accident. The recording alone cannot establish what happened at the hatch. The ice and Vey’s testimony remain essential in Winterglass.

P13 keeps its original slot. The brake records a local journal note. Comparing the plate records `trace.13`. Taking both records resolves lead 18 once and grants the standard 400 coins. Neither the brake nor the proof grants a leaf. The hospital’s `backup` and `gridCut` are independent. Save version 5 keeps the existing bundle and storage path. The additive fields are `relayBrake` (0 inherited, 1 engaged, 2 released) and `reliefPin`. A completed legacy lead inherits the stopped mill until the player releases it.

## Reproducing the review

Use the existing side-by-side build script. Launch the packaged player with `-bayCheck`, a distinct log name, a 1152 × 648 window, two job workers and one flag set below. All checks use disposable profiles. The player logs its temporary capture directory as BAY ARTIFACTS.

| Run | Additional flags | Evidence |
| --- | --- | --- |
| LionFinal | `-bayLion` | Fixed cameras, geometry, navigation and state checks |
| RampFinal | `-bayLion -lionRamp` | B1 wall returns, slope and stair approaches, recovery and dive saves |
| KeepWalk | `-bayLion -lionFilm` | Continuous third-person passage at 24 frames per simulated second |
| KeepRelay | `-bayLion -lionMechanism` | Window, recorder, shaft and a separate mono audio take |
| KeepCampaign | `-bayKeys -bayAllKeys` | Scripted input with staged travel |
| KeepRegression | `-bayCN` | Wider checks including the hospital alternatives |
| KeepCadence | `-bayLion -lionWalk` | Wall-clock intervals on the same course without writing images |

The earlier six matching photographs came from a separate checkout of 1808c15 with the first six camera positions from LionReview. The camera, clock and field of view match. The daytime pictures use the player renderer. The two isolated lion relief references came from Tools/Art/lionwind.py. To assemble the local exhibition with those files present, run `python3 docs/lionwind/review.py <capture-directory> -encode`. Drop the last flag to refresh the notes and test excerpts without re-encoding the movies.

## What the checks establish · 验证范围

The final player passed 55 local checks and 644 general checks. A separate simulated keyboard run passed 33 checks through the returnable departure, staging arrival between regions. Both power decisions ran in the general suite. The old-save test used the lead earned through the new interactions, removed the two additive fields on a disposable copy and reopened the record. No personal profile was used. Chinese and English share the observation, lever and pin state.

The surface pass caught seven failed rays in the original set of 8,988. When the keep excavated the original height mesh, some floors still counted only as building colliders. The repair registers the actual lower slabs and ramps with the terrain layer, including the grille, without placing a plane over the opening. The original sweep now passes. A separate local grid fires 180,561 rays from 0.7 m above court level to just below B2. This also protects the vehicle ground probes from seeing the bottom of the world between paving stones.

The two videos come from the 0.8.5 build immediately before this ground classification fix. The architecture and mechanism are the same. The walkthrough has one starting placement. It uses the live controller and follow camera, scripted directions and direct interaction calls. The window and instrument demonstration uses a camera placed at the study, then two gallery angles. Its sound comes from a separate capture of the game’s listener. The window half and the longer walkthrough are silent. Fixed-camera pictures are separate from both. The check uses a temporary graphics window.

正式版本通过了 55 项堡内检查和 644 项通用检查。模拟键盘另通过 33 项检查，区域间移动采用定点抵达，主线一直测试到可返回的离航节点。两个供电分支均有独立测试。旧档兼容测试用一次性存档移除两个新字段后再读档，没有读取玩家的私人存档。原来的 8,988 条地面检测射线曾有 7 条没有命中，修复后全部命中。狮风堡周边新增的 180,561 条检测射线也全部命中。

**Limits.** These are scripted checks. We have no first-time human playthrough. The compact route from the court, upper return stairs and room axes have collision coverage. Fine furniture, every window, all off-axis flight approaches and every hour of the schedule have not been exhaustively tested. The barred vault, blind slits and bricked postern are deliberate. The old watch’s base and the small corner turrets have no suite of playable rooms. Utility spaces behind the principal apartments remain sparse. Spoken conversation is represented by text. There is no voiced, door-occluded conversation track. Gestures and animal motion are procedural. The storm call has a cyclic gust envelope. It does not simulate the fluid flow through a hollow stone throat.

**尚待完善。** 本轮为自动化实机测试，尚未安排首次游玩的真人测试。未穷尽检查每件家具、每扇窗、所有飞行角度和每个时段。铁栏库门、旧箭孔和封堵的后门有意不可通行。旧方塔底部及小角楼没有完整房间，主套间背后的部分空间仍较空。人物使用文字对白，尚无随门开合而变化的配音。手势与马匹动作由程序驱动。石狮的声音模拟阵风强弱，没有做狮喉内部的流体模拟。

## Timing · 性能记录

Apple M4 Pro, Metal, 1152 × 648 window, two job workers, 30 fps cap. A 4,049-frame pass on 0.8.5 without screenshot capture measured **33.66 ms median**, **38.65 ms p95** and **129.04 ms maximum**. Peak sampled Unity allocation was **705.7 MiB**, sampled every twelve frames. This is a wall-clock sample at a fixed 24 Hz simulation step. A 129 ms hitch is visible at this scale. We have no equivalent timing for 0.8.4 because its keep has no traversable interior.

在 Apple M4 Pro 上使用 Metal，窗口 1152 × 648，目标 30 帧。关闭截图后采集 4,049 帧，帧耗时中位数 33.66 毫秒，95 分位 38.65 毫秒，最慢 129.04 毫秒，仍有明显顿挫。每 12 帧采集一次 Unity 分配量，最高 705.7 MiB。旧版城堡内部不可通行，无法沿同一路线对比性能。
