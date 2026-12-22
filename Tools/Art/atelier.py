"""Build native Neral skins from Player.glb and the local Lumière study.
For Vey place a copy of the supplied Vey.blend under Builds/DesignReview/Lumiere/.
blender -b -t 4 --factory-startup --python-exit-code 1 -P Tools/Art/atelier.py -- Player Vey
The imported rest frame is Y up, positive Z forward. Weights and eyelids are
authored here, before import, so scene loads need no geometry processing.
"""
import io, math, json, struct, sys
from pathlib import Path
import bpy
import numpy as np

ROOT=Path(__file__).resolve().parents[2]
SOURCE=ROOT/'Builds/DesignReview/Atelier/Review'
OUT=ROOT/'Assets/Resources'
def ease(v):
    t=np.clip(v,0,1)
    return t*t*(3-2*t)
def anyof(s,*args):
    return any(k in s for k in args)
def unit(v):
    return v/np.maximum(1e-9,np.linalg.norm(v,axis=-1,keepdims=True))
def field(seq,attr,n,dtype='f'):
    a=np.empty(len(seq)*n,dtype)
    seq.foreach_get(attr,a)
    return a.reshape(-1,n)

class Skin:
    def __init__(self,player):
        self.player=player
        self.bones={}
        # Joint centres are measured in the rest pose, not world coordinates.
        def add(name,parent,x,y,z):
            self.bones[name]=(list(self.bones).index(parent) if parent else -1,x*.001,y*.001,z*.001)
        add('Hips',None,0,446 if player else 532,0)
        add('Coat','Hips',0,484 if player else 611,0)
        add('Head','Coat',0,766 if player else 789,0)
        add('Hair','Head',0,859 if player else 874,0)
        add('Sprout','Hair',0,923,0)
        add('Pack','Coat',0,683,-74)
        for side,s in [('A',-1),('B',1)]:
            add('Sleeve'+side,'Coat',s*(92 if player else 88),669 if player else 713,1)
            add('Elbow'+side,'Sleeve'+side,s*(125 if player else 120),565 if player else 594,1)
            add('Thigh'+side,'Hips',s*(50 if player else 46),441 if player else 510,0)
            add('Shin'+side,'Thigh'+side,s*(58 if player else 44),256 if player else 283,8)
            add('Boot'+side,'Shin'+side,s*(63 if player else 46),112,0)
        add('Train','Hips',0,587,0)
    def bind(self,name,p):
        x,y,z=p.T
        h=y*1000
        b=self.player
        names=list(self.bones)
        # Two interpolated influences along each cut of cloth. Rigid hardware
        # follows its carrier. Paired limbs keep their identities at the crotch.
        def bind(a,other=None,t=0):
            i=np.full(len(p),names.index(a))
            j=np.full(len(p),names.index(other or a))
            return np.column_stack([i,j,np.broadcast_to(t,(len(p),))])
        side='A' if x.mean()<0 else 'B'
        if anyof(name,'Twist','Flyaways','Swept locks','Hairline','Layered waves','hair |'):
            return bind('Head','Hair',ease((h-819)/95) * (.44 if b else .53))
        if anyof(name,'Lid','cornea','portrait','Lash','brows','helix','filigree','aquamarine','Eyelid'):
            return bind('Head')
        if anyof(name,'fingers','hand','cuff','sleeve'):
            return bind('Sleeve'+side,'Elbow'+side,ease(((565 if b else 594)+31-h)/62))
        if 'boot' in name:
            return bind('Boot'+side,'Shin'+side,ease((h-113)/65))
        if 'calf' in name:
            return bind('Shin'+side,'Thigh'+side,ease((h-225)/62))
        if 'shorts' in name:
            return bind('Thigh'+side,'Hips',ease((h-428)/50))
        if 'satchel' in name:return bind('Pack')
        if anyof(name,'Skirt','Bias binding','Patched','Star chart'):
            return bind('Hips','Train',1-ease((h-181)/402))
        if 'neck' in name.lower():
            return bind('Coat','Head',ease((h-(740 if b else 750))/47)*ease((.054-np.abs(x))/.022)*ease((.054-np.abs(z))/.023))
        if 'bomber' in name:return bind('Hips','Coat',ease((h-480)/65))
        return bind('Coat')

def target(name,far):
    # Absolute triangle budgets. Avoid reducing the closed eye and iris separately.
    if anyof(name,'Twist','Wool','Strand highlights','Flyaways'):return 0
    if 'cornea' in name:return 9999
    for substrings,near,nfar in [
        (('Lash fan','Chestnut brows'),550,0),
        (('Lid margin','Lid fold'),330,0),
        (('portrait',),21700,4800),
        (('Hairline','helix'),1040,180),
        (('Layered waves',),36800,6200),
        (('Swept locks',),31500,5900),
        (('filigree',),6400,1300),
        (('boot',),3700,760),
        (('Skirt',),11500,1900),
        (('sleeve','cuff'),2100,350),
        (('brushed border',),6600,800),
        (('Bias binding','mantle','bomber'),5100,1100),
        (('satchel',),5150,1300)
    ]:
        if anyof(name,*substrings):return nfar if far else near
    return 430 if far else 2450

def material_group(material):
    name=material['name'].lower()
    info=material.get('pbrMetallicRoughness',{})
    metal=info.get('metallicFactor',1.)
    kind=(3 if 'irises' in name else
          2 if anyof(name,'hair','windfall') else
          1 if anyof(name,'portrait','skin','earthen','freckles','eyelid','nail') else
          4 if metal>.3 or anyof(name,'jewel','aqua','quartz','pearl','facet') else 0)
    def img(field):
        return gltf['textures'][field['index']]['source'] if field else -1
    tex=img(info.get('baseColorTexture'))
    norm=img(material.get('normalTexture'))
    return (kind,tex,norm),info.get('baseColorFactor',[1.,1.,1.,1.])[:3]

def expression(name,p,boy,look):
    # One eyelid follows the rim of each curved cornea. Closing the eye must
    # cover the pigment on the skin underneath, not just compress an eyeball.
    blink=np.zeros_like(p)
    word=np.zeros_like(p)
    x,y,z=p.T
    H=.752 if boy else .781
    Y=.309 if boy else .332
    X=.351 if boy else .339
    u=np.abs(x)/X*1000
    v=655-(y-H)/Y*1000
    if 'Lash' in name or 'Lid' in name:
        upper=name.split('.')[-1] not in ['001','003']
        t=np.clip((u-44)/89,0,1)
        w=np.sin(np.pi*t)**.70
        if upper:
            blink[:,1]=-Y*(.044 if boy else .040)*w
            blink[:,2]=.0016*w
        else:
            blink[:,1]=Y*.002*w
    if 'portrait' in name:
        d=v-(561.3-16.4*np.minimum(u/79,1.2)**2.36)
        lower=ease((d+4.)/10.)
        a=ease((z-.02)/.028)*np.exp(-(u/59)**3-(d/41)**2)
        word[:,1]=a*(.00062-.0048*lower)
        word[:,0]=-x*a*.076
        word[:,2]=a*.00064
        word[:,1]-=.0013*np.exp(-((v-613)/26)**2-(u/65)**2)*ease(z/.04)
    if 'brow' in name:word[:,1]=.00175
    return np.column_stack([blink,word,look])

def add_lid(p,b):
    # Duplicate corneal topology as a skin shutter. A half-blink corrective
    # keeps it clear of the bulging lens throughout its arc.
    x,y,z=p.T
    k=np.round(x,6);_,inv=np.unique(k,return_inverse=True)
    top=np.zeros(int(inv.max())+1);np.maximum.at(top,inv,y)
    bottom=top.copy();np.minimum.at(bottom,inv,y)
    front=np.zeros_like(top);np.maximum.at(front,inv,z)
    upper=top[inv];u=np.clip((np.abs(x)-.015)/.031,0,1)
    curve=np.sin(u*np.pi)**.67
    start=p.copy();start[:,1]=upper+.00018+(y-upper)*.017
    start[:,2]=front[inv]-.0035*curve-.00085+(upper-y)*.26
    close=p.copy();close[:,2]=front[inv]+.00036
    close[:,1]=upper+(y-upper)*1.06-.00005
    open_delta=close-start
    # Soft socket shadow and lash line travel with the leading edge.
    depth=np.clip((upper-y)/np.maximum(upper-bottom[inv],.0001),0,1)
    tone=np.array([.51,.196,.114] if b else [.56,.246,.183])
    shade=(.96-.24*(2*depth-1)**2)*(1-.86*ease((depth-.89)/.08))
    return start,open_delta,shade[:,None]*tone

def piece(o,s,far,groups):
    name=o.name
    limit=target(name,far)
    if not limit:return
    mesh=o.data
    # Each plume consists of a ribbon quad followed by a tip. Keep whole
    # plumes in the close mesh instead of decimating them to floating triangles.
    if 'brushed border' in name:
        import bmesh
        bm=bmesh.new();bm.from_mesh(mesh)
        tuft=[f for f in bm.faces if f.material_index!=0]
        bmesh.ops.delete(bm,geom=[f for i,f in enumerate(tuft) if far or (i//3)%5],context='FACES')
        bm.to_mesh(mesh);bm.free();mesh.update()
        if not far:limit=len(mesh.loop_triangles)
    if len(mesh.loop_triangles)>limit*1.06:
        mod=o.modifiers.new('Silhouette budget','DECIMATE')
        mod.ratio=limit/len(mesh.loop_triangles)
        mod.use_collapse_triangulate=True
        bpy.context.view_layer.update()
        mesh=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
    # Reflect from Blender coordinates to Unity character space.
    M=np.array(o.matrix_world)[[0,2,1],:]*np.array([[-1],[1],[-1]])
    a=M[:,:3];pos=field(mesh.vertices,'co',3)@a.T+M[:,3]
    eye='cornea' in name
    look=np.zeros_like(pos)
    if eye and mesh.shape_keys:
        offset=field(mesh.shape_keys.key_blocks[1].data,'co',3)-field(mesh.vertices,'co',3)
        look=(offset@a.T)*-.77
    # Some meshes have loop normal/UV discontinuities. Weld corners only if
    # the source vertex, material, UV and shading normal all agree.
    loop=field(mesh.loops,'vertex_index',1,'i')[:,0]
    normals=unit(field(mesh.corner_normals,'vector',3)@np.linalg.inv(a))
    uv=field(mesh.uv_layers.active.data,'uv',2) if mesh.uv_layers.active else np.zeros((len(loop),2))
    tri=field(mesh.loop_triangles,'loops',3,'i')[:,::-1]
    mats=field(mesh.loop_triangles,'material_index',1,'i')[:,0]
    weights=s.bind(name,pos)
    face=anyof(name,'Lash','Lid','brow','cornea','portrait')
    for mi in np.unique(mats):
        material=mesh.materials[int(mi)].name
        key,c=material_group(lookup[material])
        corners=tri[mats==mi].ravel()
        data=np.column_stack([loop[corners],uv[corners],np.round(normals[corners],4)])
        _,pick,idx=np.unique(data,axis=0,return_index=True,return_inverse=True)
        sel=corners[pick];vs=loop[sel];p=pos[vs];n=normals[sel]
        w=weights[vs];tint=np.tile(c,(len(p),1))
        values=np.column_stack([p,n,uv[sel],tint,w])
        if face:values=np.column_stack([values,expression(name,p,s.player,look[vs])])
        groups.setdefault((face,key),[]).append((values,idx.ravel()))
        if not far and 'Fleece' in name and 'Back' in material:
            # Tufts follow the closed hood mesh. Use bent, tapered ribbons
            # instead of the offline 59,000 hair curves, with the same bind.
            gen=np.random.default_rng(2408)
            triangles=idx.reshape(-1,3)
            area=np.linalg.norm(np.cross(p[triangles[:,1]]-p[triangles[:,0]],p[triangles[:,2]]-p[triangles[:,0]]),axis=1)
            count=5900
            tri_ids=triangles[gen.choice(len(area),count,p=area/area.sum())]
            k=gen.dirichlet([1,1,1],count)[:,:,None]
            base=(p[tri_ids]*k).sum(axis=1)
            out=unit((n[tri_ids]*k).sum(axis=1))
            side=unit(np.cross(out,gen.normal(size=base.shape)))
            axis=np.cross(out,side)
            L=gen.uniform(.00095,.00285,(count,1))
            root=base-out*.00043
            mid=base+L*(.77*out+.13*axis)
            a=side*gen.uniform(.00036,.00115,(count,1))
            hair=np.stack([root-a,root+a,mid+a*.56,mid-a*.56,base+L*(out+.61*axis)],axis=1).reshape(-1,3)
            nh=np.repeat(unit(out+.33*axis),5,axis=0)
            pigment=np.repeat(np.array([[.79,.56,.36]])*gen.uniform(.76,1.25,(count,1)),5,axis=0)
            j=(np.arange(count)[:,None]*5+np.array([0,1,2,2,3,0,2,4,3])).ravel()
            groups.setdefault((False,(0,-1,-1)),[]).append((np.column_stack([hair,nh,np.zeros((len(hair),2)),pigment,s.bind(name,hair)]),j))
        if eye:
            start,delta,flesh=add_lid(p,s.player)
            lid=np.column_stack([start,n,np.zeros_like(uv[sel]),flesh,w,delta,np.zeros((len(p),6))])
            groups.setdefault((True,(1,-1,-1)),[]).append((lid,idx.ravel()))

def export(who):
    global gltf,lookup
    images=[]
    if who=='Vey':
        sys.path.insert(0,str(Path(__file__).resolve().parent))
        sys.dont_write_bytecode=True
        import vey_lumiere as study
        path=SOURCE.parent.parent/'Lumiere'/'Vey.blend'
        study.load(path)
        study.bake(path.parent)
        images=[(path.parent/(name+'.png')).read_bytes() for name in study.names]
    elif who=='Player':
        path=SOURCE/(who+'.glb')
        data=path.read_bytes()
        size=struct.unpack_from('<I',data,12)[0]
        gltf=json.loads(data[20:20+size])
        lookup={m['name']:m for m in gltf['materials']}
        for image in gltf['images']:
            view=gltf['bufferViews'][image['bufferView']]
            offset=28+size+view.get('byteOffset',0)
            images.append(data[offset:offset+view['byteLength']])
    else:
        raise ValueError(who)
    skin=Skin(who=='Player')
    stream=io.BytesIO()
    def ints(*v):stream.write(struct.pack('<'+'i'*len(v),*v))
    def string(v):
        raw=v.encode('utf-8');ints(len(raw));stream.write(raw)
    stream.write(b'NRL2')
    ints(len(skin.bones))
    for name,(parent,*coord) in skin.bones.items():
        string(name);ints(parent);stream.write(struct.pack('<fff',*coord))
    ints(len(images))
    for image in images:
        ints(len(image));stream.write(image)
    for far in [False,True]:
        groups={}
        if who=='Vey':
            study.load(path)
            study.derive(skin,far,groups,expression)
        else:
            bpy.ops.wm.read_factory_settings(use_empty=True)
            bpy.ops.import_scene.gltf(filepath=str(path))
            bpy.context.view_layer.update()
            for o in list(bpy.context.scene.objects):
                if o.type=='MESH':piece(o,skin,far,groups)
        for face in (False,True):
            keys=[k for k in groups if k[0]==face]
            ints(len(keys))
            total=0;vertices=0
            for key in keys:
                ints(*key[1])
                runs=groups[key];idx=[];offset=0
                for a,t in runs:
                    idx.append(t+offset);offset+=len(a)
                v=np.concatenate([a for a,t in runs]).astype('<f')
                inds=np.concatenate(idx).astype('<i')
                assert v.shape==(offset,23 if face else 14) and np.all(np.isfinite(v))
                assert inds.max()<len(v) and inds.min()>=0
                assert np.all((v[:,13]>=0)&(v[:,13]<=1))
                ints(len(v),len(inds));stream.write(v.tobytes());stream.write(inds.tobytes())
                total+=len(inds)//3;vertices+=len(v)
            print('NERAL',who,'far' if far else 'near','face' if face else 'figure',len(keys),'materials',vertices,'vertices',total,'triangles',flush=True)
    final=OUT/('Atelier'+who+'.neralrig')
    temp=ROOT/'Builds'/('Atelier'+who+'.tmp');temp.write_bytes(stream.getvalue());temp.replace(final)
    print('WROTE',final,final.stat().st_size,flush=True)
for who in sys.argv[sys.argv.index('--')+1:]:
    export(who)
