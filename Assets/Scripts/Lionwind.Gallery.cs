using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

internal sealed partial class Lionwind
{
    internal static readonly Vector3 Lever=V(74,1,-52.5f), Recorder=V(0,-9,-2);
    Transform isolator,scribe,shaker;
    readonly Transform[] scores=new Transform[3];
    internal float phase;
    internal int song;
    void Foundations()
    {
        Flight(V(10.5f,-5,-1),V(10.5f,0,-11),5,rockwork);
        Slab(8,13,-1,1,-5,rockwork);
        Flight(V(10.5f,-10,11),V(10.5f,-5,1),5,rockwork);
        foreach(int s in Mirror)
        {
            float x=s*2.5f+10.5f;
            Guard(V(x,0,-11),V(x,0,3));Guard(V(x,-5,-1),V(x,0,-11));
            Guard(V(x,-10,11),V(x,-5,1));
            Box(V(x,-5,0),.42f,10,22,rockwork,true);
        }
        Guard(V(8,0,3),V(13,0,3));
        Box(V(10.5f,-5,-11.21f),5,10,.4f,rockwork,true);
        Box(V(10.5f,-5,16.2f),5,10,.42f,rockwork,true);
        Box(V(13,-5,13.5f),.42f,10,5,rockwork,true);
        Slab(4,13,11,16,-10,rockwork);
        Box(V(6,-5,11),4,10,.33f,rockwork,true);
        Box(V(8.5f,-5,16),9,10,.33f,rockwork,true);
        Slab(-4,4,8,24,-10,rockwork);
        Slab(-8,8,-6,8,-10,C(0x62584e));
        Box(V(-8,-5,-.2f),.45f,10,12.4f,rockwork,true);
        Box(V(0,-5,-6),16,10,.41f,rockwork,true);
        foreach(int s in Mirror)Box(V(6*s,-5,7),4,10,2,rockwork,true);
        Box(V(-4,-5,16),.46f,10,16,rockwork,true);
        Box(V(4,-5,9.5f),.46f,10,3,rockwork,true);
        Box(V(4,-5,20),.46f,10,8,rockwork,true);
        // The cut through the southern cellar wall opens onto an old cistern.
        Slab(-4,4,8,24,-5,rockwork);
        Slab(4,13,11,16,-5,rockwork);
        Box(V(-18,-7.5f,24),24,5,.61f,rockwork,true);Box(V(18,-7.5f,24),24,5,.61f,rockwork,true);
        foreach(int side in Mirror)
        {
            Box(V(5*side,-7.5f,24),2,5,.61f,rockwork,true);
            Portal(V(10*side,-10,30),12,5,1,rockwork,true);
            Portal(V(20*side,-10,36),20,5,0,rockwork,true);
        }
        Portal(V(0,-10,36),20,5,0,rockwork,true);
        Box(V(-18,-9.64f,30),9,.71f,6,dusk,true);
        Box(V(-18,-9.26f,30),8.7f,.02f,5.7f,C(0x3e8087));
        for(int i=0;i<32;i++)
        {
            float a=i*PI/16;
            Box(V(-18+4.54f*Cos(a),-9.46f,30+3*Sin(a)),.72f,.92f,.49f,sill);
        }
        Box(V(22,-8.17f,27.1f),8,3.6f,5,dusk,true);
        for(int j=0;j<25;j++)Post(V(18.12f+.32f*j,-10,29.76f),3.72f,.082f,.082f,brasswork);
        for(int j=0;j<9;j++)for(int k=0;k<7;k++)
            Box(V((k-3)*.51f+(j%2)*.2f,-9.78f+j*.43f,47.6f),.49f,.41f,.39f,j%3==0?clay:rockwork);
        // Vault ribs frame the exposed foundation without spanning the shaft.
        for(int i=-1;i<=1;i++)
        {
            float z=i*4;
            if(i!=0)for(int j=0;j<20;j++){
                Vector3 Rib(int k)=>V(7.57f*Cos(k*PI/20),-6.92f+6.12f*Sin(k*PI/20),z);
                b.Pole(Rib(j),Rib(j+1),.32f,.32f,j%2==0?cut:sill,8);
            }
            foreach(int s in Mirror){
                var p=V(s*7.53f,-10,z);
                Post(p,3.52f,.57f,.51f,sill);
                Box(p+V(0,3.12f,0),1.42f,.41f,1.33f,cut);
            }
        }
        // Hollow barrel under the court, split above the sword and light well.
        for(int i=0;i<32;i++)
        {
            Vector3 Arc(int a,float z)=>V(8*Cos(a*PI/32),-6.82f+6.32f*Sin(a*PI/32),z);
            bool hole=i>=13 && i<=21;
            void Vault(float a,float d)=>b.Face(Arc(i,a),Arc(i,d),Arc(i+1,d),Arc(i+1,a),i%2==0?rockwork:sill*.8f);
            Vault(-6,hole?-1.28f:7);
            if(hole)Vault(1.28f,7);
        }
        for(int i=0;i<10;i++)for(int j=0;j<7;j++)
        {
            float x=(j-3)*2.24f+.07f*Sin(53*i+j);
            Box(V(x,-9.62f+i*.7f,-5.74f),2.209f,.679f,.23f,Color.Lerp(rockwork,sill,.27f+.24f*Sin(i+27*j)));
        }
        // Repeating brass chevrons point to the transfer room even without sound.
        for(int i=0;i<10;i++)
        {
            float f=i*2;
            var p=V(12.55f,-.3f-f*.5f,-10.3f+f+(i>=5?2:0));
            Blob(p,.23f,.18f,.19f,fire,8);
            Post(p,.74f,.037f,.037f,brasswork);
        }
        for(int i=0;i<5;i++)foreach(int s in Mirror){
            Vector3 p=V(0,-9.955f,4+i*2.3f);
            b.Pole(p,p+V(.55f*s,0,.51f),.041f,.041f,brasswork);
        }
        Finish("Rock cut · cistern, barred treasury and postern");
    }

    void SwordCourt()
    {
        var glints=new BayMesh();
        for(int i=0;i<3;i++)
        {
            // Restrain light to the well. Let the moving camera read the
            // narrow bars even when the sun itself has moved past the aperture.
            float a=-3.6f+i*.56f;
            glints.Face(V(a,-.19f,-.94f),V(a+.085f,-.19f,.94f),
                V(a+.68f,-9.91f,1.43f),V(a+.53f,-9.91f,-1.32f),C(0x98bded));
        }
        for(int j=0;j<86;j++)
        {
            var q=V(-3+.84f*Cos(j*173),-.62f-j*.104f,.93f*Sin(j*127));
            glints.Oval(q,V(.012f,.013f,.012f),cap,4,3);
        }
        var glow=new Material(Resources.Load<Shader>("Lucent"));
        glow.SetFloat("_Strength",.11f);
        glints.Finish("Grazing light · west grille",root,glow,false,false);
        foreach(int s in Mirror)foreach(int e in Mirror)
        {
            var p=V(s*15.95f,0,-6+12*e);
            Post(p,.23f,.65f,.55f,sill,8);
            Post(p+Vector3.up*.23f,.49f,.44f,.23f,oak);
            Post(p+Vector3.up*.72f,.31f,.32f,.66f,brasswork,12);
            Solid(p+Vector3.up*.49f,V(1,1,1));
            Post(p+Vector3.up*1.03f,.14f,.67f,.62f,umber);
            for(int j=0;j<8;j++)
            {
                var basePt=p+Ring(j*PI/4)*.297f+Vector3.up*1.13f;
                b.Pole(basePt,basePt+V(.11f,.46f+.18f*Sin(j*9),0),.121f,.008f,j%2==0?fire:C(0xf88b39),6);
            }
            Post(p+Vector3.up*1.1f,.86f,.18f,.01f,fire);
        }
        for(int j=0;j<72;j++){
            var q=Yaw(5*j);
            b.Box(q*V(0,.025f,4.58f),V(.382f,.029f,.113f),brasswork,q);
            if(j%3==0){
                b.Box(q*V(0,.026f,4.3f),V(.061f,.029f,j%6==0?.47f:.26f),slate,q);
                if(j%6==0)b.Box(q*V(0,.026f,3.94f),V(.21f,.026f,.21f),brasswork,q*Yaw(45));
            }
        }
        // The cleft and its steel jaws continue vertically through the pavement.
        foreach(int s in Mirror)
        {
            var c=s==1?C(0x7f7669):C(0x968873);
            Blob(V(.89f*s,.75f,0),.904f,1.53f,1.52f,c,16,.19f);
            Solid(V(.88f*s,.9f,0),V(1.64f,1.84f,2.41f));
            b.Pole(V(.073f*s,.09f,0),V(.083f*s,2.16f,0),.094f,.061f,brasswork);
            for(int j=0;j<9;j++){
                var p=V(2.27f*s,0,0);
                var q=Yaw((j-4)*19);
                b.Box(q*p,V(.23f,.093f,.74f),sill,q);
            }
        }
        foreach(int s in Mirror)Box(V(-3+s,-.16f,0),.18f,.44f,2.1f,dusk);
        for(int i=-5;i<=5;i++)Box(V(-3+i*.19f,.01f,0),.039f,.086f,2.08f,brasswork);
        Solid(V(-3,-.046f,0),V(2,.09f,2));SetGround();
        Post(V(0,-9.92f,0),10,.16f,.19f,lead,14);
        for(int j=0;j<8;j++){
            var p=V(0,-9.47f+1.24f*j,0);
            Post(p,.25f,.37f,.37f,j%2==0?brasswork:slate,16);
            if(j%2==0)foreach(int s in Mirror)b.Pole(p,p+V(1.03f*s,1.17f,0),.057f,.057f,lead);
        }
        Post(V(0,-1.16f,0),1.25f,.52f,1.26f,rockwork);
        Solid(V(0,-5,0),V(.67f,10,.67f));
        for(int j=-8;j<=8;j++){
            float a=j*.21f;
            Post(V(1.21f*Sin(a),-10,-1.21f*Cos(a)),2.4f,.031f,.031f,brasswork);
        }
        // Brass cable chase and lion's paw buckles on the axis to the east mill.
        var line=new[]{V(1.9f,.053f,-1.6f),V(5,.053f,-4),V(5,.053f,-27),V(42,.053f,-27),V(47,.053f,-22),V(62,.053f,-22),V(66,.053f,-51),V(73.1f,.053f,-51),V(74,.053f,-52.2f)};
        for(int i=1;i<line.Length;i++){
            var p=line[i-1];var v=line[i]-p;
            b.Pole(p,p+v,.052f,.052f,brasswork,8);
            for(float f=.43f;f<v.magnitude;f+=3.26f){
                var q=p+f*v.normalized;
                Blob(q,.18f,.037f,.153f,clay,8);
                for(int k=-1;k<=1;k++)Blob(q+Yaw(k*33)*v.normalized*.219f,.061f,.029f,.063f,brasswork,8);
            }
        }
        var lever=V(1.92f,.86f,-1.67f);
        Post(lever-Vector3.up*.84f,.84f,.144f,.096f,oak);
        b.Pole(lever,lever+V(0,0,-.28f),.26f,.26f,brasswork);
        Finish("Relay L · brass chase and stone jaws");
        Post(Vector3.zero,.59f,.035f,.03f,brasswork);
        Blob(V(0,.59f,0),.099f,.099f,.099f,imperial);
        isolator=Finish("Sword brake");isolator.localPosition=lever+V(0,0,-.3f);
        for(int s=-1;s<=1;s+=2)
        {
            var side=V(.26f*s,0,0);
            Vector3 p=V(0,1.72f,-.105f);
            b.Face(p,side+V(0,1.72f,0),side+V(0,4.9f,0),p+Vector3.up*3.18f,s==1?cap:C(0xbad3de));
            b.Face(p+Vector3.forward*.21f,side+V(0,1.72f,0),side+V(0,4.9f,0),V(0,4.9f,.105f),lead);
            for(int i=0;i<7;i++)
            {
                Vector3 A(int k)=>V(s*(.18f+.17f*k),4.95f-.13f*Sin(k*.82f),0);
                b.Pole(A(i),A(i+1),.104f,.085f,brasswork);
            }
            Blob(V(s*1.34f,5.04f,0),.113f,.144f,.13f,fire);
        }
        Post(V(0,4.9f,0),1.21f,.141f,.1f,umber,11);
        for(int i=0;i<11;i++)Post(V(0,5+i*.097f,0),.033f,.136f,.136f,brasswork);
        Blob(V(0,6.21f,0),.226f,.255f,.23f,brasswork,12);
        Blob(V(0,4.91f,0),.27f,.23f,.18f,brasswork,12);
        Blob(V(0,4.91f,-.11f),.12f,.16f,.09f,imperial);
        shaker=Finish("Steel that remembers");
        var r=Recorder;
        Box(r+V(0,-.47f,0),3.2f,.99f,1.31f,oak,true);
        Box(r+V(0,.06f,0),3.43f,.17f,1.5f,brasswork);
        Box(r+V(0,.18f,0),2.15f,.073f,1.29f,dusk);
        for(int j=-7;j<=7;j++)Box(r+V(j*.135f,.22f,0),.009f,.01f,1.2f,lead);
        Box(r+V(1.32f,.18f,0),.47f,.08f,.92f,cap);
        Post(r+V(1.32f,.22f,-.26f),.039f,.113f,.113f,imperial,12);
        b.Pole(r+V(-1.44f,0,0),r+V(-1.44f,.47f,0),.09f,.09f,lead);
        Box(r+V(0,.49f,.33f),3.1f,.044f,.048f,brasswork);
        for(int j=0;j<7;j++)
        {
            Box(r+V(1.32f,.224f,.27f-.054f*j),.32f-.05f*(j%3),.009f,.017f,oak);
            Box(r+V(-1.31f,.167f,-.41f+j*.041f),.33f,.007f,.019f,umber);
        }
        foreach(int end in Mirror)
        {
            b.Pole(r+V(end*1.46f,-.89f,-.69f),r+V(end*1.46f,.1f,-.69f),.09f,.09f,brasswork);
            for(int j=0;j<2;j++)
            {
                Box(r+V(end*.69f,-.26f-j*.42f,-.68f),1.25f,.35f,.08f,clay);
                Blob(r+V(end*.69f,-.26f-j*.42f,-.76f),.09f,.09f,.06f,brasswork);
            }
        }
        Finish("Smoked glass and April dispatch");
        b.Pole(V(0,0,0),V(0,.285f,.33f),.029f,.062f,brasswork);
        scribe=Finish("Travelling stylus");
        for(int i=0;i<3;i++){
            foreach(int s in Mirror)b.Pole(V(.13f*s,0,-.27f),V(0,0,.31f),.021f,.021f,fire);
            scores[i]=Finish("Knock "+(i+1));scores[i].localPosition=r+V((i-1)*.51f,.244f,0);
        }
    }

    internal float Knock=>Speed>.01f?0:Max(0,1-Abs(phase-Round(phase/.72f)*.72f)*6)*(phase<1.8f?1:0);
    internal void Replay(){phase=0;song++;}
    void Mechanism(float t,bool brake,float day)
    {
        var beat=t*1.2f;
        bob.localRotation=Quaternion.Euler(0,0,12*Cos(beat*PI));
        escapeWheel.localRotation=Quaternion.Euler(0,0,-11.25f*(Floor(beat)+SmoothStep(0,1,InverseLerp(.43f,.57f,Repeat(beat,1)))));
        minuteHand.localRotation=Quaternion.Euler(0,0,-day*360);
        hourHand.localRotation=Quaternion.Euler(0,0,-day*30);
        isolator.localRotation=Quaternion.Euler(0,0,Lerp(-48,38,Speed));
        shaker.localRotation=Quaternion.Euler(0,0,.32f*Speed*Sin(t*34)+Knock*.68f);
        if(Speed>.01f)phase=0;
        else {
            phase+=Min(.067f,Time.deltaTime);
            if(phase>=5.25f)Replay();
        }
        for(int i=0;i<3;i++)scores[i].gameObject.SetActive(brake && Speed<.01f && phase>=i*.72f);
        scribe.localPosition=Recorder+V(-.51f+.51f*Clamp(phase/.72f,0,2),.22f+Knock*.04f,0);
    }
}
