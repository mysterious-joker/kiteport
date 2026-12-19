# Zilora · Walking the old roads

In the Mac review folder open **Passages.html** for six 0.7.1 and 0.8.0 comparisons, six new interiors or details, and four continuous routes. The images come from the packaged game. These checks use movement vectors supplied to the game controller by a script. A person has yet to repeat this tour with the keyboard.

## The two passes

The throne seat in Winterglass is at (620, 32, 1305.3). Vey stands at (624, 32, 1287), closer to the nave door. Those two starting points explain the different distances. All distances below are horizontal map metres.

| Route | 0.7.1 | 0.8.0 |
| --- | ---: | ---: |
| Vey to horn | 257 | 590 |
| Vey to chart | 203 | 382 |
| Throne seat to horn | 249 | 589 |
| Throne seat to chart | 185 | 370 |
| Horn to chart | 297 | 905 |

Walk south through the nave, turn east, follow the ropes over the saddle, then turn north to the tent. The horn moved from (823, 70, 1450) to (1191, 118, 1450). Set the west and east vanes to three and two, respectively, then play the cylinder. The sled route starts at the runners west of the tent. Keep following the cut in the ridge downhill. Walk southwest from the dismount past the refuge to the shore fissure. The chart moved from (526, 22, 1465) to (286, 22, 1465). Two quarter turns from the untouched position put the kite's eyes above its tail. Follow the passage west out of the observatory to reach the spring.

The three animated copies of the stag and their gait loop have been removed. A living stag still needs help at the snare. Rescuing it takes the animal to the same spring. The lake has a supported oculus, twelve active sounding positions and one gap. The sight through the gap turns on after the recorded sequence ends. The ice shader uses a view-dependent sky reflection. It does not mirror every nearby object.

The first run found a sled collision beside trees. A subsequent full walk also hit the edge of the highway cutting near (943, 1247). Clearing the run and moving the trail north at the saddle restored both routes. In Mac run C the controller traversed all 80 outbound points and 81 return points between the nave at (620, 32, 1287) and the horn. This took 183 simulated seconds each way over 725 metres. A separate walk up and down the runners' trail took 222 seconds each way over about 871 metres. The sled dismounted at (348.94, 32.04, 1453). The walk from there into the observatory took another 30 simulated seconds over 119 metres. These figures exclude conversations and puzzle time.

The winter trial also attempted the lake first, switched language mid-alignment, tested the return tunnel and spring, followed the stag and reconciled a saved vane with the chart. The second puzzle order used the optional spells. The walking trials used the ordinary movement controller. The smaller puzzle and spring checks used seeded character positions and some direct controller steps.

## Sun Kings’ Road

The royal pyramid has a 192-metre base, 72 courses and a height of 124.8 metres above the surrounding plateau. Raised joints and patches of casing concentrate on the face a player approaches. The shaft at x = 620 drops 22 metres over a horizontal run of 55. Continuous sloping collision supports 100 visible treads. Walk north from the stalls. Look back up the passage after passing below sea level. Continue to the pillared landing. The western rooms lead to the family niches, the east rooms to the lockup and the north aisle to the sarcophagus. The guards' way runs south at x = 610 and opens with leaf two.

The roof, floor, dry-volume check, camera clearance and water shaders share the excavation. Run C crossed sea level at the stair, reached floor height −14.96 without swimming, and reached the western cache. A return test exposed a jamb in front of the guard ramp at z = 568.32. The jamb was moved east. Run D then climbed the passage and emerged into daylight at (610, 7.04, 493.92). The main processional film follows the entrance. The separate family gallery image comes from run D and includes the revised layered cases.

Original procedural masonry, coffins and furnishings were drawn for this fictional complex. The relationship between monument and satellite structures takes cues from [Egypt’s Ministry of Tourism and Antiquities](https://egymonuments.gov.eg/en/monuments/the-great-pyramid). [Smarthistory's illustrated account](https://smarthistory.org/pyramid-of-khufu/) informed the treatment of the casing and internal passages. [Petrie's survey of Giza](https://gizamedia.rc.fas.harvard.edu/images/MFA-images/Giza/GizaImage/full/library/petrie_gizeh.pdf#page=21) was a reference for the use of measured sections. No images or survey plates were imported into the game. The south entrance, lockup, family niches and return ramp belong to Zilora.

## Pearl Sanctuary

The original 18 residential shells now have an inner and outer surface, paired openings, windows, an upper gallery and a central light well. Two additional shells house Iru and the repair workshop. From the south at x = −490, swim north at approximately y = −22. Turn at the hanging lamps to look back through the street door. Swim out of the opposite arch or move beneath the middle of the room and surface through the roof. The camera and player remain in the avenue's coordinate system throughout.

Run C entered at z = 181, turned inside and swam out past z = 205. A separate ascent check left Iru's home through the upper gallery and roof. All three currents have controller checks. Run D repeated the ascent at z = 194.6 and reached y = −5.95. In pass F the pilot moved out of the through channel. The camera contracts near her and now sees the south arch on the return turn. The review includes this new swim and the two new interior frames. Only the pilot's shell has this level of recorded entrance and exit testing. The new architecture still shares a repertoire of shapes. Richer household routines, responsive shutters, fish avoidance at every opening and individual decoration throughout the district remain open.

## Saves, evidence and limits

Legacy safe ground in the lake footprint moves 240 metres west. Old high-camp points move 368 metres east and 48 metres up. The pyramid projects eligible old points onto the descending path outside its obstacles. Other changed ground in the northern pass gets the new terrain height. These adjustments run through the legacy import path. Exact remapping at every edge of the old terrain, with every possible save position, remains unverified.

The walking, tomb and coast review uses run C's 1152 × 648 frames, with the later corrections described above, and the 0.7.1 atlas and trial cameras. The glacial and chart cameras follow their moved subjects. The paired tomb views use the same running input from the same door, with a different final position because of the excavation. The four videos sample consecutive views at different movement strides, play at 18 frames per second, omit audio and do not measure rendering performance. Coast follows all 577 route points on foot. The other films cover the main descent, a swim through Iru's home, and the nave, saddle, sled and instrument. They do not establish that a first-time player can find each turn unaided.

These scenes retain stylized procedural art. The pyramid still needs individualized erosion on distant faces, a stronger lighting and sound pass and more detailed burials. The winter settlements need more varied daily activity, stronger wind response in the flowers and closer inspection of distant mesh transitions in flight. Manual testing in changing weather and repeated loading at path edges remains outstanding.

The separate keyboard check used scripted Unity keyboard events with staged arrivals. It replayed the seal with G and E, entered 2 → 3 → 1 and restored the dry checkpoint at (620, −14.96, 578) on reload. It also reached the book in the pilot’s house, resolved Vey’s inquiry and completed both instruments. The scripts provide no evidence about which deduction a human would make unaided.

### Repeating a capture

Run the Mac player from the project folder with a single job worker. The test flag selects an isolated profile. The optional recording flag adds the route frame sequences. Omit the recording flag for the shorter set of movement checks. The log prints the temporary output folder beside `BAY ARTIFACTS`. Each recorded sequence starts at `0000.jpg`. When capturing again, exclude any old frames left over after the final new frame.

```sh
game=Builds/0.8.0/Zilora.app/Contents/MacOS/Zilora
"$game" -bayCheck -bayWalkFilm -job-worker-count 1 -screen-fullscreen 0 -screen-width 1152 -screen-height 648 -logFile "$PWD/Logs/PassageReview.log"
```
