using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    readonly System.Collections.Generic.List<(Vector3 stem,Vector3 bud,Color tint)> heartBuds=new();
    readonly Transform[] skates=new Transform[7];
    readonly Transform[,] fins=new Transform[7,2];
    Transform heartbeat;
    public static Vector3 CapDoor(int home)=>CapOrigin(home)+CapTurn(home)*V(0,0,4.8f);
    static Vector3 CapOrigin(int i)=>V(453+(i%2==0?-1:1)*(14+3*Sin(4*i)),12,-856+i/2*18+i%2*4);
    static Quaternion CapTurn(int i)=>Yaw(i%2==0?119:-127);

    public void GrowOrchard(Material bio)
    {
        var bark=new BayMesh{surface=FinishID.Oak};var crown=new BayMesh{surface=FinishID.Leaf};var lights=new BayMesh();
        var mahogany=C(0x54223c);var plum=C(0x933568);var moon=C(0x59fff9);
        var basePoint=V(453,11,-733);
        // Multiple strands twine around a hollow column. Buttress roots
        // descend from the trunk all the way into the neighbouring forest.
        for(int i=0;i<13;i++)
        {
            float a=2*PI*i/13;
            float spread=26+19*Sin(3*a);
            Vector3 Whorl(float u)=>basePoint+V(0,108*u,0)+Ring(a+u*2.2f)*(8+spread*Pow(u,4)+14*Pow(1-u,8));
            for(int j=0;j<18;j++)
            {
                float t=j/18f;
                Vector3 start=Whorl(t),end=Whorl(t+1/18f);
                var col=Color.Lerp(mahogany,plum,.42f+.36f*Sin(7*a+4*t));
                float r=5.3f-3.87f*t;
                bark.Pole(start,end,r,r-.13f,col,8);
                var side=Ring(a+t*2.2f);
                lights.Pole(start+side*r,end+Ring(a+(t+1/18f)*2.2f)*(r-.16f),.23f,.17f,moon,5);
            }
            var foot=Whorl(0);
            for(int k=0;k<7;k++)
            {
                float t=(k+1)/7f;
                var next=basePoint+Ring(a+.52f*Sin(3*t))*(22+30*t)+V(0,5*Sin(t*6),0);
                bark.Pole(foot,next,3.7f-3*t,3.21f-3*t,mahogany,7);
                foot=next;
            }
            for(int j=0;j<4;j++)
            {
                var p=Whorl(.51f+j*.105f);
                Vector3 at=p+Ring(a+j*.82f)*(24+10*Cos(a*4+j))+V(0,4+j*4,0);
                bark.Pole(p,at,3.48f,1.05f,plum,7);
                for(int k=0;k<7;k++)
                {
                    var canopy=at+Ring(k*2.4f)*8+V(0,3*Sin(k),0);
                    var c=Color.Lerp(C(0x277355),C(0xa86285),.45f+.45f*Sin(i+k*.83f));
                    heartBuds.Add((at,canopy,c));
                    for(int q=0;q<2;q++)
                    {
                        var v=canopy+Ring(q*2.46f)*2.1f;
                        var strand=v+V(1,-6-15*Abs(Sin(q*2+i+k)),.28f);
                        crown.Pole(v,strand,.18f,.05f,c,4);
                        lights.Oval(strand,V(.21f,.68f,.21f),q%2==0?moon:C(0xff8ad0),5,4);
                    }
                }
            }
        }
        bark.Finish("Hollow mother • twisted heartwood",root,OrchardPaint,true);
        crown.Scenery("Bell orchid pendants",root,OrchardPaint,false,false);
        lights.Finish("The root pulse",root,bio,false,false);

        var ring=new BayMesh();
        for(int i=0;i<25;i++)
        {
            var p=V(453,17,-792)+Ring(i*.25133f)*6;
            ring.Pole(p,p+V(0,5+4*Sin(8*i),0),.13f,.012f,C(0x3dffc3),5);
        }
        heartbeat=ring.Finish("Breath restored",root,bio,false,false);
        MakeSkate(0,bio);MakeSkate(6,bio);
        glade=new CanopyWalk(this,bio);
    }

    void MakeSkate(int i,Material bio)
    {
        var animal=new BayMesh();
        Color c=i%2==0?C(0x175582):C(0x98265f);
        animal.Oval(Vector3.zero,V(.47f,.39f,1.28f),c,10,6);
        animal.Pole(V(0,0,-.68f),V(0,.29f,-3.7f),.29f,.047f,c,7);
        for(int s=-1;s<=1;s+=2)animal.Oval(V(.26f*s,.17f,.86f),V(.125f,.127f,.16f),C(0xffda54),7,4);
        skates[i]=animal.Finish("Ribbon kite",root,paint);
        LivingBody.Attach(skates[i],Vector3.zero,.355f,1.84f,0,true,true);
        for(int j=0;j<2;j++)
        {
            int s=2*j-1;
            var wing=new BayMesh();
            for(int k=0;k<12;k++)
            {
                float d=3.44f-k*.19f;
                wing.Pole(V(0,0,1-k*.155f),V(s*d,.41f,-k*.24f),.22f,.027f,
                    Color.Lerp(C(0x0ac3c0),C(0xff7aa7),k/12f),5);
            }
            fins[i,j]=wing.Finish("Ribbon fan",skates[i],bio,false,false);
        }
    }

    public void OrchardTick(float time,bool healthy)
    {
        if(heartbeat.gameObject.activeSelf!=healthy)heartbeat.gameObject.SetActive(healthy);
        for(int i=0;i<skates.Length;i++)
        {
            if(i>0 && i<6)continue;
            float a=time*(.15f+i*.007f)+i*2.4f;
            float size=i==0?.28f:i*.93f;
            var p=i==0?V(453+3*Cos(a*3),13.75f+.66f*Sin(a*6),-843+12*Sin(a*2)):
                V(450+108*Cos(a),39+i*12+8*Sin(2*a),-765+102*Sin(a));
            var d=i==0?V(-9*Sin(a*3),3.96f*Cos(a*6),24*Cos(2*a)):V(-108*Sin(a),16*Cos(2*a),102*Cos(a));
            skates[i].SetPositionAndRotation(p,Quaternion.LookRotation(d));
            skates[i].localScale=Vector3.one*size;
            for(int j=0;j<2;j++)fins[i,j].localRotation=Quaternion.Euler(0,0,(j==0?1:-1)*35*Sin(time*(i==0?8:1.4f)+i));
        }
        glade.Tick(time,healthy);
        Shader.SetGlobalVector("_WingAt",skates[0].position);
    }
}
