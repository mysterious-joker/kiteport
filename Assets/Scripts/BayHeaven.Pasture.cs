using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        Transform surge;
        readonly Transform[] tentEaves=new Transform[2];
        Material weather;
        void HighPasture()
        {
            var p=V(1075,246,-1425);
            NewShelf();
            TableRock(p,40,C(0x83934e));
            TableRock(p+V(89,-4,-50),47,C(0x677852));
            foreach(int s in sides){
                Yurt(p+V(12*s,0,8),3.86f,s<0?cherry:green,false);
                var flap=new BayMesh{surface=FinishID.Linen};
                for(int n=0;n<24;n++){
                    Vector3 Edge(int j,float t){
                        float x=(j-12)*.114f;
                        return V(x,-t*(.83f+.064f*Sin(j*PI/3)),t*(.4f+.066f*Cos(j*PI/2))-.147f*x*x);
                    }
                    flap.Face(Edge(n,0),Edge(n+1,0),Edge(n+1,.87f),Edge(n,.87f),n%6<3?vellum:moon);
                    flap.Face(Edge(n,.87f),Edge(n+1,.87f),Edge(n+1,1),Edge(n,1),s<0?cherry:green);
                }
                var canopy=tentEaves[(s+1)/2]=flap.Scenery("Pasture • rising valance",root,chisel);
                canopy.position=p+V(s*12,2.93f,11.74f);
                Pennon(p+V(9*s,0,12),4.71f,5.9f);
                RidgePine(p+V(s*25,0,13),8,3*s);
                GreenBank(p+V(s*8,0,3),9,330);
            }
            GreenBank(p,34,1720,1.8f);
            for(int j=0;j<7;j++){
                var margin=p+Ring(j*2.399f)*23;
                MountainFlowers(margin,4.9f,30);
                GreenBank(margin,8,105);
            }
            for(int k=0;k<8;k++)
                Wisp(mist,p+V(54,WindRange(-22,-12),-28)+Ring(k)*31,Vector3.right*47,Up(10),snow,.24f);
            for(int k=0;k<20;k++)
                Wisp(mist,p+V(38,WindRange(-41,-14),-104)+Ring(.6f*k)*80,Vector3.right*89,Up(18),snow,.22f);
            var rest=p+V(2.04f,0,-15);
            foreach(int s in sides)
                mass.Box(rest+V(s*.88f,.2f,0),V(.19f,.42f,.52f),indigo);
            for(int i=-1;i<2;i++)mass.Box(rest+V(0,.431f,.17f*i),V(2.47f,.072f,.159f),tea);

            weather=new Material(Resources.Load<Shader>("WeirFront"));
            PastureOx();
            GreenBank(p+V(89,-4,-50),34,810);
            Yurt(p+V(63,-4,-43),3.36f,cherry,false);
            Pennon(p+V(65,-4,-39),3.8f,6.1f);
            RidgePine(p+V(94,-4,-24),11,41);
            EndShelf("Meadow above the jade quay");
            // Curl a moving pennant-shaped veil of cloud, outside the crossing.
            var front=new BayMesh();
            for(int j=0;j<=44;j++)
            for(int k=0;k<=74;k++){
                float u=k/37f-1,v=j/44f;
                float a=v*2.52f;
                int i=front.Point(V(142*u,94*Sin(a)-37-34*u*u,67*(1-Cos(a))),V(u,v,1),ice,1);
                if(k>0&&j>0)front.Quad(i-76,i-75,i,i-1);
            }
            surge=front.Scenery("Cloud river • turning wave",root,weather,false,false);
            surge.position=p+V(61,0,-157);
            var src=silks[silks.Count-1].gameObject.AddComponent<AudioSource>();
            const int rate=22050;
            var tone=new float[rate*7];
            for(int i=0;i<tone.Length;i++){
                float sec=i/(float)rate;
                foreach(var t in new[]{.1f,1.76f,1.95f,4.28f}){
                    float age=sec-t;
                    if(age>0 && age<2.5f){
                        float a=(t<1?398:536)*age*PI*2;
                        tone[i]+=.17f*(Sin(a)+.61f*Sin(a*2.43f)+.42f*Sin(a*4.13f))*Exp(-age*3)*Clamp01(age*400);
                    }
                }
            }
            src.clip=AudioClip.Create("Pasture chimes",tone.Length,1,rate,false);
            src.clip.SetData(tone,0);src.loop=true;src.spatialBlend=1;src.minDistance=5;src.maxDistance=38;
            src.rolloffMode=AudioRolloffMode.Linear;src.volume=.16f;src.Play();
        }

        void WeirTick(float t)
        {
            float phase=Repeat(t,108);
            float strength=Line(phase,8,17)*(1-Line(phase,20,28));
            float fold=ShoreGust(phase);
            for(int j=0;j<2;j++)
                tentEaves[j].localRotation=Quaternion.Euler(-2-2*Sin(t*2.41f+j)-fold*32,0,0);
            Shader.SetGlobalVector("_Overpass",new Vector4((phase-10.85f)*6f,fold,strength,phase));
            surge.gameObject.SetActive(strength>.001f);
            weather.SetFloat("_Lift",strength);
            surge.localScale=V(1,.33f+.86f*strength,.52f+.48f*strength);
            for(int j=0;j<silks.Count;j++)
                silks[j].localRotation=Quaternion.Euler(0,Sin(t*2.1f+j)*9+16,Sin(t*3+j)*6-14+strength*26);
            Migrate(t,strength);
            ConcourseTick(t,strength);
        }
    }
}
