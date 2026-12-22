"""Build the local 0.8.12 art inspection book from original player frames.
After field_record.py, run at the repository root with the path of the 0.8.10 handoff directory.
No target art or footage goes in the game. The HTML reads references by file URL.
"""
from pathlib import Path
from html import escape
import sys, re, json, shutil
out=Path("Builds/0.8.12/Review")
out.mkdir(parents=True,exist_ok=True)
root=Path("Builds/Art811")
refs=Path(sys.argv[1]).resolve()/"References"
tools=Path("Tools/Art")
lines=re.findall(r'^\| (\d+) (P\d+)<br>([^<]+)<br>([^|]+?) \|',Path('docs/routes-08.md').read_text(),re.M)
assert len(lines)==21
def log(name):
    f=Path('Logs',name+'.log')
    return f.read_text(errors='replace') if f.exists() else ''
def transfer(src,dst):
    dst.parent.mkdir(parents=True, exist_ok=True)
    if not src.is_file():raise FileNotFoundError(src)
    if (not dst.exists() or dst.stat().st_mtime_ns!=src.stat().st_mtime_ns):
        shutil.copy2(src,dst)
for tag,dusk in [('OldSecond',False),('OldSecondBlue',True)]:
    data=log(tag)
    assert 'SHORE DONE stills 19' in data
    old=Path(re.search(r'^SHORE FOLDER (.+)$',data,re.M)[1])
    for row in (tools/'SecondLook812.txt').read_text().splitlines():
        if not row.startswith('view '):continue
        f=row.split()[1]+('-Dusk' if dusk else '')+'.png'
        transfer(old/f,root/'Before'/f)
shots={}
for tag,sheet,dusk in [('RField812','Review811',False),('REvening812','FirstLight811',True),
    ('RSceneAudit810','SceneAudit810',False),('RSceneAudit810Blue','SceneAudit810',True),
    ('RRotunda','Rotunda',False),('RRotundaBlue','Rotunda',True),
    ('RSecond','SecondLook812',False),('RSecondBlue','SecondLook812',True)]:
    data=log(tag)
    if 'SHORE DONE' not in data:raise RuntimeError('Still waiting for '+tag)
    src=Path(re.search(r'^SHORE FOLDER (.+)$',data,re.M)[1])
    for row in (tools/(sheet+'.txt')).read_text().splitlines():
        if not row.startswith('view '):continue
        _,key,*pose=row.split()
        f=key+('-Dusk' if dusk else '')+'.png'
        if not (src/f).exists():raise FileNotFoundError(src/f)
        shots[key]=pose
        transfer(root/'Before'/f,out/'before'/f)
        transfer(src/f,out/'after'/f)
names=['ControlSylvanPerf','RSylvanPerf','RTraverse','REN','RCN','RPresence','ArtStreet','OldRotunda','OldRotundaBlue',
       'RSceneAudit810','RSceneAudit810Blue','RField812','REvening812','RRotunda','RRotundaBlue','RStarCircuit','ZLastRoute','ZCN','ZCNRerun','RSecond','RSecondBlue','OldSecond','OldSecondBlue']
films=['Springs811','Woods','Cloud','Edges','Winter811','Valley811','Passing','Cove','Atlas811','Mail','Sound','Twilight811','Sporelight811']
names+=['Film'+s for s in films]
evidence=[]
for n in names:
    body=log(n)
    if not body:continue
    evidence.append('\n'+n+'\n')
    evidence.extend(row for row in body.splitlines() if re.match(r'^(SHORE (PERF|LEG|SAIL|DONE)|TRAVERSE |BAY (FAIL|PASS|RESULT))',row))
    cons=Path('Logs',n+'.console')
    if cons.exists():evidence.extend(row for row in cons.read_text(errors='replace').splitlines() if 'peak memory footprint' in row or 'maximum resident set size' in row)
(out/'Runs.txt').write_text('\n'.join(evidence))
(out/'Views.json').write_text(json.dumps(shots,indent=2))
performance=[]
for source in names[:2]:
    performance.append(re.findall(r'^SHORE PERF (\w+) (\d+) median=([\d.]+) p95=([\d.]+) max=([\d.]+) over50=(\d+) peakMiB=([\d.]+)',log(source),re.M))
assert len(performance[0])==len(performance[1])==12
def cell(row):
    return '<td>'+'</td><td>'.join(map(str,row))+'</td>'
rows=''
for a,b in zip(*performance):
    assert a[:2]==b[:2]
    rows+='<tr>'+cell([a[0],int(a[1])+1]+[x+' → '+y for x,y in zip(a[2:],b[2:])])+'</tr>'
for p in performance:
    print('worst ms, over 50ms, peak MiB',max(float(r[4]) for r in p),sum(int(r[5]) for r in p),max(float(r[6]) for r in p))
refmap={p.stem.split('_')[-1]:p.as_uri() for p in refs.glob('IMG*')}
assert len(refmap)==17
order=['3959 3961','3952 3959','3956','3967','3961','3976 3956 3957','3958 3957 3976','3964 3965','3965','3957','3974 3951','3974 3953 3967 3966 3969','3974','3967','3966 3968','3960','3960','3961','3958','3968','3958 3968']
angles=['Entrance Eyepiece Gallery Stroll Twilight Zenith East NorthLane Headland MeridianWalk MeridianBack PorticoWest','Alley StreetGlass Counter BackGate FernReturn UpperLanding Carillon LowWater HarbourTrade 02-sky 02-port 02-bridge',
'LiftWater HighWater TerraceEdge','Calendar ShadeWalk', 'TombThroat','Portico Lower RowanHill Hush Rill Return RowanSquare Porch Eaves NorthDown OrchardStair',
'MushroomLane MushroomDoor MushroomRoom MushroomRow FarBank FarSpring AirAbove 07-aerial RainPath Dawnfan',
'CoveAcross HarborFromLip 08-aerial','','GateGarden','ThroughArch GoldenHour HighReverse Outlet Spring Spill ThirdWell Rivulet CloudAscent Gate Pilgrim',
'Azure Court LongHorn KeeperAndCalf OpenCrown RainCare SilkEdge MirrorFlight TentStreet TentStreetBack 12-inverted RainMirror SkyHall SunCourt SilkTrade HerdSide',
'PassRoad SteelSlope AshShadow','','DryRiver','CityLayer RoofShift','BackStreet','Grist MillRoad','Exchange','','SnowRoof IceBridge HollowReturn FireTea SkyIce 21-lake']
movies=['Sidereal LensWork LensRoad','Alleyway Mail','','','','Arrival Highwalk Rowan Backtrack','Delivery Lagoon FallsReturn Soar ReturnBank Veil',
        'Cove Tangerine','Pilot','','SpringBank Weir Pilgrim','KnottedSilk Market Crest MistReturn CopperHorn','','','Plains','Yard','','Keep','','','Refuge Night']
notes=(tools/'field812.txt').read_text().splitlines()
assert len(notes)==21
places=[]
for (no,port,en,zh),rr,keys,films_at,note in zip(lines,order,angles,movies,notes):
    keys=keys.split()+[no+'-route',no+'-reverse',no+'-detail']
    reject={'03-reverse','04-detail','06-route','12-detail','AirAbove','StreetGlass','GateGarden','12-inverted','HerdSide','BlackRoad','Outcrop','Jetty','VillageBank','Drum','LanternRoad','11-route'}
    visible=[k for k in dict.fromkeys(keys) if k in shots and k not in reject]
    assert visible, no
    assert all((out/(f+'.mp4')).is_file() for f in films_at.split()), films_at
    places.append(dict(n=no,p=port,name=en,cn=zh,r=rr.split(),views=visible,films=[f for f in films_at.split() if (out/(f+'.mp4')).exists()],note=note))
def summary(source):
    body=log(source)
    return dict(ok=len(re.findall('^BAY PASS ',body,re.M)),fail=len(re.findall('^BAY FAIL ',body,re.M)))
def perf(i):
    text=Path('Logs',names[i]+'.console').read_text()
    peak=int(re.search(r'(\d+) +peak memory footprint',text)[1])
    run=performance[i]
    return [round(peak/(1024**3),2),max(float(r[6]) for r in run),max(float(r[4]) for r in run),sum(int(r[5]) for r in run)]
payload=json.dumps(dict(poses=shots,sources=json.loads((out/'Sources.json').read_text()),evening=json.loads((out/'Evening.json').read_text()),perf=[perf(0),perf(1)],checks={k:summary(k) for k in names},refs=refmap,places=places,chapters=json.loads((out/'chapters.json').read_text()) if (out/'chapters.json').exists() else []),ensure_ascii=False)
template=(tools/'field812.html').read_text()
(out/'index.html').write_text(template.replace('$$DATA$$',payload).replace('$$ROWS$$',rows))
print(len(shots),'distinct poses',len(list((out/'after').glob('*.png'))),'after frames')
