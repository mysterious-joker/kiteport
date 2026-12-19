using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void Table(Transform f,BayMesh b,Vector3 p,float w,float d,float height=.86f)
        {
            Block(f,p+Up(.5f*height),V(w,height,d));
            b.Box(p+Up(height-.07f),V(w,.14f,d),oak);
            foreach(int i in signs)
            foreach(int j in signs)
            {
                var foot=p+V((w*.5f-.11f)*i,0,(d*.5f-.11f)*j);
                b.Pole(foot,foot+Up(height-.12f),.063f,.103f,cider,6);
                b.Pole(foot+Up(.07f),foot+Up(.15f),.091f,.093f,brass,6);
            }
        }

        static void Rug(BayMesh b,Vector3 p,float w,float d,Color tone)
        {
            b.Box(p+Up(.021f),V(w,.012f,d),tone);
            foreach(int s in signs)
            {
                b.Box(p+V(0,.03f,s*(d*.5f-.16f)),V(w-.19f,.008f,.045f),sand);
                b.Box(p+V(s*(w*.5f-.16f),.03f,0),V(.045f,.008f,d-.19f),sand);
                for(int k=-2;k<=2;k++)b.Box(p+V(k*w*.135f,.032f,s*(d*.5f-.4f)),
                    V(.225f,.008f,.225f),brass,Yaw(45));
            }
        }

        static void Cup(BayMesh m,Vector3 p)
        {
            m.Pole(p,p+Up(.02f),.166f,.18f,bone,10);
            m.Pole(p+Up(.02f),p+Up(.17f),.073f,.107f,bone,9);
            m.Pole(p+Up(.17f),p+Up(.174f),.09f,.09f,oak,9);
            m.Pole(p+V(.112f,.077f,0),p+V(.139f,.119f,0),.034f,.05f,bone,6);
        }

        void Shelf(Transform f,BayMesh m,Vector3 p,int n,bool oven)
        {
            const float w=2.35f;
            Block(f,p+Up(n*.26f),V(w,n*.52f,.5f));
            m.Box(p+V(0,n*.26f,.22f),V(w,n*.52f,.06f),oak);
            foreach(int s in signs)
                m.Box(p+V(s*w*.5f,n*.26f,0),V(.13f,n*.52f,.55f),oak);
            for(int i=0;i<=n;i++)
            {
                var shelf=p+Up(i*.513f);
                m.Box(shelf,V(w,.08f,.55f),cider);
                if(i==n)break;
                int count=oven?4:11;
                for(int k=0;k<count;k++)
                {
                    var mid=shelf+V(2.13f*((k+.5f)/count-.5f),.043f,0);
                    if(oven)
                    {
                        m.Oval(mid+Up(.14f),V(.247f,.158f,.23f),C(0xe59948)*J(.76f,1.14f),8,4);
                        foreach(int s in signs)
                            m.Box(mid+V(s*.063f,.259f,-.083f),V(.033f,.027f,.14f),glow,Quaternion.Euler(-26,0,13));
                    }
                    else
                    {
                        if((k+i*5)%12==0)continue;
                        float h=J(.31f,.435f);
                        var color=Color.Lerp((i+k)%2==0?jade:cabernet,(i+k)%3==1?ink:cider,J());
                        m.Box(mid+Up(h*.5f),V(.181f,h,.41f),color);
                        m.Box(mid+V(0,.8f*h,-.21f),V(.178f,.028f,.015f),brass);
                    }
                }
            }
        }

        void Orrery(BayMesh m,Vector3 p,float radius)
        {
            m.Oval(p,Vector3.one*.33f*radius,glow,16,8);
            for(int k=1;k<=4;k++)
            {
                var q=Quaternion.Euler(25*k+6,37*k,k*7+12);
                float r=radius*(.33f+.173f*k);
                for(int j=0;j<32;j++)
                {
                    var a=p+q*Ring(j*PI/16)*r;
                    m.Pole(a,p+q*Ring((j+1)*PI/16)*r,.012f*radius,.012f*radius,brass,5);
                    if(j==k*7)m.Oval(a,Vector3.one*radius*(.059f+k*.011f),k%2==0?jade:cabernet,9,5);
                }
            }
        }

        // Physical props share a collision shell. Small movable objects remain decorative.
        void FitOut(Transform f,BayMesh b,BayMesh m,Shop kind,float w,float depth)
        {
            Vector3 p=V(0,0,depth-2.4f);
            if(kind==Shop.Home){RoomsAtHome(f,b,m);return;}
            if(kind==Shop.Castle){Halls(f,b,m);return;}
            Rug(m,V(0,0,depth*.46f),5.23f,depth*.69f,kind==Shop.Bread?cabernet:jade);
            if(kind==Shop.Tower)
            {
                var frame=V(0,0,7.74f);
                b.Box(frame+Up(1.96f),V(5.4f,4,.63f),ink);
                m.Box(frame+Up(4.11f),V(5.72f,.39f,.89f),brass);
                foreach(int s in signs)
                {
                    var x=frame+V(s*2.47f,0,-.48f);
                    m.Pole(x,x+Up(4.04f),.19f,.22f,cider,8);
                    Gear(m,frame+V(1.56f*s,2.44f,-.46f),.71f,brass);
                }
                Gear(m,frame+V(.77f,1.2f,-.57f),.75f,cider);
                Gear(m,frame+V(-.86f,1.21f,-.52f),.76f,brass);
                var disk=new BayMesh();
                Gear(disk,Vector3.zero,.73f,brass,true);
                var escapement=disk.Finish("Escapement",f,warm);
                escapement.localPosition=frame+V(0,2.79f,-.66f);
                var tooth=new BayMesh();
                tooth.Box(Vector3.zero,V(.145f,.19f,.12f),glow);
                tooth.Box(V(.007f,.011f,-.064f),V(.044f,.13f,.016f),bone,Quaternion.Euler(0,0,24));
                tiltedTooth=tooth.Finish("The bright scar",escapement,warm);
                Repair(false);
                var pendulum=new BayMesh();
                pendulum.Pole(Vector3.zero,V(0,-2.9f,0),.044f,.044f,brass);
                pendulum.Pole(V(0,-2.78f,-.051f),V(0,-2.78f,.051f),.31f,.31f,glow,22);
                beat=pendulum.Finish("Pendulum",f,warm);
                beat.localPosition=frame+V(0,3.57f,-1);
                return;
            }
            if(kind==Shop.Chapel)
            {
                for(int k=1;k<5;k++)foreach(int s in signs)
                {
                    var pew=V(3.47f*s,0,k*2.49f);
                    b.Box(pew+Up(.36f),V(3.7f,.46f,.73f),oak);
                    b.Box(pew+V(0,.73f,-.31f),V(3.72f,.79f,.13f),cider);
                }
                Table(f,m,p,4,1.32f,1.21f);
                for(int j=0;j<19;j++)
                {
                    var wick=p+V(J(-1.85f,1.85f),1.21f,J(-.51f,.51f));
                    float h=J(.25f,.63f);
                    m.Pole(wick,wick+Up(h),.06f,.06f,bone,6);
                    m.Oval(wick+Up(h+.06f),V(.037f,.1f,.037f),glow,6,3);
                }
                Orrery(m,p+Up(4.3f),1.8f);
                return;
            }
            if(kind==Shop.Lens)
            {
                var mid=p+Up(2.62f);
                b.Pole(p,mid,.64f,.22f,ink,12);
                var axis=V(.55f,.43f,.04f);
                b.Pole(mid-axis*3,mid+axis*4,.39f,.63f,brass,18);
                m.Pole(mid+axis*4,mid+axis*4.3f,.61f,.61f,azur,21);
                m.Pole(mid,mid+axis*.5f,.61f,.61f,ink,15);
                Orrery(m,V(-3.9f,1.65f,6),1.89f);
                Table(f,m,V(3.6f,0,5),3,1.18f);
            }
            else if(kind==Shop.Cafe)
            {
                foreach(int s in signs)
                for(int k=0;k<2;k++)
                {
                    var seat=V(s*4.35f,0,3.1f+k*4.3f);
                    Table(f,m,seat,2.23f,1.49f);
                    foreach(int j in signs)
                    {
                        Cup(m,seat+V(.44f*j,.86f,.37f*j));
                        Table(f,m,seat+V(0,0,1.19f*j),1.06f,.57f,.54f);
                    }
                }
                Table(f,m,p,4.21f,1.35f,1.07f);
            }
            else
            {
                var counter=V(kind==Shop.Bread?2.83f:0,0,3.61f);
                Table(f,m,counter,4.23f,1.13f,1.02f);
                Cup(m,counter+V(1.73f,1.02f,.11f));
                m.Box(counter+V(-.91f,1.07f,0),V(.83f,.078f,.53f),bone,Yaw(13));
                if(kind==Shop.Library||kind==Shop.Book||kind==Shop.Bread)
                {
                    for(int i=-1;i<=1;i++)Shelf(f,m,V(i*2.66f,0,depth-.57f),6,kind==Shop.Bread);
                    if(kind==Shop.Library)
                    {
                        for(int k=0;k<3;k++)foreach(int s in signs)
                            Shelf(f,m,V(4.64f*s,0,4.6f+k*3.9f),5,false);
                        Table(f,m,p-V(0,0,2.68f),4,1.9f);
                    }
                }
                if(kind==Shop.Herb)
                {
                    for(int k=0;k<4;k++)foreach(int s in signs)
                    {
                        var pot=V(s*3.91f,0,1.5f+2.11f*k);
                        b.Pole(pot,pot+Up(.82f),.32f,.48f,cider,10);
                        for(int i=0;i<13;i++)
                        {
                            var bud=pot+V(J(-.61f,.61f),J(1.18f,2.3f),J(-.62f,.62f));
                            m.Pole(pot+Up(.58f),bud,.035f,.021f,fern,5);
                            m.Oval(bud,Vector3.one*.174f,(i+k)%2==0?cabernet:brass,6,4,.22f,.22f);
                        }
                    }
                    Flowerbox(m,counter+V(.51f,1.23f,0),1.56f,cabernet);
                }
                if(kind==Shop.Clock)
                {
                    // No row of identical clocks. Each mantel case is built around a different dial.
                    for(int i=-2;i<=2;i++)
                    {
                        var basePoint=V(i*1.65f,0,depth-.81f);
                        float h=2.15f+.42f*(2-Abs(i));
                        b.Box(basePoint+Up(h*.5f),V(1.41f,h,.68f),oak);
                        m.Box(basePoint+V(0,h*.4f,-.37f),V(.9f,1.36f,.15f),cider);
                        var face=basePoint+V(0,h-.39f,-.47f);
                        Dial(m,face,.58f,false,13-i*29);
                        m.Pole(face-Up(.58f),face-Up(1.39f),.024f,.024f,brass);
                        m.Oval(face-Up(1.39f),V(.218f,.224f,.058f),glow);
                    }
                    Gear(m,counter+V(.98f,1.28f,-.07f),.24f,brass);
                    Gear(m,counter+V(1.36f,1.19f,-.12f),.149f,cider);
                    // Repair ledger, copper clasp and fine tweezers are on the near side.
                    for(int j=0;j<7;j++)
                        m.Box(counter+V(-.95f,1.119f,-.024f*j+.055f),V(.347f+.05f*Sin(j),.01f,.009f),oak,Yaw(13));
                    m.Box(counter+V(-1.28f,1.086f,.083f),V(.067f,.09f,.54f),brass,Yaw(13));
                    foreach(int s in signs)
                        m.Pole(counter+V(-.27f,1.045f,-.12f),counter+V(.06f,1.045f,.16f+.09f*s),.018f,.006f,brass,5);
                    foreach(int s in signs)
                    {
                        var side=V(s*(w-1.05f),0,7.12f);
                        b.Box(side+Up(.96f),V(1.34f,1.96f,1.97f),oak);
                        m.Box(side+Up(1.98f),V(1.46f,.129f,2.13f),cider);
                        for(int j=0;j<5;j++)
                        {
                            var drawer=side+V(0,.205f+j*.358f,-1);
                            m.Box(drawer,V(1.19f,.317f,.104f),cider);
                            m.Box(drawer+V(0,0,-.086f),V(.183f,.062f,.114f),brass);
                        }
                        Orrery(m,side+Up(2.63f),.67f);
                    }
                }
                if(kind==Shop.Bread)
                    for(int i=0;i<3;i++)m.Oval(counter+V(.2f+i*.49f,1.2f,0),V(.245f,.2f,.37f),brass,9,5);
            }
            foreach(int s in signs)
                for(int k=0;k<2;k++)Lantern(m,V(s*(w-1.1f),3.41f,3+5*k));
        }

        void RoomsAtHome(Transform f,BayMesh b,BayMesh m)
        {
            foreach(int s in signs)
            {
                // Wing walls enclose a through hall. An arcade joins the bedroom
                // and study without turning the bed alcove into a second instance.
                b.Box(V(2.05f*s,2.22f,15.42f),V(.23f,4.42f,9.14f-3.38f),bone);
                b.Box(V(2.05f*s,2.22f,19.1f),V(.23f,4.42f,1.82f),bone);
                b.Box(V(5*s,2.22f,9.32f),V(5.92f,4.43f,.23f),bone);
                foreach(float t in new[]{9.32f,12.55f,19.5f})
                    m.Box(V(2.07f*s,2.21f,t),V(.42f,4.38f,.29f),oak);
                m.Box(V(2.08f*s,3.84f,14.63f),V(.35f,.81f,10.54f),oak);
                Lantern(m,V(2.06f*s,3.02f,12.24f));
            }
            b.Box(V(-2.05f,2.22f,3.11f),V(.24f,4.45f,6.2f),bone);
            b.Box(V(2.05f,2.22f,1.66f),V(.24f,4.45f,3.28f),bone);
            b.Box(V(2.05f,2.22f,7.96f),V(.24f,4.45f,2.72f),bone);
            Rug(m,V(0,0,6.02f),3.26f,10.39f,cabernet);
            Rug(m,V(5,0,14.65f),4.96f,8.76f,jade);
            Rug(m,V(-5,0,14.65f),4.96f,8.76f,ink);
            // Garage. Keep the entire car lane, including room for a door to swing, free.
            for(int k=0;k<3;k++)
            {
                var c=V(-6.82f,.38f+.28f*k,8);
                b.Pole(c-Up(.23f),c+Up(.067f),.57f,.58f,dark,16);
                m.Pole(c+Up(.069f),c+Up(.074f),.34f,.34f,sand,15);
            }
            Table(f,m,V(-4.3f,0,8.46f),3.16f,1.16f);
            Gear(m,V(-4.34f,1.27f,8.46f),.36f,brass);
            BedChart(b,m);
            // A bed with turned finials, quilt, bedside lamp and a picture of the bridge.
            var bed=V(5,0,18.14f);
            b.Box(bed+Up(.31f),V(3.25f,.5f,2.82f),oak);
            b.Box(bed+Up(.63f),V(3.19f,.32f,2.82f),bone);
            m.Box(bed+V(0,.85f,1.3f),V(3.31f,1.43f,.24f),cider);
            Quilt(m,bed);
            foreach(int s in signs)
            {
                m.Oval(bed+V(.73f*s,.88f,.88f),V(.64f,.21f,.42f),bone,12,5);
                m.Pole(bed+V(s*1.62f,0,1.32f),bed+V(s*1.62f,1.79f,1.32f),.12f,.094f,oak);
                m.Oval(bed+V(s*1.62f,1.8f,1.32f),Vector3.one*.134f,brass);
            }
            Table(f,m,bed+V(-2.18f,0,.57f),.88f,.99f);
            Lantern(m,bed+V(-2.18f,1.24f,.57f));
            BedPicture(m);
            Table(f,m,V(-5,0,17.84f),3.54f,1.34f);
            Cup(m,V(-6.27f,.86f,17.61f));
            foreach(int s in signs)
            {
                m.Box(V(-5+s*.33f,.94f,17.71f),V(.65f,.089f,.74f),bone,Quaternion.Euler(0,0,8*s));
                Shelf(f,m,V(-5+1.26f*s,0,19.44f),6,false);
            }
            m.Pole(V(-3.67f,.86f,18),V(-3.67f,1.17f,18),.136f,.071f,ink);
            m.Pole(V(-3.67f,1.11f,18),V(-3.39f,1.61f,18),.04f,.066f,bone,5);
            Orrery(m,V(0,2.17f,17.38f),1.72f);
            Table(f,m,V(0,0,17.38f),2.66f,1.44f,.72f);
            // The traveling collection gains an object with each restored leaf.
            for(int k=0;k<2;k++)
            {
                var shelf=V(5,.87f+1.14f*k,8.5f);
                b.Box(shelf,V(5.19f,.16f,.78f),cider);
                for(int n=0;n<5;n++)
                {
                    int i=k*5+n;
                    var piece=new BayMesh();
                    var at=shelf+V(n-2,.081f,0);
                    piece.Pole(at,at+Up(.08f),.36f,.32f,brass,8);
                    Color color=i%3==0?jade:i%3==1?azur:cabernet;
                    if(i%3==0)
                    {
                        piece.Pole(at,at+Up(.58f),.15f,.36f,color,8);
                        piece.Pole(at+Up(.57f),at+Up(.87f),.36f,.016f,glow,8);
                    }
                    else if(i%3==1)
                    {
                        piece.Box(at+Up(.47f),V(.66f,.82f,.15f),brass);
                        piece.Box(at+V(0,.47f,-.09f),V(.56f,.71f,.04f),color);
                        piece.Oval(at+V(.084f,.617f,-.12f),V(.124f,.124f,.027f),glow);
                    }
                    else Gear(piece,at+Up(.47f),.33f,color);
                    souvenirs[i]=piece.Finish("Keepsake",f,warm).gameObject;
                }
            }
            Rug(m,V(5,0,4.9f),5,6.41f,cabernet);
        }
    }
}
