"""Build Fernwake's explorer with Blender 5.2.

Run Blender in background with --factory-startup --python explorer.py.
Append -- --preview /tmp/explorer to render a Cycles turnaround alongside the export.
Add --no-export for a Cycles review without writing Unity assets, or --quick
for an EEVEE preview that also skips ambient occlusion.
Coordinates below are in turnaround pixels, measured up from the boots,
with positive depth toward the nose. Each pivot owns a single smooth mesh.
"""
import math
from math import cos, sin, pi, exp, sqrt
from pathlib import Path
import struct
import sys
import zlib

import bpy
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree

args = sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
resources = Path(__file__).resolve().parents[2] / 'Assets/Resources'
preview = Path(args[args.index('--preview')+1]) if '--preview' in args else None
quick = '--quick' in args
export = not quick and '--no-export' not in args
if not export and not preview:
    raise SystemExit('--quick and --no-export require --preview <output-prefix>')
scale = 1.5 / 845
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

# Each stripe has a continuous range of lightness. Leave one adjacent stripe
# for the cheek tint, so it blends smoothly across the curved face.
colors = dict(
    skin='ffc29b', blush='ff8976', lip='873f38', freckles='ce7952',
    ear='f58558', hair='3e231e', dark='291615', lock='4d2c22', gleam='593123',
    eye='fff7e9', pupil='211215', iris='813b21', honey='de8a37',
    jacket='e05430', fold='bc3c1c', trim='953522', seam='fa8050',
    hood='ffdfb5', lining='c38861', wool='ffecd2', oatmeal='e9c491',
    pants='4c3833', cuff='644b3d', thread='88604a',
    canvas='206366', light='337879', shade='163f44', webbing='bd7040',
    tan='e39454', stitch='f5b976', bronze='a45625', brass='ffc25d',
    metal='ebe2d4', amber='eb8924', bottle='955324',
    boot='78412b', toe='633526', sole='cd8953', leather='4b2821',
)
stripes = 64
palette = [bytes.fromhex(x) for x in colors.values()]
size = 512

def write_texture(dest):
    def chunk(tag, data):
        return struct.pack('>I',len(data)) + tag + data + struct.pack('>I',zlib.crc32(tag+data))
    rows = []
    for i in range(stripes):
        color = palette[i % len(palette)]
        row = b'\0'+bytes(min(255,round(c*(.34+.89*x/(size-1)))) for x in range(size) for c in color)
        if i < 2:
            for k in range(8):
                t = max(0,min(1,(8*i+k-3.5)/8))
                mix = [a*(1-t)+b*t for a,b in zip(palette[0],palette[1])]
                rows.append(b'\0'+bytes(min(255,round(c*(.34+.89*x/(size-1))))
                                          for x in range(size) for c in mix))
        else:
            rows.append(row*(size//stripes))
    dest.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',size,size,8,2,0,0,0))+
                     chunk(b'IDAT',zlib.compress(b''.join(reversed(rows)),9))+chunk(b'IEND',b''))

verts, faces, paint, parts = [], [], [], {}
indices = {k:i for i,k in enumerate(colors)}
def pivot(name, position, parent=None):
    global part
    part = name
    parts[name] = (V(position),parent,len(verts),len(faces))

def point(pos, color, brightness=1, tint=0):
    paint.append((indices[color]+tint,brightness))
    verts.append(V(pos))
    return len(verts)-1

def signpow(v,p):
    return math.copysign(abs(v)**p,v)

def profile(rows,sub):
    if sub == 1:
        return rows
    result = []
    for i in range(len(rows)-1):
        a,b,c,d = [rows[max(0,min(j,len(rows)-1))] for j in range(i-1,i+3)]
        for j in range(sub):
            t = j/sub
            result.append(tuple(y + t/2*(z-x + t*(2*x-5*y+4*z-w+t*(3*(y-z)+w-x)))
                                for x,y,z,w in zip(a,b,c,d)))
    return result+[rows[-1]]

def join(rings,cap=True,flip=False):
    start = len(faces)
    n = len(rings[0])
    for a,b in zip(rings,rings[1:]):
        for i in range(n):
            faces.append((a[i-1],a[i],b[i],b[i-1]))
    if cap:
        faces.extend([tuple(reversed(rings[0])),tuple(rings[-1])])
    if flip:
        faces[start:] = [tuple(reversed(f)) for f in faces[start:]]

def form(color,rows,n=20,p=1,sub=1,detail=None):
    """Loft horizontal superellipses. Rows specify y, x radius, z radius, x and z."""
    rings = []
    for y,rx,rz,cx,cz in profile([tuple(r)+(0,)*(5-len(r)) for r in rows],sub):
        ring = []
        for j in range(n):
            a = j*2*pi/n
            pos = (cx+rx*signpow(sin(a),p),y,cz+rz*signpow(cos(a),p))
            ring.append(point(pos,color,*detail(*pos)) if detail else point(pos,color))
        rings.append(ring)
    join(rings)

def roundel(c,pos,r,n=12,steps=8,tilt=0):
    x,y,z = pos
    rx,ry,rz = r
    rings = []
    for i in range(steps+1):
        a = (i/steps-.5)*(pi-.02)
        ring = []
        for j in range(n):
            b = j*2*pi/n
            dx,dy = rx*sin(b)*cos(a),ry*sin(a)
            ring.append(point((x+dx*cos(tilt)-dy*sin(tilt),y+dy*cos(tilt)+dx*sin(tilt),
                               z+rz*cos(b)*cos(a)),c))
        rings.append(ring)
    join(rings)

def box(c,pos,r,bevel=.32,n=16,p=.42):
    x,y,z = pos
    w,h,d = r
    b = min(w,h,d)*bevel
    form(c,[(y+v*(h-b*offset),w-shrink*b,d-shrink*b,x,z)
            for v in (-1,1) for offset,shrink in (
                ((0,1),(.28,.28),(1,0)) if v == -1 else ((1,0),(.28,.28),(0,1)))],n,p)

def line(c,path,n=8,sub=2,normal=None,p=1,groove=False):
    """Sweep an elliptical section. The short axis follows a supplied outward normal."""
    path = profile([tuple(r)+(r[3],) if len(r)==4 else tuple(r) for r in path],sub)
    rings = []
    last = None
    for i,(x,y,z,w,d) in enumerate(path):
        center = V((x,y,z))
        axis = (V(path[min(i+1,len(path)-1)][:3])-V(path[max(0,i-1)][:3])).normalized()
        if normal:
            u = V(normal).cross(axis).normalized()
        elif last is None:
            u = axis.orthogonal().normalized()
        else:
            u = (last-axis*last.dot(axis)).normalized()
        last = u
        v = axis.cross(u)
        ring = []
        for j in range(n):
            a = 2*pi*j/n
            rib = .97+.03*cos(5*a) if groove else 1
            pos = center+(u*(max(.08,w)*signpow(cos(a),p))+v*(max(.08,d)*signpow(sin(a),p)))*rib
            ring.append(point(pos,c,.98+.045*cos(5*a) if groove else 1))
        rings.append(ring)
    join(rings)

def buckle(x,y,z,w,h,side):
    # Rounded brass frame and prong
    path = [(x+w*dx,y+h*dy,z,1.9) for dx,dy in
            [(0,1),(.86,1),(1,.82),(1,-.82),(.86,-1),(-.86,-1),(-1,-.82),(-1,.82),(-.86,1),(0,1)]]
    line('brass',path,7,2)
    line('brass',[(x,y+h,z,1.5),(x,y+1,z+side*2,1.35)],6,1)

pivot('Hips',(0,335,0))
form('pants',[(302,57,44),(312,76,51),(338,85,54),(372,79,52),(391,68,46)],24,.8,2)

pivot('Coat',(0,366,0),'Hips')
form('hood',[(361,81,56),(365,85,59),(384,84,59),(389,78,54)],28,.86,2)
form('jacket',[(383,79,56),(388,89,64),(415,94,67),(470,88,63),(526,90,60),
               (558,96,55),(575,83,50),(593,56,41),(598,29,27)],32,.87,2)
form('skin',[(567,28,27),(597,26,24),(632,25,24),(652,36,34)],20,1,2)
for c,y,w,d in [('fold',388,87,63),('seam',392,88,64)]:
    form(c,[(y-2,w,d),(y,w+1,d+1),(y+2,w,d)],28,.86)
roundel('hood',(0,577,38),(41,22,16),20)
for s in (-1,1):
    # Rolled hood folds into a V at the front.
    line('hood',[(0,560,56,5),(s*31,581,48,14),(s*65,591,29,20),
                 (s*71,594,-21,19),(s*57,589,-59,23),(0,571,-80,29)],14,4)
    line('wool',[(0,565,58,2),(s*26,589,45,7),(s*62,609,25,10),
                 (s*65,614,-22,10),(s*40,616,-50,10),(0,617,-54,10)],12,4)
    line('lining',[(s*63,590,50,1),(s*78,592,23,1.35),(s*82,596,-19,1.1),
                    (s*69,593,-65,1),(0,575,-96,1)],6,4)
    line('fold',[(s*4,525,61,1.3),(s*39,527,58,1.3),(s*73,524,42,1.2)],6)
    line('trim',[(s*34,464,64,4),(s*59,437,56,6),(s*77,420,44,4)],8)
    line('jacket',[(s*34,466,66,10,3),(s*59,440,59,10,4),(s*77,422,47,10,3)],
         10,3,(0,0,1),.35)
    roundel('brass',(s*53,446,66),(4.5,4.5,2.5))
    # Straps, piping and chest buckles.
    strap = [(s*47,519,-99,12,5),(s*56,549,-86,13,5),(s*61,577,-68,14,6),(s*65,580,-10,14,6),
             (s*63,570,39,14,5),(s*62,537,51,13,5),(s*67,495,49,12,5),
             (s*78,460,37,10,5),(s*89,442,17,10,5),(s*93,440,-20,10,5),(s*71,441,-90,10,5)]
    # Wide axis is lateral at the shoulder and vertical around the lower ribs.
    line('canvas',[(x,y,z,d,w) for x,y,z,w,d in strap[:8]],12,3,(1,0,0),.44)
    line('canvas',strap[7:],12,3,(1,0,0),.5)
    for e in (-1,1):
        line('tan',[(x+e*(w-3),y,z+5,.68) for x,y,z,w,d in strap[4:8]],5,2)
    buckle(s*64,524,58,13,13,1)
    line('trim',[(s*3,365,58,2),(s*6,411,68,2),(s*5,526,62,2),(s*7,554,59,2),
                 (s*22,566,53,2),(s*43,562,51,2)],7)
line('bronze',[(0,362,60,3),(0,410,68,3),(0,528,62,3),(0,553,60,3)],8,3)
for k in range(24):
    y = 369+7.5*k
    z = 70-8*abs(y-415)/130 - max(0,386-y)*.4
    box('brass',(0,y,z),(2.8,1.1,1),n=8)
box('brass',(0,534,67),(5,11,3))
roundel('bronze',(0,529,70),(2,2,1),8)
form('hood',[(550,17,12,0,-85),(562,43,24,0,-84),(585,74,30,0,-71),
             (610,71,26,0,-46),(621,48,17,0,-39)],24,.8,2)
line('wool',[(0,553,-102,1.2),(0,570,-110,1.1),(0,588,-99,1.2),(0,617,-60,1)],6,3)

pivot('Pack',(0,554,-72),'Coat')
box('shade',(0,454,-97),(74,89,48),.6,28,.53)
box('canvas',(0,459,-103),(75,87,47),.65,28,.51)
box('light',(0,418,-153),(55,39,20),.56,24,.4)
box('shade',(0,437,-173),(54,15,5),.64,20)
box('canvas',(0,439,-175),(54,14,6),.72,20)
box('shade',(0,512,-143),(73,31,13),.83,20)
box('light',(0,515,-147),(72,30,13),.85,20)
line('webbing',[(-22,535,-98,5),(-17,555,-98,4),(0,563,-98,4),(17,555,-98,4),(22,535,-98,5)],8,3)
for x,y,z,w,h in [(0,517,-160,65,23),(0,442,-181,49,10)]:
    line('stitch',[(x+w*a,y+h*b,z,.78) for a,b in
                  [(-1,.7),(-.99,-.7),(-.87,-1),(0,-1),(.87,-1),(.99,-.7),(1,.7)]],5,2)
for s in (-1,1):
    line('tan',[(s*34,543,-74,2,8),(s*34,548,-128,3,8),(s*34,542,-153,3,8),
                (s*34,527,-161,3,8),(s*34,497,-163,3,8),(s*34,481,-154,3,7),
                (s*34,466,-153,2,6),(s*34,462,-153,2,1)],10,2,(1,0,0),.38)
    line('webbing',[(s*36,383,-158,2,7),(s*36,388,-170,2,7),(s*36,412,-174,2,7),
                    (s*36,428,-183,2,7),(s*36,448,-182,2,7)],10,2,(1,0,0),.4)
    buckle(s*34,496,-166,10,10,-1)
    buckle(s*36,420,-183,8,8,-1)
    roundel('brass',(s*34,475,-156),(2.6,2.6,1.1),8)
    line('shade',[(s*59,381,-136,1.7),(s*67,395,-144,2),(s*67,446,-145,2),
                  (s*68,487,-139,2)],6,3)
roundel('brass',(0,503,-160),(4.7,4.7,1.8))
box('shade',(76,440,-106),(16,42,26),.72,16,.61)
box('light',(83,462,-106),(14,14,26),.65)
box('webbing',(97,447,-106),(3,15,6))
roundel('brass',(100,446,-106),(2.5,4,4))
form('amber',[(412,18,18,-87,-109),(448,19,19,-87,-109),(460,17,17,-87,-109),
              (469,10,10,-87,-109),(476,10,10,-87,-109)],16,1,2)
form('metal',[(469,11,11,-87,-109),(471,12,12,-87,-109),(479,12,12,-87,-109),
              (481,10,10,-87,-109)],16)
line('brass',[(-94,480,-109,1.7),(-92,491,-109,1.7),(-82,491,-109,1.7),(-80,480,-109,1.7)],7,3)
form('canvas',[(388,15,15,-87,-109),(398,21,21,-87,-109),(445,21,21,-87,-109)],16)
form('webbing',[(440,22,22,-87,-109),(445,22,22,-87,-109)],16)
for a in range(6):
    for s in (-1,1):
        line('light',[(-87+21*cos(a*pi/3+s*i*.24),395+i*5,-109+21*sin(a*pi/3+s*i*.24),1)
                      for i in range(10)],5,1)

for s,label in [(-1,'A'),(1,'B')]:
    pivot('Sleeve'+label,(s*83,546,0),'Coat')
    form('jacket',[(441,25,26,s*118),(457,35,35,s*114),(492,36,37,s*103),
                   (534,34,34,s*87),(561,24,23,s*82),(570,10,12,s*76)],18,1,3)
    line('fold',[(s*133,492,21,1.1),(s*105,540,28,1.2),(s*85,563,21,1.2)],7,3)
    if s == -1:
        roundel('tan',(-131,507,8),(7,16,13),12,8,.4)
        roundel('hood',(-135,508,8),(5,10,8),10,8,.4)
    pivot('Elbow'+label,(s*114,462,0),'Sleeve'+label)
    form('jacket',[(391,22,26,s*130),(399,33,35,s*130),(424,42,45,s*129),
                   (443,38,39,s*123),(460,35,37,s*115),(480,27,30,s*112)],20,1,2)
    form('fold',[(373,22,22,s*135),(377,26,26,s*135),(398,26,26,s*131),
                 (402,23,23,s*130)],20,1,2)
    for i in range(12):
        a = pi*i/6
        line('jacket',[(s*135+24*cos(a),376,24*sin(a),2),(s*131+24*cos(a),398,24*sin(a),2)],6,1)
    form('skin',[(320,12,20,s*147,10),(331,17,24,s*145,9),(347,17,20,s*141,6),
                 (369,14,14,s*136,2),(390,17,16,s*134)],16,1,2)
    for i in range(4):
        z = 25-i*10.7
        h = [302,296,298,305][i]
        # A relaxed half-grip. The finger pads curl a little further
        # towards the palm on the little-finger side.
        line('skin',[(s*148,335,z,6.1),(s*151,319,z,5.9),(s*(150-i),h+8,z+1,5.4),
                     (s*(141-i),h+2,z+2,4.8),(s*(137-i),h+3,z+2,2)],10,3)
        roundel('skin',(s*(140-i),h+3,z+2),(4.7,4.5,4.9),10,6)
    line('skin',[(s*137,352,16,9),(s*130,341,27,8.3),(s*127,320,30,7),(s*127,315,30,1)],10,3)

    pivot('Thigh'+label,(s*45,333,0),'Hips')
    form('pants',[(253,42,47,s*53),(294,46,53,s*51),(335,42,52,s*44),
                  (354,38,44,s*42),(366,23,27,s*42)],20,.8,2)
    form('cuff',[(238,44,46,s*56),(242,48,50,s*56),(266,48,51,s*53),
                 (270,44,49,s*53)],24,.85,2)
    box('pants',(s*92,305,4),(13,34,28),.74)
    box('cuff',(s*102,323,5),(9,13,29),.75)
    roundel('brass',(s*109,321,16),(3,4.8,4.8))
    line('thread',[(s*106,278,6,1),(s*106,312,6,1)],6,1)
    form('skin',[(218,21,21,s*54),(231,28,27,s*54),(262,30,31,s*54)],16)
    pivot('Shin'+label,(s*54,234,0),'Thigh'+label)
    form('skin',[(137,24,26,s*62),(173,30,32,s*61,-3),(195,31,31,s*59,-3),
                 (221,27,27,s*55),(239,28,28,s*54),(258,19,21,s*54)],20,1,2)
    form('wool',[(89,27,30,s*62),(112,28,30,s*62),(122,32,32,s*62),(133,30,30,s*62),
                 (146,34,34,s*62),(156,33,33,s*62),(159,28,28,s*62)],24,.94,2)
    pivot('Boot'+label,(s*62,82,0),'Shin'+label)
    f = s*62
    form('sole',[(4,39,71,f,24),(8,44,75,f,24),(20,44,75,f,24),(23,42,73,f,24)],28,.63)
    for z in (-35,-16,11,30,52,77):
        box('leather',(f,4,z),(32 if z in (-35,77) else 39,4,6),.45,12)
    form('boot',[(20,40,72,f,24),(37,40,70,f,23),(53,37,64,f,19),(76,34,45,f,4),
                 (92,34,40,f,0),(108,32,36,f)],24,.68,2)
    form('leather',[(77,34,37,f),(84,38,42,f),(105,39,42,f),(111,34,40,f)],20,.83,2)
    form('toe',[(21,40,34,f,63),(35,39,33,f,63),(51,33,29,f,61),
                (58,23,20,f,58),(62,8,9,f,53)],20,.76,2)
    for j in range(3):
        y,z = 57+14*j,64-10*j
        for e in (-1,1):
            line('tan',[(f-23*e,y-2,z-7,2.1),(f,y+4,z-1,2.4),(f+23*e,y+10,z-11,2.1)],7)
            roundel('brass',(f+23*e,y,z-9),(4,4,2.5),8,6)
    for e in (-1,1):
        line('tan',[(f,93,49,2.6),(f+e*22,102,48,2.2),(f+e*28,88,46,2.2),
                    (f+e*18,86,49,2.2),(f,93,49,2.6),(f+e*12,70,61,1.9)],7,3)
    roundel('tan',(f,93,49),(6,5,5))

pivot('Head',(0,629,2),'Coat')
# An elliptical jaw flows into the cheeks. Facial landmarks are
# sampled from this same surface so the nose, mouth and lashes remain
# attached when viewed in profile.
contours = profile([
    (627,2,3,45),(629,12,17,44),(635,26,35,38),(644,41,49,29),
    (656,54,60,21),(671,64,66,16),(683,68,67,15),
    (702,68,69,12),(729,71,70,9),(755,68,65,5),(788,39,36,3),
    (796,6,8,4)],5)
def relief(x,y):
    def bump(cx,cy,w,h):
        return exp(-((abs(x)-cx)/w)**2-((y-cy)/h)**2)
    return (3.3*bump(43,674,18,15)-1.6*bump(31,699,14,11)
            +2.2*bump(0,689,8,15)+5.4*bump(0,676,7.1,5.8)
            +2.3*bump(5,674,4,3)+1.65*bump(0,652,19,9))
def portrait_depth(x,y):
    for a,b in zip(contours,contours[1:]):
        if a[0]<=y<=b[0]:
            u=(y-a[0])/(b[0]-a[0])
            rx,rz,centre=(v+(w-v)*u for v,w in zip(a[1:],b[1:]))
            return centre+rz*sqrt(max(0,1-(x/rx)**2))+relief(x,y)
    raise ValueError((x,y))
rows=[]
for y,w,d,centre in contours:
    row=[]
    for j in range(84):
        a=j*2*pi/84
        x,z=w*sin(a),centre+d*cos(a)
        z+=relief(x,y)*max(0,min(1,cos(a)*2))
        blush=.59*exp(-((abs(x)-42)/19)**2-((y-673)/13)**2) if z>20 else 0
        row.append(point((x,y,z),'skin',1,blush))
    rows.append(row)
join(rows)
for s in (-1,1):
    roundel('skin',(s*68,672,9),(19,22,13),18,10,s*.3)
    roundel('ear',(s*71,673,20),(11,14,5),14,8,s*.25)
    roundel('skin',(s*66,669,24),(6,7,4))
    for x,y,r in [(32,677,1.2),(42,673,1.4),(47,681,1.3),(38,680,.85),(25,673,.9)]:
        roundel('freckles',(s*x,y,portrait_depth(x,y)),(r,r,1.1),8,5)
    line('hair',[(s*x,y,portrait_depth(x,y)+.4,r) for x,y,r in
        [(16,723,1.1),(25,726+s,2.4),(36,728+s,2.6),(45,726,1.69),(53,722,.22)]],10,3)
    roundel('freckles',(s*4.1,673.2,portrait_depth(4.1,673.2)),(1.4,.8,1.1),8,6)
line('lip',[(x,y,portrait_depth(x,y)+.38,r) for x,y,r in
     [(-18,658,.24),(-13,656.7,.84),(0,655,1.04),(12,655.9,.97),(19,660,.25)]],10,4)
pivot('Eyes',(0,697,77),'Head')
for s in (-1,1):
    # Concentric curved patches conform to the cheeks.
    def eye(c,x,y,w,h,depth):
        rings = []
        for k in ((.01,.4,.76,.94,1,1.01) if c=='eye' and w>10 else (.01,.4,.76,.94,1)):
            ring=[]
            for j in range(24):
                a = j*pi/12
                px,py = x+w*k*cos(a),y+h*k*sin(a)
                if c=='eye' and w>10:
                    py+=.082*(px-34)+1.6*abs(cos(a))*sin(a)*k
                z = portrait_depth(px,py)+3.6-.009*(px-34)**2-.012*(py-697)**2+depth-(6 if k>1 else 0)
                ring.append(point((s*px,py,z),c))
            rings.append(ring)
        join(rings,False,s>0)
    eye('eye',33,697,18,13.4,0)
    eye('pupil',31,697,11.1,12.8,.58)
    eye('iris',31,696,9.95,11.5,1)
    eye('honey',31,691.6,8.2,6,1.15)
    eye('pupil',31,699,6.73,9.14,1.55)
    eye('eye',31-4.5*s,702,3.1,2.9,2.2)
    eye('eye',32.5+4.5*s,694,1.15,1.15,2.25)
    line('dark',[(s*x,y,portrait_depth(x,y)+4.3-.009*(x-34)**2-.012*(y-697)**2,r)
                 for x,y,r in [(15,696,.33),(21,707,1.2),(33,711,1.9),(44,709,2.4),
                               (50,703,1.65),(54,703,.26)]],10,4)
    line('hair',[(s*x,y,portrait_depth(x,y)+1.1,r) for x,y,r in
        [(46,689,.24),(39,684,.72),(33,683.2,.57),(27,683,.13)]],8,3)
    line('freckles',[(s*x,y,portrait_depth(x,y)+.88,r) for x,y,r in
        [(19,713,.28),(29,716,.78),(41,716,.72),(48,712,.15)]],8,3)

pivot('Hair',(0,735,0),'Head')
form('dark',[(627,25,24,0,-34),(647,54,39,0,-35),(690,78,64,0,-28),(726,87,84,0,-12),
             (754,87,84,0,-9),(788,63,63,0,-9),(806,21,25,0,-7)],32,1,3)
# Layered whorls, lower hair compact at the nape and upper tufts curling out.
def curl(path,c='hair',normal=(0,0,1)):
    line(c,path,14,3,normal,1,True)
# Tapered sidelocks break the comb line by each ear.
for side in [-1,1]:
    for q in range(3):
        curl([(side*57,764,53,4),(side*(66+q*3),736,54-5*q,7),
              (side*(68-q),707,41+q*3,5),(side*(61+q*3),684-5*q,39,0.32)],
             'dark' if q==2 else 'hair')
for i in range(13):
    a = 1.17+i*(2*pi-2.34)/12
    for layer in range(2):
        path = []
        short = (cos(a)+1)*.5
        radii = ([(31,764,8,8),(77,736,23,19),(85,691,22,14),
                  (71,652,14,11),(54,628,1,1)] if layer==0 else
                 [(9,796,6,5),(49,795,19,16),(82,773,23,20),(97,738,23,17),
                  (92,705,16,13),(81,685,1,1)])
        for k,(r,y,w,d) in enumerate(radii):
            t = k/(len(radii)-1)
            b = a+.17*sin(2.8*i+layer)+.24*(1-t)**2+.12*sin(5*i)*t*t
            y += t*t*(sin(i*14.2)*12+short*62)
            if layer and i%3==0:
                r += t**4*38
                y += t**5*18
            path.append((r*sin(b),y,r*cos(b)-9,w,d))
        curl(path,['hair','lock','hair','hair'][i%4],(sin(a),0,cos(a)))
for s in (-1,1):
    curl([(s*54,768,37,13,9),(s*69,738,34,19,18),(s*69,697,32,14,12),
          (s*61,674,43,1,1)])
    curl([(s*27,793,24,9,7),(s*65,780,49,18,17),(s*94,748,30,16,15),
          (s*112,739,16,11,9),(s*125,749,15,1,1)],'lock')
    curl([(s*6,798,4,6,6),(s*40,803,25,19,15),(s*77,784,14,14,10),
          (s*91,786,10,8,8),(s*95,797,8,1,1)])
curl([(17,792,35,8,8),(-21,792,62,23,18),(-49,764,74,22,14),(-65,721,57,1,1)])
curl([(12,790,37,7,7),(45,781,55,18,17),(66,755,52,19,18),(75,714,49,1,1)],'lock')
curl([(19,793,51,8,8),(39,778,65,19,15),(53,751,73,13,11),(58,720,67,1,1)])
curl([(15,791,46,6,7),(18,778,78,20,15),(11,742,88,14,11),(-12,715,91,1,1)],'lock')
curl([(17,796,38,6,7),(3,790,71,21,15),(-19,761,87,17,15),
      (-44,750,85,11,11),(-62,758,78,1,1)])
curl([(8,799,33,5,5),(-19,807,46,14,13),(-50,786,68,15,12),(-56,766,76,1,1)],'lock')
pivot('Sprout',(9,799,0),'Hair')
curl([(11,790,2,6,6),(9,814,1,10,9),(-2,834,2,10,8),(-18,839,7,7,6),
      (-31,832,10,.9,.8)],'lock')
curl([(12,794,1,7,7),(28,815,0,9,7),(48,823,-4,7,6),(51,837,-9,.8,.8)])

print('Explorer vertices',len(verts),flush=True)
texture = resources / 'ExplorerPalette.png' if export else preview.with_suffix('.png')
write_texture(texture)
mat = bpy.data.materials.new('ExplorerCanvas')
mat.use_nodes = True
tree = mat.node_tree
tex = tree.nodes.new('ShaderNodeTexImage')
tex.image = bpy.data.images.load(str(texture))
shader = tree.nodes.get('Principled BSDF')
tree.links.new(tex.outputs['Color'],shader.inputs['Base Color'])
shader.inputs['Roughness'].default_value = .69

def blender(v):
    return V((v.x,-v.z,v.y))*scale

def probe(i,normal):
    ix,bright = paint[i]
    if not quick:
        pt = verts[i]+normal*.52
        shade = 0
        for d in dirs:
            weight = normal.dot(d)
            if weight > 0:
                distance = bvh.ray_cast(pt,d,65)[3]
                if distance is not None:
                    shade += weight*(1-distance/65)
        bright *= 1-min(.38,shade*1.6/len(dirs))
    return ((bright-.34)/.89,(ix+.5)/stripes)

if not quick:
    bvh = BVHTree.FromPolygons(verts,faces)
    dirs = []
    for i in range(32):
        y = (i+.5)/16-1
        r = sqrt(1-y*y)
        dirs.append(V((r*cos(i*2.4),y,r*sin(i*2.4))))
objects = {}
items = list(parts.items())
for j,(name,(center,parent,start,first)) in enumerate(items):
    end,last = items[j+1][1][2:] if j+1<len(items) else (len(verts),len(faces))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata([blender(v-center) for v in verts[start:end]],[],
                     [tuple(i-start for i in f) for f in faces[first:last]])
    mesh.update()
    mesh.polygons.foreach_set('use_smooth',[True]*len(mesh.polygons))
    uv = mesh.uv_layers.new()
    uvs = [probe(start+k,V((v.normal.x,v.normal.z,-v.normal.y))) for k,v in enumerate(mesh.vertices)]
    uv.data.foreach_set('uv',[x for loop in mesh.loops for x in uvs[loop.vertex_index]])
    obj = bpy.data.objects.new(name,mesh)
    objects[name] = obj
    scene.collection.objects.link(obj)
    if parent:
        obj.parent = objects[parent]
        center = center - parts[parent][0]
    obj.location = blender(center)
    mesh.materials.append(mat)
if export:
    # Unity binds ExplorerPalette at runtime. Even STRIP writes the source image's
    # absolute path into FBX metadata, so export only the UVs and material slot.
    palette = tex.image
    tex.image = None
    bpy.ops.export_scene.fbx(filepath=str(resources/'Explorer.fbx'),object_types={'MESH'},
        apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',
        path_mode='STRIP',bake_anim=False,add_leaf_bones=False)
    tex.image = palette
if preview:
    scene.render.engine = 'BLENDER_EEVEE' if quick else 'CYCLES'
    print('Turnaround engine', scene.render.engine, flush=True)
    if not quick:
        scene.cycles.samples = 32
        scene.cycles.use_denoising = True
    scene.render.resolution_x = 440
    scene.render.resolution_y = 880
    scene.render.resolution_percentage = 100
    scene.view_settings.view_transform = 'Standard'
    scene.world = bpy.data.worlds.new('Daylight')
    scene.world.color = (.68,.68,.68)
    def aim(obj):
        obj.rotation_euler = (V((0,0,.76))-obj.location).to_track_quat('-Z','Y').to_euler()
    for position,power in [((-2,-3,4),300),((3,2,4),450)]:
        bpy.ops.object.light_add(type='AREA',location=position)
        light = bpy.context.object
        light.data.energy = power
        light.data.shape = 'DISK'
        light.data.size = 2.8
        aim(light)
    bpy.ops.object.camera_add()
    cam = scene.camera = bpy.context.object
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = 1.64
    for tag,pos in [('front',(0,-5,.84)),('back',(-1,5,2.1)),('side',(4,-2,.96))]:
        cam.location = pos
        aim(cam)
        scene.render.filepath = str(preview)+'-'+tag+'.png'
        bpy.ops.render.render(write_still=True)
