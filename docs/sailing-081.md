# Zilora 0.8.1 · The amber sky

![Tangerine sailing in Bronze Strait](zilora/Tangerine.jpg)

## Back at the bridge

The opening follows the formation of Neral, Asha's disappearance four years ago and the morning the amber broke. Ten stone pages scatter. The last shot follows one to the bridge where the player can try Asha's clasp. The first interaction still belongs to the player. Rewatch it from **L → Field notes & films → Memories → The amber sky**. **F2** switches languages during the shot. **Space** skips.

开场先讲尼拉尔的大地和海洋怎样形成，再回到四年前阿莎失踪的那次勘测。故事从琥珀破裂的清晨开始。十片石页散落各地，其中一片落在奥蕾莉亚的桥边。走近琥珀，试试妈妈留下的黄铜书扣。按 **L → 图鉴与回忆 → 回忆 → 琥珀色的天空** 可重温开场。按 **F2** 随时切换语言，按空格跳过。

## At the wheel

Brake before pressing **U**. If the car is wedged, the game checks for a small move on the same surface, up to 2.5 m away. Pressing U in an open parking space leaves the car in place. A cliff or blocked exit can leave no safe correction. Use **M** to choose a destination in that case.

车卡住时先刹停，再按 **U**。车辆只会在当前路面上小幅挪动，最多移动 2.5 米。车辆周围畅通时，按 U 会留在原地。遇到悬崖或四周受阻，附近没有安全位置时，可按 **M** 自行选择目的地。

## Under sail

Swim near the surface in open water and press **V**. Hold **W** to build speed, steer with **A/D**, reverse with **S** and brake with **Space**. Press **E** or **V** to swim again. Watch how the diverging crests follow your previous heading as you turn and fade when you stop.

在开阔水域游近水面，按 **V** 召唤橘子号。按住 **W** 加速，**A/D** 转向，**S** 后退，空格减速。按 **E** 或 **V** 回到水中。转弯时，身后的浪迹会沿着刚刚驶过的航线展开，停船后逐渐消散。

![The trail after a turn](zilora/SailWake.jpg)

The hull and nearby water use the same three wave components. The helm, sail angle, heel and sound respond to steering or speed. The wake retains up to 32 samples of the actual path. The detailed water mesh is reused and swapped out when you leave the boat. The game keeps its existing forgiving sailing controls. There is no wind-navigation requirement, fluid simulation or change to Pip’s ferry.


## Packaged Mac checks

The Apple silicon 0.8.1 player ran in a 1152 × 648 window with temporary profiles. The standard run passed 641 assertions. The shorter keyboard route passed 18 assertions using Unity input events. Travel between test sites was staged. No human playtest or sustained frame-rate benchmark was performed.

- Switched language during the prologue and sampled all eleven timed cues. Checked skip, replay and the return to the bridge. The run recorded no untranslated keys among the strings exercised.
- Drove the Jeep into the Blossom River rail. U backed it up 0.60 m on the same deck and retained the cockpit. Repeating U kept the new position. U left a clear Jeep in place and refused a remote recovery at Jade Oasis. A thin wall also stopped a proposed move through it.
- Summoned Tangerine from the surface, steered, sailed under the guardian and dismounted. Checked wake history, low-angle storm clearance, fade after stopping, direction reversal and reuse of the water mesh. The clip uses a scripted orbit and 345 simulated steps at 30 Hz. It is a silent visual check.

The local folder `Builds/0.8.1/Review` includes `Tangerine.mp4`, the before and after guardian views `Sloop-080.png` and `Yacht.png`, the live camera view `HelmKeys.png`, the opening in both languages and the test results in `Checks.txt`.
