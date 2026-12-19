using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public static readonly Vector3 SandCourt=V(-1654,5.1f,-252);
    public Transform volleyBall,volleyTarget,volleyPartner;

    void BeachVolley(BayMesh sand,BayMesh cloth)
    {
        var p=SandCourt;
        sand.Box(p-V(0,.13f,0),V(10,.26f,18),C(0xf2d19b));
        for(int side=-1;side<=1;side+=2)
        {
            MStrip(cloth,p+V(4*side,.014f,0),Vector3.forward,16,.113f,Jade);
            MStrip(cloth,p+V(0,.014f,8*side),Vector3.right,8,.113f,Jade);
            Vector3 post=p+V(4.56f*side,0,0);
            sand.Pole(post,post+V(0,2.79f,0),.094f,.094f,Porcelain,8);
            sand.Pole(post,post+V(0,1.3f,0),.18f,.176f,Coral,9);
            var high=post+V(0,2.8f,0);
            cloth.Face(high,high-V(0,.47f,0),high+V(.72f,-.24f,0),high,Coral);
        }
        for(int i=0;i<=8;i++)
            cloth.Box(p+V(0,1.18f+.14f*i,0),V(9.14f,i==8?.097f:.019f,.019f),i==8?Porcelain:Jade);
        for(int k=-30;k<=30;k++)
            cloth.Box(p+V(k*.151f,1.74f,0),V(.018f,1.12f,.018f),Jade);
        Block(root,p+V(0,1.74f,0),V(9.12f,1.18f,.071f));

        volleyPartner=BayCreatures.Otter(root);
        volleyPartner.SetPositionAndRotation(p+V(0,0,5.8f),Yaw(180));
        Block(volleyPartner,V(0,.69f,0),V(.67f,1.38f,.66f));
        var ball=new BayMesh();
        for(int j=0;j<12;j++)
        for(int i=0;i<24;i++)
        {
            Vector3 Seam(int u,int v)
            {
                float angle=v*PI/12;
                return .171f*(Ring(u*PI/12+.69f*Cos(angle))*Sin(angle)+Vector3.up*Cos(angle));
            }
            Color color=(i/3)%2==0?Porcelain:(i<12?Coral:Jade);
            ball.Face(Seam(i,j),Seam(i,j+1),Seam(i+1,j+1),Seam(i+1,j),color);
        }
        volleyBall=ball.Finish("Sun Coral • match ball",root,paint);
        volleyBall.position=p+V(0,.18f,-5.8f);
        var marker=new BayMesh();
        for(int k=0;k<32;k++)
        {
            var a=Ring(k*PI/16);var b=Ring((k+1)*PI/16);
            marker.Face(a*.83f,b*.83f,b,a,Mint);
        }
        volleyTarget=marker.Finish("Volley • landing spot",root,signalMaterial,false,false);
        volleyTarget.gameObject.SetActive(false);
    }
}

public sealed partial class Fernwake
{
    bool rallyLive,rallyIncoming;
    int rallyReturns,rallyBest;
    float rallyTime,rallySpan;
    Vector3 rallyStart,rallyEnd;

    string VolleyPrompt(bool use)
    {
        var p=Here-BayIsland.SandCourt;
        if(Abs(p.y)>1.8f)return "";
        if(!rallyLive)
        {
            if(p.z> -2.4f || p.z< -8.4f || Abs(p.x)>4.13f)
                return "Beach volley    /    Serve from the south court";
            if(use)
            {
                rallyReturns=0;
                rallyLive=true;
                VolleySend(Here+V(0,1.38f,.35f),false);
            }
            return "E    Serve to Soli    /    Five returns earn 300 coins    /    Best "+rallyBest;
        }
        Vector3 delta=bay.volleyBall.position-Here;
        bool reach=rallyIncoming && rallyTime>rallySpan*.7f &&
            delta.x*delta.x+delta.z*delta.z<3.55f && delta.y<3.2f && delta.y>.18f;
        if(use && reach)
        {
            rallyReturns++;
            rallyBest=Max(rallyBest,rallyReturns);
            if(rallyReturns%5==0)
            {
                progress.coins+=300;
                Save();Chime();Notice("Five returns    /    300 coins");
            }
            VolleySend(bay.volleyBall.position,false);
        }
        return (reach?"E    Return now":rallyIncoming?"Reach the mint ring":"Watch for the return")+
            "    /    Rally "+rallyReturns;
    }

    void VolleySend(Vector3 from,bool incoming)
    {
        rallyIncoming=incoming;
        rallyTime=0;
        rallySpan=Max(1.22f,1.5f-rallyReturns*.024f);
        rallyStart=from;
        float lane=incoming?2.62f*Sin(rallyReturns*1.77f):1.96f*Sin(1+rallyReturns*2.46f);
        rallyEnd=BayIsland.SandCourt+V(lane,incoming?1.34f:1.52f,incoming?-5.8f:5.41f);
        bay.volleyTarget.gameObject.SetActive(incoming);
        bay.volleyTarget.position=rallyEnd-V(0,1.308f,0);
        soundscape?.VolleyHit();
    }

    void VolleyReset()
    {
        rallyLive=false;
        bay.volleyBall.position=BayIsland.SandCourt+V(0,.18f,-5.8f);
        bay.volleyTarget.gameObject.SetActive(false);
        bay.volleyPartner.position=BayIsland.SandCourt+V(0,0,5.8f);
    }

    void VolleyTick(float dt)
    {
        Vector3 p=Here-BayIsland.SandCourt;
        if(Abs(p.x)>5.86f || Abs(p.y)>1.78f || p.z>0 || p.z< -10 || flying || ride!=null)
        {
            VolleyReset();return;
        }
        rallyTime+=dt;
        float u=rallyTime/rallySpan;
        bay.volleyBall.position=Vector3.LerpUnclamped(rallyStart,rallyEnd,u)+
            Vector3.up*(4.905f*rallyTime*(rallySpan-rallyTime));
        bay.volleyBall.Rotate(487*dt,132*dt,0);
        if(!rallyIncoming)
        {
            var aim=rallyEnd+V(0,-1.52f,.39f);
            bay.volleyPartner.position=Vector3.MoveTowards(bay.volleyPartner.position,aim,dt*4.2f);
            if(u>=1)VolleySend(rallyEnd,true);
        }
        else if(bay.volleyBall.position.y<BayIsland.SandCourt.y+.17f)
        {
            Notice("Rally    /    "+rallyReturns+" returns    /    Best "+rallyBest);
            VolleyReset();
        }
    }
}

sealed partial class BayAudio
{
    public void VolleyHit()
    {
        if(!muted && filmCut==0)effects.PlayOneShot(ScoreSample(Desk.Drum),.12f);
    }
}
