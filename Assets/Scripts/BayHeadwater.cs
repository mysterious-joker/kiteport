using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The lower end of Winterglass' heat engine. Water leaves the ice
    // through a split spillway and drives the old canal pumps downstream.
    public static readonly Vector3 Mill=V(266,0,825);
    Transform winterWheel;
    void Headwater()
    {
        var ice=new BayMesh();var falls=new BayMesh();var cloud=new BayMesh();
        var metal=new BayMesh();var rim=new BayMesh();var bank=new BayMesh();
        var jade=C(0x12646a);var brass=C(0xe09a37);var frost=C(0xd9f7f9);
        var mine=new System.Random(6955);
        float Between(float a,float b)=>Lerp(a,b,(float)mine.NextDouble());
        // A mass of blue ice on the west lip of the continental divide.
        for(int j=-7;j<=6;j++)
        {
            float h=78+32*Sin(j*1.8f)+Between(-5,27);
            Vector3 toe=V(269+j*7.4f,-13,859+4*Cos(j*.7f));
            Vector3 ledge=toe+V(1,h*.6f,3);
            var c=Color.Lerp(C(0x267098),C(0x72c8d4),Between(0,1));
            ice.Pole(toe,ledge,12,8,c,7,C(0x7bd1e0));
            ice.Pole(ledge,toe+V(4,h,8),8.6f,3,C(0x74c5e2),6,frost);
            for(int k=0;k<4;k++)
            {
                Vector3 spur=toe+V(Between(-4,3),h*.62f,Between(-6,-3));
                ice.Pole(spur,spur+V(1,Between(-26,-6),-3),Between(.84f,2.5f),.04f,frost,6,c);
            }
        }
        for(int sign=-1;sign<=1;sign+=2)
        {
            var lip=Mill+V(sign*9,39,19);
            ice.Oval(lip-V(0,5,0),V(13,6,9),C(0x397a92),14,9,.1f);
            ice.Oval(lip,V(12,1.2f,9),frost,14,6,.08f);
            for(int k=0;k<9;k++)
            {
                var source=lip+V((k-4)*1.12f,.85f,Between(-8,-4));
                var end=source+V(Between(-1.8f,1.8f),-40,Between(-9,-5));
                var tint=Color.Lerp(frost,C(0x22aad7),Between(.16f,.8f));
                var w=Vector3.right*Between(.84f,2.54f);
                Vector3 Arc(float u)=>Vector3.Lerp(source,end,u)+V(0,8*Sin(u*PI),-2*Sin(u*PI));
                // Keep one continuous flow coordinate along the full arc so
                // foam does not restart at each bend in the sheet.
                for(int part=0;part<=10;part++)
                {
                    float u=part*.1f;
                    var a=Arc(u);
                    Vector3 edge=w*(.87f+.28f*u);
                    int n=falls.Point(a-edge,V(-1,1-2*u,0),tint,.82f);
                    falls.Point(a+edge,V(1,1-2*u,0),tint,.82f);
                    if(part>0)falls.Quad(n,n+1,n-1,n-2);
                }
                for(int j=0;j<5;j++)
                {
                    var spot=end+V(Between(-4,4),Between(.2f,3.5f),Between(-2,4));
                    Wisp(cloud,spot,V(5,0,0),V(0,Between(1,5),0),frost,.26f);
                    Wisp(cloud,spot,V(3,0,4),Vector3.up*3,frost,.18f);
                }
            }
            // Carved granite piers also mark the two different riverbanks.
            var foot=Mill+Vector3.right*sign*10;
            metal.Pole(foot-V(0,15,0),foot+V(0,11,0),3.66f,2,jade,8);
            for(int n=0;n<4;n++)
                metal.Pole(foot+V(0,3*n,0),foot+V(0,3*n+.39f,0),3,3,brass,8);
            metal.Pole(foot+V(0,11,0),foot+V(0,16,0),2.4f,.04f,brass,8);
            metal.Pole(foot+V(0,9.6f,0),Mill+Vector3.up*9.6f,.68f,.61f,jade,9);
            for(int n=0;n<60;n++)
            {
                float z=Between(398,768),x=268+14*Sin(.016f*z)+sign*Between(32,48);
                var p=Ground(x,z);
                if(p.y<.04f||Roadside(x,z,out _)<16)continue;
                if(n%3==0)Tree(bank,p,Between(5,13),true);
                else Fern(bank,p,Between(.6f,2.8f),false);
            }
        }
        // The return wheel was built to turn backwards. The stationary
        // axle, bearings and the actual swept circle block flight.
        for(int k=0;k<24;k++)
        {
            float phi=k*15;
            Vector3 At(float angle,float r,float z=0)=>Quaternion.Euler(0,0,angle)*V(0,r,z);
            for(int s=-1;s<=1;s+=2)
            {
                var a=At(phi,8,s*1.26f);
                rim.Pole(a,At(phi+15,8,s*1.26f),.34f,.34f,brass,8);
                if(k%3==0)rim.Pole(At(phi,1.5f,s*1.26f),a,.31f,.23f,jade,6);
            }
            rim.Box(At(phi,8.1f),V(.21f,1.57f,3.2f),k%3==0?brass:C(0x733b36),Quaternion.Euler(0,0,phi+19));
        }
        rim.Pole(V(0,0,-1.9f),V(0,0,1.9f),1.8f,1.8f,jade,16);
        rim.Pole(V(0,0,-2.2f),V(0,0,-1.89f),1.27f,1.27f,brass,8);
        winterWheel=rim.Finish("The return wheel",root,paint);
        winterWheel.position=Mill+Vector3.up*9.6f;
        for(int j=0;j<18;j++)
        {
            var q=Quaternion.Euler(0,0,j*20);
            Block(root,winterWheel.position+q*V(0,8,0),V(2.84f,1.62f,3.1f),q);
        }
        ice.Finish("Winterglass • western lip",root,paint,true);
        falls.Finish("The broken sluice",root,VeilMaterial(1),false,false);
        cloud.Finish("Ice breath",root,VeilMaterial(0),false,false);
        metal.Finish("Counterflow • old pylons",root,paint,true);
        bank.Finish("Banks of the meltwater",root,paint);
    }
    float wheelDegrees;
    public void WheelTime(float dt,bool frost)
    {
        wheelDegrees=Repeat(wheelDegrees+dt*(frost?-12:5),360);
        winterWheel.rotation=Quaternion.Euler(0,0,wheelDegrees);
    }
}
