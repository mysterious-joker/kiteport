using UnityEngine;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    AudioSource motor, tyreNoise;
    readonly AudioClip[] intakes=new AudioClip[CoastCar.Fleet.Length];
    AudioClip roadBed, scrape;
    static readonly float[] trailShift={0,6,11,17,24,31,39};
    static readonly float[] touringShift={0,8,16,23,31,38,45};
    static readonly float[] sportShift={0,12,22,31,39,47,54,62};
    int gear;

    // A bank of close, periodic partials leaves room for the score and birds.
    // Saloon harmonics roll off quickly, while the supercar retains more valve
    // noise at high load. Build the samples once on first use of each vehicle.
    static AudioClip EngineTone(int kind)
    {
        var tune=CoastCar.Fleet[kind];
        bool sport=tune.Race,trail=kind==3;
        const int rate=24000;
        var samples=new float[rate];
        var gen=new System.Random(sport?223:114);
        float filter=0;
        for(int i=0;i<rate;i++)
        {
            float u=2*PI*i/rate;
            float crank=(kind>=4?(sport?26:18)+(kind%6)*2:trail?24:sport?32:22)*u+.054f*Sin(5*u)+.11f*Sin(3*u);
            float exhaust=crank*tune.cylinders*.5f;
            float beat=.88f+.071f*Cos(2*crank)+.046f*Sin(crank*2.5f);
            float pulse=.206f*Sin(crank*2)+.141f*Sin(exhaust)+.107f*Sin(exhaust*2+.76f)
                +.059f*Sin(exhaust*3+.327f)+.076f*Sin(exhaust*.5f+crank*.5f);
            float noise=(float)gen.NextDouble()*2-1;
            filter+=.087f*(noise-filter);
            float valvetrain=.059f*Sin(crank*5)+.049f*Sin(exhaust*5+Sin(11*u))+
                             .042f*Sin(9*crank+.24f*Sin(4*u));
            if(trail)pulse+=.28f*Sin(crank)+.136f*Sin(crank*1.5f+.15f*Sin(4*u));
            if(kind==1 || kind==34)pulse+=.032f*Sin(crank*12+.6f*Sin(u*2));
            if(sport)pulse+=.061f*Sin(crank*6+.22f*Cos(crank*2));
            float texture=filter*(trail?.26f:sport?.174f:.084f);
            if(tune.Electric)
            {
                float rotor=(kind==14?221:kind==33?136:kind==17?192:158+kind)*u;
                samples[i]=.169f*Sin(rotor)+.084f*Sin(rotor*2+.24f*Sin(3*u))+.128f*Sin(62*u)+.064f*filter;
                continue;
            }
            samples[i]=(pulse+valvetrain*(sport?1:.21f))*beat+texture*Clamp01(Min(i,rate-i)/138f);
        }
        var clip=AudioClip.Create(trail?"Low range":sport?"Hot exhaust":"Silk exhaust",rate,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }

    static AudioClip RoadTone(bool impact)
    {
        const int rate=24000;
        int n=impact?8800:rate*2;
        var samples=new float[n];
        var gen=new System.Random(1002);
        float tyre=0,air=0;
        for(int i=0;i<n;i++)
        {
            float u=i/(float)n,t=i/(float)rate;
            float white=(float)gen.NextDouble()*2-1;
            tyre+=.069f*(white-tyre);
            air+=.38f*(white-air);
            if(impact)
                samples[i]=(.67f*Sin(t*2*PI*(93-118*t))+.52f*air)*Exp(-t*21);
            else
                samples[i]=(.57f*tyre+.087f*air)*(.78f+.09f*Sin(27*u)+.063f*Sin(8*u))*Clamp01(Min(i,n-i)/283f);
        }
        var clip=AudioClip.Create(impact?"Bumper contact":"Road and slipstream",n,1,rate,false);
        clip.SetData(samples,0);
        return clip;
    }

    void StartMotor()
    {
        if(motor==null)
        {
            motor=gameObject.AddComponent<AudioSource>();
            motor.loop=true;
            tyreNoise=gameObject.AddComponent<AudioSource>();
            tyreNoise.loop=true;
            roadBed=RoadTone(false);
            scrape=RoadTone(true);
        }
        intakes[model]??=EngineTone(model);
        gear=0;
        motor.clip=intakes[model];motor.volume=0;motor.pitch=.59f;
        tyreNoise.clip=roadBed;tyreNoise.volume=0;tyreNoise.pitch=.79f;
        MuteMotors(muted);
        motor.Play();tyreNoise.Play();
    }

    void MuteMotors(bool silent)
    {
        if(motor==null)return;
        motor.mute=tyreNoise.mute=silent;
    }
    void StopMotor()
    {
        if(motor==null)return;
        motor.Stop();tyreNoise.Stop();
    }
    void MotorSound(float throttle,bool braking,bool impact,float before,float dt)
    {
        float speed=Abs(mph);
        var tune=CoastCar.Fleet[model];
        bool sport=tune.Race;
        float[] ratios=Offroad?trailShift:sport?sportShift:touringShift;
        while(gear<ratios.Length-2 && speed>ratios[gear+1])gear++;
        while(gear>0 && speed<ratios[gear]-1.7f)gear--;
        float engine=Lerp(gear==0?.08f:.47f,.94f,InverseLerp(ratios[gear],ratios[gear+1],speed));
        if(tune.Electric)engine=Lerp(.09f,1,speed/tune.top);
        float load=braking?0:Abs(throttle);
        revs=Lerp(revs,engine*(.73f+.27f*load),1-Exp(-12*dt));
        motor.pitch=Lerp(sport?.51f:.49f,Offroad?1.97f:sport?2.71f:1.74f,revs);
        float volume=tune.Electric?.048f:model==6?.034f:Offroad?.094f:sport?.105f:.04f;
        if(model==20 || model==7 || model==30 || model==8 || model==23 || model==19 || model==34 || model==35 || model==36 || model==41)
            volume*=Lerp(.22f,1,InverseLerp(0,8,speed)+load*.28f);
        motor.volume=volume*(.44f+load*.69f+revs*.55f)*(cockpit?.68f:1);
        float speedFraction=Clamp01(speed/48);
        float rough=contactRumble*(Offroad?.105f:.067f);
        float skid=Clamp01(Abs(driftAngle)*.061f);
        tyreNoise.volume=Clamp01(speed*.22f)*(.027f+rough+.115f*skid+.09f*speedFraction+.046f*Abs(steering)
                            +(braking?.087f:0))*(cockpit?.67f:1);
        tyreNoise.pitch=(Offroad?.64f:.77f)+.56f*speedFraction+skid*.72f;
        impactDelay-=dt;
        if(!muted && impact && Abs(before)>2 && impactDelay<=0)
        {
            impactDelay=.28f;
            tyreNoise.volume=.26f;
            tyreNoise.PlayOneShot(scrape,.59f);
        }
    }
}
