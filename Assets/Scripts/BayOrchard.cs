using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    readonly Transform[] skates=new Transform[7];
    readonly Transform[,] fins=new Transform[7,2];
    Transform heartbeat;
    public static Vector3 CapDoor(int home)=>CapOrigin(home)+CapTurn(home)*V(0,0,4.8f);
    static Vector3 CapOrigin(int i)=>V(453+(i%2==0?-1:1)*(14+3*Sin(4*i)),12,-856+i/2*18+i%2*4);
    static Quaternion CapTurn(int i)=>Yaw(i%2==0?119:-127);

    public void GrowOrchard(Material bio)
    {
        var bark=new BayMesh();var crown=new BayMesh();var lights=new BayMesh();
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
                    var c=Color.Lerp(C(0x087976),C(0x764897),.5f+.5f*Sin(i+k*.83f));
                    crown.Oval(canopy,V(12,5.8f,11),c,10,5,.32f,.8f);
                    for(int q=0;q<4;q++)
                    {
                        var v=canopy+Ring(q*1.57f)*7;
                        var strand=v+V(1,-6-15*Abs(Sin(q*2+i+k)),.28f);
                        crown.Pole(v,strand,.18f,.05f,c,4);
                        lights.Oval(strand,V(.21f,.68f,.21f),q%2==0?moon:C(0xff8ad0),5,4);
                    }
                }
            }
        }
        bark.Finish("Hollow mother • twisted heartwood",root,paint,true);
        crown.Finish("Bell orchids",root,paint,false,false);
        lights.Finish("The root pulse",root,bio,false,false);

        for(int i=0;i<6;i++)CapHouse(i,bio);
        var path=new BayMesh();var gleam=new BayMesh();
        for(int j=0;j<71;j++)
        {
            float z=-879+j*1.05f,x=453+1.11f*Sin(j*.21f);
            for(int i=-1;i<=1;i++)
            {
                Vector3 p=V(x+1.09f*i,12.033f,z);
                path.Oval(p,V(.88f,.055f,.78f),Color.Lerp(C(0xa88064),C(0xffd79d),R()),8,3,.15f);
            }
            if(j%6!=0)continue;
            int s=j%12==0?-1:1;
            var post=V(x+4.12f*s,12,z);
            path.Pole(post,post+V(0,2.8f,0),.12f,.08f,mahogany,7);
            var lamp=post+V(-.43f*s,2.45f,0);
            path.Pole(post+V(0,2.8f,0),lamp+V(0,.46f,0),.07f,.09f,plum,6);
            path.Oval(lamp,V(.28f,.45f,.28f),C(0xffb74f),10,6);
            gleam.Oval(lamp,V(.287f,.456f,.287f),C(0xffb335),10,6);
            Block(root,post+Vector3.up*1.4f,V(.24f,2.8f,.24f));
        }
        for(int i=0;i<730;i++)
        {
            var p=V(453+(i%2==0?1:-1)*R(4,40),12,R(-885,-767));
            bool house=false;
            for(int j=0;j<6;j++)house|=(CapOrigin(j)-p).sqrMagnitude<32;
            if(house)continue;
            var tip=p+V(.14f,R(.31f,1.43f),.15f);
            path.Pole(p,tip,.04f,.015f,C(0x418e7e),4);
            for(int j=0;j<4;j++)
                gleam.Pole(tip,tip+Ring(j*1.57f)*.24f+V(0,.23f,0),.069f,.011f,j%2==0?moon:C(0xff79ad),4);
        }
        path.Finish("Mended shells and lamps",root,paint);
        gleam.Finish("Lantern pollen",root,bio,false,false);
        var ring=new BayMesh();
        for(int i=0;i<25;i++)
        {
            var p=V(453,17,-792)+Ring(i*.25133f)*6;
            ring.Pole(p,p+V(0,5+4*Sin(8*i),0),.13f,.012f,C(0x3dffc3),5);
        }
        heartbeat=ring.Finish("Breath restored",root,bio,false,false);
        for(int i=0;i<skates.Length;i++)MakeSkate(i,bio);
    }

    void CapHouse(int id,Material bio)
    {
        Vector3 p=CapOrigin(id);
        var turn=CapTurn(id);
        Vector3 At(float x,float y,float z)=>p+turn*V(x,y,z);
        var m=new BayMesh();var roof=new BayMesh();var lamps=new BayMesh();
        var wood=C(0x753d36);var wall=C(0xffdda4);var trim=C(0x254c54);
        Color cap=C((new[]{0xd63544,0x028eac,0xdd7037,0x7652a6,0xeb576a,0x18837e})[id]);
        // Small walk-in kitchen, dyer's house and lamp workshop. The arched
        // front opening is deliberately omitted from the wall collider mesh.
        for(int j=0;j<20;j++)
        {
            var yaw=turn*Yaw(j*18);
            var d=yaw*Vector3.forward;
            var a=p+d*4.6f;
            if(j==0 || j==1 || j==19)
            {
                m.Box(a+V(0,3.84f,0),V(1.57f,1.51f,.47f),wall,yaw);
                if(j!=0)m.Box(a+V(0,1.54f,0)+yaw*V(j==1?.51f:-.51f,0,0),V(.53f,3.13f,.62f),wood,yaw);
                continue;
            }
            m.Box(a+V(0,2.32f,0),V(1.55f,4.64f,.45f),Color.Lerp(wall,C(0xffedbd),j%2*.32f),yaw);
            m.Box(a+V(0,.32f,0),V(1.57f,.65f,.64f),wood,yaw);
            if(j%3!=0)continue;
            var at=a+V(0,2.22f,0);
            m.Pole(at-d*.32f,at+d*.38f,.84f,.84f,trim,16);
            m.Pole(at-d*.34f,at+d*.4f,.68f,.68f,C(0xffb74d),16);
            lamps.Pole(at-d*.36f,at+d*.41f,.64f,.64f,C(0xffac2c),16);
            m.Box(at,V(.1f,1.42f,.96f),wood,yaw);
            m.Box(at,V(1.48f,.1f,.96f),wood,yaw);
        }
        var top=p+V(0,4.86f,0);
        m.Pole(p-V(0,.12f,0),p+V(0,.055f,0),4.6f,4.6f,C(0xab7043),20);
        roof.Oval(top,V(6.9f,.85f,6.8f),wall,24,8,.055f);
        roof.Oval(top+V(.25f,.99f,0),V(7.38f,2.54f,7.24f),cap,29,10,.054f);
        for(int i=0;i<23;i++)
        {
            float a=i*2.39996f,b=.08f+1.41f*(i+1)/24;
            var spot=top+V(.25f,1+2.53f*Cos(b),0)+Ring(a)*(7.18f*Sin(b));
            roof.Oval(spot,V(.55f,.39f,.55f)*(.61f+.42f*Sin(a)+.28f),C(0xffe5b3),8,5);
        }
        for(int j=0;j<18;j++)
        {
            var at=top+Ring(j*.349f)*6.42f-V(0,.38f,0);
            lamps.Oval(at,V(.1f,.17f,.1f),C(0xffce69),6,4);
            m.Pole(at,at-V(0,.18f,0),.12f,.15f,cap,6);
        }
        for(int j=0;j<12;j++)
        {
            float a=j*PI/12,b=(j+1)*PI/12;
            m.Pole(At(1.66f*Cos(a),2.34f+1.37f*Sin(a),4.39f),At(1.66f*Cos(b),2.34f+1.37f*Sin(b),4.39f),.17f,.17f,trim,7);
        }
        for(int s=-1;s<=1;s+=2)
        {
            m.Pole(At(1.66f*s,0,4.39f),At(1.66f*s,2.36f,4.39f),.17f,.17f,trim);
            m.Pole(At(2.26f*s,0,4.51f),At(2.26f*s,.72f,4.51f),.36f,.52f,trim,10);
            for(int j=0;j<8;j++)
            {
                var f=At(2.26f*s,.7f,4.51f)+Ring(j*2.4f)*.22f;
                var v=f+Ring(j*2.4f)*.26f+Vector3.up*R(.41f,.9f);
                m.Pole(f,v,.042f,.02f,C(0x358349),5);
                roof.Oval(v,Vector3.one*.17f,j%2==0?cap:C(0xffd865),7,4);
            }
        }
        var table=At(0,.93f,-1.98f);
        m.Pole(table-V(0,.92f,0),table,.42f,.22f,wood,10);
        m.Pole(table,table+V(0,.14f,0),1.48f,1.5f,trim,16);
        for(int i=0;i<8;i++)
        {
            var pot=table+Ring(i*.7854f)*.89f+V(0,.15f,0);
            float h=id%3==0?.23f:.41f+.22f*Sin(i*2);
            m.Pole(pot,pot+V(0,h,0),.15f,.22f,i%2==0?wall:cap,9);
            if(id%3==1)lamps.Oval(pot+V(0,h+.09f,0),Vector3.one*.19f,C(0xff882a),8,4);
        }
        for(int i=0;i<3;i++)
        {
            var a=At(-3.27f,.73f+i*.63f,0);
            m.Box(a,V(.67f,.12f,3.22f),wood,turn);
            for(int j=0;j<7;j++)m.Box(a+turn*V(0,.24f,.39f*(j-3)),V(.44f,.41f,.27f),j%2==0?cap:trim,turn);
        }
        m.Box(At(2.91f,.38f,-.46f),V(1.34f,.72f,2.93f),wood,turn);
        roof.Oval(At(2.91f,.86f,-.46f),V(.73f,.31f,1.48f),cap);
        roof.Oval(At(2.91f,1.09f,-1.36f),V(.61f,.24f,.42f),wall);
        for(int j=0;j<10;j++)
        {
            var at=Vector3.Lerp(CapDoor(id),V(453,12,CapDoor(id).z-1),j/10f);
            roof.Oval(at,V(1.28f,.064f,.85f),C(0xe7ae72),8,4,.1f);
        }
        m.Finish("Vent house • interior",root,paint,true);
        roof.Finish("Dappled cap",root,paint,true);
        lamps.Finish("Kitchen windows",root,bio,false,false);
    }

    void MakeSkate(int i,Material bio)
    {
        var animal=new BayMesh();
        Color c=i%2==0?C(0x175582):C(0x98265f);
        animal.Oval(Vector3.zero,V(.47f,.39f,1.28f),c,10,6);
        animal.Pole(V(0,0,-.68f),V(0,.29f,-3.7f),.29f,.047f,c,7);
        for(int s=-1;s<=1;s+=2)animal.Oval(V(.26f*s,.17f,.86f),V(.125f,.127f,.16f),C(0xffda54),7,4);
        skates[i]=animal.Finish("Ribbon kite",root,paint);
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
            float a=time*(.15f+i*.007f)+i*2.4f;
            float size=i==0?.28f:i*.93f;
            var p=i==0?V(453+3*Cos(a*3),13.75f+.66f*Sin(a*6),-843+12*Sin(a*2)):
                V(450+108*Cos(a),39+i*12+8*Sin(2*a),-765+102*Sin(a));
            var d=i==0?V(-9*Sin(a*3),3.96f*Cos(a*6),24*Cos(2*a)):V(-108*Sin(a),16*Cos(2*a),102*Cos(a));
            skates[i].SetPositionAndRotation(p,Quaternion.LookRotation(d));
            skates[i].localScale=Vector3.one*size;
            for(int j=0;j<2;j++)fins[i,j].localRotation=Quaternion.Euler(0,0,(j==0?1:-1)*35*Sin(time*(i==0?8:1.4f)+i));
        }
        Shader.SetGlobalVector("_WingAt",skates[0].position);
    }
}
