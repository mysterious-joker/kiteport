# A bell without a clock · Kiteport 0.7

Open `Builds/0.7.1/Kiteport.app` on an Apple silicon Mac. The previous app remains in its own folder. Both versions share one adventure. Once 0.7 has written a save, use this version to play. An older build cannot preserve new fields on write.

[21 places in English and 简体中文](routes-07.md) · [Vey’s winter guide](ice-07.md) · [Starling Motor Club](starling-07.md) · [Character notes](veil-07.md)

## 0.7.1 · Blossom River / 花溪

The 120 m stone causeway crosses two terrain grids. The near bank had a raised shelf that extended above the deck and lifted the wheels. Both grids now follow the same bridge dimensions. If no driving history is available, **U** checks for a safe place on this span before trying the highway.

| About 127 m from the tide gauge | Toward Fernwake Bay |
|---|---|
| ![Jeep parked on the repaired deck](next/BlossomDeck.png) | ![The north landing](next/BlossomApproach.png) |

The 0.7.1 Mac player passed 546 scripted checks in a Chinese-start run. All 8,177 deck samples at 25 cm longitudinal and 50 cm lateral intervals found a level surface. Foot travel and the Jeep, McLaren and Rolls-Royce passed in both directions. Recovery moved the Jeep from (65, −123) to (65, −133) and the side rail stopped a separate run. The performance comparison below describes 0.7.0.

## Three places to try

**19 Winterglass.** Ask Vey about her brother at the throne. The original investigation still checks evidence from the lake west of town. Listen to what she says if you visited the glacier or the northern lake earlier. The portrait comparison uses the actual character geometry with the camera 1.14 m from each face, 43° vertical field of view and the same winter lighting. The images are captured in the packaged player.

| 0.6.0 | 0.7.0 |
|---|---|
| ![Vey front, previous](next/oldFace0.png) | ![Vey front, now](next/Face0.png) |
| ![Three-quarter, previous](next/oldFace45.png) | ![Three-quarter, now](next/Face45.png) |
| ![Profile, previous](next/oldFace85.png) | ![Profile, now](next/Face85.png) |
| ![Speaking pose](next/VeySpeaking.png) | ![Conversation in Chinese](next/VeyCN.png) |

**16 Port Meridian.** The green kiosk outside Solana pays 75 coins for a drive through the waterfront district to a rooftop stop. The first BMW costs 80 coins. A new adventure has 42. The showcase fleet includes a long-wheelbase Maybach with a separate rear cabin view. You can buy a fourth car without overwriting an assigned key. The full price list, turns and test-drive controls are in the [club guide](starling-07.md).

| North crossing | Starling canal |
|---|---|
| ![Causeway](next/CoastBridge.png) | ![Lighthouse](next/CoastCanal.png) |
| ![Showroom](next/StarlingStreet.png) | ![Maybach quote](next/NocturneCN.png) |

**20 Bellflower Glacier and 21 Lake of Borrowed Stars.** Work by ear or use the frost on the recording cylinder. Take the sled down or climb through the fissure and investigate the old chart first. Earlier choices in Rowanweald and Saffron Court can supply alternate ways to operate the instruments. The route stays open on foot. The stag, spring, market and refuge are unnumbered discoveries.

| Glacier camp | Finding the observatory |
|---|---|
| ![Arch](next/BellflowerArch.png) | ![Fissure](next/Fissure.png) |

## The first hour

On the bridge in **01 Aurelia**, look left for the amber. Try **E**. When the stone settles, go back a few steps to listen by the parapet. The bridge still responds to an echo after the free five minutes end.

| Reading the first stone | Listening to the past |
|---|---|
| ![Pickup](next/Pickup.png) | ![Engraving](next/FirstStone.png) |
| ![Personal journal](next/NotebookCN.png) | ![Aurelia map](next/TownChart.png) |

- **L** keeps dated personal notes in the order events occurred. Filter by subject or read from the beginning. Each current lead has optional hints. Earlier saves use an undated history for the evidence they still contain. Open **Field notes & films → Memories** to replay the opening.
- **J** has no readable pages before the first stone. It opens the recovered engravings. Turn the first fragment in the light. The order of discovery can differ from the five-chapter reading order.
- **M** offers 21 destinations and a separate local map of Aurelia. The numbers follow the [story route](routes-07.md). The numerical IDs used for persistence have stayed separate. Check marks require evidence or a decision. The ten stones and the 21 leads meet at the homecoming. A late-stage save already past that point can finish without going back.
- Press **F2** or the backtick key in gameplay, a conversation or a film. One save serves both languages. **Esc → Controls & Help** includes movement, camera, car, spell and swimming controls.

**Health and Spirit.** A hard landing costs health. On exhaustion, The Echo of Home offers half health near the latest suitable ground or full recovery at home. A separate bell sounds for this event. Rest in your bedroom for half an in-game hour, eat an apple or a star pear from the bag, or follow a creature to a hidden recovery spot. Ground recovery allows a basic spell without a purchase.

Each first recovery of a genuine piece refills Spirit and refreshes five active minutes. While that timer runs, learned magic is free. Menus, conversations, rest, replay and pickup shots pause the timer. The ability list stays tied to actual discoveries. Hold **G** to preview your local spell. Release it to cast or use **Esc** to cancel. Over open water, Frostpath can form a platform and three connecting steps. Look for the thaw warning. Sprint flight costs more than a level cruise and exhaustion changes thrust into a controllable descent.

## Coverage of this build

Two passes of the packaged game each logged **535 successful checks**, zero failures and zero missing strings along the exercised routes. One used the real-time film mode and the other started in Simplified Chinese. A separate scene reset check passed on a temporary slot. The SHA-256 checksum of the live adventure matched before and after the tests.

The 108-second prologue was played at normal speed. Both runs sampled the world camera for terrain penetration. No sample was below the terrain and the near-obstacle probe before the last descent reported no obstruction. Nine seconds of the game mix measured 0.094 peak, 0.026 RMS. This confirms output and headroom in that interval. Audio taste and the full dynamic range still need a listening pass.

The checks use movement and interaction functions, isolated temporary saves and scripted navigation. Tests stage individual encounters and advance some timers directly. The opening, first flight lesson and late reverse angle also have a real-time pass. This is automated playtesting. Keyboard feel, the mood of the score and long-session comfort still need a human playtest.

| Area | What was exercised |
|---|---|
| Character and stairs | Vey speaking, turning, smiling and looking up. The same rig under warm interior light. Walk and run both directions on the long eastern climb, side joins, two upper terraces, jumping, flight landing and reloading on the seventh flight. The stair collider remains resident when visual details unload. |
| Petalfall · 落樱乡 | Planted and raised paw probes on Yoru’s route over the bridge, garden, porch and steps. Idle poses include washing, stretching and sleeping. Look for the guide after 20:00. |
| City | 1.46 km continuous McLaren run with controlled steering, throttle and braking. Both bridges to the rooftop, 550 clearance probes, 577 samples each running and flying. Entering the glass dealership, looking out, overnight light, wet streets, hotel lift and street return. |
| Cars and money | All 14 loan cars, cabin toggles, insufficient funds, cancellation, single charge, fourth-car storage, switching keys, saving, reloading, loan expiry and water recovery. Jeep hill climbing, shallow crossings, deep-water swimming, resummoning and the Jade Oasis cliff. |
| Snow | Both puzzle orders, wrong alignment, switching languages, alternate spell solutions, sled ride, waterfall, spring and return tunnel. |
| Home and story | Two bedroom–watchmaker round trips, evidence before dialogue, all 21 action flags, ten pages, late clock test, manual page turn, assembly above the lake, farewell save and the returnable departure. |
| Save and recovery | Version 2 and 3 test adventures with flight, initial car assignments and byte-for-byte archives. A fresh adventure, reload in another language, duplicate and refreshed pickup timers, menu and reading pauses, a controlled glide at zero Spirit, small and severe drops, two recoveries, fruit, reef rescue, resting, canceling reset and a full reset through scene reload. |

## Matched performance check

Apple silicon Mac, Metal, 1152 × 648, one job worker, 30 fps target. The baseline was built from the previous playable source at `f541dfe` plus the same camera and timing harness (local test label 0.6.19). Each row has two passes. Each pass uses 12 settling frames followed by 120 measured frames. These paths position the player and camera along matching coordinates. The separate 1.46 km driving check uses the car controller. The four routes cross detail boundaries. The benchmark excludes the screenshot writes.

| View | Prior median / p95 (ms) | New median / p95 (ms) | Prior worst (ms) | New worst (ms) |
|---|---|---|---:|---:|
| Coastal boulevard | 33.4 / 35.5 · 33.4 / 35.4 | 33.4 / 35.8 · 33.3 / 35.1 | 71.0 | 69.5 |
| City aerial | 33.4 / 35.2 · 33.4 / 35.3 | 33.4 / 35.0 · 33.4 / 35.4 | 83.9 | 45.0 |
| Winterglass main street | 33.4 / 35.7 · 33.4 / 35.4 | 33.4 / 35.0 · 33.4 / 34.5 | 61.4 | 53.6 |
| Snowfields aerial | 33.4 / 35.8 · 33.3 / 35.4 | 33.4 / 34.6 · 33.3 / 34.8 | 47.7 | 55.0 |

| Memory measure | Previous | New |
|---|---:|---:|
| Unity allocated at end of first and second circuits | 592 / 592 MiB | 623 / 623 MiB |
| Maximum resident set reported by macOS | 603.4 MiB | 849.3 MiB |
| Peak memory footprint reported by macOS | 1,359.0 MiB | 1,348.8 MiB |

The frame cap hides rendering headroom. There were individual hitches, particularly during the first coastal pass. The repeated routes showed flat end-of-pass Unity allocations. Peak resident memory rose significantly. The operating system reports footprint separately from residency. Two short circuits cannot establish long-term memory behavior. No scene loads occur on these routes. The refuge needed its own visibility group after a test camera found that combining it with the market hid the interior.

## Still in progress

- Vey and the speaking cast use stylized faces, with written dialogue and procedural acting. There is no recorded Vey voice. Background crowds and some creatures still have simpler rigs. The name “手柄人” could not be matched to a unique object.
- Detail is concentrated along the new drive. The showroom, six ground-floor storefronts and existing hotel visit are playable. Private villas and most upper floors are scenery. The cars use original silhouettes and synthesized engine sounds. Several share body and cabin components.
- The opening uses real-time effects and in-world shots. The ten stones share an origin, each has its own course and contact point, and selected descents get close shots. Geological eras still use a montage. The same ridge does not continuously erode into Aurelia. Regional pickup effects share an animation and vary by engraving, color and position. There is no unique custom-directed sequence in every region.
- Powers are contextual. Tide Breathing affects movement in a world where swimming was already unlimited. Some skills mainly open a specific interaction. The journal covers authored milestones, not every incidental line. Most secondary destinations have a short discovery. The sled follows a fixed track. The stag pauses at authored points. The refuge is an open shelter. The existing first-planet ending remains the boundary.
- Test coverage is sampled. The language gap count is for exercised UI paths. Unseen sign variants, weather combinations, window sizes and movement paths could still expose issues. The matching performance runs do not quantify a hitch at each doorway.



### Repeating the checks

Run each player separately from the project directory on macOS. The harness chooses its own temporary profile before reading a save. The dedicated scene restart test refuses to delete anything outside the disposable profile path.

```sh
game=Builds/0.7.1/Kiteport.app/Contents/MacOS/Kiteport
"$game" -bayCheck -bayCN -job-worker-count 1 -logFile "$PWD/Logs/Final7.log"
"$game" -bayCheck -bayReel -job-worker-count 1 -logFile "$PWD/Logs/Reel7.log"
"$game" -bayCheck -bayRestart -bayCN -job-worker-count 1 -logFile "$PWD/Logs/Restart7.log"
/usr/bin/time -l "$game" -bayCheck -bayPerf -bayTraverse -job-worker-count 1 -screen-fullscreen 0 -screen-width 1152 -screen-height 648 -logFile "$PWD/Logs/After7.log"
```
