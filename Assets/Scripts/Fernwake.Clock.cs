using UnityEngine;
using static BayMesh;
using static BayIsland;
using static UnityEngine.Mathf;
using static Words;

public sealed partial class Fernwake
{
    float comparisonAt;
    string LostTime=>Pair("One twelfth of a second. Even a watch with no gears falls behind inside this tower. The archive jumps from 31 Dec 418 to 1 Jan 420. Year 419 was cut out.","十二分之一秒。就算是没有齿轮的表，进了钟楼也会变慢。档案从418年12月31日跳到420年1月1日。419年整年都被裁掉了。");
    void CompareHands(int answer)
    {
        if(answer!=1)
        {
            Ask(names[0],Pair("Both hands started at twelve. Look for the one that travelled the shorter arc.","两根指针都是从十二点出发的。哪一根走过的弧线短？"),_=>Clockwork(),Pair("Replay","再看一次"));return;
        }
        progress.clockProof=true;
        LogEvent("archive.year",16,0,"After the repair, only the inside watch lost 1/12 s per day. A different gap in the dated archive skips all of 419.","修表后，只有塔内的表每天仍慢十二分之一秒。档案里另有断层，整段419年不见了。");
        Save();
        Ask(names[0],LostTime,null);
    }
    void TwinWatches()
    {
        float ratio=Ease(0,2.4f,Time.unscaledTime-comparisonAt);
        for(int i=0;i<2;i++)
        {
            float x=width/2-136+272*i,y=height-454;
            Disc(x,y,95,gilt);Disc(x,y,91,basalt);Engrave(new Vector2(x,y),78,78,0,patina);
            Vector2 center=new(x,y);
            Vector2 Pt(float ticks,float scale)=>center+scale*new Vector2(Sin(ticks*PI/30),-Cos(ticks*PI/30));
            for(int k=0;k<60;k++)Line(Pt(k,k%5==0?64:71),Pt(k,77),k%5==0?3:1,gilt);
            Line(center,Pt((26-10*i)*ratio,68),4,paper);
            Disc(x,y,7,patina);
            Plate(x-104,y+100,208,35,basalt,12);
            Text(x-99,y+100,198,35,i==0?Pair("Outside   /   Fine Time","塔外   /   钟表铺"):Pair("Inside   /   Old Clock","塔内   /   古钟楼"),16,gilt,true,TextAnchor.MiddleCenter);
        }
    }

    readonly Figure[] scholars=new Figure[2];
    static readonly Vector2[] afterClass={
        new(29,-293),new(27,-293),new(27,-310.5f),new(20,-310.5f),new(20,-318),
        new(14.5f,-318),new(5,-318),new(3.5f,-323),new(1.08f,-328),new(1.08f,-359),new(6,-363),new(6,-365)
    };
    void PrepareStudents()
    {
        for(int i=0;i<2;i++)scholars[i]=Neighbor(i==0?8:3,"Astronomy student",AureliaLens,0,.74f+.045f*i,true,true);
    }
    void StudentsHome(float dt)
    {
        for(int i=0;i<2;i++)
        {
            float distance=(Day-16)*69-i*1.31f;
            var student=scholars[i];
            var tr=student.actor;
            bool active=distance>=0 && distance<93 && At(AureliaFountain,117);
            if(!active){if(tr.gameObject.activeSelf)tr.gameObject.SetActive(false);continue;}
            for(int j=1;j<afterClass.Length;j++)
            {
                var from=afterClass[j-1];
                var direction=afterClass[j]-from;
                if(distance>=direction.magnitude && j<afterClass.Length-1){distance-=direction.magnitude;continue;}
                var p=from+direction.normalized*Min(distance,direction.magnitude);
                tr.position=V(p.x+.48f*i,p.y< -323?4.057f:p.y< -313?4.076f:4.032f,p.y);
                tr.rotation=Quaternion.Slerp(tr.rotation,Quaternion.LookRotation(V(direction.x,0,direction.y)),dt==0?1:1-Exp(-dt*12));
                if(!tr.gameObject.activeSelf)tr.gameObject.SetActive(true);
                student.Perform(dt,false,distance<direction.magnitude?.93f:0);
                break;
            }
        }
    }
}
