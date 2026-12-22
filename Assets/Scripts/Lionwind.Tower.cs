using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

internal sealed partial class Lionwind
{
    void Roof()
    {
        // Two long slate slopes leave a traversable ridge terrace between them.
        float y=17.5f;
        foreach(int s in Mirror)
        {
            var start=V(0,y,36+s*12.7f);
            var ridge=V(0,24,36+6*s);
            var dir=ridge-start;var q=Quaternion.FromToRotation(Vector3.forward,dir.normalized);
            if(s<0)q=Quaternion.Euler(-44,0,0);else q=Quaternion.Euler(44,0,0);
            // Northern slope breaks at the stairs. Southern eave shelters the truss walk.
            float w=s==1?23:61;
            b.Box((start+ridge)*.5f,V(w,.22f,dir.magnitude),slate,q);
            Solid((start+ridge)*.5f,V(w,.22f,dir.magnitude),q);
            for(int j=0;j<=18;j++)
            {
                var p=Vector3.Lerp(start,ridge,j/18f);
                b.Box(p+Vector3.up*.15f,V(w,.09f,.115f),j%4==0?lead:slate*1.14f,q);
            }
            for(int x=s==1?-6:-18;x<=(s==1?6:18);x+=6)
            {
                b.Pole(start+V(x,-.23f,0),ridge+V(x,-.23f,0),.235f,.183f,oak,8);
                Post(V(x,y,36+6*s),6.5f,.17f,.17f,oak,8);
                b.Pole(V(x,20.9f,36+6*s),V(x,23.5f,36+3*s),.13f,.13f,clay);
            }
            for(int x=-24;x<=24;x+=8)
            {
                if(s>0&&Abs(x)>10 || Abs(x)<9)continue;
                var p=start+V(x,1.55f,-s*1.64f);
                Box(p,2.54f,2.64f,2.1f,cut);
                Box(p+V(0,.16f,1.07f*s),1.53f,1.88f,.081f,dusk);
                Box(p+V(0,.16f,1.13f*s),.1f,1.97f,.12f,cap);
                Box(p+V(0,.14f,1.13f*s),1.63f,.12f,.12f,cap);
                foreach(int e in Mirror)b.Box(p+V(e*.73f,1.71f,0),V(1.96f,.18f,2.7f),lead,Quaternion.Euler(0,0,-e*31));
            }
            if(s<0)for(int x=-16;x<=16;x+=32){
                Box(V(x,23,36+s*7.5f),1.25f,6,1.48f,rockwork,true);
                Box(V(x,26,36+s*7.5f),1.61f,.34f,1.81f,sill);
                for(int i=-1;i<=1;i+=2)Post(V(x+.33f*i,26,36+s*7.5f),.8f,.29f,.23f,clay);
            }
            Guard(V(s*30,y,24),V(s*30,y,48));
            Guard(V(s*30,y,48),V(s*18,y,48));Guard(V(s*14,y,48),V(0,y,48));
            Guard(V(s*20,y,48),V(s*20,y,42));
            // Above the top stair the flanking parapets are open to landing.
            Box(V(26*s,20.5f,30),.43f,6,.43f,oak,true);
            Box(V(26*s,20.5f,40),.43f,6,.43f,oak,true);
        }
        Box(V(0,24,36),40,.36f,12.2f,slate,true);
        for(int x=-18;x<=18;x+=6)
            Box(V(x,23.64f,36),.33f,.34f,12.31f,oak);
        // The medieval watch stands behind the later apartments. The two
        // passage stairs sit outside the slate roof, accessible from either end.
        for(int side=-1;side<=1;side+=2){
            Flight(V(side*16,17.5f,43),V(side*16,24,56),3.8f,cut);
            Slab(side*16-2,side*16+2,56,60,24,cut);
            Slab(side<0?-14:9,side<0?-9:14,56,60,24,cut);
            foreach(int d in Mirror)Guard(V(side*16+d*1.9f,17.5f,43),V(side*16+d*1.9f,24,56));
            Guard(V(side*18,24,56),V(side*18,24,60));
            Guard(V(side*18,24,60),V(side*9,24,60));
            Guard(V(side*14,24,56),V(side*9,24,56));
            // Clear the path through the north parapet where each ramp crosses.
        }
        Finish("Slate, dormers and tied oak trusses");
        SignalHouse();
    }

    void SignalHouse()
    {
        // Access the square watch from the twin high bridges. Its battered
        // lower storeys retain blind slits beneath the residence's later silk.
        Box(V(0,11.94f,58),18,24,18,rockwork,true);
        for(int j=0;j<22;j++)
        {
            float y=j*1.075f+.55f;
            foreach(int s in Mirror)for(int k=0;k<8;k++){
                var c=Color.Lerp(rockwork,sill,.28f+.23f*Sin(33*j+13*k));
                Box(V(s*9,y,k*2.25f+50.125f),.18f,1.058f,2.227f,c);
                Box(V(k*2.25f-7.875f,y,58+9*s),2.227f,1.058f,.18f,c);
            }
        }
        Slab(-9,9,49,67,24,cut);
        foreach(int s in Mirror)
        {
            Portal(V(s*9,24,58),18,6,1,sill,true);
            Box(V(0,27,58+s*9),18,6,.55f,sill,true);
            for(int z=51;z<67;z+=4){
                if(Abs(z-58)<2)continue;
                for(int i=1;i<4;i++)Box(V(9.14f*s,6*i+1,z),.084f,2,.32f,dusk);
            }
            // A brass runner turns around the low underside. A narrow
            // equipment locker fills the unusable wedge under the flight.
            Box(V(5*s,24.54f,55.14f),2.88f,1.08f,.72f,oak,true);
            Box(V(5*s,24.54f,55.51f),2.49f,.91f,.09f,clay);
            for(int e=-1;e<=1;e+=2)Blob(V(5*s+e*.48f,24.69f,55.61f),.068f,.068f,.063f,brasswork);
            Box(V(7.78f*s,24.016f,54.56f),.071f,.021f,7.1f,brasswork);
            Box(V(6.39f*s,24.016f,51),2.83f,.021f,.071f,brasswork);
            b.Pole(V(5*s,24.03f,51),V(5*s,24.03f,51.88f),.042f,.042f,brasswork);
            foreach(int e in Mirror)b.Pole(V(5*s,24.03f,51.88f),V(5*s+.29f*e,24.03f,51.56f),.044f,.044f,brasswork);
            // Both alternate ascents meet on the open signal platform.
            Flight(V(5*s,24,52),V(5*s,30,64),3.2f,sill);
            foreach(int e in Mirror)Guard(V(5*s+1.57f*e,24,52),V(5*s+1.57f*e,30,64));
            Slab(7*s-1.98f*(1-s)*.5f,7*s+1.98f*(1+s)*.5f,52,64,30,cut);
            Guard(V(9*s,30,49),V(9*s,30,67));
            Guard(V(-9,30,58+9*s),V(9,30,58+9*s));
            Guard(V(3*s,30,52),V(3*s,30,64));
        }
        Slab(-9,9,49,52,30,cut);Slab(-9,9,64,67,30,cut);Slab(-3,3,52,64,30,cut);
        for(int j=-4;j<=4;j++)foreach(int s in Mirror)
        {
            Box(V(j*2,30.6f,58+s*9),1.08f,1.23f,.81f,rockwork);
            Box(V(9*s,30.6f,j*2+58),.81f,1.23f,1.08f,rockwork);
        }
        Post(V(0,30,58),14,.18f,.088f,oak);Blob(V(0,44,58),.28f,.32f,.28f,fire);
        for(int i=0;i<16;i++)
        {
            Vector3 P(int k,float h)=>V(k*.48f,43.6f-h-k*.062f,58+Sin(k*.52f)*.62f);
            b.Face(P(i,0),P(i+1,0),P(i+1,3.94f),P(i,3.94f),i==0||i==15?fire:imperial);
            b.Face(P(i,.46f)+Vector3.back*.03f,P(i+1,.46f)+Vector3.back*.03f,P(i+1,.6f)+Vector3.back*.03f,P(i,.6f)+Vector3.back*.03f,brasswork);
        }
        // Clock, ratchet frame and two descending lead weights.
        foreach(int s in Mirror){
            b.Pole(V(0,27,49),V(0,27,48.49f),2.42f,2.42f,brasswork,40);
            b.Pole(V(0,27,48.47f),V(0,27,48.42f),2.24f,2.24f,slate,40);
            Post(V(s*1.45f,24,54),4.67f,.082f,.082f,oak);
            Post(V(s*1.45f,24.55f,54),1.02f,.22f,.22f,brasswork);
        }
        for(int j=0;j<12;j++)
        {
            var q=Quaternion.Euler(0,0,j*30);
            b.Box(V(0,27,48.34f)+q*V(0,1.94f,0),V(.13f,.42f,.14f),fire,q);
        }
        // An escape wheel steps one tooth for each crossing of the bob.
        b.Pole(V(0,26.82f,53.42f),V(0,26.82f,54.47f),.185f,.185f,lead,12);
        foreach(int side in Mirror){
            b.Pole(V(side*1.45f,28.42f,54),V(0,26.82f,54.24f),.041f,.041f,brasswork);
            Box(V(side*.905f,28.75f,54),1.826f,.235f,.26f,clay);
            Post(V(side*1.45f,25.55f,54),3.24f,.022f,.022f,dusk,6);
        }
        Finish("Clock frame");
        for(int j=0;j<32;j++)
        {
            var q=Quaternion.Euler(0,0,j*11.25f);
            var u=q*V(0,1.29f,0);
            b.Box(q*V(0,1.38f,0),V(.131f,.197f,.22f),brasswork,q);
            b.Pole(u,Quaternion.Euler(0,0,(j+1)*11.25f)*V(0,1.29f,0),.072f,.072f,clay);
            if(j%4==0)b.Pole(Vector3.zero,u,.065f,.065f,brasswork);
        }
        escapeWheel=Finish("Lion guard · ratchet");escapeWheel.localPosition=V(0,26.82f,54);
        Post(V(0,-3.98f,0),4,.028f,.033f,oak);
        b.Pole(V(0,-3.68f,-.12f),V(0,-3.68f,.12f),.28f,.28f,brasswork,24);
        Blob(V(0,-3.68f,-.115f),.154f,.154f,.039f,fire);
        bob=Finish("Meridian regulator");bob.localPosition=V(0,28.63f,53.57f);
        Solid(V(0,26,54),V(3.1f,4,.43f));
        Finish("Ancient watch · relay terrace");
        Box(V(0,.86f,0),.124f,1.85f,.15f,fire);
        minuteHand=Finish("Minute hand");minuteHand.localPosition=V(0,27,48.17f);
        Box(V(0,.52f,0),.184f,1.3f,.15f,fire);
        hourHand=Finish("Hour hand");hourHand.localPosition=V(0,27,48);
    }

    void Headquarters()
    {
        // Visible from the gallery, rather than another isolated room.
        for(int j=0;j<36;j++)
        {
            float x=-8.75f+.5f*j;
            var end=V(x,10.23f,47.62f);
            b.Box(end+V(0,-2.06f,0),V(.503f,4.33f,.07f),j%2==0?jadeSilk:cut);
            b.Pole(end+Vector3.up*.15f,V(x,11.52f,44),.3f,.27f,j%2==0?jadeSilk:cut,8);
            b.Pole(V(x,11.52f,44),V(x,10.42f,40.33f),.27f,.3f,j%2==0?jadeSilk:cut,8);
            Blob(end,.26f,.33f,.18f,brasswork,8);
        }
        Box(V(0,6.96f,45.77f),6,.19f,2.62f,oak,true);
        Box(V(0,7.07f,45.77f),5.66f,.05f,2.32f,cut);
        foreach(int s in Mirror)foreach(int e in Mirror)Post(V(2.6f*s,6,45.77f+.96f*e),.91f,.085f,.13f,oak);
        for(int j=0;j<24;j++)
        {
            var p=V(-2.28f+.16f*j,7.11f,45.75f+.51f*Sin(j*.6f));
            b.Pole(p,p+V(.16f,0,.51f*(Sin(.6f*(j+1))-Sin(.6f*j))),.043f,.043f,lead);
            Post(p+V(0,0,.44f),.15f+.08f*Cos(j),.13f,.02f,rockwork);
        }
        for(int i=0;i<3;i++){
            var p=V(1.7f+i*.28f,7.11f,45.51f);
            b.Box(p,V(.51f,.04f,.87f),cap,Yaw(16*i));
            Post(p+V(0,.03f,0),.02f,.087f,.09f,imperial);
            b.Pole(p+V(0,.35f,.62f),p+V(.16f*i,.045f,.69f),.023f,.01f,brasswork);
        }
        // Shelved expedition ledgers ordered by their bindings.
        for(int j=0;j<6;j++)
        {
            var p=V(-7.5f+j*3,12,47.2f);
            Box(p+V(0,1.8f,0),2.92f,3.6f,.7f,oak,true);
            for(int k=0;k<6;k++)for(int m=0;m<16;m++){
                var spine=p+V(-1.29f+.172f*m,.34f+.56f*k,-.38f);
                Box(spine,.142f,.44f+.08f*Sin(m*k),.17f,(j+k+m)%4==0?imperial:jadeSilk);
                Box(spine+Vector3.up*.14f,.124f,.024f,.185f,brasswork);
            }
        }
        Detail("Field tent and ledgers",V(0,11,44),43);
        for(int i=0;i<3;i++)
        {
            Post(Vector3.zero,.25f,.098f,.065f,brasswork);
            Blob(V(0,.26f,0),.09f,.09f,.09f,fire);
            pins[i]=Finish("Map pin");
        }
    }
    internal readonly Transform[] pins=new Transform[3];
    Transform hourHand,minuteHand,escapeWheel,bob;
}
