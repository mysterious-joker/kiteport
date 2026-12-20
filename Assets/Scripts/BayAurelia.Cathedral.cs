using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public void FirstLightSong(float pulse)=>aurelia.OrganNote(Clamp01(pulse));

    public void ChoirDrawer(float amount)=>aurelia.DrawerPose(amount);

    sealed partial class BellTown
    {
        Transform manual,letter;
        public void DrawerPose(float amount)
        {
            letter.localPosition=V(0,.762f,10.22f-.426f*amount);
        }
        Material jewels, naveStone;
        public void OrganNote(float pulse)
        {
            jewels.SetFloat("_Song",pulse);
            naveStone.SetFloat("_Song",pulse);
            manual.localPosition=Up(-.025f*pulse);
        }

        void FirstLight(Transform frame,string en,string zh)
        {
            // Retain the old chapel's position in the seed stream for all other streets.
            for(int i=0;i<32+16*3+19*3;i++)J();
            var shader=Resources.Load<Shader>("FirstLight");
            naveStone=new Material(shader);
            jewels=new Material(shader);
            jewels.SetFloat("_Glass",1);
            var works=new Sanctuary(frame);
            var floor=new BayMesh();
            floor.Box(V(0,-.21f,8),V(12.25f,.42f,16.5f),ink);
            floor.Finish("Marble threshold",frame,paint,true).gameObject.layer=TerrainLayer;
            Doorway(frame,0,false);
            works.Street(en,zh);
            works.Vaults();
            works.Chancel();
            works.shell.Finish("First Light • westwork, vaults and buttresses",frame,paint,true);
            works.relief.Finish("Ribbed spires, archivolts and stone tracery",frame,paint,false,false);
            works.fired.Finish("Dawn glass",frame,jewels,false,false);
            var fittings=works.nave.Finish("Choir stalls, groin vault and organ",frame,naveStone,false,false);
            works.candles.Finish("Lights of the watch",fittings,jewels,false,false);
            manual=works.notes.Finish("Organ stops",fittings,naveStone,false,false);
            var tray=new BayMesh();
            tray.Box(Vector3.zero,V(.981f,.061f,.521f),oak);
            tray.Box(V(0,.034f,-.255f),V(1.037f,.152f,.054f),cider);
            tray.Box(V(0,.034f,-.287f),V(.99f,.112f,.018f),brass);
            tray.Box(V(0,.034f,-.299f),V(.94f,.09f,.014f),ink);
            foreach(int s in signs)
            {
                tray.Box(V(s*.47f,.064f,0),V(.038f,.095f,.48f),brass);
                tray.Oval(V(.368f*s,.04f,-.339f),V(.056f,.055f,.06f),glow,10,6);
            }
            tray.Box(V(0,.053f,0),V(.506f,.032f,.276f),C(0xffe5aa),Yaw(8));
            tray.Box(V(.016f,.081f,0),V(.096f,.021f,.311f),C(0x9d2f40),Yaw(8));
            tray.Oval(V(.014f,.097f,-.031f),V(.066f,.021f,.065f),brass,12,7);
            letter=tray.Finish("Asha’s folded programme",fittings,paint);
            DrawerPose(0);
            rooms.Add(new Room{frame=frame,detail=fittings.gameObject,size=new Vector2(6,16),clearance=12.5f});
        }

        // The west doors face the square. Four 4 m bays lead to an instrument
        // in the apse. Make large forms solid, and keep relief off the player capsule.
        sealed class Sanctuary
        {
            readonly Transform frame;
            public readonly BayMesh shell=new(),relief=new(),fired=new(),nave=new(),candles=new(),notes=new();
            static readonly Color alabaster=C(0xffecd2), ash=C(0xc2a88f), shade=C(0x8d736c), slate=C(0x293e60),
                patina=C(0x22645f),walnut=C(0x4d2d29),honey=C(0xc68846), rose=C(0xc03757), cerulean=C(0x228ed0),
                blue=C(0x1c3c9e),mint=C(0x3cdbca),sun=C(0xffb832),leaded=C(0x192331);
            public Sanctuary(Transform parent){frame=parent;}

            static void Strut(BayMesh mesh,Vector3 a,Vector3 b,float width,Color color)
            {
                mesh.Box((a+b)*.5f,V(width,width,(b-a).magnitude+.025f),color,Quaternion.LookRotation(b-a));
            }
            static void Stroke(BayMesh mesh,Vector3 a,Vector3 b,float width,Color color)
                =>mesh.Pole(a,b,width,width,color,6);
            static Vector3 FaceRay(float a)=>V(Sin(a),Cos(a),0);
            static void Band(BayMesh mesh,Vector3 c,float r,float width,Color color,int n=48)
            {
                for(int i=0;i<n;i++)
                {
                    var a=FaceRay(i*2*PI/n);var b=FaceRay((i+1)*2*PI/n);
                    mesh.Face(c+a*r,c+b*r,c+b*(r+width),c+a*(r+width),color);
                }
            }

            // Twelve paired petals, then the gilt compass. The empty notch
            // at the top echoes the clock without ever lighting a thirteenth ray.
            void RoseWindow(Vector3 center,float radius,int outward)
            {
                Vector3 Out(float z)=>center+Vector3.forward*(outward*z);
                relief.Pole(center,Out(.075f),radius*1.12f,radius*1.13f,shade,48);
                relief.Pole(Out(.075f),Out(.15f),radius*1.09f,radius*1.045f,alabaster,48);
                relief.Pole(Out(.15f),Out(.17f),radius,radius,leaded,48);
                for(int j=0;j<12;j++)
                {
                    float a=j*PI/6;
                    Vector3 P(float r,float angle=0)=>Out(.187f)+FaceRay(a+angle*PI/6)*radius*r;
                    var cyan=j%2==0?mint:cerulean;
                    fired.Face(P(.19f),P(.48f,-.31f),P(.80f),P(.48f,.31f),j%3==0?rose:cyan);
                    foreach(int s in signs)
                    {
                        fired.Face(P(.53f,s*.34f),P(.78f,s*.04f),P(.914f,s*.24f),P(.744f,s*.426f),blue);
                        RoofTriangle(fired,P(.20f,s*.43f),P(.445f,s*.4f),P(.48f,s*.493f),sun);
                        fired.Face(P(.23f,s*.22f),P(.46f,s*.364f),P(.56f,s*.438f),P(.385f,s*.285f),blue);
                    }
                    fired.Face(P(.68f,.50f),P(.895f,.31f),P(.965f,.5f),P(.895f,.69f),j%2==0?sun:rose);
                    Stroke(relief,Out(.245f)+FaceRay(a+PI/12)*radius*.17f,
                        Out(.24f)+FaceRay(a+PI/12)*radius*.69f,.018f*radius,ash);
                    relief.Pole(P(.84f),P(.84f)+V(0,0,.038f*outward),.056f*radius,.056f*radius,brass,8);
                }
                Band(relief,Out(.195f),radius*.966f,.027f*radius,brass);
                Band(fired,Out(.21f),radius*.19f,.017f*radius,sun);
                fired.Pole(Out(.18f),Out(.24f),radius*.164f,radius*.164f,sun,20);
                for(int i=0;i<8;i++)
                    RoofTriangle(relief,Out(.255f)+FaceRay((i-.52f)*PI/4)*radius*.052f,
                        Out(.255f)+FaceRay(i*PI/4)*radius*(i%2==0?.161f:.1f),
                        Out(.255f)+FaceRay((i+.52f)*PI/4)*radius*.052f,patina);
            }

            // Two arcs meeting at a pointed apex, tangent to their jambs.
            static Vector2 Ogive(int side,float t,float halfWidth,float rise)
            {
                float theta=t*PI/3;
                return new Vector2(side*halfWidth*(2*Cos(theta)-1),rise*Sin(theta)*1.15470054f);
            }
            static void Arch(BayMesh m,Vector3 spring,Vector3 axis,float width,float rise,float section,Color color)
            {
                foreach(int s in signs)
                {
                    var last=spring+axis*(s*width);
                    for(int i=1;i<=10;i++)
                    {
                        var at=Ogive(s,i*.1f,width,rise);
                        var pt=spring+axis*at.x+Up(at.y);
                        Stroke(m,last,pt,section,color);
                        last=pt;
                    }
                }
            }

            // Narrow glazing lights with a dark lead margin between each pane.
            void Lancet(Vector3 sill,Vector3 tangent,Vector3 outward,float width,float h,float rise,int variant)
            {
                var c=sill+Up(h);
                foreach(int s in signs)
                {
                    var next=c+tangent*width*s;
                    Stroke(relief,next,next-Up(h),width*.091f,ash);
                    for(int i=0;i<8;i++)
                    {
                        var a=Ogive(s,i/8f,width,rise);
                        var b=Ogive(s,(i+1)/8f,width,rise);
                        var u=c+Up(a.y);var v=c+Up(b.y);
                        fired.Face(u,u+tangent*a.x,v+tangent*b.x,v,i%3==2?cerulean:blue);
                    }
                }
                Arch(relief,c,tangent,width,rise,width*.097f,alabaster);
                Stroke(relief,sill-tangent*width,sill+tangent*width,.093f*width,sand);
                int n=variant<0?2:4;
                for(int row=0;row<n;row++)
                {
                    Vector3 P(float x,float y)=>sill+Up(h*(row+y)/n)+tangent*(width*x);
                    var l=P(-.93f,.5f);var r=P(.93f,.5f);
                    var t=P(0,.958f);var b=P(0,.042f);
                    fired.Face(l,t,r,b,(row+variant)%2==0?cerulean:patina);
                    foreach(int s in signs)
                    {
                        RoofTriangle(fired,P(.92f*s,.42f),P(.92f*s,.018f),P(.06f*s,.018f),blue);
                        RoofTriangle(fired,P(.92f*s,.57f),P(.92f*s,.98f),P(.06f*s,.98f),blue);
                    }
                    fired.Face(P(.46f,.5f)+outward*.014f,P(0,.78f)+outward*.014f,
                        P(-.46f,.5f)+outward*.014f,P(0,.22f)+outward*.014f,
                        (row+variant)%2==0?sun:rose);
                }
                var eye=c+Up(rise*.34f);
                relief.Pole(eye,eye+outward*.045f,width*.51f,width*.51f,leaded,12);
                fired.Pole(eye+outward*.046f,eye+outward*.072f,width*.36f,width*.36f,sun,12);
            }

            void Spire(int s)
            {
                var c=V(4.79f*s,0,-.15f);
                shell.Box(c+Up(6.13f),V(2.59f,12.49f,2.18f),bone);
                foreach(float y in new[]{.26f,3.21f,8.7f,12.34f})
                {
                    relief.Box(c+Up(y),V(2.84f,.25f,2.37f),ash);
                    relief.Box(c+Up(y+.16f),V(2.92f,.072f,2.44f),alabaster);
                }
                foreach(int i in signs)
                {
                    relief.Box(c+V(1.08f*i,6.12f,-1.12f),V(.24f,12.32f,.18f),alabaster);
                    var foot=c+V(i*1.1f,12.41f,-.94f);
                    relief.Pole(foot,foot+Up(2.3f),.28f,.026f,slate,6);
                    Lancet(c+V(i*.434f,4.12f,-1.134f),Vector3.right,Vector3.back,.384f,2.73f,1.29f,i+2);
                    Lancet(c+V(i*.434f,9.14f,-1.134f),Vector3.right,Vector3.back,.38f,1.62f,1,-1);
                }
                // Open upper lantern below a blue-black copper spire.
                for(int i=0;i<8;i++)
                {
                    var p=c+Ring(i*PI/4)*.938f+Up(12.47f);
                    shell.Pole(p,p+Up(2.88f),.136f,.09f,alabaster,7);
                    relief.Pole(p+Up(2.36f),p+Up(2.9f),.11f,.31f,ash,7);
                    var tip=c+Up(21.45f);
                    Stroke(relief,c+Ring(i*PI/4)*1.18f+Up(15.57f),tip,.036f,brass);
                }
                fired.Pole(c+Up(12.5f),c+Up(15.31f),.23f,.35f,sun,8);
                shell.Pole(c+Up(15.27f),c+Up(15.6f),1.53f,1.18f,ink,8);
                shell.Pole(c+Up(15.58f),c+Up(21.46f),1.17f,.02f,slate,8);
                relief.Pole(c+Up(20.83f),c+Up(22.69f),.111f,.02f,brass);
                fired.Oval(c+Up(21.54f),Vector3.one*.165f,sun,8,5);
            }
            public void Street(string en,string zh)
            {
                const float eaves=9.65f,rise=5.69f;
                shell.Box(V(0,6.39f,0),V(12,6.52f,.38f),bone);
                shell.Box(V(0,eaves*.5f,16),V(12,eaves,.38f),bone);
                foreach(int s in signs)
                {
                    shell.Box(V(3.76f*s,1.54f,0),V(4.5f,3.19f,.38f),bone);
                    shell.Box(V(6*s,eaves*.5f,8),V(.47f,eaves,16.3f),bone);
                    relief.Box(V(6.03f*s,.34f,8),V(.61f,.69f,16.4f),ash);
                    Spire(s);
                    // Set the portico forward of the sliding doors and their pockets.
                    var pilaster=V(s*3.26f,0,-.47f);
                    shell.Box(pilaster+Up(1.64f),V(.46f,3.56f,.64f),ash);
                    Lantern(fired,pilaster+V(0,2.71f,-.55f));
                    Stroke(relief,pilaster+V(0,3.25f,-.02f),pilaster+V(0,3.25f,-.56f),.044f,ink);
                    for(int i=0;i<4;i++)
                    {
                        var foot=V(s*(1.70f+.263f*i),0,-.589f-i*.189f);
                        relief.Pole(foot,foot+Up(3.05f),.148f,.136f,i%2==0?ash:alabaster,9);
                        relief.Pole(foot+Up(2.81f),foot+Up(3.05f),.147f,.227f,brass,8);
                        relief.Pole(foot,foot+Up(.39f),.213f,.167f,shade,8);
                        if(s==1)Arch(relief,V(0,3.05f,foot.z),Vector3.right,foot.x,2.41f+i*.23f,.155f,i%2==0?ash:alabaster);
                    }
                    Block(frame,V(2.068f*s,1.5f,-.844f),V(1.082f,3,.71f));
                    // Each stone pier rises through the cornice and carries its own pinnacle.
                    for(int k=1;k<=4;k++)
                    {
                        var wall=V(s*6.31f,0,3.94f*k);
                        shell.Box(wall+Up(4.63f),V(.81f,9.48f,.68f),ash);
                        shell.Box(wall+V(s*.52f,1.86f,0),V(.59f,3.88f,.74f),shade);
                        relief.Box(wall+V(s*.42f,3.93f,0),V(.92f,.27f,.84f),alabaster,Quaternion.Euler(0,0,-26*s));
                        foreach(float h in new[]{4.4f,8.63f,9.35f})
                            relief.Box(wall+Up(h),V(1.013f,.19f,.86f),alabaster);
                        relief.Pole(wall+Up(9.42f),wall+Up(11.69f),.56f,.034f,slate,6);
                        fired.Oval(wall+Up(11.71f),Vector3.one*.093f,sun,6,4);
                    }
                    var eave=V(s*6.44f,eaves-.417f,8);
                    float angle=Atan2(rise,6);
                    var q=Quaternion.Euler(0,0,-s*angle*Rad2Deg);
                    var roof=eave+V(-s*3.22f,(rise+.417f)*.5f,0);
                    shell.Box(roof,V(6.44f/Cos(angle)+.21f,.39f,17.45f),slate,q);
                    relief.Box(eave,V(.34f,.54f,17.64f),patina);
                    for(int k=0;k<=15;k++)
                    {
                        var rib=roof+V(0,.29f,k*1.083f-8.11f);
                        relief.Box(rib,V(6.44f/Cos(angle),.11f,.082f),patina,q);
                    }
                    float z=8+8*s;
                    var apex=V(0,eaves+rise,z);
                    RoofTriangle(shell,V(-6*s,eaves-.04f,z),V(6*s,eaves-.04f,z),apex,bone);
                    foreach(int wing in signs)
                    {
                        var lip=V(0,0,s*.81f);
                        Strut(relief,apex+lip,V(6.51f*wing,eaves-.48f,z)+lip,.42f,alabaster);
                        Strut(relief,apex+lip+Up(.23f),V(6.51f*wing,eaves-.25f,z)+lip,.119f,brass);
                    }
                    RoseWindow(V(0,s<0?8.75f:8.27f,z+.211f*s),s<0?2.22f:2.56f,s);
                    RoseWindow(V(0,s<0?8.75f:8.27f,z-.211f*s),s<0?2.22f:2.56f,-s);
                }
                // Radial fanlight and enamel plaque over the front doors.
                for(int s=-1;s<=1;s+=2)
                for(int k=0;k<9;k++)
                {
                    var a=Ogive(s,k/9f,1.574f,2.22f);
                    var b=Ogive(s,(k+1)/9f,1.574f,2.22f);
                    var p=V(0,3.12f,-.232f);
                    RoofTriangle(fired,p,p+V(a.x,a.y,0),p+V(b.x,b.y,0),k%2==0?blue:cerulean);
                    Stroke(relief,p-Vector3.forward*.026f,p+V(a.x,a.y,-.03f),.022f,brass);
                }
                var plaque=V(0,3.599f,-.686f);
                relief.Box(plaque,V(2.97f,.79f,.145f),brass);
                relief.Box(plaque-V(0,0,.086f),V(2.87f,.72f,.056f),ink);
                Words.Sign(frame,plaque-V(0,0,.122f),0,.34f,en,zh);
                relief.Box(V(0,15.4f,8),V(.43f,.49f,17.84f),patina);
                // A sunburst crown at the ridge, visible from the bridge.
                var axis=V(0,15.53f,-.52f);
                Stroke(relief,axis,axis+Up(2.6f),.094f,brass);
                var sunburst=axis+Up(1.58f);
                Band(relief,sunburst,.529f,.106f,brass,32);
                for(int i=0;i<12;i++)
                {
                    var r=FaceRay(PI*i/6);
                    relief.Pole(sunburst+r*.23f,sunburst+r*(i%3==0?1.07f:.74f),.085f,.017f,brass,6);
                }
                fired.Oval(sunburst,Vector3.one*.249f,sun,10,6);
            }

            public void Vaults()
            {
                // Vault piers stand clear of the side aisles. Matching interior and
                // exterior leadlights are set on opposite faces of the thick walls.
                foreach(int side in signs)
                {
                    var x=Vector3.right*side;
                    // Keep the footing and outer stonework continuous below each window.
                    nave.Box(V(side*5.707f,.75f,8),V(.117f,1.5f,15.59f),walnut);
                    nave.Box(V(side*5.657f,1.48f,8),V(.184f,.091f,15.63f),honey);
                    for(int k=0;k<4;k++)
                    {
                        float z=k*3.86f+2.24f;
                        for(int j=-1;j<=1;j++)
                        {
                            var trim=V(side*5.624f,.82f,z+j*.788f);
                            nave.Box(trim,V(.084f,1.023f,.741f),honey);
                            nave.Box(trim-x*.025f,V(.075f,.952f,.669f),oak);
                            nave.Box(trim-x*.061f,V(.063f,.261f,.261f),brass,Quaternion.Euler(45,0,0));
                            nave.Box(trim-x*.082f,V(.054f,.174f,.174f),patina,Quaternion.Euler(45,0,0));
                        }
                        foreach(int face in signs)
                        {
                            var p=V(side*(6+.251f*face),1.72f,z);
                            var n=x*face;
                            for(int i=-1;i<=1;i++)
                                Lancet(p+V(0,0,i*.691f),Vector3.forward,n,.322f,3.73f-(i!=0?.57f:0),1.05f,2+k+i);
                            Arch(relief,p+n*.09f+Up(3.26f),Vector3.forward,1.173f,2.28f,.125f,ash);
                            Arch(relief,p+n*.127f+Up(3.26f),Vector3.forward,1.306f,2.48f,.065f,alabaster);
                            foreach(int e in signs)
                            {
                                var j=p+n*.084f+V(0,0,1.203f*e);
                                Stroke(relief,j,j+Up(3.3f),.126f,ash);
                            }
                        }
                        var pier=V(side*5.387f,0,(k+1)*3.86f);
                        shell.Pole(pier,pier+Up(6.2f),.38f,.335f,ash,8);
                        for(int i=0;i<6;i++)
                        {
                            var post=pier+Ring(PI*i/3)*.322f;
                            nave.Pole(post+Up(.64f),post+Up(5.84f),.096f,.086f,alabaster,6);
                        }
                        nave.Pole(pier,pier+Up(.59f),.552f,.467f,shade,10);
                        nave.Pole(pier+Up(.58f),pier+Up(.69f),.506f,.493f,brass,10);
                        nave.Pole(pier+Up(5.73f),pier+Up(6.232f),.435f,.735f,alabaster,10);
                        nave.Pole(pier+Up(5.85f),pier+Up(5.96f),.61f,.638f,brass,10);
                        var hook=pier-x*.88f+Up(3.18f);
                        Stroke(nave,pier+Up(3.69f),hook+Up(.51f),.038f,brass);
                        Lantern(candles,hook);
                    }
                }
                const float spring=6.16f, rise=6.64f, span=5.37f;
                // Close the soffit to flight and camera casts without per-rib collision.
                foreach(int s in signs)
                for(int j=0;j<6;j++)
                {
                    var a=Ogive(s,j/6f,span+.082f,rise);
                    var b=Ogive(s,(j+1)/6f,span+.082f,rise);
                    var delta=b-a;
                    var mid=(a+b)*.5f;
                    Block(frame,V(mid.x,spring+.24f+mid.y,8),V(delta.magnitude+.19f,.34f,15.74f),
                        Quaternion.Euler(0,0,Rad2Deg*Atan2(delta.y,delta.x)));
                }
                // A folded masonry ceiling, with transverse ribs and diagonal
                // ribs running from each capital to its gilded central boss.
                for(int i=0;i<=4;i++)
                {
                    float z=i*3.86f+(i==0?.61f:0);
                    Arch(nave,V(0,spring,z),Vector3.right,span,rise,.173f,alabaster);
                    var mid=V(0,spring+rise-.117f,z);
                    nave.Oval(mid,V(.363f,.287f,.363f),brass);
                    if(i==4)break;
                    float end=(i+1)*3.86f;
                    foreach(int s in signs)
                    {
                        var toward=V(s*span,0,(end-z)*.5f);
                        var boss=V(0,spring,(z+end)*.5f);
                        Arch(nave,boss,toward.normalized,toward.magnitude,rise,.096f,honey);
                        for(int j=0;j<12;j++)
                        {
                            Vector3 Profile(int k,float at)
                            {
                                var pt=Ogive(s,k/12f,span+.082f,rise);
                                return V(pt.x,spring+.13f+pt.y,at);
                            }
                            float from=i==0?.17f:z,to=i==3?15.83f:end;
                            nave.Face(Profile(j,from),Profile(j+1,from),Profile(j+1,to),Profile(j,to),slate);
                        }
                        var shelf=V(s*5.59f,6.23f,(z+end)*.5f);
                        nave.Box(shelf,V(.59f,.285f,end-z+.27f),ash);
                    }
                }
                Stroke(nave,V(0,12.775f,.29f),V(0,12.775f,15.71f),.116f,ash);
                foreach(float z in new[]{3.86f,11.58f})
                {
                    var center=V(0,7.05f,z);
                    var hoop=new GameObject("Chandelier canopy").transform;
                    hoop.SetParent(frame,false);
                    hoop.localPosition=center;
                    hoop.gameObject.AddComponent<SphereCollider>().radius=1.36f;
                    Stroke(nave,center,center+Up(5.601f),.035f,brass);
                    for(int i=0;i<12;i++)
                    {
                        var tip=center+Ring(PI*i/6)*1.36f;
                        var next=center+Ring(PI*(i+1)/6)*1.36f;
                        Strut(nave,tip,next,.101f,brass);
                        if(i%3==0)Stroke(nave,tip,center+Up(1.85f),.026f,honey);
                        Candle(tip,.41f);
                    }
                    nave.Pole(center-Up(.73f),center+Up(.185f),.021f,.223f,brass);
                    candles.Oval(center-Up(.72f),Vector3.one*.126f,glow,8,5);
                }
            }
            void Candle(Vector3 p,float height)
            {
                nave.Pole(p,p+Up(.113f),.084f,.103f,honey,7);
                nave.Pole(p+Up(.113f),p+Up(height),.044f,.041f,alabaster,7);
                candles.Oval(p+Up(height+.061f),V(.041f,.103f,.041f),glow,6,4);
            }

            public void Chancel()
            {
                // Marble rectangles cut on the diagonal, a little gilt at the seams.
                for(int row=0;row<16;row++)
                for(int j=-6;j<6;j++)
                {
                    var p=V(j+.5f,.012f,row+.5f);
                    nave.Face(p+V(-.494f,0,-.494f),p+V(-.494f,0,.494f),p+V(.494f,0,.494f),p+V(.494f,0,-.494f),
                        (row+j)%2==0?C(0xb7b0ab):C(0x718494));
                    if(j%2==0)nave.Box(p+V(.5f,.006f,.5f),V(.13f,.008f,.13f),slate,Yaw(45));
                }
                Rug(nave,V(0,0,5.65f),2.26f,9.82f,cabernet);
                foreach(int s in signs)
                {
                    for(int k=0;k<4;k++)
                    {
                        var p=V(s*2.85f,0,3.13f+1.64f*k);
                        Block(frame,p+Up(.47f),V(2.54f,.94f,.835f));
                        nave.Box(p+Up(.419f),V(2.46f,.143f,.69f),walnut);
                        nave.Box(p+V(0,.51f,.03f),V(2.25f,.091f,.52f),cabernet);
                        nave.Box(p+V(0,.68f,-.32f),V(2.44f,.705f,.09f),oak,Quaternion.Euler(-8,0,0));
                        nave.Box(p+V(0,1.018f,-.37f),V(2.51f,.081f,.18f),honey);
                        for(int i=-1;i<=1;i++)
                        {
                            var inset=p+V(.711f*i,.742f,-.398f);
                            nave.Box(inset,V(.65f,.416f,.056f),cider);
                            nave.Box(inset-V(0,0,.031f),V(.581f,.36f,.026f),walnut);
                            nave.Box(inset-V(0,0,.045f),V(.147f,.147f,.02f),brass,Quaternion.Euler(0,0,45));
                        }
                        foreach(int i in signs)
                        {
                            var end=p+V(1.189f*i,0,0);
                            nave.Box(end+Up(.36f),V(.142f,.726f,.79f),oak);
                            nave.Box(end+Up(.737f),V(.167f,.122f,.83f),honey);
                            nave.Oval(end+V(0,1.11f,-.37f),V(.101f,.142f,.101f),brass,8,4);
                        }
                    }
                    // Side standards carry the gilded rays seen in the west rose.
                    var standard=V(4.968f*s,0,10.72f);
                    Block(frame,standard+Up(.92f),V(.647f,1.84f,.64f));
                    nave.Pole(standard,standard+Up(.363f),.45f,.247f,ash);
                    nave.Pole(standard+Up(.363f),standard+Up(1.873f),.105f,.075f,brass);
                    for(int i=-2;i<=2;i++)
                    {
                        var arm=standard+V(.225f*i,1.96f-.168f*Abs(i),0);
                        Stroke(nave,standard+Up(1.49f),arm,.042f,honey);
                        Candle(arm,.39f);
                    }
                }
                var altar=V(0,0,10.8f);
                Block(frame,altar+Up(.583f),V(2.725f,1.166f,1.086f));
                nave.Box(altar+Up(.12f),V(2.61f,.24f,.92f),ash);
                nave.Box(altar+Up(.64f),V(2.34f,.82f,.86f),alabaster);
                nave.Box(altar+Up(1.04f),V(2.54f,.093f,.95f),brass);
                nave.Box(altar+Up(1.13f),V(2.72f,.11f,1.08f),bone);
                nave.Box(altar+V(0,1.194f,0),V(.894f,.029f,1.144f),cabernet);
                nave.Box(altar+V(0,.799f,-.565f),V(.887f,.793f,.039f),cabernet);
                foreach(int s in signs)
                {
                    nave.Box(altar+V(s*.393f,.803f,-.589f),V(.054f,.782f,.02f),brass);
                    nave.Box(altar+V(s*.151f,1.305f,0),V(.31f,.076f,.41f),oak,Quaternion.Euler(0,0,-s*15));
                    nave.Box(altar+V(s*.152f,1.35f,0),V(.303f,.02f,.4f),bone,Quaternion.Euler(0,0,-s*15));
                    for(int i=0;i<3;i++)Candle(altar+V(s*(.71f+.226f*i),1.185f,.08f),.37f+i*.134f);
                    for(int i=0;i<5;i++)
                    {
                        var inset=altar+V(s*(.54f+.125f*i),.629f,-.444f);
                        nave.Pole(inset-Up(.366f),inset+Up(.359f),.047f,.046f,ash,6);
                    }
                }
                nave.Box(altar+V(0,.72f,-.611f),V(.321f,.321f,.018f),brass,Quaternion.Euler(0,0,45));
                nave.Box(altar+V(0,.72f,-.633f),V(.223f,.223f,.018f),patina,Quaternion.Euler(0,0,45));
                Organ();
            }

            void Organ()
            {
                var basePoint=V(0,0,15.13f);
                Block(frame,basePoint+Up(.74f),V(8.8f,1.48f,1.25f));
                Block(frame,V(0,.57f,14.339f),V(2.303f,1.14f,.56f));
                Block(frame,basePoint+Up(3.14f),V(4.61f,3.42f,.85f));
                foreach(int s in signs)Block(frame,basePoint+V(3.32f*s,4.88f,0),V(2.17f,6.92f,.91f));
                nave.Box(basePoint+Up(.72f),V(8.83f,1.44f,1.24f),walnut);
                foreach(float y in new[]{.24f,1.26f,1.47f})
                    nave.Box(basePoint+Up(y),V(8.92f,.054f,1.315f),honey);
                for(int i=-18;i<=18;i++)
                {
                    // Long flanking bass ranks, short flutes under the rose.
                    float h=Abs(i)<=10?3.46f+.61f*Cos(.491f*i):6.61f+1.21f*Cos(.74f*(Abs(i)-15));
                    var root=basePoint+V(i*.225f,1.46f,-.246f);
                    var crown=root+Up(h);
                    Color metal=i%3==0?brass:C(0xd5bf8e);
                    nave.Pole(root,root+Up(.532f),.032f,.103f,metal,9);
                    nave.Pole(root+Up(.532f),crown,.099f,.099f,metal,9);
                    nave.Pole(crown-Up(.17f),crown,.112f,.112f,honey,10);
                    nave.Pole(crown,crown+Up(.016f),.083f,.083f,leaded,10);
                    nave.Box(root+V(0,.682f,-.103f),V(.136f,.119f,.034f),ink);
                    candles.Box(root+V(0,.779f,-.108f),V(.114f,.049f,.016f),sun);
                }
                foreach(int s in signs)
                {
                    for(int i=0;i<5;i++)
                    {
                        var panel=basePoint+V(s*(1.57f+i*.6f),.72f,-.651f);
                        nave.Box(panel,V(.493f,.956f,.065f),cider);
                        nave.Box(panel-V(0,0,.044f),V(.401f,.865f,.047f),oak);
                        nave.Box(panel-V(0,0,.079f),V(.178f,.178f,.04f),brass,Quaternion.Euler(0,0,45));
                    }
                    for(int i=0;i<2;i++)
                    {
                        var p=basePoint+V((2.37f+1.91f*i)*s,1.52f,-.45f);
                        nave.Pole(p,p+Up(6.73f),.111f,.146f,cider,8);
                        nave.Pole(p+Up(6.7f),p+Up(7.79f),.182f,.015f,brass,8);
                        var beam=p+Up(5.63f);
                        Strut(nave,beam,beam+V(s*(i==0?.956f:-.956f),.64f,0),.115f,honey);
                    }
                }
                var desk=V(0,0,14.31f);
                nave.Box(desk+Up(.59f),V(2.26f,1.167f,.476f),oak);
                nave.Box(desk+Up(1.047f),V(2.37f,.095f,.647f),walnut);
                for(int i=0;i<29;i++)
                {
                    var key=desk+V((i-14)*.072f,1.11f,-.22f);
                    bool moves=i==7||i==11||i==14||i==18||i==21;
                    var keyboard=moves?notes:nave;
                    keyboard.Box(key,V(.067f,.044f,.202f),alabaster);
                    if(i%7!=2 && i%7!=6)
                        keyboard.Box(key+V(.034f,.043f,.049f),V(.039f,.046f,.134f),leaded);
                }
                foreach(int s in signs)
                {
                    var score=desk+V(.17f*s,1.398f,.145f);
                    nave.Box(score,V(.337f,.405f,.061f),alabaster,Quaternion.Euler(17,-6*s,0));
                    for(int i=-3;i<=3;i++)
                        nave.Box(score+V(0,.036f*i,-.053f+.011f*i),V(.243f,.009f,.012f),walnut);
                    Candle(desk+V(s*.919f,1.17f,.12f),.388f);
                }
            }
        }
    }
}
