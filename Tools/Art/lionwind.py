"""Bréval wind-rose, 1.52 m across. All coordinates are metres.
Run Blender in background --factory-startup --python Tools/Art/lionwind.py
    -- --proof PATH       EEVEE material and silhouette study, no export
    -- --publish          pack the game mesh into Assets/Resources
    -- --final PATH --cycles-device METAL    optional offline reference
"""
import sys
import struct
from math import cos, sin, pi, sqrt, radians
from pathlib import Path

import bpy
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

bpy.ops.wm.read_factory_settings(use_empty=True)
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
scene=bpy.context.scene
gold,leaf,bronze,shade,patina,deep,hematite,garnet,champagne=range(9)
tones=['e7ad55','ffd885','b86c32','663a26','377570','103b41','251c25','c53728','fff3bb']
mats=[]
def linear(c):
    w=c/255
    return w/12.92 if w<=.04045 else ((w+.055)/1.055)**2.4
for i,c in enumerate(tones):
    metal=bpy.data.materials.new(('Honey brass','Fresh gold','Bronze','Oxide','Copper salts',
                                  'Peacock enamel','Jet','Garnet','Silver gold')[i])
    if metal.node_tree is None:metal.use_nodes=True
    surface=metal.node_tree.nodes['Principled BSDF']
    surface.inputs['Base Color'].default_value=(*map(linear,bytes.fromhex(c)),1)
    surface.inputs['Metallic'].default_value=.76 if i in (gold,leaf,bronze,shade,champagne) else .37
    surface.inputs['Roughness'].default_value=.24 if i in (garnet,deep,leaf) else .366
    mats.append(metal)
verts=[]; faces=[]; slots=[]
def point(p):
    verts.append(tuple(p));return len(verts)-1
def face(ids,material):
    faces.append(ids);slots.append(material)
def ell(pos,rx,ry,rz,material,segments=12,bands=6,angle=0):
    # Oval settings, domed enamel and rivet heads.
    x,y,z=pos
    u=Vector((cos(angle),sin(angle),0));v=Vector((-u.y,u.x,0))
    base=point((x,y,z-rz))
    for j in range(1,bands):
        t=pi*(j/bands-.5)
        center=Vector((x,y,z+rz*sin(t)))
        ring=[]
        for i in range(segments):
            a=i*2*pi/segments
            ring.append(point(center+cos(t)*(u*(rx*cos(a))+v*(ry*sin(a)))))
        for i in range(segments):
            if j==1:face((base,ring[i],ring[i-1]),material)
            else:face((old[i-1],old[i],ring[i],ring[i-1]),material)
        old=ring
    top=point((x,y,z+rz))
    for i in range(segments):face((ring[i-1],ring[i],top),material)
def coin(outline,n=80):
    # Closed turned profile, clockwise on a radial section from the back.
    first=None
    for r,h,c in outline:
        ring=[point((r*cos(j*2*pi/n),r*sin(j*2*pi/n),h)) for j in range(n)]
        if first is None:first=ring
        else:
            for j in range(n):face((prev[j-1],prev[j],ring[j],ring[j-1]),c)
        prev=ring
    a=point((0,0,outline[0][1]));b=point((0,0,outline[-1][1]))
    for j in range(n):
        face((first[j],first[j-1],a),shade)
        face((prev[j-1],prev[j],b),outline[-1][2])
def cable(points,c,n=7,flatten=1):
    # A tapering raised line chasing the casting. Tangents follow the contour.
    for j,(x,y,z,r) in enumerate(points):
        f=Vector(points[min(j+1,len(points)-1)][:3])-Vector(points[max(0,j-1)][:3])
        across=Vector((-f.y,f.x,0)).normalized()
        out=f.cross(across).normalized()
        ring=[point(Vector((x,y,z))+r*(cos(2*pi*k/n)*across+sin(2*pi*k/n)*out*flatten)) for k in range(n)]
        if j==0:face(tuple(reversed(ring)),c)
        else:
            for k in range(n):face((old[k-1],old[k],ring[k],ring[k-1]),c)
        old=ring
    face(tuple(ring),c)
def arabesque(controls,c,n=8,width=6,relief=1):
    def at(t,k):
        a,b,d,e=(p[k] for p in controls)
        return a*(1-t)**3+3*b*t*(1-t)**2+3*d*t*t*(1-t)+e*t**3
    cable([[at(i/n,k) for k in range(4)] for i in range(n+1)],c,width,relief)
def polar(t,r,h):
    return (r*cos(t),r*sin(t),h)
def ray(t,base,peak,spread):
    # Facets alternate bright and burnished, without a painted shadow texture.
    A=polar(t,peak,.026);B=polar(t+.5*spread,base,.083)
    C=polar(t,base-.027,.103);D=polar(t-.5*spread,base,.082)
    E=polar(t,base,.138)
    for left,right,c in [(A,B,leaf),(B,C,gold),(C,D,shade),(D,A,bronze)]:
        face(tuple(point(v) for v in (left,right,E)),c)
coin([(.695,-.145,shade),(.71,-.139,bronze),(.744,-.061,shade),(.75,-.059,gold),
      (.76,-.047,bronze),(.76,.008,shade),(.753,.032,gold),(.744,.038,leaf),
      (.724,.038,gold),(.718,.023,bronze),(.714,.022,shade),(.71,.032,gold),
      (.696,.034,leaf),(.692,.025,bronze),(.691,.016,deep),(.646,.016,deep),
      (.644,.029,bronze),(.637,.038,gold),(.632,.041,leaf),(.625,.031,bronze),
      (.62,.018,deep),(.537,.018,deep),(.48,.059,patina),(.36,.088,shade),(.33,.092,shade)])
for j in range(64):
    t=2*pi*j/64
    if j%8==0:
        ell(polar(t,.668,.025),.023,.023,.017,gold,9,5)
        ell(polar(t,.668,.033),.014,.014,.016,garnet if j%16==0 else deep,8,4)
    else:
        cable([(*polar(t,.658,.019),.007),(*polar(t,.679,.021),.005)],gold,4)
for j in range(16):
    t=j*pi/8
    ray(t,.375,.632 if j%4==0 else .608 if j%2==0 else .534,.375)
    for i in range(2):
        curve=[(*polar(t+.188+i*.042+.085*v,.462+.143*v,.068+.023*sin(v*pi)),.012*(1-.86*v)) for v in (0,.2,.55,.85,1)]
        cable(curve,bronze if i else gold,4)
    # The mane is blown clockwise in two engraved layers. Keep negative
    # spaces between locks so the dark enamel reads at gameplay distance.
    for i in range(2):
        phase=t+i*.186
        length=.436 if i else .49
        form=[(*polar(phase+r,d,h),w) for r,d,h,w in
              [(-.12,.173,.114,.036),(-.22,.287,.158,.077),(.14,.392,.115,.057),(.145,length,.09,.0015)]]
        arabesque(form,bronze if i else gold,7,7,.57)
        if not i:
            arabesque([(x,y,z+(.032 if k in [1,2] else .001),.012 if k==1 else .0025)
                       for k,(x,y,z,w) in enumerate(form)],leaf,6,4,.72)

def face_loft(rows,c,n=24):
    # Rings are measured from the lower lip to the brow. Flattened temples
    # make room for engraved whiskers and the swept locks of the mane.
    for j,(y,r,base,relief) in enumerate(rows):
        ring=[]
        for i in range(n):
            phi=i*2*pi/n
            x=r*sin(phi)
            z=base+relief*cos(phi)
            ring.append(point((x,y,z)))
        if j:
            for i in range(n):face((old[i-1],old[i],ring[i],ring[i-1]),c)
        else:face(tuple(reversed(ring)),c)
        old=ring
    face(tuple(ring),c)
face_loft([(-.281,.055,.118,.028),(-.244,.125,.148,.067),(-.167,.162,.152,.08),
           (-.084,.225,.146,.081),(.031,.224,.155,.068),(.136,.203,.143,.085),
           (.218,.164,.154,.056),(.265,.107,.156,.04),(.276,.028,.155,.026)],gold)
for s in [-1,1]:
    def E(x,y,z,w,h,d,c,a=0):ell((x*s,y,z),w,h,d,c,12,6,a*s)
    def stroke(points,c,flat=.64):
        arabesque([(x*s,y,z,r) for x,y,z,r in points],c,8,7,flat)
    E(.197,.18,.145,.083,.099,.038,bronze,-.57)
    E(.199,.195,.171,.052,.058,.019,shade,-.49)
    E(.199,.193,.186,.03,.042,.015,gold,-.49)
    # Continuous tear ridge and temple point, each with a burnished return.
    stroke([(.066,.029,.219,.018),(.099,-.051,.222,.064),
            (.244,-.016,.191,.083),(.239,.113,.135,.001)],bronze)
    stroke([(.039,.026,.232,.018),(.13,-.094,.244,.048),
            (.245,.03,.192,.043),(.232,.096,.17,.003)],gold)
    stroke([(.092,-.079,.229,.029),(.225,-.021,.218,.074),
            (.232,-.134,.178,.042),(.2,-.18,.139,.001)],leaf)
    stroke([(.076,-.145,.233,.028),(.166,-.133,.21,.052),
            (.168,-.192,.177,.045),(.137,-.244,.139,.001)],bronze)
    E(.103,.055,.228,.078,.036,.018,shade,.32)
    E(.103,.055,.242,.051,.021,.015,hematite,.29)
    E(.097,.055,.251,.021,.016,.009,leaf)
    E(.093,.056,.257,.007,.012,.007,deep)
    stroke([(.018,.078,.24,.028),(.092,.078,.268,.041),
            (.121,.149,.244,.037),(.206,.13,.173,.002)],leaf)
    stroke([(.012,.076,.211,.012),(.06,.131,.242,.02),
            (.098,.206,.196,.041),(.16,.239,.166,.002)],bronze)
    stroke([(.066,.021,.219,.016),(.052,-.034,.26,.018),
            (.138,-.048,.256,.009),(.158,-.112,.259,.001)],bronze)
    # Lip rolls, follicle marks, curves below the nose.
    E(.056,-.135,.259,.095,.07,.055,leaf,-.182)
    for j in range(3):
        E(.051+.022*j,-.141+.019*(j%2),.313-j*.0015,.0048,.0042,.0048,bronze)
    stroke([(0,-.163,.316,.005),(.022,-.201,.301,.013),
            (.097,-.203,.283,.011),(.139,-.169,.252,.002)],shade)
    stroke([(.147,.132,.196,.016),(.23,.205,.204,.069),
            (.296,.026,.163,.039),(.355,.004,.106,.001)],gold)
ell((0,-.212,.23),.103,.067,.057,gold)
face_loft([(-.118,.054,.246,.046),(-.073,.069,.264,.042),
           (-.015,.043,.239,.048),(.075,.039,.219,.041),(.107,.02,.212,.024)],gold,16)
face_loft([(-.152,.016,.308,.013),(-.122,.04,.317,.021),(-.096,.067,.308,.029),
           (-.088,.058,.308,.021),(-.08,.026,.305,.012)],shade,16)
for s in (-1,1):ell((s*.042,-.109,.329),.019,.008,.005,hematite,8,4,s*.22)
arabesque([(0,.09,.238,.016),(-.013,.188,.23,.032),(.047,.254,.202,.033),(.005,.332,.165,.001)],leaf)
mesh=bpy.data.meshes.new('Bréval • chased brass')
mesh.from_pydata(verts,[],faces)
if mesh.validate(verbose=True):raise ValueError('invalid mesh')
mesh.update()
for m in mats:mesh.materials.append(m)
for poly,swatch in zip(mesh.polygons,slots):
    poly.material_index=swatch
    poly.use_smooth=True
obj=bpy.data.objects.new('Where the south wind turns',mesh)
scene.collection.objects.link(obj)
mesh.calc_loop_triangles()
print(f'Lionwind relief | {len(verts)} vertices, {len(mesh.loop_triangles)} triangles',flush=True)

def packed_mesh():
    # Blender +Z faces the lens. Flip depth and winding for the south
    # face in Unity. Split vertices only at a colour boundary.
    tree=BVHTree.FromPolygons(verts,faces)
    def tint(vertex):
        # Bake the dark edge of chasing into the real-time palette. No
        # texture or scene-specific material is needed in the player.
        n=vertex.normal
        u=n.orthogonal().normalized()
        v=n.cross(u)
        cavity=0
        for i in range(7):
            t=2*pi*i/7
            d=(n*.65+u*cos(t)+v*sin(t)).normalized()
            dist=tree.ray_cast(vertex.co+n*.001,d,.069)[3]
            if dist is not None:cavity+=1-dist/.069
        return 1.03-.055*cavity
    vbytes=bytearray(); ibytes=bytearray(); lookup={}
    for triangle in mesh.loop_triangles:
        c=triangle.material_index
        if triangle.area<1e-10:
            raise ValueError(('collapsed fillet',tuple(triangle.vertices)))
        if sum(mesh.vertices[i].normal.dot(triangle.normal) for i in triangle.vertices)<0:
            raise ValueError(('folded chase',tuple(triangle.vertices)))
        ids=[]
        for i in reversed(triangle.vertices[:]):
            if (i,c) not in lookup:
                vertex=mesh.vertices[i]
                x,y,z=vertex.co
                nx,ny,nz=vertex.normal
                if vertex.normal.length<.9:raise ValueError(('empty normal',i))
                lookup[i,c]=len(lookup)
                vbytes.extend(struct.pack('<3h3b',round(x*32767),round(y*32767),round(-z*32767),
                                          round(nx*127),round(ny*127),round(-nz*127)))
                channel=tint(vertex)
                vbytes.extend(min(255,round(channel*value)) for value in bytes.fromhex(tones[c]))
            ids.append(lookup[i,c])
        ibytes.extend(struct.pack('<3H',*ids))
    return struct.pack('<4sHH',b'LWF1',len(lookup),len(mesh.loop_triangles))+vbytes+ibytes
exported=packed_mesh()
if '--publish' in args:
    path=Path(__file__).resolve().parents[2]/'Assets'/'Resources'/'LionwindSeal.bytes'
    path.write_bytes(exported)
    print(f'{path}  {len(exported)} bytes')

def aim(node):
    node.rotation_euler=(Vector((0,0,.095))-node.location).to_track_quat('-Z','Y').to_euler()
def light(p,size,power,color):
    bpy.ops.object.light_add(type='AREA',location=p)
    lamp=bpy.context.object
    lamp.data.energy=power
    lamp.data.shape='DISK'
    lamp.data.size=size
    lamp.data.color=color
    aim(lamp)
def render(proof,output):
    scene.render.engine='BLENDER_EEVEE' if proof else 'CYCLES'
    if not proof:
        scene.cycles.samples=44
        scene.cycles.use_denoising=True
    scene.render.resolution_x=scene.render.resolution_y=820 if proof else 1440
    scene.render.resolution_percentage=100
    scene.world=bpy.data.worlds.new('Overcast')
    scene.world.color=(.25,.27,.29)
    bpy.ops.mesh.primitive_plane_add(size=8,location=(0,0,-.162))
    back=bpy.context.object
    back.data.materials.append(mats[deep])
    bpy.ops.object.camera_add(location=(.267,-.576,5.4))
    cam=scene.camera=bpy.context.object
    cam.data.type='ORTHO'
    cam.data.ortho_scale=1.812
    z=(cam.location-Vector((0,0,.095))).normalized()
    x=Vector((0,1,0)).cross(z).normalized()
    cam.rotation_euler=Matrix((x,z.cross(x),z)).transposed().to_euler()
    light((-1.2,1.6,2),1.59,167,(1,.87,.68))
    light((1.22,.29,.43),.78,75,(.55,.74,1))
    light((.6,-1.61,1.6),1.1,57,(1,.73,.43))
    scene.render.filepath=output
    bpy.ops.render.render(write_still=True)

for flag in ['--proof','--final']:
    if flag in args:render(flag=='--proof',args[args.index(flag)+1])
