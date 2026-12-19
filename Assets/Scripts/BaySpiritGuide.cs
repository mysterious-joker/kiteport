using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public static Vector3 CatGarden=>V(-457,9,-849.8f);
}

public sealed partial class Fernwake
{
    BayCreatureMotion lanternCat, registerGuardian;
    void NightWatch(float dt)
    {
        // The five-tailed celestial now belongs to the high court. Its
        // circling orbit over the Jade Procession is distinct from Yoru.
        bool visible=(Day>18.5f || Day<5.8f) && (Here-V(1015,215,-1160)).sqrMagnitude<136*136;
        if(!visible)
        {
            if(registerGuardian && registerGuardian.gameObject.activeSelf)
                registerGuardian.gameObject.SetActive(false);
            return;
        }
        if(!registerGuardian)registerGuardian=BayCreatures.Spirit(bay.root);
        float a=.41f*time;
        var p=V(1020+14*Cos(a),222+1.08f*Sin(a*3),-1160+11*Sin(a));
        registerGuardian.transform.SetPositionAndRotation(p,Quaternion.LookRotation(V(-14*Sin(a),3.24f*Cos(a*3),11*Cos(a))));
        if(!registerGuardian.gameObject.activeSelf)registerGuardian.gameObject.SetActive(true);
        registerGuardian.TrackSpirit(1.4f,-18,dt);
    }
    static readonly Vector3 CatHome=V(-436.3f,9,-847.1f);
    static readonly Vector3[] LanternPath={
        V(-437,9,-845),V(-441,9,-845),V(-447,9,-845),V(-457,9,-845),BayIsland.CatGarden,V(-457,9,-845),
        V(-464,9,-844.8f),BayIsland.TeaHouse+V(0,0,-5.048f)};
    int lanternStop=-1;
    bool SpiritNear=>(Day>=20 || Day<4.5f || lanternStop>=0) && lanternCat!=null && lanternCat.gameObject.activeSelf &&
        (Here-lanternCat.transform.position).sqrMagnitude<10 && (lanternStop<0 || lanternStop>=LanternPath.Length);

    string SpiritPrompt(bool use)
    {
        if(lanternStop<0)
        {
            if(use)
            {
                lanternStop=0;
                if(!progress.metYoru){progress.metYoru=true;Save();}
                Notice(Words.Pair("Yoru looks back at you, then trots towards the herbs.","夜罗回头看了看你，向药圃跑去。"));
                Chime();
            }
            return Words.Pair("E    Follow Yoru to the herb garden","E    跟着夜罗去药圃");
        }
        if(use)
        {
            Chime();
            Notice("A kettle sings behind the paper screens.");
        }
        return Words.Pair("E    Listen with Yoru","E    和夜罗一起听");
    }

    void SpiritTick(float dt)
    {
        ResidentTick();
        NightWatch(dt);
        bool moon=Day>=20 || Day<4.5f;
        bool nearby=(Here-CatHome).sqrMagnitude<85*85;
        if(!nearby)
        {
            if(lanternCat!=null && lanternCat.gameObject.activeSelf)lanternCat.gameObject.SetActive(false);
            lanternStop=-1;
            return;
        }
        if(!moon && lanternStop>=LanternPath.Length)lanternStop=-1;
        if(lanternCat==null){lanternCat=BayCreatures.Cat(bay.root);lanternCat.gameObject.SetActive(false);}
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
            dest.y=model.position.y;
            var dir=dest-model.position;
            var facing=Quaternion.LookRotation(dir);
            model.rotation=Quaternion.RotateTowards(model.rotation,facing,dt*180);
            forward=1.96f*Clamp01(Vector3.Dot(model.forward,dir.normalized));
            model.position=Vector3.MoveTowards(model.position,dest,dt*forward);
            if((model.position-dest).sqrMagnitude<.003f)lanternStop++;
        }
        else if(lanternStop<0 && (model.position-CatHome).sqrMagnitude>1.42f)
        {
            // Daybreak. Retrace the same route instead of appearing on the avenue.
            int near=0;
            for(int i=1;i<LanternPath.Length;i++)
                if((model.position-LanternPath[i]).sqrMagnitude<(model.position-LanternPath[near]).sqrMagnitude)near=i;
            var dest=near>0?LanternPath[near-1]:CatHome;
            dest.y=model.position.y;
            model.rotation=Quaternion.RotateTowards(model.rotation,Quaternion.LookRotation(dest-model.position),dt*215);
            forward=1.31f;
            model.position=Vector3.MoveTowards(model.position,dest,dt*forward);
        }
        else if(lanternStop<0 && toVisitor.sqrMagnitude>1.38f && toVisitor.sqrMagnitude<3.7f*3.7f)
        {
            var dest=CatHome+Vector3.ClampMagnitude(Here-CatHome,.89f);
            dest.y=model.position.y;
            var dir=dest-model.position;
            if(dir.sqrMagnitude>.004f)
            {
                model.rotation=Quaternion.RotateTowards(model.rotation,Quaternion.LookRotation(dir),dt*171);
                forward=.85f*Clamp01(Vector3.Dot(model.forward,dir.normalized));
                model.position=Vector3.MoveTowards(model.position,dest,dt*forward);
            }
        }
        else if(toVisitor.sqrMagnitude>.02f)
            model.rotation=Quaternion.RotateTowards(model.rotation,Quaternion.LookRotation(toVisitor),dt*58);
        lanternCat.TrackCat(forward,walking?0:Vector3.SignedAngle(model.forward,toVisitor,Vector3.up),dt);
    }
}
