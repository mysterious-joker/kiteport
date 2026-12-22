using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class WinterVista
{
    // Five reusable cedar silhouettes, with laden boughs on the windward
    // side. The near and distant crowns share branch origins and outlines.
    readonly Transform[] firTypes=new Transform[5];
    void Cedar(Vector3 foot,float h,int shape,float yaw)
    {
        shape=Abs(shape)%firTypes.Length;
        Transform trunk=firTypes[shape];
        if(!trunk){
            trunk=new GameObject("Powder cedar • "+shape).transform;
            trunk.SetParent(root,false);
            var levels=new LOD[2];
            for(int lod=0;lod<2;lod++){
                bool close=lod==0;
                var crown=new BayMesh{surface=FinishID.Oak};
                Vector3 Centre(float u)=>V(.84f*u*Sin(1.73f*shape+u*3),17*u,.457f*u*Sin(2.72f*shape+u*5));
                for(int j=0;j<9;j++){
                    float t=j/9f;
                    crown.Pole(Centre(t)-up*(j==0?1.46f:.001f),Centre((j+1)/9f),.421f*(1-t)+.045f,.421f*(1-t),C(0x423339),close?8:5,bark);
                }
                int age=shape==1?3:shape==2?5:0;
                for(int j=age;j<37;j++){
                    float u=.193f+.0217f*j+.018f*Sin(j*3.71f+shape);
                    var baseP=Centre(u);
                    float bearing=j*2.398f+shape+.113f*Sin(j);
                    var d=Ring(bearing);var right=Ring(bearing+PI*.5f);
                    float span=(.77f+4.89f*(1-u))*(.894f+.151f*Sin(j*6.76f+shape));
                    float width=.32f*span;
                    float fall=span*.351f;
                    Vector3 Spine(float t)=>baseP+d*span*t+up*(fall*(.18f*Sin(PI*t)-.93f*t*t)+t*.235f);
                    if(close){
                        crown.surface=FinishID.Oak;
                        crown.Pole(baseP,Spine(.67f),.109f,.044f,fir,5);
                        crown.Pole(Spine(.67f),Spine(1),.048f,.01f,bark,5);
                    }
                    int n=close?8:3;
                    for(int l=0;l<2;l++){
                        bool white=l==1;
                        crown.surface=white?FinishID.Plaster:FinishID.Leaf;
                        var col=white?Color.Lerp(C(0xbed6e3),snow,.42f+.31f*Sin(j+shape)):
                            Color.Lerp(C(0x113333),C(0x235968),u*.65f+.17f*Cos(j));
                        for(int i=0;i<=n;i++){
                            float t=i/(float)n;
                            float curve=.11f+.862f*Sin(PI*Pow(t,.783f));
                            float w=width*curve*(white?.842f:1.04f);
                            float sway=.21f*t*t*(.73f+u);
                            var q=Spine(t)+up*(white?.084f:-.094f);
                            var normal=(up+d*(t*fall/span)).normalized;
                            int k=crown.Point(q-right*(w*(1+.22f*Sin(j+2*i)))-up*w*.24f,normal,col*.88f,sway);
                            crown.Point(q+up*(w*.269f),normal,col,sway);
                            crown.Point(q+right*(w*(1+.26f*Cos(i*4.24f+j)))-up*w*.31f,normal,col*.92f,sway);
                            if(i>0){
                                crown.Quad(k-3,k,k+1,k-2);
                                crown.Quad(k-2,k+1,k+2,k-1);
                            }
                        }
                    }
                    if(!close)continue;
                    crown.surface=FinishID.Leaf;
                    for(int i=0;i<12;i++){
                        float t=.052f+.083f*i;
                        var c=Spine(t);
                        var tint=i%3==0?C(0x235951):C(0x173637);
                        foreach(int s in sides){
                            var spread=right*s*width*(.24f+.81f*Sin(PI*t))*(1+.22f*Sin(j*3+i));
                            var end=c+spread+d*.481f-up*(.191f+.223f*Abs(Cos(i+shape)));
                            var k=crown.Point(c-d*.111f,up,tint);
                            crown.Point(c+d*.29f+spread*.31f,up,tint,.036f);
                            crown.Point(end,up,tint,.147f);
                            crown.Point(c+spread*.76f-up*.19f,up,tint,.129f);
                            crown.Quad(k,k+1,k+2,k+3);
                        }
                    }
                }
                var tree=crown.Finish(close?"Leaning cedar":"Distant boughs",trunk,winterCraft,false,close);
                tree.gameObject.layer=6;
                levels[lod]=new LOD(close?.226f:.026f,new Renderer[]{tree.GetComponent<MeshRenderer>()});
            }
            var group=trunk.gameObject.AddComponent<LODGroup>();group.SetLODs(levels);group.RecalculateBounds();
            firTypes[shape]=trunk;
        }
        else trunk=Object.Instantiate(trunk,root);
        trunk.SetPositionAndRotation(foot,Yaw(yaw));trunk.localScale=Vector3.one*(h/17);
        Stop(foot+up*(h*.315f),V(.042f*h,.71f*h,.042f*h));
    }

    // Broken schist and compressed snow share a surface, including the
    // overhanging lip. Distorted layers run through each rock formation.
    void Outcrop(BayMesh mesh,Vector3 foot,float w,float h,float length,float angle,bool iceFace=false)
    {
        var q=Yaw(angle);
        const int n=13;
        var baseTone=iceFace?C(0x346590):C(0x574a51);
        for(int j=0;j<=7;j++){
            float y=j switch{0=>-.86f,1=>.085f,2=>.357f,3=>.52f,4=>.69f,5=>.78f,6=>.93f,_=>1};
            float r=j switch{0=>1.16f,1=>1f,2=>.91f,3=>.87f,4=>.824f,5=>.93f,6=>.672f,_=>.002f};
            mesh.surface=j>=5?FinishID.Plaster:iceFace?FinishID.Water:FinishID.Stone;
            for(int i=0;i<n;i++){
                float a=i*PI*2/n;
                float d=r*(1+.17f*Cos(5*a+angle)+.12f*Cos(2*a-angle)+.05f*Sin(5*j+7*i));
                var p=foot+q*V((Sin(a)*d+.234f*y)*w,h*(y+r*(.067f*Sin(2*a)+.061f*Cos(7*i+.6f*j))),Cos(a)*d*length);
                var normal=(q*Ring(a)*Min(1,r*2)+up*(j>=6?2.37f:j==5?.93f:.17f)).normalized;
                var dye=j>=5?Color.Lerp(frost,snow,(j-5)*.5f):Color.Lerp(baseTone,iceFace?glass:flint,j*.177f);
                int k=mesh.Point(p,normal,dye*(j==3?.721f:1));
                if(j>0){int next=k-n+(i==n-1?1-n:1);mesh.Quad(k-n,next,next+n,k);}
            }
        }
    }

    void LodgeHollow()
    {
        var rock=new BayMesh();
        var litter=new BayMesh();
        var random=new System.Random(21617);
        float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
        // Two belts, a break for the upstream fall and a pocket of sky above
        // the roof. The centre of the crossing and both trails stay clear.
        for(int k=0;k<102;k++){
            float x,z;
            if(k<26){
                x=R(298,366);z=R(1375,1393);
                if(Abs(x-321)<5.28f || Abs(x-330)<5 && z>1389)continue;
            }else if(k<53){
                x=R(295,341);z=R(1414,1418);
                if(Abs(x-321)<7.1f||x<299)continue;
            }else{
                x=k%2==0?R(296,312):R(331,361);z=R(1384,1423);
                if(x<344 && z>1417 || x>345 && Abs(z-BayIsland.SnowLine(x))<14)continue;
            }
            if(Abs(z-BayIsland.MeltLine(x))<3.6f)continue;
            // Keep even the longest boughs clear of the hearth.
            if(Abs(x-321)<11.2f && Abs(z-1410)<9.3f)x=321+Sign(x-321)*11.25f;
            var p=Ground(x,z);
            float height=R(11,23);
            Cedar(p,height,k,231*k);
            if(k%3==0)Outcrop(rock,p+V(1.19f,0,1.24f),R(1.2f,2.17f),R(.46f,1.18f),1.33f,k*243);
        }
        for(int i=0;i<55;i++){
            float x=R(295,365);
            if(Abs(x-321)<3.6f)continue;
            int s=i%2==0?1:-1;
            var p=Ground(x,BayIsland.MeltLine(x)+R(1.75f,4.79f)*s);
            float r=R(.367f,1.28f);
            Outcrop(rock,p-up*.139f,r,r*.756f,r*1.139f,21*i,i%3==0);
        }
        for(int i=0;i<30;i++){
            var p=Ground(i%2==0?R(296,308):R(339,363),R(1405,1416));
            Outcrop(rock,p,R(1.73f,4.26f),R(1.24f,5.27f),R(1.55f,2.91f),R(-16,26),i%5==0);
        }
        // Seed heads and dry leaves poke through powder in directional tufts.
        for(int i=0;i<448;i++){
            float x=R(301,343),z=R(1380,1418);
            if(Abs(x-321)<2.22f || Abs(x-321)<5.7f&&Abs(z-1410)<4.6f ||
                Abs(z-BayIsland.MeltLine(x))<2.4f||PerlinNoise(x*.33f,z*.38f)<.361f)continue;
            var p=Ground(x,z);
            litter.surface=FinishID.Leaf;
            for(int j=0;j<13;j++){
                var d=Ring(j*2.4f);
                var baseP=p+d*.23f-up*.21f;
                var edge=Ring(j*2.4f+PI*.5f)*.016f;
                var tip=baseP+up*R(.32f,.823f)+d*R(.12f,.51f);
                var n=(up*.53f-d).normalized;
                var tint=j%3==0?C(0xa68b6d):C(0x5b4b45);
                int a=litter.Point(baseP-edge,n,tint);
                litter.Point(baseP+edge,n,tint);
                litter.Point(tip,n,tint,.295f);
                litter.Tri(a,a+1,a+2);
                if(j%9==0)litter.Oval(tip,V(.041f,.102f,.059f),frost,5,3,.21f,.266f);
            }
        }
        // The far land must read as a continuation of the same forest
        // without touching either route across the ice or the sighting.
        for(int i=0;i<76;i++){
            float x=R(176,365),z=R(1526,1551);
            var p=Ground(x,z);
            if(p.y>64)continue;
            if(i%2==0 || x>272)Cedar(p,R(9,20),i,139*i);
            if(i%3==0)Outcrop(rock,p,R(4.3f,8.7f),R(3.6f,14.3f),R(3.5f,9.7f),i*17);
        }
        // Smaller saplings in the shadow of the firs overlap the retreating
        // edge of the old path. Leave a clear aisle on the bridge centreline.
        for(int i=0;i<34;i++){
            float x=321+(i%2==0?-1:1)*R(4.5f,14.4f);
            float z=R(1369,1391);
            Cedar(Ground(x,z),R(3.2f,10.81f),i,143*i);
        }
        // Downhill boulders use their own collision mesh. The footpath
        // through the flared stems, deck, snow and water remains continuous.
        rock.Finish("Hollow • grained rock and drift shoulders",root,winterCraft,true).gameObject.layer=6;
        litter.Finish("Field of winter sedge",root,winterCraft,false,false).gameObject.layer=6;
        BlueRidge();
    }

    void BlueRidge()
    {
        // The pass and glacier share the hill but separate into a broken
        // line of ice seracs above the camp, and fir terraces below.
        var iceRocks=new BayMesh();
        var townRock=new BayMesh();
        foreach(int s in sides){
            for(int i=0;i<21;i++){
                float x=1191+s*(46+15*Sin(i*.261f)+7*Cos(i*1.81f));
                float z=1383+i*7.1f;
                if((V(x,118,z)-Lookout).sqrMagnitude<171||Abs(z-BayIsland.SnowLine(x))<18||Abs(z-BayIsland.AlpineTurn(x))<15)continue;
                var p=Ground(x,z);
                Outcrop(iceRocks,p,Brush(4,8.5f),Brush(9,29),Brush(5,8),Brush(-27,41),i%4!=0);
                if(i%4==0)Cedar(Ground(x-s*7,z-3),Brush(7.3f,13.2f),i+2,37*i);
            }
            for(int i=0;i<15;i++){
                var p=Ground(1120+i*10,1508+11*Sin(.83f*i));
                if(s==1){
                    Outcrop(iceRocks,p,Brush(7,12),Brush(17,40),Brush(5,13),Brush(-15,15),i%4!=1);
                }
                else if(1493+9*Cos(i)-BayIsland.SnowLine(p.x)>17)Outcrop(iceRocks,Ground(p.x,1493+9*Cos(i)),Brush(3.1f,9),Brush(6,15),Brush(2,5),Brush(-22,31),true);
            }
            for(int j=0;j<34;j++){
                float z=1056+j*4.74f;
                float dist=14.72f+6.38f*(1+Sin(1.61f*j+s));
                if(Abs(z-1115)<13 || (j%6==2)||(j%6==3))continue;
                var p=Ground(620+s*dist,z);
                Cedar(p,Brush(8.4f,18.6f),j+5*s,j*137);
                Outcrop(townRock,p-up*.097f,Brush(.94f,1.83f),Brush(.4f,.974f),1.52f,j*14);
            }
            for(int k=0;k<26;k++){
                float x=750+k*15.41f;
                float z=BayIsland.AlpineTurn(x)+s*(20+9*Cos(k));
                if(Abs(z-BayIsland.SnowLine(x))<16)continue;
                if(k%4!=1)Cedar(Ground(x,z),Brush(9,16),k,27*k);
            }
        }
        // Loose blue teeth between the tent and the glacier, off the
        // test instrument's axis, reframing the pass on the walk downhill.
        for(int i=0;i<32;i++){
            int s=i%2==0?1:-1;
            float x=1191+s*(15.2f+9.75f*(1+Sin(71*i)));
            float z=1374+i*1.49f;
            if(Abs(z-BayIsland.AlpineTurn(x))<12)continue;
            var p=Ground(x,z);
            Outcrop(iceRocks,p,Brush(1.6f,3.63f),Brush(1.36f,6.8f),Brush(1.4f,4.8f),37*i,true);
        }
        iceRocks.Finish("Bellflower • calving shelves",root,winterCraft,true).gameObject.layer=6;
        townRock.Finish("Winterglass • gathered snow",root,winterCraft,true).gameObject.layer=6;
    }
}
