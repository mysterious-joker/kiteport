using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    BayCreatureMotion lanternCat;
    static readonly Vector3 CatHome=V(-436.3f,9,-847.1f);
    static readonly Vector3[] LanternPath={
        V(-438.8f,9,-849.2f),V(-445,9,-847.5f),V(-449,9,-847),V(-457,9,-845),
        V(-464,9,-844.8f),V(-464,9,-842.2f)};
    int lanternStop=-1;
    bool SpiritNear=>lanternCat!=null && lanternCat.gameObject.activeSelf &&
        (Here-lanternCat.transform.position).sqrMagnitude<10 && (lanternStop<0 || lanternStop>=LanternPath.Length);

    string SpiritPrompt(bool use)
    {
        if(lanternStop<0)
        {
            if(use)
            {
                lanternStop=0;
                if(!progress.metYoru){progress.metYoru=true;Save();}
                Notice("The little star turns west, then waits for you.");
                Chime();
            }
            return "E    Follow the five-tailed star";
        }
        if(use)
        {
            Chime();
            Notice("A kettle sings behind the paper screens.");
        }
        return "E    Listen with the little star";
    }

    void SpiritTick(float dt)
    {
        ResidentTick();
        bool moon=Day>=20 || Day<4.5f;
        bool nearby=(Here-CatHome).sqrMagnitude<85*85;
        if(!nearby || (!moon && (lanternStop<0 || lanternStop>=LanternPath.Length)))
        {
            if(lanternCat!=null && lanternCat.gameObject.activeSelf)lanternCat.gameObject.SetActive(false);
            lanternStop=-1;
            return;
        }
        if(lanternCat==null)lanternCat=BayCreatures.Spirit(bay.root);
        var model=lanternCat.transform;
        if(!model.gameObject.activeSelf)
        {
            model.SetPositionAndRotation(CatHome,Yaw(166));
            model.gameObject.SetActive(true);
        }
        var toVisitor=Here-model.position;toVisitor.y=0;
        bool walking=lanternStop>=0 && lanternStop<LanternPath.Length && toVisitor.sqrMagnitude<8*8;
        float forward=0;
        if(walking)
        {
            var dest=LanternPath[lanternStop];
            var dir=dest-model.position;
            var facing=Quaternion.LookRotation(dir);
            model.rotation=Quaternion.RotateTowards(model.rotation,facing,dt*180);
            forward=2.73f*Clamp01(Vector3.Dot(model.forward,dir.normalized));
            model.position=Vector3.MoveTowards(model.position,dest,dt*forward);
            if((model.position-dest).sqrMagnitude<.003f)lanternStop++;
        }
        else if(toVisitor.sqrMagnitude>.02f)
            model.rotation=Quaternion.RotateTowards(model.rotation,Quaternion.LookRotation(toVisitor),dt*58);
        lanternCat.TrackSpirit(forward,walking?0:Vector3.SignedAngle(model.forward,toVisitor,Vector3.up),dt);
    }
}
