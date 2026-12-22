using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    float desiredZoom=5.35f, sensitivity=1, cameraArm, followHeight;
    float ferryView, homeYaw, homePitch, speakerOffset;
    bool reverseX, reverseY, freeLook, recentering;

    void ResetView()
    {
        cameraReady=freeLook=recentering=false;
    }

    void ReadView(Keyboard keys,float dt)
    {
        Vector3 swipe=gesture;
        var mouse=Mouse.current;
        if(mouse!=null)
        {
            if(!nativeGestures)
            {
                var scroll=mouse.scroll.ReadValue();
                if(keys!=null && (keys.leftAltKey.isPressed||keys.rightAltKey.isPressed)) swipe.z=scroll.y*.38f;
                else swipe=V(scroll.x*13,scroll.y*13,0);
            }
            if(mouse.rightButton.isPressed || (!building && mouse.leftButton.isPressed))
                swipe+=(Vector3)mouse.delta.ReadValue()*1.48f;
        }
        int Held(Key key)=>keys!=null && keys[key].isPressed?1:0;
        var arrows=V(Held(Key.RightArrow)-Held(Key.LeftArrow),Held(Key.UpArrow)-Held(Key.DownArrow),
                     Held(Key.Equals)-Held(Key.Minus));
        bool reset=!building && keys!=null && keys.rKey.wasPressedThisFrame;
        SteerView(swipe,arrows,reset,dt);
    }

    // A two-finger stroke often wanders a little on the other axis. Fade out
    // that component continuously, leaving diagonal gestures intact.
    static float CleanAxis(float primary,float cross)
    {
        float ratio=Abs(primary)/Max(.001f,Abs(cross));
        return primary*SmoothStep(0,1,InverseLerp(.075f,.29f,ratio));
    }

    // Pointer motion is already the displacement since the last frame. Apply
    // it once. Only the keys and automatic movements are rates per second.
    void SteerView(Vector3 swipe,Vector3 arrows,bool reset,float dt)
    {
        float right=CleanAxis(swipe.x,swipe.y)*(reverseX?-1:1);
        float up=CleanAxis(swipe.y,swipe.x)*(reverseY?-1:1);
        float pan=right*.12f+arrows.x*115*dt;
        float lift=up*.093f+arrows.y*82*dt;
        if(Abs(pan)+Abs(lift)>.001f)
        {
            freeLook=true;
            recentering=false;
            yaw+=Clamp(pan*sensitivity,-360*dt,360*dt);
            pitch-=Clamp(lift*sensitivity,-245*dt,245*dt);
        }
        else
        {
            if(reset)
            {
                recentering=true;
                freeLook=false;
                homeYaw=body.transform.eulerAngles.y;
                homePitch=sailing?9:Afloat?14:ride!=null?10:swimming?6:8;
            }
            if(recentering)
            {
                float target=ride!=null?heading:sailing?ferryView:homeYaw;
                yaw=MoveTowardsAngle(yaw,LerpAngle(yaw,target,1-Exp(-11*dt)),285*dt);
                pitch=Lerp(pitch,homePitch,1-Exp(-11*dt));
                if(Abs(DeltaAngle(yaw,target))<.1f && Abs(pitch-homePitch)<.1f)
                {
                    yaw=target; pitch=homePitch; recentering=false;
                }
            }
            else if(ride!=null && !freeLook)
                yaw=LerpAngle(yaw,heading,1-Exp(-(Afloat?9:14)*dt));
        }
        yaw=DeltaAngle(0,yaw);
        pitch=Clamp(pitch,-52,68);
        desiredZoom=Clamp(desiredZoom-swipe.z-dt*5*arrows.z,2.25f,10.5f);
        zoom=Lerp(zoom,desiredZoom,1-Exp(-19*dt));
    }

    // Frame each speaker above the lower dialogue panel. A close foreground
    // lamp must not hide them. Never change the player's yaw or swipe settings.
    void Portrait()
    {
        var actor=actors[encounter];
        float scale=actor.localScale.x;
        bool person=encounter>=2;
        var to=Here-actor.position;
        to.y=0;
        if(to.sqrMagnitude<.01f)to=-Aim;
        if(person||encounter==0)actor.rotation=Quaternion.LookRotation(to);
        var focus=actor.position+Vector3.up*(person?1.68f*scale:encounter==0?.4f:1.3f);
        Vector3 front=encounter==1?Vector3.back:to.normalized;
        float distance=person?(encounter==8?1.12f:1.18f*scale):encounter==0?2.53f:5.5f;
        Vector3 sight=front;
        foreach(float a in new[]{14f,-14,32,-32,0})
        {
            var arm=(Yaw(a)*front+Vector3.up*.055f).normalized;
            float safe=distance;
            if(Physics.SphereCast(focus+arm*.58f,.17f,arm,out var hit,distance-.58f,WorldMask,QueryTriggerInteraction.Ignore))
                safe=hit.distance+.49f;
            if(safe<distance*.78f)continue;
            sight=arm;
            distance=safe;
            break;
        }
        eye.transform.SetPositionAndRotation(focus+sight*distance,
            Quaternion.LookRotation(-sight)*Quaternion.Euler(person?10:12.5f,0,0));
    }

    void Follow(float dt)
    {
        if(testRun && architectureCamera)return;
        if(page==Page.Garage){GarageView();return;}
        if(page==Page.Coda){EchoCamera();return;}
        if(page==Page.Talk){Portrait();return;}
        if(CockpitView())return;
        float angle=building?Max(31,pitch):pitch;
        var look=Quaternion.Euler(angle,yaw,0);
        float reach=zoom+flightBlend*(1.15f+velocity.magnitude*.048f);
        eye.fieldOfView=Lerp(eye.fieldOfView,56+flightBlend*Min(8,velocity.magnitude*.25f),1-Exp(-5*dt));
        float shoulder=0;
        Vector3 pivot=Here;
        if(ride!=null)
        {
            pivot=ride.position+Vector3.up*(Afloat?2.49f:Offroad?1.92f:1.45f);
            reach+=(Afloat?3.86f:3.3f)+Abs(mph)*.031f;
        }
        else if(sailing)
        {
            pivot.y+=1.75f;
            reach=9.3f;
        }
        else
        {
            pivot.y+=Lerp(1.57f,1.25f,swimAmount);
            if(!building)
            {
                shoulder=Min(.58f,zoom*.107f);
                // At a short arm length the explorer's hair could hide a
                // smaller speaker entirely. Move the boom over the shoulder
                // in the last few metres, preserving yaw and pitch throughout.
                float near=0;
                if(!flying && !swimming && zoom<5.1f)
                {
                    var forward=Yaw(yaw)*Vector3.forward;
                    for(int i=2;i<actors.Length;i++)
                    {
                        if(!actors[i] || !actors[i].gameObject.activeSelf)continue;
                        var d=actors[i].position-Here;
                        if(d.sqrMagnitude>36)continue;
                        float straight=Vector3.Dot(forward,d.normalized);
                        near=Max(near,SmoothStep(0,1,InverseLerp(.56f,.95f,straight))*
                            SmoothStep(0,1,InverseLerp(6,3.6f,d.magnitude)));
                    }
                    near*=SmoothStep(0,1,InverseLerp(5.1f,3.2f,zoom));
                }
                speakerOffset=cameraReady?Lerp(speakerOffset,near,1-Exp(-8*dt)):near;
                shoulder=Lerp(shoulder,Min(1.23f,zoom*.398f),speakerOffset);
            }
        }

        if(InPalace && ride==null && !flying){
            float transition=SmoothStep(0,1,Max(Here.z-629,13.95f-Here.y)*.39f);
            reach=Lerp(reach,Min(reach,3.16f),transition);
            shoulder*=1-.67f*transition;
        }
        // Smooth foot impacts but keep the horizontal pivot on the character.
        // Rotating shouldn't slide the character across the screen.
        if(!cameraReady)followHeight=pivot.y;
        float rate=Afloat?3.8f:ride!=null?17:body.isGrounded?10:15;
        followHeight=Lerp(followHeight,pivot.y,1-Exp(-rate*dt));
        pivot.y=Clamp(followHeight,pivot.y-.38f,pivot.y+.38f);

        // The player chooses the orientation. Ground clearance, the waterline
        // and obstacles can reposition the eye without turning it.
        float verticalOffset=Sin(angle*Deg2Rad)*reach;
        {
            float floor=flying && Here.y>4?0:ride!=null?(Afloat?.69f:ride.position.y+.42f):Here.y+.33f;
            float above=Max(verticalOffset,(BayIsland.DryVault(Here)?floor:Max(.3f,floor))-pivot.y);
            float below=Min(verticalOffset,-.21f-pivot.y);
            float immersion=swimming || (model==43 && driftingCraft)?SmoothStep(0,1,InverseLerp(1.25f,2.45f,-Here.y)):0;
            verticalOffset=Lerp(above,below,immersion);
        }
        float horizontal=Sqrt(Max(.04f,reach*reach-verticalOffset*verticalOffset));
        // Centre the boom between the jambs on both descending passages.
        if(BayIsland.DryVault(Here) && (Here.z<562 || Here.z>606 || Here.y< -19))shoulder*=.24f;
        var boom=Yaw(yaw)*V(shoulder,verticalOffset,-horizontal);
        float safe=boom.magnitude;
        Vector3 direction=boom/safe;
        var triggers=sailing && !freeLook?QueryTriggerInteraction.Ignore:QueryTriggerInteraction.Collide;
        if(Physics.SphereCast(pivot,.19f,direction,out var hit,safe,WorldMask,triggers))
            safe=Max(.08f,hit.distance-.065f);
        // A pilot floats through the open water, outside the architectural collision mesh.
        // Shorten the boom before the lens enters her face while orbiting in the house.
        if(swimming && actors[3] && (Here-actors[3].position).sqrMagnitude<100)
        {
            var toPilot=actors[3].position+Vector3.up*1.04f-pivot;
            float along=Vector3.Dot(direction,toPilot);
            if(along>0 && along<safe+1)
            {
                float closest=(toPilot-direction*along).magnitude;
                float avoid=1-SmoothStep(0,1,InverseLerp(.67f,1.49f,closest));
                safe=Lerp(safe,Min(safe,Max(.42f,along-1.1f)),avoid);
            }
        }
        // One cast includes the shoulder. It slides toward center as space
        // narrows instead of toggling the entire offset on contact.
        cameraArm=cameraReady && safe>cameraArm?Lerp(cameraArm,safe,1-Exp(-7.5f*dt)):safe;
        eye.transform.SetPositionAndRotation(pivot+direction*cameraArm,look);
        cameraReady=true;
        if(!LiveInput)NeighborLens();
        if(atCasement || casementBlend>0)CasementView(dt);
    }
}
