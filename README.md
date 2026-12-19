# Kiteport · Fernwake Bay

Kiteport is a small, playable 3D island for Apple silicon Macs. Start on the trail above the lagoon, watch the longnecks wade through the shallows, and follow the path downhill to meet Pip, the otter who runs the ferry. Collect four landmark stamps or head to the meadow and build with a friend.

![The explorer overlooks Fernwake Bay, its twin falls and the longnecks in the lagoon](docs/fernwake-bay.png)

| Meet Pip at Otter Pier | Ride past the longnecks | Arrive at the far dock |
| --- | --- | --- |
| ![Pip, the otter ferryman](docs/otter-pier.png) | ![Crossing the bay](docs/crossing.png) | ![The default explorer](docs/explorer.png) |

These screenshots are from the Mac build of version 0.1.0. See the [original concept paintings](concepts/README.md) for the wider world we have in mind.

## Play

Open `Builds/Kiteport.app` in Finder. If you just cloned the repository, [build the app first](#build-from-source). A local game starts immediately. The app limits rendering to 30 frames per second while active and 10 in the background. Close Unity while playing to reduce load.

| Control | Action |
| --- | --- |
| W A S D • Shift • Space | Move, run and jump |
| Drag mouse or use arrow keys • scroll | Look around and zoom |
| E | Talk to the ferryman or board |
| J | Open the journal and choose a landmark to track |
| H | Go to Hearth Meadow |
| B | Enter or exit build mode |
| 1–5 • R • F | Choose an item, turn it and place it in front of you |
| Backspace | Remove an item under the build preview |
| M | Host or join a local game |
| Tab | Hide or show the interface |
| Esc | Close a panel or open the menu for controls, sound and return to the overlook |

Building is available in Hearth Meadow and the Wildwood Frontier. Face the spot where you want to put a bench, lantern, flower pot, fence or boardwalk. Use a right drag to turn the camera while building. The green preview marks a free spot. The shoreline, falls and village are protected. The prototype supports 128 placed items. Terrain excavation is not implemented.

Landmark stamps and your own plot changes save on the Mac in `~/Library/Application Support/Kiteport/Kiteport/fernwake-01.json`. A new visit starts at the overlook.

## Bring a friend

On a trusted home network, one player opens **M → Host on local network**. A second player on the same game version opens **M**, enters the host's local IPv4 address and selects **Join**. The default port is UDP 7777. The host needs to allow the game to receive local connections. Use **M → Leave session** to disconnect.

The host keeps the shared building save. Guests can place and remove pieces in that world. Leaving restores the guest's own plot. Player movement and placed objects are shared. The ferry ride, wildlife animations, clock and journal run locally. Sessions end when the host quits. There is no account service, authentication or public server. Keep this prototype on a trusted LAN.

## Build from source

Install Git LFS and the Apple silicon version of Unity 6000.7.1f1 with macOS build support. The repository includes the character model and palette, so Blender is optional.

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

The test uses a temporary save and two local network peers in one process. It checks rendering, movement, ferry trips, building, save data and multiplayer edits. The log lists the folder containing screenshots and ends the test with `BAY CHECKS COMPLETE` on success. Testing across two devices still requires a separate LAN session.

## Project layout

This folder is the Unity project root. Add it to Unity Hub, open `Assets/Scenes/FernwakeBay.unity` and press Play. The island appears in Play mode. The scene uses the Universal Render Pipeline.

- `Assets/Scripts/Fernwake.cs` controls movement, navigation, sunlight and the ferry. The other Fernwake files implement the interface, building, saves, sound and opt-in checks.
- `Assets/Scripts/BayIsland.cs`, `BayFlora.cs`, `BayTown.cs` and `BayMesh.cs` generate the landscape from a fixed seed. World space uses metres, with sea level at zero.
- `Assets/Scripts/BayNetwork.cs` handles direct sessions through Netcode for GameObjects. Online play starts only when a player chooses Host or Join.
- `Tools/Art/explorer.py` is the Blender source for the explorer in `Assets/Resources`. Git LFS tracks FBX, Blend and WAV files.
