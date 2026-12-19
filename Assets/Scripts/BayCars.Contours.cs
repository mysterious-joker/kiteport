using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
using P=CoastCar.Profile;

sealed partial class BayCars
{
    // Follow the finished body stations for door shut lines and scoops, so
    // the long-wheelbase saloons do not inherit the coupé's door openings.
    void CutLines()
    {
        int id=spec.id;
        foreach(int s in sides)
        {
            Vector3 Panel(float z,float f)
            {
                float a=4+f*3.7f;int k=FloorToInt(a);
                return Vector3.Lerp(Surface(z,k,s),Surface(z,k+1,s),a-k)+V(s*.006f,0,0);
            }
            void Cut(float at,float bend,float rake)
            {
                for(int j=0;j<18;j++)
                {
                    Vector3 Mark(float f)=>Panel(at+bend*Sin(PI*f)+rake*f*f,f);
                    Beam(detail,Mark(j/18f),Mark((j+1)/18f),.0068f,carbon);
                }
            }
            if(Sport)
            {
                var panel=panels[DoorIndex(s)];
                for(int i=0;i<24;i++)
                {
                    Vector3 Intake(float v,int layer)
                    {
                        float z=-.714f+1.313f*v;
                        return Panel(z,.12f+.44f*v+.242f*Sin(v*PI)*layer)+V(.016f*s,0,0);
                    }
                    float a=i/24f,b=(i+1)/24f;
                    panel.Face(Intake(a,0),Intake(a,1),Intake(b,1),Intake(b,0),carbon);
                    Beam(panel,Intake(a,0),Intake(b,0),.015f,shell);
                    Beam(panel,Intake(a,1),Intake(b,1),.018f,shell);
                }
                continue;
            }
            Cut(axle-tyreRadius-.152f,.024f,-.102f);
            if(spec.FourDoors || Trail)
            {
                float split=Trail?-.134f:id==6?-.238f:-.303f;
                Cut(split,-.021f,.032f);
                Cut(-axle+.13f,.042f,tyreRadius);
                if(Trail)
                {
                    foreach(float z in new[]{.808f,-.183f})
                    foreach(float h in new[]{.659f,1.032f})
                    {
                        var q=V(s*1.043f,h,z);
                        metal.Box(q,V(.027f,.084f,.129f),shell);
                        metal.Pole(q-V(0,.065f,0),q+V(0,.065f,0),.023f,.023f,steel,11);
                        foreach(int k in sides)detail.Oval(q+V(.015f*s,k*.022f,.042f),Vector3.one*.009f,carbon,8,4);
                    }
                    var latch=V(s*1.064f,1.259f,1.946f);
                    detail.Box(latch,V(.044f,.151f,.057f),carbon);
                    metal.Box(latch,V(.047f,.059f,.067f),steel);
                }
            }
            else Cut(-axle+tyreRadius+.094f,-.061f,.166f);

            if(id==6)
            {
                // Deep rear quarter, bright upper belt and a tapered light
                // triangle wrapping the trunk corner.
                for(int k=0;k<44;k++)
                {
                    float z=Lerp(-2.27f,2.24f,k/44f);
                    var a=Panel(z,.053f);var b=Panel(z+.103f,.053f);
                    Beam(metal,a,b,.009f,gilt);
                }
                for(int k=0;k<16;k++)
                {
                    Vector3 Prism(float u,int row)=>V(s*(.315f+.564f*u),.85f-.076f*u-row*.118f*u,-halfLength-.039f+.096f*Pow(u,5));
                    float a=k/16f,b=(k+1)/16f;
                    detail.Face(Prism(a,0),Prism(a,1),Prism(b,1),Prism(b,0),C(0x761e32));
                    Beam(red,Prism(a,0),Prism(b,0),.013f,garnet);
                    Beam(red,Prism(a,1),Prism(b,1),.013f,garnet);
                }
                var sill=V(.996f*s,.311f,-.12f);
                metal.Box(sill,V(.038f,.037f,2.16f),champagne);
                detail.Box(sill+V(.008f*s,.036f,0),V(.036f,.023f,2.23f),graphite);
            }
            if(spec.style is P.Box or P.Range or P.Hatch)
            {
                var d=V(s*.762f,Belt-.06f,-halfLength-.012f);
                detail.Box(d,V(.188f,.31f,.098f),black);
                foreach(int e in sides)red.Box(d+V(e*.044f,0,-.051f),V(.023f,.268f,.012f),garnet);
                Beam(metal,V(.801f*s,spec.canopy-.029f,spec.roofBack),V(.801f*s,spec.canopy-.029f,spec.roofFront),.022f,steel);
                if(id==25)
                {
                    foreach(float z in new[]{-.29f,.848f})
                    foreach(float h in new[]{.585f,.98f})metal.Box(V(s*1.02f,h,z),V(.046f,.067f,.152f),shell);
                    metal.Box(V(.994f*s,.342f,0),V(.212f,.046f,1.943f),chrome);
                    detail.Box(V(s*1.003f,.935f,0),V(.079f,.073f,2.99f),graphite);
                }
                else if(id==15)
                {
                    var p=Surface(.951f,1,s)+V(0,.012f,0);
                    for(int k=1;k<16;k++)
                    {
                        var z=.951f+k*.053f;
                        var q=Surface(z,1,s)+V(0,.012f,0);
                        metal.Face(p,p-V(s*.127f,0,0),q-V(s*.127f,0,0),q,ivory);p=q;
                    }
                }
            }
            if(id==8||id==26)
            {
                var p=V(.66f*s,.594f,halfLength+.038f);
                foreach(var q in new[]{V(.215f*s,.142f,-.096f),V(-.184f*s,.051f,0),V(.097f*s,-.232f,-.028f)})
                    Beam(leds,p,p+q,.018f,ice);
                var blade=V(.71f*s,.837f,-halfLength-.04f);
                foreach(var q in new[]{V(.191f*s,.069f,.09f),V(-.245f*s,.021f,0),V(.133f*s,-.136f,.005f)})
                    Beam(red,blade,blade+q,.022f,garnet);
                var sill=V(1.008f*s,.219f,-.894f);
                Beam(metal,sill,Panel(-.81f,.113f),.052f,shell);
                Beam(detail,sill,Panel(.772f,.698f),.058f,graphite);
            }
            if(spec.style==P.Arc)
            {
                // A sweeping C around the intake, following the rear haunch.
                for(int k=0;k<32;k++)
                {
                    Vector3 CLine(float a)=>V(s*(.973f-.235f*Pow(Sin(a*.5f),3)),.734f-.461f*Cos(a),-.187f-.936f*Sin(a));
                    float f=k*PI/32;
                    Beam(metal,CLine(f),CLine(f+PI/32),.029f,id==40?gilt:chrome);
                }
            }
            if(spec.style==P.Wing||id==34||id==37)
            {
                var root=Surface(-axle-.226f,2,s);
                var tip=V(.685f*s,1.026f,-halfLength+.115f);
                Beam(detail,root,tip,.029f,carbon);
                Beam(detail,root+V(0,0,.188f),tip+V(0,0,.163f),.041f,graphite);
                detail.Box(tip+V(s*.239f,0,0),V(.024f,.164f,.401f),carbon,Quaternion.Euler(-7,0,0));
            }
            if(id>=42)LegendTrim(s);
        }
        if(id==25)
        {
            metal.Pole(V(0,1.081f,-halfLength+.112f),V(0,1.081f,-halfLength-.158f),.399f,.399f,chrome,42);
            detail.Pole(V(0,1.081f,-halfLength-.158f),V(0,1.081f,-halfLength-.181f),.387f,.387f,carbon,42);
        }
        if(spec.style==P.Wing||id==34||id==37)
            detail.Box(V(0,1.025f,-halfLength+.128f),V(1.857f,.044f,.334f),carbon,Quaternion.Euler(7,0,0));
    }

    void LegendTrim(int s)
    {
        var light=spec.id switch{42=>gilt,43=>ice,44=>gilt,45=>C(0x61ffe5),46=>C(0xee8afa),47=>orange,_=>ice};
        for(int j=0;j<36;j++)
        {
            Vector3 Edge(float u)=>Surface((u-.5f)*halfLength*1.83f,5,s)+V(s*.036f,-.066f+.067f*Sin(u*PI*4),0);
            var a=Edge(j/36f);var b=Edge((j+1)/36f);
            Beam(leds,a,b,.011f,light);
            if(spec.id==42)metal.Face(a,b,a+V(s*.109f,.061f,-.153f),a,gilt);
            if(spec.id==48 && j%2==0)leds.Oval(a+V(0,-.132f+.105f*Sin(j*7),0),Vector3.one*.013f,ice,8,4);
        }
        if(spec.id==43)
        {
            var p=V(.817f*s,.632f,-halfLength+.206f);
            metal.Oval(p,V(.227f,.208f,.631f),shell,21,10);
            detail.Pole(p-V(0,0,.44f),p-V(0,0,.57f),.159f,.157f,black,22);
            for(int k=0;k<16;k++)
            {
                Vector3 Rim(int i)=>p+V(.128f*Cos(i*PI/8),.128f*Sin(i*PI/8),-.576f);
                Beam(leds,Rim(k),Rim(k+1),.013f,light);
            }
        }
        if(spec.id==44)
        {
            var ear=V(.692f*s,1.46f,-1.03f);
            metal.Face(ear,ear+V(.11f*s,.413f,-.19f),ear+V(.22f*s,-.31f,-.454f),ear,gilt);
            detail.Box(V(s*.814f,.281f,.014f),V(.206f,.098f,2.088f),carbon);
        }
        if(spec.id==45)
            for(int i=0;i<4;i++)
            {
                var pod=V(.103f*i*s,.665f,halfLength+.099f);
                metal.Oval(pod,Vector3.one*.061f,chrome);
                leds.Oval(pod+V(0,0,.033f),Vector3.one*.046f,ice);
            }
        if(spec.id==46 || spec.id==47)
            foreach(int e in sides)for(int k=0;k<24;k++)
            {
                Vector3 Arc(int n)=>V(s*1.091f,.349f+.452f*Sin(n*PI/24),e*axle+.452f*Cos(n*PI/24));
                Beam(leds,Arc(k),Arc(k+1),.014f,light);
                if(spec.id==47 && k%2==0)Beam(metal,Arc(k),Arc(k)+Vector3.up*.061f,.011f,gilt);
            }
    }
}
