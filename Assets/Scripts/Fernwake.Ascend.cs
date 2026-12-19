using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    bool flying,descending;
    float launchVertical,flightBlend,burstAt=-100;
    Vector3 splashAt,pulseOrigin;
    Transform sprayArc,bubbles,wingTrail,echo;
    Material lightInk;
    void ToggleLift()
    {
        if(swimming || wading || Inside || ride!=null || seated)return;
        if(!CanLift){Notice("Master Jian teaches flight at the Court of Lanterns");return;}
        if(flying)
        {
            descending=!descending;
            if(descending)Notice("Landing    /    Space to rise again");
            return;
        }
        flying=true;descending=false;
        launchVertical=6.8f;vertical=0;climbing=false;
        Notice("Space   Rise    /    Q   Descend    /    Shift   Soar    /    T   Land");
        Chime();
    }
    void Fly(Vector3 axis,bool fast,float dt)
    {
        if(diveAxis>0)descending=false;
        float horizontal=HaveFlight?(fast?41:17):progress.windGate==0?8:13;
        float climb=HaveFlight?(fast?22:11):7;
        var desired=Yaw(yaw)*axis.normalized*horizontal;
        velocity=Vector3.Lerp(velocity,desired,1-Exp(-dt*(axis.sqrMagnitude>.1f?4:6)));
        float lift=descending?-Min(15,climb):climb*diveAxis;
        if(HaveFlight && !descending && diveAxis==0)
            lift-=Clamp01(axis.z)*Sin(pitch*Deg2Rad)*horizontal*.59f;
        launchVertical=Lerp(launchVertical,lift,1-Exp(-dt*6));
        float limit=HaveFlight?585:248;
        launchVertical=Min(launchVertical,Max(0,(limit-Here.y)*2));
        var delta=(velocity+Vector3.up*launchVertical)*dt;
        delta.x=Clamp(Here.x+delta.x,-Boundary,Boundary)-Here.x;
        delta.z=Clamp(Here.z+delta.z,-Boundary,Boundary)-Here.z;
        // The same capsule stays active in flight. Substep narrow roofs,
        // railings and balconies even at maximum sprint speed.
        int n=Max(1,CeilToInt(delta.magnitude/.48f));
        CollisionFlags hit=0;
        for(int j=0;j<n;j++)hit|=body.Move(delta/n);
        if((hit&CollisionFlags.Above)!=0)launchVertical=Min(0,launchVertical);
        if((hit&CollisionFlags.Below)!=0 && launchVertical<0 || Here.y<.08f && launchVertical<0)
        {
            flying=false;vertical=-1;launchVertical=0;
            velocity=Vector3.ClampMagnitude(velocity,6);
        }
        if(velocity.sqrMagnitude>.3f)
            body.transform.rotation=Quaternion.Slerp(body.transform.rotation,Quaternion.LookRotation(velocity),1-Exp(-12*dt));
    }

    void Burst(){burstAt=time;splashAt=V(Here.x,.04f,Here.z);}
    void MakeEffects()
    {
        var m=new BayMesh();var b=new BayMesh();var f=new BayMesh();var ripple=new BayMesh();
        for(int i=0;i<40;i++)
        {
            float a=i*2.39996f;
            var dir=Ring(a);
            m.Pole(dir*.5f,dir*1.07f+V(0,.45f+.36f*Sin(i*7),0),.082f,.018f,C(0xb4eaff),4);
            float y=Repeat(i*.617f,1)*2;
            if(i%2==0)
            {
                var bead=dir*(.26f+.15f*Cos(i))+V(0,y,0);
                float r=.014f+.014f*(i%3);
                b.Oval(bead,Vector3.one*r,C(0x85dcf9),8,4,0,.88f);
                b.Oval(bead+V(.37f,.6f,-.34f)*r,Vector3.one*r*.29f,C(0xcdfaff),6,3,0,.43f);
            }
            ripple.Pole(Ring(PI*i/20),Ring(PI*(i+1)/20),.007f,.007f,C(0xffcb6e),4);
            for(int s=-1;s<=1;s+=2)
            {
                float v=i/40f;
                var p=V(s*(.32f+v*1.12f),1.2f+.24f*Cos(PI*v),-.24f-v*.69f);
                f.Pole(p,p+V(s*.34f,-.12f,-1.4f*(1-v)),.028f,.001f,Color.Lerp(C(0x58fff9),C(0xffd99e),v),4);
            }
        }
        sprayArc=m.Finish("Shore spray",bay.root,lightInk,false,false);
        bubbles=b.Finish("Air pearls",bay.root,lightInk,false,false);
        wingTrail=f.Finish("Balance feathers",bay.root,lightInk,false,false);
        echo=ripple.Finish("Echo front",bay.root,lightInk,false,false);
    }
    void MotionEffects(float dt)
    {
        flightBlend=MoveTowards(flightBlend,flying?1:0,dt*3.8f);
        float age=(time-burstAt)/.63f;
        sprayArc.gameObject.SetActive(age<1);
        if(age<1)
        {
            sprayArc.position=splashAt;
            sprayArc.localScale=V(.5f+age,Sin(age*PI),.5f+age);
        }
        bubbles.gameObject.SetActive(swimming && Here.y< -1.5f);
        if(bubbles.gameObject.activeSelf)
        {
            bubbles.SetPositionAndRotation(Here+V(0,.67f+Repeat(time*1.1f,.62f),0)-Aim*.4f,Yaw(time*31));
            bubbles.localScale=V(1,Min(1,Max(0,-Here.y-1.4f)*.47f),1);
        }
        wingTrail.gameObject.SetActive(flightBlend>0);
        wingTrail.SetPositionAndRotation(Here,body.transform.rotation);
        wingTrail.localScale=V(flightBlend,flightBlend,flightBlend*(1+velocity.magnitude*.04f));
        float r=(time-pulseAt)*24;
        echo.gameObject.SetActive(r<52);
        echo.position=pulseOrigin+V(0,.24f,0);
        echo.localScale=V(r,1,r);
        Shader.SetGlobalVector("_Pulse",new Vector4(pulseOrigin.x,pulseOrigin.y,pulseOrigin.z,r>56?-500:r));
    }
}
