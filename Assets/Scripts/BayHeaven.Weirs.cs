using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Excavate only the two valleys. The highway grading still runs last and
    // the entire original pilgrimage remains climbable independently.
    static float SkyValleys(float x,float z,float h)
    {
        if(x<525 || x>1360 || z< -1720 || z> -866)return h;
        if(x<870 && z> -1170)
            h=Lerp(h,Min(h,52+PerlinNoise(x*.017f,z*.014f)*38),Patch(x,z,607,815,-1148,-988,62));
        if(x>900 && z< -1306)
            h=Lerp(h,Min(h,93+PerlinNoise(x*.019f,z*.021f)*52),Patch(x,z,991,1245,-1572,-1390,82));
        return h;
    }

    sealed partial class DistantRealms
    {
        // Here coordinates are in Neral metres, independent of the palace frame.
        readonly System.Random skySeed=new(155193);
        float WindRange(float a,float b)=>Lerp(a,b,(float)skySeed.NextDouble());
        Material chisel;
        readonly Color cedar=C(0x694234), tea=C(0xb16943), indigo=C(0x233943), vellum=C(0xffdfaf),
            lichen=C(0x689054), bronze=C(0xdea352), cherry=C(0xac2922), straw=C(0xdeb777);
        BayMesh mass,orn,vines,mist,drops,pools;
        void NewShelf()
        {
            mass=new BayMesh{surface=FinishID.Stone};
            orn=new BayMesh{surface=FinishID.Oak};
            vines=new BayMesh{surface=FinishID.Leaf};
        }
        void EndShelf(string label)
        {
            mass.Scenery(label,root,chisel,true);
            orn.Scenery(label+" • joinery",root,chisel);
            vines.Scenery(label+" • new growth",root,chisel,false,true).gameObject.layer=6;
        }
        void GreenBank(Vector3 centre,float range,int count,float step=0)
        {
            for(int j=0;j<count;j++)
            {
                var p=centre+Ring(j*2.39996f)*WindRange(.13f*range,range);
                if(step>0 && (Abs(centre.x-p.x)<step || Abs(centre.z-p.z)<step))continue;
                Color blade=Color.Lerp(C(0x376954),C(0xe0ce6f),WindRange(0,.95f));
                float h=WindRange(.15f,.51f);
                for(int k=0;k<5;k++)
                {
                    var d=Ring(j*.63f+k*2.3f);
                    var r=Vector3.Cross(Vector3.up,d)*h*.048f;
                    var a=p+d*h*.17f;
                    var b=a+Up(.69f*h)+d*.052f;
                    int i=vines.Point(a-r,Vector3.up,blade*.37f);
                    vines.Point(a+r,Vector3.up,blade*.46f);
                    vines.Point(b+r,Vector3.up,blade,.3f);
                    vines.Point(b-r,Vector3.up,blade,.3f);
                    vines.Point(b+d*.118f+Up(.27f*h),Vector3.up,blade*1.18f,.72f);
                    vines.Quad(i,i+1,i+2,i+3);vines.Tri(i+3,i+2,i+4);
                }
                if(j%4!=0)continue;
                var top=p+Up(h*1.36f);
                vines.Pole(p,top,.007f,.004f,lichen,4);
                Color petal=j%12==0?C(0xff754c):j%12==4?C(0xfac337):moon;
                for(int k=0;k<6;k++)
                {
                    var r=Ring(k*PI/3+.271f*j);
                    var tangent=Vector3.Cross(Vector3.up,r);
                    var tip=top+r*.071f+Up(.037f);
                    vines.Face(top,tip+tangent*.022f,tip+r*.018f+Up(.02f),tip-tangent*.022f,petal);
                }
                vines.Oval(top+Up(.017f),Vector3.one*.024f,gold,6,3);
            }
        }
        // Crooked trunks carry layered boughs. The flattened, torn sprays
        // create the gaps in the silhouette where the bright clouds show.
        void RidgePine(Vector3 p,float h,int seed)
        {
            Vector3 Trunk(float f)=>p+V(.084f*Sin(f*6+seed)*f,f,.19f*f)*h;
            for(int j=0;j<6;j++)mass.Pole(Trunk(j/6f),Trunk((j+1)/6f),h*(7-j)*.0049f,h*(6-j)*.0049f,cedar,7);
            for(int i=0;i<9;i++)
            {
                float u=.34f+i*.074f;
                var p0=Trunk(u);
                var d=Ring(i*2.4f+seed);
                float w=h*(1.14f-u)*.4f;
                var elbow=p0+d*w*.62f+Up(.031f*h);
                var tip=p0+d*w+Up(.108f*h);
                orn.Pole(p0,elbow,.021f*h,.014f*h,cedar,6);
                orn.Pole(elbow,tip,.014f*h,.002f*h,cedar,6);
                for(int j=-1;j<=1;j++)
                {
                    var pin=tip+Vector3.Cross(Vector3.up,d)*w*.29f*j-d*w*.26f*Abs(j);
                    var hue=Color.Lerp(C(0x103e38),C(0x779443),WindRange(.04f,.73f));
                    float radius=h*WindRange(.07f,.104f);
                    orn.Oval(pin,V(1.43f,.54f,1.21f)*radius,hue,8,4,.27f,.34f);
                    for(int k=0;k<10;k++){
                        var dir=Ring(k*2.4f);
                        var a=pin+dir*radius*.61f;
                        var b=pin+dir*radius*1.6f+Up(radius*WindRange(-.11f,.37f));
                        var cross=Vector3.Cross(dir,Vector3.up)*radius*.28f;
                        vines.Face(a-cross,b+cross*.21f,b-cross*.21f,a+cross,hue*1.18f);
                    }
                }
            }
        }

        void TableRock(Vector3 o,float radius,Color turf)
        {
            const int n=44;
            float[] r={.025f,.36f,.57f,.73f,.85f,1.03f,1,.986f};
            float[] y={-1.66f,-1.33f,-1.06f,-.64f,-.35f,-.13f,-.045f,0};
            var crag=C(0x445368);var chalk=C(0x928679);
            mass.surface=FinishID.Stone;
            Vector3 Edge(int j,int k)
            {
                float a=2*PI*j/n;
                var ray=Ring(a);
                float l=.983f+.033f*Sin(7*a)+.029f*Cos(11*a)+.071f*Sin(3*a+o.z);
                return o+(ray*(l*r[k]*(1+.065f*Cos(21*a+k*.37f)))+Up(y[k]+(k==7?0:.022f*Sin(15*a+k))))*radius;
            }
            for(int j=0;j<n;j++)
            {
                for(int k=1;k<8;k++)
                    mass.Face(Edge(j,k-1),Edge(j+1,k-1),Edge(j+1,k),Edge(j,k),
                        k==7?turf*.71f:Color.Lerp(crag,chalk,WindRange(.09f,.82f)));
                var a=Edge(j,7);var b=Edge(j+1,7);
                int i=mass.Point(o,Vector3.up,turf);
                mass.Point(a,Vector3.up,turf*.82f);
                mass.Point(b,Vector3.up,turf*.82f);
                mass.Tri(i,i+1,i+2);
                RoofTriangle(mass,o-Up(radius*1.71f),Edge(j+1,0),Edge(j,0),crag);
                if(j%3==2)continue;
                var mid=Vector3.Lerp(a,b,.44f)-Up(radius*.056f);
                var dim=V(.066f,.043f,.069f)*radius;
                orn.Oval(mid,dim,lichen,7,4,.22f,.18f);
                for(int l=0;l<4;l++)
                {
                    var start=mid+Ring(l*1.57f)*radius*.046f;
                    var end=start-Up(radius*WindRange(.069f,.56f));
                    orn.Pole(start,end,.008f*radius,.007f,lichen*.67f,4);
                }
            }
            // Bronze clevis, reed screens and ceramic water weights.
            var stem=o-Up(radius*1.61f);
            orn.surface=FinishID.Brass;
            orn.Pole(stem,stem-Up(4),.27f*radius,1.04f,bronze,18);
            for(int j=0;j<5;j++)
            {
                var p=stem-Up(4+j*1.12f);
                orn.Pole(p,p-Up(1.14f),1.46f-j*.18f,.7f-j*.15f,j%2==0?gold:malachite,10);
            }
            orn.surface=FinishID.Oak;
        }

        // The rope and handrails follow the same sag as the floor. One
        // manifold bed, with visible boards laid directly on the curve.
        void RopeSpan(Vector3 a,Vector3 b,float half,float sag,float flatA=0,float flatB=0)
        {
            var axis=Vector3.ProjectOnPlane(b-a,Vector3.up).normalized;
            var edge=Vector3.Cross(Vector3.up,axis);
            // The last boards rest on the entire irregular rim. Otherwise a
            // rising deck disappears into the island several metres early.
            float length=Vector3.ProjectOnPlane(b-a,Vector3.up).magnitude;
            Vector3 Pos(float u)
            {
                float t=Clamp01((length*u-flatA)/(length-flatA-flatB));
                return Vector3.Lerp(a,b,u)+Up((b.y-a.y)*(t-u)-4*sag*t*(1-t));
            }
            mass.surface=orn.surface=FinishID.Oak;
            float len=Vector3.Distance(a,b);
            int n=CeilToInt(len/.365f);
            for(int j=0;j<n;j++)
            {
                var p=Pos(j/(float)n);
                var q=Pos((j+1f)/n);
                var rotation=Quaternion.LookRotation(q-p);
                float size=half+WindRange(.086f,.15f);
                orn.Box((p+q)*.5f-Up(.049f),V(2*size,.102f,(q-p).magnitude-.009f),
                    Color.Lerp(cedar,straw,WindRange(.19f,.68f)),rotation);
                if(j%4==0)
                foreach(var s in sides)
                {
                    var bolt=(p+q)*.5f+edge*((half-.1f)*s);
                    orn.Pole(bolt,bolt+Up(.026f),.049f,.046f,indigo,6);
                }
            }
            int slabs=CeilToInt(len/2.43f);
            var bed=new BayMesh();
            int previous=0;
            for(int j=0;j<=slabs;j++)
            {
                var p=Pos(j/(float)slabs);
                bed.Point(p-edge*half,Vector3.up,cedar);
                int i=bed.Point(p+edge*half,Vector3.up,cedar);
                // Each railing also appends vertices. Address the previous
                // pair explicitly so no floor triangle joins a rail.
                if(j>0)bed.Quad(previous-1,i-1,i,previous);
                previous=i;
                if(j==0)continue;
                var q=Pos((j-1f)/slabs);
                foreach(var s in sides)
                {
                    var r=p+s*edge*half;
                    var t=q+s*edge*half;
                    // Inward side of the net catches a person but not the camera.
                    if(s==1)bed.Face(t,r,r+Up(1.08f),t+Up(1.08f),tea);
                    else bed.Face(r,t,t+Up(1.08f),r+Up(1.08f),tea);
                    orn.Pole(r-Up(.15f),t-Up(.15f),.112f,.112f,cedar,8);
                    orn.Pole(r+Up(1.04f),t+Up(1.04f),.059f,.059f,straw,7);
                    orn.Pole(r+Up(.19f),t+Up(1.02f),.022f,.022f,tea,4);
                    orn.Pole(t+Up(.19f),r+Up(1.02f),.022f,.022f,tea,4);
                    void Picket(Vector3 h){
                        orn.Pole(h-Up(.24f),h+Up(1.31f),.092f,.081f,cedar,7);
                        orn.Pole(h+Up(1.16f),h+Up(1.28f),.091f,.091f,bronze,7);
                        for(int k=0;k<3;k++)orn.Pole(h+Up(k*.06f+.92f),h+Up(k*.06f+.976f),.102f,.102f,straw,7);
                    }
                    BridgeOfferings(r,edge*s,j,j==slabs);
                    if(j==1)BridgeOfferings(t,edge*s,0,true);
                    Picket(r);
                    if(j==1)Picket(t);
                }
            }
            var shell=bed.Scenery("Braided rail • continuous deck",root,paint,true,false);
            shell.gameObject.layer=TerrainLayer;
            shell.GetComponent<MeshRenderer>().enabled=false;
        }

        void Channel(Vector3 p,float breadth,float drop,Vector3 d,bool feed=true)
        {
            var across=Vector3.Cross(Vector3.up,d)*breadth;
            if(feed)Wisp(pools,p-d*2.43f+Up(.065f),d*2.43f,across,aqua,.81f);
            Vector3 At(float u)=>p+d*(u*drop*.136f)+Up(.065f-drop*u*u);
            for(int k=0;k<=20;k++)
            {
                var u=k/20f;
                var a=At(u);
                var w=across*(1+.21f*u);
                drops.Point(a-w,V(-1,u,0),C(0x78ebde),.86f);
                int j=drops.Point(a+w,V(1,u,0),C(0xe1ffff),.9f);
                if(k>0)drops.Quad(j-3,j-2,j,j-1);
            }
            for(int k=0;k<7;k++){
                var a=At(.864f+.019f*k);
                Wisp(mist,a+Ring(2.4f*k)*breadth*.64f,across*1.9f,Up(1.36f*breadth),snow,.186f);
            }
        }
    }
}
