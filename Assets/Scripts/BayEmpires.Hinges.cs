using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public void NightRiverPose(float open,float flood,float east,float nearChest,float farChest,float boat,float t,float tilt,float sunTest)
    {
        var a=empires;
        a.southSlab.position=V(620,-13+4.46f*open,607);
        a.diskArm.localRotation=Yaw(-90*SmoothStep(0,1,east*2.8f)+sunTest);
        a.eastSlab.position=V(630,-24+4.42f*SmoothStep(0,1,InverseLerp(.20f,1,east)),644);
        a.scaleBeam.localRotation=Quaternion.Euler(0,0,13*tilt);
        a.balanceLeft.position=a.scaleBeam.TransformPoint(V(-1.41f,0,0));
        a.balanceRight.position=a.scaleBeam.TransformPoint(V(1.41f,0,0));
        a.extraStones.gameObject.SetActive(open>.02f);
        a.extraStones.position=a.balanceRight.position;
        a.caskets[0].localRotation=Quaternion.Euler(104*nearChest,0,0);
        a.caskets[1].localRotation=Quaternion.Euler(104*farChest,0,0);
        a.raft.position=V(592-1.82f*flood,-26+.45f*flood,648.7f);
        for(int i=0;i<5;i++)
        {
            float u=SmoothStep(0,1,Clamp01(flood*1.8f-.18f*i));
            var goal=a.raft.position+V(.74f*(i-2),2.46f,-.58f);
            a.riverLights[i].localScale=Vector3.one*SmoothStep(0,1,InverseLerp(.66f,1,u));
            a.wisps[i].position=Vector3.Lerp(a.sleepers[i],goal,u)+
                V(.10f*Sin(t+i),.16f*Sin(t*1.64f+i)+2.28f*Sin(PI*u),.06f*Cos(t+2*i));
            a.wisps[i].localRotation=Yaw(74*(1-u)+12*Sin(t+i));
        }
        a.boatShade.position=V(676-boat*4,-36.13f+boat*(2.02f+.15f*Sin(1.4f*t)),644);
        a.boatShade.localRotation=Quaternion.Euler(0,90-169*boat,4*Sin(t)*boat);
    }
}
