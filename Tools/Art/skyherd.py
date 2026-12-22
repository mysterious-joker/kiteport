"""Original Neral sky ox • authored cross sections, combed coat and split hooves.
Run Blender -b --factory-startup --python-exit-code 1 -P Tools/Art/skyherd.py --
The small .bytes file contains evaluated meshes for five independent pivots.
"""
import bpy, bmesh, random, math, struct, sys
from pathlib import Path
from mathutils import Vector
from math import pi, sin, cos
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Assets/Resources/SkyOx.bytes'
bpy.ops.wm.read_factory_settings(use_empty=True)
V=Vector
def v(x,y,z):return V((x,y,z))
up=v(0,1,0)
def point(p):return (p.x,p.z,p.y)
def shade(hexval,f):
    return tuple(min(255,round(((hexval>>i)&255)*f)) for i in (16,8,0))
class Sculpt:
    def __init__(self,name):
        self.name=name;self.verts=[];self.faces=[];self.palette=[]
    def band(self,N,rings):
        start=len(self.verts)
        for j,ring in enumerate(rings):
            for i,(p,tint,wind) in enumerate(ring):
                self.verts.append(point(p));self.palette.append((*tint,min(255,int(wind*255))))
                if j:
                    a=start+N*(j-1)+i;b=start+N*(j-1)+(i+1)%N
                    self.faces.append((a,b,b+N,a+N))
        a=len(self.verts)-N
        self.faces.extend([tuple(range(start+N-1,start-1,-1)),tuple(range(a,a+N))])
    def spine(self,rows,c,n=24):
        rings=[]
        for j,(z,y,w,h) in enumerate(rows):
            row=[]
            for i in range(n):
                a=2*pi*i/n
                p=v(w*cos(a),y+h*sin(a),z)
                row.append((p,shade(c,.82+.175*sin(a)),0))
            rings.append(row)
        self.band(n,rings)
    def brush(self,path,r,c,n=7,flat=1,flow=0,tip=None):
        path=list(map(V,path));rings=[]
        if flow and n>=5 and len(path)>3:
            # Round the comb at each bend, preserve point contact at the tips.
            interp=[];rad=[]
            for i in range(len(path)-1):
                a,b,sample,d=path[max(0,i-1)],path[i],path[i+1],path[min(len(path)-1,i+2)]
                interp.extend([b,(b+sample)*.5625-(a+d)*.0625])
                rad.extend([r[i],.5*(r[i]+r[i+1])])
            path=interp+[path[-1]];r=rad+[r[-1]]
        for i,p in enumerate(path):
            d=(path[min(i+1,len(path)-1)]-path[max(i-1,0)]).normalized()
            a=d.cross((0,0,1) if abs(d.z)<.91 else (0,1,0)).normalized()
            if i and a.dot(ref)<0:a=-a
            ref=a;b=d.cross(a)
            f=i/(len(path)-1)
            rings.append([(p+(a*cos(k*2*pi/n)+b*sin(k*2*pi/n)*flat)*r[i],shade(c if tip is None or f<.76 else tip,.73+.245*f+.081*sin(k*pi*2/n)),flow*f*f) for k in range(n)])
        self.band(n,rings)
    def stone(self,p,s,c,n=10):
        rings=[]
        for j in range(7):
            t=(j-3)*1.564/3
            rings.append([(V(p)+v(cos(i*pi*2/n)*cos(t)*s[0],sin(i*pi*2/n)*cos(t)*s[1],sin(t)*s[2]),shade(c,.97),0) for i in range(n)])
        self.band(n,rings)
    def export(self,f,location,show=True):
        mesh=bpy.data.meshes.new(self.name);mesh.from_pydata(self.verts,[],self.faces)
        bm=bmesh.new();bm.from_mesh(mesh)
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
        bm.to_mesh(mesh);bm.free()
        mesh.update();mesh.calc_loop_triangles()
        ob=bpy.data.objects.new(self.name,mesh);bpy.context.collection.objects.link(ob);ob.location=point(V(location))
        col=mesh.color_attributes.new(name="Wool",type="BYTE_COLOR",domain="POINT")
        for i,colour in enumerate(self.palette):col.data[i].color_srgb=tuple(x/255 for x in (*colour[:3],255))
        mesh.materials.append(material)
        for face in mesh.polygons:face.use_smooth=True
        print("SKY OX",self.name,len(mesh.vertices),len(mesh.loop_triangles))
        f.write(struct.pack('<ii',len(mesh.vertices),len(mesh.loop_triangles)))
        for i,u in enumerate(mesh.vertices):
            f.write(struct.pack('<6f4B',*point(u.co),*point(u.normal),*self.palette[i]))
        for tr in mesh.loop_triangles:
            f.write(struct.pack('<3H',*reversed(tr.vertices)))
        if not show:bpy.data.objects.remove(ob,do_unlink=True)
        return ob
material=bpy.data.materials.new("Cloud wool");material.use_nodes=True
tree=material.node_tree
node=tree.nodes.new('ShaderNodeVertexColor');node.layer_name='Wool'
tree.links.new(node.outputs['Color'],tree.nodes.get('Principled BSDF').inputs['Base Color'])
wool=(0x693f35,0x76473b,0x905f47,0x805548,0x503337,0x986d54)
def build(f,lo):
    rng=random.Random(740584)
    R=rng.uniform;pick=rng.choice
    body=Sculpt("Cumulus coat");head=Sculpt("Moon crescents");thigh=Sculpt("Haunch");shin=Sculpt("Pastern");tail=Sculpt("Swatter")
    body.spine([(-1.62,1.23,.07,.19),(-1.48,1.36,.48,.47),(-1.09,1.36,.72,.71),(-.46,1.27,.79,.79),(.12,1.37,.82,.88),(.74,1.46,.77,.96),(1.08,1.41,.60,.78),(1.38,1.46,.34,.48),(1.48,1.45,.09,.22)],0x774939)
    # Shoulder shawl. Locks overlap in three bands and trail behind the stride.
    for side in (-1,1):
        for k in range(1 if lo else 3):
            row=15 if lo else 41
            for j in range(row):
                z=-1.39+2.65*(j+R(-.32,.32))/row
                outer=1-max(0,abs(z)-.91)*.51
                x=(.738+.037*cos(z*2.4))*outer
                cap=1.93+.38*math.exp(-((z-.68)/.67)**2)
                y=cap-R(.04,.32)-.27*k
                end=R(.23,.74)+.25*k
                root=v(side*x*.44,y,z);wide=.23 if lo else R(.074,.135)
                tailZ=R(-.63,-.16)
                body.brush([root,v(side*x*.91,y-.24,z+.03),v(side*(x+.068+.026*k),y*.42+end*.58,z-.02),v(side*(x+.095+.027*k),end+.13,z+tailZ*.59),v(side*(x+R(-.09,.09)),end,z+tailZ)],[wide*.49,wide,wide*.87,wide*.42,.006],pick(wool[1:]) if k==2 else pick(wool),4 if lo else 6,.52,.19)
        for k in range(10 if lo else 34):
            z=R(-1.24,1.08);h=2.02+.36*math.exp(-((z-.61)/.76)**2)
            p=v(side*R(.02,.25),h-.22,z)
            body.brush([p,p+v(side*.09,.22,0),p+v(side*.23,.29,-.15),p+v(side*.36,.18,-.39)],[.106,.135,.097,.008],pick(wool),5,.67,.17)
    # The face hangs lower than the hump. The muzzle is broader than the orbital bridge.
    head.spine([(-.35,.1,.29,.34),(-.09,.01,.48,.53),(.17,-.016,.498,.556),(.43,-.09,.422,.48),(.63,-.218,.323,.334),(.88,-.39,.316,.246),(.975,-.39,.199,.164)],0x6b403a)
    head.stone((0,-.397,.91),(.335,.193,.196),0x523739,15)
    head.stone((0,-.53,.846),(.257,.104,.169),0x80504b,14)
    for side in (-1,1):
        head.stone((side*.156,-.36,1.069),(.062,.045,.022),0x231c28)
        head.stone((side*.342,-.07,.529),(.092,.062,.059),0x291a19,14)
        head.stone((side*.367,-.062,.564),(.045,.043,.027),0xbb713a)
        head.stone((side*.371,-.062,.581),(.037,.031,.022),0x1c1113)
        head.stone((side*.367,-.048,.602),(.012,.011,.009),0xfffbdd)
        head.brush([(side*.25,.022,.596),(side*.36,.038,.556),(side*.447,.023,.441)],[.022,.063,.043],0x8a5640,7)
        head.brush([(side*.34,.063,.048),(side*.57,-.02,.091),(side*.78,-.104,.14)],[.118,.178,.01],0x6d4237,8,.48)
        path=[];r=[]
        for i in range(18):
            t=i/17
            path.append(v(side*(.327+.84*sin(t*1.855)),.292+.91*t*t-.23*sin(pi*t),.15-.42*t+.31*sin(2*pi*t)))
            r.append(.216*(1-t**1.27)+.006+.013*sin(t*63)*(1-t))
        head.brush(path,r,0xd4a378,9 if lo else 17,.95,0,0x473242)
        for i in range(10 if lo else 41):
            p=v(side*R(.092,.29),R(.28,.44),R(.11,.52))
            z=R(.15,.6)
            head.brush([p,p+v(side*.137,.074,.038),v(side*.53,.04,z-.114),v(side*.523,R(-.64,-.21),z-.181)],[.084,.117,.102,.008],pick(wool),5,.58,.21)
        for i in range(6 if lo else 22):
            p=v(side*R(.02,.26),R(.37,.52),.355)
            head.brush([p,p+v(.059,.121,.082),p+v(-.077,.096,.25),p+v(R(-.09,.13),R(-.48,-.22),.36)],[.096,.129,.071,.004],pick(wool[1:]),5,.64,.16)
    for i in range(8 if lo else 22):
        x=R(-.23,.23)
        head.brush([(x,-.29,.364),(x,-.49,.413),(x,-.65,.377),(x,-R(.72,1.03),.211)],[.074,.089,.058,.009],pick(wool),5,.81,.21)
    thigh.brush([(0,.24,.019),(0,0,0),(0,-.29,.069),(0,-.51,0)],[.176,.192,.151,.119],0x573538,10)
    shin.brush([(0,.09,0),(0,-.084,0),(0,-.29,-.052),(0,-.41,0)],[.119,.098,.071,.086],0x865542,10)
    for side in (-1,1):
        shin.brush([(side*.048,-.385,.024),(side*.051,-.443,.04),(side*.056,-.498,.052)],[.063,.082,.089],0x241b24,9,1.61)
    for j in range(6 if lo else 16):
        x=R(-.12,.12)
        tail.brush([(0,0,0),(x,-.416,-.23),(x,-.877,-.29),(x*1.37,-1.236,-.43)],[.071,.089,.128,.007],pick(wool),5,.61,.31)
    body.export(f,(0,0,0),not lo)
    head.export(f,(0,1.49,1.18),not lo)
    tail.export(f,(0,1.69,-1.485),not lo)
    for mesh,y in [(thigh,1),(shin,.5)]:
        ob=mesh.export(f,(-.45,y,-.97),not lo)
        if not lo:
            for x,z in [(.45,-.97),(.45,.8),(-.45,.8)]:
                copy=ob.copy();bpy.context.collection.objects.link(copy);copy.location=point(v(x,y,z))
with OUT.open('wb') as file:
    for low in (False,True):build(file,low)
if '--preview' in sys.argv:
    bpy.ops.object.camera_add(location=(4.,5.,2.2));cam=bpy.context.object
    cam.rotation_euler=(v(0,0,1.37)-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.lens=48
    sc=bpy.context.scene;sc.camera=cam;sc.world=bpy.data.worlds.new("Haze");sc.world.color=(.52,.55,.6)
    bpy.ops.object.light_add(type='SUN',location=(4,3,6));bpy.context.object.data.energy=3.4
    bpy.context.object.rotation_euler=(.6,.59,0)
    bpy.ops.object.light_add(type='AREA',location=(1.,4.,3.));bpy.context.object.data.energy=370;bpy.context.object.data.shape='DISK';bpy.context.object.data.size=5;bpy.context.object.rotation_euler=(v(0,0,1)-bpy.context.object.location).to_track_quat('-Z','Y').to_euler()
    sc.render.engine='BLENDER_EEVEE';sc.render.resolution_x=680;sc.render.resolution_y=500
    sc.render.resolution_percentage=100;sc.render.filepath=str(ROOT/"Builds/Watershed/Cloud/Ox.png")
    bpy.ops.render.render(write_still=True)
