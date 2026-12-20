# Neral 0.8.4 · 找不到湖的天鹅 / The Swan Who Lost the Lake

![市立图书馆的双层阅览室](neral/084/ReadingRoom.jpg)

## 回到奥蕾莉亚

Mac 本地打包目录的固定入口是 `Builds/Latest/Neral.app`。在标题页或暂停菜单核对版本。旧版分别留在 `Builds/0.8.2/Zilora.app` 和 `Builds/0.8.3/Neral.app`。两版都有教堂和钟楼，0.8.3 更换了游戏名称。这几个版本共用冒险存档，请一次只运行一个版本。旧版不会保留新版的新增字段。

- **市立图书馆** 在初光礼拜堂西边。找埃达聊聊，绕过前台，沿绿色台灯走到底，按 **E** 翻看借阅簿。门口右侧是通往二楼的木梯。回廊两头都有能翻阅的东西。转动星盘时用 **1 / 2** 选方向，可以随时重试。解开后再按 **E**，看妈妈在页边画了什么。
- **王冠大厅** 从喷泉向北上石阶。试试右边的水闸，再看看左边登记桌上的议事录和深处的宪章。中央通道仍通往主线的旧密室。图书馆和大厅都是就在街边可以走进去的建筑。
- **四风喷泉** 绕水池走一圈，找找有哪些地方与楼上星盘呼应。傍晚再来一次。四只天鹅和十二道水流的来历，写在图书馆二楼的一本书里。
- **街坊** 买东西的人在柜台停留后才提篮回家。跟着读者从广场走进图书馆，或去看看花店、钟表铺、咖啡馆里的人在忙什么。

| 0.8.3 的埃达 | 0.8.4 的埃达 |
|---|---|
| ![旧阅览室](neral/084/BeforeEdda.jpg) | ![新的阅览室](neral/084/Neighbor5.jpg) |
| ![读者进门](neral/084/ReaderAtDoor.jpg) | ![购物归来](neral/084/Shopper.jpg) |
| ![楼上回廊](neral/084/LibraryGallery.jpg) | ![走进王冠大厅](neral/084/HallWalk.jpg) |

## Visiting Aurelia

Open the signed local Apple silicon build at `Builds/Latest/Neral.app`. The title and pause menu show the installed version. The original builds stay in their numbered directories. Neral 0.8.3 carried forward the chapel and tower from Zilora 0.8.2. Use one player at a time. Opening the shared adventure in older versions can discard fields introduced later.

- **Town Library.** West of First Light, ask Edda about the thumbprint. Follow the green reading lamps past reception to the ledger. Press **E** to read. The oak stair on the right as you enter leads to the planisphere. Use **1 / 2** to turn it, then **E** to read the rim. Follow the gallery to the return cart for two short books.
- **Crown Hall.** Walk north from the fountain up the stone stair. Try the mill gate on the right and read the minutes across the aisle. The town charter hangs by the throne. The central passage still belongs to the finale.
- **Four Winds.** Look for four bronze swans and twelve streams, then find the square plans on the return cart. Follow a reader from the fountain to the library. Shoppers pick up their baskets on the way back. The townspeople work with books, watches, flowers and coffee.

![Four Winds fountain and the square](neral/084/SwanCourt.jpg)

## Packaged checks

The following launch arguments use disposable profiles. Run each separately with the player closed. Images include third-person views and staged architectural cameras. The reel uses fixed-rate camera moves in the packaged scene. The test moves the dial for the shot. The input test uses the real puzzle controls. Both checks stage arrivals to shorten travel.

```sh
app=Builds/0.8.4/Neral.app/Contents/MacOS/Neral
"$app" -bayCheck -bayHeritage -job-worker-count 1 -logFile "$PWD/Logs/TownD.log"
"$app" -bayCheck -bayKeys -bayTownKeys -job-worker-count 1 -logFile "$PWD/Logs/KeysD.log"
"$app" -bayCheck -bayCN -job-worker-count 1 -logFile "$PWD/Logs/BroadD.log"
"$app" -bayCheck -bayTownReel -job-worker-count 1 -logFile "$PWD/Logs/ReelD.log"
```

The local review is in `Builds/0.8.4/Review/index.html`. The street test samples 126 simulated seconds at morning opening, including capsule checks for the 12 local paths every 0.2 seconds. These are authored routes. Player and pedestrian avoidance in moving crowds, every camera angle and a human playthrough remain outside these checks.

实机检查使用临时存档、模拟键盘和分段起点。短片使用打包版的固定帧率取景，星盘镜头直接驱动了模型。操作测试另行用按键解谜。居民仍按编排的路线活动。测试覆盖早晨 126 秒的路线采样，尚未穷尽人群互相避让、所有镜头角度和真人试玩。

| Packaged Mac run · 1152 × 648 | Passed checks | What was exercised |
| --- | ---: | --- |
| TownD | 77 | Both stairs, the local archive, mill gate, council records, twelve sampled paths, gallery and register reloads, prior tower and chapel route |
| KeysD | 34 | Keyboard events, dialogue, live language changes, wrong direction and retry, both stair ascents, the gate, earlier tomb, lift, car and sail controls |
| BroadD | 644 | General regression including the secret passage, finale, shared saves, travel and localization |

0.8.4 的 Mac 打包版共通过 755 项自动检查。已覆盖路线未报告缺失的译文。0.8.2、0.8.3 和 0.8.4 的压缩包分别通过本地校验，旧版包保留在原目录。
