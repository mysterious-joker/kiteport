# Kiteport · Meridian

A single-player exploration game for Apple silicon Macs. In version 0.3.0 the road out of Fernwake Bay leads across a continent. Follow the melting ice to a desert river, sail through the Bronze Strait or take a sports car up Glassback Pass. There are no required objectives, accounts or network sessions.

![Looking across the desert to the Winter Divide](docs/sun-kings.png)

| Bronze Strait | Pearl Sanctuary | Winterglass |
| --- | --- | --- |
| ![The harbour guardian](docs/bronze.png) | ![A manta above the coral city](docs/pearl.png) | ![Aurora over the castle](docs/winterglass.png) |
| ![Hanging Gardens](docs/gardens.png) | ![Night drive in Port Meridian](docs/meridian.png) | ![Court of Lanterns](docs/lanterns.png) |

These images are from the game. See the [original concept paintings](concepts/README.md) for the long-term direction.

## Play

Open `Builds/Kiteport.app` in Finder. If you just cloned the repository, [build it first](#build-from-source). The app targets 30 frames per second and pauses gameplay in the background. Keep the Unity Editor closed when playing to reduce load.

| Control | Action |
| --- | --- |
| W A S D • Shift • Space | Walk, run and jump. Walking into deeper water starts swimming automatically. |
| Two-finger swipe | Swipe right to look right or up to look up. Mouse drag and arrow keys also work. |
| R | Recenter behind your character. On the road or water, looking around suspends automatic camera turns until you press R. In build mode R still rotates the item. |
| Pinch • Option + scroll • + and − | Zoom. A conventional mouse wheel also zooms in the Mac build. |
| E | Interact with the nearest door, counter, fruit tree, hornback, sofa, bed, exhibit or ferry. |
| M | Open the world atlas. Switch from Travel to Pin to follow a bearing and distance. The Fernwake Bay button opens the local map. |
| C or 1 • 2 | Call the Tern GT or Manta V12 on open, level ground. Use W to accelerate, A and D to steer, S to slow down or reverse, Space to brake and E to get out. |
| Q • Space | Dive or ascend while swimming. Release to hover at depth. Hold Shift to swim faster. |
| V | Raise the sail in open water near the surface. Steer with WASD and press E to swim again. |
| F • N | Hold F and move into a steep slope to climb. N advances time to evening or morning. |
| I | Open the bag to use goods. |
| H • B | Travel to Hearth Meadow outdoors and toggle building. |
| 1–5 • R • F • Backspace | Select a piece, rotate, place or remove it. |
| Tab • Esc | Toggle hints, close a panel or open settings. Adjust look speed, either swipe direction and music there. |

[See the world atlas](docs/world-atlas.png) · [Walk through Sporelight](docs/sporelight.png)

### Four journeys

1. **Ice and sand.** Start at Sun Kings’ Road in the atlas. Look for the entrance in the south face of the large pyramid. Walk inside and examine the seal. Drive north on the road east of the plateau, pass beneath the ice arch and switch to night with **N** at Winterglass.
2. **Below the guardian.** From Bronze Strait, sail north under the bridge and the statue. Return south of the bridge and dive. Follow the luminous columns to the pearl shrine. Try sailing west along the narrow waterway and listen for falling water on the northern shore.
3. **A night in Port Meridian.** Drive west on Neon Mile toward the big wheel. Follow the waterfront and the elevated train. The otters by the florist and tea shop can take you inside during business hours.
4. **Above the clouds.** Start at Incense Steps and climb east to the Court of Lanterns. Search the northern gardens for a bridge to the bell. A longer road winds south of the palace and descends past the caldera.

The continuous terrain measures 4,048 metres on each side, including sea. The 16 atlas stops are optional shortcuts. Moving between outdoor regions uses the same scene. The map is finite, with a turnaround at the ocean edge. Interacting with discoveries grants coins once per save. Spend them at the stalls by the Hanging Gardens or in Seven Wells. Approach an otter during trading hours and press **E** to buy the item shown.

This is a playable prototype. Some buildings have interiors, while many skyline buildings are scenery. Traffic, crowds, the train and the wheel are ambient animations. Vehicles use simplified road and water handling. Weather, distant clouds and reflected light are stylized shader effects. Dense districts, mountain roads and the outer wilderness vary in detail.

### Back in Fernwake Bay

![Fernwake Bay and the falls](docs/fernwake-bay.png)

- Pick mandarins from the small trees near the overlook. The trees bear fruit again the next day. Sell them to a shopkeeper for two coins each or feed a hornback on Starfish Isle.
- Take the ferry to Harbour Market. Approach a door and press **E**, then walk to the counter and press **E** again. The bakery, florist, bookshop, tea house, furniture shop and museum follow local opening hours. The inn is open all day. A game hour takes 68 seconds.
- Eat bread or drink tea for a speed boost. Use a bouquet or bench from the bag inside Seaglass House or Woodland Cottage to furnish it. Sit on the sofa or sleep until morning at the bed. Use **Exit** or return to the front rug to leave.
- Cross Blossom River, visit the pool at Cedar Springs, climb the museum steps, or swim under the offshore arch.
- Hearth Meadow and Wildwood Frontier support 128 outdoor items. Building elsewhere is disabled. Terrain excavation and freeform interior placement are outside this prototype.

Your discoveries, plot, purchases, day, harvests and furnishings save locally at `~/Library/Application Support/Kiteport/Kiteport/fernwake-01.json`. Existing 0.1 plots carry over. The old stamp journal and multiplayer sessions are retired. Each visit starts at the overlook.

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
