# Kiteport 0.5.0 • A maple leaf

An Apple silicon development build. The setting, ten recoverable leaves, both choices at the observatory, local building and previously earned abilities carry over. The planetary story still fits a short playthrough. The map still covers 4,048 metres per side. This iteration adds density and improves movement inside that footprint.

## 0.5.1 • Jade Oasis vehicle recovery

Stop and press **U** or choose **Recover car** in the pause menu. Recovery uses the same vehicle and keeps your active objective. It checks recent dry ground, nearby road lanes and local terrain for tyre support, room to pull away and a safe door. No suitable spot means the vehicle stays put. Use **J → Visit nearby stop** or **M → Travel** to leave the area.

A sideways crawl used to pass the slope test on steep rock when vertical displacement per frame was tiny. The car now checks the grade across the terrain and distinguishes a small lip from an extended wall. The version 0.5.1 player passed 337 scripted checks on an isolated save. The test located a cliff matching the reported distance and elevation near Seven Wells, checked driving into and reversing off the shoulder, then simulated a stranded car. It returned to the highway with its objective intact. A separate test checked that a recovery point near a barrier was rejected. The starting point was inferred from the HUD.

## Where to begin

- If you already have flight, press **L → Memories** to watch Jian's lesson. You return to the place you opened the journal. For a new pupil, Jian starts the lesson on the bridge and hands over control in a hover. Use **W + Space** to reach the first ring.
- Try **1**, **2**, then **3** on clear ground. Brake with **Space** before switching. Park the silver hybrid with **E** and watch its door when there's enough clearance. Take the Ridgeback onto the beach and drive into the surf. Call the car back on dry land.
- Travel west along Neon Mile to the Maris Hotel. Walk in, ride up to 22 and compare the two instruments. Visit Canna next door. Find the volleyball court north of the wheel.
- After dark, visit the first gates in Petalfall. Follow the five-tailed guide. Look for the same seal upstairs in the sky.
- Journal entries, including **Bearings → Collected rubbings**, use the current save. The original stone leaves remain on **J**. The last memory only unlocks once the binding is whole. **Esc** or **Space** skips a scene.

## Scope and remaining work

| Area | In this build | Still open |
| --- | --- | --- |
| Ground and shores | Four triangulated strips join Fernwake's 0.8 m grid to the 4.6 m continental grid. Colour and shallow-water depth blend at the boundary. Meridian boulevard collision faces now share short edges. | No original defect screenshot or coordinates were available. More hand inspection of small coves, road ends, far terrain, cliff seams and object placement is warranted. |
| Flight | Wingless launch, a folded light seal, tapered trails, banking, cloth and hair motion, camera response, hover, fast travel under player control, collision substeps, descent and water transitions. | More varied takeoff and landing choreography, cloud response and human tuning of camera comfort. |
| Cars and handling | Midnight saloon, silver hybrid with an opening door and active aero, bronze Ridgeback with raised clearance, all-terrain tyres, roof gear and a slope gauge. Different speed, sound and steering profiles, chassis pitch, roll, tyre deflection, braking slip and an automatic swim handoff. | Original stylized interpretations. Handling uses sampled ground contact and a kinematic steering model. A full tyre simulation, manual sensitivity control, recorded engines, richer cabins and parking across restarts are pending. |
| Meridian | Two walk-in businesses, staffed counters, a two-stop lift, an instrument room, sea terrace, shop purchases, reflective street detail, beachfront recreation and a five-return rally reward. | Much of the grid and most towers remain exterior scenery. More districts, through traffic, garages, occupied penthouses, offices, nightclubs and varied everyday schedules remain to be built. |
| Court and Petalfall | A rain registry, market, regent, practice circle, maple and bridge, a tea correspondence, eight accessible timber houses with paper screens, sliding doors and furnishings. | More unique household activities, hierarchical Court districts, vaults, temples, commerce, political relationships and motion for attendants. |
| People | Eight main speakers have distinct faces, clothing and gestures. Closer portraits, blinking, breathing and additional residents at the registry, palace and teahouse. | Background crowds and several merchants still use simpler models. Improve expressions, animation, naturalism, staffing, schedules and differences between residents. |
| Creatures | A nocturnal guide waits for the traveller, with a route from the gates to the tea room. Hornbacks graze and chew. Dinosaur steps respond to travel. | No complete taxonomy or ecology overhaul. Hunting, sleep, weather shelter, companions, supernatural enemies and richer marine and alien behaviours are future work. |
| Narrative and cinematics | A 108-second real-time opening, 18-second maple lesson and 22-second concluding memory with skip, replay, original synthesized music and in-world clues. Both choices retain the prior ending scenes. | The formation of the continents is a procedural globe effect. The civilization montage uses views of the playable locations. Individual buildings do not grow through the eras. Further animation, voice performances, recorded instruments, film finishing and the off-world voyage remain open. |
| Handbook and presentation | A separate journal with a three-dimensional cover, six sections, story-dependent observations, rubbings and replay controls. The stone book retains its diagrams, page choices and translation logic. | Journal navigation uses a short wipe. Full physical leaf simulation, illustrated profiles, an expanded bestiary, achievements and a unified redesign of all menus are pending. |
| Environment | Boot and tyre marks on suitable terrain, fading wet steps, flight wind and foliage response, occasional night streaks and a change after the last page. | More natural plant distribution and surface detail, storm reactions, wet clothing, regional soundscapes, crowd routines and story-driven ecosystem changes. |

## Verification on the development Mac

The packaged player ran with one Unity job worker, capped at 30 fps and using a disposable save. The release candidate completed **325 automated checks** with `-bayCheck`. The build script locally signed the app. Strict deep signature verification passed.

- Actual terrain mesh comparisons found four strips with 2,160 upward-facing triangles and no unmatched edge vertices. There were no misses among 8,988 downwards probes beside tile boundaries. These sample the terrain layer and can also hit road decks. They cannot establish that every point in the world is correct.
- Walked and flew across opposite joins. Drove over the transition mesh off the asphalt, along inter-region roads and through the ice wall. Tested braking, reversing from a thin barrier, steering response, the parked door, cockpit views, shallow surf, deep water recovery and recall. The 37° and 54° climbs use controlled slopes in the test scene.
- Ran the ten-leaf story, both endings, flight rings, ascent to the 397 m observatory, a water launch and landing, Maris lift and lab, coffee purchase, beach rally, night guide, sliding entrance and tea correspondence. An older-format test save retained six leaves, flight, coins, the in-game date and a placed object. Two writes preserved the initial backup byte for byte.
- A separate `-bayReel` pass played the three timelines at normal speed, including the start from a fresh save. A nine-second Unity audio sample from the opening was reviewed. The last pass stepped through the timelines and checked selected frames again after camera and movement adjustments. Captures in the [README](../README.md) come from the player.
- This was scripted play with in-game screenshots and a short audio review. Keyboard feel, long-session thermals, all resolutions, every collision, every interaction permutation and sustained frame rate still need human playtesting. The player's actual save was left out of testing.

A valid existing save gets a one-time sibling backup named `fernwake-01.json.pre-0.5` on the first write. Keep older versions closed during play because they share the live save. See the [story bible](world-history.md) only after finishing the story.
