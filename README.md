# Kiteport · Fernwake Bay

A single-player exploration game for Apple silicon Macs. The current prototype is version 0.2.0. Follow the trail down to the water, swim beside the longnecks or catch Pip’s ferry to the market. There are no required objectives, accounts or network sessions.

![Looking down the trail at Fernwake Bay](docs/fernwake-bay.png)

| Blossom River | Starfish Isle | Sunloaf Bakery |
| --- | --- | --- |
| ![The lantern bridge](docs/river.png) | ![Meeting a hornback](docs/hornback.png) | ![Bruno behind the counter](docs/bakery.png) |
| ![Swimming among longnecks](docs/swimming.png) | ![The harbour promenade](docs/market.png) | ![A seat by the fire](docs/cottage.png) |

These images are from the game. See the [original concept paintings](concepts/README.md) for the long-term direction.

## Play

Open `Builds/Kiteport.app` in Finder. If you just cloned the repository, [build it first](#build-from-source). The app targets 30 frames per second and pauses gameplay in the background. Keep the Unity Editor closed when playing to reduce load.

| Control | Action |
| --- | --- |
| W A S D • Shift • Space | Walk, run and jump. Walking into deeper water starts swimming automatically. |
| Two-finger swipe | Look horizontally or vertically without clicking. Mouse drag and arrow keys also work. |
| Pinch • Option + scroll • + and − | Zoom. A conventional mouse wheel also zooms in the Mac build. |
| E | Interact with the nearest door, counter, fruit tree, hornback, sofa, bed, exhibit or ferry. |
| M | Open the island map outdoors. Choose a numbered stop or name to travel. |
| I | Open the bag to use goods. |
| H • B | Travel to Hearth Meadow outdoors and toggle building. |
| 1–5 • R • F • Backspace | Select a piece, rotate, place or remove it. |
| Tab • Esc | Toggle hints, close a panel or open settings. Adjust sensitivity, vertical direction and music there. |

### Things to try

- Pick mandarins from the small trees near the overlook. The trees bear fruit again the next day. Sell them to a shopkeeper for two coins each or feed a hornback on Starfish Isle.
- Take the ferry to Harbour Market. Approach a door and press **E**, then walk to the counter and press **E** again. The bakery, florist, bookshop, tea house, furniture shop and museum follow local opening hours. The inn is open all day. A game hour takes 68 seconds.
- Eat bread or drink tea for a speed boost. Use a bouquet or bench from the bag inside Seaglass House or Woodland Cottage to furnish it. Sit on the sofa or sleep until morning at the bed. Use **Exit** or return to the front rug to leave.
- Cross Blossom River, visit the pool at Cedar Springs, climb the museum steps, or swim under the offshore arch. The terrain spans 368 metres per side, including open water. Crossing the ocean boundary returns you to the overlook.
- Hearth Meadow and Wildwood Frontier support 128 outdoor items. Building elsewhere is disabled. Terrain excavation and freeform interior placement are outside this prototype.

Your plot, purchases, day, harvests and furnishings save locally at `~/Library/Application Support/Kiteport/Kiteport/fernwake-01.json`. Existing 0.1 plots carry over. The old stamp journal and multiplayer sessions are retired. Each visit starts at the overlook.

## Build from source

Install the Apple Command Line Tools for the trackpad plug-in, Git LFS and the Apple silicon version of Unity 6000.7.1f1 with macOS build support. The repository includes the character model and palette, so Blender is optional.

```sh
git lfs install
git clone https://github.com/mysterious-joker/kiteport.git
cd kiteport
git lfs pull
./Tools/build-mac.sh
```

Close the Unity Editor before running the script. It looks for Unity in the default Hub location, runs one Unity job worker at low priority and checks the locally signed app. The first build downloads packages and compiles shaders, so it can take a while. See `Logs/BuildMac.log` for progress. Builds, logs and saves stay on your computer.

To run the short self-test, use the following command from the project directory.

```sh
Builds/Kiteport.app/Contents/MacOS/Kiteport -bayCheck -job-worker-count 1 -logFile "$PWD/Logs/BayCheck.log"
```

The self-test uses an isolated temporary save. It runs in the background, captures gameplay frames and logs the screenshot folder. Look for `BAY CHECKS COMPLETE`. Add `-bayMix` to check the sound levels and write nine seconds of Unity’s output to `Mix.wav` in that same temporary folder.

## Project layout

Open `Assets/Scenes/FernwakeBay.unity` in Unity and press Play. The generated landscape appears in Play mode. The packaged player uses the local AppKit gesture reader in `Tools/Kitepad.m`. Editor play mode falls back to Unity input.

- `Assets/Scripts/Fernwake*.cs` handles motion, interactions, local saves, building, menus, music and self-tests.
- `Assets/Scripts/Bay*.cs` generates scenery, animals and interiors. Only the occupied interior is loaded. The outdoor scene is disabled indoors.
- `Tools/Art/explorer.py` is the Blender source for the default explorer. Git LFS tracks FBX, Blend and WAV files.
