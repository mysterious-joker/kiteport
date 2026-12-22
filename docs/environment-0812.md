# Neral 0.8.12 environment review

The playable Mac app is in `Builds/0.8.12/Neral.app`. Open `Builds/0.8.12/Review/index.html` locally. The gallery reads the supplied references from their original paths. The app has no dependency on the review folder or its pictures.

## What the evidence covers

* **Star House** has a hollow copper vault, an open meridian slit, an optical tube on a pivot, a rotating orrery and a climbable gallery. The original solid sphere intruded into the shop and the old roof blocked the view. Both old LensRoad runs ended inside. Review Entrance, Eyepiece, Gallery, East and the complete Sidereal walk. The optical instruments move as scenery. There is no new ability or puzzle.
* **The market lane and sky pools** are separate corrections. Inspect Alley and Counter for the wall fountain, Spring, Spill and ThirdWell for shaped water and the weir, and the recorded approaches for through travel.
* **The valley** can be judged from the ordinary approach, upper bridge, return path and flight. Elms shows the dwellings across both banks. The stills and the walk have different cameras. The fixed shots deliberately hide the player. The short clips use normal locomotion under scripted steering. Flight states can be set at the beginning of a leg.
* **The rising road and the lagoon** have continuous clips from intermediate 0.8.11 and updated stretches from the 0.8.12 candidate. The final 21 shorter approaches are matched to 0.8.10. A route result only checks the path taken. It does not certify the art, other sightlines or every branch of play.
* **Physical presence** remains active at Maris. In one candidate run a guest intercepted the test path at the middle of the lobby. Six expectations failed in sequence. Repetition succeeded before the correction. The release separates the guest paths along the two sides of the inlay, heading to the lounge and reception. Both locale checks still use the original straight walk and collision settings.

See the individual site notes in the review. Unfinished areas include grazing-light foliage and water, terrain away from the strongest approaches, variation in rooftops, regional activity and close contact animation. The Daybreak board transfer had a measured 69.5 mm gap on the intermediate build. The explorer and Vey rig assets are unchanged.

## Repeatable checks

Run these from the project root, one player at a time on the same Mac. The check switch isolates profile and locale before loading. Keep the versioned baseline available. The editor build script signs locally and uses a small job pool.

```sh
app="$PWD/Builds/0.8.12/Neral.app/Contents/MacOS/Neral"
survey_player() {
    run_name="$1"
    shift
    /usr/bin/time -l "$app" -bayCheck "$@" -screen-fullscreen 0 -screen-width 1152 -screen-height 648 -logFile "$PWD/Logs/$run_name.log" > "Logs/$run_name.console" 2>&1
}
survey_player RCN -bayCN
survey_player REN
survey_player RPresence -bayPresence
survey_player RSylvanPerf -shoreSheet "$PWD/Tools/Art/SylvanPerf.txt"
survey_player RTraverse -bayPerf -bayTraverse
survey_player RSceneAudit810 -shoreSheet "$PWD/Tools/Art/SceneAudit810.txt"
survey_player RSceneAudit810Blue -shoreSheet "$PWD/Tools/Art/SceneAudit810.txt" -blue
survey_player RRotunda -shoreSheet "$PWD/Tools/Art/Rotunda.txt" -shoreFilm
survey_player RRotundaBlue -shoreSheet "$PWD/Tools/Art/Rotunda.txt" -blue
survey_player RStarCircuit -shoreSheet "$PWD/Tools/Art/StarCircuit.txt" -shoreFilm
python3 Tools/Art/field_record.py prepare
cp Tools/Art/SecondLook812.txt Builds/Art811/ControlSecondLook812.txt
survey_player RSecond -shoreSheet "$PWD/Tools/Art/SecondLook812.txt"
survey_player RSecondBlue -shoreSheet "$PWD/Tools/Art/SecondLook812.txt" -blue
survey_player RField812 -shoreSheet "$PWD/Builds/Art811/Field812.txt" -shoreFilm
survey_player REvening812 -shoreSheet "$PWD/Builds/Art811/Evening812.txt" -shoreFilm -blue
```

For the comparison run OldSecond and OldSecondBlue with the identically framed ControlSecondLook812.txt on 0.8.10. Add -blue to the latter. Rerun SylvanPerf on the same device with 0.8.10 and save as ControlSylvanPerf. Each sweep records 120 frames after 18 warmup frames with recording off. Unity allocated memory and the macOS peak process footprint count different allocations. Recorded route JPEGs have a fixed clock and must never serve as performance samples.

Packaging requires the saved 0.8.10 NewViews frames, paired stills under Builds/Art811/Before, prior film logs and the intermediate films. It reads temporary files named in the Unity logs. Preserve the assembled review before clearing those caches. Run field_record.py, review_812.py with the path to the Neral-Art-Review-0810 directory, field_plates.py and node Tools/Art/field_verify.cjs in order. Sources.json identifies the build and frame count of each movie. Videos have no audio. These are automated Unity checks, with no human playtest in this pass.
