using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    Transform vaneSpindle,upstream,etched,thaw,clockFold;
    readonly Transform[] drifters=new Transform[14];
    void MakeTraces()
    {
        var jade=C(0x126e70);var brass=C(0xedb967);var surf=C(0x82efed);
        var rock=new BayMesh();var detail=new BayMesh();
        // Two basins share a channel. The glow follows the direction of the arrow.
        for(int s=-1;s<=1;s+=2)
        {
            rock.Pole(V(s*1.23f,-.05f,0),V(s*1.23f,3.69f,0),.21f,.135f,jade,10);
            for(int k=0;k<5;k++)
            {
                var a=V(1.23f*s,k*.75f+.17f,0);
                rock.Pole(a,a+Vector3.up*.102f,.26f,.26f,brass,12);
            }
            var b=V(0,1.89f+s*1.68f,0);
            rock.Pole(b,b-Vector3.up*(.17f*s),.89f,.56f,jade,18);
            rock.Pole(b,b+Vector3.up*(.04f*s),.93f,.91f,brass,18);
        }
        rock.Box(V(0,3.78f,.04f),V(3.43f,.21f,.63f),brass);
        var arch=rock.Finish("The turning falls",bay.root,bay.paint,true);
        arch.position=WindStone;
        for(int i=0;i<48;i++)
        {
            float y=2.9f*Repeat(i*.61803f,1);
            var v=V(Sin(i*7.53f)*.59f,-1.58f+y,.2f+.12f*Cos(i*8.1f));
            detail.Pole(v,v+V(0,.08f+Abs(.16f*Cos(i*7)),0),.014f,.003f,surf,5);
        }
        upstream=detail.Finish("Reverse current",arch,lightInk,false,false);
        var wheel=new BayMesh();
        wheel.Pole(Vector3.forward*.12f,Vector3.back*.084f,.46f,.46f,jade,22);
        wheel.Pole(Vector3.back*.087f,Vector3.back*.114f,.42f,.42f,brass,22);
        wheel.Pole(V(0,.34f,-.14f),V(0,-.14f,-.14f),.041f,.06f,jade,6);
        wheel.Pole(V(0,-.07f,-.14f),V(0,-.38f,-.14f),.19f,.004f,jade,5);
        vaneSpindle=wheel.Finish("Point of falling",arch,bay.paint);
        vaneSpindle.localPosition=V(0,1.89f,-.27f);
        detail=new BayMesh();
        for(int i=-1;i<=1;i++)
        {
            var v=V(i*.37f,.68f,-.24f);
            detail.Pole(v,v+V(.13f,.34f,0),.025f,.021f,brass);
            detail.Pole(v,v+V(-.12f,.17f,0),.025f,.006f,brass);
        }
        etched=detail.Finish("As above",arch,lightInk,false,false);
        for(int i=0;i<drifters.Length;i++)
        {
            var m=new BayMesh();
            if(i<4)m.Oval(Vector3.zero,V(.21f,.147f,.16f),C(0x5c7277),7,5,.23f);
            else
            {
                for(int s=-1;s<=1;s+=2)
                {
                    m.Face(V(0,0,-.12f),V(.06f*s,.016f,0),V(0,.03f,.145f),V(0,-.014f,0),C(0xe89035));
                    m.Face(V(0,-.014f,0),V(0,.03f,.145f),V(.06f*s,.016f,0),V(0,0,-.12f),brass);
                }
            }
            drifters[i]=m.Finish("The weight of a leaf",arch,bay.paint,false,false);
        }
        var heel=new BayMesh();
        for(int j=-1;j<=1;j+=2)
        for(int i=0;i<23;i++)
        {
            float t=i/22f;
            var foot=Vector3.Lerp(Tracks,IceSeam,t)+V(.27f*j+.092f*(i%2==0?1:-1),.015f,1.33f*Sin(t*PI)+j*.4f);
            var q=Yaw(j==1?-48:132);
            heel.Oval(foot,V(.086f,.021f,.135f),C(0x2a6286),9,5);
            for(int s=-1;s<=1;s+=2)heel.Box(foot+q*V(.045f*s,0,-.18f),V(.062f,.026f,.087f),C(0x235370),q);
        }
        heel.Finish("Two sets of prints",bay.root,bay.paint,false,false);
        var split=new BayMesh();
        for(int i=0;i<27;i++)
        {
            Vector3 Crack(int j)=>V(.38f*Sin(j*3.67f),0,(j-14)*.39f);
            split.Pole(Crack(i),Crack(i+1),.067f,.034f,surf,5);
            if(i%3==0)split.Pole(Crack(i),Crack(i)+V(-.67f,0,.64f),.052f,.005f,surf,5);
        }
        thaw=split.Finish("Listening ice",bay.root,lightInk,false,false);thaw.position=IceSeam;
    }
    void TraceTime(float dt)
    {
        if(At(IceSeam,100))thaw.localScale=V(progress.iceChoice==2?2.9f:1,1,progress.iceChoice==1?.12f:1);
        if(!At(WindStone,130))return;
        var target=Quaternion.Euler(0,0,progress.vane*90);
        vaneSpindle.localRotation=Quaternion.Slerp(vaneSpindle.localRotation,target,1-Exp(-7*dt));
        upstream.localRotation=vaneSpindle.localRotation;
        upstream.localPosition=V(0,1.89f,0)+upstream.localRotation*Vector3.down*Repeat(Time.time*1.76f,.24f);
        etched.gameObject.SetActive(progress.vane==2);
        for(int i=0;i<drifters.Length;i++)
        {
            float a=Time.time+i*3.74f;
            drifters[i].localPosition=i<4?V(1.75f*(i%2==0?1:-1),.64f+.69f*i+.14f*Sin(a),.19f)+
                vaneSpindle.localRotation*Vector3.down*.36f:V(-1.18f+.58f*Cos(a),.32f+.17f*i+.28f*Sin(a),-14+14*Repeat(a*.139f,1));
            drifters[i].localRotation=Quaternion.Euler(a*35,i*33,a*78);
        }
    }
}
