using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The old rail embankment runs along the inner dune. West of it a
    // sheltered marina cuts into the beach, then opens onto the outer key.
    static float Coastline(float x,float z,float h)
    {
        if(x> -1638 || z< -1140 || z>10)return h;
        float sand=5-16*Line(-x+9*Sin(z*.034f)+4*Sin(z*.061f),1653,1742);
        sand=Lerp(sand,5,Range(x,-1660,-1648,4)*Range(z,-262,-242,5));
        if(x< -1740)sand=Lerp(sand,h,Line(-x,1740,1820));
        float dx=(x+1835)/121,dz=(z+765)/172;
        float radius=Sqrt(dx*dx+dz*dz)+.016f*Sin(.098f*z);
        float island=5-24*Line(radius,.72f,1.14f);
        if(radius<1.14f)sand=Max(sand,island);
        // An inlet branches north between the villas and the key's high street.
        float cut=Max(Range(x,-1820,-1812,5)*Range(z,-811,-716,8),Range(z,-787,-777,6)*Range(x,-1815,-1715,7));
        sand=Lerp(sand,Min(-4,sand),cut);
        return Lerp(h,sand,Range(z,-1090,-42,46)*Line(-x,1638,1651));
    }

    void Bayfront()
    {
        BayMesh road=new(),rims=new(),lights=new();
        // Edge-to-edge ribbons share all section endpoints. The mesh itself is
        // the road collider, so the steering and wheel probes follow its camber.
        void DriveLine(Vector3[] points,bool span,bool barrier)
        {
            const float half=6;
            Vector3 Side(int i)
            {
                var d=points[Min(i+1,points.Length-1)]-points[Max(i-1,0)];
                return Vector3.Cross(Vector3.up,d).normalized;
            }
            for(int i=0;i<points.Length-1;i++)
            {
                Vector3 a=points[i],b=points[i+1],u=Side(i),v=Side(i+1);
                Vector3 up=Vector3.up;
                road.Face(a-u*half,b-v*half,b+v*half,a+u*half,C(0x474c5e));
                if(i%2==0)
                    lights.Face(a-u*.1f+up*.028f,b-v*.1f+up*.028f,b+v*.1f+up*.028f,a+u*.1f+up*.028f,MGold);
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 p=a+u*s*half,q=b+v*s*half;
                    MBeam(rims,p-u*s*.45f,q-v*s*.45f,.12f,MStone);
                    if(!span)continue;
                    rims.Face(p,q,q-up*1.4f,p-up*1.4f,C(0x586978));
                    if(!barrier || i==0 || i==points.Length-2)continue;
                    MBeam(rims,p+up*.47f,q+up*.47f,.89f,MStone);
                    MBeam(lights,p+up*.94f,q+up*.94f,.11f,MFrost);
                }
                if(span && i%4==1)
                {
                    rims.Pole(a-up*36,a-up*.15f,1.4f,2,MStone,8);
                    rims.Box(a-up*.82f,V(4.2f,1.4f,4.2f),MSteel);
                }
            }
        }

        for(int i=0;i<2;i++)
        {
            float z=i==0?-830:-695;
            var bridge=new Vector3[33];
            for(int j=0;j<=32;j++)
            {
                float t=j/32f;
                float bow=Sin(t*PI);
                bridge[j]=V(-1591-244*t,5.16f+6.1f*bow*bow*(1-Line(t,.58f,.84f)),
                            z+(i==0?-1:1)*10.6f*bow*bow);
            }
            // Leave the first six sections open at grade under the train
            // and through the coast road junction.
            for(int j=0;j<8;j++)bridge[j].y=5.16f;
            for(int j=8;j<15;j++)bridge[j].y=Lerp(5.16f,bridge[j].y,(j-7)/8f);
            var ramp=new Vector3[8];System.Array.Copy(bridge,ramp,8);
            DriveLine(ramp,false,false);
            var span=new Vector3[26];System.Array.Copy(bridge,7,span,0,26);
            DriveLine(span,true,true);
        }

        var drive=new Vector3[125];
        for(int j=0;j<drive.Length;j++)
        {
            float z=-1100+1080*j/124f;
            float x=-1632+5*Sin(.024f*z);
            if(Abs(z+560)<80)x=Lerp(-1657,x,Line(Abs(z+560),32,80));
            drive[j]=V(x,5.15f,z);
        }
        DriveLine(drive,false,false);
        for(int j=0;j<9;j++)
        {
            float z=-1100+j*135;
            if(j==2 || j==3 || j==4)continue;
            DriveLine(new[]{V(-1591,5.17f,z),V(-1611,5.17f,z),V(-1632,5.17f,z)},false,false);
        }
        var crescent=new Vector3[35];
        for(int j=0;j<crescent.Length;j++)
        {
            float a=PI*j/(crescent.Length-1);
            crescent[j]=V(-1835-68*Sin(a),5.15f,-762.5f+67.5f*Cos(a));
        }
        DriveLine(crescent,false,false);
        // One ribbon with shared vertex normals through the slalom. Separate
        // segments left a triangular wedge open at the outside of each bend.
        var canal=new Vector3[37];
        for(int j=0;j<canal.Length;j++)
            canal[j]=V(-1835+6*Sin(j*1.4f/6),5.18f,-830+3.75f*j);
        DriveLine(canal,false,false);
        var villas=new BayMesh();
        var glass=new BayMesh();
        for(int j=0;j<3;j++)
        {

            var b=V(-1791,5,-801+39*j);
            var angle=Yaw(259+10*j);
            Villa(villas,glass,lights,b,angle,j==1?C(0xf0c1ae):MStone);
            CanalHouse(villas,glass,lights,b,angle,j);
            Pool(villas,lights,glass,b+V(20,0,0),Yaw(0),9,19);
            for(int s=-1;s<=1;s+=2)
            {
                FanPalm(villas,b+V(-14,0,s*8),13+j);
            }
        }
        var watch=V(-1835,5,-857);
        for(int i=0;i<6;i++)
            villas.Pole(watch+V(0,i*7,0),watch+V(0,(i+1)*7,0),6-i*.48f,6-(i+1)*.48f,i%2==0?MStone:C(0xef5c46),14);
        villas.Pole(watch+V(0,42,0),watch+V(0,43,0),5,5,MSteel,14);
        lights.Pole(watch+V(0,43,0),watch+V(0,46,0),3.4f,3.4f,MGold,14);
        villas.Pole(watch+V(0,46,0),watch+V(0,50,0),5,.4f,MSteel,14);
        villas.Finish("Starling Key • canal villas",root,paint,true);
        glass.Finish("Starling Key • glazing",root,metroGlass,false,false);
        road.Finish("Coast road and key bridges",root,paint,true).gameObject.layer=TerrainLayer;
        rims.Finish("Causeway rails",root,paint,true);
        lights.Finish("Starling lights",root,metroLights,false,false);
        Beach();
        Marina();
        Signature();
    }

    void Beach()
    {
        var sand=new BayMesh();var cloth=new BayMesh();
        for(int i=0;i<92;i++)
        {
            float z=-1082+i*11.5f;
            if(Abs(z+560)<68 || Abs(z+1100-Round((z+1100)/135)*135)<10)continue;
            float x=-1632+5*Sin(.024f*z);
            for(int s=-1;s<=1;s+=2)
            {
                var p=Ground(x+s*MR(9,12),z);
                if(p.y>2){float high=MR(8,16);if(z< -420 || s<0)FanPalm(sand,p,high);}
            }
            if(z< -408 || i%4==2)continue;
            var beach=Ground(-1662+MR(-6,7),z);
            if(beach.y<1 || Abs(z+252)<14)continue;
            var top=beach+V(0,3,0);
            sand.Pole(beach-Vector3.up,top,.09f,.06f,MStone,6);
            Color color=C(MNeon[i%5]);
            for(int k=0;k<12;k++)
            {
                Vector3 Vertex(int index)=>top+Ring(index*PI/6)*2.31f-Vector3.up*.78f;
                var a=Vertex(k);var b=Vertex(k+1);
                cloth.Face(top,a,b,top,k%2==0?MStone:color);
                cloth.Face(a,a-V(0,.24f,0),b-V(0,.24f,0),b,k%2==0?MStone:color);
            }
            for(int s=-1;s<=1;s+=2)
            {
                var pos=Ground(beach.x-1,z+1.46f*s);
                sand.Box(pos+V(0,.24f,0),V(2.41f,.33f,.84f),MStone);
                sand.Box(pos+V(.89f,.68f,0),V(.71f,.26f,.85f),color,Quaternion.Euler(0,0,40));
            }
        }
        // Lifeguard cabins and rescue boards mark supervised beach access.
        for(int i=0;i<3;i++)
        {
            var p=Ground(-1651,-98-131*i);
            for(int s=-1;s<=1;s+=2)
            for(int j=-1;j<=1;j+=2)
                sand.Pole(p+V(s*1.61f,-1,j*1.61f),p+V(s*1.61f,3,j*1.61f),.16f,.16f,MStone,6);
            sand.Box(p+V(0,3,0),V(6,.22f,6),MStone);
            sand.Box(p+V(0,4.5f,0),V(4,3,4),C(0x18b2b5));
            sand.Box(p+V(0,5.31f,0),V(4.15f,.86f,4.15f),MGlass);
            sand.Box(p+V(0,6,0),V(6,.4f,5.44f),C(0xff674a),Quaternion.Euler(0,0,6));
            sand.Oval(p+V(0,.52f,-3.22f),V(.32f,.44f,2.14f),C(0xff8040),10,5);
        }
        BeachVolley(sand,cloth);
        sand.Finish("Sun coral • palm beach",root,paint,true,false);
        cloth.Finish("Cabana parasols",root,paint);
    }

    void Marina()
    {
        var pier=new BayMesh();var lamps=new BayMesh();
        var glass=new BayMesh();
        var edge=V(-1657,5,-465);
        var quay=V(-1720,1.01f,-465);
        MBeam(pier,edge-V(0,2,0),quay-V(0,2,0),4,C(0xb17c54));
        pier.Box(quay+V(-43,-.46f,0),V(90,.91f,6),C(0xedbd7e));
        for(int k=0;k<5;k++)
        {
            var end=quay-V(18*k+4,0,0);
            pier.Box(end-V(0,.39f,0),V(2.31f,.76f,58),C(0xe9bc89));
            for(int s=-1;s<=1;s+=2)
            {
                pier.Pole(end+V(0,-41,28*s),end+V(0,.71f,28*s),.36f,.36f,MSteel,6);
                lamps.Oval(end+V(0,.89f,28*s),Vector3.one*.34f,MFrost,6,4);
                var hull=end+V(-8.8f,-1,18*s);
                var q=Yaw(s==1?0:180);
                Vector3 Y(float x,float y,float z)=>hull+q*V(x,y,z);
                float w=MR(2.72f,4.12f),length=MR(9,13);
                var navy=C(k%2==0?0x09537b:0x264764);
                pier.Oval(hull,V(w,2.4f,length),navy,20,8);
                pier.Oval(hull+V(0,.81f,0),V(w+.14f,1.79f,length+.15f),MStone,20,6);
                pier.Box(Y(0,2.42f,-1),V(w*1.46f,1.13f,length*1.12f),MStone,q);
                glass.Box(Y(0,3.35f,-2),V(w*1.3f,1.3f,length*.82f),MGlass,q);
                pier.Box(Y(0,3.29f,-2),V(w*1.27f,1.31f,length*.81f),MSteel,q);
                pier.Box(Y(0,4.18f,-2),V(w*1.54f,.48f,length*.91f),MStone,q);
                pier.Pole(Y(0,4.18f,-3),Y(0,8,-2),.24f,.074f,MStone,7);
                lamps.Oval(Y(0,8,-2),Vector3.one*.2f,s==1?C(0xff4751):C(0x35e9b4),7,3);
            }
        }
        pier.Finish("Flying Fish marina",root,paint,true);
        lamps.Finish("Navigation lamps",root,signalMaterial,false,false);
        glass.Finish("Yacht sun decks",root,metroGlass,false,false);
    }
}
