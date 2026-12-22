using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // Small work goes into a separate cast-shadow batch per room. The
        // joinery, prominent silhouettes and all collisions outlive the batch.
        readonly List<Transform> worktops=new();
        Transform watchWheel,watchAnchor,ovenFlame;
        void WorkshopTick(float t,Vector3 foot,float hour)
        {
            foreach(var set in worktops)
            {
                float radius=set.gameObject.activeSelf?39:34;
                bool show=(set.position-foot).sqrMagnitude<radius*radius;
                if(show!=set.gameObject.activeSelf)set.gameObject.SetActive(show);
            }
            if(watchWheel && watchWheel.gameObject.activeInHierarchy)
            {
                // Two impulses a second, with a short locked interval once
                // each pallet catches the next tooth of the escape wheel.
                float beat=t*2;
                float step=Floor(beat)+SmoothStep(0,1,InverseLerp(.36f,.64f,Repeat(beat,1)));
                watchWheel.localRotation=Quaternion.Euler(0,0,-12*step);
                watchAnchor.localRotation=Quaternion.Euler(0,0,9*Cos(PI*beat));
            }
            if(ovenFlame && ovenFlame.gameObject.activeInHierarchy)
                ovenFlame.localScale=V(1,(hour>=4.25f && hour<17?1:.23f)*(.9f+.11f*Sin(t*8)+.06f*Cos(t*17)),1);
        }

        Transform FineWork(BayMesh m,Transform f,string label,Material material=null)
        {
            var set=m.Finish(label,f,material?material:warm);
            set.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
            worktops.Add(set);
            return set;
        }

        // Continuous turned profiles. Radius and height in metres, from
        // underside up the outside, over the rim and back down the inside.
        static void Spin(BayMesh m,Vector3 p,Quaternion q,Color color,int n,
            params (float r,float y)[] sections)
        {
            float length=0;
            for(int i=0;i<sections.Length;i++)
            {
                var (r,y)=sections[i];
                var a=sections[Max(0,i-1)];var b=sections[Min(i+1,sections.Length-1)];
                var slope=new Vector2(b.y-a.y,a.r-b.r).normalized;
                if(i!=0)length+=new Vector2(r-a.r,y-a.y).magnitude;
                for(int j=0;j<=n;j++)
                {
                    float angle=j*(2*PI/n);
                    var d=Ring(angle);
                    int k=m.Point(p+q*(d*r+Up(y)),q*(d*slope.x+Up(slope.y)),color,
                        new Vector2(angle*r,length),q*V(d.z,0,-d.x));
                    if(i>0 && j>0)m.Quad(k-n-2,k-n-1,k,k-1);
                }
            }
        }

        // A continuous bend along a planar centreline. The reference normal
        // also works for non-planar bends as long as it isn't parallel to a run.
        static void Bend(BayMesh m,Vector3 axis,Color color,float r,int n,int sides,
            System.Func<float,Vector3> path)
        {
            var prev=path(0);var curr=prev;
            float length=0;
            for(int i=0;i<=n;i++)
            {
                Vector3 next=i<n?path((i+1f)/n):curr;
                var f=(next-prev).normalized;
                var x=Vector3.Cross(axis,f).normalized;
                var up=Vector3.Cross(f,x);
                length+=(curr-prev).magnitude;
                for(int j=0;j<=sides;j++)
                {
                    float a=(2*PI/sides)*j;
                    var d=Cos(a)*x+Sin(a)*up;
                    int k=m.Point(curr+d*r,d,color,new Vector2(length,r*a),f);
                    if(i>0 && j>0)m.Quad(k-sides-2,k-sides-1,k,k-1);
                }
                prev=curr;curr=next;
            }
        }

        static void Bead(BayMesh m,Vector3 p,Quaternion q,float radius,float wire,Color c,int n=20)
            =>Bend(m,q*Vector3.up,c,wire,n,6,u=>p+q*Ring(2*PI*u)*radius);

        // Milled panel with round-over at both arrises and a planar top.
        // The top is laid out in board space, grain along local X.
        static void Board(BayMesh m,Vector3 p,Quaternion q,float w,float h,float d,float r,Color c)
        {
            r=Min(r,h*.45f,Min(w,d)*.45f);
            float u=w*.5f,v=d*.5f;
            m.Box(p,V(w-2*r,h,d-2*r),c,q);
            // Each row wraps the perimeter, so even the short ends catch light.
            for(int row=0;row<6;row++)
            {
                float a=(row<3?row-2:row-3)*PI/4;
                float y=Mathf.Sign(row-2.5f)*(.5f*h-r)+Sin(a)*r;
                for(int j=0;j<=16;j++)
                {
                    int i=j%16;
                    int corner=i/4;
                    float theta=(corner+(i%4)/3f)*PI*.5f;
                    var dir=Ring(theta);
                    var baseP=V((corner<2?1:-1)*(u-r),y,(corner==0||corner==3?1:-1)*(v-r));
                    var local=baseP+dir*(r*Cos(a));
                    var normal=dir*Cos(a)+Up(Sin(a));
                    bool isEnd=Abs(normal.x)>.785f;
                    var tangent=Vector3.ProjectOnPlane(isEnd?Vector3.forward:Vector3.right,normal).normalized;
                    int k=m.Point(p+q*local,q*normal,c,
                        isEnd?new Vector2(local.z,local.y):new Vector2(local.x,local.z+local.y),q*tangent);
                    if(j!=0 && row!=0)m.Quad(k-18,k-17,k,k-1);
                }
            }
        }

        static readonly Color porcelain=C(0xfff3dc), biscuit=C(0xe4c195), earl=C(0x184f60), bentOak=C(0x613525),
            brassLip=C(0xd8a756), brassBase=C(0x906233), ribbon=C(0x984335);

        static void Cup(BayMesh m,Vector3 p,bool repaired=false)
            =>TeaService(m,p,Quaternion.identity,repaired,true);

        static void TeaService(BayMesh m,Vector3 p,Quaternion q,bool repaired,bool fine)
        {
            var old=m.surface;
            Vector3 P(float x,float y,float z=0)=>p+q*V(x,y,z);
            int n=fine?28:14;
            m.surface=FinishID.Porcelain;
            Spin(m,p,q,porcelain,n,(.034f,.001f),(.061f,.001f),(.09f,.006f),(.117f,.018f),(.118f,.021f),
                (.115f,.023f),(.088f,.013f),(.062f,.008f),(.012f,.008f));
            Spin(m,p,q,biscuit,n,(.028f,.008f),(.035f,.008f),(.036f,.014f),(.03f,.017f));
            Spin(m,p,q,porcelain,n,(.03f,.013f),(.041f,.017f),(.052f,.026f),(.059f,.041f),(.064f,.068f),
                (.065f,.092f),(.067f,.105f),(.065f,.107f),(.062f,.106f),(.0605f,.088f),(.057f,.045f),(.045f,.028f));
            Spin(m,p,q,earl,n,(.0651f,.088f),(.06543f,.0945f));
            Spin(m,p,q,earl,n,(.109f,.0215f),(.105f,.0201f));
            Vector3 Handle(float t)=>P(.061f+.0395f*Sin(PI*t)-.008f*t,.067f+.028f*Cos(PI*t)+.004f*Sin(PI*t));
            Bend(m,q*Vector3.forward,porcelain,.006f,fine?16:10,fine?8:5,Handle);
            // A dark meniscus makes the inside of the bowl apparent from above.
            m.Pole(P(0,.083f),P(0,.086f),.06f,.061f,C(0x401d11),n);
            Spin(m,p,q,C(0x975426),n,(.061f,.0869f),(.056f,.0863f));
            if(fine)
            {
                m.surface=FinishID.Brass;
                Spin(m,p,q,brassLip,n,(.0666f,.1015f),(.0674f,.104f));
                Spin(m,p,q,brassLip,n,(.06476f,.082f),(.065f,.084f));
                for(int i=0;i<12;i++)
                {
                    var radial=q*Ring(PI*(i+.5f)/6);
                    m.Oval(p+radial*.0646f+Up(.074f),V(.002f,.0038f,.002f),brassLip,5,3);
                }
                if(repaired)
                {
                    Bend(m,q*Vector3.forward,brassLip,.0065f,3,10,t=>Handle(.17f+.08f*t));
                    Bend(m,q*Vector3.forward,brassLip,.0065f,3,10,t=>Handle(.74f+.074f*t));
                    m.Oval(Handle(.21f),V(.0074f,.0073f,.0074f),brassBase,10,6);
                }
                m.surface=FinishID.Porcelain;
                Bend(m,Vector3.up,C(0xd9944e),.0015f,12,4,t=>p+Up(.0868f)+Ring(2+t*2.4f)*(.05f+.003f*Sin(t*5)));
                for(int i=0;i<12;i++){
                    float a=i*2.3999f,r=.056f-.004f*Cos(i*8.172f);
                    var dot=p+Up(.0863f)+q*Ring(a)*r;
                    m.Oval(dot,V(.0024f,.00072f,.0017f),C(0xbc7845),5,3);
                }
                // Rest a spoon on the free side of the saucer.
                m.surface=FinishID.Iron;
                var silver=C(0xc9d7da);
                Bend(m,q*Vector3.right,silver,.0036f,6,6,t=>P(-.078f-.007f*t,.016f+.018f*t*t,.019f-.148f*t));
                m.Oval(P(-.085f,.033f,-.128f),V(.009f,.003f,.011f),silver,10,5);
                var spoon=q*Quaternion.Euler(-7,0,0);
                for(int row=0;row<3;row++)
                for(int i=0;i<=14;i++)
                {
                    var dir=Ring(i*PI/7);float scale=.5f*row;
                    var point=V(dir.x*.0145f*scale,scale*scale*.006f,dir.z*.022f*scale);
                    int k=m.Point(P(-.078f,.015f,.038f)+spoon*point,spoon*(Vector3.up-dir*scale*.52f).normalized,silver);
                    if(i>0 && row>0)m.Quad(k-16,k-1,k,k-15);
                }
            }
            m.surface=old;
        }
    }
}
