using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        enum Shop { Home, Book, Bread, Herb, Clock, Cafe, Library, Lens, Chapel, Tower, Castle }

        // Shops share the local joiner's pattern. A front door faces local -Z,
        // with the street visible through real openings in the masonry.
        void House(float x,float z,float yaw,float w,float depth,Shop kind,string en,string zh,Color lime,Color roof)
        {
            bool royal=kind==Shop.Castle, tall=kind==Shop.Tower;
            bool commercial=kind>=Shop.Book && kind<=Shop.Cafe;
            float width=.5f*w, cornice=royal?10.5f:tall?12:4.55f;
            var f=Frame(en,V(x,royal?14.14f:4.14f,z),yaw);
            if(kind==Shop.Library){Scriptorium(f,en,zh);return;}
            if(kind==Shop.Chapel){FirstLight(f,en,zh);return;}
            var stone=new BayMesh();var trim=new BayMesh();var inside=new BayMesh();
            var panes=new BayMesh();
            var detailTrim=royal?null:new BayMesh();
            var d=new BayMesh{surface=FinishID.Oak};
            if(!royal){stone.surface=FinishID.Plaster;inside.surface=FinishID.Oak;}
            d.Box(V(0,-.21f,depth*.5f),V(w+.18f,.42f,depth+.44f),cider);
            var sill=d.Finish("Oak sill",f,paint,true);
            sill.gameObject.layer=TerrainLayer;
            // Plank floors with alternated cuts and inlay around each doorway.
            for(int k=0;k<depth*2;k++)
                inside.Box(V(0,.005f,k*.5f+.25f),V(w,.013f,.488f),
                    (royal?bone:kind==Shop.Home?C(0xd99b62):C(0xc88452))*J(.87f,1));
            inside.surface=FinishID.Brass;
            inside.Box(V(0,.019f,.17f),V(3.14f,.018f,.4f),brass);
            stone.Box(V(0,cornice*.5f,depth),V(w,.01f+cornice,.32f),lime);
            if(kind!=Shop.Lens)stone.Box(V(0,cornice-.12f,depth*.5f),V(w,.26f,depth),oak);
            inside.surface=FinishID.Oak;
            for(int k=0;kind!=Shop.Lens && k<=depth;k+=3)
                inside.Box(V(0,cornice-.31f,k),V(w,.28f,.32f),oak);
            foreach(int side in signs)
            {
                bool garage=kind==Shop.Home && side<0;
                float flank=width-1.5f,middle=side*(width-flank*.5f);
                if(!garage)
                {
                    // Unobstructed sight lines at eye height, with a physical sash.
                    stone.Box(V(middle,.47f,0),V(flank,1,.31f),lime);
                    float pane=Min(flank-.6f,3.2f), band=(flank-pane)*.5f;
                    foreach(int edge in signs)
                        stone.Box(V(middle+edge*(flank-band)*.5f,2.07f,0),V(band,2.24f,.31f),lime);
                    if(royal)Window(f,trim,V(middle,1.99f,0),pane,2.14f,0,roof);
                    else{
                        var at=V(middle,1.99f,0);
                        Block(f,at,V(pane,2.14f,.09f));
                        Rebate(trim,panes,at,pane,0,roof,kind==Shop.Book && side<0,kind==Shop.Bread && side>0);
                    }
                }
                else
                {
                    foreach(int edge in signs)
                        stone.Box(V(middle+edge*(flank-.76f)*.5f,1.57f,0),V(.76f,3.18f,.31f),lime);
                    for(int k=0;k<6;k++)
                        trim.Box(V(middle,3.16f+.12f*k,-.18f),V(flank-.68f,.093f,.07f),oak);
                }
                float px=side*width;
                stone.Box(V(px,.46f,depth*.5f),V(.34f,.98f,depth),lime);
                stone.Box(V(px,(cornice+3.11f)*.5f,depth*.5f),V(.34f,cornice-3.1f,depth),lime);
                int paneCount=royal?5:depth>14?3:2;
                float span=depth/paneCount;
                for(int k=0;k<paneCount;k++)
                {
                    float pz=(k+.5f)*span;
                    foreach(int edge in signs)
                        stone.Box(V(px,2.015f,pz+span*.364f*edge),V(.34f,2.2f,span*.273f),lime);
                    if(royal)Window(f,trim,V(px,1.99f,pz),span*.46f,2.14f,-90*side,roof);
                    else{
                        var at=V(px,1.99f,pz);
                        Block(f,at,V(span*.46f,2.14f,.09f),Yaw(-90*side));
                        Rebate(trim,panes,at,span*.46f,-90*side,roof,false);
                    }
                    trim.Box(V(px,cornice*.5f,span*k),V(.52f,cornice,.28f),oak);
                    if(royal)
                    {
                        trim.Box(V(px+side*.26f,3.64f,span*k),V(.61f,7.47f,.69f),sand);
                        trim.Box(V(px+side*.26f,7.08f,span*k),V(.72f,.4f,.82f),bone);
                        trim.Box(V(px,5.4f,pz),V(.42f,3.67f,1.48f),roof);
                        trim.Box(V(px,5.4f,pz),V(.46f,1.1f,1.1f),brass,Quaternion.Euler(45,0,0));
                    }
                }
                foreach(float u in new[]{1.52f,width})
                    trim.Box(V(u*side,cornice*.5f,-.12f),V(.31f,cornice,.42f),oak);
                trim.Box(V(side*width,.25f,depth*.5f),V(.49f,.51f,depth),sand);
                trim.Box(V(side*width,cornice-.26f,depth*.5f),V(.57f,.32f,depth+1),brass);
                if(!tall && !royal)
                    trim.Box(V(middle,cornice-.65f,-.23f),
                        V(flank*.92f,.16f,.22f),oak,Quaternion.Euler(0,0,-side*13));
            }
            stone.Box(V(0,(cornice+3.08f)*.5f,0),V(w,cornice-3.08f,.31f),lime);
            trim.Box(V(0,3.1f,-.19f),V(w,.21f,.33f),oak);
            trim.Box(V(0,cornice-.14f,-.17f),V(w,.27f,.32f),oak);
            Doorway(f,0,false,!royal);
            if(royal)Doorway(f,18,true);
            if(!tall && kind!=Shop.Lens)Gable(stone,trim,width,depth,cornice,lime,roof,
                royal?8:kind==Shop.Home?5:3.1f+.35f*((int)kind%4),detailTrim,kind);
            if(!tall && !royal && kind!=Shop.Lens)Corners(trim,width,depth,cornice,kind);
            if(commercial)
            {
                ShopCanvas(trim,w,roof);
                foreach(int side in signs)
                    trim.Pole(V(side*(width-.2f),2.33f,0),V(side*(width-.2f),3.32f,-2.3f),.066f,.054f,brass);
            }
            float offset=commercial?-2.54f:-.57f;
            if(commercial || kind==Shop.Home)Signboard(trim,offset,kind);
            else{
                trim.Box(V(0,3.65f,offset),V(4.57f,1.06f,.16f),brass);
                trim.Box(V(0,3.65f,offset-.09f),V(4.36f,.91f,.075f),ink);
            }
            Words.Sign(f,V(0,3.65f,offset-.16f),0,.44f,en,zh);
            foreach(int side in signs)
            {
                if(royal)Lantern(trim,V(1.79f*side,2.43f,-.58f));
                else StreetLamp(trim,panes,V(1.79f*side,2.43f,-.709f),true);
                if(!(side<0 && kind==Shop.Home))
                    Flowerbox(detailTrim??trim,V(side*(1.4f+width)*.5f,.72f,-.43f),w*.24f,roof);
            }
            if(kind==Shop.Lens)StarHouse(f,stone,trim,panes,inside);
            if(!royal)panes.Finish("Hand-blown panes",f,GlassPane,false,false);
            if(kind==Shop.Bread)BakerShutters(f,trim);
            stone.surface=inside.surface=FinishID.Auto;
            if(kind!=Shop.Lens)FitOut(f,stone,inside,kind,width,depth);
            stone.Finish("Walls and rafters",f,paint,true);
            var casing=trim.Finish("Shutters, eaves and leadwork",f,paint);
            if(!royal){
                Immutable(casing);
                DetailBatch(detailTrim,"Hand-cut slate and climbing borders",f,f.position,146,true);
            }
            var detail=inside.Finish("The things we keep",f,warm,false,!royal);
            detail.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
            if(royal)MountCouncil(detail);
            rooms.Add(new Room{frame=f,detail=detail.gameObject,size=new Vector2(width,depth),clearance=royal?cornice:kind==Shop.Lens?14.15f:5});
        }

        void Window(Transform f,BayMesh b,Vector3 p,float w,float h,float yaw,Color accent)
        {
            Quaternion q=Yaw(yaw);
            Block(f,p,V(w,h,.09f),q);
            foreach(int side in signs)
            {
                b.Box(p+q*V(side*w*.5f,0,0),V(.14f,h+.24f,.43f),oak,q);
                b.Box(p+q*V(0,side*h*.5f,0),V(w+.3f,.16f,.53f),bone,q);
                b.Box(p+q*V(side*w*.18f,0,0),V(.068f,h,.1f),accent,q);
            }
            b.Box(p+Up(.46f),V(w,.07f,.13f),oak,q);
            b.Box(p+q*V(0,h*.5f+.09f,-.1f),V(w+.48f,.13f,.73f),accent,q);
        }

        void Doorway(Transform f,float z,bool secret,bool workshop=false)
        {
            var mount=new GameObject(secret?"Erased passage":"Pocket doors").transform;
            mount.SetParent(f,false);
            mount.localPosition=V(0,0,z-.29f);
            var d=new Door{frame=mount,secret=secret};
            foreach(int side in signs)
            {
                var m=new BayMesh();
                var color=secret?ink:oak;
                if(workshop)Joinery(m,side);
                else{
                m.Box(V(0,1.55f,0),V(1.5f,3.1f,.13f),color);
                for(int i=0;i<2;i++)
                {
                    var c=V(0,.74f+1.47f*i,0);
                    m.Box(c,V(1.17f,1.29f,.19f),secret?jade:cider);
                    m.Box(c,V(1.045f,1.15f,.21f),color);
                    m.Box(c,V(.52f,.52f,.28f),secret?brass:cider,Quaternion.Euler(0,0,45));
                }
                m.Pole(V(-.54f*side,1.31f,-.22f),V(-.54f*side,1.31f,.22f),.074f,.074f,brass);
                }
                var t=m.Finish("Carved door",mount,paint);
                var box=t.gameObject.AddComponent<BoxCollider>();
                box.center=V(0,1.55f,0);box.size=V(1.5f,3.1f,.15f);
                t.localPosition=Vector3.right*(side*.75f);
                if(side<0)d.left=t;else d.right=t;
            }
            doors.Add(d);
        }

        static void Gable(BayMesh b,BayMesh m,float w,float depth,float y,Color lime,Color roof,float rise,BayMesh detailTrim=null,Shop trade=Shop.Library)
        {
            bool slate=detailTrim!=null;
            float ext=w+.92f;
            float angle=Atan2(rise,w);
            foreach(int s in signs)
            {
                var rot=Quaternion.Euler(0,0,-s*angle*Rad2Deg);
                var mid=V(s*ext*.5f,y+rise*(1-ext/(2*w)),depth*.5f);
                if(slate)b.surface=FinishID.Slate;
                b.Box(mid,V(ext/Cos(angle)+.16f,.3f,depth+2.03f),roof,rot);
                if(slate){b.surface=FinishID.Plaster;SlateCourse(detailTrim,m,w,depth,y,rise,s,roof);}
                else for(int row=1;row<12;row++)
                {
                    float t=row/12f;
                    m.Box(V(s*ext*t,y+rise*(1-ext*t/w)+.18f/Cos(angle),depth*.5f),
                        V(.093f,.044f,depth+2.04f),roof*.83f,rot);
                }
                if(!slate)m.Box(V(s*ext,y-rise*.92f/w,depth*.5f),V(.28f,.32f,depth+2.2f),brass);
                m.Box(mid+V(0,0,-depth*.5f-1.08f),V(ext/Cos(angle)+.2f,.49f,.33f),oak,rot);
                m.Box(mid+V(0,0,-depth*.5f-1.26f),V(ext/Cos(angle)+.21f,.092f,.09f),brass,rot);
                float z=s<0?0:depth;
                RoofTriangle(b,V(s*w,y-.13f,z),V(0,y+rise,z),V(-s*w,y-.13f,z),lime);
                for(int k=-3;k<=3;k++)
                {
                    float h=rise*(1-Abs(k)/4f);
                    m.Box(V(k*w*.25f,y+h*.5f,z),V(.16f,h,.23f),oak);
                }
            }
            m.Box(V(0,y+rise+.1f,depth*.5f),V(.42f,.41f,depth+2.3f),roof*.8f);
            if(depth<30)
            {
                var p=V(w*.58f,y+rise*.73f,depth*.76f);
                if(slate){b.surface=FinishID.Stone;FireplaceFlashing(m,p,w,rise,y);}
                b.Box(p,V(.92f,rise*.8f,1.26f),C(0xa75b47));
                m.Box(p+Up(.38f*rise),V(1.14f,.34f,1.46f),bone);
            }
            var eye=V(0,y+rise*.36f,-.21f);
            float r=Min(.9f,rise*.31f);
            m.Pole(eye,eye-Vector3.forward*.05f,r,r,brass,20);
            m.Pole(eye,eye-Vector3.forward*.08f,r*.81f,r*.81f,ink,20);
            if(slate && trade<=Shop.Cafe)MakersMark(m,eye,r,trade);
            else foreach(int j in signs)m.Box(eye-V(0,0,.11f),V(.108f,r*1.7f,.042f),glow,Quaternion.Euler(0,0,j*45));
        }

        static void Lantern(BayMesh m,Vector3 p)
        {
            m.Pole(p-Up(.27f),p+Up(.29f),.145f,.21f,glow,6);
            m.Pole(p+Up(.29f),p+Up(.46f),.26f,.06f,ink,6);
            m.Pole(p-Up(.36f),p-Up(.26f),.05f,.17f,brass,6);
            m.Pole(p+Up(.46f),p+Up(.63f),.034f,.04f,brass,5);
            foreach(int side in signs)
                m.Pole(p+V(.13f*side,-.26f,0),p+V(.21f*side,.32f,0),.023f,.023f,ink,5);
        }

    }
}
