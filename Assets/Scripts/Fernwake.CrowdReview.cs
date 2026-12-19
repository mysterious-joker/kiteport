using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    IEnumerator CrowdReview(bool live,Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        if(!testRun)throw new InvalidOperationException();
        var before=time;var hours=worldHours;var wasHud=hud;
        Show(Page.Explore);Dismount();hud=false;welcome=false;
        int[] sampleAt={0,5,15,30,45,60};
        foreach(int hour in new[]{8,17,21})
        {
            Place(V(-1623,5.12f,-98),18);
            worldHours=hour+.146f;SetLight();storm=0;
            ResetView();Follow(.1f);
            for(int i=0;i<Faces+2;i++)CrewTick(.033f);
            float start=time;
            int least=int.MaxValue;
            int active=0;
            var last=new Dictionary<Outing,Vector3>();
            foreach(int second in sampleAt)
            {
                if(live)while(time-start<second)yield return null;
                else{
                    while(time-start<second){time+=.10f;CrewTick(.1f);}
                }
                int current=0,moved=0;
                foreach(var path in rounds)if(path.Working(Day) && path.area.SqrDistance(Here)<35*35 &&
                    (path.far && path.far.gameObject.activeInHierarchy || castAt[path.slot]==path && walkers[path.slot]!=null))
                {
                    current++;
                    if(last.TryGetValue(path,out var prev) && (prev-path.current).sqrMagnitude>.25f)moved++;
                    last[path]=path.current;
                }
                if(second>0)least=Min(least,moved);
                active=Max(active,current);
                yield return photo($"Solana{hour:00}_{second:00}");
            }
            check(least>=2 && active>=5,$"Solana {hour}h {(live?"real":"sampled")} minute peak {active} nearby schedules, min {least} moved per interval");
        }
        time=before;worldHours=hours;hud=wasHud;SetLight();
    }
}

sealed partial class BayAudio
{
    AudioSource minstrel;
    int bar;
    float phrase;
    static readonly int[] ReelSteps={0,4,7,9,7,4,-3,0,2,5,9,12,11,7,5,2};
    public void Busking(float dt,float distance)
    {
        if(!notes[(int)Instrument.Nylon] || filmCut!=0 || muted)return;
        if(distance>26){if(minstrel)minstrel.volume=0;return;}
        if(!minstrel)minstrel=Source();
        minstrel.volume=.091f*music*SmoothStep(1,0,InverseLerp(3,26,distance))*(indoors?.24f:1);
        phrase-=dt;
        if(phrase>0)return;
        minstrel.pitch=Pow(2,ReelSteps[bar]/12f);
        minstrel.PlayOneShot(notes[(int)Instrument.Nylon],bar%4==0?1f:.64f);
        bar=(bar+1)%ReelSteps.Length;
        phrase=bar==0?1.1f:bar%3==0?.518f:.26f;
    }
}
