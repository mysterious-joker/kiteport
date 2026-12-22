using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        // Each lock has a transported scalp-to-end tangent and its own UV chart.
        // The tangent drives a long moving specular highlight. Fine tapered
        // hairs break the silhouettes without a transparent hair-card pass.
        void Tress(BayMesh m,Color color,float root,float end,Vector3 a,Vector3 b,
                   Vector3 c,Vector3 d,int samples=9,float flat=.72f)
        {
            float seed=Sin(Identity*.41f+a.x*256+d.y*151+d.x*311);
            int stray=(!Villager||resident) && root>.0052f?2:0;
            int count=root>.009f?8:6;
            if(Villager && !resident){samples=Min(samples,9);count=5;}
            var right=Vector3.right;
            if(Abs((b-a).normalized.x)>.885f)right=Vector3.up;
            int stride=count+1+stray*2;
            for(int j=0;j<=samples;j++)
            {
                float t=j/(float)samples,u=1-t;
                var p=a*(u*u*u)+b*(3*u*u*t)+c*(3*u*t*t)+d*(t*t*t);
                var forward=((b-a)*(u*u)+(c-b)*(2*u*t)+(d-c)*(t*t)).normalized;
                var up=Vector3.Cross(forward,right).normalized;
                right=Vector3.Cross(up,forward).normalized;
                float radius=Lerp(root,end,t*t);
                float twist=.31f*Sin(t*PI*1.13f+seed);
                for(int i=0;i<=count;i++)
                {
                    float f=i/(float)count,turn=2*PI*f+twist;
                    var width=right*Cos(turn);var tall=up*Sin(turn);
                    var normal=(width+tall/flat).normalized;
                    float crease=1+.069f*Sin(turn*5+seed+t);
                    float shade=.92f+.092f*Sin(turn*3+seed)+.077f*Sin(5*t);
                    int k=m.Point(p+(width+tall*flat)*(radius*crease),normal,color*shade,
                        new Vector2(f,t),forward,.79f);
                    if(i>0 && j>0)m.Quad(k-stride-1,k-stride,k,k-1);
                }
                for(int i=0;i<stray;i++)
                {
                    float tress=twist+PI*(seed+i*.87f)+t*(.65f+seed*.34f);
                    var radial=right*Cos(tress)+up*(Sin(tress)*flat);
                    var n=radial.normalized;
                    var side=Vector3.Cross(n,forward).normalized;
                    var hairPoint=p+radial*(radius*(.93f+.18f*Sin(t*PI))+.0044f*Sin(t*PI));
                    float width=.00047f*(1-t*t);
                    var hue=color*(1.04f+.14f*i+.07f*seed);
                    int k=m.Point(hairPoint-side*width,n,hue,new Vector2(0,t),forward,.79f);
                    m.Point(hairPoint+side*width,n,hue,new Vector2(.09f,t),forward,.79f);
                    if(j>0)m.Quad(k-stride,k-stride+1,k+1,k);
                }
            }
        }

        // A fine irregular hairline and layer of guard hairs bridge the visible
        // seam from the scalp to each groom. Jian's temples recede further back.
        void Temples(BayMesh m)
        {
            int n=Villager && !resident?12:27;
            foreach(int s in both)
            {
                for(int i=0;i<n;i++){
                    float t=i/(float)(n-1),grain=.5f+.5f*Sin(i*2.6f+Identity);
                    float x=s*(.003f+.076f*t);
                    float y=(elder?.111f:Young?.085f:.086f)-.038f*t*t+.007f*grain;
                    var p=Cheek(x,y,.00014f);
                    var q=V(.102f*s,-.005f-.043f*t,-.009f);
                    var b=p+V(.02f*s,.032f,.014f);
                    var c=V(.138f*s,.152f-.129f*t,.087f-.043f*t);
                    Tress(m,Color.Lerp(hair,skin,.16f*grain),.00032f+.00036f*grain,.00007f,p,b,c,q,7,.48f);
                }
                if(elder && !Villager){
                    for(int i=0;i<18;i++){
                        float t=i/17f;
                        var p=Cheek((.007f+.054f*t)*s,-.101f+.037f*t,.0001f);
                        var q=V(.04f*t*s,-.528f+.119f*t+.019f*Sin(i*3),.228f+.026f*t);
                        Tress(m,Color.Lerp(C(0xb1a395),pearl,t*.82f),.0021f,.000035f,p,
                            V((.015f+.083f*t)*s,-.164f,.193f),V((.019f+.052f*t)*s,-.344f,.143f),q,17,.43f);
                    }
                }
            }
        }
    }
}
