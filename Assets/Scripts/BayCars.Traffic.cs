using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

sealed partial class BayCars
{
    // A traffic master is built once per model. Its instanced children share
    // mesh data and do not allocate cabin, suspension or door objects.
    public BayCars(CoastCar road,BayMesh m,Color body)
    {
        spec=road;
        Sport=road.id==1;Trail=road.id==3;
        halfLength=road.length;tyreRadius=road.radius;axle=road.axle;
        lines=Trail?trailLines:Sport?sportLines:road.id==0?touringLines:Stations();
        float start=lines[0].x,end=lines[lines.Length-1].x;
        float rear=Trail?-2.09f:Sport?-1.58f:BackScreen;
        float front=Trail?1.04f:Sport?1.046f:FrontScreen;
        float belt=Trail?1.215f:Sport?.723f:Belt;
        float cap=road.canopy,roof=road.Utility?.784f:road.Race?.601f:.716f;
        float scale=road.width/(Trail?1.102f:road.Race?1.074f:1.022f);
        int[] bands={0,2,4,5,8};
        foreach(int s in sides)
        {
            Vector3 Point(float z,int band)
            {
                var at=Surface(z,bands[band],s);
                at.x*=scale;at.z*=halfLength/Max(-start,end);return at;
            }
            for(int j=0;j<22;j++)
            {
                float a=Lerp(start,end,j/22f),b=Lerp(start,end,(j+1)/22f);
                for(int k=0;k<4;k++)
                {
                    var p=Point(a,k);var q=Point(b,k);
                    var r=Point(b,k+1);var t=Point(a,k+1);
                    if(s>0)m.Face(p,q,r,t,body);else m.Face(p,t,r,q,body);
                }
            }
            foreach(float z in new[]{start,end})
            {
                var center=V(0,.23f,Sign(z)*halfLength);
                for(int j=0;j<4;j++)
                    m.Face(center,Point(z,j),Point(z,j+1),center,body);
            }
            float w=s*road.width*.864f;
            var f=V(w,belt,front);var aPillar=V(roof*s,cap,road.roofFront);
            var bPillar=V(roof*s,cap,road.roofBack);var rGlass=V(w,belt,rear);
            m.Face(f,aPillar,bPillar,rGlass,glass);
            Beam(m,f,aPillar,.045f,body);Beam(m,rGlass,bPillar,.053f,body);
            if(spec.FourDoors)Beam(m,Vector3.Lerp(f,rGlass,.432f),Vector3.Lerp(aPillar,bPillar,.44f),.042f,carbon);
            m.Face(V(0,belt,front),f,aPillar,V(0,cap,road.roofFront),glass);
            m.Face(V(0,belt,rear),rGlass,bPillar,V(0,cap,road.roofBack),glass);
            m.Face(V(0,cap,road.roofFront),aPillar,bPillar,V(0,cap,road.roofBack),Trail?carbon:body);
            if(spec.Race)
                m.Face(V(.955f*s,.621f,-.77f),V(.956f*s,.221f,-.806f),V(.933f*s,.273f,.549f),V(.934f*s,.436f,.165f),carbon);
        }
        m.Box(V(0,.255f,0),V(road.width*1.72f,.171f,road.length*1.97f),carbon);
        if(!road.Electric)
        {
            float y=Trail?.887f:road.Race?.297f:.581f;
            m.Box(V(0,y,road.length),V(.862f,road.Race?.163f:.434f,.051f),carbon);
            int count=Trail?7:12;
            for(int i=0;i<=count;i++)m.Box(V(i*.81f/count-.405f,y,road.length+.029f),V(Trail?.038f:.015f,road.Race?.148f:.425f,.019f),Trail?body:steel);
        }
        if(Trail)m.Pole(V(0,1.102f,-halfLength),V(0,1.102f,-halfLength-.153f),.402f,.402f,carbon,15);
    }
}
