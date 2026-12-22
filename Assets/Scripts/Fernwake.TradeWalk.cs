using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    readonly Figure[] haulage=new Figure[8];

    // Existing neighbour rigs. Fit at most one extra walker per frame and
    // derive the routes from world time even after turning away and returning.
    void TradeWalk(float dt)
    {
        bool fitted=false;
        for(int j=0;j<haulage.Length;j++)
        {
            Vector3 origin=j<3?BayIsland.Slip:j<6?V(-1270,16,-1382):j==6?V(-1340,14,537):V(220,17,-432);
            var person=haulage[j];
            if((origin-Here).sqrMagnitude>117*117)
            {
                if(person!=null && person.actor.gameObject.activeSelf)person.actor.gameObject.SetActive(false);
                continue;
            }
            bool goods=j is 1 or 4 or 7;
            if(person==null)
            {
                if(fitted)continue;
                fitted=true;
                person=haulage[j]=Neighbor((j+3)%8,"Trade route",origin,0,guest:true);
                if(goods)person.MarketBasket().gameObject.SetActive(true);
            }
            var actor=person.actor;
            var pos=origin;float yaw=0,walk=1;
            if(j==0)
            {
                float u=Repeat(time,36);
                float shift=1-Ease(6.6f,10.6f,u)+Ease(24,28,u);
                pos+=V(Lerp(-2.82f,-2.05f,shift),0,Lerp(4.5f,.49f,shift));
                walk=shift>0&&shift<1?1:0;
                yaw=walk>.1f?(u<16?0:170):shift<.1f?-90:180;
            }
            else if(j==1)
            {
                float u=Repeat(time,30);
                pos+=V(.21f,0,Lerp(-9.4f,6.17f,Ease(0,14,u)-Ease(15,29,u)));
                yaw=u<14?0:180;
                if(u>=14&&u<15||u>=29)walk=0;
            }
            else if(j==2)
            {
                float u=Repeat(time,17);
                pos+=V(.8f,4.28f,1.08f+PingPong(u,8.5f)*.8f);
                yaw=u<8.5f?0:180;walk=.69f;
            }
            else if(j<6)
            {
                float u=Repeat(time*1.23f+1.78f*j,80);
                float z=PingPong(u,40)-21;
                pos+=V((j-4)*.96f+1.56f*Sin((z+31)*.16f),0,z);
                yaw=(u<40?0:180)+14*Cos((z+31)*.16f);
            }
            else if(j==6)
            {
                float u=Repeat(time,7.8f);
                pos+=V(1.29f,0,1.09f-PingPong(u,3.9f));
                yaw=u<3.9f?180:0;
            }
            else
            {
                float u=Repeat(time,15);
                pos+=V(2.4f-PingPong(u,7.5f),0,-1.38f);
                yaw=u<7.5f?-90:90;
            }
            actor.SetPositionAndRotation(pos,actor.gameObject.activeSelf?Quaternion.Slerp(actor.rotation,Yaw(yaw),1-Exp(-9*dt)):Yaw(yaw));
            if(!actor.gameObject.activeSelf)actor.gameObject.SetActive(true);
            person.Perform(dt,false,walk,true);
            if(goods)person.CarryMarket();
            if(j==0&&walk==0&&yaw==180)person.CarryMarket();
        }
    }
}
