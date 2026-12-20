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
            var b=new BayMesh();var edges=new BayMesh();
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
                            Lantern(b,foot+Up(2.59f));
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
                    b.Box(side+Up(1.25f),V(.63f,.14f,length),bone);
                    b.Box(side+Up(.124f),V(.73f,.29f,length),bone);
                    for(int n=1;n<length;n+=2)
                        b.Box(side+V(0,.75f,n-length*.5f),V(.57f,.45f,.45f),cider,Quaternion.Euler(45,0,0));
                    b.Box(side-V(.74f*s,-.01f,0),V(.13f,.017f,length),cider);
                }
                for(int j=0;j<length;j++)
                    b.Box(deck+V(0,.002f,j-length*.5f+.5f),V(half*1.56f,.014f,.968f),
                        Color.Lerp(sand,bone,J(.26f,.68f)));
            }
            Span(0,-381,28,3,5.8f);
            Span(BayBridgeX,(BayBridgeSouth+BayBridgeNorth)*.5f,BayBridgeNorth-BayBridgeSouth,12,BayBridgeHalf);
            b.Finish("The bridge of three bells",town,paint);
            edges.Finish("Crown bridge parapets",town,paint,true);
        }

        void Promenade()
        {
            var lane=new BayMesh();var trim=new BayMesh();
            // Shallow relief over a graded, continuously drivable stone bed.
            void Pave(float x,float z,int length,float w,float yaw,float y)
            {
                var q=Yaw(yaw);
                Vector3 p=V(x,y,z);
                lane.Box(p-Up(.064f),V(w,.126f,length),sand*.83f,q);
                for(int k=0;k<length;k++)
                {
                    float offset=(k%2)*.76f;
                    int count=w<7?2:4;
                    for(int i=0;i<count;i++)
                    {
                        float left=i*w/count+(i==0?0:offset);
                        float right=(i+1)*w/count+(i+1==count?0:offset);
                        var center=p+q*V((left+right-w)*.5f,0,(k+.5f)-length*.5f);
                        lane.Box(center,V(right-left-.031f,.019f,.969f),Color.Lerp(bone,sand,J(.37f,1)),q);
                    }
                }
                foreach(int s in signs)
                    lane.Box(p+q*V(s*(w*.5f-.38f),.012f,0),V(.131f,.018f,length),oak,q);
            }
            Pave(0,-332,70,10,0,4.044f);
            Pave(0,-412,34,8,0,4.028f);
            Pave(0,-318,58,10,90,4.066f);
            Pave(-30,-330,48,4,90,4.012f);
            Pave(47,-307,36,6,90,4.032f);
            Pave(66,-433,132,6,90,4.024f);
            Pave(65,-276,91,8.99f,0,4.048f);
            Pave(27,-304,22,6,0,4.018f);
            Pave(-26,-308,16,4,0,4.016f);
            // Shopfronts, the town square mosaic and the original lectern path.
            foreach(int s in signs)
                lane.Box(V(s*6.39f,4.026f,-348.17f),V(3.01f,.102f,38),bone);
            lane.Box(V(0,4.019f,-318),V(39,.038f,12.6f),sand);
            foreach(int s in signs)
                lane.Box(V(s*13.83f,4.019f,-312),V(6.5f,.05f,3.11f),bone);
            Vector3 center=V(0,4.079f,-318);
            for(int i=0;i<48;i++)
            {
                float a=i*PI/24;
                var q=Yaw(Rad2Deg*a);
                lane.Box(center+Ring(a)*4.4f,V(.535f,.021f,.59f),i%2==0?azur:jade,q);
                foreach(float r in new[]{3.83f,5.03f})
                    lane.Box(center+Ring(a)*r,V(.124f*r,.022f,.14f),cider,q);
            }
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
