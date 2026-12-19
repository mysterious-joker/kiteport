# The Thirteenth Chime · Kiteport 0.6.0

This chapter begins outdoors on Aurelia’s bridge. Follow the lane to the square, find the watchmaker in Fine Time and ask him about the tower. If you have already learned to fly, press **T** to take off or open **L → Memories** to revisit the lesson. The atlas has 19 stops, including Aurelia, Rowanweald and Saffron Court. If you already have the first six leaves, use **J** to track Seven Wells or Neon Mile. Kos trades in the central aisle of the bazaar. Dr Sen works at night.

![The approach to Aurelia](aurelia/bridge.png)

## Language and saves

Choose **English** or **简体中文** at the title screen or in settings. **F2** or the backtick key switches during a conversation, a book page or a movie. On Macs that use F2 for brightness, use **fn + F2**. The text, atlas, signs, dialogue and subtitles change in place. The stone inscriptions keep their original forms. Press **G** at a readable seal to use the echo.

The language preference lives outside the adventure save. The first write after opening a valid older save preserves the original bytes in `fernwake-01.json.pre-0.6`. Close older versions before playing. The shared save remembers story progress and training. A normal session starts at the bridge, so plan to travel back to your previous location. There is a separate snapshot before departure. Continue returns to the last night.

| Vey at Winterglass | The same conversation in Chinese |
| --- | --- |
| ![Vey at the ice throne](aurelia/vey.png) | ![薇雅公主与冰镜湖](aurelia/vey-cn.png) |

## What to try

- **Aurelia.** Sleep at home, open the journal in the study or examine the shelf. Each recovered leaf adds a keepsake. Look for bread deliveries around dawn, children in the afternoon and lights over the lake in the evening. The watchmaker's early repair pays four coins once. Keep the discrepancy in mind.
- **Sporelight.** Each vent offers a different observation. Tavi asks for a diagnosis before giving up a page. Use **L → Voyage → Evidence & optional hints** to separate facts, theories and open questions. Hints advance at your request. **J** opens the stone book separately.
- **The Wind Has No Direction.** The watchmaker, herbalist or fisherman can start the investigation. Bring the first five pages to Jian. Experiment with the carving beside the bell bridge, observe the falling water and explain what changed. The leaf lesson leads into wingless flight training.
- **Winterglass.** After the bargains at Seven Wells and Port Meridian, talk to Vey. Examine the tracks with **E** and listen to the ice with **G** in either order. A mistaken explanation leaves the case open. The decision changes what you see and hear on a return visit.
- **Rowanweald and Saffron Court.** Investigate the graft keeper's orchard and the astronomer's water clock. Each has a local dispute, evidence you can find before meeting its keeper, and a decision that persists across visits.
- **Homecoming.** With ten leaves, take the book home. Return to Oren, follow the clock investigation and explore the royal passage. You control the last page turn. The lakeside gathering leads to *One Last Night at Home* / *在家乡的最后一个夜晚*. Visit neighbors and Marmalade at your own pace. Choose when to leave at the bed. The chapter ends at the view of Neral.

## Doorways and travel

| Area | Playable spaces and coverage |
| --- | --- |
| Aurelia | Home with bedroom, study, collection and open garage. Bakery, Fine Time, florist, bookseller, café, library, Star House, chapel, tower and castle passage. The inner passage opens with the story. The timed walk covers the bedroom, street and shop. The royal passage was walked separately. |
| Fernwake and Cedar Springs | Walked to the service points and back in Sunloaf, Wildflower, Tidepool Books, Juniper Tea, Oak & Brass, Seaglass House, Woodland Cottage, Bay Museum and Cedar Springs Inn. Checked trading, rest, closing hours and furniture. |
| Port Meridian | Two shop doors under the towers, each walked both ways twice. Walked from Neon Mile to the Maris lobby, rode the lift up 88 metres to the lab and back, then walked out. Also ordered coffee at Canna. Other tower floors are largely exterior scenery. |
| Winterglass | Walked into all 14 lodges, checked bed access and walked back to the village. The lodges share layouts. |
| Other stops | Entered six Sporelight houses, the pyramid, both new halls and En’s tea house. Tested the canal bridge, the Court bell route and the tea correspondence. |

| Fine Time looking out to the street | Saffron Court |
| --- | --- |
| ![Looking back across the lane](aurelia/shop.png) | ![Inside the water astronomer's hall](aurelia/saffron.png) |

In the converted rooms the street and the floor share world coordinates. Door leaves move and the player crosses on foot. Nearby furniture and shop detail activate ahead of the doorway and stay active farther away on departure. Structural collision stays in place. Disabling visual detail saves rendering work but retains mesh memory. Atlas travel and ferries remain intentional transfers.

**1** calls the saloon with revised grille and trim, **2** the papaya hybrid and **3** the Ridgeback. The checks cover steering and braking, causeway rails, a 37° saloon test slope, a 54° Ridgeback slope, reversing off the Jade Oasis shoulder and **U** recovery. Driving the Ridgeback through shallow surf kept the vehicle. Deeper water started swimming, followed by a successful summon on dry sand. This was a shared-system test. Every combination of car, slope and water depth has yet to be tried.

![Papaya hybrid](aurelia/papaya.png)

## What was measured

The packaged Apple silicon Unity player completed [439 scripted assertions](aurelia/checks.txt) with an isolated save. These tests stage the player near sites and exercise movement, choices, interactions and save code. They cover fresh story gates, a legacy flight save, all ten Chinese pages, language changes during a film and Vey's decision, alternate evidence orders, a saved current direction, both power choices, delayed departure and a reload across languages. The translation report logged 903 active entries and zero missing keys on this route. The local gallery contains gameplay captures, including a staged warm chapel lighting test for Vey. A [second pass](aurelia/reel.txt) passed 439 checks and played the 108-second opening, 18-second lesson and 22-second reverse angle in real time. The fresh opening settled behind the explorer on the bridge, with the clasp unclaimed. No camera samples were underground or near an obstruction in the opening test. A nine-second extract of the game audio from the opening measured 0.094 peak and 0.026 RMS on a linear scale.

[Timing samples and process peaks](aurelia/timing.txt) were recorded sequentially on the same Apple M4 Pro, Metal, 1152 × 648, 30 fps cap, one Unity worker. Baseline was commit `84ee064` (0.5.1 with measurement code, build label 0.5.19). Both builds performed three circuits of Fernwake, Port Meridian, the Court and Winterglass. At each site we discarded 14 warm-up frames and sampled 60 turning frames. Travel between sites is excluded. The comparison uses a matched run without the Aurelia walks. A separate run with two walks peaked at 843.8 MiB resident and a 1,405.5 MiB memory footprint.

| Measurement | Previous build | 0.6.0 |
| --- | ---: | ---: |
| Median by site and pass | 33.3–33.4 ms | 33.3–33.5 ms |
| 95th percentile by site and pass | 34.0–37.5 ms | 34.3–36.7 ms |
| Slowest sampled frame on shared circuit | 92.0 ms | 66.9 ms |
| Unity allocated at end of circuit | 554 MiB | 608 MiB |
| Peak resident memory | 790.3 MiB | 812.3 MiB |
| macOS peak memory footprint | 1,312.9 MiB | 1,453.1 MiB |

The bedroom → shopping lane → Fine Time → bedroom trip ran twice in real time with the same watchmaker, continuous ground contact checks and no change to recovered pages. The old build lacks this route.

| Walk | Frames | Median | 95th percentile | Slowest frame | End allocation |
| --- | ---: | ---: | ---: | ---: | ---: |
| First | 938 | 33.4 ms | 35.6 ms | 59.3 ms | 602 MiB |
| Second | 942 | 33.4 ms | 35.1 ms | 49.4 ms | 602 MiB |

The frame cap hides available performance above 30 fps. There were occasional slow frames. Two laps give limited evidence about long sessions. The clearest cost of this update is roughly 54 MiB more settled Unity allocation.

## Remaining work

- Review every dialogue permutation with bilingual players at more resolutions. The automated coverage cannot detect awkward phrasing, all overflows or untranslated labels outside the route. Native keyboard, trackpad and preference persistence across a manual relaunch still need hands-on checks.
- Vey, the principal cast and neighbors use stylized procedural meshes, shared animation and expression poses. Her warm portrait uses a staged placement. Cloth movement, fingers, facial motion, background residents and much of the older wildlife still need individual work.
- The two new regions are compact. Most towers, private buildings, stadium and yachts remain scenery. The garage is open, the shelf populates automatically and the lake celebrations are scripted. Fully movable exhibits, a seasonal calendar, deeper resident schedules and more varied room plans remain open.
- Recheck high-speed approaches, window views, lighting and acoustics, companion continuity and rapid door reversals over longer sessions. Distant detail still occupies memory. Profile before expanding the number of interiors.
- The checks simulate choices and sample the timing of the bell, assembly and launch sequences. A complete uninterrupted human playthrough, subjective audio and pacing review, and independent puzzle testing in both languages remain outstanding. The coalition's contributions are scripted into construction. Free space exploration falls outside this chapter.
