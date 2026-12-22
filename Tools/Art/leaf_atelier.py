"""Original sculpted canopy sprays, grass and wild banks for the URP cutout pass.
Execute in Blender with --factory-startup -b -P Tools/Art/leaf_atelier.py.
The four one-metre tiles include a clear perimeter for trilinear filtering.
"""
import bpy,math,random
from mathutils import Vector as V
from pathlib import Path
root=Path(__file__).resolve().parents[2]
s=bpy.context.scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete(use_global=False)
R=random.Random(2413); r=R.uniform
points=[];faces=[]; ids=[]
for i,v in enumerate([.22,.36,.48,.65,.74,.87,.96]):
    m=bpy.data.materials.new('Stroke '+str(i))
    m.diffuse_color=(v,v,v,1)
def quad(a,b,c,d,col):
    def edge(p):
        return V((min(cx+.475,max(cx-.475,p.x)),min(cy+.49,max(cy-.49,p.y)),p.z))
    a,b,c,d=map(edge,(a,b,c,d))
    j=len(points);points.extend((a,b,c,d));faces.append((j,j+1,j+2,j+3));ids.append(col)
def stem(a,b,w):
    d=(b-a).normalized();v=V((-d.y,d.x,0))*w
    quad(a-v,a+v,b+v*.43,b-v*.43,0)
def fan(a,angle,length,w,t,grass=False):
    d=V((math.sin(angle),math.cos(angle),0));v=V((d.y,-d.x,0))
    turn=r(-.46,.46)
    def xy(u,f):
        return a+length*(d*u+v*turn*u*u)+v*(f*w*(1-u if grass else math.sin(u*math.pi)**.81))+V((0,0,.007*(1-abs(f))+.02*u))
    for i in range(4):
        u=i/4;x=u+.25
        for h in [-1,1]:
            q=[xy(u,0),xy(u,h),xy(x,h),xy(x,0)]
            quad(*(q if h==1 else reversed(q)),min(6,t+(h==1)+(i==3)))
for cx,cy in [(-.5,.5),(.5,.5)]:
    count=10 if cx>0 else 6
    base=V((cx,cy-.385,.01))
    for j in range(count):
        u=j/count
        angle=(-1 if j%2 else 1)*(1.27-u*.99)
        a=base+V((.013*math.sin(j),u*.45,.006*j))
        end=a+V((math.sin(angle),math.cos(angle),0))*(.31-.086*u)
        stem(base,a,.008);stem(a,end,.006)
        for k in range(6):
            at=a.lerp(end,.11+k*.17)
            d=angle+(-1 if k%2 else 1)*r(.45,1.32)
            along=V((math.sin(d),math.cos(d),0))
            tip=at+along*r(.04,.105)
            stem(at,tip,.003)
            for l in range(4):
                fan(tip,d-.97+l*.64+r(-.23,.23),r(.065,.121),r(.017,.042),R.randrange(1,6))
            if k>1:fan(at,d+.5,r(.08,.13),.038,R.randrange(1,5))
cx,cy=-.5,-.5
for j in range(144):
    a=V((-.5+r(-.26,.26),-.975,.001*j))
    fan(a,r(-.34,.34),r(.21,.89),r(.007,.021),R.randrange(1,6),True)
cx=.5
for j in range(12):
    d=r(-1.26,1.26)
    a=V((.5+r(-.06,.06),-.968,.003*j))
    end=a+V((math.sin(d)*.36,math.cos(d)*r(.42,.74),0))
    stem(a,end,.008)
    for k in range(12):
        for h in [-1,1]:fan(a.lerp(end,.1+.071*k),d*.64+h*1.07,.147-.0087*k,.024-.001*k,R.randrange(1,5))
# Keep all vertices in the originating tile and stop the most extreme bent blades at the perimeter.
mesh=bpy.data.meshes.new('Rowan flora')
mesh.from_pydata(points,[],faces)
for i in range(7):mesh.materials.append(bpy.data.materials['Stroke '+str(i)])
mesh.polygons.foreach_set('material_index',ids)
ob=bpy.data.objects.new('Forest specimens',mesh);s.collection.objects.link(ob)
bpy.ops.object.camera_add(location=(0,0,4))
s.camera=bpy.context.object;s.camera.data.type='ORTHO';s.camera.data.ortho_scale=2
s.world.color=(.55,.55,.55)
bpy.ops.object.light_add(type='SUN',location=(0,0,3),rotation=(.09,.23,0))
bpy.context.object.data.energy=1.65
s.render.film_transparent=True
s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA'
s.render.resolution_percentage=100
s.render.engine='BLENDER_EEVEE'
s.render.resolution_x=s.render.resolution_y=420
s.render.filepath=str(root/'Builds/Art811/Look/Fan.png')
bpy.ops.render.render(write_still=True)
s.render.engine='CYCLES'
s.cycles.samples=3;s.cycles.max_bounces=1;s.cycles.use_denoising=False
s.view_settings.view_transform='Standard'
s.render.resolution_x=s.render.resolution_y=1024
s.render.filepath=str(root/'Assets/Resources/CanopySprays.png')
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Builds/Art811/Sprays.blend'))
bpy.ops.render.render(write_still=True)
