using System.IO;
using UnityEngine;

// Optional diagnostic on the game's AudioListener. It records only Unity's
// output mix, never the microphone or other applications.
public sealed class BayMixCheck : MonoBehaviour
{
    float[] samples;
    int sampleRate;
    volatile int count;
    void Awake()
    {
        sampleRate=AudioSettings.outputSampleRate;
        samples=new float[sampleRate*9];
    }
    void OnAudioFilterRead(float[] data,int channels)
    {
        var output=samples;
        if(output==null)return;
        int at=count;
        for(int i=0;i<data.Length && at<output.Length;i+=channels)
        {
            float mono=0;
            for(int j=0;j<channels;j++)mono+=data[i+j];
            output[at++]=mono/channels;
        }
        count=at;
    }
    public bool Finish(string file)
    {
        int n=count;
        float peak=0;
        double energy=0;
        using var writer=new BinaryWriter(File.Create(file));
        writer.Write("RIFF".ToCharArray());writer.Write(36+n*2);writer.Write("WAVEfmt ".ToCharArray());
        writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(sampleRate);
        writer.Write(sampleRate*2);writer.Write((short)2);writer.Write((short)16);
        writer.Write("data".ToCharArray());writer.Write(n*2);
        for(int i=0;i<n;i++)
        {
            float v=samples[i];
            energy+=v*v;
            peak=Mathf.Max(peak,Mathf.Abs(v));
            writer.Write((short)(Mathf.Clamp(v,-1,1)*32767));
        }
        Debug.Log($"BAY MIX {n} samples, peak {peak}, RMS {System.Math.Sqrt(energy/System.Math.Max(1,n))}");
        return n>=sampleRate*5 && peak<1 && energy/n>.000001;
    }
}
