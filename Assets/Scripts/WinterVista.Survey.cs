using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    public static readonly Vector3 Desk=V(629.4f,32,1285.9f), Soup=V(651,32,1117);
    public Transform sight,sketch;
    void Survey()
    {
        var pieces=new BayMesh();
        var bright=new BayMesh();
        var bearing=new BayMesh();
        var cyan=C(0x72d7e7);
        // The open bell seat sights a physical notch at the same azimuth
        // as the high receiver. Light crosses the false sky inside the lens.
        var direction=V(1265-Chart.x,0,-980-Chart.z).normalized;
        var eyelet=Chart+V(0,5.29f,-.39f);
        var slit=eyelet+up*4.19f+direction*5.58f;
        bearing.Pole(eyelet,slit,.033f,.071f,lamp,6);
        bearing.Pole(slit,slit+up*.71f+direction*7,.046f,.024f,glass,6);
        bearing.Oval(slit,V(.16f,.24f,.16f),frost,9,5);
        sight=bearing.Finish("Missing azimuth",root,light,false,false);
        sight.gameObject.layer=6;
        var panel=new BayMesh();
        var sheet=Horn+V(-1.15f,1.64f,.09f);
        panel.Box(sheet,V(1.38f,1.29f,.04f),lamp);
        Kite(panel,sheet-Vector3.forward*.07f,Quaternion.identity,.51f,steel);
        sketch=panel.Finish("Surveyor’s kite",root,paint);
        sketch.gameObject.layer=6;
        for(int j=0;j<48;j++)
        {
            // Occluded bubbles frozen along fissures below the top crust.
            float theta=j*2.39f;
            var at=Chart+Ring(theta)*(16+11*Sin(theta*4))+up*9.94f;
            for(int i=0;i<5;i++)
            {
                var t=at+V(.09f*i,.06f*Sin(i),.19f*i);
                pieces.Oval(t,V(.09f,.031f,.061f),glass,6,4);
            }
        }
        // The winding path from the east postern is always exposed to
        // wind. Alternating granite bollards carry a continuous blue cord.
        Vector3 prev=Vector3.zero;
        for(int j=0;j<58;j++)
        {
            float x=750+j*7.36f,z=BayIsland.AlpineTurn(x);
            var baseP=Ground(x,z+5);
            var cap=baseP+up*1.76f;
            pieces.Pole(baseP-up*.56f,cap,.241f,.133f,steel,7);
            pieces.Pole(cap,cap+up*.27f,.171f,.078f,crimson,6);
            bright.Oval(cap+up*.29f,V(.106f,.124f,.107f),gold,7,4);
            if(j>0)
            {
                var mid=Vector3.Lerp(prev,cap,.5f)-up*.58f;
                pieces.Pole(prev,mid,.042f,.036f,green,5);
                pieces.Pole(mid,cap,.036f,.042f,green,5);
            }
            prev=cap;
            if(j%4==0)pieces.Face(cap,cap+V(1.62f,-.46f,0),cap-up*.79f,cap-up*.42f,crimson);
            if(j%3!=0)continue;
            var rock=Ground(x,z-10);
            float h=2.65f+j*.09f;
            pieces.Oval(rock,V(2.73f,h,2.44f),steel,8,6,.25f);
            pieces.Oval(rock+up*h*.74f,V(2.01f,h*.38f,2.06f),snow,7,5,.26f);
            Stop(rock+up*h*.45f,V(4.16f,h*1.2f,3.65f));
            if(j<30)BayIsland.WinterPines(pieces,Ground(x+2,z-17),8+j*.13f);
        }
        // A second cot at camp, hand-forged picks on hooks and the
        // soup bowl, left within reach of the damaged register.
        void Bench(Vector3 p,float h)
        {
            pieces.Box(p+up*h,V(2.78f,.12f,1.03f),wood);
            Stop(p+up*(h*.5f),V(2.69f,h+.06f,.97f));
            foreach(int i in sides)foreach(int j in sides)
            {
                var foot=p+V(i*1.19f,0,j*.36f);
                pieces.Pole(foot,foot+up*h,.065f,.081f,rust,7);
            }
        }
        Bench(Horn+V(2.72f,0,-1.32f),.96f);
        for(int j=0;j<4;j++)
        {
            var handle=Horn+V(4.16f,1.89f,-1.94f+j*.41f);
            pieces.Pole(handle,handle+up*.61f,.033f,.048f,gold,6);
            pieces.Pole(handle+up*.49f,handle+V(-.29f,.38f,0),.079f,.022f,steel,7);
            pieces.Pole(handle+up*.57f,handle+V(.19f,.57f,0),.034f,.033f,steel,7);
        }
        void Meal(Vector3 p)
        {
            pieces.Pole(p,p+up*.13f,.102f,.194f,crimson,13);
            pieces.Pole(p+up*.13f,p+up*.14f,.169f,.169f,gold,13);
            pieces.Pole(p+V(.02f,.13f,0),p+V(-.19f,.26f,-.11f),.033f,.013f,wood,6);
            pieces.Oval(p+V(.32f,.067f,.12f),V(.108f,.082f,.099f),rust,9,5,.2f);
        }
        Meal(Horn+V(2.66f,1.02f,-1.32f));
        Bench(Desk,.73f);
        pieces.Box(Desk+V(.28f,.813f,0),V(1.14f,.019f,.76f),snow);
        for(int i=0;i<9;i++)
        {
            var mark=Desk+V(.28f,.827f,(i-4)*.073f);
            pieces.Box(mark,V(.67f+.23f*Cos(i),.01f,.021f),i==7?crimson:steel);
        }
        for(int i=0;i<3;i++)
        {
            var p=Desk+V(-1.071f+.22f*i,.81f,0);
            pieces.Pole(p,p+up*(.423f+i*.092f),.094f,.064f,i==2?cyan:gold,12);
        }
        Bench(Soup,.96f);
        for(int i=-1;i<=1;i++)Meal(Soup+V(.74f*i,1.021f,0));
        var fire=Soup+V(0,0,1.87f);
        pieces.Pole(fire,fire+up*.73f,.88f,.68f,steel,12);
        Stop(fire+up*.59f,V(1.43f,1.3f,1.43f));
        bright.Oval(fire+up*.76f,V(.67f,.29f,.63f),gold);
        pieces.Pole(fire+up*.89f,fire+up*1.29f,.39f,.64f,wood,14);
        pieces.Pole(fire+up*1.29f,fire+up*1.31f,.57f,.56f,lamp,14);
        for(int i=0;i<5;i++)
        for(int k=0;k<4;k++)
        {
            var p=Soup+V(1.77f+i*.21f,.11f+k*.219f,0);
            pieces.Pole(p-Vector3.forward,p+Vector3.forward,.108f,.112f,rust,7);
            pieces.Pole(p-Vector3.forward,p-Vector3.forward*1.013f,.079f,.078f,gold,7);
        }
        Stop(Soup+V(2.2f,.51f,0),V(1.1f,1.02f,2));
        for(int j=0;j<2;j++)
        {
            var center=Vane(j)+V(0,.052f,-1.73f);
            for(int i=0;i<12;i++)
            {
                var a=Ring(i*PI/6);
                var b=Ring((i+1)*PI/6);
                pieces.Pole(center+a*.67f,center+b*.67f,.039f,.039f,gold,5);
            }
            foreach(int d in sides)
            {
                var tip=center+Vector3.right*(j==0?-.59f:.59f);
                pieces.Pole(tip,center+Vector3.forward*.21f*d,.043f,.039f,crimson,6);
            }
        }
        pieces.Finish("Frost surveys and the east saddle",root,paint).gameObject.layer=6;
        bright.Finish("Saddle running lights",root,light,false,false).gameObject.layer=6;
    }
}
