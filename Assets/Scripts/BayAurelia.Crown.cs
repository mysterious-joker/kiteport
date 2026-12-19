using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    public void ClockRepaired(bool repaired)=>aurelia.Repair(repaired);

    sealed partial class BellTown
    {
        Transform tiltedTooth;
        public void Repair(bool repaired)
        {
            tiltedTooth.localRotation=Quaternion.Euler(0,0,repaired?-45:-94);
            tiltedTooth.localPosition=V(repaired?.384f:.435f,repaired?.384f:.457f,-.04f);
        }

        static Vector3 DialPoint(float angle)=>V(Sin(angle),Cos(angle),0);

        static void Gear(BayMesh b,Vector3 center,float r,Color c,bool looseTooth=false)
        {
            b.Pole(center+V(0,0,.07f),center-V(0,0,.063f),r*.69f,r*.69f,c,19);
            b.Pole(center,center-V(0,0,.084f),r*.46f,r*.46f,ink,19);
            b.Pole(center,center-V(0,0,.12f),r*.17f,r*.17f,brass,9);
            for(int i=0;i<16;i++)
            {
                var dir=DialPoint(i*PI/8);
                var q=Quaternion.Euler(0,0,-22.5f*i);
                if(!looseTooth || i!=2)b.Box(center+dir*(r*.747f),V(.19f*r,.26f*r,.104f),c,q);
                if(i%2==0)b.Box(center+dir*(r*.29f)-V(0,0,.09f),V(.096f*r,.4f*r,.042f),c,q);
            }
        }

        static void Dial(BayMesh b,Vector3 p,float r,bool great,float angle)
        {
            Vector3 toward=Vector3.back*r;
            b.Pole(p,p+toward*.07f,r,r,brass,40);
            b.Pole(p,p+toward*.1f,r*.91f,r*.91f,ink,40);
            b.Pole(p,p+toward*.124f,r*.69f,r*.69f,cider,36);
            b.Pole(p,p+toward*.135f,r*.65f,r*.65f,dark,36);
            for(int i=0;i<12;i++)
            {
                var dir=DialPoint(PI*i/6);
                b.Box(p+dir*(.8f*r)+toward*.14f,V(.072f,.155f,.06f)*r,glow,Quaternion.Euler(0,0,-30*i));
                if(great)
                {
                    b.Box(p+dir*(.41f*r)+toward*.144f,V(.12f,.12f,.019f)*r,i%2==0?brass:jade,Quaternion.Euler(0,0,45-30*i));
                    for(int j=1;j<=4;j++)
                        b.Box(p+DialPoint(PI*(i+j*.2f)/6)*(.72f*r)+toward*.134f,
                            V(.018f,.029f,.016f)*r,bone,Quaternion.Euler(0,0,-30*i-6*j));
                }
            }
            if(!great)
                foreach(int s in signs)b.Pole(p+toward*.16f,p+toward*.16f+DialPoint(angle*s*.061f)*r*(.54f+.12f*s),r*.044f,r*.019f,bone,5);
        }

        void Clock()
        {
            var b=new BayMesh();var glowwork=new BayMesh();
            b.Box(V(14,20,-306),V(9.01f,8.11f,10.01f),bone);
            foreach(int i in signs)foreach(int j in signs)
            {
                var p=V(14+4.21f*i,15.73f,-306+4.71f*j);
                b.Box(p+Up(4),V(.88f,8.65f,.88f),sand);
                b.Pole(p+Up(8),p+Up(12),.7f,.014f,ink,7);
                glowwork.Oval(p+Up(11.35f),Vector3.one*.19f,brass,9,5);
            }
            foreach(float h in new[]{10.2f,15.56f,22.7f,23.48f})
            {
                b.Box(V(14,h,-306),V(9.72f,.38f,10.72f),oak);
                b.Box(V(14,h+.27f,-306),V(9.52f,.14f,10.62f),brass);
            }
            var p0=V(14,19.12f,-311.13f);
            const float r=3.08f;
            Dial(glowwork,p0,r,true,0);
            var mark=p0+DialPoint(14*Deg2Rad)*(r*.8f)+V(0,0,-.43f);
            glowwork.Box(mark,V(.29f,.29f,.11f),C(0x475562),Quaternion.Euler(0,0,31));
            var thirteenth=new BayMesh();
            thirteenth.Box(Vector3.zero,V(.49f,.49f,.16f),jade,Quaternion.Euler(0,0,31));
            foreach(int s in signs)
                thirteenth.Box(Vector3.zero,V(.12f,.7f,.201f),C(0x91fff8),Quaternion.Euler(0,0,s*45-14));
            star=thirteenth.Finish("XIII",town,warm);
            star.position=mark-V(0,0,.18f);
            foreach(int i in signs)
            {
                var h=new BayMesh();
                float length=i>0?1.51f:2.01f;
                h.Pole(V(0,-.45f,0),Up(length),.116f,.057f,i>0?brass:bone,7);
                h.Box(Up(length),V(.24f,.24f,.063f),glow,Quaternion.Euler(0,0,45));
                var needle=h.Finish("Measured time",town,warm);
                needle.position=p0+V(0,0,i>0?-.62f:-.82f);
                if(i>0)hand=needle;
                else minutes=needle;
            }
            // Open belfry with a cast-bronze bell and a high leaded cap.
            var mid=V(14,24,-306);
            b.Pole(mid,mid+Up(2.72f),6.32f,2.94f,ink,8);
            for(int i=0;i<8;i++)
            {
                var foot=mid+Ring(i*PI/4)*2.61f+Up(2.5f);
                b.Pole(foot,foot+Up(4.52f),.23f,.19f,cider,8);
            }
            b.Pole(mid+Up(3),mid+Up(3.45f),1.92f,1.36f,brass,16);
            b.Pole(mid+Up(3.45f),mid+Up(6.58f),1.36f,.75f,cider,16);
            b.Pole(mid+Up(6.91f),mid+Up(8.5f),4.13f,2.04f,ink,8);
            b.Pole(mid+Up(8.46f),mid+Up(14.75f),2.06f,.042f,ink,8);
            glowwork.Oval(mid+Up(14.1f),Vector3.one*.31f,brass);
            b.Finish("Clock and bell tower",town,paint,true);
            glowwork.Finish("Thirteen marks",town,warm);
        }

        void Halls(Transform f,BayMesh b,BayMesh m)
        {
            // The castle was built around an older observatory. Crossing either
            // sill leaves the street exactly where the player last saw it.
            foreach(int s in signs)
            {
                b.Box(V(5.5f*s,5.19f,18),V(8,10.49f,.39f),ink);
                for(int k=0;k<4;k++)
                {
                    var foot=V(s*5.48f,0,2.91f+4.09f*k);
                    b.Pole(foot,foot+Up(1.05f),1.04f,.92f,sand,9);
                    b.Pole(foot+Up(1.03f),foot+Up(8),.79f,.64f,bone,12);
                    b.Pole(foot+Up(8),foot+Up(10.42f),.81f,1.51f,sand,9);
                    m.Pole(foot+Up(7.66f),foot+Up(8.14f),.86f,.86f,brass,12);
                    Lantern(m,foot+V(-s*.83f,2.92f,0));
                }
            }
            b.Box(V(0,6.78f,18),V(3,7.4f,.39f),ink);
            Rug(m,V(0,0,9),5.32f,17.21f,cabernet);
            Rug(m,V(0,0,25),12,12.42f,ink);
            for(int k=0;k<51;k++)
            {
                var point=V(8.44f*Sin(k*83f),4.35f+3*Sin(k*2.4f),31.711f);
                m.Oval(point,Vector3.one*J(.049f,.158f),k%3==1?jade:glow,6,3);
                if(k>0 && k%8<4)m.Pole(point,V(8.44f*Sin((k-1)*83f),4.35f+3*Sin((k-1)*2.4f),31.711f),.013f,.013f,cider,4);
            }
            Erasure(m);
            Orrery(m,V(-5.1f,3.04f,26),2.83f);
            // A split model with nested shells. The inner shell has a conspicuous gap.
            var core=V(5,2.94f,26);
            m.Oval(core,Vector3.one*1.35f,glow,22,12);
            for(int j=0;j<10;j++)
            {
                float radius=2.43f*Sin((j+1)*PI/11);
                float h=2.43f*Cos((j+1)*PI/11);
                for(int i=0;i<18;i++)
                    m.Pole(core+Ring(i*PI/12)*radius+Up(h),core+Ring((i+1)*PI/12)*radius+Up(h),.11f,.11f,j<4?jade:brass,5);
            }
            b.Pole(V(0,0,27),V(0,1.04f,27),1.02f,.53f,dark,12);
            b.Box(V(0,1.11f,27),V(1.95f,.17f,1.28f),brass);
            foreach(int s in signs)
                m.Box(V(.42f*s,1.21f,27),V(.82f,.046f,1.094f),ink,Quaternion.Euler(0,0,s*3));
        }

        void Turret(BayMesh b,BayMesh trim,Vector3 p,float r,float h,Color tile)
        {
            b.Pole(p-Up(4),p+Up(h),r*1.06f,r,bone,14);
            b.Pole(p+Up(h-.98f),p+Up(h-.12f),r,r*1.17f,sand,14);
            b.Pole(p+Up(h-.09f),p+Up(h+.2f),r*1.24f,r*1.24f,brass,14);
            var mid=p+Up(h);
            foreach(float band in new[]{h*.33f,h*.68f,h*.85f})
            {
                float r0=r*(1.066f-.061f*band/h);
                b.Pole(p+Up(band),p+Up(band+.37f),r0,r0+.11f,sand,14);
                b.Pole(p+Up(band+.34f),p+Up(band+.52f),r0+.14f,r0+.081f,brass,14);
            }
            b.Pole(mid+Up(.15f),mid+Up(r*.96f),r*1.38f,r*.88f,tile,14);
            b.Pole(mid+Up(r*.9f),mid+Up(r*3.28f),r*.9f,.041f,tile,14);
            for(int i=0;i<14;i++)
            {
                var dir=Ring(i*PI/7);
                if(i%2==0)
                {
                    var sash=mid+dir*r-Up(3.94f);
                    trim.Box(sash,V(.74f,2.91f,.34f),ink,Yaw(i*180/7f));
                    trim.Box(sash,V(.16f,2.96f,.346f),brass,Yaw(i*180/7f));
                    trim.Box(sash,V(.81f,.11f,.349f),glow,Yaw(i*180/7f));
                }
                trim.Pole(mid+dir*r*.905f+Up(r*.9f),mid+Up(3.3f*r),.063f,.037f,brass,5);
            }
            var tip=mid+Up(r*3.18f);
            trim.Oval(tip,Vector3.one*.38f,glow,10,6);
            trim.Pole(tip,tip+Up(3.6f),.076f,.04f,brass);
            for(int j=0;j<6;j++)
            {
                var a=tip+V(.74f*j,3.42f-.08f*j,Sin(j*1.36f)*.49f);
                var d=tip+V(.74f*(j+1),3.42f-.08f*(j+1),Sin((j+1)*1.36f)*.49f);
                trim.Face(a,d,d-Up(1.79f-j*.28f),a-Up(2.07f-j*.28f),j==1?brass:cabernet);
            }
        }

        void Crown()
        {
            Clock();
            var palace=new BayMesh();var trim=new BayMesh();
            foreach(int s in signs)
            {
                Turret(palace,trim,V(13.65f*s,14,-265),4.32f,17,azur);
                Turret(palace,trim,V(14.86f*s,14,-241),5.61f,22.5f,ink);
                for(int k=0;k<6;k++)
                {
                    var bush=Ground(s*7.74f,-295+k*3.81f);
                    float h=2.46f+k*.42f;
                    palace.Pole(bush-Up(.48f),bush+Up(1.14f),.73f,.96f,sand,9);
                    trim.Oval(bush+Up(h*.63f+1),V(.9f,h*.61f,.91f),fern*.87f,9,6,.08f,.38f);
                    trim.Oval(bush+Up(.92f),V(1.19f,.33f,1.16f),jade,9,4,.17f);
                }
                var q=Ground(4.61f*s,-291);
                palace.Pole(q-Up(.64f),q+Up(3.57f),.35f,.28f,bone,10);
                Lantern(trim,q+Up(3.91f));
            }
            Heritage(palace,trim);
            Turret(palace,trim,V(0,14,-230),5.89f,29,azur);
            Turret(palace,trim,V(-21.86f,4,-300),2.27f,13.4f,C(0x395ca4));
            // Meridian slit and armillary over the observatory.
            Vector3 observatory=V(38,9.28f,-293);
            palace.Oval(observatory,V(6.18f,6.6f,6.18f),jade,24,14);
            trim.Pole(observatory+Up(.83f),observatory+Up(1.23f),6.31f,6.26f,brass,28);
            for(int i=0;i<14;i++)
            {
                var a=observatory+V(0,6.65f*Sin(i*PI/14),6.21f*Cos(i*PI/14));
                var d=observatory+V(0,6.65f*Sin((i+1)*PI/14),6.21f*Cos((i+1)*PI/14));
                trim.Pole(a,d,.46f,.46f,ink,8);
            }
            Orrery(trim,observatory+Up(8.83f),2.61f);
            palace.Finish("The Crown of Aurelia",town,paint,true);
            trim.Finish("Copper ribs and gold pennants",town,paint);
        }
    }
}
