using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The library faces east. Keep the reading stands and interactions in the same frame.
    public static Vector3 Stacks(float x,float y,float z)=>V(-29-z,4.14f+y,-308+x);
    public void ShowReadersSky(bool reveal)=>aurelia.ReadersSky(reveal);

    sealed partial class BellTown
    {
        Transform chartWheel, littleSuns, hiddenStars;
        bool skyOpen;
        float skyAngle;
        public void ReadersSky(bool reveal)=>skyOpen=reveal;
        void LibraryTick(float t,float dt)
        {
            if(!chartWheel.gameObject.activeInHierarchy)return;
            skyAngle=MoveTowards(skyAngle,skyOpen?1:0,dt*.53f);
            float mix=SmoothStep(0,1,skyAngle);
            chartWheel.localRotation=Quaternion.Euler(0,0,68*(1-mix));
            littleSuns.localRotation=Yaw(t*5);
            hiddenStars.localScale=Vector3.one*(.001f+.999f*mix);
        }

        // A barrel ceiling over a double-height reading room. The stair occupies
        // one former stack bay. A single continuous collision surface meets the
        // gallery exactly, independently of the visible brass-nosed treads.
        void Scriptorium(Transform f,string en,string zh)
        {
            // Advance the town seed exactly as the old shop did. Bindings use
            // their own sequence so adding a volume cannot move a garden.
            for(int i=0;i<32+48;i++)J();
            for(int shelf=0;shelf<9;shelf++)
                for(int row=0;row<(shelf<3?6:5);row++)
                    for(int k=0;k<11;k++)if((k+row*5)%12!=0){J();J();}

            const float level=4, cornice=8.75f;
            var wood=C(0x593128);var cherry=C(0x934628);var leather=C(0x692239);
            var night=C(0x0e2942);var patina=C(0x226269);
            var leaf=C(0xeabd71);var wax=C(0xffe7af);
            var floor=new BayMesh();var shell=new BayMesh();var trim=new BayMesh();
            var b=new BayMesh();var lit=new BayMesh();var deck=new BayMesh();
            var libraryLight=new Material(Resources.Load<Shader>("FirstLight"));
            libraryLight.SetFloat("_Glass",1);
            Doorway(f,0,false);
            floor.Box(V(0,-.21f,8),V(15.18f,.42f,16.5f),wood);
            // Match the paving and the doorsill, including the reader's route.
            var sill=Quaternion.Euler(-5.6f,0,0);
            var step=V(0,-.046f,-.78f);
            floor.Box(step-sill*Up(.081f),V(3.11f,.162f,1.15f),sand,sill);
            foreach(int side in signs)trim.Box(step+V(1.36f*side,.002f,0),V(.121f,.009f,1.15f),leaf,sill);
            floor.Box(V(0,level-.17f,13.5f),V(15,.34f,5),wood);
            floor.Box(V(-5.6f,level-.17f,5.5f),V(3.8f,.34f,11),wood);
            floor.Finish("Reading room and archive bridge",f,paint,true).gameObject.layer=TerrainLayer;
            shell.Box(V(0,4.375f,16),V(15,cornice,.33f),sand);
            shell.Box(V(0,5.92f,0),V(15,5.66f,.35f),bone);
            foreach(int s in signs)
            {
                float cx=4.5f*s;
                shell.Box(V(7.5f*s,4.375f,8),V(.32f,cornice,16),sand);
                shell.Box(V(cx,.49f,0),V(6,.98f,.36f),sand);
                foreach(int e in signs)shell.Box(V(cx+2.36f*e,2.04f,0),V(1.28f,2.14f,.36f),bone);
                Window(f,trim,V(cx,2.04f,0),3.45f,2.14f,0,patina);
                Lantern(trim,V(s*1.99f,2.38f,-.63f));
                foreach(float x in new[]{1.63f,7.15f})
                {
                    var foot=V(s*x,0,-.28f);
                    trim.Pole(foot,foot+Up(8.49f),.334f,.237f,wood,12);
                    foreach(float y in new[]{.24f,.57f,3.29f,7.62f,8.24f})
                        trim.Pole(foot+Up(y),foot+Up(y+.2f),.44f,.39f,leaf,12);
                }
                // Tall fanlights between the pilasters on the street frontage.
                for(int k=-2;k<=2;k++)
                {
                    float h=3.72f-.29f*k*k;
                    var u=V(cx+k*.816f,4.15f,-.205f);
                    trim.Box(u+Up(h*.5f),V(.836f,h+.16f,.07f),wood);
                    trim.Box(u+Up(h*.5f),V(.724f,h,.1f),k%2==0?patina:night);
                    trim.Box(u+Up(h*.56f),V(.39f,.39f,.13f),leaf,Quaternion.Euler(0,0,45));
                    for(int n=0;n<4;n++)trim.Box(u+Up(n*h/4),V(.82f,.05f,.138f),leaf);
                }
                for(int i=0;i<=4;i++)
                {
                    var pil=V(s*7.59f,0,4*i);
                    trim.Box(pil+Up(4.16f),V(.4f,8.32f,.5f),wood);
                    trim.Box(pil+Up(.48f),V(.6f,1.1f,.78f),bone);
                    trim.Box(pil+Up(7.92f),V(.68f,.33f,.77f),leaf);
                }
                foreach(float y in new[]{.34f,3.9f,8.45f})
                    trim.Box(V(7.55f*s,y,8),V(.5f,.21f,16),wood);
                trim.Box(V(0,s*.49f+3.68f,-.59f),V(5.28f,.08f,.19f),leaf);
            }
            trim.Box(V(0,3.68f,-.49f),V(5.2f,1,.18f),night);
            Words.Sign(f,V(0,3.66f,-.644f),0,.44f,en,zh);
            Gable(shell,trim,7.5f,16,cornice,bone,patina,4);
            shell.Finish("Library • limestone envelope",f,paint,true);
            trim.Finish("Green copper and gold leaf",f,paint,false,false);
            void Arc(BayMesh m,Vector3 p,float r,float rise,float start,float span,Color color,float size,int n)
            {
                Vector3 P(int k){float a=start+span*k/n;return p+V(Cos(a)*r,Sin(a)*rise,0);}
                for(int k=0;k<n;k++)m.Pole(P(k),P(k+1),size,size,color,7);
            }
            // Painted midnight vault with gilt ribs and pinpricks of northern stars.
            var random=new System.Random(711);
            float Dice()=>(float)random.NextDouble();
            Vector3 Arch(float a,float z)=>V(7.36f*Cos(a),7.87f+2.85f*Sin(a),z);
            for(int i=0;i<32;i++)
            {
                float a=i*PI/32,endAngle=(i+1)*PI/32;
                var p=Arch(a,0);var q=Arch(endAngle,0);
                b.Face(p,q,q+V(0,0,16),p+V(0,0,16),i%2==0?night:ink);
                if(i%4==0)b.Pole(p,Arch(a,16),.055f,.055f,leaf);
                for(int j=0;j<8;j++)
                {
                    var star=Arch(Lerp(a,endAngle,Dice()),Dice()*15.6f+.2f)-Up(.046f);
                    lit.Oval(star,Vector3.one*(j==0?.044f:.023f),wax,5,3);
                }
            }
            for(int i=0;i<=4;i++)
            {
                float z=.35f+i*3.82f;
                Arc(b,V(0,7.85f,z),7.31f,2.83f,0,PI,cherry,.169f,32);
                Arc(b,V(0,7.8f,z),7.25f,2.72f,0,PI,leaf,.041f,32);
            }

            // Each bay has separate shelves, recessed backs and spine tooling.
            Color[] bindings={cabernet,night,cider,C(0x34594f),C(0x97553d),C(0x3d4b64),leather,C(0xc69853)};
            void Case(Vector3 basePoint,float yaw,int rows)
            {
                var rot=Yaw(yaw);
                Vector3 P(float x,float y,float z)=>basePoint+rot*V(x,y,z);
                float h=rows*.49f+.18f;
                Block(f,P(0,h/2,0),V(2.58f,h,.56f),rot);
                b.Box(P(0,h/2,.214f),V(2.62f,h,.147f),night,rot);
                foreach(int side in signs){
                    b.Box(P(1.22f*side,h/2,0),V(.15f,h,.72f),wood,rot);
                    b.Box(P(1.22f*side,h/2,-.374f),V(.063f,h,.036f),cherry,rot);
                }
                for(int r=0;r<=rows;r++)
                {
                    float y=.12f+.49f*r;
                    b.Box(P(0,y,0),V(2.6f,.076f,.66f),cherry,rot);
                    b.Box(P(0,y,-.334f),V(2.61f,.022f,.021f),leaf,rot);
                    if(r==rows)break;
                    int count=11+(int)(Dice()*6);
                    float step=2.248f/count;
                    for(int v=0;v<count;v++)
                    {
                        float x=(v+.5f)*step-1.124f,z=-.091f+.05f*Dice(),height=.274f+.13f*Dice();
                        int which=(int)(Dice()*bindings.Length);
                        b.Box(P(x,y+.04f+height/2,z),V(step-.008f,height,.39f),bindings[which],rot);
                        if(v%4!=1)b.Box(P(x,y+.047f+height*.69f,z-.202f),V(step*.81f,.024f,.018f),v%3==0?bone:brass,rot);
                    }
                }
            }
            foreach(int s in signs)
            {
                for(int k=0;k<6;k++)
                {
                    float z=1.55f+k*2.57f;
                    if(s<0 || k==0 || k==5)Case(V(s*6.98f,0,z),90*s,7);
                    Case(V(s*6.98f,level,z),90*s,8);
                }
                for(int j=0;j<2;j++)
                {
                    float x=s*(2.96f+j*2.54f);
                    Case(V(x,0,15.41f),0,7);
                    Case(V(x,level,15.41f),0,8);
                }
                for(int k=0;k<3;k++)
                {
                    float z=2.5f+k*4.32f;
                    var post=V(s*3.84f,0,z);
                    b.Pole(post,post+Up(3.76f),.166f,.131f,wood,12);
                    Block(f,post+Up(1.85f),V(.31f,3.7f,.31f));
                    foreach(float y in new[]{.1f,.41f,3.23f,3.56f})b.Pole(post+Up(y),post+Up(y+.14f),.26f,.243f,leaf,10);
                    if(k<2)
                    {
                        var header=post+V(0,3.53f,2.16f);
                        b.Box(header,V(.311f,.32f,4.34f),wood);
                        foreach(int d in signs)b.Pole(header+V(0,-.77f,1.99f*d),header+V(0,0,1.14f*d),.116f,.139f,cherry);
                    }
                }
                b.Box(V(0,3.59f+s*.17f,11.01f),V(14.96f,.074f,.29f),leaf);
            }

            void Railing(Vector3 a,Vector3 e,int n)
            {
                var d=e-a;
                var rot=Quaternion.LookRotation(d.normalized);
                Block(f,(a+e)*.5f+Up(.56f),V(.13f,1.12f,d.magnitude),rot);
                b.Pole(a+Up(1.09f),e+Up(1.09f),.069f,.069f,cherry);
                b.Pole(a+Up(.25f),e+Up(.25f),.029f,.029f,leaf);
                for(int i=0;i<=n;i++)
                {
                    var p=a+d*i/n;
                    b.Pole(p,p+Up(1.1f),.045f,.035f,wood,7);
                    b.Oval(p+Up(.64f),V(.078f,.143f,.078f),leaf,6,4);
                    if(i%5==0)b.Oval(p+Up(1.17f),Vector3.one*.098f,leaf,8,5);
                }
            }
            Railing(V(-3.78f,4,.21f),V(-3.78f,4,11),30);
            Railing(V(-3.78f,4,11),V(3.91f,4,11),22);
            for(int n=0;n<22;n++)
            {
                float y=(n+1)*4f/22,z=3+(n+.5f)*8/22;
                b.Box(V(5.4f,y-.131f,z),V(2.87f,.215f,.379f),wood);
                b.Box(V(5.4f,y-.021f,z),V(1.82f,.018f,.377f),leather);
                b.Box(V(5.4f,y-.011f,z-.17f),V(2.82f,.018f,.041f),leaf);
            }
            var tilt=Quaternion.Euler(-26.56505f,0,0);
            var under=V(5.4f,2,7);
            deck.Box(under-tilt*Up(.15f),V(2.9f,.3f,Sqrt(80)),wood,tilt);
            deck.Finish("Gallery • oak stair bed",f,paint,true,false).gameObject.layer=TerrainLayer;
            foreach(float x in new[]{4.01f,6.79f})Railing(V(x,0,3),V(x,4,11),22);
            // Step the cupboard down toward the toe. Its top must always
            // sit below the incline, even at the low edge of each cabinet.
            for(int i=0;i<5;i++)
            {
                float h=.29f+.365f*i,z=4.18f+.73f*i;
                var p=V(5.4f,h*.5f,z);
                b.Box(p,V(2.78f,h,.732f),wood);
                Block(f,p,V(2.78f,h,.732f));
            }
            Rug(b,V(0,0,7.52f),4.13f,14.46f,leather);
            Rug(b,V(0,level,13.15f),6.45f,3.57f,patina);
            for(int i=0;i<24;i++)
                b.Box(V(0,.004f,.33f+i*.65f),V(14.6f,.009f,.641f),Color.Lerp(wood,cherry,Dice()*.64f));

            void Manuscript(Vector3 p)
            {
                foreach(int s in signs)
                {
                    var q=Quaternion.Euler(0,0,-s*9);
                    var half=p+V(.213f*s,.079f,0);
                    b.Box(half,V(.45f,.061f,.55f),leather,q);
                    b.Box(half+Up(.047f),V(.417f,.049f,.51f),bone,q);
                    for(int k=0;k<8;k++)
                        b.Box(half+V(0,.074f,.142f-.043f*k),V(.22f+Dice()*.114f,.007f,.009f),k==0?cabernet:wood,q);
                    b.Box(half+V(s*.137f,.075f,.117f),V(.04f,.01f,.31f),brass,q);
                }
            }
            void Lamp(Vector3 p)
            {
                b.Pole(p,p+Up(.063f),.132f,.094f,leaf,12);
                b.Pole(p,p+Up(.46f),.024f,.022f,brass);
                b.Pole(p+Up(.47f),p+Up(.35f),.052f,.21f,patina,18);
                lit.Pole(p+Up(.355f),p+Up(.314f),.2f,.184f,wax,16);
                b.Oval(p+Up(.49f),Vector3.one*.043f,leaf);
            }
            Table(f,b,V(0,0,3.61f),3.6f,1.13f,1);
            b.Box(V(0,.46f,3.12f),V(3.34f,.89f,.1f),wood);
            for(int k=-1;k<=1;k++){
                b.Box(V(k*1.07f,.48f,3.05f),V(1,.68f,.08f),leaf);
                b.Box(V(k*1.07f,.48f,3.041f),V(.948f,.636f,.086f),cherry);
                b.Box(V(k*1.07f,.48f,2.99f),V(.24f,.24f,.034f),leaf,Quaternion.Euler(0,0,45));
            }
            Lamp(V(-1.4f,1,3.59f));Manuscript(V(-.57f,1,3.63f));Cup(b,V(1.21f,1,3.47f));
            foreach(int s in signs)
            {
                Table(f,b,V(2.52f*s,0,8.27f),1.27f,3.35f);
                Lamp(V(2.52f*s,.86f,8.27f));
                foreach(int e in signs)
                {
                    float z=8.27f+e*1.09f;
                    Manuscript(V(2.51f*s,.86f,z));
                    Table(f,b,V(2.53f*s,0,z+.62f),.65f,.55f,.49f);
                    b.Box(V(2.53f*s,.76f,z+.87f),V(.637f,.61f,.086f),cherry);
                    b.Box(V(2.53f*s,.84f,z+.916f),V(.46f,.267f,.017f),leather);
                }
            }
            // The back of the facade is a gallery of leaded lancets.
            b.Box(V(0,4.02f,.21f),V(14.71f,.18f,.15f),wood);
            b.Box(V(0,8.17f,.21f),V(14.71f,.13f,.15f),wood);
            foreach(int s in signs)
            {
                float cx=4.5f*s;
                for(int k=-2;k<=2;k++)
                {
                    float h=3.72f-.29f*k*k;
                    var u=V(cx+k*.816f,4.15f,.214f);
                    b.Box(u+Up(h*.5f),V(.836f,h+.16f,.07f),wood);
                    lit.Box(u+Up(h*.5f),V(.703f,h,.10f),k%2==0?C(0x246674):night);
                    for(int n=0;n<4;n++){
                        var center=u+Up((n+.5f)*h/4);
                        b.Box(center,V(.825f,.064f,.113f),leaf);
                        lit.Box(center,V(.261f,.261f,.128f),n%2==0?brass:patina,Quaternion.Euler(0,0,45));
                    }
                }
                b.Box(V(1.71f*s,6.27f,.24f),V(.28f,4.46f,.26f),wood);
            }
            var crest=V(0,6.18f,.28f);
            b.Pole(crest,crest+V(0,0,.03f),1.46f,1.46f,night,40);
            Arc(b,crest+V(0,0,.08f),1.44f,1.44f,0,PI*2,leaf,.065f,44);
            for(int j=0;j<12;j++)
            {
                var q=Quaternion.Euler(0,0,j*30);
                var p=crest+q*V(0,.92f,.11f);
                lit.Box(p,V(.068f,.47f,.082f),wax,q);
                lit.Oval(p+q*Up(.29f),Vector3.one*.082f,brass);
            }
            foreach(int s in signs){
                var q=Quaternion.Euler(0,0,14*s);
                lit.Box(crest+V(.29f*s,0,.13f),V(.57f,.73f,.046f),wax,q);
            }

            // A cart of returned books in the gallery.
            Table(f,b,V(-4.86f,4,2.4f),1.55f,1);
            Lamp(V(-5.38f,4.86f,2.53f));
            for(int k=0;k<5;k++)b.Box(V(-4.72f,4.92f+k*.105f,2.42f),V(.55f,.101f,.44f),bindings[k],Yaw(-18+k*9));
            Table(f,b,V(0,0,13.8f),3.1f,1.38f);
            Manuscript(V(0,.86f,13.54f));
            foreach(int s in signs){
                Lamp(V(1.17f*s,.86f,13.8f));
                for(int k=0;k<3;k++)b.Box(V(.79f*s,.914f+k*.11f,14.07f),V(.48f,.1f,.52f),bindings[k+1],Yaw(k*6*s));
            }
            Arc(b,V(0,1.59f,15.25f),1.46f,1.45f,0,PI,wood,.148f,24);
            b.Box(V(0,1.52f,15.55f),V(3.46f,3.07f,.32f),wood);
            for(int j=-3;j<=3;j++)
                for(int i=0;i<6-Abs(j);i++){
                    var p=V(j*.357f,.272f+i*.386f,15.28f);
                    b.Box(p,V(.335f,.36f,.25f),cherry);
                    b.Box(p-V(0,0,.13f),V(.22f,.11f,.01f),leaf);
                    b.Box(p-V(0,0,.144f),V(.165f,.064f,.02f),bone);
                    b.Oval(p-V(0,.111f,.133f),Vector3.one*.041f,brass);
                }

            // A suspended brass model of the sky, nested in a fixed ecliptic.
            var c=V(0,6.11f,7.31f);
            b.Pole(c,c+Up(4.5f),.037f,.049f,leaf);
            Arc(b,c,1.57f,1.57f,0,2*PI,brass,.054f,48);
            var planets=new BayMesh();
            lit.Oval(c,Vector3.one*.466f,wax,24,15);
            for(int j=0;j<3;j++)
            {
                var axis=Quaternion.Euler(-28+28*j,47*j,16*j);
                Vector3 P(int k)=>axis*Ring(k*PI/24)*(.9f+j*.41f);
                for(int k=0;k<48;k++)planets.Pole(P(k),P(k+1),.023f,.023f,leaf,6);
                planets.Oval(P(6+j*11),Vector3.one*(.122f+j*.046f),bindings[j+2],14,9);
            }
            // The great planisphere on the upper landing. Lining up its swan
            // returns the constellations to the two blank margins of the wall.
            var dial=V(0,6.66f,14.83f);
            b.Pole(dial+V(0,0,.56f),dial,2.34f,2.34f,night,64);
            Block(f,V(0,6.6f,15.16f),V(4.68f,4.6f,.66f));
            var wheel=new BayMesh();var script=new BayMesh();
            Arc(b,dial,2.39f,2.39f,0,2*PI,cherry,.138f,60);
            for(int j=0;j<4;j++)Arc(b,dial,.91f+.47f*j,.91f+.47f*j,0,2*PI,leaf,.021f,60);
            for(int k=0;k<60;k++)
            {
                var v=V(Sin(k*PI/30),Cos(k*PI/30),0);
                b.Pole(dial+v*2.32f,dial+v*(k%5==0?2.04f:2.23f),.02f,.02f,brass,6);
                if(k%5==0)lit.Oval(dial+v*2.36f,Vector3.one*.078f,wax,8,5);
                var a=Dice()*2*PI;
                lit.Oval(dial+V(Sin(a),Cos(a),0)*(.21f+Dice()*1.72f),Vector3.one*.024f,wax,5,3);
            }
            // Five-star wing, bent neck and one bright eye.
            Vector3[] swan={V(-1.65f,.4f,0),V(-.44f,.14f,0),V(0,-.55f,0),V(.46f,-.41f,0),
                V(.59f,.31f,0),V(1.18f,.94f,0),V(1.54f,.83f,0)};
            for(int i=0;i<swan.Length;i++){
                if(i>0)wheel.Pole(swan[i-1],swan[i],.031f,.031f,leaf);
                wheel.Oval(swan[i],Vector3.one*(i==5?.14f:.074f),wax,10,5);
            }
            foreach(int s in signs)
            {
                var p=V(.21f,0,0);
                for(int i=1;i<=7;i++)
                {
                    var u=V(s*(.26f+i*.64f),.85f*Sin(.42f*i),-.25f*i);
                    script.Pole(p,u,.021f,.021f,leaf);
                    script.Oval(u,Vector3.one*.1f,wax);
                    script.Pole(u,u+V(-s*.27f,-.35f,-.35f),.048f,.009f,brass);
                    p=u;
                }
                b.Pole(dial+V(.32f*s,-2.65f,-.41f),dial+V(.32f*s,-1.39f,-.41f),.081f,.058f,leaf);
            }
            Arc(b,dial+V(0,-1.49f,-.45f),.484f,.484f,0,2*PI,cider,.069f,32);
            b.Pole(dial+V(0,-1.96f,-.45f),dial+V(0,-1.06f,-.45f),.04f,.04f,leaf);
            var shade=new Material(Resources.Load<Shader>("ReadersLight"));
            var detail=b.Finish("Walnut stacks • interleaved calf and gilt",f,shade,false,false);
            detail.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
            lit.Finish("Lamp glass and stars",detail,libraryLight,false,false);
            littleSuns=planets.Finish("Planetarium",detail,warm,false,false);
            littleSuns.localPosition=c;
            chartWheel=wheel.Finish("The Swan",detail,libraryLight,false,false);
            chartWheel.localPosition=dial-V(0,0,.09f);
            hiddenStars=script.Finish("The outstretched wings",detail,libraryLight,false,false);
            hiddenStars.localPosition=dial-V(0,0,.26f);
            rooms.Add(new Room{frame=f,detail=detail.gameObject,clearance=10.52f,size=new Vector2(7.5f,16)});
        }
    }
}
