using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        void Bridges()
        {
            // Connect the same collision layer used by wheels and boots. The
            // arched stone body and parapet are obstacles, the deck is road.
            var b=new BayMesh();var edges=new BayMesh();var glass=new BayMesh();
            void Span(float x,float z,float length,int arches,float half)
            {
                var deck=V(x,TownDeck,z);
                var size=V(half*2,.44f,length);
                b.Box(deck-Up(.22f),size,sand);
                Block(town,deck-Up(.22f),size);
                town.GetChild(town.childCount-1).gameObject.layer=TerrainLayer;
                float step=length/arches;
                for(int k=0;k<=arches;k++)
                {
                    var post=deck+V(0,0,k*step-length*.5f);
                    b.Box(post-Up(4.87f),V(half*2-.39f,8.68f,1.85f),sand*.8f);
                    Block(town,post-Up(4.87f),V(half*2-.39f,8.68f,1.85f));
                    foreach(int s in signs)
                    {
                        var foot=post+V((half-.24f)*s,0,0);
                        b.Box(foot,V(.77f,2.88f,.84f),bone);
                        b.Box(foot+Up(1.43f),V(.96f,.19f,.99f),sand);
                        if(arches<4 || k%2==0)
                        {
                            b.Pole(foot+Up(1.39f),foot+Up(2.19f),.09f,.086f,ink,7);
                            if(arches==3)StreetLamp(b,glass,foot+Up(2.55f));
                            else Lantern(b,foot+Up(2.59f));
                        }
                        else b.Oval(foot+Up(1.64f),Vector3.one*.26f,brass);
                    }
                    if(k==arches)break;
                    for(int i=0;i<13;i++)
                    {
                        float theta=PI*((i+.5f)/13-.5f);
                        float radius=step*.45f;
                        var p=post+V(0,-radius-1.1f+radius*Cos(theta),step*.5f+radius*Sin(theta));
                        b.Box(p,V(half*2-.16f,1.38f,.25f*radius+.18f),i%2==0?bone:sand,Quaternion.Euler(theta*Rad2Deg,0,0));
                    }
                }
                foreach(int s in signs)
                {
                    var side=deck+V(s*(half-.18f),0,0);
                    edges.Box(side+Up(.61f),V(.49f,1.25f,length),sand);
                    if(arches==3)DressedParapet(b,side,length);
                    else b.Box(side+Up(1.25f),V(.63f,.14f,length),bone);
                    b.Box(side+Up(.124f),V(.73f,.29f,length),bone);
                    for(int n=1;n<length;n+=2)
                        b.Box(side+V(0,.75f,n-length*.5f),V(.57f,.45f,.45f),cider,Quaternion.Euler(45,0,0));
                    b.Box(side-V(.74f*s,-.01f,0),V(.13f,.017f,length),cider);
                }
                if(arches==3){
                    Flags(b,deck,Quaternion.identity,half*1.78f,length);
                    for(int j=0;j<length;j++)J();
                }
                else for(int j=0;j<length;j++)
                    b.Box(deck+V(0,.002f,j-length*.5f+.5f),V(half*1.56f,.014f,.968f),
                        Color.Lerp(sand,bone,J(.26f,.68f)));
            }
            Span(0,-381,28,3,5.8f);
            Span(BayBridgeX,(BayBridgeSouth+BayBridgeNorth)*.5f,BayBridgeNorth-BayBridgeSouth,12,BayBridgeHalf);
            Immutable(b.Finish("The bridge of three bells",town,paint));
            glass.Finish("Bridge lamps • panes",town,GlassPane,false,false);
            edges.Finish("Crown bridge parapets",town,paint,true);
        }

        void Promenade()
        {
            var lane=new BayMesh();var trim=new BayMesh();var paving=new BayMesh();
            // Shallow relief over a graded, continuously drivable stone bed.
            void Pave(float x,float z,int length,float w,float yaw,float y)
            {
                var q=Yaw(yaw);
                Vector3 p=V(x,y,z);
                lane.surface=FinishID.Paving;
                lane.Box(p-Up(.064f),V(w,.126f,length),C(0xae957b),q);
                Flags(paving,p,q,w,length,false,x>=47);
                // Existing downstream house colours and tree positions are seeded.
                for(int k=0;k<length*(w<7?2:4);k++)J();
                foreach(int s in signs)
                    lane.Box(p+q*V(s*(w*.5f-.11f),.006f,0),V(.181f,.012f,length),C(0x9f8771),q);
            }
            Pave(0,-332,70,10,0,4.044f);
            Pave(0,-412,34,8,0,4.028f);
            Pave(0,-318,58,10,90,4.066f);
            Pave(-30,-330,48,4,90,4.012f);
            Pave(47,-307,36,6,90,4.032f);
            Pave(66,-433,132,6,90,4.024f);
            Pave(65,-276,91,8.99f,0,4.048f);
            Pave(27,-304,22,6,0,4.018f);
            // The observatory closes the bend of the lane. Carry the
            // paving round to the actual sill without consuming a new seed.
            lane.Box(V(27,3.96f,-291.58f),V(6,.116f,2.84f),sand);
            Flags(paving,V(27,4.018f,-291.58f),Quaternion.identity,6,2.84f);
            lane.Box(V(30.4f,3.977f,-293),V(.8f,.167f,4.64f),sand);
            Flags(paving,V(30.4f,4.061f,-293),Yaw(90),4.64f,.8f,true);
            foreach(int s in signs)
                lane.Box(V(28.52f,4.03f,-293+s*2.345f),V(4.97f,.034f,.094f),brass);
            Pave(-26,-308,16,4,0,4.016f);
            // Shopfronts, the town square mosaic and the original lectern path.
            foreach(int s in signs)
            {
                lane.Box(V(s*6.39f,4.026f,-348.17f),V(3.01f,.102f,38),C(0xa9947c));
                Flags(paving,V(s*6.39f,4.077f,-348.17f),Quaternion.identity,3.01f,38,true);
                Runoff(paving,s);
            }
            lane.Box(V(0,4.019f,-318),V(39,.038f,12.6f),sand);
            foreach(int s in signs)
                lane.Box(V(s*13.83f,4.019f,-312),V(6.5f,.05f,3.11f),bone);
            foreach(int s in signs)
                Flags(paving,V(0,4.038f,-318+s*5.65f),Yaw(90),1.3f,39,true);
            lane.surface=FinishID.Stone;
            Vector3 center=V(0,4.079f,-318);
            for(int i=0;i<48;i++)
            {
                float a=i*PI/24;
                var q=Yaw(Rad2Deg*a);
                lane.Box(center+Ring(a)*4.4f,V(.535f,.021f,.59f),i%2==0?azur:jade,q);
                foreach(float r in new[]{3.83f,5.03f})
                    lane.Box(center+Ring(a)*r,V(.124f*r,.022f,.14f),cider,q);
            }
            DetailBatch(paving,"Cut limestone • raised courses",town,V(0,4,-345),238,false);
            lane.Finish("Honey-stone paving",town,paint,false,false);

            // A continuous route from the provincial highway. Use the actual
            // terrain samples on each side of the road at the graded junction.
            for(int k=0;k<122;k++)
            {
                float z=-551+k;
                var p=Ground(0,z);
                trim.Box(p+Up(.058f),V(8.21f,.083f,1.018f),k%2==0?cider:sand*.83f);
            }
            var turn=V(6,4,-428);
            trim.Pole(turn,turn+Up(3.26f),.14f,.12f,oak);
            trim.Box(turn+Up(2.65f),V(5.1f,.86f,.23f),jade);
            trim.Box(turn+Up(1.69f),V(5.1f,.86f,.23f),ink);
            Words.Sign(town,turn+V(0,2.65f,.14f),180,.43f,"← Rowanweald","← 花楸林");
            Words.Sign(town,turn+V(0,1.69f,.14f),180,.43f,"↑ Petalfall","↑ 落樱乡");
            Block(town,turn+Up(1.58f),V(.31f,3.12f,.31f));
            trim.Finish("South trade road",town,paint,false,false);

            ProcessionalStair();
            Fountain();
        }
    }
}
