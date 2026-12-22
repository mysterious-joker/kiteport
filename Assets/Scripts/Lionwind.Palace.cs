using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

internal sealed partial class Lionwind
{
    // A single reveal module in local coordinates. Omit the threshold for doors.
    void Portal(Vector3 p,float span,float height,int axis,Color wall,bool door,bool window=false,float thick=.36f,bool leaf=false)
    {
        Quaternion rot=Yaw(axis*90);
        float half=window?1.05f:1.25f,foot=window?.8f:0,head=window?4.2f:Min(3.95f,height-.32f);
        void Piece(float x,float y,float z,float w,float h,float d,Color c,bool collision=false)
        {
            Vector3 at=p+rot*V(x,y,z);var size=V(w,h,d);
            b.Box(at,size,c,rot);
            if(collision)Solid(at,size,rot);
        }
        if(!door && !window){Piece(0,height*.5f,0,span,height,thick,wall,true);return;}
        float wing=span*.5f-half;
        foreach(int s in Mirror)
        {
            Piece(s*(half+wing*.5f),height*.5f,0,wing,height,thick,wall,true);
            Piece(s*(half+.08f),(head+foot)*.5f,0,.16f,head-foot,thick+.16f,window?cap:sill);
            Piece(s*(half+.17f),foot+.19f,0,.35f,.38f,thick+.19f,window?sill:cut);
            if(leaf && door)
            {
                var masonry=b;b=new BayMesh();
                var hinge=p+V(half*s,0,0);
                Box(V(-s*.615f,1.92f,0),1.23f,3.84f,.11f,oak);
                for(int j=0;j<3;j++)
                {
                    var q=V(-s*.61f,.68f+1.22f*j,0);
                    Box(q,.96f,1.05f,.15f,brasswork);
                    Box(q,.89f,.98f,.17f,umber);Box(q,.75f,.83f,.193f,clay);
                    Post(V(0,.43f+j*1.33f,0),.28f,.09f,.09f,brasswork);
                }
                Box(V(-s*1.1f,1.18f,0),.17f,.33f,.18f,brasswork);
                Blob(V(-s*1.1f,1.21f,-.13f),.07f,.07f,.08f,fire);
                var t=Finish("Bréval · oak door");t.localPosition=hinge;doors.Add((t,hinge,s));b=masonry;
            }
        }
        Piece(0,head+(height-head)*.5f,0,half*2,height-head,thick,wall,true);
        Piece(0,head+.085f,0,half*2+.62f,.17f,thick+.29f,cap);
        Piece(0,head+.209f,0,half*2+.73f,.09f,thick+.37f,sill);
        if(window)
        {
            Piece(0,.4f,0,half*2,.8f,thick,wall,true);
            Piece(0,.78f,0,2.68f,.14f,thick+.45f,sill);
            if(p.x!=0 || p.y!=12)Piece(0,2.5f,0,.069f,3.4f,.104f,dusk);
            for(int i=1;i<4;i++)Piece(0,foot+i*.85f,0,2.12f,.05f,.087f,slate);
            Solid(p+V(0,2.5f,0),V(2.1f,3.4f,.074f),rot);
        }
    }
    void Cornice(float y,float width,float depth,Vector3 at)
    {
        for(int j=0;j<3;j++)
        {
            float w=width+.24f*j,d=depth+.24f*j;
            var c=j==1?sill:cap;
            foreach(int s in Mirror)
            {
                Box(at+V(0,y+j*.129f,d*.5f*s),w+.34f,.14f,.36f,c);
                Box(at+V(w*.5f*s,y+j*.129f,0),.36f,.14f,d,c);
            }
        }
    }
    void Palace()
    {
        for(int i=0;i<5;i++)
        {
            float y=levels[i],h=levels[i+1]-y;
            var inside=i<2?rockwork:i==2?cut:i==3?C(0xedd2a1):C(0xb8b193);
            for(int j=-2;j<=2;j++)
            {
                float x=12*j;
                if(i==0)continue;
                if(i==1)Box(V(x,y+h*.5f,24),12,h,.6f,rockwork,true);
                else for(int f=-1;f<=1;f++)
                {
                    bool door=f==0&&(i==2 || i==3&&j==0 || i==4&&Abs(j)==1);
                    Portal(V(x+4*f,y,24),4,h,0,cut,door,!door,.6f,door&&i==2);
                }
                if(i>0)
                {
                    Portal(V(x,y,36),12,h,0,inside,true);
                    if(j<2)Portal(V(x+6,y,30),12,h,1,inside,true);
                    foreach(int s in Mirror)
                    {
                        Box(V(x+3.62f*s,y+.14f,35.77f),4.55f,.28f,.11f,oak);
                        Box(V(x+3.62f*s,y+.31f,35.77f),4.55f,.055f,.1f,brasswork);
                        if(j<2)Box(V(x+6,y+.12f,30+3.63f*s),.5f,.24f,4.55f,oak);
                    }
                }
                if(i>=3)
                {
                    // Short alternating courses, bordered by a double ebony fillet.
                    for(int u=-9;u<=9;u++)for(int v=-9;v<=9;v++)
                    {
                        var p=V(x+u*.6f,y+.008f,30+v*.6f);
                        var q=Yaw((u+v)%2==0?0:90);
                        for(int k=-1;k<=1;k++)b.Box(p+q*V(k*.2f,0,0),V(.194f,.016f,.593f),Color.Lerp(oak,clay,.5f+.27f*Sin(u*47+v*11+k*83)),q);
                    }
                    foreach(int s in Mirror){
                        Box(V(x+5.25f*s,y+.022f,30),.066f,.018f,10.5f,brasswork);
                        Box(V(x,y+.022f,30+5.25f*s),10.5f,.018f,.066f,brasswork);
                    }
                }
            }
            foreach(int s in Mirror)
            {
                for(int k=0;k<6;k++)
                {
                    bool door=i==1 && k==3 && s<0;
                    Portal(V(30*s,y,26+k*4),4,h,1,i<2?rockwork:cut,door,i>=2 && k<4,.51f);
                }
                Box(V(20*s,y+h*.5f,48),20,h,.5f,i>=2?cut:rockwork,true);
            }
            // Rooms behind the gallery. Keep a straight axis through to the old tower.
            Portal(V(0,y,40),18,h,0,inside,true,false,.38f,i>=2);
            foreach(int s in Mirror)
            {
                Portal(V(15.5f*s,y,40),13,h,0,inside,true);
                Portal(V(9*s,y,44),8,h,1,inside,true);
            }
            Portal(V(0,y,48),20,h,0,rockwork,false);
            if(i>=2)Cornice(y-.12f,60.42f,24.45f,V(0,0,36));
            Finish("Governor's residence · level "+i);
        }
        Cornice(17.19f,60.52f,24.54f,V(0,0,36));
        for(int j=-8;j<=7;j++)
        {
            var foot=V(j*4+2,0,23.58f);
            for(int k=0;k<11;k++) Box(foot+V(0,.267f+.53f*k,0),.68f,.516f,.27f,k%2==0?sill:cut);
            Box(foot+V(0,6.36f,0),.85f,.69f,.46f,cap);
            Post(foot+V(0,6.69f,0),4.52f,.33f,.265f,cut,14);
            for(int k=0;k<3;k++)Box(foot+V(0,11.27f+.16f*k,0),.67f+.12f*k,.145f,.64f+.12f*k,k==1?brasswork:cap);
            Box(foot+V(0,14.77f,0),.45f,5.1f,.27f,cut);
            Box(foot+V(0,16.99f,0),.64f,.35f,.65f,sill);
        }
        // Gilded rising sun between two laurel fans.
        var crest=V(0,17.57f,23);
        b.Face(crest+V(-11,0,0),crest+V(0,4,0),crest+V(11,0,0),crest+V(0,-.08f,0),cut);
        foreach(int s in Mirror)
        {
            var v=V(11*s,-4,0);
            b.Box(crest+V(5.5f*s,2,0),V(v.magnitude+.5f,.34f,1.2f),slate,Quaternion.FromToRotation(Vector3.right,v));
            b.Pole(crest+V(0,3.65f,-.24f),crest+V(10*s,.04f,-.24f),.095f,.095f,cap);
            for(int j=0;j<12;j++){
                var p=crest+V((1.1f+.33f*j)*s,.52f+.008f*j*j,-.16f);
                b.Pole(p,p+V(.5f*s,.27f,0),.143f,.022f,brasswork);
            }
            var balcony=V(s*12,12,21.8f);
            Slab(s*12-4,s*12+4,20.8f,24,12,cap);
            Guard(balcony+V(-4,0,-1),balcony+V(4,0,-1));
            foreach(int e in Mirror){
                Guard(balcony+V(e*4,0,-1),balcony+V(e*4,0,2.1f));
                b.Pole(balcony+V(e*3,-2.3f,1.9f),balcony+V(e*3,-.2f,-.53f),.37f,.29f,cut);
            }
        }
        Blob(crest+V(0,1.52f,-.13f),1.02f,1.02f,.19f,brasswork,18);
        Blob(crest+V(0,1.52f,-.24f),.76f,.76f,.16f,imperial,18);
        for(int i=-1;i<=1;i++)Post(crest+V(.34f*i,1.17f,-.4f),.74f,.066f,.066f,fire);
        Finish("Maison de Bréval · order, frieze and paired balconies");
        Horseshoe();
        Roof();
        Headquarters();
    }

    // Wedge-shaped treads between concentric ellipses, with a smooth
    // triangulated walking surface sharing both ends of every nosing.
    internal static Vector3 Curve(int side,float t,float edge=0)
    {
        float a=t*PI/2;
        return V(side*(3+(11+edge)*Cos(a)),6*t,10+(10.4f+edge)*Sin(a));
    }
    void Horseshoe()
    {
        Slab(-3.08f,3.08f,18.37f,24,6,cap,.52f);
        Guard(V(-3,6,18.37f),V(3,6,18.37f));
        foreach(int s in Mirror)
        {
            var ramp=new BayMesh();
            for(int j=0;j<36;j++)
            {
                float t=j/36f,u=(j+1)/36f;
                var a=Curve(s,t,-2);var d=Curve(s,t,2);var c=Curve(s,u,2);var e=Curve(s,u,-2);
                if(s==1)ramp.Face(a,e,c,d,cut);else ramp.Face(d,c,e,a,cut);
                var drop=Vector3.down*.62f;
                b.Face(a+drop,d+drop,c+drop,e+drop,sill);
                var rise=Vector3.up/6;
                b.Face(a,d,d+rise,a+rise,cut);b.Face(a+rise,d+rise,c,e,j%2==0?cap:cut);
                b.Face(a+drop,a+rise,e,e+drop,sill);b.Face(d+drop,d+rise,c,c+drop,sill);
                if(j%6==3){
                    var p=Curve(s,t);
                    Post(V(p.x,-.09f,p.z),Max(.3f,p.y-.23f),.62f,.77f,sill,12);
                }
                foreach(int side in Mirror)
                {
                    var start=Curve(s,t,side*1.94f);var end=Curve(s,u,side*1.94f);
                    b.Pole(start+Vector3.up*1.08f,end+Vector3.up*1.08f,.109f,.109f,cap);
                    Post(start,.36f,.104f,.133f,cut);Post(start+Vector3.up*.36f,.73f,.12f,.055f,cap);
                    if(j%4==0){Box(start+Vector3.up*.57f,.33f,1.14f,.33f,sill);Blob(start+Vector3.up*1.23f,.165f,.165f,.165f,brasswork);}
                    Solid((start+end)*.5f+Vector3.up*.51f,V(.16f,1.21f,.57f),Quaternion.LookRotation(end-start));
                }
            }
            var walk=ramp.Finish("Horseshoe · continuous walking surface",root,paint,true,false);
            walk.GetComponent<Renderer>().enabled=false;
            Post(V(2.54f*s,0,19),5.96f,.57f,.41f,sill,12);
            Guard(V(3*s,6,22.39f),V(3*s,6,24));
        }
        Finish("Two curving limestone flights");
    }
}
