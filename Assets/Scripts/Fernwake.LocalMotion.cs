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
        GameObject breadBasket;
        float stepCycle;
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
            Loft(m,facing,x,16,.016f,Level(.48f,.064f,.072f),Level(.548f,.072f,.078f,.008f),
                Level(.78f,.094f,.117f),Level(.92f,.094f,.128f),Level(.97f,.081f,.114f));
            var hip=Pivot(m,"Hip",actor,V(x,.907f,0));
            m=new BayMesh();
            Loft(m,facing,x,16,.018f,Level(.145f,.057f,.056f),Level(.25f,.065f,.071f),
                Level(.356f,.072f,.077f,-.012f),Level(.49f,.064f,.072f),Level(.527f,.069f,.074f));
            m.Oval(V(x,.507f,0),V(.071f,.066f,.076f),facing,12,6);
            m.Pole(V(x,.211f,0),V(x,.227f,0),.073f,.075f,gold,16);
            m.Pole(V(x,.12f,0),V(x,.212f,0),.065f,.073f,ink,16);
            var knee=Pivot(m,"Knee",hip,V(x,.505f,0));
            knee.localPosition-=hip.localPosition;
            m=new BayMesh();
            Loft(m,ink,x,18,.005f,Level(.001f,.066f,.139f,.063f),Level(.031f,.069f,.144f,.063f),
                 Level(.077f,.067f,.126f,.048f),Level(.126f,.062f,.078f),Level(.167f,.063f,.071f));
            m.Oval(V(x,.146f,0),V(.063f,.053f,.068f),ink,10,6);
            m.Pole(V(x,.109f,.059f),V(x,.109f,.094f),.021f,.017f,gold,8);
            var boot=Pivot(m,"Boot",knee,V(x,.14f,0));
            boot.localPosition=V(0,-.365f,0);
            if(side<0){leftHip=hip;leftKnee=knee;leftBoot=boot;}
            else {rightHip=hip;rightKnee=knee;rightBoot=boot;}
        }

        // A planted sole stays flat. The trailing knee flexes during the
        // return swing instead of raising both boots off the paving together.
        void Plant(Transform hip,Transform knee,Transform boot,int side,float stride)
        {
            float lift=Max(0,Cos(stepCycle)*side)*stride;
            float flex=.89f*lift;
            float step=side*(.034f*(1-stride)+Sin(stepCycle)*.244f*stride);
            float pitch=-Atan2(step,.764f)-.476f*flex;
            float reach=.402f*Cos(pitch)+.365f*Cos(pitch+flex);
            hip.localPosition=V(.096f*side,reach+.14f+.074f*lift,0);
            hip.localRotation=Quaternion.Euler(pitch*Rad2Deg,0,0);
            knee.localRotation=Quaternion.Euler(flex*Rad2Deg,0,0);
            boot.localRotation=Quaternion.Euler(-(pitch+flex)*Rad2Deg+7*lift,side*4,0);
        }

        void Stroll(float dt,float walking)
        {
            float stride=Clamp01(walking);
            stepCycle+=dt*(5.61f+.26f*Cos(role*2.41f))*stride;
            float swing=Sin(stepCycle)*stride;
            Plant(leftHip,leftKnee,leftBoot,-1,stride);
            Plant(rightHip,rightKnee,rightBoot,1,stride);
            float twist=(elder?10:14)*swing;
            gesture.localRotation*=Quaternion.Euler(twist,0,1.2f*stride);
            support.localRotation=Quaternion.Euler(-twist-2-1.4f*Sin(phase*2.1f),3,-1.2f*stride);
            var pivot=Vector3.up*.94f;
            body.localRotation=Quaternion.Euler(stride*4,swing*6,stride*2*Cos(stepCycle));
            body.localPosition+=pivot-body.localRotation*pivot-Vector3.up*(.026f*swing*swing);
            if(!resident)return;
            leftElbow.localRotation=Quaternion.Euler(-6-5*stride*Cos(stepCycle),0,0);
            rightElbow.localRotation=Quaternion.Euler(-4-talking*(26+9*Sin(3.44f*phase)),0,0);
            float focus=Clamp01(talking);
            head.localRotation*=Quaternion.Euler((1-focus)*(role==0?8:role==5?4:-1)+4*focus,
                (1-focus)*Sin(phase*.39f)*8,(role%2==1?-4:3)*focus);
            if(role==0 || role==5)
            {
                float read=(1-focus)*(.5f+.5f*Sin(phase));
                rightElbow.localRotation*=Quaternion.Euler(-46*read,24*read,0);
            }
        }

        public void CarryLoaves(bool outForDelivery)
        {
            if(breadBasket.activeSelf!=outForDelivery)breadBasket.SetActive(outForDelivery);
            if(!outForDelivery)return;
            gesture.localRotation=support.localRotation=Quaternion.Euler(-26,0,0);
            leftElbow.localRotation=rightElbow.localRotation=Quaternion.Euler(-34,0,0);
        }
    }
}
