"""Generate periodic material scans using NumPy (bundled with Blender).
Each RGBA8 slice stores tangent XY (+Y), linear albedo modulation, roughness.
Run from anywhere. Blender 5.2's bundled Python is sufficient. No downloads.
"""
from pathlib import Path
import numpy as np

N = 512
rng = np.random.default_rng(24518)
y, x = np.mgrid[:N, :N] / N
ky, kx = np.ogrid[:N, :N]
ky, kx = np.minimum(ky, N-ky), np.minimum(kx, N-kx)
tau = np.pi * 2
def grain(sx, sy=None):
    # Filter in periodic space to keep normals continuous across tile seams.
    spectrum = np.fft.fft2(rng.standard_normal((N,N)))
    a = np.fft.ifft2(spectrum * np.exp(-.5*((kx/sx)**2+(ky/(sy or sx))**2))).real
    return (a-a.mean()) / a.std()

def slope(h,axis):
    return (np.roll(h,1,axis)-np.roll(h,-1,axis))*.5

tiles=[]
def tile(h, shade, roughness):
    dx,dy=slope(h,1),slope(h,0)
    inv=.5/np.sqrt(1+dx**2+dy**2)
    data=np.stack((.5+inv*dx,.5+inv*dy,.5+shade,roughness),axis=-1)
    tiles.append(np.rint(np.clip(data,0,1)*255).astype('uint8'))

fine, pores, mid, broad = grain(150),grain(54),grain(13),grain(3)
pits = np.clip((pores+.4*mid-1.53)*.76,0,1)
# Limestone, 1.25 m. Eroded bedding with dark shell cavities.
vein=np.sin(tau*(y*6+.23*broad)+.25*mid)
tile(.18*fine+.19*pores+.37*mid-.8*pits,.045*fine+.044*pores+.055*mid+.037*broad-.16*pits+.02*vein,.78-.055*mid+.06*pits)
# Oak, 2.1 x .45 m. Sawing across the trunk exposes curved latewood bands.
plume=grain(1.5,4)
rad=y*19+.51*plume+.35*np.sin(x*tau*2)+.068*grain(5,11)
late=(.5+.5*np.cos(rad*tau))**5
fibre=grain(4,116); fleck=grain(21,97)
tile(.24*late+.075*fibre+.05*fleck,.064*fibre+.048*fleck+.043*plume-.184*late+.022*grain(3,24),.445+.042*fibre+.12*late-.038*plume)
# Lime plaster, 1.8 m. Ridged edge of each trowel sweep.
marks=grain(5,15)+.34*mid
line=np.exp(-marks*marks*23)
tile(.28*marks+.47*line+.085*fine+.1*pores,.021*line+.037*mid+.026*marks+.02*fine,.83+.025*fine-.08*line)
# Hand-rubbed metal, 24 cm. Few scratches cross the polish.
scratches=np.maximum(0,grain(2,127)-1.3)
tile(.038*pores-.13*scratches,.019*pores-.055*scratches,.258+.036*broad+.06*mid+.14*scratches)
# Glaze, 14 cm. Very slight orange-peel under the clear coat.
tile(.026*pores+.07*broad+.007*fine,.011*pores+.012*broad,.145+.016*mid+.016*pores)
# Linen, 10 cm. Warp alternates over and under weft.
u=tau*(x*54+.049*grain(5,2));v=tau*(y*58+.055*grain(2,5))
cross=np.cos(.5*u)*np.cos(.5*v)
weave=(.5+cross)*np.cos(u)+(.5-cross)*np.cos(v)
tile(.29*weave+.05*fine,.094*weave+.04*fine+.022*mid,.83+.041*weave)
# Slate, 75 cm. Flaked strata.
lamina=np.tanh(3*(grain(8,3)+.22*mid))
tile(.41*lamina+.12*pores+.05*fine,.065*lamina+.038*pores+.023*fine+.05*broad,.54+.064*lamina+.04*mid)
# Bread, terracotta and other porous surfaces, 28 cm.
blister=np.maximum(0,grain(26)-.6)
tile(.38*blister+.16*fine+.18*pores-.77*pits,.073*blister+.06*fine+.046*mid-.21*pits,.68+.062*mid+.065*pores)
out=Path(__file__).resolve().parents[2]/'Assets/Resources/AureliaSurfaces.bytes'
assert len(tiles)==8 and all(t.shape==(N,N,4) for t in tiles)
out.write_bytes(np.stack(tiles).tobytes())
print(out, out.stat().st_size)
