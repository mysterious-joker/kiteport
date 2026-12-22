using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        const float VeyHeight=1.28f;
        readonly AtelierRig veyRig;
        Transform veyNeck;
        Vector3 lastVeyPosition;
        float veyLook,veyStep,veyStride;

        static Transform VeyAnchor(string name,Transform parent)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);
            return t;
        }

        void SetUpVey()
        {
            previousBearing=actor.eulerAngles.y;
            lastVeyPosition=actor.position;
            veyNeck=veyRig.Pivot("Head");
            PortraitPose(Vector3.zero);
            // Reuse the station's single, solid LivingBody. Leave the loose cape,
            // crown and gestures outside the capsule so gestures never push anyone.
            var shape=LivingBody.Person(actor,false).shape;
            float units=1/actor.lossyScale.y;
            shape.radius=.19f*units;
            shape.height=1.22f*units;
            shape.center=Vector3.up*(.614f*units);
        }

        // The portrait test also poses the head directly. Keep the camera landmark
        // at eye height even though the imported joint rotates at the neck.
        public void PortraitPose(Vector3 degrees)
        {
            head.localRotation=Quaternion.Euler(degrees);
            if(veyRig==null)return;
            veyRig.Turn("Head",degrees.x,degrees.y,degrees.z);
            if(veyNeck)head.position=veyNeck.position+veyNeck.up*(VeyHeight*.08f);
            else head.localPosition=V(0,1.68f,.012f);
        }

        void VeyExpression(float smile,float say)
        {
            float blink=InverseLerp(1,.075f,eyes.localScale.y);
            veyRig.Expression(Lerp(blink,1,.035f*Clamp01(smile)),Clamp01(say),veyLook);
        }

        void PerformVey(float dt,float walking,float word,float breath)
        {
            float heading=actor.eulerAngles.y;
            float turn=DeltaAngle(previousBearing,heading)/Max(dt,.01f);
            previousBearing=heading;
            wind=Lerp(wind,Clamp(turn,-125,125),1-Exp(-6*dt));
            float peek=Sin(phase*1.46f);
            float thought=talking*(.5f+.5f*word);
            float emphasis=talking*SmoothStep(0,1,Clamp01(.11f+.96f*Sin(phase*1.78f)));
            grin=Lerp(grin,.17f+.49f*talking+.15f*peek,1-Exp(-7*dt));

            // Feet follow genuine motion or a turn on the spot. A station move
            // between scenes does not start a walk cycle or move the collider.
            float travel=Vector3.ProjectOnPlane(actor.position-lastVeyPosition,Vector3.up).magnitude;
            lastVeyPosition=actor.position;
            if(dt>0 && travel<.35f)walking=Max(walking,travel/(1.25f*dt));
            float step=Max(Clamp01(walking),.35f*InverseLerp(18,110,Abs(wind)));
            veyStep=MoveTowards(veyStep,step,dt*6);
            veyStride=Repeat(veyStride+dt*11*veyStep,2*PI);
            float stride=Sin(veyStride)*veyStep;
            float swing=Cos(veyStride)*veyStep;
            veyRig.Turn("Hips",0,-3.4f*stride);
            veyRig.Turn("Train",.8f*breath+1.85f*swing,-wind*.032f,-.85f*stride);
            veyRig.Turn("ThighA",-16*stride);
            veyRig.Turn("ThighB",16*stride);
            veyRig.Turn("ShinA",22*Max(0,swing));
            veyRig.Turn("ShinB",22*Max(0,-swing));
            veyRig.Turn("BootA",11*stride-13*Max(0,swing));
            veyRig.Turn("BootB",-11*stride-13*Max(0,-swing));

            // One hand underlines an observation, then the other relaxes.
            // Keep the sleeves clear of the flared skirt and the feet planted.
            float offer=.58f*emphasis+.42f*thought;
            float answer=talking*(.5f-.5f*word)*(1-emphasis);
            veyRig.Turn("Coat",.74f*breath+1.8f*emphasis,.08f*attention-3*offer+2.4f*stride,
                1.15f*(1-talking)*Sin(phase*.79f)-1.25f*stride);
            veyRig.Turn("SleeveA",-2-5*answer+7*stride,3*answer,-1.5f-2*answer);
            veyRig.Turn("SleeveB",-2-12*offer-7*stride,-4*offer,1.5f+3*offer);
            veyRig.Turn("ElbowA",-3-13*answer+breath,5*answer);
            veyRig.Turn("ElbowB",-4-24*offer-breath,-9*offer);
            PortraitPose(V(-2.6f+1.65f*peek-2*talking+4*thought,
                attention*(.59f-.39f*talking)+1.85f*Sin(phase*.94f),2.5f*peek+2.1f*thought));
            veyRig.Turn("Hair",.47f*Sin(phase*2.6f),-.013f*wind,.37f*word);
            veyLook=Clamp(.022f*attention+.068f*Sin(phase*3.09f)+.051f*word,-1,1);
            Smile(grin,openness);
        }
    }
}
