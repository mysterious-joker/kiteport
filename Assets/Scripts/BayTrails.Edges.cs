using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        // Keep the detail draw local and keep the established distribution
        // of trunks and rocks deterministic when the approach dressing changes.
        void Edges()
        {
            void FinishEdge(string name)
            {
                Batch(close,name,surface);
                close=new();
            }
            void Pots(Vector3 p,float h)
            {
                close.surface=FinishID.Stone;
                close.Pole(p,p+Up(h),h*.323f,h*.54f,rust,12);
                close.Pole(p+Up(h*.77f),p+Up(h*.89f),h*.57f,h*.572f,straw,12);
                close.Pole(p+Up(h),p+Up(h+.012f),h*.489f,h*.483f,timber,12);
                BellTown.Spray(close,p+Up(h),h*.99f,leaf,p.x,14);
                close.surface=FinishID.Leaf;
                for(int j=0;j<7;j++){
                    var end=p+Ring(2.4f*j)*h*.36f+Up(h*Pick(1.43f,1.97f));
                    close.Pole(p+Up(h*.97f),end,.009f,.007f,leaf,4);
                    for(int i=0;i<5;i++)close.Pole(end,end+Ring(i*1.257f)*.059f+Up(.059f),.013f,.025f,j%2==0?cream:C(0xe05632),4);
                }
            }
            void Vine(Vector3 top,float span,int i)
            {
                var last=top;
                for(int k=1;k<=6;k++)
                {
                    var tip=top+V(.084f*Sin(k+i*.5f),-k*span/6,.07f*Cos(k*.6f+i));
                    close.Pole(last,tip,.019f,.017f,jade,5);
                    BellTown.Spray(close,tip,Pick(.152f,.31f),k%3==0?C(0x639035):leaf,i+k,7);
                    last=tip;
                }
            }
            foreach(int s in sides)
            {
                var porch=V(242.81f,7.59f,-430+s*1.92f);
                Pots(porch,.64f);Pots(porch+V(-.15f,0,s*.69f),.39f);
                for(int i=0;i<5;i++)Vine(V(241.89f,10.18f,-430+s*(2.98f+i*.15f)),Pick(.3f,1.22f),i);
                for(int i=0;i<13;i++)Vine(V(222+s*(10.2f-.29f*i),16.85f,-437.07f),Pick(.32f,1.87f),i);
                Pots(V(222+s*7.3f,17,-436.57f),.655f);
                Pots(V(222+s*8.07f,17,-436.57f),.423f);
                for(int j=0;j<19;j++)BellTown.Spray(close,V(240+1.68f*s,7.12f,-420-j*.915f),.46f,leaf,j,13);
                // Thicken the old arch at its spring points.
                for(int j=0;j<14;j++)
                {
                    var support=V(222+8.66f*s,7,-436.51f);
                    close.surface=FinishID.Stone;
                    var corner=support+V(.49f*(j%2),j*.39f+.177f,0);
                    close.Box(corner,V(1.47f,.374f,1.04f),rock*Pick(.96f,1.47f));
                    if(j==13)Rod(close,corner,V(222+7*s,14.1f,-436.82f),.612f,timber);
                }
                Solid(V(222+8.66f*s+.245f,9.69f,-436.51f),V(1.96f,5.4f,1.06f));
            }
            FinishEdge("Bankside nursery");

            for(int j=0;j<235;j++)
            {
                float a=j*2.4f;
                var p=V(546,0,-768)+Ring(a)*Pick(25,35);
                if(Abs(p.z+768)<4.1f || p.x>570)continue;
                p=Soil(p.x,p.z);
                if(p.y<-.086f)continue;
                var shade=Color.Lerp(jade,C(0x7b8a38),Pick(.01f,.88f));
                for(int k=0;k<5;k++)Frond(close,p,k*1.257f+j,Pick(.58f,1.91f),shade,1.65f,1.299f);
                if(j%4==0)Ginger(p,.75f,j);
            }
            for(int i=0;i<20;i++){
                float a=i*2.4f;
                var q=V(546,0,-768)+Ring(a)*Pick(34,38);
                if(Abs(q.z+768)<5 || q.x>565)continue;
                var p=Soil(q.x,q.z);
                close.surface=FinishID.Stone;
                close.Oval(p,V(3.8f,1.86f,2.75f),rock*.58f,9,6,.28f);
                for(int j=0;j<7;j++)Frond(close,p+Up(1.46f),a+j*2.4f,2.35f,leaf,1.14f,1.52f);
            }
            foreach(int s in sides)
            {
                // Vary the rock silhouettes on both drops, while retaining
                // the walking and flight channels under the pair of falls.
                for(int k=0;k<12;k++)
                {
                    var q=V(567+1.93f*Sin(k*2.4f),.4f+k*.676f,-768+s*(13.15f+1.19f*Cos(k)));
                    close.surface=FinishID.Stone;
                    close.Oval(q,V(1.35f,.942f,1.38f),rock*Pick(.61f,.84f),9,5,.211f);
                    for(int j=0;j<4;j++)Frond(close,q+Up(.58f),j*2.4f,1.1f,leaf,1.4f,1.69f);
                }
                for(int j=0;j<23;j++){
                    var q=V(575+1.22f*Cos(j*.58f),3+j*.86f,-768+s*(18.14f+3.39f*Sin(j*2.4f)));
                    close.surface=FinishID.Stone;
                    close.Oval(q,V(2.41f,1.38f,2.66f),Color.Lerp(rock*.41f,jade,Pick(.06f,.71f)),9,5,.19f);
                    for(int k=0;k<5;k++)Frond(close,q+Up(.92f),k*2.4f,1.78f,leaf,1.26f,1.32f);
                }
            }
            FinishEdge("Upper springs • root banks");

            // Break up the hard edge at the changing wheel track.
            for(int j=0;j<528;j++)
            {
                float z=Pick(-1413,-1359);
                float dx=1.56f*Sin((z+1413)*.16f);
                float width=2.55f+.35f*Cos((z+1413)*.48f);
                var p=V(-1270+dx+(j%2==0?1:-1)*(width+Pick(-.62f,.41f)),16.016f,z);
                close.surface=FinishID.Soil;
                close.Oval(p,V(Pick(.032f,.29f),Pick(.021f,.061f),Pick(.088f,.61f)),Color.Lerp(C(0xca925b),C(0xf4c559),Pick(.04f,.88f)),6,3,.23f);
                if(j%5==1)Meadow(p,Pick(.117f,.217f),true,0);
            }
            foreach(var item in new[]{(V(-1286,16,-1384),3.5f),(V(-1259,16,-1374),3.86f),(V(-1251,16,-1370),2.94f)})
            {
                for(int j=2;j<27;j++)
                {
                    var ray=Ring(PI*j/14);
                    var p=item.Item1+item.Item2*ray;
                    close.surface=FinishID.Oak;
                    close.Pole(p+ray*.014f,item.Item1+ray*(.98f*item.Item2)+Up(2.44f),.041f,.046f,timber,5);
                    var fin=item.Item1+ray*item.Item2*1.081f+Up(2.31f);
                    close.Pole(fin,fin-Up(.121f+.136f*(j%2)),.039f,.072f,j%2==0?straw:rust,6);
                }
            }
            FinishEdge("Plains • rutted sand and tent poles");

            var lane=Slip+V(0,.021f,-9);
            close.surface=FinishID.Paving;
            for(int j=-22;j<=12;j++)
            {
                var at=lane+V(j*2,0,0);
                close.Box(at,V(1.988f,.026f,8.5f),C(0xa7a1a0)*Pick(.84f,1.1f));
                close.Box(at+V(0,.004f,.01f),V(1.81f,.031f,.128f),straw);
                close.Box(at+V(0,0,5.04f),V(1.971f,.035f,.468f),iron);
                for(int i=-6;i<=6;i++)close.Box(at+V(i*.154f,.019f,5.04f),V(.091f,.038f,.449f),zinc);
            }
            foreach(int s in sides)
            {
                for(int i=0;i<5;i++)
                {
                    var at=Slip+V(3.83f*s,0,-1.21f-.51f*i);
                    close.Box(at+Up(.034f),V(2.81f,.021f,.21f),i%2==0?straw:C(0x987423),Yaw(s*12));
                }
                var pin=Slip+V(3.26f*s,0,-1.15f);
                close.surface=FinishID.Iron;
                close.Pole(pin,pin+Up(.95f),.094f,.097f,iron,9);
                close.Pole(pin+Up(.73f),pin+Up(.91f),.101f,.101f,straw);
                close.Pole(pin,pin+Up(.107f),.178f,.181f,zinc);
                Solid(pin+Up(.46f),V(.21f,.94f,.21f));
            }
            FinishEdge("Loading aprons • drainage grates");

            // The return side faces the fortress. Rack windows, climbers
            // and cracks between the plaster and plinth break the blank wall.
            var wall=V(-1339.41f,14,540.56f);
            foreach(int s in sides)
            {
                var centre=wall+V(1.84f*s,1.8f,0);
                close.surface=FinishID.Glow;
                close.Box(centre,V(1.41f,1.49f,.141f),C(0xfbcd7a));
                close.surface=FinishID.Oak;
                close.Box(centre+V(0,-.792f,.113f),V(1.89f,.165f,.421f),timber);
                for(int j=-1;j<=1;j++)close.Box(centre+V(.71f*j,0,.098f),V(.117f,1.51f,.121f),timber);
                for(int j=0;j<4;j++)close.Box(centre+V(0,(j-1.5f)*.478f,.094f),V(1.48f,.092f,.106f),timber);
                Pots(centre+V(.47f*s,-.717f,.22f),.322f);
                Vine(wall+V(3.65f*s,3.32f,.16f),2.87f,s);
                for(int j=0;j<3;j++)
                {
                    close.Box(wall+V(s*3.21f,.53f*j,.053f),V(.94f,.515f,.23f),rock*Pick(.8f,1.25f));
                    Meadow(wall+V(s*Pick(.47f,3.81f),0,.73f),.319f,false,0xdf8186);
                }
            }
            close.Box(wall+Up(1.71f),V(.32f,3.46f,.247f),timber);
            for(int j=-5;j<=5;j++)close.Box(wall+V(.66f*j,.24f,.058f),V(.646f,.487f,.291f),rock*Pick(.92f,1.41f));
            FinishEdge("Grain tally windows");
        }
    }
}
