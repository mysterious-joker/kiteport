using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    // Inquiries pause the day. Keep this on the portrait side of the pause
    // boundary without moving the player, their orbit, or the speaker's route.
    bool SpeakingToResident => page==Page.Inquiry && talkingTo>=0 && subject==names[talkingTo];

    void NeighborLens()
    {
        if(!SpeakingToResident)return;
        var f=townfolk[talkingTo];
        var tr=f.actor;
        if(!tr.gameObject.activeInHierarchy || !At(tr.position,3.7f))return;
        var focus=tr.TransformPoint(V(0,1.68f,.015f));
        var aim=Here-tr.position;
        aim.y=0;
        if(aim.sqrMagnitude<.01f)aim=tr.forward;
        var view=aim.normalized;
        // When the counter is open, stay just to one side of the explorer.
        // Try the other shoulder if the first sightline hits a cabinet.
        for(int i=0;i<4;i++)
        {
            var ray=Yaw(i switch{0=>13,1=>-13,2=>52,_=>-52})*view;
            var lens=focus+ray*1.075f+Vector3.up*.042f;
            var delta=lens-Here;delta.y=0;
            if(delta.sqrMagnitude<.26f || Physics.SphereCast(focus,.126f,ray,out _,1.11f,
                WorldMask,QueryTriggerInteraction.Ignore))continue;
            eye.transform.SetPositionAndRotation(lens,Quaternion.LookRotation(focus-Vector3.up*.197f-lens));
            return;
        }
    }

    sealed partial class Figure
    {
        Transform leftHip,rightHip,leftKnee,rightKnee,leftBoot,rightBoot,leftElbow,rightElbow;
        bool Articulated=>Villager;
        Transform pelvis;
        Vector3 grip;
        float stepCycle,pace;
        float stepOrigin, direction=1, sideStep, turn;
        Vector3 previousRoot;
        float lastYaw;
        bool started;
        Transform task;
        float Shoulders=>student?.181f:role switch{0=>.204f,1=>.201f,2=>.182f,3=>.187f,5=>.194f,7=>.213f,_=>.197f};
        Transform Pivot(BayMesh shell,string label,Transform parent,Vector3 origin)
        {
            var joint=new GameObject(label).transform;
            joint.SetParent(parent,false);
            joint.localPosition=origin;
            shell.Finish(label,joint,finish).localPosition=-origin;
            return joint;
        }

        void WalkingLeg(int side,Color facing)
        {
            float x=.096f*side;
            var m=new BayMesh();
            float seam=elder?.006f:role is 1 or 7?.003f:student?-.006f:0;
            Loft(m,facing,x,18,.011f,Level(.474f,.062f,.071f,.003f),Level(.51f,.066f,.077f,.008f),
                Level(.558f,.068f,.076f,.012f),Level(.583f,.073f,.084f,.007f),Level(.604f,.072f,.087f,.008f),
                Level(.73f,.087f+seam,.112f),Level(.844f,.094f+seam,.122f),Level(.92f,.094f,.128f),
                Level(.97f,.081f,.114f));
            var thread=Color.Lerp(facing,cloth,.21f);
            Strand(m,thread,.0024f,.0018f,V(x+side*(.096f+seam),.854f,-.009f),
                V(x+side*(.091f+seam),.724f,-.011f),V(x+side*.071f,.597f,.004f),
                V(x+side*.068f,.516f,.008f),7);
            var hip=Pivot(m,"Hip",actor,V(x,.907f,0));
            m=new BayMesh();
            Loft(m,facing,x,16,.018f,Level(.145f,.057f,.056f),Level(.25f,.065f,.071f),
                Level(.356f,.072f,.077f,-.012f),Level(.49f,.064f,.072f),Level(.527f,.069f,.074f));
            m.Oval(V(x,.507f,0),V(.071f,.066f,.076f),facing,12,6);
            var leather=Color.Lerp(ink,C(0x794523),role is 0 or 1 or 3 or 7?.68f:.19f);
            float shaft=student?.192f:role is 2 or 7?.337f:.219f;
            m.Pole(V(x,shaft-.015f,-.005f),V(x,shaft,-.005f),.081f,.082f,Color.Lerp(leather,cloth,.25f),16);
            m.Pole(V(x,.12f,0),V(x,shaft-.012f,-.004f),.065f,.079f,leather,16);
            m.Box(V(x+.079f*side,shaft-.018f,-.006f),V(.006f,.014f,.028f),gold);
            var knee=Pivot(m,"Knee",hip,V(x,.505f,0));
            knee.localPosition-=hip.localPosition;
            m=new BayMesh();
            Loft(m,leather,x,18,.005f,Level(.001f,.066f,.139f,.063f),Level(.031f,.069f,.144f,.063f),
                 Level(.053f,.068f,.141f,.062f),Level(.077f,.066f,.126f,.048f),
                 Level(.092f,.065f,.104f,.027f),Level(.126f,.062f,.078f),Level(.167f,.063f,.071f));
            m.Oval(V(x,.146f,0),V(.063f,.053f,.068f),leather,10,6);
            m.Oval(V(x,.005f,.063f),V(.066f,.004f,.14f),ink,16,4);
            Strand(m,Color.Lerp(leather,pearl,.17f),.0028f,.0028f,V(x-.063f,.046f,.105f),
                V(x-.054f,.104f,.117f),V(x+.054f,.104f,.117f),V(x+.063f,.046f,.105f),10);
            // Low heel, welt and leather tongue follow the ankle, never the shin.
            var tan=Color.Lerp(ink,C(0x924824),role%3==1?.67f:.38f);
            Loft(m,tan,x,18,0,Level(.013f,.069f,.144f,.063f),Level(.024f,.071f,.147f,.063f));
            for(int i=0;i<3;i++)
            {
                float y=.125f-.012f*i,z=.064f+.017f*i;
                m.Pole(V(x-.032f,y,z),V(x+.032f,y,z),.004f,.004f,i==0?gold:tan,6);
            }
            var boot=Pivot(m,"Boot",knee,V(x,.14f,0));
            boot.localPosition=V(0,-.365f,0);
            if(side<0){leftHip=hip;leftKnee=knee;leftBoot=boot;}
            else {rightHip=hip;rightKnee=knee;rightBoot=boot;}
        }

        // Linear travel during contact exactly cancels the walker's translation.
        // The other foot swings through in a shorter interval, both feet sharing
        // one pelvis. The previous sinusoid slid at the beginning/end of a step.
        const float Support=.56f, Thigh=.402f, Shin=.365f;
        Vector3 Foot(float t,float halfStep,int side,float blend,out float pitch)
        {
            float swing=InverseLerp(Support,1,t);
            float lift=Sin(PI*swing);
            float z=t<=Support?1-2*t/Support:SmoothStep(-1,1,swing);
            float travel=Lerp(.037f*side,z*halfStep*direction,blend);
            // Roll first around the heel and then the toe. The ankle rises
            // through the same arc, so the sole never cuts through the floor.
            float tilt=t<=Support? -7*(1-SmoothStep(0,1,t/.11f))+16*SmoothStep(0,1,InverseLerp(.424f,Support,t))
                :16-23*SmoothStep(0,1,InverseLerp(.11f,.82f,swing));
            pitch=tilt*blend*direction;
            float angle=pitch*Deg2Rad,offset=pitch>0?.21f:-.079f;
            float floor=.14f*Cos(angle)+offset*Sin(angle);
            float swingHeight=elder?.047f:student?.092f:.071f;
            return V(.096f*side+sideStep*halfStep*z*blend,floor+lift*lift*swingHeight*blend,travel);
        }
        static float HipLimit(Vector3 ankle,int side,float shift)
        {
            const float leg=Thigh+Shin;
            float dx=ankle.x-side*.096f-shift;
            return ankle.y+Sqrt(Max(.001f,leg*leg-ankle.z*ankle.z-dx*dx));
        }
        static void Plant(Transform hip,Transform knee,Transform boot,Vector3 ankle,float height,int side,
            float tilt=0,float shift=0)
        {
            float baseX=side*.096f+shift;
            float across=ankle.x-baseX;
            float down=height-ankle.y;
            float bank=Atan2(across,down)*Rad2Deg;
            down=Sqrt(down*down+across*across);
            float flex=Acos(Clamp((ankle.z*ankle.z+down*down-Thigh*Thigh-Shin*Shin)/(2*Thigh*Shin),-1,1));
            float pitch=-Atan2(ankle.z,down)-Atan2(Shin*Sin(flex),Thigh+Shin*Cos(flex));
            hip.localPosition=V(baseX,height,0);
            hip.localRotation=Quaternion.AngleAxis(bank,Vector3.forward)*Quaternion.Euler(pitch*Rad2Deg,0,0);
            knee.localRotation=Quaternion.Euler(flex*Rad2Deg,0,0);
            boot.localRotation=Quaternion.Inverse(hip.localRotation*knee.localRotation)*Quaternion.Euler(tilt,side*4,0);
        }

        void Stroll(float dt,float walking,bool offDuty)
        {
            if(!started)
            {
                stepCycle=stepOrigin=Repeat(phase*.37f,1);
                previousRoot=actor.position;
                lastYaw=actor.eulerAngles.y;
                started=true;
            }
            float scale=Max(.5f,actor.localScale.x);
            float speed=Clamp(walking*1.35f/scale,0,2.1f);
            pace=MoveTowards(pace,speed,dt*9);
            float blend=Clamp01(pace/.55f);
            var delta=actor.InverseTransformDirection(actor.position-previousRoot);
            previousRoot=actor.position;
            float heading=actor.eulerAngles.y;
            float rotate=DeltaAngle(lastYaw,heading);
            lastYaw=heading;
            float weight=1-Exp(-12*dt);
            turn=Lerp(turn,Clamp(rotate/Max(.01f,dt),-125,125),weight);
            delta.y=0;
            if(delta.sqrMagnitude>.0000001f && delta.sqrMagnitude<.16f && walking>0)
            {
                delta.Normalize();
                direction=Lerp(direction,delta.z,weight);
                sideStep=Lerp(sideStep,Clamp(delta.x,-.32f,.32f),weight);
            }
            else if(blend<.05f){direction=1;sideStep=0;}
            float halfStep=Clamp((.135f+.117f*pace+.012f*Cos(role*2.41f))*(elder?.927f:student?.876f:1),.14f,.346f);
            stepCycle=Repeat(stepCycle+dt*pace*Support/(2*halfStep),1);
            float roll=Sin(2*PI*stepCycle)*blend;
            float idle=(1-blend)*(1-talking);
            float lean=Sin(.75f*phase+stepOrigin)*idle;
            float shift=.026f*roll-.016f*lean;
            var left=Foot(Repeat(stepCycle+.5f,1),halfStep,-1,blend,out float pitchL);
            var right=Foot(stepCycle,halfStep,1,blend,out float pitchR);
            float height=Min(HipLimit(left,-1,shift),HipLimit(right,1,shift))-.004f;
            Plant(leftHip,leftKnee,leftBoot,left,height,-1,pitchL,shift);
            Plant(rightHip,rightKnee,rightBoot,right,height,1,pitchR,shift);
            float swing=(right.z-left.z)*blend/(2*halfStep);
            pelvis.localPosition=V(shift,height-.907f,0);
            float twist=(elder?11:student?22:16)*swing;
            gesture.localRotation*=Quaternion.Euler(twist,0,3+lean);
            support.localRotation=Quaternion.Euler(-twist-2-1.4f*Sin(phase*2.1f),3,-3+lean);
            var pivot=Vector3.up*.94f;
            float stoop=elder?3.1f:role==7?1.65f:student?-1.5f:0;
            body.localRotation=Quaternion.Euler(stoop+2.4f*blend-lean,-6*swing+lean*3+turn*.017f,
                1.45f*roll+lean*1.4f-turn*.018f*blend);
            body.localPosition+=pivot-body.localRotation*pivot+V(shift,height-.907f,0);
            // Eyes lead a glance, then the head follows. A passer-by glances
            // occasionally without rotating their entire body to face the lens.
            float look=Sin(.8f*phase)*SmoothStep(0,1,Clamp01(1.7f*Cos(.35f*phase)));
            float gaze=(1-talking)*look;
            pupils.localPosition+=V(.00155f*gaze,0,0);
            head.localRotation*=Quaternion.Euler(4*talking-2*blend+.8f*roll,
                gaze*14+3.5f*swing+(role%2==0?2:-2)*lean+turn*.074f,(role%2==1?-3:2)*talking-lean);
            leftElbow.localRotation=Quaternion.Euler(-4-4*swing-8*idle*(.5f+.5f*Sin(phase*1.48f)),0,0);
            rightElbow.localRotation=Quaternion.Euler(-5+4*swing-talking*(24+12*Sin(3.44f*phase)),0,0);
            if(task)
            {
                if(task.gameObject.activeSelf==offDuty)task.gameObject.SetActive(!offDuty);
                if(!offDuty)Practice(idle);
            }
        }

        // Solve a two-joint reach in coat space. Every sleeve has its own
        // shoulder width and cuff angle. The object and palms share the coat's
        // frame, including breathing, speaking, turning and walking.
        void Reach(int side,Vector3 target)
        {
            Transform arm=side<0?support:gesture,elbow=side<0?leftElbow:rightElbow;
            var palm=V(side*grip.x,grip.y,grip.z);
            var ray=target-arm.localPosition;
            float upper=elbow.localPosition.magnitude;
            float lower=palm.magnitude;
            float length=Clamp(ray.magnitude,Abs(upper-lower)+.001f,upper+lower-.001f);
            float near=(length*length+upper*upper-lower*lower)/(2*length);
            var normal=ray.normalized;
            var bend=Vector3.ProjectOnPlane(V(.49f*side,-1,-.19f),normal).normalized;
            var hinge=normal*near+bend*Sqrt(Max(0,upper*upper-near*near));
            arm.localRotation=Quaternion.FromToRotation(elbow.localPosition,hinge);
            elbow.localRotation=Quaternion.FromToRotation(palm,Quaternion.Inverse(arm.localRotation)*(normal*length-hinge));
        }
        // Luggage is pulled on the right. The canopy is held on the left
        // so a shower need not drop the bag. These objects are fixed in
        // actor space rather than coat space to keep their wheels grounded.
        Vector3 StreetGrip(Vector3 point)=>Quaternion.Inverse(body.localRotation)*(point-body.localPosition);
        public void OpenParasol()=>Reach(-1,StreetGrip(V(-.33f,1.222f,.17f)));

        public void CarryTravelGear(bool luggage,bool strings,float t)
        {
            if(luggage)Reach(1,StreetGrip(V(.364f,.914f,-.173f)));
            else if(strings)
            {
                float fret=Sin(2.6f*t);
                Reach(-1,StreetGrip(V(-.265f+.045f*fret,1.326f-.021f*fret,.351f)));
                Reach(1,StreetGrip(V(.147f,1.14f+.062f*Sin(9*t),.446f)));
            }
        }

        public void CarryMarket()
        {
            Reach(-1,V(-.218f,1.101f,.396f));
            Reach(1,V(.218f,1.101f,.396f));
        }
        public void CarryLoaves(Transform parcel,float transfer)
        {
            // Rest the board on the edge and gently slide it to Lin when
            // the arms are near full extension. Both hands follow the board.
            float ease=SmoothStep(0,1,transfer);
            var start=body.TransformPoint(V(0,1.063f,.388f));
            var point=Vector3.Lerp(start,BayIsland.LinCounter,ease);
            point.y=Lerp(start.y,BayIsland.LinCounter.y,SmoothStep(0,1,transfer*1.27f));
            parcel.SetPositionAndRotation(point,Quaternion.Slerp(body.rotation,Yaw(-90),ease));
            foreach(int s in both)
            {
                var hand=parcel.TransformPoint(V(s*.222f,.027f,-.052f-.038f*ease));
                Reach(s,body.InverseTransformPoint(hand));
            }
        }

        public void DrawShutter(int sign,float hour)
            =>Reach(sign,body.InverseTransformPoint(BayIsland.BakeryGrip(hour,sign)));
    }
}
