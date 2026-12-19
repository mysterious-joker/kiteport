using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

sealed partial class BayAudio
{
    // Three movements of "The Weight of Air". The cell D–A–C#–D eventually
    // resurfaces in the much smaller closing song on the shore.
    enum Desk { Strings, Choir, Glass, Silk, Flute, Drum, Sky, Sparks, Stone }
    static readonly int[] Roots={57,62,74,64,74,38,60,74,38};
    readonly AudioClip[] library=new AudioClip[Roots.Length];
    readonly List<(float at,Desk desk,int key,float gain,float pan,float length)> part=new(420);
    readonly AudioSource[] orchestra=new AudioSource[24];
    readonly double[] releases=new double[24];
    readonly float[] fadeTimes=new float[24], gains=new float[24];
    int filmCut,eventIndex;
    double originDsp;
    float previousSecond;

    void ApplyBusMute()
    {
        foreach(var src in sources)src.mute=muted || filmCut!=0;
        foreach(var src in orchestra)if(src)src.mute=muted || filmCut==0;
    }

    void ReleaseOrchestra()
    {
        for(int i=0;i<orchestra.Length;i++)
        {
            if(orchestra[i])orchestra[i].Stop();
            releases[i]=0;
        }
    }

    public void Score(int cut,float seconds)
    {
        seconds=Max(0,seconds);
        double now=AudioSettings.dspTime;
        if(cut!=filmCut)
        {
            ReleaseOrchestra();
            filmCut=cut;
            part.Clear();
            if(cut==0)
            {
                if(nextNote!=0)nextNote=now+.09;
                ApplyBusMute();
                return;
            }
            for(int i=0;i<Polyphony;i++)
            {
                if(voices[i])voices[i].Stop();
                voiceEnds[i]=0;
            }
            wildlife.Stop();effects.Stop();gateBell.Stop();feet.Stop();water.Stop();
            for(int i=0;i<orchestra.Length;i++)
                if(!orchestra[i])orchestra[i]=Source();
            ApplyBusMute();
            if(cut==1)Genesis();
            else if(cut==2)LeafStudy();
            else if(cut==3) EchoStudy();
            else ShoreStudy(cut);
            part.Sort((a,b)=>a.at.CompareTo(b.at));
            previousSecond=seconds;
            originDsp=now+.045-seconds;
            eventIndex=0;
        }
        if(filmCut==0)return;
        // Re-lock after seeking or a suspended app. Sustaining instruments
        // pick up in the middle of their sample instead of replaying attacks.
        if(seconds<previousSecond-.06f || System.Math.Abs(seconds-(now-originDsp))>.22)
        {
            ReleaseOrchestra();
            originDsp=now+.04-seconds;
            eventIndex=0;
        }
        previousSecond=seconds;
        while(eventIndex<part.Count && originDsp+part[eventIndex].at<now+.19)
        {
            var e=part[eventIndex++];
            if(e.at+e.length<seconds)continue;
            float pitch=Clamp(Pow(2,(e.key-Roots[(int)e.desk])/12f),.25f,2.9f);
            var clip=ScoreSample(e.desk);
            double start=originDsp+e.at;
            double end=start+Min(e.length,clip.length/pitch);
            if(cut==1 && e.at<33)end=System.Math.Min(end,originDsp+33);
            double play=System.Math.Max(start,now+.026);
            if(end<=play+.02)continue;
            for(int i=0;i<orchestra.Length;i++)
            {
                if(releases[i]>now)continue;
                var src=orchestra[i];
                src.clip=clip;src.pitch=pitch;src.panStereo=e.pan;
                src.timeSamples=Clamp((int)((play-start)*pitch*Rate),0,clip.samples-1);
                src.volume=music*e.gain;
                gains[i]=e.gain;
                fadeTimes[i]=Min(.61f,e.length*.29f);
                releases[i]=end;
                src.PlayScheduled(play);
                src.SetScheduledEndTime(end);
                break;
            }
        }
        MixOrchestra(now);
    }

    void MixOrchestra(double now)
    {
        if(filmCut==0)return;
        float remaining=(filmCut==1?108:filmCut==2?18:22)-(float)(now-originDsp);
        float master=music*SmoothStep(0,1,remaining/.87f);
        for(int i=0;i<orchestra.Length;i++)
            if(releases[i]>now)
                orchestra[i].volume=master*gains[i]*SmoothStep(0,1,(float)(releases[i]-now)/fadeTimes[i]);
    }

    // Short stereo instruments share the existing four-line acoustic space.
    // Bake once per voice family, never work in an audio-thread callback.
    AudioClip ScoreSample(Desk desk)
    {
        int index=(int)desk;
        if(library[index])return library[index];
        uint old=seed;
        seed=10427u+317u*(uint)index;
        float f=440*Pow(2,(Roots[index]-69)/12f);
        float[] s=Mono(desk switch
        {
            Desk.Strings=>4.85f, Desk.Choir=>5.6f, Desk.Glass=>4.46f,
            Desk.Sky=>3.36f, Desk.Flute=>2.78f, Desk.Drum=>1.92f, _=>3.16f
        });
        switch(desk)
        {
            case Desk.Strings:
                // Four slightly independent bow attacks. The brighter modes
                // enter late and fade sooner, for a swell without a hard edge.
                for(int j=0;j<4;j++)
                for(int k=1;k<=8;k++)
                {
                    float colour=k==3?.64f:k==5?.41f:1;
                    Mode(s,j*.024f,f*(1+.0031f*(j-1.5f))*k,
                        colour/Pow(k,1.42f),2.91f/(1+.12f*k),.41f+.031f*k+.064f*j);
                }
                break;
            case Desk.Choir:
                for(int j=-1;j<=1;j++)
                for(int k=1;k<=9;k++)
                {
                    float hz=f*k*(1+j*.0024f);
                    float vowel=1.4f*Exp(-Pow((hz-706)/190,2))+.84f*Exp(-Pow((hz-1070)/251,2));
                    Mode(s,.031f*(1+j),hz,(.52f+vowel)/k,3.11f,.82f+.09f*j);
                }
                break;
            case Desk.Glass:
                Mode(s,0,f,.76f,1.24f,.011f);
                Mode(s,.013f,f*1.004f,.52f,1.1f,.047f);
                Mode(s,.007f,f*2.007f,.24f,.74f);
                Mode(s,.019f,f*3.969f,.14f,.39f);
                Mode(s,0,f*5.13f,.068f,.14f);
                break;
            case Desk.Silk:
                for(int k=1;k<=15;k++)
                {
                    float hz=f*k*Sqrt(1+.00013f*k*k);
                    Mode(s,0,hz,Sin(k*PI*.18f)/Pow(k,1.16f),.84f/(1+.016f*k*k));
                    Mode(s,.016f,hz*.9975f,.32f/(k*k),1.16f/(1+.016f*k*k),.035f);
                }
                Mode(s,0,182,.29f,.025f);
                Mode(s,.03f,f*.501f,.093f,.48f);
                break;
            case Desk.Flute:
            {
                float air=0,phase=0,rate=1,env=0;
                for(int i=0;i<s.Length;i++)
                {
                    if((i&31)==0)
                    {
                        float t=i/(float)Rate;
                        rate=1-.036f*Exp(-24*t)+.0051f*Sin(PI*10.27f*t)*Clamp01((t-.29f)*3);
                        env=SmoothStep(0,1,t/.102f)*SmoothStep(1,0,(t-1.31f)/.96f);
                    }
                    phase+=rate*f*(2*PI/Rate);
                    if(phase>2*PI)phase-=2*PI;
                    air+=.37f*(Noise()-air);
                    s[i]=env*(Sin(phase)+.32f*Sin(2*phase)+.118f*Sin(3*phase)+.081f*air);
                }
                break;
            }
            case Desk.Drum:
            case Desk.Stone:
            {
                bool stone=desk==Desk.Stone;
                float phase=0,low=0,rate=1,env=0,grain=0;
                for(int i=0;i<s.Length;i++)
                {
                    if((i&15)==0)
                    {
                        float t=i/(float)Rate;
                        rate=(stone?41:62)+130*Exp(-34*t)+18*Exp(-9*t);
                        env=Min(1,t*460)*Exp(-(stone?2.52f:4.7f)*t);
                        grain=Exp(-(stone?4.3f:32)*t);
                    }
                    phase+=2*PI*rate/Rate;
                    float x=Noise();low+=.067f*(x-low);
                    s[i]=env*(.87f*Sin(phase)+.33f*Sin(phase*2.02f)+grain*(low*4+x*.36f));
                }
                Mode(s,.017f,147,.43f,.41f);
                Mode(s,.006f,221,.37f,.21f);
                if(stone)Mode(s,.088f,550,.24f,.72f,.079f);
                break;
            }
            case Desk.Sky:
            {
                float low=0,mid=0;
                for(int i=0;i<s.Length;i++)
                {
                    float u=i/(float)s.Length;
                    float air=Noise();
                    low+=.017f*(air-low);mid+=(.031f+.42f*u*u)*(air-mid);
                    s[i]=(3*low+.7f*mid)*u*u*Clamp01((1-u)*10);
                }
                Mode(s,.37f,110,.12f,6,2.64f);
                Mode(s,1.23f,440,.047f,5,1.9f);
                Mode(s,2,884,.036f,4,1.2f);
                break;
            }
            case Desk.Sparks:
                for(int i=0;i<41;i++)
                {
                    float start=Pow(i/41f,2)*1.7f;
                    float ring=720+1160*(Noise()+1);
                    Mode(s,start,ring,.34f/(1+.09f*i),.14f+.12f*Noise());
                    Mode(s,start,ring*1.42f,.18f/(1+.07f*i),.094f);
                }
                break;
        }
        seed=old;
        return library[index]=Space("Weight of Air • "+desk,s);
    }


    void Strike(float at,Desk desk,int midi,float volume,float pan=0,float hold=5)
        =>part.Add((at,desk,midi,volume,pan,hold));

    void Strings(float at,float hold,float gain,int bass,int low,int high,int air)
    {
        Strike(at,Desk.Strings,bass,gain,0,hold);
        Strike(at+.031f,Desk.Strings,low,.68f*gain,-.38f,hold);
        Strike(at+.057f,Desk.Strings,high,.65f*gain,.38f,hold);
        Strike(at+.117f,Desk.Choir,air,.52f*gain,-.17f,hold);
    }

    void Beam(float at,float impact,bool returnTrip)
    {
        Strike(impact-3.07f,Desk.Sky,60,.134f,returnTrip?-.32f:.32f);
        int[] ascent={50,57,62,69,73,74,81,85};
        for(int i=0;i<ascent.Length;i++)
        {
            float t=at+(impact-at)*(1-Pow(1-i/8f,1.56f));
            Strike(t,Desk.Glass,ascent[returnTrip?7-i:i],.048f+i*.005f,
                ((i%2==0?-1:1)*.42f),impact+.73f-t);
        }
        Strike(at,Desk.Choir,61,.113f,.27f,impact-at+.56f);
        Strike(impact,Desk.Stone,38,.293f);
        Strike(impact+.037f,Desk.Drum,45,.18f);
        Strike(impact+.063f,Desk.Sparks,63,.083f,.52f);
    }

    void Genesis()
    {
        Strike(.11f,Desk.Sky,63,.096f,-.28f);
        Strike(1.07f,Desk.Glass,81,.024f,.44f);
        Strike(2.60f,Desk.Stone,38,.31f);
        Strike(2.64f,Desk.Drum,50,.16f);
        Strike(2.71f,Desk.Sparks,59,.057f,-.31f);
        Strings(2.62f,6.4f,.15f,38,50,57,66);
        Strings(8.44f,6.6f,.13f,35,54,62,73);
        Strings(14.41f,6.35f,.14f,31,50,57,71);
        int[] stars={62,69,73,74,81,78,76,73,69,71,74,66};
        for(int i=0;i<stars.Length;i++)
            Strike(4.1f+i*1.277f+.18f*Sin(i),Desk.Glass,stars[i],.058f+.017f*Cos(i),.61f*Sin(i*1.73f));

        // The storm is a seven-beat pattern. The first beam interrupts it
        // before the last downbeat. All voices close on frame 33 seconds.
        Strings(19.83f,5.28f,.142f,33,52,57,66);
        Strings(24.35f,5.73f,.153f,35,47,54,65);
        Strike(20,Desk.Sky,51,.094f,.55f);
        Strike(24.5f,Desk.Sky,54,.123f,-.45f);
        for(int i=0;i<14;i++)
        {
            int beat=i%7;
            if(beat==0 || beat==3 || beat==5)
                Strike(20+.678f*i,Desk.Drum,beat==0?35:43,beat==0?.17f:.074f,(beat-3)*.15f);
        }
        Beam(29,32,false);
        // The pulse resumes as individual stones find a common pitch.
        int[][] ground={
            new[]{38,50,57,64},new[]{35,54,62,69},
            new[]{31,50,59,66},new[]{33,52,57,62}
        };
        for(int bar=0;bar<4;bar++)
        {
            var h=ground[bar];float t=35+bar*3;
            Strings(t,3.68f,.098f+bar*.012f,h[0],h[1],h[2],h[3]);
            Strike(t+.083f,Desk.Glass,h[2]+12,.072f,-.29f);
            for(int j=0;j<=bar;j++)
                Strike(t+.61f*j,Desk.Silk,h[j%3+1],.079f-j*.008f,.31f);
        }
        // Twelve bars in three. The melody crosses from flute to struck
        // glass while an answering zither moves to the opposite bank.
        int[][] cities={
            new[]{38,54,57,64,  62,69,73,74,0,0},
            new[]{37,52,57,69,  76,0,73,0,69,0},
            new[]{35,50,57,66,  71,0,74,0,78,76},
            new[]{31,50,59,69,  74,0,0,0,69,0},
            new[]{40,55,59,66,  67,71,74,0,76,0},
            new[]{42,54,61,69,  78,0,76,0,73,69},
            new[]{43,55,62,71,  71,74,78,0,81,0},
            new[]{33,52,57,64,  76,0,73,0,0,0},
            new[]{35,54,62,69,  74,0,81,85,86,0},
            new[]{38,54,57,66,  81,0,78,0,76,74},
            new[]{31,50,59,66,  71,0,74,0,69,0},
            new[]{33,52,57,61,  73,0,0,0,0,0}
        };
        for(int b=0;b<cities.Length;b++)
        {
            float t=47+2.25f*b;
            int[] h=cities[b];
            float weight=1+.024f*b;
            Strings(t,2.78f,.104f*weight,h[0],h[1],h[2],h[3]);
            Strike(t,Desk.Drum,b%3==0?38:45,.091f*weight);
            if(b>=4)Strike(t+1.46f,Desk.Drum,50,.052f,-.27f);
            for(int j=0;j<6;j++)
            {
                float hit=t+.375f*j;
                if(j%2!=0 || b>=8)
                    Strike(hit+.012f,Desk.Silk,h[1+(j+b)%3],.047f*weight,b%2==0?.41f:-.34f,1.24f);
                if(h[4+j]>0)
                    Strike(hit,j==0 || b<4?Desk.Flute:Desk.Glass,h[4+j],(j==0?.094f:.066f)*weight,
                        -.18f,j==0?1.44f:.94f);
            }
        }
        Strings(74,5.31f,.092f,35,49,54,62);
        Strings(78.68f,4.78f,.123f,33,52,61,62);
        for(int j=0;j<7;j++)
            Strike(74.22f+j*1.12f,Desk.Glass,j%2==0?85:86,.047f+j*.005f,Sin(j*2)*.6f);
        Strike(79.93f,Desk.Sky,60,.118f);
        Strike(83,Desk.Sparks,74,.215f,-.28f);
        Strike(83.024f,Desk.Sparks,79,.151f,.56f);
        Strike(83.041f,Desk.Stone,43,.197f);
        int[] shower={86,81,78,74,71,69,66,62};
        for(int i=0;i<4;i++)
        {
            float t=84+i*4;
            int[] h=ground[i];
            Strings(t,4.54f,.143f-.009f*i,h[0],h[1],h[2],h[3]);
            Strike(t,Desk.Sky,59+i,.055f,i%2==0?-.64f:.64f);
            for(int j=0;j<8;j++)
                Strike(t+.434f*j+.051f*Sin(j),Desk.Glass,shower[j],.047f+.017f*Sin(i+j),
                    (i%2==0?1:-1)*(.73f-j*.2f),1.64f);
        }
        Strike(100,Desk.Stone,48,.136f);
        Strings(100,6.9f,.11f,38,50,57,66);
        int[] harbor={62,69,73,74};
        for(int j=0;j<4;j++)Strike(100.71f+j*1.26f,Desk.Silk,harbor[j],.096f-j*.007f,.21f);
    }

    void LeafStudy()
    {
        // Open D pentatonic. A single delayed harmonic follows each pluck.
        int[] silk={55,62,69,71, 57,64,69,74, 59,66,71,78};
        for(int i=0;i<silk.Length;i++)
        {
            float at=.18f+i*.81f+.035f*Sin(i);
            Strike(at,Desk.Silk,silk[i],i%4==0?.151f:.108f,-.32f);
            if(i%4==2)Strike(at+.22f,Desk.Glass,silk[i]+12,.039f,.47f);
        }
        Strings(0,6.41f,.086f,43,50,59,69);
        Strings(6.06f,5.83f,.095f,35,50,54,66);
        int[] wind={74,76,78,81,78,74,71,69,74};
        float[] attack={1.82f,3.44f,3.7f,5.01f,6.73f,7.14f,8.37f,9.44f,10.48f};
        for(int i=0;i<wind.Length;i++)
            Strike(attack[i],Desk.Flute,wind[i],.115f,.24f,i<8?attack[i+1]-attack[i]+.21f:1.3f);
        Strike(8.49f,Desk.Sky,60,.103f);
        Strike(11.53f,Desk.Drum,43,.097f);
        Strings(11.41f,6.6f,.148f,38,54,57,69);
        int[] rise={62,64,66,69,71,74,76,78,81,83,86};
        for(int i=0;i<rise.Length;i++)
            Strike(11.18f+.113f*i,Desk.Silk,rise[i],.056f+i*.0048f,-.53f+.104f*i);
        Strike(12.09f,Desk.Flute,81,.133f,.16f);
        Strike(13.83f,Desk.Flute,78,.11f,.12f);
        Strike(15.01f,Desk.Flute,74,.113f,.08f);
        Strike(15.38f,Desk.Glass,86,.061f,-.45f);
    }

    void ShoreStudy(int cue)
    {
        if(cue==4)
        {
            for(int i=0;i<12;i++)Strike(.13f+i*.39f,Desk.Silk,69,.042f,.22f);
            for(int j=0;j<4;j++)Strike(6.38f+.036f*j,Desk.Glass,38+j*12,.182f/(1+j*.4f));
            Strike(6.38f,Desk.Drum,43,.157f);
            Strings(7,6,.11f,38,50,57,64);
            Strings(13,8,.125f,35,54,62,69);
            Strike(14,Desk.Choir,66,.118f,-.3f);
            return;
        }
        int[] motif={62,69,74,73,66,64,69,74};
        for(int i=0;i<24;i++)
        {
            float beat=.3f+i*.77f;
            Strike(beat,cue==5?Desk.Silk:Desk.Glass,motif[i%8]+(i>15?12:0),.072f,.31f*Cos(i));
            if(i%4==0)Strike(beat,Desk.Flute,motif[i%8]+12,.096f);
            if(cue==5 && i%3==0)Strike(beat,Desk.Drum,43+i/3,.089f);
        }
        Strings(0,5.4f,.119f,38,50,57,66);Strings(5,5.3f,.115f,35,54,62,69);
        Strings(10,4,.123f,31,50,59,66);Strings(14,7.7f,.14f,38,50,57,64);
        Strike(14.6f,Desk.Choir,69,.125f);
        Strike(19.3f,Desk.Glass,74,.1f);
    }

    void EchoStudy()
    {
        Strings(0,5.74f,.127f,35,54,62,69);
        Strings(5.02f,5.77f,.118f,31,50,59,66);
        int[] answer={74,73,69,62,59,57};
        for(int i=0;i<answer.Length;i++)
            Strike(.44f+1.56f*i,Desk.Glass,answer[i],.085f,.47f-.18f*i);
        Beam(10,14,true);
        Strings(14.58f,7.27f,.151f,38,50,57,64);
        Strike(15,Desk.Choir,66,.142f,.23f);
        Strike(16.53f,Desk.Choir,69,.129f,-.32f);
        Strike(17.61f,Desk.Flute,74,.107f);
        Strike(19.62f,Desk.Glass,73,.078f,.35f);
    }
}
