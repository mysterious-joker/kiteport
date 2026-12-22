using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class BayAudio
{
    AudioSource testAxle,grainAxle,windLion,steelVoice,hallStrings;
    AudioClip raps,cellarRaps;
    AudioClip sole,softSole;
    AudioSource yard,ratchet;
    int lastRap=-1,escapement=-1;
    bool inCourt,onStone,cellar;
    bool KeepFootstep()
    {
        if(!inCourt || !onStone || !sole)return false;
        feet.panStereo=++footprint%2==0?.09f:-.09f;
        feet.pitch=Between(.925f,1.06f);
        feet.PlayOneShot(cellar?softSole:sole,Lerp(.069f,.132f,InverseLerp(1,6.7f,speed)));
        return true;
    }
    void PrepareYard()
    {
        var soleSample=Mono(.42f);
        void Leather(float delay,float amount){
            Mode(soleSample,delay,92,amount,.038f);
            Mode(soleSample,delay,278,.34f*amount,.031f);
            Mode(soleSample,delay+.049f,473,.23f*amount,.023f);
            Mode(soleSample,delay+.052f,1152,.12f*amount,.012f);
        }
        Leather(0,1);
        sole=Sample("Boot · limestone",soleSample);
        Leather(.074f,.31f);Leather(.14f,.14f);
        softSole=Sample("Boot · barrel vault",soleSample);
        var tickSample=Mono(.31f);
        Mode(tickSample,0,887,.47f,.027f);Mode(tickSample,.025f,315,.22f,.055f);
        ratchet=Source();ratchet.clip=Sample("Pawl and arbor",tickSample);
        var bed=Mono(14);
        // The gate yard carries wheel rims, a loose hub and harness bells.
        for(int i=0;i<38;i++){
            float cue=1.17f+i*.221f+.037f*Sin(i*2.7f),gain=Sin(i*PI/38);
            Mode(bed,cue,74,.56f*gain,.058f);
            Mode(bed,cue+.06f,137,.24f*gain,.073f);
            if(i%6==0){Mode(bed,cue,1188,.052f*gain,.139f);Mode(bed,cue,1781,.04f*gain,.18f);}
        }
        yard=Source();yard.clip=Sample("Coach yard · rims on setts",bed);yard.loop=true;
    }
    AudioSource Shaft(string label,float frequency,float partial)
    {
        var a=Source();var d=Mono(2);
        for(int i=0;i<d.Length;i++){
            float t=i*2f*PI/Rate;
            d[i]=(Sin(frequency*t)+.29f*Sin(partial*t)+.12f*Sin((frequency*3+1)*t))*(.67f+.17f*Sin(t*2)+.15f*Sin(t*6));
        }
        a.clip=Sample(label,d);a.loop=true;a.volume=0;return a;
    }
    void PrepareKeep()
    {
        PrepareYard();
        testAxle=Shaft("Relay L · test axle",93,185);
        grainAxle=Shaft("Grain mill · cog wheel",58,232);
        windLion=Shaft("Wind through limestone",68,102);
        steelVoice=Source();
        AudioClip Strike(bool vault){
            var d=Mono(1.26f);
            for(int j=0;j<(vault?5:1);j++){
                float t=j*.089f,amp=Pow(.42f,j);
                Mode(d,t,161,amp,.11f);Mode(d,t,403,.64f*amp,.19f);Mode(d,t,1016,.26f*amp,.34f);
            }
            return Sample(vault?"Coupling · stone return":"Courtyard sword",d);
        }
        raps=Strike(false);cellarRaps=Strike(true);
        var song=Mono(8);
        int k=0;
        foreach(float f in new[]{330,392,494,523,494,392,370,330,294,370,392,494,440,392,370,294}){
            Mode(song,.5f*k,f,.55f,.21f,.076f);
            Mode(song,.5f*k++,f*2,.12f,.16f,.095f);
        }
        hallStrings=Source();hallStrings.clip=Sample("The pass · dusk rehearsal",song);hallStrings.loop=true;hallStrings.volume=0;
    }
    internal void QuietKeep()
    {
        inCourt=false;
        if(!testAxle)return;
        if(yard.isPlaying)yard.Stop();
        if(testAxle.isPlaying)testAxle.Stop();
        if(grainAxle.isPlaying)grainAxle.Stop();
        if(windLion.isPlaying)windLion.Stop();
        if(hallStrings.isPlaying)hallStrings.Stop();
    }
    internal void WindPass(Vector3 p,float speed,float phase,bool inside,float t,float day)
    {
        if(!testAxle)PrepareKeep();
        float Near(float x,float z,float radius)=>1-SmoothStep(0,1,new Vector2(p.x-x,p.z-z).magnitude/radius);
        void BedAt(AudioSource a,float volume){
            a.volume=volume;
            if(volume>.001f){if(!a.isPlaying)a.Play();}
            else if(a.isPlaying)a.Stop();
        }
        inCourt=true;cellar=p.y<-.61f;
        onStone=Abs(p.x)<49 && p.z> -53 && p.z<77 && (p.y<5.9f || p.y>=17.47f || p.z>39 || p.z<24);
        BedAt(yard,day>=7 && day<17?.052f*Near(28,-18,32)*(inside?.14f:1):0);
        int notch=FloorToInt(t*1.2f+.5f);
        float clockRange=(p-new Vector3(0,26,54)).magnitude;
        if(escapement!=notch && clockRange<12){
            ratchet.pitch=notch%2==0?.82f:1.12f;
            ratchet.volume=.079f*(1-clockRange/12);ratchet.Play();
        }
        escapement=notch;
        testAxle.pitch=.6f+.4f*speed;
        BedAt(testAxle,.14f*speed*Max(Near(0,0,19),Near(76,-51,28)));
        BedAt(grainAxle,.08f*Near(-76,-67,37));
        BedAt(windLion,(.045f+.079f*Pow(.5f+.5f*Sin(t*.69f),2))*Near(0,-35,66)*(inside?.07f:1));
        float fromMusic=(p-new Vector3(-27,6,32)).magnitude;
        BedAt(hallStrings,day>=16 && day<22?.072f*(1-SmoothStep(0,1,fromMusic/29))*(inside?1:.18f):0);
        int beat=FloorToInt(phase/.72f);
        if(beat!=lastRap && speed<.01f && beat<3 && Near(0,0,19)>0)
            steelVoice.PlayOneShot(p.y< -4?cellarRaps:raps,Near(0,0,19)*(p.y< -4?.43f:.27f));
        lastRap=speed>.01f?-1:beat;
    }
}
