using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        void CloudMirror()
        {
            Flush("High courts • foundations");
            // X is across court, Z along the throne. The hanging precinct
            // shares the dais axis but doesn't intersect the armillary route.
            var ceiling=V(304,244,124);
            var save=frame;
            var pendent=new GameObject("Court of rain • inverted precinct").transform;
            pendent.SetParent(frame,false);
            pendent.localPosition=ceiling;
            pendent.localRotation=Quaternion.Euler(0,0,180);
            frame=pendent;
            foreach(int side in sides){
                var pad=V(side*62,0,0);
                for(int j=-1;j<=1;j++)
                {
                    var foot=pad+V(side*(j==0?6:-4),0,j*38);
                    Pagoda(foot,j==0?11:9,j==0?4:3);
                    foreach(int s in sides){
                        var q=foot+V(s*11,0,0);
                        body.Pole(q,q+Up(18),.89f,.72f,red);
                        Lantern(q+Up(19),1.32f);
                    }
                }
                var gate=V(0,0,63*side);
                Pagoda(gate,9,3);
                body.Box(gate+Up(3),V(69,5.6f,11),green);
                Roof(gate+Up(6),74,21,9,ochre);
            }
            float baseY=0;
            for(int layer=0;layer<4;layer++){
                float w=96-16*layer;
                float rise=16.4f-1.56f*layer;
                float roof=w*.159f;
                var point=Up(baseY);
                body.Box(point+Up(rise*.46f),V(.44f*w,.93f*rise,.37f*w),red);
                foreach(int s in sides)
                {
                    for(int i=-4;i<=4;i++){
                        var pos=point+V(i*w*.085f,0,s*w*.288f);
                        Pillar(pos,rise,w*.011f);
                        if(Abs(i)%2==0)Lantern(pos+V(0,rise,s*2),w*.016f);
                        detail.Box(pos+V(0,rise*.81f,0),V(w*.078f,rise*.11f,w*.08f),gold);
                        for(int j=0;j<3;j++){
                            var arm=pos+Up(rise*(.78f+j*.07f));
                            detail.Box(arm,V(w*(.042f+j*.024f),rise*.085f,w*(.064f+j*.055f)),j==1?green:red);
                        }
                        if(Abs(i)<3)
                            detail.Box(point+V(i*w*.086f,rise*.489f,s*w*.191f),V(w*.068f,.58f*rise,w*.015f),moon);
                    }
                    for(int i=-2;i<=2;i++)
                        Pillar(point+V(s*w*.34f,0,i*w*.096f),rise,w*.013f);
                }
                body.Box(point+Up(rise),V(.86f*w,1.45f,.72f*w),malachite);
                Roof(point+Up(rise+.51f),w,.83f*w,roof,layer%2==0?ochre:C(0x248a88));
                baseY+=rise+roof*.44f;
            }
            body.Scenery("Palace above the rain",frame,chisel,true);
            detail.Scenery("Gilt bells above the rain",frame,chisel);
            body=new BayMesh();detail=new BayMesh();
            frame=save;
            // The foundation carries an upright formal garden and two spillways.
            var crest=ceiling+Up(65);

            CanopyShelf(crest,96,1.06f,.72f,3);
            detail.Pole(crest,crest+Up(.082f),75,75,lichen,32);
            var stream=new BayMesh();
            var foam=new BayMesh();
            foreach(int side in sides){
                for(int j=-5;j<=5;j++){
                    var q=ceiling+V(side*80,0,j*9);
                    float bleed=7+7*Cos(j*2.4f);
                    detail.Pole(q-Up(bleed),q+Up(26),1.6f,12,C(0x3f6356),7,C(0x48527b));
                    detail.Oval(q+Up(10),V(9,5,8),lichen,9,4,.21f,.14f);
                    if(j%2!=0)continue;
                    var terr=crest+V(side*41,0,j*11.5f);
                    Pillar(terr,11,1.21f);
                    Roof(terr+Up(11),18,17,7,ochre);
                }
                var feed=ceiling+V(side*90,8,-28);
                var lip=feed+V(side*23,0,0);
                body.Box(feed+V(side*10,-1,0),V(26,2,14),green);
                foreach(int k in sides)body.Box(feed+V(side*10,.28f,k*7),V(26,.79f,.91f),pearl);
                Wisp(foam,feed+V(side*10,.09f,0),Vector3.forward*7,Vector3.right*13,aqua,.92f);
                for(int i=0;i<=36;i++){
                    float u=i/36f;
                    var at=lip+V(side*31*u,-227*u*u,0);
                    var cross=Vector3.forward*(7+11*u);
                    stream.Point(at-cross,V(-1,u,0),C(0x83cbd3),.93f);
                    int k=stream.Point(at+cross,V(1,u,0),snow,1);
                    if(i>0)stream.Quad(k-3,k-2,k,k-1);
                }
            }
            stream.Scenery("Twin curtains of the Court",frame,VeilMaterial(1),false,false);
            foam.Scenery("Sky troughs",frame,VeilMaterial(3),false,false);

        }
    }
}
