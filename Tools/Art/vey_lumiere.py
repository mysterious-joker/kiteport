"""Vey Lumière study -> the existing Atelier skeleton. Run via atelier.py -- Vey.
Never save the dense study. Texture baking and preview use the working copy only.
"""
import bpy, math, hashlib
from pathlib import Path
import numpy as np

SOURCE_SHA='5bac5144f851ab34031b10349a83d08fd0ebccaebc1ae0eb612901a594daeb19'
names=['Porcelain','Chestnut','Hem','Overdress','Velvet']

def get(part):
    return next(obj for obj in bpy.context.scene.objects if part in obj.name)

def col(seq,name,n,fmt='f'):
    a=np.empty(len(seq)*n,fmt)
    seq.foreach_get(name,a)
    return a.reshape(-1,n)

def unit(x):
    return x/np.maximum(1e-8,np.linalg.norm(x,axis=-1,keepdims=True))

def coords(mesh):
    return col(mesh.vertices,'co',3)

def select(o):
    bpy.ops.object.select_all(action='DESELECT')
    bpy.context.view_layer.objects.active=o
    o.select_set(True)

def cylind(p,minimum,maximum):
    x,y,z=p.T
    return np.column_stack((.5+np.arctan2(x,-y)/(2*np.pi),.035+.93*(z-minimum)/(maximum-minimum)))

def unwrap(uv,tri):
    uv=uv[tri]
    u=uv[:,:,0]
    seam=np.ptp(u,axis=1)>.5
    u[seam]+=u[seam]<.5
    return uv,seam

def emit(mat,source=None):
    nt=mat.node_tree
    base=nt.nodes['Principled BSDF'].inputs['Base Color']
    out=nt.nodes.new('ShaderNodeEmission')
    if source is not None:nt.links.new(source,out.inputs[0])
    elif base.is_linked:nt.links.new(base.links[0].from_socket,out.inputs[0])
    else:out.inputs[0].default_value=base.default_value
    nt.links.new(out.outputs[0],nt.nodes['Material Output'].inputs[0])

def bake(source):
    scene=bpy.context.scene
    scene.render.engine='CYCLES'
    cycles=bpy.context.preferences.addons['cycles'].preferences
    try:
        cycles.compute_device_type='METAL';cycles.refresh_devices()
        for device in cycles.devices:device.use=device.type=='METAL'
        if any(device.use for device in cycles.devices):scene.cycles.device='GPU'
    except (TypeError,RuntimeError):
        scene.cycles.device='CPU'
    scene.cycles.use_denoising=False
    scene.render.image_settings.file_format='PNG'
    scene.render.image_settings.color_depth='8'
    scene.render.film_transparent=True
    scene.view_settings.view_transform='Standard'
    scene.view_settings.look='None'
    scene.view_settings.exposure=0
    scene.view_settings.gamma=1
    scene.cycles.samples=1
    scene.render.bake.target='IMAGE_TEXTURES'
    for o in scene.objects:o.hide_render=True

    def pigment(o,slot,w,h):
        select(o);o.hide_render=False
        img=bpy.data.images.new(names[slot],w,h,alpha=False)
        img.colorspace_settings.name='sRGB'
        for mat in o.data.materials:
            nt=mat.node_tree
            new=nt.nodes.new('ShaderNodeTexImage');new.image=img;nt.nodes.active=new
        bpy.ops.object.bake(type='EMIT',margin=10,margin_type='EXTEND',use_clear=True)
        img.filepath_raw=str(source/(names[slot]+'.png'))
        img.file_format='PNG';img.save();o.hide_render=True
        print('Baked',names[slot],flush=True)
    head=get('cheeks')
    head.modifiers.clear()
    m=head.data;mat=m.materials[0]
    uv=m.uv_layers.new(name='Game');m.uv_layers.active=uv;uv.active_render=True
    p=coords(m);xyz=cylind(p,0,.582)
    # This head has constant-height bands and one rear seam. Keep UV derivatives local.
    loop=col(m.loops,'vertex_index',1,'i')[:,0]
    out=xyz[loop]
    out[:,0]=np.where((p[loop,1]>0)&(np.abs(p[loop,0])<1e-6),1,out[:,0])
    poly=np.repeat(np.arange(len(m.polygons)),col(m.polygons,'loop_total',1,'i')[:,0])
    lo=np.ones(len(m.polygons));np.minimum.at(lo,poly,out[:,0])
    out[(out[:,0]>.8)&(lo[poly]<.2),0]-=1
    uv.data.foreach_set('uv',out.astype('f').ravel())
    nt=mat.node_tree
    uv_ref=nt.nodes.new('ShaderNodeUVMap');uv_ref.uv_map='Likeness'
    nt.links.new(uv_ref.outputs[0],nt.nodes['Image Texture'].inputs[0]);emit(mat)
    pigment(head,0,2048,1024)

    # The comb coordinates already follow each lock. Reuse the painted Cinnamon
    # attribute separately and bake only the two woven procedural frequencies.
    bpy.ops.mesh.primitive_plane_add()
    plane=bpy.context.object
    hair=get('Layered waves').data.materials[0]
    emit(hair,hair.node_tree.nodes['Color Ramp'].outputs[0])
    hair.node_tree.nodes['Emission'].inputs['Strength'].default_value=.40
    plane.data.materials.append(hair)
    pigment(plane,1,1024,256)
    # Embroidery consists of thousands of tiny modeled threads. Render the
    # actual threads onto the garment's developed surface in their original order.
    # The projection is independent of camera and world lighting.
    scene.cycles.samples=6
    scene.render.resolution_percentage=100
    scene.render.resolution_x=2048;scene.render.resolution_y=1024
    scene.render.image_settings.color_mode='RGBA'
    cam=bpy.data.cameras.new('Cylindrical pass');cam.type='ORTHO';cam.ortho_scale=2
    scene.camera=bpy.data.objects.new('Embroidery',cam)
    scene.collection.objects.link(scene.camera);scene.camera.location=(0,0,3)
    for slot,match in enumerate(['Frost garden','Split silk','short cape'],2):
        o=get(match);mesh=o.data
        if slot==4:
            scene.render.resolution_x=1024;scene.render.resolution_y=512
        tri=col(mesh.loop_triangles,'vertices',3,'i')
        mats=col(mesh.loop_triangles,'material_index',1,'i')[:,0]
        p=coords(mesh)
        uv,seam=unwrap(garment(p,match),tri)
        shifted=uv[seam].copy();shifted[:,:,0]-=1
        uv=np.concatenate((uv,shifted));tri=np.concatenate((tri,tri[seam]));mats=np.r_[mats,mats[seam]]
        order=np.array([.06 if 'thread' in a.name or 'River pearl' in a.name else .03 if 'ink' in a.name else .02 if 'vellum' in a.name else 0. for a in mesh.materials])
        pos=np.empty((len(uv),3,3),'f')
        pos[:,:,0]=uv[:,:,0]*2-1;pos[:,:,1]=uv[:,:,1]-.5
        pos[:,:,2]=order[mats,None]+np.linalg.norm(p[tri,:2],axis=2)*.02
        dev=bpy.data.meshes.new('Developed')
        n=len(tri)
        dev.vertices.add(3*n);dev.vertices.foreach_set('co',pos.ravel())
        dev.loops.add(3*n);dev.loops.foreach_set('vertex_index',np.arange(3*n,dtype='i'))
        dev.polygons.add(n);dev.polygons.foreach_set('loop_start',np.arange(n,dtype='i')*3)
        dev.update()
        for channel,source_pos in [('Object',p),('Generated',(p-p.min(axis=0))/np.maximum(1e-8,np.ptp(p,axis=0)))]:
            dev.attributes.new(channel,'FLOAT_VECTOR','POINT').data.foreach_set('vector',source_pos[tri].astype('f').ravel())
        for mat in mesh.materials:
            mat=mat.copy();dev.materials.append(mat)
            nt=mat.node_tree
            for coord in list(nt.nodes):
                if coord.type!='TEX_COORD':continue
                for channel in ('Object','Generated'):
                    attr=nt.nodes.new('ShaderNodeAttribute');attr.attribute_name=channel
                    for link in list(coord.outputs[channel].links):
                        nt.links.new(attr.outputs['Vector'],link.to_socket)
            emit(mat)
        dev.polygons.foreach_set('material_index',mats.astype('i'))
        cloth=bpy.data.objects.new('Pass',dev);scene.collection.objects.link(cloth)
        scene.render.filepath=str(source/(names[slot]+'.png'))
        bpy.ops.render.render(write_still=True)
        # Extend the edge pigment to avoid a black fringe in the mip chain.
        image=bpy.data.images.load(scene.render.filepath,check_existing=False)
        rgba=np.empty(image.size[0]*image.size[1]*4,dtype='f')
        image.pixels.foreach_get(rgba)
        rgba=rgba.reshape((-1,4))
        rgb=np.array(mesh.materials[0].diffuse_color[:3])
        rgba[:,:3]=rgba[:,:3]*rgba[:,3:]+rgb*(1-rgba[:,3:])
        rgba[:,3]=1
        image.pixels.foreach_set(rgba.ravel())
        image.filepath_raw=scene.render.filepath;image.file_format='PNG';image.save()
        bpy.data.images.remove(image)
        cloth.hide_render=True
        bpy.data.objects.remove(cloth,do_unlink=True)
        bpy.data.meshes.remove(dev)
        print('Baked',names[slot],flush=True)

def garment(p,name):
    if 'Frost garden' in name:return cylind(p,-2.04,-.50)
    if 'Split silk' in name:return cylind(p,-1.88,-.52)
    return cylind(p,-.61,-.03)

def load(path):
    digest=hashlib.sha256(path.read_bytes()).hexdigest()
    if digest!=SOURCE_SHA:
        raise ValueError('Use the original Lumiere Vey.blend working copy')
    print('LUMIERE input',path,'SHA-256',digest,flush=True)
    bpy.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)

SCALE=.9972/(2.3576+.651)
ROT=np.array([[-1.,0,0],[0,0,1],[0,-1,0]])
def game(p):
    return ((p+[0,0,2.3576])@ROT.T)*SCALE

def append(groups,kind,slot,p,n,uv,tint,weight,tri,delta=None):
    parts=[p,n,uv,np.clip(np.broadcast_to(tint,p.shape),0,1),weight]
    if delta is not None:parts.append(delta)
    groups.setdefault((delta is not None,(kind,slot,-1)),[]).append(
        (np.column_stack(parts),tri[:,::-1].ravel()))

def groom(o,skin,groups,rng):
    # Keep guides from each authored pigment. Thin ribbon segments preserve
    # stray silhouettes without copying 150,000 individual strands to Unity.
    hair='hair |' in o.name
    m=o.data
    n=min(len(m.curves),round(len(m.curves)*(.011 if hair else .016)))
    off=col(m.curve_offset_data,'value',1,'i')[:,0]
    picked=rng.choice(len(m.curves),n,replace=False)
    samples=14 if hair else 3
    u=np.linspace(0,1,samples)
    ind=np.rint(off[picked,None]+(off[picked+1]-off[picked]-1)[:,None]*u[None,:]).astype(int)
    raw=col(m.points,'position',3)[ind]
    radius=col(m.attributes['radius'].data,'value',1)[ind]
    points=game(raw)
    tangent=unit(np.gradient(points,axis=1))
    norm=unit(points-[0,.862,0]) if hair else np.broadcast_to([0.,0.,1.],points.shape)
    across=unit(np.cross(tangent,norm))
    width=np.minimum(radius*SCALE*(4.0 if hair else 8.5),.00042)
    p=np.stack((points-across*width,points+across*width),axis=2).reshape(-1,3)
    normals=np.repeat(unit(np.cross(across,tangent)).reshape(-1,3),2,axis=0)
    tint=np.array(m.materials[0].diffuse_color[:3])*rng.uniform(.85,1.15,(n,1))
    tint=np.repeat(tint,samples*2,axis=0)
    index=np.arange(n*samples).reshape(n,samples)[:,:-1].reshape(-1,1)*2
    tris=(index+np.array([0,1,2,1,3,2])).reshape(-1,3)
    uv=np.tile(np.column_stack([np.tile([0.,1.],samples),np.repeat(u,2)]),(n,1))
    append(groups,2 if hair else 0,-1,p,normals,uv,tint,skin.bind(o.name,p),tris)

def eye_lids(skin,far,groups):
    # The study's curves specify the *actual* eyelid aperture. Fold an opaque
    # eyelid along each margin and carry the lashes to the same edge below.
    rims=[]
    for top,bottom in [('Lid margin','Lid margin.001'),('Lid margin.002','Lid margin.003')]:
        def points(name):
            spl=bpy.data.objects[name].data.splines[0]
            return np.array([k.co[:3] for k in (list(spl.points) or list(spl.bezier_points))])
        a,b=points(top),points(bottom)
        rims.append((a,b))
        if far:a,b=a[::3],b[::3]
        count=6 if far else 12
        f=np.linspace(0,1,count)[None,:,None]
        openpos=a[:,None,:].copy()+f*(b-a)[:,None,:]*.006
        openpos[:,:,1]+=.0009-f[:,:,0]*.0027
        closepos=a[:,None,:]+f*(b-a)[:,None,:]*1.032
        center=np.array([-.0826 if a[0,0]<0 else .0836,-.1232,.2435])
        dome=np.sqrt(np.maximum(0,.0569**2-((closepos-center)[:,:,[0,2]]**2).sum(axis=2)))
        closepos[:,:,1]=np.minimum(closepos[:,:,1]-.0006,center[1]-dome-.0026)
        n=unit((closepos-center)@ROT.T).reshape(-1,3)
        p=game(openpos.reshape(-1,3))
        blink=game(closepos.reshape(-1,3))-p
        shade=.90-.18*(2*f-1)**2-.56*np.maximum(0,(f-.90)*10.)
        tint=np.tile(np.array([.58,.26,.17])*shade,(len(a),1,1)).reshape(-1,3)
        start=np.arange(count*len(a)).reshape(len(a),count)[:-1,:-1].reshape(-1,1)
        tri=(start+[0,1,count,count,1,count+1]).reshape(-1,3)
        append(groups,1,-1,p,n,np.zeros((len(p),2)),tint,skin.bind('portrait',p),tri,
               np.column_stack((blink,np.zeros((len(p),6)))))
    return rims

def derive(skin,far,groups,expression):
    import bmesh
    rng=np.random.default_rng(29)
    lids=eye_lids(skin,far,groups)
    budgets=[
        # source name, binding alias, near and far triangle budgets
        ('cheeks','portrait',24600,5500),('neck','neck',1130,160),('helix','helix',1680,200),
        ('ivory sclera','cornea',2350,690),('pupil','cornea',480,200),
        ('radial storm','cornea',3580,670),('Lid margin','Lid',270,80),
        ('Lash fan','Lash',610,0),('brows','brows',1030,0),
        ('Layered waves.001','Layered waves',6400,900),('Layered waves','Layered waves',30300,5750),
        ('three snowdrops','filigree',9100,1250),('short cape','mantle',5000,850),
        ('brushed ivory','mantle',4000,700),('north star','pin',2600,450),
        ('aquamarine','gem',400,400),('Frost garden','Skirt',7100,1340),
        ('Split silk','Skirt',9200,1620),('Gathered bodice','bodice',2860,440),
        ('bishop sleeve','sleeve',2700,450),('relaxed hand','hand',2780,530),
        ('thumbnail','fingers',580,0),('boot','boot',2980,520)
    ]
    for o in list(bpy.context.scene.objects):
        if o.type=='CURVES':
            if not far:groom(o,skin,groups,rng)
            continue
        name=o.name
        spec=next((s for s in budgets if s[0] in name),None)
        if not spec:continue
        match,bind,near,distant=spec
        limit=distant if far else near
        if not limit:continue
        if o.type=='CURVE':
            o.data.bevel_resolution=0
            o.data.resolution_u=1
            mesh=bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get()))
            old=o
            o=bpy.data.objects.new('Game curves',mesh)
            bpy.context.scene.collection.objects.link(o)
            o.matrix_world=old.matrix_world
        o.modifiers.clear()
        m=o.data
        # Cloth geometry beneath the bullion stays dimensional. The individual
        # thread meshes were rolled onto the garment maps during the bake.
        if bind=='Skirt':
            bm=bmesh.new();bm.from_mesh(m)
            bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.material_index!=0],context='FACES')
            bm.to_mesh(m);bm.free();m.update()
        if len(m.loop_triangles)>limit*1.03:
            mod=o.modifiers.new('Silhouette budget','DECIMATE')
            mod.ratio=limit/len(m.loop_triangles)
            mod.use_collapse_triangulate=True
            bpy.context.view_layer.update()
            m=o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data
        M=np.asarray(o.matrix_world)
        src=coords(m)@M[:3,:3].T+M[:3,3]
        p=game(src)
        if bind=='boot':
            # Quadric simplification may round off an outsole at distance.
            # Restore the original sole plane while retaining the ankle height.
            heel=p[:,1].min()
            print('LUMIERE sole correction',name,heel,flush=True)
            assert abs(heel)<.008
            p[:,1]-=heel*np.clip(1-p[:,1]/.063,0,1)
            p[:,1]=np.maximum(p[:,1],0)
        n=unit(col(m.vertices,'normal',3)@np.linalg.inv(M[:3,:3])@ROT.T)
        tri=col(m.loop_triangles,'vertices',3,'i')
        mats=col(m.loop_triangles,'material_index',1,'i')[:,0]
        weights=skin.bind(bind,p)
        if bind=='gem':
            # The pin and crown share a mesh. Only the crown rotates with Vey's head.
            weights[p[:,1]>.871]=skin.bind('filigree',p[p[:,1]>.871])
        facial=bind in ('portrait','cornea','Lid','Lash','brows')
        delta=None
        if facial:
            delta=expression(bind,p,False,np.zeros_like(p))
            if bind=='cornea':
                # Opaque studio eye layers share a single gaze rotation. Use
                # analytical corneal normals in place of the clear optical film.
                center=game(M[:3,3])
                d=p-center
                n=unit(d)
                delta[:,6]=d[:,2]*.275
                delta[:,8]=-d[:,0]*.275
            if bind in ('Lid','Lash'):
                a,b=lids[int(src[:,0].mean()>0)]
                u=np.abs(src[:,0])
                if not name.endswith(('.001','.003')):
                    delta[:,1]=np.interp(u,np.abs(a[:,0]),(b[:,2]-a[:,2]))*SCALE
                    delta[:,2]=np.interp(u,np.abs(a[:,0]),(a[:,1]-b[:,1]))*SCALE+.00075
                else:
                    delta[:,0:3]=0
        pigment=m.color_attributes.get('Cinnamon') or m.color_attributes.get('Pigment')
        if pigment:color=col(pigment.data,'color',4)[:,:3]
        for mi in np.unique(mats):
            mat=m.materials[int(mi)]
            mn=mat.name
            mask=mats==mi
            faces=tri[mask]
            tex=-1
            kind=0
            tint=np.tile(mat.diffuse_color[:3],(len(p),1))
            xyz=src
            projected=None
            if bind=='portrait':
                tex=0;kind=1
                projected=cylind(src,0,.582)
                tint[:]=1
                # Ambient contact under chin, hairline and beside nose.
                tint*=np.clip(.95+src[:,2,None]*.45,.77,1.)
            elif bind=='Layered waves':
                tex=1;kind=2
                tint=color*2.45
            elif bind=='cornea':
                kind=3
                if pigment:tint=color*1.35
                else:tint[:]=.002
            elif bind=='Skirt' or match=='short cape':
                tex={'Frost garden':2,'Split silk':3,'short cape':4}[match]
                projected=garment(src,match)
                tint[:]=1
            elif bind in ('hand','fingers','neck','helix'):
                kind=1
                if bind=='neck':
                    tint*=np.clip(1.04-.54*np.exp(-((src[:,2,None]-.025)/.057)**2),.48,1)
                if bind=='helix':
                    tint[:]=[.586,.221,.149]
                    tint*=np.clip(.84+.22*n[:,2,None],.54,1.)
            elif bind in ('gem','filigree','pin') or 'pearl' in mn or 'gilt' in mn or 'eyelets' in mn:
                kind=4
            if projected is not None:
                uv,_=unwrap(projected,faces)
            elif tex==1:
                raw=col(m.uv_layers.active.data,'uv',2)
                uv=raw[col(m.loop_triangles,'loops',3,'i')[mask]]
            else:
                uv=np.zeros((*faces.shape,2))
            # Preserve paint seams, UV seams and the flat facets on gems.
            values=[faces.reshape(-1,1),uv.reshape(-1,2)]
            if bind=='gem':values.append(np.round(col(m.loop_triangles,'normal',3)[mask].repeat(3,axis=0)@ROT.T,4))
            values,index=np.unique(np.column_stack(values),axis=0,return_inverse=True)
            ids=values[:,0].astype(int)
            append(groups,kind,tex,p[ids],values[:,3:] if bind=='gem' else n[ids],values[:,1:3],
                   tint[ids],weights[ids],index.reshape(-1,3),None if delta is None else delta[ids])
        print('LUMIERE',name,len(tri),'triangles',flush=True)
        o.modifiers.clear()
    all_points=np.concatenate([buf[:,:3] for runs in groups.values() for buf,idx in runs])
    print('LUMIERE bounds',all_points.min(axis=0),all_points.max(axis=0),flush=True)
    assert abs(all_points[:,1].min())<.0005 and abs(all_points[:,1].max()-.9972)<.001
    for idx,tag in enumerate(('Blink','Speech','Look')):
        peaks=[np.max(np.linalg.norm(buf[:,14+3*idx:17+3*idx],axis=1)) for (face,key),runs in groups.items() if face for buf,inds in runs]
        assert max(peaks)>1e-3,tag
        print('LUMIERE',tag,'travel',max(peaks),flush=True)
