"""Recreate the 0.8.5 local exhibition after the player checks (see lionwind.md)."""
from pathlib import Path
from html import escape
from shutil import copy2
import sys, re, subprocess

here = Path(__file__).resolve().parent
repo = here.parents[1]
out = repo / "Builds/0.8.5/Review"
out.mkdir(parents=True, exist_ok=True)
source = Path(sys.argv[1])
shots = {
    "Air":"The ridge · 山脊",
    "Gate":"Approach across the ditch · 壕沟石桥",
    "Court":"From the gatehouse · 门楼望向剑庭",
    "Sword":"The split stone · 裂石",
    "Entry":"Horseshoe staircase · 马蹄形双梯",
    "Mills":"Relay L · L 号中继站",
}
inside = {
    "Stair":"West curve · 西侧马蹄梯",
    "Audience":"Audience chamber · 谒见厅",
    "Council":"Campaign tent · 军帐议事室",
    "Library":"Mahogany library · 桃花心木藏书室",
    "Return":"Landing on the way to the study · 通往书房的楼梯转台",
    "Regulator":"The old watch · 旧堡钟室",
    "Platform":"Signal platform · 信号台",
    "Casement":"The study window, using E · 书房窗口按 E",
    "Stable":"Remounts in the west wing · 西翼马厩",
    "Brake":"The second brake · 东侧闸杆",
    "Grille":"Under the sword · 庭剑下方",
    "Seal":"Bronze wind rose in Unity · 游戏中的风向纹章",
    "Dusk":"Last light · 暮色",
    "Night":"Windows at ten · 夜间十点",
}
for file in ("Plan.svg","Section.svg"):
    copy2(here/file,out/file)
for version,labels in [('0.8.4',shots),('0.8.5',dict(shots,**inside))]:
    for label in labels:
        if label!='Casement':
            name='Lion'+version+label+'.png'
            copy2(source/name,out/name)
for file in ("Casement.png","LionPlanCN.png","RelayZH.png","RelayProof.png","SmokedGlass.png","Relay.wav"):
    if (source/file).is_file():copy2(source/file,out/file)

def encode(folder,name,frames):
    if '-encode' not in sys.argv:return
    subprocess.run(["ffmpeg","-hide_banner","-loglevel","error","-y","-framerate","24","-i",
        str(source/folder/"%04d.jpg"),"-frames:v",str(frames),"-c:v","libx264","-threads","3",
        "-preset","fast","-crf","18","-pix_fmt","yuv420p","-movflags","+faststart",str(out/name)],check=True)

def log(name):
    p=repo/"Logs"/(name+".log")
    return p.read_text() if p.is_file() else ""

walk=log('KeepWalk')
m=re.search(r'LION WALK FRAMES (\d+)',walk)
if m and "BAY FAIL" not in walk:encode("SwordWalk","Walk.mp4",m[1])
if "BAY PASS listening gallery audio" in log('KeepRelay'):
    if '-encode' in sys.argv:encode("MillStudy","MillFrames.mp4",300)
    if '-encode' in sys.argv or '-mix' in sys.argv:
        # The first take is silent. At the second camera, align the separately
        # captured three impacts from the same plate replay to frame 180.
        subprocess.run(["ffmpeg","-y","-hide_banner","-loglevel","error","-i",str(out/'MillFrames.mp4'),
            "-i",str(out/'Relay.wav'),"-af","atrim=0:5,afade=t=out:st=4.65:d=0.35,adelay=7500",
            "-c:v","copy","-c:a","aac","-b:a","128k","-movflags","+faststart",str(out/'Mills.mp4')],check=True)
lines=[]
for run in ('LionFinal','KeepWalk','KeepRelay','KeepCampaign','KeepRegression','KeepCadence'):
    result=log(run)
    good,bad=[len(re.findall('^BAY '+v,result,re.M)) for v in ('PASS','FAIL')]
    lines.extend(['',run+'    '+str(good)+' passed    '+str(bad)+' failed'])
    lines.extend(s for s in result.splitlines() if s.startswith(('BAY PASS','BAY FAIL','BAY MIX','LION ','BAY CHECKS','BAY KEYS','KEYBOARD COMPLETE','WORDS GAP')))
(out/'checks.txt').write_text('\n'.join(lines)+'\n')
def plate(file,name):
    return '<figure><a target="_blank" href="'+file+'"><img loading="lazy" alt="'+escape(name)+'" src="'+file+'"></a><figcaption>'+escape(name)+'</figcaption></figure>'
def compare(key):
    return ''.join(plate("Lion"+ver+key+".png",ver+'  ·  '+shots[key]) for ver in ('0.8.4','0.8.5'))
def room(key):
    return plate(('' if key=='Casement' else 'Lion0.8.5')+key+'.png',inside[key])
page=(here/'review.html').read_text()
page=page.replace('<!--BEFORE-->', ''.join(compare(k) for k in shots))
page=page.replace('<!--ROOMS-->', ''.join(room(k) for k in inside))
page=page.replace('<!--TESTS-->',escape('\n'.join(s for s in lines if s.startswith(('Keep','LionFinal','LION CADENCE','BAY FAIL')))))
(out/'index.html').write_text(page)
