"""Encode only completed Unity routes. Earlier trials can leave trailing JPEGs."""
import argparse
from pathlib import Path
import re, subprocess
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('cache',type=Path)
parser.add_argument('--target',type=Path,default=Path('Builds/0.8.10/Review'))
parser.add_argument('sheets',nargs='+')
parser.add_argument('--workers',default=2,type=int,choices=range(1,5))
parser.add_argument('--prefix',default='Film')
options=parser.parse_args()
options.target.mkdir(parents=True,exist_ok=True)
def clip(folder,number,name,rate=24,digits=5):
    dst=options.target/(name+'.mp4')
    tmp=dst.with_name('.'+name+'.mp4')
    last=folder/(str(number-1).zfill(digits)+'.jpg')
    if not last.exists():raise FileNotFoundError(last)
    subprocess.run(['ffmpeg','-v','error','-y','-threads','1','-framerate',str(rate),'-i',str(folder/('%%0%dd.jpg'%digits)),
                    '-frames:v',str(number),'-an','-c:v','libx264','-threads',str(options.workers),'-pix_fmt','yuv420p','-crf','17',
                    '-preset','veryfast','-movflags','+faststart',str(tmp)],check=True)
    duration=subprocess.check_output(['ffprobe','-v','error','-select_streams','v:0','-show_entries','stream=nb_frames','-of','csv=p=0',str(tmp)])
    if int(duration)!=number:raise RuntimeError('Frame count mismatch for '+name)
    tmp.replace(dst)
    print(name,number,flush=True)

for name in options.sheets:
    data=Path('Logs/'+options.prefix+name+'.log').read_text()
    if 'SHORE DONE' not in data:raise RuntimeError(name+' is still recording')
    for sec,number in re.findall(r'^BAY PASS route (\w+) ended at .*? frames (\d+)',data,re.M):
        match=re.search(r'^SHORE FOLDER (.+)$',data,re.M)
        source=Path(match[1]) if match else options.cache/('Shore-'+name)
        clip(source/sec,int(number),'Mail' if sec=='OutAndBack' else sec)
    if 'BAY FAIL' in data:raise RuntimeError('Inspect the failed segment in '+name)
