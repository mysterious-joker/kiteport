using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Replace only the finish, leaving Highways' route grade, layer and collider exactly in place.
    void PilgrimWay(BayMesh walk,Vector3 a,Vector3 dir,Quaternion turn,float length)
    {
        bool side=a.x==835;
        int rows=RoundToInt(length/1.21f);
        float tread=length/rows;
        Vector3 At(float x,float y,float z)=>a+turn*V(x,y,z);
        for(int i=0;i<rows;i++){
            float z=(i+.5f)*tread;
            if(side && z>length-8.32f)continue;
            walk.surface=FinishID.Paving;
            for(int k=-5;k<=5;k++){
                var p=At(1.51f*k,.014f,z);
                float shade=.05f*Sin(z*1.682f+k*24.75f);
                walk.Box(p,V(1.494f,.032f,tread-.018f),Abs(k)==4?C(0x365765):C(0xd4c7ad)*(.98f+shade),turn);
            }
            walk.surface=FinishID.Brass;
            for(int s=-1;s<=1;s+=2){
                walk.Box(At(s*5.52f,.034f,z),V(.044f,.009f,tread-.021f),C(0xffbd68),turn);
                if(i%3==0){
                    var p=At(6.04f*s,.033f,z);
                    walk.Box(p,V(.739f,.008f,.739f),C(0xc98c3f),turn*Yaw(45));
                    walk.Box(p+Vector3.up*.007f,V(.571f,.009f,.571f),C(0x22766c),turn*Yaw(45));
                }
            }
        }
        walk.Finish("Court • avenue of rain",root,new Material(Resources.Load<Shader>("Aurelia")),false,false);
    }

    sealed partial class DistantRealms
    {
        // Round each stepped fracture independently. The tangent is recomputed
        // on the actual lobe profile, keeping the large facets weighty.
        static void Knuckle(BayMesh mesh,Vector3 p,Vector3 r,float seed,Color col,float lean=0)
        {
            const int n=14;
            Vector3 Pos(int i,int j)
            {
                float a=i*(2*PI/n),y=(j-4)*.25f;
                float u=1+.14f*Sin(3*a+seed)+.08f*Cos(7*a+.29f*j)+.073f*Sin(seed+5*a-.32f*j);
                u*=Pow(Max(0,1-y*y),.311f);
                return p+Vector3.Scale(r,V(u*Sin(a)+lean*y,y+.078f*u*Cos(2*a+seed),u*Cos(a)));
            }
            for(int j=0;j<=8;j++)
            for(int i=0;i<=n;i++){
                Vector3 normal=j==0?Vector3.down:j==8?Vector3.up:Vector3.Cross(Pos(i+1,j)-Pos(i-1,j),Pos(i,j+1)-Pos(i,j-1)).normalized;
                var c=Color.Lerp(col*.68f,col*1.16f,j*.125f);
                int k=mesh.Point(Pos(i,j),normal,c);
                if(i>0 && j>0){
                    if(j!=8)mesh.Tri(k-n-2,k-n-1,k);
                    if(j!=1)mesh.Tri(k-n-2,k,k-1);
                }
            }
        }

        void CanopyShelf(Vector3 p,float radius,float stretch,float drop,int family)
        {
            // Draw village shelves in the palace frame, including under the
            // inverted quarter. Top is a genuine flat flight landing.
            const int n=32;
            Vector3 Rim(int i,int ring)
            {
                float t=i*PI*2/n;
                float l=.99f+.119f*Cos(t*4+p.z)+.061f*Sin(t*11+p.x);
                float range=ring==0?.016f:ring==1?.477f:ring==2?.807f:ring==3?1.08f:1;
                var q=Ring(t)*l*range;
                float y=ring==0?-1:ring==1?-.889f+.095f*Sin(3*t):ring==2?-.51f+.068f*Sin(8*t):ring==3?-.118f:0;
                return p+V(q.x*stretch+.19f*y,y*drop,q.z)*radius;
            }
            for(int j=0;j<n;j++){
                for(int k=0;k<4;k++)
                    body.Face(Rim(j,k),Rim(j+1,k),Rim(j+1,k+1),Rim(j,k+1),k==3?lichen:stone);
                RoofTriangle(body,p,Rim(j,4),Rim(j+1,4),lichen);
                RoofTriangle(body,p-Up(drop*radius),Rim(j+1,0),Rim(j,0),stone);
                if(j%2!=0)continue;
                var q=Rim(j,4);
                Knuckle(detail,q-Up(.46f*radius*drop),V(.238f,.44f*drop,.221f)*radius,j,C(0x625d58),.18f);
                Knuckle(detail,q-Up(radius*.048f),V(.239f,.097f,.216f)*radius,j*2.8f,lichen);
                if(j%4==0){
                    var plinth=Vector3.Lerp(q,p,.178f);
                    if(family!=3)PeachTree(plinth,radius*WindRange(.18f,.37f));
                    var spire=q-Up(radius*.44f);
                    Knuckle(detail,spire,V(.132f,.644f,.14f)*radius,j,C(0x58634f),-.124f);
                }
            }
        }

        void FloweringArm(BayMesh truck,BayMesh petals,Vector3 p,Vector3 direction,float span,float phase,Color tint)
        {
            var u=p+direction*.32f+Up(span*.11f);
            var v=p+direction*.71f-Up(span*.08f);
            truck.Pole(p,u,.086f*span,.056f*span,firBark,9);
            truck.Pole(u,v,.061f*span,.032f*span,firBark,8);
            truck.Pole(v,p+direction,.035f*span,.013f*span,firBark,7);
            for(int j=0;j<(span<6?5:9);j++){
                Vector3 rel=Ring(j*2.39f+phase);
                var a=Vector3.Lerp(v,u,j%3==0?.55f:.12f);
                var b=a+rel*(span*(.16f+.1f*Cos(j*.853f)))+Up(.166f*span);
                var end=b+rel*span*.113f-Up(.033f*span);
                truck.Pole(a,b,span*.021f,.011f*span,firBark,6);
                truck.Pole(b,end,.013f*span,.004f*span,firBark,5);
                for(int k=0;k<(span<6?3:5);k++){
                    var d=Ring(k*2.39f+j*.34f);
                    var bud=end+d*span*.108f+Up(span*.054f*Sin(j+k));
                    var shade=Color.Lerp(tint*.6f,tint*1.13f,.5f+.5f*Cos(j*8+k*7));
                    for(int m=0;m<(span<6?9:14);m++){
                        var ray=Ring(m*2.4f+phase);
                        var along=Vector3.Cross(ray,Vector3.up);
                        var start=bud+ray*span*.088f+Up(span*.039f*Cos(m));
                        float size=span*(m%2==0?.057f:.038f);
                        Vector3 normal=(ray+Up(.97f)).normalized;
                        var right=along*size;
                        var bough=Up(size*.73f)+ray*size*.42f;
                        int n=petals.Point(start-bough,normal,shade*.72f,.19f);
                        petals.Point(start-right,normal,shade,.31f);
                        petals.Point(start+bough,normal,shade*1.106f,.49f);
                        petals.Point(start+right,normal,shade,.39f);
                        petals.Quad(n,n+1,n+2,n+3);
                    }
                }
            }
        }
        static readonly Color firBark=C(0x463336);
        // Deep bedding planes, broken up by old wet joints. On the stair
        // side we keep the smallest fissure beyond the six-metre half width.
        void HangingMoss(Vector3 origin,Vector3 outward,float span,int count)
        {
            var cross=Vector3.Cross(Vector3.up,outward);
            for(int j=0;j<count;j++){
                float phase=2.399f*j;
                var a=origin+cross*(span*(.5f-.5f*Cos(phase))-.5f*span);
                float reach=WindRange(.64f,2.87f);
                var shade=Color.Lerp(C(0x1d4f40),C(0x9cbd51),WindRange(0,.91f));
                for(int i=0;i<9;i++){
                    float v=i/8f;
                    var q=a-Up(reach*.112f)+cross*.061f*Sin(v*7+phase)+outward*.053f;
                    vines.Pole(a,q,.016f,.012f,lichen,4);
                    var r=cross*(i%2==0?-1:1);
                    var stem=outward*.16f+r*(.153f-.072f*v)-Up(.094f);
                    var mid=q+stem*.61f+Up(.052f);
                    int n=vines.Point(q,Vector3.up,shade*.51f,v*.3f);
                    vines.Point(mid-r*.075f,Vector3.up,shade,v*.49f);
                    vines.Point(q+stem,Vector3.up,shade*.94f,.66f*v);
                    vines.Point(mid+r*.071f,Vector3.up,shade*.77f,.51f*v);
                    vines.Quad(n,n+1,n+2,n+3);
                    a=q;
                }
            }
        }
        void CloudScarp(BayMesh rocks,int s)
        {
            var towards=Vector3.forward*(-s);
            var bed=C(0x707784);
            for(int j=0;j<15;j++){
                float x=783+j*1.96f;
                var origin=V(x,IncenseHeight(x),-1160+s*7.72f);
                float rise=WindRange(3.21f,6.84f);
                float width=WindRange(.64f,1.09f);
                float taper=WindRange(.88f,1.47f);
                var slab=origin+Up(rise-.61f);
                Knuckle(rocks,slab,V(taper,rise,width),j,Color.Lerp(bed,stoneBark,.39f+.39f*Sin(j)),.31f);
                var lip=slab+Up(rise*.56f);
                Knuckle(rocks,lip,V(2.75f,.55f,1.58f),j,slateBark,.47f);
                Knuckle(orn,lip+Up(.32f),V(2.46f,.36f,1.63f),j,lichen*.82f);
                HangingMoss(lip+towards*1.47f,towards,3.08f,4);
                if(j%3==1)FloweringArm(orn,vines,lip+Up(.42f),V(2,2.4f,-s*2.71f),3.11f,j,C(0xe9a5a9));
                var verge=origin+towards*.82f;
                Knuckle(orn,verge-Up(.06f),V(1.24f,.37f,.79f),j,lichen*.7f);
                MountainFlowers(verge+Up(.147f),.612f,18);
                if(j%5==0){
                    var lamp=lip+towards*1.77f;
                    orn.Pole(lip+Up(.69f),lamp+Up(.71f),.068f,.054f,cedar,8);
                    orn.Pole(lamp+Up(.71f),lamp-Up(.19f),.024f,.021f,bronze,5);
                    orn.surface=FinishID.Glow;
                    orn.Oval(lamp-Up(.39f),V(.19f,.361f,.19f),C(0xffbe72),12,7);
                    orn.surface=FinishID.Brass;
                    orn.Pole(lamp-Up(.76f),lamp-Up(.68f),.067f,.153f,bronze,8);
                }
            }
            for(int j=0;j<14;j++){
                float x=687+j*6.03f;
                var foot=V(x,IncenseHeight(x)-1.57f,-1160+s*9.94f);
                if(s>0 && j<4)continue;
                Knuckle(rocks,foot,V(3.72f,2.47f,2.91f),j,slateBark);
                if(j%2==0)RidgePine(foot+Up(1.03f),11+5*Sin(j*1.48f),j);
                else FloweringArm(orn,vines,foot+Up(1.42f),V(-1,4.21f,-s*3.84f),5.37f,j,C(0xffb9ae));
            }
            for(int j=0;j<13;j++){
                float x=778+j*2.71f;
                float h=IncenseHeight(x);
                var crown=V(x,h+20,-1160+s*(14+5*Sin(j*1.32f)));
                Knuckle(rocks,crown-Up(7),V(4.84f,8.83f+Sin(j*2.41f),3.1f),j,stoneBark);
                RidgePine(crown-Up(.42f),12+7*Sin(1.7f*j),j+11*s);
            }
        }
        void ArchGarden()
        {
            NewShelf();mist=new BayMesh();pools=new BayMesh();drops=new BayMesh();
            // The high tunnel straddles flight thirteen only. Outside edge
            // of the stave and the return bridge at 777 remain unobstructed.
            var gorge=new BayMesh{surface=FinishID.Stone};
            foreach(int s in sides){
                CloudScarp(gorge,s);
                for(int j=0;j<6;j++){
                    float x=785.5f+j*4.28f;
                    var p=V(x,IncenseHeight(x),-1160);
                    float bend=Sin(.712f*j+.38f*s);
                    Knuckle(gorge,p+V(0,3,s*(16.8f+bend)),V(5.17f,17+3*bend,7.64f),j,stoneBark,.062f);
                    Knuckle(gorge,p+V(-1,13.64f,s*11.68f),V(5.42f,7.41f,5.26f),j+1,stoneBark*.93f,.123f);
                    Knuckle(gorge,p+V(-1,17.4f,s*5.44f),V(5.83f,6.93f,7.84f),j+2,stoneBark,.055f);
                    for(int n=0;n<5;n++){
                        var shelf=p+V(.76f*Sin(n),2.85f*n,s*(9.51f-.51f*n));
                        Knuckle(gorge,shelf,V(4.01f,2.21f,1.89f),n+j,Color.Lerp(stoneBark,slateBark,WindRange(.08f,.69f)));
                        if(n%2==0)Knuckle(orn,shelf+Up(1.88f),V(3.1f,.54f,1.94f),n,lichen*.82f);
                    }
                    if(j==0 || j==5){
                        var start=p+V(j==0?-3:2.5f,6,s*7.4f);
                        FloweringArm(orn,vines,start,V(j==0?-5:6,4.1f,-s*5.2f),7.8f,s,C(0xffebe7));
                        FloweringArm(orn,vines,start+Up(3),V(j==0?-3:5,1.14f,-s*8.7f),8.7f,s*.3f,moon);
                    }
                }
                // Asymmetrical ledges flank the motor court. West edge
                // of the south garden stops beyond the vehicle junction.
                for(int i=0;i<5;i++){
                    float x=(s<0?853:827)+i*14.3f;
                    float r=(i%3==0?11.45f:7.46f);
                    var baseP=V(x,215,-1160+s*(21.6f+6.3f*Sin(i*1.6f+s)));
                    Knuckle(gorge,baseP-Up(3.2f),V(12f,4.13f,5.67f),i,slateBark);
                    var platform=baseP+Up(6.1f+.53f*r+4*Sin(i*1.19f+s));
                    Knuckle(gorge,platform-Up(9.4f),V(12,9.5f,5.9f),3*i,stoneBark);
                    mass.surface=FinishID.Stone;
                    mass.Box(platform-Up(.608f),V(17,1.24f,11.5f),pearl);
                    mass.Box(platform-Up(1.34f),V(15.89f,.66f,10.81f),indigo);
                    if(i%2==0)TeaLodge(platform,1.48f,s<0?0:180,true);
                    else {
                        RidgePine(platform,13.75f+i,i);
                        MountainFlowers(platform+V(2,0,1),2.6f,32);
                    }
                    var toe=baseP+V(0,0,-s*5);
                    var underside=platform+V(0,-.9f,-s*5.76f);
                    HangingMoss(underside,Vector3.forward*(-s),16,18);
                    MountainFlowers(underside+Up(.91f),.57f,13);
                    for(int j=-3;j<=3;j++){
                        var hanger=underside+V(j*2.13f,0,0);
                        float len=WindRange(1.31f,2.91f);
                        mass.Pole(hanger-Up(len),hanger,.29f,.53f,cedar,9);
                        orn.Box(hanger-Up(.56f),V(.83f,.39f,.94f),bronze);
                        mass.Pole(hanger-Up(len),hanger+V(0,-len-1.83f,1.73f*s),.29f,.281f,cedar,9);
                        var seam=toe+V(j*2.29f,2.61f,s*1.21f);
                        Knuckle(gorge,seam,V(1.52f,3.11f+1.47f*Cos(j),1.87f),j,stoneBark,-.19f);
                        Knuckle(orn,seam+Up(1.14f),V(1.68f,.44f,2.07f),j,lichen);
                    }
                    if(i%2==0)RidgePine(toe+V(4,0,0),9+i*1.35f,7+i);
                    GreenBank(toe,2.37f,76);
                    FloweringArm(orn,vines,toe,V(1,5.54f,-s*4.21f),5.11f,i,i%2==0?C(0xffdecd):lichen);
                    MountainFlowers(toe,2.51f,34);
                    if(i%2==0 || s<0 && i==1)continue;
                    var stream=platform+V(-4,.26f,-s*5.47f);
                    mass.Box(stream+V(0,-.18f,s*2.45f),V(2.56f,.37f,5),malachite);
                    Channel(stream,1.26f,platform.y-214.3f,Vector3.forward*(-s));
                    var basin=V(stream.x,215.02f,stream.z-s*1.5f);
                    mass.Pole(basin-Up(.41f),basin+Up(.081f),3.33f,3.69f,malachite,14);
                    Wisp(pools,basin+Up(.091f),Vector3.right*2.34f,Vector3.forward*2.34f,aqua,.95f);
                }
                for(int i=0;i<5;i++){
                    var p=V(828+14*i,215,-1160+10.5f*s);
                    if(s<0 && i<2)continue;
                    var rail=p+V(10,0,0);
                    mass.Box(p+V(5,.61f,0),V(10,.87f,.45f),pearl);
                    orn.Box(p+V(5,1.079f,0),V(10,.096f,.48f),bronze);
                    foreach(var post in new[]{p,rail}){
                        mass.Box(post+Up(.66f),V(.576f,1.32f,.576f),moon);
                        orn.Oval(post+Up(1.472f),Vector3.one*.243f,gold,9,5);
                    }
                }
            }
            gorge.Finish("The flowering gorge • cooling basalt",root,new Material(Resources.Load<Shader>("StriatedCliff")),true);
            EndShelf("Spring terraces • arrival");
            pools.Scenery("Aqueduct • terraces",root,VeilMaterial(3),false,false);
            drops.Scenery("Aqueduct • returning water",root,VeilMaterial(1),false,false);
            mist.Scenery("Aqueduct • cool spray",root,VeilMaterial(0),false,false);
            mist=pools=drops=null;
        }
        static readonly Color stoneBark=C(0x736e72),slateBark=C(0x5f6571);
    }
}
