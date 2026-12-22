using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void KitchenLine(BayMesh b)
        {
            // The family wash follows the same breeze as the market pennants.
            // Stay high enough for the side passage, clear of ground paths.
            var start=V(14.79f,4,-357.31f);
            var end=V(14.79f,4,-355.14f);
            Vector3 Peg(float u)=>Vector3.Lerp(start,end,u)+Up(3.38f-.12f*Sin(PI*u));
            b.surface=FinishID.Linen;
            for(int i=0;i<10;i++)b.Pole(Peg(i*.1f),Peg((i+1)*.1f),.01f,.01f,oak,4);
            for(int k=0;k<3;k++){
                var color=k==1?C(0x98b3ad):C(0xedd9b0);
                float h=k==0?.96f:k==1?.577f:.86f;
                for(int i=0;i<=8;i++){
                    var p=Peg(.048f+k*.303f+i*.036f);
                    var n=V(-1,0,.44f*Sin(i*2.6f)).normalized;
                    float ripple=.047f*Cos(i*2.1f);
                    int v=b.Point(p,n,color*.93f);
                    b.Point(p+V(ripple-.053f,-.46f*h,0),n,color,.306f);
                    b.Point(p+V(ripple-.142f,-.83f*h,.012f),n,color,.56f);
                    b.Point(p+V(ripple-.158f,-.91f*h,.018f),n,color,.611f);
                    b.Point(p+V(ripple-.153f,-h-.29f*ripple,.021f),n,color,.66f);
                    if(i>0){
                        b.Quad(v-5,v-4,v+1,v);
                        b.Quad(v-4,v-3,v+2,v+1);
                        b.Quad(v-3,v-2,v+3,v+2);
                        b.Quad(v-2,v-1,v+4,v+3);
                    }
                }
                foreach(int s in signs){
                    var pin=Peg(.194f+k*.303f+s*.126f);
                    b.Box(pin,V(.026f,.12f,.028f),cider,Quaternion.Euler(0,0,9*s));
                }
            }
            b.surface=FinishID.Auto;
        }

        void Yards()
        {
            var m=new BayMesh();
            var random=new System.Random(7421);
            float Sample()=>(float)random.NextDouble();
            // Rough margins follow walls and gutter outlets instead of filling
            // the well-trodden streets. The bank grasses wane at the landing.
            void Verge(Vector3 a,Vector3 b,float broad,float rise,int count,bool buds)
            {
                var v=(a-b).normalized;
                var side=Vector3.Cross(v,Vector3.up);
                m.surface=FinishID.Leaf;
                for(int i=0;i<count;i++){
                    float u=Sample();
                    var p=Vector3.Lerp(a,b,u)+side*((Sample()-.5f)*broad);
                    p=(p.x< -43?Ground(p.x,p.z):V(p.x,4,p.z))-Up(.032f);
                    if(p.y<.08f)continue;
                    Color c=Color.Lerp(C(0x396444),C(0x91ab52),Sample());
                    var h=rise*(.46f+.48f*Sample()+.17f*Cos(u*7.2f));
                    for(int j=0;j<8;j++){
                        var d=Ring(j*2.41f+i);
                        var r=d*(.144f+.163f*Sample())+Up(h*(.37f+.66f*Sample()));
                        Blade(m,p,r,.013f+.017f*Sample(),c,.183f,-d+Up(.633f));
                        if(j%2==0)Blade(m,p+d*.058f,r*.676f,.028f,c*.93f,.141f,-d+Up(.49f));
                    }
                    if(buds && i%6==2){
                        var tip=p+V(.033f,h+.083f,.091f*Sin(i));
                        m.Pole(p,tip,.007f,.004f,c,4);
                        Floret(m,tip,V(.44f,1,Sin(i)).normalized,.052f+.019f*Sample(),i%12==2?bone:C(0xd7b05f),5,i);
                    }
                }
            }
            foreach(float y in new[]{-356.29f,-343.77f,-331.03f}){
                Verge(V(8.34f,0,y),V(16.95f,0,y),.49f,.293f,49,true);
                Verge(V(8.18f,0,y+.67f),V(15.95f,0,y+.67f),.383f,.273f,27,false);
            }
            Verge(V(-8.23f,0,-343.26f),V(-18.95f,0,-343.51f),.371f,.291f,40,true);
            Verge(V(-8.18f,0,-347.4f),V(-16.41f,0,-347.44f),.288f,.222f,38,false);
            Verge(V(8.33f,0,-369.11f),V(16.43f,0,-369.26f),.731f,.386f,49,true);
            Verge(V(-8.68f,0,-370.34f),V(-21.27f,0,-370.49f),.796f,.458f,62,false);
            Verge(V(17.15f,0,-326.46f),V(27.81f,0,-326.4f),.615f,.264f,42,true);
            Verge(V(-43.91f,0,-332.32f),V(-53.15f,0,-332.44f),.328f,.272f,65,true);
            Verge(V(-45.21f,0,-327.51f),V(-53.41f,0,-327.47f),.418f,.473f,78,true);
            Verge(V(-52.67f,0,-334.19f),V(-52.68f,0,-352.89f),1.612f,.377f,71,false);
            Verge(V(-47.1f,0,-333.22f),V(-53.8f,0,-333.35f),.881f,.269f,66,false);
            Verge(V(-45.69f,0,-326.65f),V(-53.41f,0,-326.37f),.867f,.372f,92,true);
            foreach(int s in signs){
                for(int j=0;j<13;j++){
                    var p=Ground(-45-j*.591f,-330+s*(2.49f+.4f*Sin(2.4f*j)));
                    p.y-=.04f;
                    m.surface=FinishID.Stone;
                    m.Oval(p,V(.141f+.073f*Cos(j),.117f,.145f),C(0xbda784),7,4,.29f);
                }
            }
            KitchenLine(m);
            DetailBatch(m,"Wild edges, yard wash and shore grass",town,V(-19,4,-343),91,true);
        }
    }
}
