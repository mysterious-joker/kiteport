"""Collect paired renders from the two players without altering the source PNGs."""
import argparse, html, json, re, shutil
from pathlib import Path
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('checks', type=Path)
parser.add_argument('--version', default='0.8.10')
parser.add_argument('--draft', action='store_true')
options=parser.parse_args()
root=Path("Builds/Shorework")
out=Path("Builds")/options.version/"Review"
out.mkdir(parents=True, exist_ok=True)
shots={}
def include(src,dst):
    if not src.is_file():
        if options.draft:return
        raise FileNotFoundError(src)
    f=out/dst
    f.parent.mkdir(parents=True,exist_ok=True)
    if not f.exists() or f.stat().st_mtime!=src.stat().st_mtime:shutil.copy2(src,f)

for name,old,new in [('ShoreViews','BeforeSurvey','FinalSurvey'),('Angles','AngleOld','AngleFinal'),('Details','DetailOld','DetailFinal')]:
    for row in Path('Tools/Art/'+name+'.txt').read_text().splitlines():
        if not row.startswith('view '):continue
        fields=row.split()
        key=fields[1]
        shots[key]=fields[2:]
        for time in ('','-Dusk'):
            f=key+time+'.png'
            include(root/old/f,'old/'+f)
            include(root/new/f,'new/'+f)
for hour in ('Noon','Dusk'):
    for key in ('Lane','Square','Cafe','Leaves'):
        f=key+'.png'
        include(root/'Baseline'/'Town0.8.9'/hour/f,'old/'+hour+f)
        include(options.checks/('Town'+options.version)/hour/f,'new/'+hour+f)
for rev,source in [('old','ShoreOldPerf'),('new','FinalPerf')]:
    # Stage these benchmark frames in the project to retain the exact version
    # even when a later run writes to a different temporary-cache root.
    for angle in [0,45,85]:
        f='Face'+str(angle)+'.png'
        include(root/'Vey'/source/f,rev+'/'+f)
for s in ['Vey-Detail','Vey-Profile','Winterglass','Vey-Dialogue','Vey-Switch']:
    include(root/'Vey'/(s+'.png'),'people/'+s+'.png')
names=[list(x) for x in re.findall(r'^\| (\d+) (P\d+)<br>([^<]+)<br>([^|]+?) \|',Path('docs/routes-08.md').read_text(),re.M)]
assert len(names)==21
# Local assessment belongs with the images so a failed camera or a weaker
# corner cannot disappear from the review when the user changes the hour.
notes=[
'Home kept its footprint, staging and lighting. The delivery-board hand gap also appears in the control.',
'Look along the lime wall and back under the arches. The bend has more depth than the inland slope. The bridge lens faces the outer railing. Use bend for the full walkway.',
'The enamel wheel is the clearest change. The original reverse camera hit an existing pillar. Use the extra corner view.',
'The cistern and engraved bowl have new stone and metal detail. The clipped hedges and open sand still read as blocks.',
'New offerings, reliefs and market edges. The distant casing and some indoor walls remain broad.',
'The stair returns under the canopy. The old route camera is close under the deck. Cross shows the roots from farther back.',
'A shallow swim and a flight share one basin. The old water-level lens starts below the original hill. The back bank remains sparse.',
'New beach and moored boats below the guardian. The existing elevated roadway is still visually abrupt from the air.',
'New inlay and pilot fittings. Several upper shells and repeated window shapes still need finer work.',
'Inspect the bell from below. The path and flowering crowns around it still look simpler than home.',
'The primary step bed remains intact. The mountain behind the side branch needs more geological variation.',
'The extra bazaar view is at walking height. The original detail camera lies under the raised street. The inverted halls are scenic.',
'The pressure plate and column joints carry the intervention. The original edge lens intersects the floating sample, and the long access road remains bare.',
'Lower counters, textile borders and ground spices appear in the central row. Outer rows retain simpler stock.',
'The tents and track lead to the existing herd. The track ends sharply by the totem.',
'Walk up the public stair and turn towards the roof gardens. The service lane beyond the workshop is still quiet.',
'Inspect the ventilation gauges. The unchanged high-rise street retains the old, repetitive pavement.',
'The cart lane links back to the mill. Exterior work only. The gallery and palace investigation remain in place.',
'Vey and the lantern approach share this valley. The palace surrounds and upper road are still spare.',
'Expedition detail at the arch, with an open return view across the snow. The rock faces beyond remain simple.',
'Cross the bridge to the fireplace, then inspect the rim at dusk. The skiff and the sky animal are separate from the rescue stag.']
movies=[('Mail','The mail balcony and back'),('Weir','Island circuit'),('Pilgrim','Thirteen flights and aerial return'),('Market','Lotus Market to the pasture'),('Crest','The crest recedes'),('Cove','Beach to drowned avenue'),('Pilot','Through the tide pilot’s home'),('Tangerine','Launch and dismount'),('Rowan','The tree loop'),('Lagoon','From the roots to the ridge'),('Veil','Behind the falls'),('Soar','Flight into the arch'),('ReturnBank','The opposite bank'),('Refuge','From the bridge to the fire'),('Night','The borrowed sky'),('Plains','Caravan track'),('Yard','Workshop stair'),('Keep','Mill crossing'),('Home','From the bridge to the bedroom'),('Vey','Vey speaks in Winterglass')]
movies=[m for m in movies if (out/(m[0]+'.mp4')).exists()]
for key,title in movies:assert (out/(key+'.mp4')).stat().st_size>50000
ledger=[]
for line in Path('docs/shoreline.md').read_text().splitlines():
    if line.startswith('| ') and 'Reference' not in line:
        ledger.append('<tr>'+''.join('<td>'+html.escape(v.strip())+'</td>' for v in line[1:-1].split('|'))+'</tr>')
assert len(ledger)==29, len(ledger)
shutil.copy2("docs/shoreline.md",out/"shoreline.md")
doc=Path('Tools/Art/shore_gallery.html').read_text()
for key,data in [('SCENES',names),('MOVIES',movies),('SHOTS',shots),('NOTES',notes)]:
    doc=doc.replace('@'+key+'@',json.dumps(data,ensure_ascii=False))
chapter_file=out/'chapters.json'
if not options.draft:
    assert len(movies)==20 and (out/'Comparison.mp4').is_file()
    assert len(json.loads(chapter_file.read_text()))==len(names)
doc=doc.replace('@CHAPTERS@',chapter_file.read_text() if chapter_file.exists() else json.dumps([[0,0,'PENDING','PENDING']]*len(names)))
doc=doc.replace('@LEDGER@',''.join(ledger))
(out/'index.html').write_text(doc)
print('Views',len(shots),'Films',len(movies),'References',len(ledger))
