using UnityEngine;
using static UnityEngine.Mathf;

public sealed partial class Fernwake
{
    AudioSource sounds, surf;
    AudioClip dirt, timberStep, stamp;
    bool muted;

    static AudioClip Clip(string name, float seconds, System.Func<float,float> sample)
    {
        const int hz=22050;
        var values=new float[(int)(seconds*hz)];
        for(int i=0;i<values.Length;i++) values[i]=sample((float)i/hz);
        var clip=AudioClip.Create(name,values.Length,1,hz,false);
        clip.SetData(values,0);
        return clip;
    }

    void SetupSounds()
    {
        sounds=gameObject.AddComponent<AudioSource>();
        surf=gameObject.AddComponent<AudioSource>();
        var rand=new System.Random(204);
        float noise=0;
        float Soft()=>noise=.91f*noise+.09f*((float)rand.NextDouble()*2-1);
        surf.clip=Clip("Tide",12,t=>Soft()*(.22f+.086f*Sin(t*PI/3)+.04f*Cos(t*PI/2))*Clamp01(Min(t,12-t)*9));
        surf.loop=true; surf.volume=.39f; surf.Play();
        dirt=Clip("Footfall",.17f,t=>Soft()*Exp(-24*t));
        timberStep=Clip("Cedar",.17f,t=>(.27f*Sin(770*t)+Soft())*Exp(-29*t));
        stamp=Clip("Field note",1.3f,t=>{
            float Note(float d,float hz)=>d>0?Sin(hz*d*2*PI)*Exp(-5*d)*Clamp01(d*110):0;
            return .21f*(Note(t,523.25f)+Note(t-.104f,659.26f)+Note(t-.21f,783.99f));
        });
    }
    void StepSound(bool pier)=>sounds.PlayOneShot(pier?timberStep:dirt,.54f);
    void Chime()=>sounds.PlayOneShot(stamp,.61f);
}
