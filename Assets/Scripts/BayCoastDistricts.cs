using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // Palm crowns are split along the rachis. Paired fans and drooping tips
    // break the silhouette while the trunk follows a wind-bent centreline.
    static void FanPalm(BayMesh m,Vector3 p,float height)
    {
        float seed=p.x*1.743f+p.z*3.123f;
        var lean=Ring(seed)*height*.11f;
        Vector3 Stem(float t)=>p+Vector3.up*t*height+lean*Sin(t*1.93f);
        for(int i=0;i<8;i++)
        {
            float width=.18f+.11f*(1-i/8f);
            var bark=C(i%2==0?0x99694f:0x805139);
            m.Pole(Stem(i/8f),Stem((i+1)/8f),i==0?.43f:width+.036f,width,bark,6);
        }
        var top=Stem(1);
        m.Oval(top-Vector3.up*.24f,V(.55f,.65f,.55f),C(0x74532c),6,4);
        for(int j=0;j<12;j++)
        {
            var d=Ring(seed+2.4f*j);
            var side=Vector3.Cross(d,Vector3.up);
            float span=(.34f+.045f*Sin(1.6f*j+seed))*height;
            float droop=.94f-.061f*j;
            Vector3 At(float a)=>top+span*(d*a+Vector3.up*(.78f*a-droop*a*a*1.44f));
            Color green=Color.Lerp(C(0x167453),C(0xa8cf4c),.33f+.3f*Sin(seed+3.2f*j));
            for(int i=0;i<6;i++)
            {
                float u=i/6f,v=(i+1)/6f;
                float width=.18f*span*Sin(PI*(.05f+.91f*u));
                var a=At(u);
                var b=At(v);
                for(int s=-1;s<=1;s+=2)
                {
                    var edge=b+width*(s*side-Vector3.up*.67f+d*.19f);
                    var normal=Vector3.up+side*.3f*s;
                    int k=m.Point(a,normal,green,u*.66f);
                    m.Point(b,normal,green*1.13f,v*.68f);
                    m.Point(edge,normal,green*.82f,v*.79f);
                    m.Point(edge-d*.135f*span,normal,green*.92f,v*.73f);
                    m.Quad(k,k+1,k+2,k+3);
                }
            }
        }
    }

    void StreetPalm(BayMesh m,Vector3 p,float h)
    {
        m.Pole(p,p+V(0,.38f,0),1.34f,1.48f,C(0xf9d8bc),10);
        m.Pole(p+V(0,.38f,0),p+V(0,.4f,0),1.31f,1.31f,C(0x588440),10);
        FanPalm(m,p+V(0,.4f,0),h);
    }

    // Reclaim whole parcels for different uses instead of giving every corner
    // four identical towers. Lines of sight open between the low-rise quarters.
    bool Quarter(int i,int j,Vector3 p,BayMesh m,BayMesh street,BayMesh lights)
    {
        if(i==2 && j==4 || i==4 && j==7 || i==3 && j==3)return false;
        var glass=new BayMesh();
        if(i==0 && j==4)SunsetRow(m,glass,lights,street);
        else if(i==4 && j==4)Dynamo(m,glass,lights,p);
        else if(i==2 && j==1)Stadium(m,glass,lights,p);
        else if(i==0 && j==0)Yard(m,glass,lights,p);
        else if((j==3 || j==4) && i<5)
        {
            bool north=j==4;
            int n=2*i+(north?1:0);
            string[] names={"PALMA","AZURE","COVE","SOLA","VENUS","LUX","MARLIN","VISTA","OASIS"};
            var accent=C(MNeon[n%5]);
            var shell=C(MHome[(n+1)%5]);
            var q=Yaw(north?0:180);
            var front=p+q*V(i%2==0?-7:7,0,-11);
            Club(m,glass,lights,front,q,accent,shell,names[n],3+n%4);
            var rear=p+q*V(n%3==0?-24:21,0,30);
            Biscayne(m,glass,lights,rear,13,12,13+n*3,accent);
            if(i==1 || i==3)
                Biscayne(m,glass,lights,rear+q*V(n%3==0?47:-47,0,0),12,13,21+n,MFrost);
            else
                Pool(m,lights,glass,rear+q*V(n%3==0?42:-42,0,0),q,23,14);
        }
        else if(i==0 || i==1 && j>=5 || i==5 && j==7)
        {
            int n=(j+2*i)%5;
            var q=Yaw(14+6*Sin(j*3));
            var a=p+V(16,0,-17);
            Biscayne(m,glass,lights,a,21,13,10+j*2,C(MNeon[n]));
            string[] signs={"AURA","SAND","ARCO","LIDO","TIDE"};
            Club(m,glass,lights,p+V(-14,0,26),Yaw(180),C(MNeon[n]),C(MHome[n]),signs[n],3);
            Pool(m,lights,glass,p+V(-28,0,-19),q,23,32);
        }
        else if((j<=1 || i==5 && j<=4) && i!=4)
        {
            var rot=Yaw(((i+j)%2==1?1:-1)*26);
            MStrip(m,p+V(0,.141f,0),rot*Vector3.forward,124,12,C(0x657789));
            for(int s=-1;s<=1;s+=2)
            {
                var a=p+rot*V(24*s,0,-12);
                Villa(m,glass,lights,a,rot*Yaw(90*s),s==1?MStone:C(0xefac8d));
                Pool(m,lights,glass,p+rot*V(24*s,0,22),rot,25,12);
            }
            for(int k=-2;k<=2;k++)for(int s=-1;s<=1;s+=2)
                StreetPalm(street,p+rot*V(8*s,0,k*19),8+MR(0,5));
        }
        else if((j+i)%3==1 || i==1 && j==2)
        {
            var q=Yaw((i+j)%2==0?0:180);
            Biscayne(m,glass,lights,p+q*V(-14,0,-8),23,27,17+i*j,C(MNeon[j%5]));
            if(j==2 || j==5) Pool(m,lights,glass,p+q*V(-12,0,36),q,38,12);
            else MStrip(m,p+q*V(-12,.14f,36),Vector3.right,70,19,C(0x63a35b));
            CarPark(m,lights,p+q*V(31,0,1),q);
        }
        else return false;
        glass.Finish("Meridian • reflective glazing",root,metroGlass,false,false);
        return true;
    }

    void Biscayne(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p,float rx,float rz,int floors,Color accent)
    {
        const int count=18;
        float height=floors*3.76f;
        var top=p+V(0,height,0);
        Vector3 Rim(int k,float h,float width=1)
        {
            float u=2*PI*k/count+.13f;
            return p+V(rx*Sin(u)*width,h,rz*Cos(u)*width);
        }
        for(int i=0;i<count;i++)
        {
            var a=Rim(i,0);
            var b=Rim(i+1,0);
            var y=Vector3.up*height;
            glass.Face(a,b,b+y,a+y,C(i%4==0?0x176d8a:0x28688c));
            var outward=(a+b)*.5f-p;
            var lean=outward.normalized*.08f;
            MBeam(m,a,a+y,i%3==0?.59f:.24f,MStone);
            if(i%3==0)MBeam(lights,a+lean*4,a+y+lean*4,.16f,accent);
            for(int k=0;k<floors;k++)
            {
                float h=3.76f*k;
                float over=k%4==0?1.1f:1.03f;
                var ledge=Vector3.up*.35f;
                var u=Rim(i,h,over);var v=Rim(i+1,h,over);
                m.Face(u,v,v+ledge,u+ledge,MStone);
                m.Face(u+ledge,v+ledge,Rim(i+1,h,1),Rim(i,h,1),C(0xafb9c1));
                if(Sin(k*7+i*2.7f+p.z)>.24f)
                {
                    var l=Vector3.Lerp(a,b,.15f)+lean+V(0,h+1.1f,0);
                    var r=Vector3.Lerp(a,b,.8f)+lean+V(0,h+1.1f,0);
                    lights.Face(l,r,r+V(0,1.96f,0),l+V(0,1.96f,0),k%3==0?C(0xffc073):MFrost*.68f);
                }
            }
            MBeam(lights,Rim(i,height),Rim(i+1,height),.67f,accent);
            int cap=m.Point(top,Vector3.up,MStone);
            m.Point(Rim(i,height),Vector3.up,MStone);
            m.Point(Rim(i+1,height),Vector3.up,MStone);
            m.Tri(cap,cap+1,cap+2);
        }
        // The glass lives in its own material batch. Back it with the same
        // polygon, inset 10 cm so adjacent curved façades stay solid.
        for(int i=0;i<count;i++)
            m.Face(Rim(i,0,.994f),Rim(i+1,0,.994f),Rim(i+1,height,.994f),Rim(i,height,.994f),MSteel);
        if(rx>=20 && rz<20)
        {
            Pool(m,lights,glass,top+Vector3.up*.035f,Quaternion.identity,22,9);
            for(int i=0;i<count;i++)
            {
                var rail=Rim(i,height+1.21f);
                MBeam(m,Rim(i,height),rail,.18f,MSteel);
                MBeam(m,rail,Rim(i+1,height+1.21f),.16f,MStone);
            }
            return;
        }
        m.Pole(top,top+V(0,3.2f,0),Min(rx,rz)*.66f,Min(rx,rz)*.58f,MStone,18);
        lights.Pole(top+V(0,3.21f,0),top+V(0,3.43f,0),Min(rx,rz)*.54f,Min(rx,rz)*.54f,C(0x1dc9d1),18);
    }

    static void Club(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p,Quaternion q,
                     Color neon,Color wall,string title,int floors)
    {
        Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
        Vector3 face=q*Vector3.back;
        float h=6+floors*3.8f;
        var cream=C(0xffedd0);
        m.Box(P(0,h*.5f,0),V(60,h,22),wall,q);
        m.Box(P(0,2.75f,-17),V(47,5.5f,15),MSteel,q);
        m.Box(P(0,h+.5f,0),V(61,1,22.9f),cream,q);
        for(int s=-1;s<=1;s+=2)
        {
            var basePos=P(s*29,0,-3);
            m.Pole(basePos,basePos+V(0,h,0),7,7,wall,18);
            for(int k=0;k<floors;k++)
            {
                float y=6+3.8f*k;
                var lip=basePos+V(0,y,0);
                m.Pole(lip,lip+V(0,.52f,0),8,8,cream,18);
                lights.Pole(lip-V(0,.17f,0),lip,7.85f,7.85f,neon,18);
                glass.Pole(lip+V(0,.56f,0),lip+V(0,3.25f,0),7.13f,7.13f,MGlass,18);
                MPanel(glass,P(s*18,y+2,-11.04f),face,22,2.42f,MGlass);
                m.Box(P(s*18,y+.2f,-11.8f),V(23,.41f,2.2f),cream,q);
                lights.Box(P(s*18,y-.03f,-12.8f),V(23,.1f,.15f),neon,q);
                for(int j=0;j<6;j++)
                    m.Box(P(s*(8+4*j),y+1.84f,-11.22f),V(.25f,3.2f,.42f),cream,q);
            }
            for(int i=0;i<3;i++)
            {
                float ht=h+6-i*1.53f;
                m.Box(P(s*(1.36f+2.28f*i),ht*.5f,-11.33f),V(2.14f,ht,2.65f),cream,q);
                lights.Box(P(s*(1.36f+2.28f*i),ht*.5f,-12.69f),V(.29f,ht,.23f),neon,q);
            }
            m.Pole(P(s*22,0,-23),P(s*22,6,-23),.45f,.34f,MGold,10);
            FanPalm(m,P(s*25,0,-28),11);
        }
        MPanel(glass,P(0,2.7f,-24.6f),face,43,5.1f,MGlass);
        for(int j=-8;j<=8;j++)m.Box(P(2.6f*j,2.67f,-24.72f),V(.15f,5.33f,.18f),cream,q);
        for(int j=0;j<3;j++)
        {
            var ledge=P(0,5.65f+.61f*j,-22);
            m.Box(ledge,V(51-j*2,.56f,12),cream,q);
            lights.Box(ledge+face*6.05f,V(51-j*2,.31f,.17f),neon,q);
        }
        var panel=P(0,9.52f,-25.67f);
        m.Box(panel,V(27,5.27f,.79f),C(0x252040),q);
        MWord(lights,panel+face*.53f,face,title,neon,.58f);
        // Three scalloped rays above the centre of a Streamline marquee.
        for(int k=-5;k<=5;k++)
        {
            float a=k*PI/12;
            MBeam(lights,panel+V(0,2.72f,0)+q*V(.81f*k,0,0),
                panel+q*V(11*Sin(a),2.7f+6*Cos(a),0),.26f,MGold);
        }
    }

    Transform turbine;
    void Dynamo(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p)
    {
        // A pair of intake towers draw air past a relic held in a magnetic
        // bearing. The public forecourt doubles as a service approach.
        var intake=V(-970,5,-505);
        DynamoPlumbing(intake);
        for(int s=-1;s<=1;s+=2)
        {
            Biscayne(m,glass,lights,p+V(s==1?30:-27,0,27),s==1?16:12,15,s==1?25:16,MFrost);
            m.Box(intake+V(s*16,9,0),V(5.5f,18,11),C(0x52667c));
            for(int k=0;k<7;k++)m.Box(intake+V(s*16,5+k*1.62f,-5.5f),V(5.84f,.34f,1.87f),MStone);
            var pipe=intake+V(s*16,18,0);
            m.Pole(pipe,pipe+V(0,17,0),2.35f,1.68f,MStone,12);
            lights.Pole(pipe+V(0,14,0),pipe+V(0,15,0),1.94f,1.94f,MGold,12);
            for(int k=0;k<4;k++)
                lights.Box(intake+V(s*5,.14f,-17-k*6.7f),V(.19f,.04f,5),MFrost);
        }
        var hub=intake+V(0,14,0);
        var impeller=new BayMesh();
        Vector3 Circle(float a)=>V(Cos(a),Sin(a),0);
        for(int n=0;n<48;n++)
        {
            float a=n*PI/24;
            Vector3 u=Circle(a),v=Circle(a+PI/24);
            MBeam(m,hub+u*13,hub+v*13,2.58f,MStone);
            MBeam(lights,hub+u*13+V(0,0,-1.4f),hub+v*13+V(0,0,-1.4f),.56f,C(0x43fbea));
            if(n%3!=0)continue;
            impeller.Face(u*3,v*3,Circle(a+.37f)*11,Circle(a+.22f)*11,C(0x57fcea));
        }
        turbine=impeller.Finish("Atoll • ventilation rotor",root,metroLights,false,false);
        turbine.position=hub;
        m.Box(intake+V(0,1.68f,0),V(27,3.36f,9),C(0x212441));
        MWord(lights,intake+V(0,1.7f,-4.6f),Vector3.back,"LUMEN",MFrost,.29f);
        m.Pole(hub-Vector3.forward*2,hub+Vector3.forward*2,3.5f,3.5f,MSteel,12);
        lights.Pole(hub-Vector3.forward*2.1f,hub-Vector3.forward*2.25f,2.5f,2.5f,MGold,10);
        for(int n=0;n<4;n++)
            StreetPalm(m,p+V(29,0,-43+12*n),11+n);
    }

    static void Pool(BayMesh m,BayMesh lights,BayMesh glass,Vector3 p,Quaternion q,float w,float d)
    {
        m.Box(p+V(0,.19f,0),V(w+2,.38f,d+2),MStone,q);
        glass.Box(p+V(0,.39f,0),V(w,.06f,d),C(0x21bcd0),q);
        for(int side=-1;side<=1;side+=2)
        {
            var rung=p+q*V(w*.5f+.44f,0,side*.68f);
            var bend=rung+Vector3.up*1.31f;
            MBeam(m,rung,bend,.087f,MStone);
            MBeam(m,bend,bend-q*Vector3.right*.97f,.087f,MStone);
            MBeam(m,bend-q*Vector3.right*.97f,rung-q*Vector3.right*.97f,.087f,MStone);
        }
        for(int j=0;j<5;j++)
            lights.Box(p+q*V(0,.427f,(j-2)*d*.18f),V(w*.88f,.02f,.09f),C(0x93f8ee),q);
        for(int s=-1;s<=1;s+=2)
        {
            var lounge=p+q*V(-w*.5f-3,0,d*.22f*s);
            m.Box(lounge+V(0,.49f,0),V(2.34f,.48f,1.12f),MStone,q);
            m.Box(lounge+q*V(-1.12f,.97f,0),V(.37f,1.25f,1.1f),MStone,q*Quaternion.Euler(0,0,27));
        }
    }

    static void Villa(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p,Quaternion q,Color wall)
    {
        Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
        m.Box(P(0,2.14f,0),V(25,4.28f,21),wall,q);
        m.Box(P(-2,6.44f,2),V(20,4.3f,17),C(0xf6e8d6),q);
        m.Box(P(-2,8.73f,2),V(22,.52f,19),wall,q);
        m.Box(P(0,4.35f,0),V(29,.44f,24),MStone,q);
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=-2;i<=2;i++)
            {
                MPanel(glass,P(i*4.63f,2.22f,s*10.54f),q*Vector3.forward*s,4.12f,3.25f,MGlass);
                MPanel(glass,P(-2+i*3.82f,6.46f,s*8.54f+2),q*Vector3.forward*s,3.53f,3.39f,MGlass);
                MPanel(glass,P(s*12.55f,2.22f,i*3.87f),q*Vector3.right*s,3.62f,3.25f,MGlass);
            }
            m.Box(P(s*10,5.07f,10.7f),V(1,1.2f,1),MStone,q);
            lights.Box(P(0,4.26f,s*12.05f),V(28,.12f,.13f),MGold,q);
        }
        for(int i=0;i<5;i++)m.Box(P(10,1.42f,-7+3*i),V(2.7f,2.7f,2.7f),C(0x44975b),q);
    }

    static void CarPark(BayMesh m,BayMesh lights,Vector3 p,Quaternion q)
    {
        var gray=C(0x505765);
        m.Box(p+V(0,.106f,0),V(38,.06f,107),gray,q);
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=-9;k<=9;k++)
            {
                var spot=p+q*V(s*8,.146f,5*k);
                m.Box(spot,V(7,.01f,.19f),MStone,q);
                if(k%3!=0)continue;
                var at=spot+q*V(0,0,2.4f);
                var body=C(MHome[(k+10)%5]);
                m.Box(at+V(0,.62f,0),V(4.58f,.95f,1.92f),body,q);
                m.Box(at+V(0,1.34f,0),V(2.69f,.62f,1.82f),MGlass,q);
                m.Box(at+V(0,1.69f,0),V(2.62f,.11f,1.8f),body,q);
                foreach(int wheel in new[]{-1,1})
                {
                    var axle=at+q*V(wheel*1.39f,.35f,0);
                    m.Pole(axle-q*Vector3.forward,axle+q*Vector3.forward,.35f,.35f,MSteel,9);
                }
            }
            var pole=p+q*V(s*6,0,-49);
            m.Pole(pole,pole+V(0,4,0),.12f,.12f,MSteel,5);
            m.Box(pole+V(0,4.3f,0),V(2.7f,2.7f,.27f),C(0x14669e),q);
            MWord(lights,pole+q*V(0,4.3f,-.17f),q*Vector3.back,"P",MFrost,.27f);
        }
    }

    static void Stadium(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p)
    {
        Vector3 R(float a,float radius,float y)=>p+V(Sin(a)*radius,y,Cos(a)*radius*.78f);
        for(int k=0;k<64;k++)
        {
            float a=k*PI/32,b=(k+1)*PI/32;
            if(k%16!=0 && k%16!=15)
            {
                m.Face(R(a,40,0),R(b,40,0),R(b,49,25),R(a,49,25),C(0x214568));
                MBeam(m,R(a,40,0),R(b,49,25),1.4f,MStone);
                glass.Face(R(a,47.56f,20),R(b,47.56f,20),R(b,49.77f,25),R(a,49.77f,25),MGlass);
            }
            for(int t=0;t<9;t++)
            {
                float r=24+t*1.8f,y=t*1.63f;
                m.Face(R(a,r,y),R(b,r,y),R(b,r+1.8f,y),R(a,r+1.8f,y),t%3==0?MGold:C(0x429596));
            }
            float curl=31+6*Sin(2*a),end=31+6*Sin(2*b);
            m.Face(R(a,49,25),R(b,49,25),R(b,28,end),R(a,28,curl),MStone);
            MBeam(lights,R(a,49,25),R(b,49,25),.82f,C(0x22ffc2));
            MBeam(lights,R(a,28,curl),R(b,28,end),.55f,MFrost);
        }
        m.Box(p+V(0,.14f,0),V(32,.03f,22),C(0x429956));
        MWord(lights,p+V(0,15.2f,-38.15f),Vector3.back,"SURF",MGold,.91f);
    }

    static void Yard(BayMesh m,BayMesh glass,BayMesh lights,Vector3 p)
    {
        var cargo=new[]{C(0xc15a44),C(0x28788a),C(0x49677d),C(0xf6a445)};
        for(int i=-2;i<=2;i++)
        for(int j=-1;j<=3;j++) // South rows made way for the dry dock and public stair.
        {
            var foot=p+V(i*20,0,j*6);
            for(int row=0;row<1+Abs((i*5+j)%4);row++)
            {
                var bin=foot+V(0,1.6f+3.21f*row,0);
                m.Box(bin,V(14,3.2f,3.31f),cargo[Abs(i-j+row)%4]);
                for(int k=-6;k<=6;k++)m.Box(bin+V(k,0,0),V(.12f,3.1f,3.54f),MSteel);
            }
        }
        for(int side=-1;side<=1;side+=2)
        {
            var foot=p+V(0,0,side*29);
            MBeam(m,foot-V(22,0,0),foot+V(0,38,0),2.7f,MGold);
            MBeam(m,foot+V(22,0,0),foot+V(0,38,0),2.7f,MGold);
            MBeam(m,foot-V(70,-36,0),foot+V(37,36,0),3.1f,MGold);
            m.Pole(foot-V(50,-35,0),foot-V(50,-14,0),.13f,.13f,MSteel,6);
            var cab=foot+V(-8,32,0);
            m.Box(cab,V(5.7f,5.1f,4.1f),MGold);
            glass.Box(cab+Vector3.down*.56f,V(5.82f,2.8f,4.22f),MGlass);
            MBeam(m,cab,foot+V(-8,36,0),.7f,MSteel);
            lights.Oval(foot+V(0,40,0),Vector3.one*.75f,C(0xff2131),6,4);
        }
    }

    void CoastTick(float t)
    {
        if(turbine && !powerCut)turbine.Rotate(0,0,Time.deltaTime*19);
    }
}
