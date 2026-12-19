# Kiteport · Fernwake Bay

A small playable prototype for macOS. The explorer starts on the high trail above the lagoon. Follow it downhill, talk to Pip on the timber pier, and catch the ferry. Visiting all four landmarks fills the field journal.

## Play

Open `Builds/Kiteport.app` in Finder. A local game starts immediately. The app limits rendering to 30 frames per second while active and 10 in the background. Close Unity while playing to reduce load.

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

## Develop

This folder is the Unity project root. Open it with Unity 6000.7.1f1 for Apple Silicon, then open `Assets/Scenes/FernwakeBay.unity` and press Play. The generated island appears in Play mode. The scene uses the Universal Render Pipeline. Run `./Tools/build-mac.sh` with the Editor closed for a low-priority build, or use **Kiteport → Build for Mac** in the Editor.

- `Assets/Scripts/Fernwake.cs` controls movement, navigation, sunlight and the ferry. The other Fernwake files implement the interface, building, saves, sound and opt-in checks.
- `Assets/Scripts/BayIsland.cs`, `BayFlora.cs`, `BayTown.cs` and `BayMesh.cs` generate the landscape from a fixed seed. World space uses metres, with sea level at zero.
- `Assets/Scripts/BayNetwork.cs` handles direct sessions through Netcode for GameObjects. Online play starts only when a player chooses Host or Join.
- `Tools/Art/explorer.py` is the Blender source for the explorer in `Assets/Resources`. Git LFS tracks FBX, Blend and WAV files.
- [Concept art and direction](concepts/README.md) cover the longer-term ideas and the original character reference.
