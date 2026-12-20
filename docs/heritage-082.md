# Zilora 0.8.2 · 冥河与两段旋律 / The night river and the two melodies

## 太阳王大道 · Sun Kings’ Road

沿南入口走到王墓。两侧都可以绕过石棺。留意法老身后那道有接缝的墙。第二条楼道仍是旧卫兵的近路，主线石锁和支线暗门可以分开解。

Follow the south ramp to the king. Walk round either side of the dais and look for a seam in the far wall. The guards’ parallel passage remains a shortcut. The old story lock and the new side chambers work independently.

| 0.8.1 | 0.8.2 |
|---|---|
| ![Old burial chamber](zilora/BeforeRoyal.jpg) | ![New approach from the south](zilora/RoyalApproach.jpg) |

| 入口补砌 · Guard passage | 彩棺与面具 · Painted case |
|---|---|
| ![Guard passage](zilora/GuardEntry.jpg) | ![Royal mask](zilora/RoyalMask.jpg) |

<details>
<summary>机关解法与报酬 · Solutions and rewards</summary>

1. 金衡左三右一，右盘再放两枚。跟着升起的石墙往下走。中央厅的五盏灯没有点亮。
2. 走西廊。念出船匠的名字，等亡灵登船，查看附近的工钱箱。回到日轮前，找出船头红日所指的方向。
3. 把日轮转向西方，东门就会打开。继续向下，打开王室金匣。再往里走，还有一个藏在帆下的记号。
4. 这两箱分别是 900 和 3,600 金币。每个存档各领一次。合计 4,500，够在车行买一辆 MINI Cooper S。主线石页数量不变。

1. Put two more weights in the right pan to match the three on the left. Descend through the moving wall. The dial has five empty sockets.
2. Walk west. Read the names at the boat, watch the spirits board and open the nearby wage chest. Take the red sun’s direction back to the dial.
3. Set the dial to sunset in the west. Take the eastern stair down to the strongbox. Look under the sail at the back.
4. The chests award 900 and 3,600 coins once per adventure. Together they cover a MINI Cooper S. These rooms add no stone leaves or mandatory steps.

![Five boatwrights](zilora/FerryAfter.jpg)
</details>

## 奥蕾莉亚 · Aurelia

从喷泉面向城堡，右手边是古钟楼，左手边是初光礼拜堂。

Face the castle from the fountain. The clock tower is on the right and First Light is on the left.

| 古钟楼 · Clock tower | 旋梯 · Spiral stair |
|---|---|
| ![Clock tower](zilora/Tower.jpg) | ![Spiral staircase](zilora/Helix.jpg) |

- 从右侧走上 140 级旋梯，或进黄铜轿厢按 **E**。空井时用门边拉铃叫梯。原先的擒纵机构还在一楼。顶层朝广场的一侧有一只手摇乐盒。
- Climb 140 treads on the right or step into the brass cage and press **E**. Use the bell beside the gate to call the lift. The escapement remains on the ground floor. Look towards the square from the upper gallery for the music box.

| 初光礼拜堂 · First Light | 管风琴 · The organ |
|---|---|
| ![Chapel facade](zilora/FirstLight.jpg) | ![Nave](zilora/Nave.jpg) |

- 从祭台两侧绕到管风琴前。管风琴和塔顶乐筒都可以先演奏。再去祭台正面检查那两根锁销。故事会留在 **L**。
- Walk around the altar to reach the organ. Play it and the pinned roll in either order. Revisit the two pins on the front of the altar. The memory stays in **L**.

| 奥伦 · Oren | 橘酱 · Marmalade |
|---|---|
| ![Watchmaker in conversation](zilora/Oren.jpg) | ![Marmalade](zilora/Marmalade.jpg) |

## 测试范围 · Verification

- Mac 版使用独立临时存档。场景测试在各区起点安排角色，用游戏的移动和交互逻辑走完当地路线。键盘测试模拟按键，包含先去教堂的路线。截图包括玩家镜头和固定建筑取景。居民仍有预设路线，拥挤时的相互避让和所有相机角度尚未逐一验证。
- The Mac tests use disposable profiles. The local traversal test stages each starting area and uses game movement and interaction code within it. The keyboard test injects input events and plays the organ first. Screens include player views and fixed architectural views. No manual playthrough was performed. Pedestrians still follow authored paths. Dense crowds and every camera angle have not been exhaustively tested.
- Reproduce with the packaged player and one worker. Run each command separately.

```sh
app=Builds/0.8.2/Zilora.app/Contents/MacOS/Zilora
"$app" -job-worker-count 1 -bayCheck -bayHeritage -logFile "$PWD/Logs/Heritage.log"
"$app" -job-worker-count 1 -bayCheck -bayKeys -logFile "$PWD/Logs/HeritageKeys.log"
"$app" -job-worker-count 1 -bayCheck -bayCN -logFile "$PWD/Logs/HeritageMain.log"
```
