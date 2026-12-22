using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    bool muted;
    float musicVolume=.8f;
    BayAudio soundscape;

    void SetupSounds()
    {
        soundscape=new BayAudio(transform);
        SetMuted(muted);
        SetMusicVolume(musicVolume);
        StartCoroutine(soundscape.Prepare());
    }
    // Keep the score audible while the player adjusts sound in the pause menu.
    void LateUpdate() => soundscape?.Schedule();
    void OnDestroy()
    {
        DetachDeveloperInput();
        soundscape?.Dispose();
        if(swellGrid)Destroy(swellGrid);
    }
    void SetMuted(bool value)
    {
        muted=value;
        soundscape?.Mute(value);
    }
    void SetMusicVolume(float normalized)
    {
        musicVolume=Clamp01(normalized);
        soundscape?.SetMusic(musicVolume);
    }
    void UpdateSound(float dt,bool indoors,bool swimming,float movementSpeed,
                     float beachDistance,float fallsDistance,float daylight)
        {
        bool dry=BayIsland.DryVault(Here);
        soundscape?.Mix(dt,indoors||dry,swimming,movementSpeed,dry?99:beachDistance,fallsDistance,daylight,dry?7:Here.y,storm,flightBlend,Afloat?Abs(mph)/16f:0);
    }
    void StepSound(bool pier) => soundscape?.Step(pier);
    void Chime() => soundscape?.Chime();
    void Splash() => soundscape?.Splash();
}

// Bake a small bank of acoustic samples over the first few frames. All continuous
// playback, resampling, stereo mixing and note scheduling use Unity's native mixer.
sealed partial class BayAudio
{
    const int Rate=24000;
    const int Polyphony=16;
    const int Variants=4;
    const double Eighth=30.0/76.0;
    enum Surface { Grass, Cedar, Sand }
    enum Instrument { Felt, Nylon, Bass, Reed }
    readonly AudioSource[] voices=new AudioSource[Polyphony];
    readonly double[] voiceEnds=new double[Polyphony];
    readonly float[] levels=new float[Polyphony];
    readonly AudioClip[] notes=new AudioClip[4];
    readonly AudioClip[,] steps=new AudioClip[3,Variants];
    readonly AudioClip[] wash=new AudioClip[3];
    readonly List<AudioClip> samples=new();
    readonly List<AudioSource> sources=new();
    readonly GameObject bus;
    readonly AudioSource leaves, waves, falls, wildlife, feet, effects, water;
    readonly System.Random variation=new(4103);
    AudioClip cue,plunge,bird,cricket,replySong,choirSong;
    readonly AudioSource gateBell;
    readonly AudioClip[] gateCalls=new AudioClip[3];
    bool muted,indoors,swimming,wet;
    int footprint,stroke,tick;
    float music,room,day=1,speed,untilBird=3.7f,untilStroke;
    double nextNote;

    public BayAudio(Transform parent)
    {
        bus=new GameObject("Fernwake sound");
        bus.transform.SetParent(parent,false);
        gateBell=Source();
        leaves=Source(); waves=Source(); falls=Source();
        wildlife=Source(); feet=Source(); effects=Source(); water=Source();
    }

    AudioSource Source()
    {
        var src=bus.AddComponent<AudioSource>();
        src.playOnAwake=false;
        src.spatialBlend=0;
        src.mute=muted || filmCut!=0;
        sources.Add(src);
        return src;
    }

    public void Dispose()
    {
        foreach(var clip in samples) if(clip) Object.Destroy(clip);
    }

    public void Mute(bool value)
    {
        muted=value;
        ApplyBusMute();
    }

    public void SetMusic(float value)
    {
        music=value;
        MixOrchestra(AudioSettings.dspTime);
        for(int i=0;i<Polyphony;i++)
            if(voices[i]) voices[i].volume=music*levels[i];
    }

    public IEnumerator Prepare()
    {
        for(int n=0;n<Variants;n++)
        {
            for(int s=0;s<3;s++) steps[s,n]=Footfall((Surface)s,n);
            if(n<3) wash[n]=Water(n);
            yield return null;
        }
        cue=Bell();
        plunge=Water(3);
        yield return null;
        for(int i=0;i<notes.Length;i++)
        {
            for(int v=4*i;v<4*i+4;v++) voices[v]=Source();
            notes[i]=Note((Instrument)i);
            yield return null;
        }
        nextNote=AudioSettings.dspTime+.16;
        // Spread instrument preparation over several frames. An immediate
        // opening can request a particular voice earlier through ScoreSample.
        for(int i=0;i<library.Length;i++)
        {
            if(library[i])continue;
            ScoreSample((Desk)i);
            yield return null;
        }
        bird=Call(true);
        cricket=Call(false);
        yield return null;
        // Unequal loop lengths and independent stereo phases keep the layers moving.
        Bed(leaves,0,6.71f);
        yield return null;
        Bed(waves,1,9.23f);
        yield return null;
        Bed(falls,2,5.57f);
        yield return null;
        replySong=ClosingTheme(true);
        yield return null;
        choirSong=ClosingTheme(false);
    }

    static void Ease(AudioSource source,float target,float k)
    {
        if(source.clip) source.volume=Lerp(source.volume,target,k);
    }

    public void Mix(float dt,bool inside,bool afloat,float movement,float beach,float waterfall,float daylight,float height,float storm,float flight,float sailingSpeed)
    {
        if(filmCut!=0)return;
        indoors=inside;
        swimming=afloat;
        wet=beach<.8f;
        speed=movement;
        day=Clamp01(daylight);
        float k=1-Exp(-2.2f*dt);
        room=Lerp(room,indoors?1:0,k);
        float outside=1-.92f*room;
        float submerged=SmoothStep(0,1,InverseLerp(-1.2f,-4,height));
        waves.pitch=Lerp(waves.pitch,Lerp(1+.33f*sailingSpeed,.43f,submerged),k);
        float coast=1-SmoothStep(0,1,InverseLerp(1,28,beach));
        float cascade=1-SmoothStep(0,1,InverseLerp(2,39,waterfall));
        float slipstream=flight*InverseLerp(3,48,movement)+.48f*sailingSpeed;
        leaves.pitch=Lerp(leaves.pitch,.95f+.47f*slipstream,k);
        Ease(leaves,(.025f+.022f*day+.049f*storm+.19f*slipstream)*outside*(1-submerged),k);
        Ease(waves,(afloat?.105f:.072f*coast+.17f*sailingSpeed)*outside,k);
        Ease(falls,(.144f*cascade+.058f*storm)*outside*(1-submerged),k);
        if(indoors || submerged>.05f) wildlife.volume=MoveTowards(wildlife.volume,0,dt*3);
        if(!muted && !inside && submerged<.05f && bird && (untilBird-=dt)<=0)
        {
            bool morning=day>.44f;
            wildlife.panStereo=Between(-.68f,.68f);
            wildlife.pitch=Between(.85f,1.14f);
            wildlife.volume=morning?.029f:.019f;
            wildlife.clip=morning?bird:cricket;
            wildlife.Play();
            untilBird=Between(8,22);
        }
        if(!muted && afloat && movement>.42f && (untilStroke-=dt)<=0)
        {
            var sample=wash[stroke++%wash.Length];
            water.panStereo=(stroke%2==0?.22f:-.22f);
            if(sample) water.PlayOneShot(sample,Between(.082f,.12f));
            untilStroke=Lerp(.86f,.43f,InverseLerp(.4f,4,movement));
        }

    }

    public void Schedule()
    {
        if(filmCut!=0 || nextNote==0) return;
        double now=AudioSettings.dspTime;
        // Skip missed subdivisions after a suspend rather than playing a backlog.
        if(nextNote<now+.02) nextNote=now+.08;
        if(nextNote>now+.20) return;
        if(!muted && music>.001f) CloudFerry(now,nextNote);
        nextNote+=Eighth;
        tick=(tick+1)%(ScoreBars.Length*8*2);
    }

    float Between(float a,float b) => Lerp(a,b,(float)variation.NextDouble());

    public void Step(bool pier)
    {
        if(swimming || muted) return;
        if(KeepFootstep())return;
        var surface=indoors || pier ? Surface.Cedar : wet ? Surface.Sand : Surface.Grass;
        footprint++;
        int n=(footprint+variation.Next(2)*2)%Variants;
        var sample=steps[(int)surface,n] ?? steps[(int)surface,0];
        feet.panStereo=footprint%2==0?.085f:-.085f;
        feet.pitch=Between(.95f,1.045f)*(indoors?.86f:1);
        float weight=Lerp(.096f,.161f,InverseLerp(1,6.7f,speed))*(indoors?.78f:1);
        if(sample) feet.PlayOneShot(sample,weight*Between(.88f,1));
    }

    // Each count is one baked phrase so low frame rates cannot swallow a strike.
    public void GateCall(int count)
    {
        gateBell.Stop();
        if(count<1 || count>3 || muted)return;
        int index=count-1;
        if(!gateCalls[index])
        {
            var dry=Mono(.96f+.44f*index);
            for(int j=0;j<count;j++)
            {
                float start=j*.44f;
                Mode(dry,start,440,.63f,.27f,.005f);
                Mode(dry,start,891,.23f,.18f);
                Mode(dry,start,1347,.095f,.093f);
                Mode(dry,start,220,.31f,.32f);
            }
            gateCalls[index]=Space("Petalfall • "+count,dry);
        }
        gateBell.clip=gateCalls[index];
        gateBell.volume=.23f;
        gateBell.Play();
    }

    public void StoneChord(int count)
    {
        if(nextNote==0 || muted)return;
        double t=AudioSettings.dspTime;
        Tone(Instrument.Felt,74,.27f,.16f,t,t+.05);
        Tone(Instrument.Felt,81,.20f,-.23f,t,t+.35);
        Tone(Instrument.Felt,73,.17f,-.08f,t,t+.71);
        Tone(Instrument.Felt,74,.28f,.1f,t,t+.94);
        if(count>=2)Tone(Instrument.Nylon,62,.20f,-.2f,t,t+.09);
        if(count>=4)Tone(Instrument.Reed,69,.12f,.4f,t,t+.35);
        if(count>=6)Tone(Instrument.Bass,38,.12f,-.12f,t,t+.70);
        if(count>=8)Tone(Instrument.Reed,78,.14f,-.32f,t,t+.90);
        if(count==10)Tone(Instrument.Felt,86,.19f,.11f,t,t+1.52);
    }

    public void Chime()
    {
        if(cue && !muted) effects.PlayOneShot(cue,.107f);
    }

    public void Splash()
    {
        untilStroke=.54f;
        if(plunge && !muted) effects.PlayOneShot(plunge,.205f);
    }

    // 'Cloud Ferry', D major, 4/4. Bass, four inner voices, then eight melody
    // positions per bar. A zero leaves space for the previous note to decay.
    static readonly int[][] ScoreBars={
        new[]{38,57,61,64,66,  0, 0, 0,69, 74, 0,76,78},
        new[]{43,54,59,62,69, 76, 0, 0, 0, 71, 0,69, 0},
        new[]{35,54,57,62,66, 66, 0,69, 0, 74, 0,73, 0},
        new[]{33,52,55,62,66, 69, 0, 0, 0,  0, 0, 0, 0},
        new[]{40,55,59,62,66,  0, 0,66,67, 71, 0,74, 0},
        new[]{42,57,61,64,69, 73, 0, 0, 0, 69, 0,66, 0},
        new[]{43,54,59,62,69, 67, 0, 0,69, 66, 0,64, 0},
        new[]{33,52,55,61,71, 64, 0, 0, 0,  0, 0, 0, 0},

        new[]{38,57,61,64,66,  0, 0, 0,69, 74, 0,76,78},
        new[]{37,57,59,64,67, 81, 0, 0, 0, 76, 0,73, 0},
        new[]{35,54,57,62,66, 74, 0, 0,71, 69, 0,66, 0},
        new[]{33,52,57,62,66, 64, 0, 0, 0,  0, 0, 0, 0},
        new[]{43,54,59,62,69,  0, 0,71,73, 74, 0,69, 0},
        new[]{43,55,58,62,64, 70, 0, 0,69, 67, 0,64, 0},
        new[]{38,57,59,62,66, 62, 0, 0, 0,  0, 0, 0, 0},
        new[]{38,54,59,62,64,  0, 0, 0, 0,  0, 0, 0, 0},

        new[]{36,55,59,62,64,  0, 0, 0, 0, 76, 0, 0, 0},
        new[]{43,54,59,62,69, 74, 0,71, 0, 69, 0, 0, 0},
        new[]{42,52,57,61,66,  0, 0, 0, 0, 73, 0, 0, 0},
        new[]{35,54,57,62,66, 71, 0,69, 0, 66, 0, 0, 0},
        new[]{40,55,59,62,66,  0, 0, 0, 0, 67, 0, 0, 0},
        new[]{42,54,58,61,64, 66, 0,64, 0, 61, 0, 0, 0},
        new[]{35,54,57,62,66, 62, 0, 0, 0,  0, 0, 0, 0},
        new[]{33,52,55,62,66,  0, 0, 0, 0,  0, 0, 0, 0},

        new[]{43,54,59,62,69,  0, 0, 0,69, 74, 0,76,78},
        new[]{42,57,61,62,66, 76, 0,73, 0, 69, 0, 0, 0},
        new[]{40,55,59,62,66, 71, 0, 0,69, 67, 0,66, 0},
        new[]{33,52,55,61,64, 64, 0, 0, 0,  0, 0, 0, 0},
        new[]{38,57,61,64,66,  0, 0, 0, 0, 69, 0,74, 0},
        new[]{43,54,59,62,69, 71, 0, 0, 0, 67, 0,64, 0},
        new[]{38,57,59,62,66, 62, 0, 0, 0,  0, 0, 0, 0},
        new[]{38,54,57,62,64,  0, 0, 0, 0,  0, 0, 0, 0}
    };

    void CloudFerry(double now,double at)
    {
        int bar=tick/8%ScoreBars.Length, sub=tick%8;
        var line=ScoreBars[bar];
        bool bridge=bar>=16 && bar<24;
        bool reprise=tick>=ScoreBars.Length*8;
        bool pause=bar%8==7;
        float dynamics=(bridge?.73f:1)*(.82f+.18f*day);
        if((sub&1)!=0) at+=.026;
        if(sub==0)
        {
            Tone(Instrument.Bass,line[0],.109f*dynamics,0,now,at);
            if(bar%4==0 && !bridge)
                Tone(Instrument.Felt,line[4],.048f*dynamics,.27f,now,at+.056);
        }
        int part=sub switch
        {
            0=>1, 2=>2, 3=>bar%2==0?3:0,
            4=>bar%2==0?0:3, 5=>bar%2==0?4:0, 6=>bar%2==0?0:2, _=>0
        };
        if(part!=0 && !(pause && sub>=3) && !(bridge && sub==3))
        {
            float gain=part==1?.082f:.059f;
            Tone(Instrument.Nylon,line[part],gain*dynamics,-.24f,now,at+Between(.006f,.025f));
        }

        int melody=line[5+sub];
        if(melody==0) return;
        bool flute=bridge || (reprise && bar>=8 && bar<16 && room<.4f);
        var instrument=flute?Instrument.Reed:Instrument.Felt;
        float level=(flute?.065f:.105f)*((sub&1)!=0?.74f:1)*dynamics;
        Tone(instrument,melody,level,.105f,now,at+Between(0,.014f));
    }

    void Tone(Instrument instrument,int key,float gain,float pan,double now,double at)
    {
        for(int i=0;i<voices.Length;i++)
        {
            if(voiceEnds[i]>now) continue;
            var src=voices[i];
            int root=instrument switch { Instrument.Nylon=>60, Instrument.Bass=>40, _=>71 };
            src.pitch=Pow(2,(key-root+Between(-.018f,.018f))/12);
            src.panStereo=pan;
            levels[i]=gain*Between(.9f,1);
            src.volume=levels[i]*music;
            src.clip=notes[(int)instrument];
            src.PlayScheduled(at);
            voiceEnds[i]=at+src.clip.length/src.pitch+.02;
            return;
        }
    }

    uint seed=61283;
    float Noise()
    {
        seed^=seed<<13; seed^=seed>>17; seed^=seed<<5;
        return (seed>>8)*(1f/8388608)-1;
    }

    static float[] Mono(float seconds) => new float[(int)(seconds*Rate)];

    AudioClip Sample(string name,float[] data,int channels=1)
    {
        float peak=.0001f;
        for(int i=0;i<data.Length;i++)
        {
            float x=data[i];
            if(x>peak) peak=x;
            else if(-x>peak) peak=-x;
        }
        float scale=.84f/peak;
        for(int i=0;i<data.Length;i++) data[i]*=scale;
        var clip=AudioClip.Create(name,data.Length/channels,channels,Rate,false);
        clip.SetData(data,0);
        samples.Add(clip);
        return clip;
    }

    // A damped oscillator for one mode of a struck or plucked body. Compute
    // the rotation and attenuation once instead of per sample.
    static void Mode(float[] dry,float start,float hz,float gain,float decay,float attack=.002f)
    {
        int begin=(int)(start*Rate);
        int end=Min(dry.Length,begin+(int)(decay*Rate*8));
        int rise=Max(1,(int)(attack*Rate));
        float phase=2*PI*hz/Rate, r=Exp(-1/(Rate*decay));
        float x=Cos(phase)*r, y=Sin(phase)*r;
        float a=0,b=gain;
        for(int i=begin;i<end;i++)
        {
            dry[i]+=i-begin<rise?a*(i-begin)/rise:a;
            float old=a;
            a=a*x+b*y;
            b=b*x-old*y;
        }
    }

    AudioClip Note(Instrument instrument)
    {
        bool bass=instrument==Instrument.Bass, nylon=instrument==Instrument.Nylon;
        var dry=Mono(bass?2.48f:nylon?2.08f:instrument==Instrument.Reed?1.78f:2.95f);
        switch(instrument)
        {
            case Instrument.Felt:
                // Felt hammer, two slightly detuned strings and a sympathetic octave.
                for(int h=1;h<=10;h++)
                {
                    float hz=493.883f*h*Sqrt(1+.00022f*h*h);
                    float power=Pow(h,-1.32f)*(h%3==0?.66f:1);
                    float life=.82f/(1+.14f*h*h);
                    Mode(dry,0,hz,power,life,.0054f);
                    Mode(dry,.0001f,hz*1.0017f,power*.56f,life*.88f,.008f);
                }
                Mode(dry,.008f,246.94f,.084f,.24f);
                Mode(dry,0,141,.17f,.022f);
                break;
            case Instrument.Nylon:
                for(int h=1;h<=14;h++)
                    Mode(dry,0,261.626f*h,Sin(.24f*PI*h)/Pow(h,1.35f),.46f/(1+.031f*h*h));
                Mode(dry,0,108,.12f,.056f);
                Mode(dry,0,204,.105f,.037f);
                Mode(dry,.005f,522.6f,.08f,.27f);
                break;
            case Instrument.Bass:
                for(int h=1;h<=9;h++)
                    Mode(dry,0,82.407f*h,(h==2?.72f:1f/h),.68f/(1+.09f*h),.017f);
                Mode(dry,0,128,.27f,.082f);
                break;
            case Instrument.Reed:
                // A quiet breath precedes the tone. Vibrato enters after the attack.
                float phase=0,breath=0,vibrato=0;
                for(int i=0;i<dry.Length;i++)
                {
                    float t=i/(float)Rate;
                    if(t>1.18f) break;
                    if(i%32==0) vibrato=.003f*Sin(2*PI*t*4.8f)*Clamp01((t-.15f)*3);
                    phase+=2*PI*493.883f/Rate*(1+vibrato);
                    if(phase>2*PI) phase-=2*PI;
                    breath+=.33f*(Noise()-breath);
                    float env=SmoothStep(0,1,t/.14f)*SmoothStep(1,0,(t-.37f)/.81f);
                    dry[i]=env*(Sin(phase)+.24f*Sin(2*phase)+.083f*Sin(3*phase)+.081f*breath);
                }
                break;
        }
        return Space(instrument.ToString(),dry);
    }

    // Four damped delay lines scatter the sound into a short stereo room.
    // This is baked into each instrument once, never processed on the audio thread.
    AudioClip Space(string name,float[] dry)
    {
        var stereo=new float[2*dry.Length];
        var delay=new float[4096];
        float a=0,b=0,c=0,d=0;
        for(int i=0;i<dry.Length;i++)
        {
            int slot=i&1023;
            a+=.48f*(delay[(i-661)&1023]-a);
            b+=.53f*(delay[1024+((i-773)&1023)]-b);
            c+=.58f*(delay[2048+((i-887)&1023)]-c);
            d+=.51f*(delay[3072+((i-1013)&1023)]-d);
            float k=dry[i];
            delay[slot]=k+.39f*(a+b+c+d);
            delay[slot+1024]=k+.39f*(a-b+c-d);
            delay[slot+2048]=k+.39f*(a+b-c-d);
            delay[slot+3072]=-k+.39f*(a-b-c+d);
            float fade=Clamp01((dry.Length-i)/3200f);
            stereo[i*2]=fade*(k+.119f*(a-c)+.09f*b);
            stereo[i*2+1]=fade*(k+.119f*(b-d)+.09f*c);
        }
        return Sample(name,stereo,2);
    }

    public void Refrain(bool answer)
    {
        var song=answer?replySong:choirSong;
        if(song && !muted)effects.PlayOneShot(song,.22f*music);
    }

    AudioClip ClosingTheme(bool answer)
    {
        // The same opening three notes resolve upwards in the vessel scene,
        // down to a sustained human register when Asha stays on the line.
        var s=Mono(14.9f);
        int[] last=answer?new[]{62,69,73,74,78,81,85,86}:new[]{62,69,73,71,66,62,57,50};
        for(int i=0;i<last.Length;i++)
        {
            float f=440*Pow(2,(last[i]-69)/12f);
            float start=i*1.62f;
            Mode(s,start,f,.64f,1.33f,.52f);
            Mode(s,start+.31f,f*1.002f,.39f,1.06f,.35f);
            Mode(s,start+.07f,f*2.001f,.16f,.56f,.028f);
            Mode(s,start+.03f,f*.5f,.47f,1.47f,.54f);
        }
        return Space(answer?"Where the last light went":"Fourth beat",s);
    }

    AudioClip Bell()
    {
        var s=Mono(1.56f);
        Mode(s,0,587.33f,.69f,.215f,.004f);
        Mode(s,0,1176.4f,.12f,.11f);
        Mode(s,.063f,880f,.39f,.27f,.007f);
        Mode(s,.063f,2325,.044f,.09f);
        Mode(s,.008f,293.67f,.14f,.19f);
        return Space("Porcelain",s);
    }

    AudioClip Footfall(Surface material,int variant)
    {
        bool wood=material==Surface.Cedar, sand=material==Surface.Sand;
        var s=Mono(wood?.43f:.31f);
        float pitch=1+.045f*Noise();
        float toe=.064f+.014f*Noise();
        // Heel weight, sole friction and toe roll are separate events.
        Mode(s,.004f,91*pitch,.67f,.032f,.009f);
        Mode(s,.006f,151*pitch,.4f,.023f,.006f);
        Mode(s,toe,111*pitch,.31f,.024f,.008f);
        if(wood)
        {
            Mode(s,0,167*pitch,.55f,.072f);
            Mode(s,.001f,295+7*variant,.29f,.046f);
            Mode(s,.004f,573*pitch,.15f,.023f);
            Mode(s,toe,226*pitch,.15f,.041f);
        }
        float low=0,high=0;
        for(int i=0;i<s.Length;i++)
        {
            float t=i/(float)Rate;
            float heel=Clamp01(1-Abs(t-.032f)/.032f);
            float sole=Clamp01(1-Abs(t-toe-.05f)/.089f);
            float raw=Noise();
            low+=.11f*(raw-low);
            high+=.51f*(raw-high);
            s[i]+=(low+.42f*(high-low))*(wood?.29f:sand?.72f:1.0f)*(heel+.57f*sole);
        }
        // Small, irregular grit contacts in the second half of an outdoor step.
        if(!wood)
            for(int i=0;i<(sand?9:31);i++)
                Mode(s,Between(.023f,.17f),Between(420,3300),Between(.012f,.067f),Between(.001f,.006f),.0004f);
        return Sample(material+" "+variant,s);
    }

    AudioClip Water(int index)
    {
        bool impact=index==3;
        var s=Mono(impact?1.28f:.78f);
        float low=0,mid=0;
        for(int i=0;i<s.Length;i++)
        {
            float t=i/(float)s.Length;
            float x=Noise();
            low+=.034f*(x-low);
            mid+=.36f*(x-mid);
            float swell=SmoothStep(0,1,t/(impact?.042f:.16f))*(1-t)*(1-t)*(1-t);
            s[i]=swell*(low*2.4f+(mid-low)*.29f+.062f*(x-mid));
        }
        if(impact) Mode(s,.01f,84,.42f,.112f,.015f);
        for(int i=0;i<(impact?57:25);i++)
        {
            float t=Between(.041f,.64f);
            Mode(s,t,Between(370,2600),Between(.013f,.071f)*(1-t),Between(.007f,.023f));
        }
        return Sample(impact?"Entry splash":"Sculling "+index,s);
    }

    AudioClip Call(bool morning)
    {
        var s=Mono(1.46f);
        for(int k=0;k<(morning?3:5);k++)
        {
            int start=(int)(Rate*(morning?k*.295f:k*.184f));
            int count=(int)(Rate*(morning?.215f:.09f));
            float phase=0;
            for(int i=0;i<count;i++)
            {
                float u=i/(float)count;
                float hz=morning ? 1820+280*k+620*Sin(u*4.8f+.27f*k) : 3770+96*Sin(u*6);
                phase+=2*PI*hz/Rate;
                float env=Sin(u*PI);
                if(!morning) env*=.64f+.36f*Cos(2*PI*4*u);
                s[start+i]=env*env*(Sin(phase)+.12f*Sin(phase*2));
            }
        }
        return Space(morning?"Canopy calls":"Evening crickets",s);
    }

    void Bed(AudioSource source,int layer,float seconds)
    {
        int size=(int)(seconds*Rate);
        var samples=new float[size*2];
        const int overlap=Rate/3;
        for(int ch=0;ch<2;ch++)
        {
            float low=0,mid=0,fine=0,gain=1;
            for(int i=0;i<size+overlap;i++)
            {
                float x=Noise();
                low+=.012f*(x-low);
                mid+=.087f*(x-mid);
                fine+=.42f*(x-fine);
                if((i&127)==0)
                {
                    float phase=i*(2*PI/size)+.51f*ch;
                    gain=layer switch
                    {
                        0=>.61f+.24f*Sin(phase)+.12f*Cos(3*phase),
                        1=>.45f+.29f*Sin(2*phase)+.14f*Sin(phase),
                        _=>.88f+.089f*Cos(phase)
                    };
                }
                float noise=layer switch
                {
                    0=>.63f*(mid-low)+.056f*(fine-mid),
                    1=>.45f*(mid-low)+.19f*(fine-mid)+.026f*(x-fine),
                    _=>.71f*(mid-low)+.31f*(fine-mid)+.105f*(x-fine)
                };
                if(i<size) samples[i*2+ch]=gain*noise;
                else
                {
                    int j=i-size;
                    samples[j*2+ch]=Lerp(noise*gain,samples[j*2+ch],j/(float)overlap);
                }
            }
        }
        source.clip=Sample(layer==0?"Wind in leaves":layer==1?"Lapping waves":"Waterfall",samples,2);
        source.volume=0;
        source.loop=true;
        source.Play();
    }
}
