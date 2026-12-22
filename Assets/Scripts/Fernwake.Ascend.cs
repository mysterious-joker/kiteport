using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    bool flying,descending;
    float lessonCruise;
    float launchVertical,flightBlend,burstAt=-100;
    Vector3 splashAt,pulseOrigin;
    Transform sprayArc,bubbles,echo;
    Material lightInk;
    void ToggleLift()
    {
        if(Inside || ride!=null || seated)return;
        if(swimming && Here.y< -1.52f){Notice("Rise near the surface to take flight");return;}
        if(!developerMode && !CanLift){Notice("Master Jian teaches flight at the Court of Lanterns");return;}
        if(flying)
        {
            if(glideLock)return;
            descending=!descending;
            if(descending)Notice("Landing    /    Space to rise again");
            return;
        }
        if(!FreeCasting && progress.spirit<12){Notice(Words.Pair("X   Catch Breath to 12. Takeoff costs 3.","按 X 调息至12点。起飞消耗3点。"));return;}
        SpendSpirit(3);breathing=false;fallDistance=0;glideLock=false;
        if(swimming || wading){Burst();Splash();launchVertical=11;}
        else launchVertical=7.9f;
        swimming=wading=false;
        flying=true;descending=false;
        Imprint();
        vertical=0;climbing=false;
        Notice("Space   Rise    /    Q   Descend    /    Shift   Soar    /    T   Land");
        Chime();
    }
    void Fly(Vector3 axis,bool fast,float dt)
    {
        if(glideLock){descending=true;fast=false;launchVertical=Min(0F,launchVertical);}
        else if(diveAxis>0)descending=false;
        float horizontal=FullFlight?(fast?49:18):progress.windGate==0?8:13;
        float climb=FullFlight?(fast?25:12):7;
        var desired=Yaw(yaw)*axis.normalized*horizontal;
        float rate=axis.sqrMagnitude<.01f?9:Vector3.Dot(desired,velocity)<0?8:fast?3.9f:6.8f;
        float turn=Vector3.Dot(body.transform.right,desired.normalized);
        bankAngle=Lerp(bankAngle,-turn*Clamp(velocity.magnitude,0,30),1-Exp(-7*dt));
        velocity=Vector3.Lerp(velocity,desired,1-Exp(-dt*rate));
        float lift=glideLock?-4.6f:descending?-Min(18,climb):climb*diveAxis;
        if(descending && Physics.Raycast(Here,Vector3.down,out var under,6,WorldMask))
            lift=Max(lift,-2.2f-under.distance*2.75f);
        if(FullFlight && !descending && diveAxis==0)
            {
            // The resting chase view looks slightly down. Keep a level cruise
            // there, reserving steep dives for a deliberate look or Q.
            float intent=Sign(pitch)*Max(0,Abs(pitch)-9);
            lift-=Clamp01(axis.z)*Sin(intent*Deg2Rad)*horizontal*.82f;
        }
        if(glideLock){lift=-3.6f;launchVertical=Clamp(launchVertical,-4,0);}
        launchVertical=Lerp(launchVertical,lift,1-Exp(-dt*(descending?10:6)));
        float limit=FullFlight?585:248;
        launchVertical=Min(launchVertical,Max(0,(limit-Here.y)*2));
        var delta=(velocity+Vector3.up*launchVertical)*dt;
        delta.x=Clamp(Here.x+delta.x,-Boundary,Boundary)-Here.x;
        delta.z=Clamp(Here.z+delta.z,-Boundary,Boundary)-Here.z;
        // The same capsule stays active in flight. Substep narrow roofs,
        // railings and balconies even at maximum sprint speed.
        int n=Max(1,CeilToInt(delta.magnitude/.48f));
        var start=Here;
        CollisionFlags hit=0;
        for(int j=0;j<n;j++)hit|=body.Move(delta/n);
        if(Lionwind.BelowFoundations(Here)){ReturnToKeep(yaw);return;}
        if((hit&CollisionFlags.Above)!=0)launchVertical=Min(0,launchVertical);
        if((hit&CollisionFlags.Sides)!=0)
            velocity=Vector3.ClampMagnitude(Vector3.ProjectOnPlane((Here-start)/Max(.001f,dt),Vector3.up),velocity.magnitude);
        if(launchVertical<0 && ((hit&CollisionFlags.Below)!=0 || !BayIsland.DryVault(Here) && Here.y< -.68f))
        {
            if(!BayIsland.DryVault(Here) && Here.y< -.65f){swimming=true;Burst();Splash();}
            else Imprint();
            if(descending)messageUntil=0;
            descending=false;
            flying=false;vertical=-1;launchVertical=0;
            velocity=Vector3.ClampMagnitude(velocity,6);
        }
        if(velocity.sqrMagnitude>.3f)
            body.transform.rotation=Quaternion.Slerp(body.transform.rotation,Quaternion.LookRotation(velocity),1-Exp(-12*dt));
    }

    void Burst(){burstAt=time;splashAt=V(Here.x,.04f,Here.z);}
    void MakeEffects()
    {
        var m=new BayMesh();var b=new BayMesh();var ripple=new BayMesh();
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
        }
        sprayArc=m.Finish("Shore spray",bay.root,lightInk,false,false);
        bubbles=b.Finish("Air pearls",bay.root,lightInk,false,false);
        MakeCurrents();
        echo=ripple.Finish("Echo front",bay.root,lightInk,false,false);
    }
    void MotionEffects(float dt)
    {
        flightBlend=MoveTowards(flightBlend,flying?1:0,dt*3.8f);
        float age=(time-burstAt)/.63f;
        // A rewound review clock must never enlarge the old launch geometry.
        // Wind shelter uses a fading radial disturbance on the actual surface.
        bool inlet=Abs(splashAt.x-546)<39&&Abs(splashAt.z+768)<41;
        bool spray=age>=0&&age<1&&!inlet;
        Shader.SetGlobalVector("_GladeSplash",new Vector4(splashAt.x,splashAt.z,age,inlet&&age>=0&&age<2?1:0));
        sprayArc.gameObject.SetActive(spray);
        if(spray)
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
        CurrentStep(dt);
        float r=(time-pulseAt)*24;
        echo.gameObject.SetActive(r<52);
        echo.position=pulseOrigin+V(0,.24f,0);
        echo.localScale=V(r,1,r);
        Shader.SetGlobalVector("_Pulse",new Vector4(pulseOrigin.x,pulseOrigin.y,pulseOrigin.z,r>56?-500:r));
    }
}
