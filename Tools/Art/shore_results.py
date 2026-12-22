"""Build a local review with measured packaged-player results, excluding profile data."""
import html, re, json, subprocess
from pathlib import Path
out=Path('Builds/0.8.10/Review')
def read(n,ext='.log'):
    return (Path('Logs')/(n+ext)).read_text(errors='replace')
def rows(n,pattern):
    return re.findall('^'+pattern,read(n),re.M)
def table(header,data):
    return '<div class="table"><table><thead><tr>'+''.join('<th>'+html.escape(v)+'</th>' for v in header)+'</tr></thead><tbody>'+''.join('<tr>'+''.join('<td>'+html.escape(str(v))+'</td>' for v in row)+'</tr>' for row in data)+'</tbody></table></div>'
def paired(a,b):
    assert len(a)==len(b)
    for x,y in zip(a,b):
        assert x[:2]==y[:2]
        yield (*x[:2],*(v+' → '+w for v,w in zip(x[2:],y[2:])))
def traverse(n):
    labels=['City street','City flyover','Snow road','Snow flyover']
    res=rows(n,r'TRAVERSE (\d) (\d) ([.\d]+) ([.\d]+) ([.\d]+) (\d+)')
    assert len(res)==8,n
    return [(labels[int(j)],int(p)+1,*vs) for p,j,*vs in res]
def shore(n):
    res=rows(n,r'SHORE PERF (\w+) (\d) median=([.\d]+) p95=([.\d]+) max=([.\d]+) over50=(\d+) peakMiB=([.\d]+)')
    assert len(res)==6,n
    return [(label,int(p)+1,*vs) for label,p,*vs in res]
def mem(n):
    def mb(stat):return round(int(re.search(r'(\d+)\s+'+stat,read(n,'.console'))[1])/1048576,1)
    return mb('maximum resident set size'),mb('peak memory footprint')
ts=['ShoreOldPerf','FinalPerf','BeforeSurveyTiming','FinalSurveyTiming']
metrics=['Route','Pass','Median ms','95th ms','Worst ms']
tests=['FinalMain','FinalCN','FinalBody','FinalNoon','FinalDusk']
summary=[]
for n,label in zip(tests,['English','Simplified Chinese','Body contact','Aurelia noon','Aurelia dusk']):
    p=rows(n,'BAY PASS .*')
    f=rows(n,'BAY FAIL (.*)')
    if n in tests[-2:]:
        assert f==rows(n.replace('Final','ShoreOld'),'BAY FAIL (.*)')
    else: assert not f
    summary.append([label,len(p),len(f),'Same as 0.8.9. '+f[0] if f else 'Passed'])
films=['Film'+n for n in 'Sound Mail Woods Winter Edges Cloud Cove'.split()]
counts={}
for n in films:
    assert 'SHORE DONE' in read(n) and not rows(n,'BAY FAIL.*')
    for k,v in rows(n,r'BAY PASS route (\w+) ended at .* frames (\d+)'):
        counts['Mail' if k=='OutAndBack' else k]=int(v)
counts.update(Home=int(rows('HomeWalk',r'STREET PERF record n=(\d+)')[0]),Vey=120)
assert len(counts)==20
frames=[]
for k,v in counts.items():
    video=json.loads(subprocess.check_output(['ffprobe','-v','error','-of','json','-show_streams',str(out/(k+'.mp4'))]))['streams'][0]
    assert int(video['nb_frames'])==v,(k,v,video['nb_frames'])
    frames.append([k,video['codec_name'],str(video['width'])+' × '+str(video['height']),v,round(float(video['duration']),2)])
summary+=[['Shore routes',len(counts)-2,0,'Movement and arrival checks on scripted segments'],['Winterglass',len(rows('FinalLive','NERAL ATELIER checked .*')),0,'Live conversation, pose and language checks'],['Home',1,0,'Bridge to bedroom']]
assert 'NERAL ATELIER PASS' in read('FinalLive') and 'BAY PASS bridge to home' in read('HomeWalk')
compare=json.loads((out/'chapters.json').read_text())
assert len(compare)==21 and all(c[3]=='PASS' for c in compare)
assert rows('NewViews','BAY FAIL.*')==[]
assert len(rows('NewViews','BAY PASS route .*'))==21
assert len(rows('PriorViews','BAY FAIL route Lagoon07 .*'))==1
summary+=[['Paired approaches · 0.8.9',20,1,'The older route stopped just before the new lagoon descent.'],['Paired approaches · 0.8.10',21,0,'Same start and horizontal target at each site']]
evidence=['PriorViews','NewViews']+tests+['FinalLive','HomeWalk','ShoreOldNoon','ShoreOldDusk','ShoreMetal']+films+ts
with (out/'Evidence.txt').open('w') as f:
    for n in evidence:
        print('\n────────── '+n+' ──────────',file=f)
        for l in read(n).splitlines():
            if l.startswith(('BAY PASS','BAY FAIL','BAY CHECKS','SHORE LEG','SHORE DONE','SHORE PERF','SHORE SAIL','TRAVERSE ','SHORE PLAY','NERAL ATELIER checked','NERAL ATELIER PASS','ArgumentOutOfRangeException:','  at UnityEditor.Search.SearchDatabase')) and '/Users/' not in l:
                print(l,file=f)
        if n in ts:
            for l in read(n,'.console').splitlines():
                if 'maximum resident set size' in l or 'peak memory footprint' in l:print(l,file=f)
shell=Path('Tools/Art/shore_gallery.html').read_text().split('<div style="margin-top:32px"')[0]
shell=re.sub('<div class="actions">.*?</div>', '<div class="actions"><a href="index.html">Gallery</a><a href="Evidence.txt">Player log extracts</a><a href="shoreline.md">Reference ledger</a></div>',shell)
memrows=[[label,*mem(n)] for n,label in zip(ts,['0.8.9 · city and snow','0.8.10 · city and snow','0.8.9 + review lens · new routes','0.8.10 · new routes'])]
page=shell+f'''
<section><div class="eyebrow">0.8.10 &nbsp; / &nbsp; Mac player</div><h1>Field checks</h1>
<p>Apple M4 Pro · Metal · 1152 × 648 window · 30 fps target. Automated tests used disposable profiles. The original 0.8.9 app is retained. Both live adventure files, the player rig and both rig importer identities passed checksum verification.</p>
{table(['Test','Passed','Failed','Result'],summary)}
<p>The full checks cover saved clues, all 21 local actions, selected early visits, language changes, stairs, doors, shore and sail clearance. The separate contact pass approaches Vey on foot, during dialogue and in low flight, then checks pedestrians and a Wrangler. A scripted route samples a specific line. It cannot prove access from every side or confirm a first-time player understands a clue.</p>
<p>Unity Editor entered Play Mode in FernwakeBay with the PC URP asset, the packet ship and the post road present. Unity Search reported an index startup exception in both editor runs. The player logs showed no matching exception. The underlying editor issue remains open.</p></section>
<section><h2>Moving views</h2><p>Each arrow runs from the older build to the release. Both use 120 timed frames per pass with recording off. A 30 fps frame takes 33.3 ms. The worst frame includes brief stalls. Both passes are shown so a slow first visit remains visible.</p>
<h3>Harbour · lagoon · cloud road</h3>
{table(metrics+['Frames over 50 ms','Peak Unity MiB'],paired(shore(ts[2]),shore(ts[3])))}
<p>Moving lens on original 0.8.9 scenery with the survey code added, compared to the packaged 0.8.10 release. Eighteen warm-up frames per sweep. After upload, the player releases CPU data for new scenery meshes that do not hold collision. Peak Unity allocation on these routes fell from 949.55 MiB in the first candidate to 778.43 MiB in the release.</p>
<h3>City · snow</h3>
{table(metrics+['End Unity MiB'],paired(traverse(ts[0]),traverse(ts[1])))}
<p>Standard -bayCheck -bayPerf -bayTraverse in the two versioned players. Twelve warm-up frames per pass. These are controlled position sweeps. The separate films exercise movement.</p>
<h3>Process memory</h3>{table(['Run','Peak resident MiB','Peak footprint MiB'],memrows)}
<p>macOS /usr/bin/time -l reports the whole process. Unity allocation samples in the earlier tables measure a smaller set. Two passes give a short-term comparison only. No long-session leak test was performed.</p></section>
<section><h2>Recordings</h2><p>The 20 individual films and the <a href="Comparison.mp4">21-stop comparison</a> were checked with ffprobe. The comparison uses the same input targets over two sets of short noon approaches. The side-by-side edit stops each pair at the shorter duration. These silent game captures use controller input or the portrait test and a fixed simulation step. Each titled segment has a staged starting point. The climb grants flight for the return only. The crest and the lake are observation shots. No human playthrough, full-length baseline walk for each route, manual sound review or exhaustive free-flight survey was performed.</p>
{table(['Film','Codec','Resolution','Frames','Seconds'],frames)}
<p>The gallery includes weaker corners and obstructed lenses. The planet still has sparse stretches, simpler old buildings and distant silhouettes. The work does not yet meet the Aurelia standard in every view. The protagonist and the rest of the cast remain unchanged. Vey is provisional.</p><a href="index.html">Back to the gallery</a></section></main></body></html>'''
(out/'results.html').write_text(page)
print(summary,memrows,'seconds',sum(v[-1] for v in frames))
