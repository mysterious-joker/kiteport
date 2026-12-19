# Kiteport · The Second Sky

A single-player adventure for Apple silicon Macs. Version 0.6.0. [Development notes and remaining work](docs/iteration-06.md).

Four years after your mother disappeared on a survey flight, a book falls from the sky. It lands in ten pieces. A fragment hanging over the path at Aurelia’s stone bridge fits the brass clasp she left behind.

![The stone bridge in Aurelia](docs/aurelia/bridge.png)

Choose **English** or **简体中文** at startup or in settings. Press **F2** or the backtick key to switch at any point. The opening plays once per save. Press **Esc** or **Space** to skip. Press **L** outdoors and choose **Memories** to replay the opening or an unlocked scene. Open **Bearings** in the journal for your collection of fourteen rubbings. The journal and the stone book have separate bindings.

**Cross the bridge into Aurelia.** Press **E** to examine the amber and fit the clasp. The first page teaches you to send out an echo. Press **J** to read the book, choose a clue and follow its bearing. Look in **L → Voyage → Evidence & optional hints** for graduated help. Use **Visit nearby stop** if you want a shorter journey. You can close the bearing with **×** and keep exploring on your own.

| The falling lake | The stone book | A keeper of the vents |
| --- | --- | --- |
| ![A stone leaf suspended in amber](docs/amber.png) | ![The first page and a lead in the desert](docs/aurelia/book.png) | ![Meeting Tavi](docs/aurelia/tavi.png) |

## 从奥蕾莉亚出发

标题画面可以选择简体中文。游戏中随时按 **F2** 或反引号键切换语言，任务、物品和存档共用。过石桥后，沿路左侧寻找发光的琥珀，按 **E** 调查。按 **J** 读石书，按 **L** 翻手记，按 **M** 查看地图。已学会御空的玩家仍可按 **T** 起飞。出发前的最后一夜没有倒计时。

## Five chapters on Neral

You can find several leaves out of order. A completed page may read differently depending on a conversation, a trade or a decision you made along the way.

1. **The falling lake.** Enter the pyramid through its southern face. Cast an echo beside the three seals. Listen to the order of the words before you touch them.
2. **The breathing wood.** Follow the path through the mushroom workshops and help Tavi revive the vents. Below the Bronze Strait, Iru will teach you to ride three currents. Check the margin of the fourth leaf for a second, optional map.
3. **A borrowed sky.** Count the stars on Petalfall’s gates from south to north. With Sayo, press **G** to hear or see the count for the current gate. Answer one gate at a time with **1**, **2** or **3**. Bring the first five leaves to Master Jian. Investigate the strange current at the foot of the bell bridge. The wind rings above the cloud bridge teach lift, gliding and free flight.
4. **The price of light.** Bargain with Kos at Seven Wells. Meet Dr Sen beneath the wheel on Neon Mile at night. The hospital depends on her fragment. An older source of power might still work.
5. **The reply.** Investigate the missing expedition with Princess Vey. Fly over the cloud bell to the high observatory. When your book is complete, take it home to Aurelia. You can continue exploring from the last night at home.

| Sporelight | At night | Petalfall |
| --- | --- | --- |
| ![Walk-in mushroom houses](docs/sporelight.png) | ![Village beneath the roots](docs/sporelight-night.png) | ![The bells of the spring path](docs/petalfall.png) |
| **Pearl Sanctuary** | **Counterflow Falls** | **Court of Lanterns** |
| ![The three currents](docs/currents.png) | ![The head of the meltwater river](docs/counterflow.png) | ![The southern gate](docs/lanterns.png) |

These are gameplay captures. See the [original concept paintings](concepts/README.md) for the long-term direction. The [world history](docs/world-history.md) contains major story spoilers.

## Play

Open `Builds/0.6.0/Kiteport.app` for this release. Close the older version before playing. Both use the same save. If you just cloned the repository, [build it first](#build-from-source). The app targets 30 frames per second and pauses gameplay in the background. Keep the Unity Editor closed when playing to reduce load.

| Control | Action |
| --- | --- |
| W A S D • Shift • Space | Walk, run and jump. Walking into deeper water starts swimming automatically. |
| Two-finger swipe | Swipe right to look right or up to look up. Mouse drag and arrow keys also work. |
| R | Recenter behind your character. On the road or water, looking around suspends automatic camera turns until you press R. In build mode R still rotates the item. |
| Pinch • Option + scroll • + and − | Zoom. A conventional mouse wheel also zooms in the Mac build. |
| E • 1–3 | Interact. Choose a numbered response or click the answer. E selects the first answer. |
| L • Left and right arrows | Open Asha’s field journal outdoors. Browse clues, abilities, field observations, vehicles and memories. |
| J • A and D | Open or close the stone book. Turn pages with A and D, arrow keys or the numbered tabs. |
| G | Cast an echo. Reveal a translation, wake a flower or activate an ancient device. After learning borrowed ice, cast at the surface of open water to raise an ice floe for 18 seconds. |
| T • Space • Q | After training, press T to take off or land. Space rises and Q descends. Hold Shift for faster flight. |
| M | Open the world atlas. Switch from Travel to Pin to follow a bearing and distance. The Fernwake Bay button opens the local map. |
| 1 • 2 • 3 | Call the Rolls-Royce, papaya hybrid or Ridgeback on clear dry ground. C also calls the saloon. Stop before switching. Deep surf returns the vehicle to the garage and starts swimming. |
| U | Recover a stopped car on recently driven ground or a nearby clear road. The pause menu also has **Recover car**. If there’s no safe spot, use **M** to travel or choose **Visit nearby stop** from a clue in **J**. |
| W A S D • Space • K • E | Accelerate, steer, slow or reverse. Hold Space to brake. K switches cockpit and chase views. Press E when stopped to park, or beside a parked car to get back in. |
| Q • Space | Dive or ascend while swimming. Release to hover at depth. Hold Shift to swim faster. |
| V | Raise the sail in open water near the surface. Steer with WASD and press E to swim again. |
| F • N | Hold F and move into a steep slope to climb. N advances time to evening or morning. |
| I | Open the bag to use goods. |
| H • B | Travel to Hearth Meadow outdoors and toggle building. |
| 1–5 • R • F • Backspace | Select a piece, rotate, place or remove it. |
| Tab • Esc | Toggle hints, close a panel or open settings. Adjust look speed, either swipe direction and music there. |

[See the world atlas](docs/world-atlas.png) · [Walk through Sporelight](docs/sporelight.png)

### Port Meridian

| Papaya supercar | Behind the wheel | Midnight saloon |
| --- | --- | --- |
| ![Papaya hybrid](docs/aurelia/papaya.png) | ![In the cockpit](docs/cockpit.png) | ![Midnight Rolls-Royce](docs/midnight.png) |
| **Ridgeback** | **Maris Hotel** | **Canna** |
| ![Ridgeback on the sand](docs/ridgeback.png) | ![Maris Hotel entrance](docs/maris.png) | ![The café on Neon Mile](docs/canna.png) |

Drive west at sunset past the hotels and the marina. Follow the curved causeway to the villas on Starling Key. **N** brings up the neon and the night shift. In town, 63 junctions share a signal cycle. Traffic queues at lights and responds to vehicles ahead. Roads are open to the player throughout the cycle.

![Night on Neon Mile](docs/meridian.png)

### New stops

| The first light | The amber lake | Asha’s journal |
| --- | --- | --- |
| ![Neral before there was ground](docs/first-light.png) | ![The arrival of the book](docs/amber-lake.png) | ![Natural history](docs/journal.png) |
| **Yoru** | **En’s tea room** | **Master Jian** |
| ![Following the little star](docs/yoru.png) | ![The tea house in Petalfall](docs/tea.png) | ![The maple lesson](docs/maple.png) |


- **Floor 22.** On Neon Mile keep heading west, towards the ocean. Look on the right for the Maris marquee just before the last boulevard. Walk straight through the lobby into the lift and use **E**. Take readings from both samples upstairs. Walk east along the same pavement for a cane latte.
- **Beach volleyball.** Walk north along the sand from the big wheel. On the south half of the court, press **E** to serve. Stand in the mint ring and press **E** again as the ball drops.
- **The tea correspondence.** Arrive at Petalfall after 8 pm. A visitor waits near the southern gates. Approach the paper screens on foot and speak to En. The second half of the story is in the Court's north library.
- **The maple bridge.** New pupils finish the lesson already hovering near the first ring. If you've learned to fly, you can watch it in the journal from anywhere outdoors without losing your position.

### Four more journeys

1. **Ice and sand.** Start at Sun Kings’ Road in the atlas. Look for the entrance in the south face of the large pyramid. Walk inside and examine the seal. Drive north on the road east of the plateau, pass beneath the ice arch and switch to night with **N** at Winterglass.
2. **Below the guardian.** From Bronze Strait, sail north under the bridge and the statue. Return south of the bridge and dive. Follow the luminous columns to the pearl shrine. Try sailing west along the narrow waterway and listen for falling water on the northern shore.
3. **A night in Port Meridian.** Drive west on Neon Mile toward the big wheel. Follow the waterfront and the elevated train. The florist and tea shop open directly onto the pavement during business hours. Walk up to the counter to trade.
4. **Above the clouds.** Start at Incense Steps and climb east to the Court of Lanterns. Search the northern gardens for a bridge to the bell. A longer road winds south of the palace and descends past the caldera.

The continuous terrain measures 4,048 metres on each side, including sea. The 19 atlas stops are optional shortcuts. Moving between outdoor regions uses the same scene. The map is finite, with a turnaround at the ocean edge. Interacting with discoveries grants coins once per save. Spend them at the stalls by the Hanging Gardens or in Seven Wells. Approach a merchant during trading hours and press **E** to buy the item shown.

This is a stylized prototype with a short planetary story. Sporelight's six houses are open to the path. The town doors in Aurelia, Fernwake and Winterglass open onto the actual streets. Most city buildings, the stadium and the yachts are exterior scenery. Traffic follows seven fixed routes. The central street grid remains, and crowds and trains are ambient. The three cars are original interpretations with simplified handling and synthesized sound. Parking lasts for the current session. The first planet ends with a cinematic departure. Piloting in space is outside this chapter.

### Back in Fernwake Bay

![Fernwake Bay and the falls](docs/fernwake-bay.png)

- Pick mandarins from the small trees near the overlook. The trees bear fruit again the next day. Sell them to a shopkeeper for two coins each or feed a hornback on Starfish Isle.
- Take the ferry to Harbour Market. Walk through an open door, go to the counter and press **E** again. The bakery, florist, bookshop, tea house, furniture shop and museum follow local opening hours. The inn is open all day. A game hour takes 68 seconds.
- Eat bread or drink tea for a speed boost. Use a bouquet or bench from the bag inside Seaglass House or Woodland Cottage to furnish it. Sit on the sofa or sleep until morning at the bed. Walk through the front door to leave.
- Cross Blossom River, visit the pool at Cedar Springs, climb the museum steps, or swim under the offshore arch.
- Hearth Meadow and Wildwood Frontier support 128 outdoor items. Building elsewhere is disabled. Terrain excavation and freeform interior placement are outside this prototype.

The first 0.6 write to a valid older save preserves the old bytes as `fernwake-01.json.pre-0.6`. The night before departure has a separate `.last-night` copy. Your story decisions, recovered leaves, lessons, discoveries, plot, purchases, day, harvests and furnishings save locally at `~/Library/Application Support/Kiteport/Kiteport/fernwake-01.json`. Version 0.4 saves keep their restored leaves and training. Pre-story saves begin with an empty book. A visit begins on Aurelia’s bridge, or in your bedroom on the last night.

## Build from source

Install the Apple Command Line Tools for the trackpad plug-in, Git LFS and the Apple silicon version of Unity 6000.7.1f1 with macOS build support. The repository includes the character model and palette, so Blender is optional.

```sh
git lfs install
git clone https://github.com/mysterious-joker/kiteport.git
cd kiteport
git lfs pull
./Tools/build-mac.sh
```

Close the Unity Editor before running the script. It looks for Unity in the default Hub location, runs one Unity job worker at low priority and checks the locally signed app. The first build downloads packages and compiles shaders, so it can take a while. For a separate app under `Builds/<version>/`, use `./Tools/build-mac.sh --side-by-side`. See `Logs/BuildMac.log` for progress. Builds, logs and saves stay on your computer.

To run the gameplay self-test, use the following command from the project directory.

```sh
Builds/Kiteport.app/Contents/MacOS/Kiteport -bayCheck -job-worker-count 1 -logFile "$PWD/Logs/BayCheck.log"
```

The self-test uses an isolated temporary save. It stages the player at sites across the map and exercises local routes, driving, flight, interiors, dialogue branches and save round trips. It runs in the background, captures gameplay frames and logs the screenshot folder. Look for `BAY CHECKS COMPLETE`. Add `-bayCN` to start checks in Chinese. Keep `-bayCheck` and add `-bayPerf` to replace the normal checks with a benchmark, and `-bayWalk` to include two timed walks. Add `-bayMix` to check the sound levels and write nine seconds of Unity’s output to `Mix.wav` in that same temporary folder. Add `-bayReel` to play the opening, training and reverse-angle scenes at normal speed, capture their key frames and sample nine seconds of the score in `Overture.wav`. Without that flag the test steps through each timeline faster.

## Project layout

Open `Assets/Scenes/FernwakeBay.unity` in Unity and press Play. The generated landscape appears in Play mode. The packaged player uses the local AppKit gesture reader in `Tools/Kitepad.m`. Editor play mode falls back to Unity input.

- `Assets/Scripts/Fernwake*.cs` handles motion, interactions, local saves, building, menus, music and self-tests.
- `Assets/Scripts/Bay*.cs` generates scenery, animals and interiors. Local interiors keep their floors and walls in world coordinates.
- `Tools/Art/explorer.py` is the Blender source for the default explorer. Git LFS tracks FBX, Blend and WAV files.
