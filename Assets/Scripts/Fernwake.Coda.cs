using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    const float CodaLength=15;
    float CodaTime=>Clamp01((time-finaleAt)/CodaLength);
    bool Answered=>progress.ending==1;
    void WatchReply()
    {
        if(progress.ending==0)return;
        finaleAt=time;
        soundscape?.Refrain(Answered);
        Show(Page.Coda);
    }
    void EchoCamera()
    {
        // An optional memory in the last leaf. Leave the explorer, free look
        // and all vehicle controls where the player put them.
        float t=SmoothStep(0,1,CodaTime);
        Vector3 at,look;
        if(Answered)
        {
            Vector3 craft=replyVessel.position;
            Vector3 offset=Yaw(115-93*t)*V(0,12+13*t,-39-21*t);
            at=craft+offset;
            look=craft+V(0,1.6f,0);
        }
        else
        {
            var centre=Stations[9].at;
            at=centre+Yaw(121+92*t)*V(0,4+68*t,12+117*t);
            look=centre+V(0,4+12*t,0);
        }
        eye.transform.SetPositionAndRotation(at,Quaternion.LookRotation(look-at));
        if(CodaTime>=1)Show(Page.Explore);
    }
    void CodaCaption()
    {
        float f=CodaTime;
        string line=Answered?
            f<.34f?"For two million years, the last ship of the sounders waited for an answer.":
            f<.69f?"It came from a child on a hill above the sea.":"On the far side of the dark, a light blinked twice.":
            f<.34f?"I kept the line open. I had forgotten the sound of her laugh.":
            f<.69f?"We counted to three together, the way we used to.":"On the fourth beat, the mountain sang.";
        Fill(new Rect(0,0,width,55),basalt);
        Fill(new Rect(0,height-76,width,76),basalt);
        Text(26,0,550,55,"THE SECOND SKY     /     "+(Answered?"THE REPLY":"STAY ON THE LINE"),15,gilt,true);
        Text(32,height-76,width-64,76,line,19,paper,false,TextAnchor.MiddleCenter);
        if(Button(width-144,10,123,35,"Esc    Skip"))Show(Page.Explore);
        float fade=1-Clamp01(Min(f,1-f)*16);
        if(fade>0)Fill(new Rect(0,0,width,height),new Color(.013f,.025f,.06f,fade));
    }
}
