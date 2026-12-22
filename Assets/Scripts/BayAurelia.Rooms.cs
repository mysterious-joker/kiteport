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
            Runner(m,kind,depth);
            var tone=kind switch
            {
                Shop.Cafe=>C(0x3b5250), Shop.Bread=>C(0x873929), Shop.Herb=>C(0x4c694b),
                Shop.Clock=>C(0x294658), _=>C(0x603128)
            };
            ShopJoinery(m,w,depth,tone);
            Cornice(m,w,depth,tone);
            if(kind==Shop.Cafe)
            {
                foreach(int side in signs)ShopLamp(m,V(side*4.35f,2.49f,3.10f),tone);
                ShopLamp(m,p+Up(2.49f),tone);
                LittleSpoon(f,m,p);
                return;
            }
            var counter=V(kind==Shop.Bread?2.83f:0,0,3.61f);
            ShopCounter(f,m,counter,tone,false);
            ShopLamp(m,counter+Up(2.49f),tone);
            var fine=new BayMesh();
            // Retire the old shelving and window-box samples without
            // moving trees or altering seeded details further down the lane.
            int samples=kind switch { Shop.Bread=>72, Shop.Book=>366, Shop.Herb=>336, _=>0 };
            for(int i=0;i<samples;i++)J();
            switch(kind)
            {
                case Shop.Clock: OrenBench(f,m,fine,counter,depth);break;
                case Shop.Bread: Bakehouse(f,m,fine,counter,depth);break;
                case Shop.Book: DogEar(f,m,fine,counter,depth);break;
                case Shop.Herb: RueStudio(f,m,fine,counter,depth);Herbarium(f,m,fine,depth);break;
            }
            FineWork(fine,f,"Handwork • "+kind);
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
            m.surface=FinishID.Linen;
            Rug(m,V(0,0,6.02f),3.26f,10.39f,cabernet);
            Rug(m,V(5,0,14.65f),4.96f,8.76f,jade);
            Rug(m,V(-5,0,14.65f),4.96f,8.76f,ink);
            var fine=new BayMesh();
            BedroomTrim(m);
            HomeWeave(fine,V(5,0,14.65f),jade);
            HomeWeave(fine,V(-5,0,14.65f),ink);
            GarageBench(f,m,fine);
            BedChart(b,m);
            MakeBed(f,b,fine);
            BedPicture(fine);
            AshaDesk(f,fine);
            Table(f,m,V(0,0,17.38f),2.66f,1.44f,.72f);
            fine.surface=FinishID.Brass;
            var basePt=V(0,.72f,17.38f);
            fine.Pole(basePt,basePt+Up(.084f),.373f,.278f,marigold,22);
            fine.Pole(basePt+Up(.084f),basePt+Up(1.38f),.072f,.052f,marigold,18);
            Orrery(fine,V(0,2.17f,17.38f),1.382f);
            Collection(f,b,fine);
            houseObjects=fine.Finish("The house we grew up in",f,warm);
            houseObjects.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
            m.surface=FinishID.Linen;
            Rug(m,V(5,0,4.9f),5,6.41f,cabernet);
            m.surface=FinishID.Auto;
        }
    }
}
