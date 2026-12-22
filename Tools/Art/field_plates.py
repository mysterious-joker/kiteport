"""Small matched plates made only from paired player screenshots."""
from pathlib import Path
from subprocess import run

dest=Path('Builds/0.8.12/Review')
def plate(name,keys,w):
    paths=[dest/side/(key+'.png') for key in keys for side in ('before','after')]
    h=w*9//16
    args=['ffmpeg','-nostdin','-v','error','-y','-filter_complex_threads','1']
    chain=[]
    for i,path in enumerate(paths):
        args+=['-threads','1','-i',str(path)]
        chain.append(f'[{i}:v]scale={w}:{h}:flags=lanczos[v{i}]')
    for j in range(len(keys)):
        chain.append(f'[v{j*2}][v{j*2+1}]hstack=inputs=2[row{j}]')
    if len(keys)>1:
        chain.append(''.join(f'[row{i}]' for i in range(len(keys)))+f'vstack=inputs={len(keys)}[plate]')
    out='[plate]' if len(keys)>1 else '[row0]'
    run(args+['-filter_complex',';'.join(chain),'-map',out,'-frames:v','1','-threads','1','-q:v','2','-update','1',str(dest/(name+'.jpg'))],check=True)
plate('StarHouse',['Entrance','Eyepiece','East'],672)
plate('TwoCorners',['Spring','Alley'],704)
plate('Valley',['Portico','Return'],704)
plate('Sky',['GoldenHour','Gate'],704)
plate('Shelters',['MushroomLane','SnowRoof'],704)
