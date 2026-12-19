using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Leaf ribbons taper to a point. Different wind weights at the crown keep stems anchored.
    static void Blade(BayMesh b,Vector3 from,Vector3 bow,Vector3 to,float width,Color baseColor, Color tip, float wind)
    {
        Vector3 side=Vector3.Cross(to-from,Vector3.up).normalized*width;
        Vector3 normal=Vector3.Cross(side,to-from).normalized;
        if(normal.y<0) normal=-normal;
        int id=b.Point(from,normal,baseColor);
        b.Point(bow-side,normal,Color.Lerp(baseColor,tip,.59f),wind*.52f);
        b.Point(bow+side,normal,Color.Lerp(baseColor,tip,.5f),wind*.52f);
        b.Point(to,normal,tip,wind);
        b.Tri(id,id+1,id+2);b.Tri(id+2,id+1,id+3);
    }

    void Pine(BayMesh b,Vector3 p,float h)
    {
        var trunk=C(0x734730);
        b.Pole(p-Vector3.up*h*.08f,p+Vector3.up*h,h*.074f,h*.018f,trunk,8);
        Color leaves=Color.Lerp(C(0x184f42),C(0x497733),R());
        for(int k=0;k<5;k++)
        {
            float r=(.245f-.029f*k)*h;
            Vector3 at=p+Vector3.up*h*(.45f+.121f*k);
            b.Pole(at,at+Vector3.up*h*.24f,r,r*.17f,leaves*(.95f+.065f*k),9,leaves*1.5f);
            b.Oval(at+Vector3.up*h*.042f,V(r,h*.062f,r),leaves*(.9f+.08f*k),9,4,.16f,.5f);
        }
    }

    void Tree(BayMesh b, Vector3 p,float h,bool palm)
    {
        float r=h*(palm?.042f:.065f);
        Vector3 trunk=V(.55f*Sin(p.x),h*.72f,.45f*Cos(p.z));
        var bark=C(0x81532e);
        Vector3 crown=p+trunk;
        b.Pole(p-Vector3.up*r,crown,r,r*.58f,bark,9,C(0xac7337));
        for (int i=0;i<5;i++)
        {
            Vector3 foot=p+Ring(i*1.2566f)*r*2.75f;
            b.Pole(p+trunk*.27f,foot-Vector3.up*r,.75f*r,.15f*r,C(0x725038),6);
        }
        Block(root,p+trunk*.36f,V(1.5f*r,trunk.y,1.5f*r));
        if(palm)
        {
            for(int i=0;i<13;i++)
            {
                b.Pole(p+trunk*(.06f*i+.2f),p+trunk*(.06f*i+.22f),r*(1.02f-.027f*i),r*(1.0f-.027f*i),C(0xa06a3c),8);
            }
            Fern(b,crown,h*R(.35f,.47f),true);
            return;
        }
        for(int i=0;i<9;i++)
        {
            float angle=i*2.4f;
            Vector3 branch=crown+Ring(angle)*h*(i==8 ? 0:R(.11f,.285f))+Vector3.up*h*(i==8 ? .15f:R(-.07f,.085f));
            b.Pole(crown-trunk*.39f,branch,r*.45f,r*.12f,bark,6);
            Color leaf=Color.Lerp(C(0x298253),C(0x94b637),R());
            b.Oval(branch,V(.223f,.155f,.195f)*h,leaf,9,6,.19f,.64f);
            b.Oval(branch+h*V(.04f,.083f,.017f),V(.17f,.14f,.175f)*h,leaf*1.11f,8,5,.15f,.82f);
        }
    }

    void Fern(BayMesh b,Vector3 p,float size,bool large)
    {
        int count=large?14:9;
        for (int j=0;j<count;j++)
        {
            var dir=Ring(j*2.4f+p.z);
            float rise=j%3==0?.98f:.65f;
            float fall=R(.55f,1.12f);
            Vector3 right=Vector3.Cross(dir,Vector3.up);
            Color shade=Color.Lerp(C(0x296c34),C(0x69a427),R()), light=Color.Lerp(shade,C(0xd1e348),R(.15f,.72f));
            Vector3 At(float t)=>p+size*(dir*t+Vector3.up*t*(rise*1.84f-fall*t*1.65f));
            int n=large?11:6;
            for(int i=0;i<n;i++)
            {
                float t=(float)i/n;
                Vector3 start=At(t),end=At(t+1f/n);
                if(large) b.Pole(start,end,size*.014f*(1-t),size*.012f*(1-t),C(0x9bb73a),4);
                for(int side=-1;side<=1;side+=2)
                {
                    float w=.21f*Sin((t+.03f)*PI)+.045f;
                    Vector3 tip=end+size*(side*right*w+dir*w*.41f-Vector3.up*w*.52f);
                    Blade(b,start,(start+tip)*.5f+Vector3.up*size*.026f,tip,size*.057f,shade,light,t*1.12f);
                }
            }
        }
    }

    void Gardens()
    {
        BayMesh trees=new(),understory=new(),litter=new();
        for(int i=0;i<280;i++)
        {
            float x=R(-66,66),z=R(-66,58);
            Vector3 p=Ground(x,z);
            if(p.y<1.8f || PathDistance(x,z)<3.6f || (Abs(x)<32 && z> -44 && z< -19) || (x>16 && x<43 && z> -12 && z<49)) continue;
            if(Abs(x)<9 && z>-20) continue;
            if(z< -35 || Abs(x)>39)
                Pine(trees,p,R(7,18));
            else Tree(trees,p,R(4,10),R()<.36f);
        }
        // A canopy frames the approach while leaving the center of the trail open.
        Tree(trees,Ground(-6.9f,-12.6f),8.3f,true);
        Tree(trees,Ground(6.9f,-10.7f),6.3f,false);
        Tree(trees,Ground(-10.2f,-5),6.4f,false);
        Tree(trees,Ground(14.8f,-8),7.6f,true);
        for(int i=0;i<13;i++) Tree(trees,Ground(R(-32,-23),R(22,34)),R(8,17),true);
        trees.Finish("Umbrella ferns and conifers",root,paint);

        for(int i=0;i<470;i++)
        {
            float x=R(-45,45),z=R(-54,42);
            Vector3 p=Ground(x,z);
            if(PathDistance(x,z)<1.94f || (Abs(x)<31 && z< -21 && z> -44))continue;
            if (p.y< -1.65f)continue;
            if(p.y>1.3f && R()<.64f) {
                float size=R(.51f,1.55f);
                var tint=Color.Lerp(C(0x34803e),C(0x8cb934),R());
                for (int k=0;k<4;k++)
                    understory.Oval(p+V(R(-.75f,.75f),.22f,R(-.75f,.75f)),V(.62f,R(.43f,.83f),.72f)*size,tint*R(.86f,1.1f),7,4,.12f,.45f);
            }
            else
            {
                float size=p.y<1 ? R(.2f,1.6f):R(.24f,.86f);
                understory.Oval(p,V(1.4f,R(.5f,1.32f),1)*size,Color.Lerp(C(0x716752),C(0xbfa27d),R()),7,4,.23f);
            }
        }
        for(int i=0;i<72;i++)
        {
            float z=R(-22,3),x=Trail(z)+(i%2==0?1:-1)*R(2,11);
            Fern(understory,Ground(x,z),R(.53f,1.25f),false);
        }
        understory.Finish("Cycads, boulders and bushes",root,paint);

        var petalColors=new[]{C(0xffac17),C(0xfffbd0),C(0xff7256),C(0xffdf44)};
        for(int i=0;i<13500;i++)
        {
            float x=i<3600?R(-12,14):R(-45,45),z=i<3600?R(-23,0):R(-51,42);
            Vector3 p=Ground(x,z);
            if (p.y<1.28f) continue;
            if(PathDistance(x,z)<1.41f)
            {
                if(i%14==0) litter.Oval(p,V(.09f,.018f,.062f)*R(.41f,1.74f),C(0xfbd491)*R(.63f,1.12f),5,3,.15f);
                continue;
            }
            if(Abs(x)<30 && z< -21 && z> -43 && i%5!=0) continue;
            Color low=C(0x65982a),high=Color.Lerp(C(0x96c92f),C(0xe3ec65),R());
            float height=R(.12f,.37f);
            for(int k=0;k<4;k++)
            {
                Vector3 dir=Ring(R(0,6.28f)),a=p+dir*.09f-Vector3.up*.038f;
                Blade(litter,a,a+height*(dir*.19f+Vector3.up*.58f),a+height*(dir*.65f+Vector3.up),.042f,low,high,.43f);
            }
            if(i%13!=0) continue;
            Color petals=petalColors[i%4];
            Vector3 head=p+V(.05f,height*1.39f,.04f);
            litter.Pole(p,head,.011f,.008f,C(0x6a8c28),4);
            for(int j=0;j<5;j++)
            {
                Vector3 d=Ring(j*1.2566f);
                Blade(litter,head,head+d*.053f+Vector3.up*.012f,head+d*.09f+Vector3.up*.047f,.042f,petals,petals,0);
            }
            litter.Oval(head+Vector3.up*.02f,V(.039f,.04f,.039f),C(0xffb638),5,3);
        }
        litter.Finish("Windblown grass and wildflowers",root,paint,false,false);
    }
}
