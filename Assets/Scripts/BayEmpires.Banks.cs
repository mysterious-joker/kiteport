using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class AncientCoast
    {
        readonly Transform[] waterWheels=new Transform[2];

        // Eighteen pieces of the crown overlap in profile but break up in
        // silhouette. Keep all seeded draws local to the original planting.
        void DatePalm(Vector3 p,Color foliage,float h)
        {
            var top=p+V(.61f*Sin(p.z),h,.74f*Cos(p.x));
            for(int j=0;j<7;j++){
                float u=j/7f;
                b.Pole(Vector3.Lerp(p,top,u),Vector3.Lerp(p,top,u+1f/7),.38f-.161f*u,.35f-.161f*u,j%3==1?umber:loam,7);
            }
            Block(parent,(p+top)*.5f,V(.438f,h,.438f),Quaternion.FromToRotation(Vector3.up,(top-p).normalized));
            for(int j=0;j<18;j++){
                var d=Ring(2.41f*j+p.z);
                var tail=d*(.86f+.21f*Cos(j*13.31f))*h*.391f;
                var tint=Color.Lerp(foliage,olive,.36f*Sin(j)+.47f);
                for(int i=0;i<7;i++){
                    float u=i/7f;
                    Vector3 Leaf(float t)=>top+tail*t+Vector3.up*h*.3f*t*(.71f+.69f*Sin(j*19.73f)-1.29f*t);
                    var vein=Leaf(u);
                    var end=Leaf(u+.143f);
                    for(int a=-1;a<=1;a+=2){
                        var tip=end+Vector3.Cross(Vector3.up,d)*(.105f+Sin(PI*u)*.5f)*a-Vector3.up*.23f;
                        BayIsland.Blade(b,vein,(vein+tip)*.5f+Vector3.up*.092f,tip,.138f,tint*.64f,tint,u*.73f);
                    }
                }
            }
        }

        void GrapeWalk(Vector3 p)
        {
            var low=Foliage()*.73f;
            var up=Vector3.up;
            float height=1.25f+1.48f*Sin(p.x*8.63f+p.y);
            for(int i=-2;i<=2;i++){
                float length=-Pick(-6,-1),width=Pick(.25f,.72f);
                Color leaf=Foliage();
                var start=p+V(i*.91f,.42f+.27f*width,-1.64f);
                var mid=p+V(i*.65f,.88f+width,0);
                b.Pole(p-up*.16f,mid,.104f,.052f,umber,5);
                b.Pole(mid,start,.064f,.036f,loam,5);
                for(int l=0;l<19;l++){
                    var d=Ring(l*2.43f+i);
                    float h=.3f+.39f*Cos(l*6.79f);
                    var end=mid+d*(.97f+.47f*h)+up*height*h;
                    BayIsland.Blade(b,mid,end*.5f+mid*.5f+up*.42f,end,.358f,low,leaf,.54f);
                }
                Vector3 Vine(float t)=>start+V(.31f*Sin(7*t+i),-length*t,-.38f*t);
                Color flower=i%2==0?C(0xf5a07a):C(0xf5c770);
                for(int j=0;j<11;j++){
                    float u=j/11f;
                    var a=Vine(u);
                    var tip=Vine(u+.091f);
                    b.Pole(a,tip,.032f,.026f,low,4);
                    var end=tip+V((j%2==0?-1:1)*(.34f+.39f*width),-.268f,-.19f);
                    BayIsland.Blade(b,a,(a+end)*.5f+up*.15f,end,.304f*(1-.58f*u),low,leaf,.72f*u);
                    if(j%5==1&&length>3)b.Oval(tip,V(.155f,.19f,.17f),flower,6,3,.19f,.412f*u);
                }
            }
        }

        // The last buckets tip into twin header tanks, outboard of the upper
        // tablets. Aprons drain into the two existing descending channels.
        void WaterBanks()
        {
            var mat=new Material(Resources.Load<Shader>("Aurelia"));
            var up=Vector3.up;
            foreach(int s in new[]{-1,1}){
                var m=new BayMesh{surface=FinishID.Oak};
                var p=V(30+15.6f*s,65,568);
                var axle=p+V(0,3.25f,-.44f);
                foreach(int j in new[]{-1,1}){
                    var face=Vector3.forward*.43f*j;
                    TerraceInlay.Rim(m,face,Vector3.right,up,2.95f,.126f,umber,36);
                    TerraceInlay.Rim(m,face,Vector3.right,up,2.59f,.08f,loam,36);
                    for(int i=0;i<18;i++){
                        float a=PI*i/9;
                        var d=V(Cos(a),Sin(a),0);
                        m.Pole(face,face+d*2.96f,.113f,.068f,loam,6);
                        m.Pole(face+d*2.86f,face+d*2.86f+face*.28f,.071f,.053f,whitegold,7);
                        if(j==1)m.Box(d*2.836f,V(.4f,.25f,.94f),i%3==0?bronze:ochre,Quaternion.Euler(0,0,20*i+24*s));
                    }
                }
                m.Pole(Vector3.back*.72f,Vector3.forward,.34f,.36f,bronze,16);
                var wheel=m.Scenery("River lift • discharge wheel",parent,mat);
                wheel.localPosition=axle;
                waterWheels[(s+1)/2]=wheel;
                m=new BayMesh{surface=FinishID.Stone};
                m.Pole(p+V(0,0,2),p+V(0,4.83f,2),2.29f,1.93f,sandstone,20);
                Block(parent,p+V(0,2.37f,1),V(4.1f,4.73f,4.5f));
                for(int j=0;j<3;j++)
                    TerraceInlay.Rim(m,p+V(0,4.46f+.2f*j,2),Vector3.right,Vector3.forward,2+.062f*j,.128f,j==1?lapis:bronze,20);
                m.surface=FinishID.Water;
                m.Pole(p+V(0,4.77f,2),p+V(0,4.91f,2),2,2,sea,20);
                var start=p+V(-s*1.5f,4.78f,.87f);
                var lip=p+V(-s*5.84f,.11f,-1.98f);
                var span=lip-start;
                var q=Quaternion.LookRotation(span);
                m.Box(start+span*.5f,V(1.44f,.17f,span.magnitude),sea,q);
                m.surface=FinishID.Porcelain;
                foreach(int j in new[]{-1,1})
                    m.Box(start+span*.5f+q*V(.83f*j,0,0),V(.24f,.61f,span.magnitude),bronze,q);
                m.Scenery("Irrigation • glazed chutes",parent,mat);
                // Cool walks on the dry side of Soraya's rills. The approach to
                // the bowl and the entire transverse bridge road remain open.
                m=new BayMesh();
                var root=V(335+s*6.72f,8,508);
                for(int i=0;i<=6;i++){
                    var a=root+V(0,0,4.1f*i);
                    m.surface=FinishID.Stone;
                    m.Pole(a,a+up*3.65f,.18f,.134f,limestone,10);
                    Block(parent,a+up*1.82f,V(.35f,3.64f,.35f));
                    m.surface=FinishID.Porcelain;
                    for(int j=0;j<4;j++){
                        var t=a+up*(3.21f+.11f*j);
                        m.Pole(t,t+up*.11f,.17f+.041f*j,.211f+.041f*j,j%2==0?blue:bronze,10);
                    }
                    m.surface=FinishID.Oak;
                    m.Box(a+up*3.7f,V(4.65f,.21f,.24f),umber);
                    m.Pole(a+up*2.53f,a+V(-1.29f*s,3.71f,0),.091f,.079f,umber,6);
                    if(i==6)break;
                    m.Box(a+V(0,3.81f,2.05f),V(.25f,.25f,4.1f),loam);
                    for(int j=0;j<13;j++){
                        var t=a+V(0,3.98f,.316f*j);
                        m.Box(t,V(4.44f,.126f,.184f),j%3==0?loam:umber);
                        if(j%2==1)continue;
                        var vine=t+V(-2.16f*s,0,0);
                        m.surface=FinishID.Leaf;
                        for(int k=0;k<5+3*Sin(i+j);k++){
                            var next=vine+V(.039f*Cos(k+j),-.13f,.067f*Sin(k));
                            m.Pole(vine,next,.015f,.013f,olive,4);
                            TerraceInlay.Blade(m,vine,V(-s*.092f,-.179f,.237f*(k%2==0?1:-1)),V(.091f,-.02f,0),V(0,.081f,0),k%3==0?olive:green);
                            vine=next;
                        }
                        m.surface=FinishID.Oak;
                    }
                }
                m.Scenery("Saffron Court • dappled canal walks",parent,mat);
                // Shifting sand feet remain out of the portal and shortcut.
                m=new BayMesh{surface=FinishID.Soil};
                for(int i=0;i<=83;i++){
                    float z=514+i*1.92f;
                    for(int j=0;j<=14;j++){
                        float u=j/14f;
                        float x=620+s*(92+u*20);
                        float y=Height(x,z)-.19f;
                        float swell=Sin(PI*Pow(u,.69f))*Sin(PI*i/83);
                        y+=swell*(2.58f+1.6f*Sin(.21f*z+4*u)+.81f*Cos(.62f*z+u));
                        int k=m.Point(V(x,y,z),V(s*(u-.41f),1,.2f*Cos(.21f*z)).normalized,Color.Lerp(sandstone,limestone,.47f+.34f*Sin(z*.36f+u)));
                        if(i*j==0)continue;
                        if(s>0)m.Quad(k-16,k-1,k,k-15);
                        else m.Quad(k-15,k,k-1,k-16);
                    }
                }
                m.Scenery("Sun Kings • windblown sand shoulders",parent,mat,true);
            }
        }
    }
}
