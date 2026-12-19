using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    Transform floe;
    readonly Transform[] frostPath=new Transform[3];
    Vector3 pathFacing;
    int iceCount;
    bool thawWarning;
    float meltAt=-100, crest=-100;
    Vector3 freezePoint;
    bool NearMill=>(Here-BayIsland.Mill).sqrMagnitude<19*19;
    bool SurfaceSpell=>progress.frost && swimming && Here.y> -1.52f;
    void MakeFloe()
    {
        var ice=new BayMesh();
        var snow=C(0xdfffff);var blue=C(0x3296c3);
        ice.Pole(V(0,-.51f,0),Vector3.zero,2.16f,2.6f,blue,12,snow);
        for(int i=0;i<12;i++)
        {
            var arm=Ring(PI*i/6);
            ice.Pole(arm*.19f,arm*2.5f,.032f,.091f,blue,4);
            ice.Pole(arm*2.45f+V(0,-.24f,0),arm*2.59f,.52f,.34f,snow,6);
            for(int s=-1;s<=1;s+=2)
                ice.Pole(arm*1.36f,arm*1.81f+Yaw(90)*arm*s*.39f,.052f,.031f,blue,4);
        }
        floe=ice.Finish("Iru's borrowed ice",bay.root,bay.paint);
        BayIsland.Block(floe,V(0,-.21f,0),V(3.65f,.42f,3.65f));
        BayIsland.Block(floe,V(0,-.21f,0),V(3.65f,.42f,3.65f),Yaw(45));
        floe.gameObject.SetActive(false);
        for(int i=0;i<frostPath.Length;i++)frostPath[i]=Instantiate(floe,bay.root);
    }
    void Melt()
    {
        if(time-crest<.6f && Here.y>freezePoint.y+.01f && (Here-freezePoint).sqrMagnitude<3)
        {
            floe.position=freezePoint;
            floe.gameObject.SetActive(true);
            meltAt=time+18;thawWarning=false;
            for(int j=0;j<frostPath.Length;j++){
                var tile=frostPath[j];
                tile.gameObject.SetActive(j<iceCount);
                tile.SetPositionAndRotation(freezePoint+pathFacing*((j+1)*3.54f),Quaternion.LookRotation(pathFacing));
            }
            crest=-100;
            Notice("Borrowed ice    /    18 seconds until thaw");
        }
        if(!floe.gameObject.activeSelf)return;
        if(!thawWarning && meltAt-time<3){thawWarning=true;Notice(Words.Pair("Ice thinning   /   Three seconds","冰面变薄   /   还有三秒"));}
        if(time>=meltAt){floe.gameObject.SetActive(false);foreach(var tile in frostPath)tile.gameObject.SetActive(false);return;}
        float sink=SmoothStep(0,1,Clamp01(1-(meltAt-time)/2));
        var center=floe.position;
        center.y=.18f-sink*.91f;
        floe.position=center;
        for(int j=0;j<iceCount;j++)frostPath[j].position=center+pathFacing*((j+1)*3.54f);
    }
    bool BorrowHeat()
    {
        if(NearMill && !progress.frost)
        {
            if(!ReadLeaf(3)){Notice("The wheel speaks the language of the tide pilots");return true;}
            progress.frost=true;LogEvent("ice",2,3,"Iru’s wheel taught me to lay a path over water.","水轮教我在水面凝出冰路。");
            tracked=LeafCount==10?-1:NextLeaf;
            Save();
            OpenBook(3);margin=true;
            return true;
        }
        if(!SurfaceSpell)return false;
        var p=V(Here.x,.18f,Here.z);
        // Leave room for the existing floe to melt.
        if(floe.gameObject.activeSelf && (floe.position-p).sqrMagnitude<26)
        {
            Notice("Move clear of the melting ice to cast again");return true;
        }
        if(Physics.CheckBox(p+V(0,.87f,0),V(2.6f,1.55f,2.6f),Quaternion.identity,WorldMask,QueryTriggerInteraction.Ignore))
        {
            Notice("The ice needs open water");return true;
        }
        // Surface in a short arc, then freeze the crest of the wave behind
        // the swimmer. The active capsule still checks clearance overhead.
        if(!SpendSpirit(12))return true;
        pathFacing=Yaw(yaw)*Vector3.forward;
        iceCount=0;
        for(int j=1;j<=frostPath.Length;j++){
            var next=p+pathFacing*(3.54f*j);
            if(Physics.CheckBox(next+Vector3.up*.9f,V(2.4f,1.37f,2.4f),Quaternion.identity,WorldMask,QueryTriggerInteraction.Ignore))break;
            iceCount++;
        }
        floe.rotation=Quaternion.LookRotation(pathFacing);
        crest=time;
        freezePoint=p;
        swimming=wading=false;
        vertical=Sqrt(38*(p.y-Here.y+.46f));
        velocity=Vector3.ClampMagnitude(velocity,1.6f);
        Burst();
        return true;
    }
}
