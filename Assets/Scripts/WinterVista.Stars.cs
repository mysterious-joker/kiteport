using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

sealed partial class WinterVista
{
    // The apparition is a projection into veils of mist on the far shore.
    // It casts nothing, never penetrates the ice, and disperses on approach.
    void FirstStars()
    {
        var curtain=new BayMesh();
        Vector3 origin=V(246,32.06f,1496);
        var e=V(.88f,0,.475f).normalized;
        curtain.Face(origin-e*16,origin-e*16+up*26,origin+e*36+up*26,origin+e*36,snow);
        var silk=new Material(ice);silk.SetFloat("_Lake",4);
        curtain.Scenery("One breath • lake mist",root,silk,false,false).gameObject.layer=6;
        var skiff=new BayMesh();
        var p=origin-e*8.24f+V(3.6f,0,-6.7f);
        var heading=Yaw(-22);
        Vector3 Ship(float x,float y,float z)=>p+heading*V(x,y,z);
        Vector3 Strake(int i,int j,int side){
            float t=i/9f-1;float u=j*.2f;
            return Ship(t*(1.72f+.35f*u),.04f+.682f*u+.325f*t*t,side*(.143f+.581f*Sqrt(u))*(1-t*t));
        }
        foreach(int side in sides){
            for(int i=0;i<18;i++){
                for(int j=0;j<5;j++){
                    skiff.surface=FinishID.Oak;
                    var a=Strake(i,j,side);var b=Strake(i+1,j,side);
                    var c=Strake(i+1,j+1,side);var d=Strake(i,j+1,side);
                    skiff.Face(a,b,c,d,j==4?green:j%2==1?bark:cedar);
                    skiff.Pole(a,b,.019f,.019f,fir,6);
                    if(j==4)skiff.Pole(c,d,.045f,.045f,frost,7);
                    if(i%4==2)skiff.Pole(a,d,.03f,.03f,wood,6);
                }
            }
        }
        skiff.Box(p+up*.043f,V(3.43f,.077f,.301f),fir,heading);
        for(int j=-1;j<=1;j++)skiff.Box(Ship(j*1.02f,.624f,0),V(.31f,.082f,j==0?1.324f:1.042f),wood,heading);
        WarmLantern(skiff,Ship(-1.06f,.677f,.015f),.44f);
        var pin=Ship(-3.31f,0,-.5f);
        skiff.Pole(pin,pin+up*.79f,.12f,.094f,fir);
        skiff.Oval(pin+up*.791f,V(.118f,.047f,.118f),snow);
        for(int j=0;j<10;j++){
            Vector3 Knot(float t)=>Vector3.Lerp(Ship(-2.01f,.985f,0),pin+up*.534f,t)-up*(.413f*Sin(t*PI));
            skiff.Pole(Knot(j*.1f),Knot((j+1)*.1f),.021f,.021f,honey,7);
        }
        skiff.Scenery("The mail run • frozen in",root,winterCraft).gameObject.layer=6;
        Stop(p+up*.38f,V(3.43f,.746f,1.084f),heading);
        Stop(pin+up*.39f,V(.19f,.78f,.19f));
    }
}
