"""Join the same approach segments from two players, side by side in route order.
Example: cp Tools/Art/Passing.txt Builds/Shorework/PriorViews.txt, likewise for
NewViews. Run each sheet with -bayCheck -shoreSheet <path> -shoreFilm, saving
logs as Logs/PriorViews.log and Logs/NewViews.log. No game files are changed.
"""
import json,re,subprocess,tempfile,sys
from pathlib import Path

release='--812' in sys.argv
target=Path('Builds/0.8.12/Review' if release else 'Builds/0.8.11/Review' if '--811' in sys.argv else 'Builds/0.8.10/Review')
def manifest(name):
    log=Path('Logs',name+'.log').read_text()
    assert 'SHORE DONE' in log
    root=Path(re.search('^SHORE FOLDER (.*)',log,re.M)[1])
    return {k:(root/k,int(num),status) for status,k,num in re.findall(r'^BAY (PASS|FAIL) route (\w+) ended at .* frames (\d+)',log,re.M)}
prior=manifest('NewViews' if release or '--811' in sys.argv else 'PriorViews')
current=manifest('RField812' if release else 'FilmPassing' if '--811' in sys.argv else 'NewViews')
assert list(prior)==list(current) and len(current)==21
chapters=[]
frames=0
with tempfile.TemporaryDirectory(dir='Builds/Shorework') as tmp:
    work=Path(tmp)
    for i,key in enumerate(prior):
        a,na,pa=prior[key]
        b,nb,pb=current[key]
        assert int(key[-2:])==i+1
        # Compare only at matched elapsed times. The edited terrain can change
        # the distance travelled. Do not stretch one clip to fit the other.
        nf=min(na,nb)
        chapters.append([frames/24,nf,pa,pb])
        print(key,nf,pa,pb,flush=True)
        for j in range(nf):
            for prefix,folder in [('a',a),('b',b)]:
                src=folder/f'{j:05}.jpg'
                assert src.is_file(),src
                (work/f'{prefix}{frames+j:05}.jpg').symlink_to(src)
        frames+=nf
    args=['ffmpeg','-nostdin','-v','error','-y']
    for prefix in ['a','b']:
        args+=['-threads','1','-framerate','24','-i',str(work/(prefix+'%05d.jpg'))]
    movie=work/'Comparison.mp4'
    subprocess.run(args+['-filter_complex_threads','1','-filter_complex','[0:v]scale=960:540[left];[1:v]scale=960:540[right];[left][right]hstack=inputs=2',
        '-pix_fmt','yuv420p','-an','-c:v','libx264','-preset','veryfast','-threads','2','-crf','16','-movflags','+faststart',str(movie)],check=True)
    assert int(subprocess.check_output(['ffprobe','-v','error','-show_entries','stream=nb_frames','-of','csv=p=0',str(movie)]))==frames
    movie.replace(target/movie.name)
(target/'chapters.json').write_text(json.dumps(chapters))
