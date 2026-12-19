using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    float fallDistance,restAt,checkpointIn,previousSpirit,injuryAt=-10;
    bool glideLock;
    bool Surging=>progress.surge>0;
    bool SpendSpirit(float amount)
    {
        if(Surging)return true;
        if(progress.spirit<amount)
        {
            Notice(Pair("Low spirit. Breathe on land, eat a star pear or rest at home.","灵力不足。在陆地上调息，吃星梨，或回家休息。"));return false;
        }
        progress.spirit=Max(0,progress.spirit-amount);
        return true;
    }
    void RefillBoth(){progress.spirit=progress.health=100;glideLock=false;}
    void ActivePlay(float elapsed)
    {
        if(page!=Page.Explore || welcome || film!=0 || sailing || elapsed<=0)return;
        // Count elapsed play, independent of physics substeps, time of day and film length.
        if(Surging)
        {
            progress.surge=System.Math.Max(0,progress.surge-elapsed);
            progress.spirit=100;
            if(!Surging){Notice(Pair("The light faded. Spirit is full.","光芒散去，灵力充盈。"));Save();}
        }
        else if(flying)
        {
            previousSpirit=progress.spirit;
            float cost=velocity.magnitude>24?1.24f:velocity.sqrMagnitude>4?.49f:.24f;
            progress.spirit=Max(0,progress.spirit-cost*elapsed);
            if(previousSpirit>20 && progress.spirit<=20)Notice(Pair("Low spirit   /   Choose a landing spot","灵力快用完了，找个地方着陆"));
            if(progress.spirit==0 && !glideLock)
            {
                glideLock=descending=true;
                Notice(Pair("Gliding   /   Steer toward land or water","滑翔中   /   控制方向，落在水面或地面"));
            }
        }
        else
        {
            glideLock=false;
            if((body.isGrounded || swimming || seated || ride!=null) && progress.spirit<24)
                progress.spirit=Min(24,progress.spirit+elapsed*(swimming?.7f:2.8f));
        }
        if(ride!=null || swimming || Sledding || flying)fallDistance=0;
        if(flying && CanLift)LogEvent("flight",8,3,"For a moment I thought it was the valley sinking.","有一瞬间，我还以为是山谷在下沉。");
        if(!flying && !swimming && !Sledding && ride==null && body.isGrounded && !seated && Here.y>1 && !bay.InAureliaRoom(Here)
            && Physics.Raycast(Here+Vector3.up*.32f,Vector3.down,out var surface,.63f,WorldMask) && surface.normal.y>.78f
            && !Physics.CheckSphere(Here+Vector3.up*.87f,.36f,WorldMask,QueryTriggerInteraction.Ignore))
        {
            if(!progress.hasSafe || (Here-progress.safe).sqrMagnitude>9)
            {progress.hasSafe=true;progress.safe=Here;}
        }
        JourneyTick();
        DustTrail();
        FieldLife();
        checkpointIn-=elapsed;
        if(checkpointIn<=0){checkpointIn=12;Save();}
    }
    void AssessLanding(float y,float speed,bool contact)
    {
        if(swimming || flying || climbing || Sledding || ride!=null || sailing || speed>=0 || page!=Page.Explore)
        {fallDistance=0;return;}
        fallDistance+=Max(0,y-Here.y);
        if(!contact)return;
        float drop=fallDistance;
        fallDistance=0;
        if(drop<4.4f || speed> -10.5f)return;
        float hurt=Min(100,Ceil((drop-4)*7.1f));
        progress.health=Max(0,progress.health-hurt);
        injuryAt=Time.unscaledTime;
        if(progress.health==0)
        {
            velocity=Vector3.zero;vertical=-1;restAt=Time.unscaledTime;
            Show(Page.Recovery);soundscape?.GateCall(1);
        }
        else Notice(Pair($"Hard landing   −{hurt:0} health",$"重摔   生命 −{hurt:0}"));
        Save();
    }
    void SafeRecovery(bool home)
    {
        bool safe=!home && progress.hasSafe && Physics.Raycast(progress.safe+Vector3.up*.65f,Vector3.down,out var floor,1.1f,WorldMask)
            && floor.normal.y>.73f && !Physics.CheckCapsule(progress.safe+Vector3.up*.34f,progress.safe+Vector3.up*1.24f,.22f,WorldMask,QueryTriggerInteraction.Ignore);
        Show(Page.Explore);Place(safe?progress.safe:BayIsland.AureliaBed,safe?yaw:90);
        if(home)RefillBoth();
        else{progress.health=50;progress.spirit=Max(35,progress.spirit);}
        glideLock=false;soundscape?.GateCall(0);Save();
    }
    void GoHome()
    {
        if(sailing || Sledding || flying || InTestDrive || ride!=null || !body.isGrounded && !seated)
        {
            Show(Page.Explore);Notice(Pair("Stand on solid ground before returning home.","请先站到安全的地面上再回家。"));return;
        }
        if(seated)Stand();
        Show(Page.Explore);Place(BayIsland.AureliaBed,90);
        Notice(Pair("E    Rest to restore both reserves","E   休息可恢复生命和灵力"));
    }
    void BeginRest(){restAt=Time.unscaledTime;Show(Page.Repose);}
    void FinishRest()
    {
        if(page!=Page.Repose)return;
        Advance(.5f);RefillBoth();Show(Page.Explore);SetLight();Save();
        Notice(Pair("Thirty minutes later   /   Rested","半小时后   /   神清气爽"));
    }
    void RecoveryTick(Keyboard k)
    {
        float t=Time.unscaledTime-restAt;
        if(page==Page.Repose)
        {
            SunAt(Day+.5f*Clamp01(t/2.3f));
            if(t>=2.3f || k!=null && (k.escapeKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))FinishRest();
        }
        else if(k!=null && t>.4f)
        {
            if(k.digit1Key.wasPressedThisFrame)SafeRecovery(false);
            else if(k.digit2Key.wasPressedThisFrame)SafeRecovery(true);
        }
    }
    void RecoveryHud()
    {
        float x=(width-640)/2,y=(height-334)/2,t=Time.unscaledTime-restAt;
        if(page==Page.Repose)
        {
            Fill(new Rect(0,0,width,height),new Color(.86f,.53f,.18f,.26f*Sin(PI*Clamp01(t/2.3f))));
            Hint(Pair("Resting at home   ·   30 min   /   Space   Skip","在家小憩   ·   半小时   /   空格跳过"),height-100,500,paper);
            return;
        }
        Fill(new Rect(0,0,width,height),new Color(.04f,.076f,.15f,.76f));
        Plate(x,y,640,334,basalt);
        for(int i=11;i>0;i--)Disc(x+320,y+72,11+i*5,new Color(1,.74f,.24f,.047f*Clamp01(t)));
        for(int i=0;i<4;i++)Fill(new Rect(x+298+i%2*24,y+43+i/2*31,20,26),Color.Lerp(sea,gilt,Clamp01(t)),2);
        Text(x,y+122,640,46,Pair("The Echo of Home","故乡的回声"),29,paper,true,TextAnchor.MiddleCenter);
        Text(x,y+172,640,39,Pair("A light in my window. Someone is waiting.","卧室的窗户还亮着。有人在等我。"),17,patina,false,TextAnchor.MiddleCenter);
        if(Button(x+31,y+244,278,49,Pair("1   Safe ground · 50 health","1   安全地点 · 50 生命"),true))SafeRecovery(false);
        else if(Button(x+330,y+244,278,49,Pair("2   Home · Full recovery","2   回家 · 完全恢复")))SafeRecovery(true);
    }
    void VitalHud()
    {
        float x=24,y=188;
        bool flash=Time.unscaledTime-injuryAt<.45f;
        Plate(x,y,219,Surging?97:71,tint,15);
        for(int j=0;j<2;j++)
        {
            float v=j==0?progress.health:progress.spirit, a=y+8+j*28;
            Color c=j==0?flash?paper:C(0xff7872):C(0x69bdfd);
            if(j==0){Disc(x+14,a+9,4,c);Disc(x+20,a+9,4,c);for(int n=0;n<6;n++)Fill(new Rect(x+11+n,a+11+n,12-2*n,1.4f),c);}
            else {Disc(x+17,a+12,7,c);Disc(x+17,a+12,3,ink);}
            Text(x+30,a,54,24,j==0?Pair("Health","生命"):Pair("Spirit","灵力"),13,paper,true);
            Fill(new Rect(x+86,a+8,81,8),ink,4);
            Fill(new Rect(x+86,a+8,.81f*v,8),c,4);
            Text(x+170,a,37,24,CeilToInt(v).ToString(),13,paper,true,TextAnchor.MiddleRight);
        }
        if(Surging)
        {
            int sec=(int)System.Math.Ceiling(progress.surge);
            Text(x+13,y+62,195,26,Pair($"Fragment surge    {sec/60}:{sec%60:00}",$"石片涌能    {sec/60}:{sec%60:00}"),14,patina,true);
        }
        if(previewCast && ReadLeaf(0))
        {
            bool ice=SurfaceSpell;
            Plate(width*.5f-253,85,506,42,tint,12);
            Text(width*.5f-246,85,492,42,ice?
                Pair("Release G   ·   Lay ice ahead for 18s     /     Esc   Cancel","松开 G  在前方凝出 18 秒冰路    /    Esc  取消"):
                Pair("Release G   ·   Read nearby traces     /     Esc   Cancel","松开 G  读取附近的痕迹    /    Esc  取消"),16,paper,true,TextAnchor.MiddleCenter);
            if(ice){
                for(int j=1;j<=3;j++){
                    var v=eye.WorldToScreenPoint(V(Here.x,.18f,Here.z)+Yaw(yaw)*Vector3.forward*(3.54f*j));
                    if(v.z<=0)continue;
                    float dx=v.x*width/Screen.width,dy=(1-v.y/Screen.height)*height;
                    Disc(dx,dy,8,C(0xbaf4ff));Disc(dx,dy,5,tint);
                }
            }
        }
        if(ReadLeaf(0) && !flying && ride==null && !building)
            Text(x+6,y+(Surging?98:72),203,23,Surging?Pair("G   /   Free","G   /   免消耗"):SurfaceSpell?Pair("G   Frostpath   −12","G   凝冰   −12"):Pair("G   Echo   −6","G   回声   −6"),14,ink,true);
    }
}
