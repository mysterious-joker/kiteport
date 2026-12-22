"""Package the final serial route audit, with source provenance for each movie.

At the repository root, 'python3 Tools/Art/field_record.py prepare' makes two
disjoint shot lists. Run each in turn with -bayCheck -shoreSheet <absolute path>
-shoreFilm, adding -blue on the second. Save as RField812 and REvening812.
Then run this script without arguments. The comparison uses the original
0.8.10 NewViews capture. No images are added to the Unity resources.
"""
from pathlib import Path
import json, re, subprocess, sys
tools=Path('Tools/Art')
root=Path('Builds/Art811')
out=Path('Builds/0.8.12/Review')
out.mkdir(parents=True,exist_ok=True)

def field(name,base,walk):
    dst=root/(name+'.txt')
    dst.write_text((tools/(base+'.txt')).read_text().rstrip()+'\n'+(tools/(walk+'.txt')).read_text())
if sys.argv[1:]==['prepare']:
    root.mkdir(parents=True,exist_ok=True)
    field('Field812','Review811','Passing')
    field('Evening812','FirstLight811','Twilight811')
    sys.exit(0)

def routes(name):
    log=Path('Logs',name+'.log').read_text()
    assert 'SHORE DONE' in log and 'BAY FAIL' not in log, name
    return [(n,int(k)) for n,k in re.findall(r'^BAY PASS route (\w+) ended at .*? frames (\d+)',log,re.M)]
def frame_count(path):
    return int(subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-show_entries','stream=nb_frames','-of','csv=p=0',str(path)]))
def encode(target,prefix,*sheets):
    subprocess.run([sys.executable,str(tools/'shore_media.py'),'.',*sheets,'--prefix',prefix,'--workers','2','--target',str(target)],check=True)

# Keep the original 0.8.11 long walks separate from the final comparisons.
for source in (root/'Films').glob('*.mp4'):
    dst=out/source.name
    if not dst.exists():
        import shutil
        shutil.copy2(source,dst)
encode(out,'R','StarCircuit','Rotunda')
encode(out,'Z','LastRoute')
subprocess.run([sys.executable,str(tools/'shore_pairs.py'),'--812'],check=True)
encode(root/'Evening','R','Evening812')
clips=routes('REvening812')
assert len(clips)==21
timeline=[]
parts=[]
frames=0
for index,(key,count) in enumerate(clips):
    assert key.endswith(str(index+1).zfill(2))
    parts.append("file '"+key+".mp4'\n")
    timeline.append([frames/24,count,'PASS'])
    frames+=count
(root/'Evening'/'sequence.txt').write_text(''.join(parts))
subprocess.run(['ffmpeg','-v','error','-y','-f','concat','-safe','0','-i',str(root/'Evening'/'sequence.txt'),
                '-c','copy','-movflags','+faststart',str(out/'Twilight.mp4')],check=True)
(out/'Evening.json').write_text(json.dumps(timeline))
assert frame_count(out/'Twilight.mp4')==frames
manifest={}
for stamp,name in [
    ('0.8.11','Film'+s) for s in ('Springs811','Woods','Cloud','Edges','Winter811','Valley811','Cove','Atlas811','Mail','Sound','Sporelight811')
]+[('0.8.12',s) for s in ('ZLastRoute','RStarCircuit','RRotunda')]:
    for key,count in routes(name):
        name_out=key if key!='OutAndBack' else 'Mail'
        manifest[name_out]=dict(version=stamp,log=name,route=key,frames=count,
                                stage='candidate' if name=='ZLastRoute' else 'final' if name.startswith('R') else 'intermediate')
comparison=json.loads((out/'chapters.json').read_text())
manifest['Comparison']=dict(version='0.8.10 / 0.8.12',log=['NewViews','RField812'],frames=sum(c[1] for c in comparison))
manifest['Twilight']=dict(version='0.8.12',log='REvening812',frames=frames)
for name,info in manifest.items():
    assert frame_count(out/(name+'.mp4'))==info['frames'], name
(out/'Sources.json').write_text(json.dumps(manifest,indent=2))
print(len(manifest),'movies with verified frame counts')
