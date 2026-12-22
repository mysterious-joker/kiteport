using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // Relief, enamel and domestic fittings. These are attached to existing
    // load-bearing structure. The stair and puzzle collision remain unchanged.
    static class TerraceInlay
    {
        public static readonly Color gold=C(0xd69e4d), glint=C(0xffdfa2), pigment=C(0x255077),
            leaf=C(0x527444), aqua=C(0x348e8c), ink=C(0x19293c), bone=C(0xead1ab);
        public static Vector3 H(float h)=>Vector3.up*h;
        public static void Rim(BayMesh m,Vector3 p,Vector3 a,Vector3 b,float r,float w,Color c,int n=16)
        {
            var prev=p+a*r;
            for(int i=1;i<=n;i++){
                var next=p+(a*Cos(i*2*PI/n)+b*Sin(i*2*PI/n))*r;
                m.Pole(prev,next,w,w,c,5);
                prev=next;
            }
        }
        // One folded leaf, with two independently lit planes and a hooked tip.
        public static void Blade(BayMesh m,Vector3 foot,Vector3 axis,Vector3 edge,Vector3 curl,Color c)
        {
            var l=foot+axis*.46f;
            var a=l-edge;var b=l+edge;
            var q=l+curl*.68f;var tip=foot+axis+curl*.31f;
            m.Face(foot,a,tip,q,c*.89f);
            m.Face(foot,q,tip,b,c);
        }
        public static void Iris(BayMesh m,Vector3 center,Vector3 axis,Vector3 edge,float w,Color tone,int count=8)
        {
            var n=Vector3.Cross(axis,edge).normalized;
            for(int i=0;i<count;i++){
                float a=i*2*PI/count;
                var r=axis*Sin(a)+edge*Cos(a);
                var t=axis*Cos(a)-edge*Sin(a);
                Blade(m,center,r*w,t*w*(1.4f/count),n*(w*.28f),i%2==1?tone:Color.Lerp(tone,bone,.24f));
            }
            m.Pole(center,center+n*(w*.26f),w*.18f,w*.13f,gold,8);
        }
        public static void Rose(BayMesh m,Vector3 p,int seed)
        {
            m.surface=FinishID.Leaf;
            var hue=seed%3==0?C(0xe9b8aa):seed%3==1?C(0xb6415b):C(0xe0a644);
            for(int k=0;k<6;k++){
                var d=Ring(k*2.4f+seed);
                Blade(m,p,d*.34f+H(.034f),Vector3.Cross(Vector3.up,d)*.108f,H(.172f),leaf);
            }
            Iris(m,p+H(.034f),Vector3.forward,Vector3.right,.213f,hue);
            Iris(m,p+H(.071f),Vector3.forward,Vector3.right,.141f,hue,5);
        }
    }

    sealed partial class AncientCoast
    {
        void Inlays()
        {
            var enamel=new Material(Resources.Load<Shader>("Aurelia"));
            var b=new BayMesh();
            var p=V(30,65,578);
            // Approach across a staggered, hand-set pavement.
            b.surface=FinishID.Paving;
            for(int j=0;j<22;j++){
                for(int i=-8;i<=8;i++){
                    var plate=p+V(i*.95f+.464f*(j%2),-.037f,j*.795f-12.28f);
                    var c=(i+j)%5==1?C(0xdaab80):C(0xd2a279);
                    b.Box(plate,V(.936f,.114f,.78f),c*(.95f+.046f*Cos(i*11+j*67)));
                }
            }
            foreach(int s in new[]{-1,1}){
                for(int i=1;i<=2;i++){
                    var post=p+V(s*i*4,0,-8);
                    b.surface=FinishID.Porcelain;
                    for(int k=0;k<4;k++){
                        float height=.143f*k;
                        b.Pole(post+TerraceInlay.H(height),post+TerraceInlay.H(height+.142f),1.55f-.069f*k,1.52f-.069f*k,
                            k%2==0?C(0xb3946a):C(0x33797c),24);
                    }
                    for(int j=0;j<28;j++){
                        var d=Ring(j*PI/14);var t=Vector3.Cross(Vector3.up,d);
                        var root=post+d*1.33f+TerraceInlay.H(.551f);
                        TerraceInlay.Blade(b,root,TerraceInlay.H(1.061f)-d*.027f,t*.127f,d*.115f,j%2==0?bronze:sun);
                        b.Pole(root+TerraceInlay.H(1.086f),root+TerraceInlay.H(10.14f)-d*.163f,.032f,.024f,bronze,5);
                    }
                    b.surface=FinishID.Brass;
                    foreach(float h in new[]{.635f,1.664f,1.87f,10.36f})
                        b.Pole(post+TerraceInlay.H(h),post+TerraceInlay.H(h+.049f),1.37f-h*.017f,1.361f-h*.017f,TerraceInlay.gold,32);
                }
            }
            var face=p+V(0,.8f,-1.533f);
            b.surface=FinishID.Porcelain;
            b.Box(face,V(4.036f,1.514f,.088f),TerraceInlay.ink);
            b.Box(p+V(0,1.57f,0),V(4.16f,.089f,3.156f),C(0x336d71));
            for(int j=-6;j<=6;j++){
                for(int k=0;k<4;k++){
                    var slab=face+V(j*.301f,.315f*(k-1.5f),-.052f);
                    b.Box(slab,V(.293f,.305f,.033f),Color.Lerp(TerraceInlay.pigment,TerraceInlay.aqua,.52f+.38f*Cos(3*j+k*.582f)));
                    if((k==0||k==3) && j> -6 && j<6)
                        TerraceInlay.Iris(b,slab+V(0,0,-.019f),Vector3.up,Vector3.right,.133f,k==0?whitegold:cream);
                }
            }
            b.surface=FinishID.Brass;
            foreach(int s in new[]{-1,1}){
                b.Box(face+V(0,s*.691f,-.083f),V(4.03f,.063f,.077f),TerraceInlay.gold);
                b.Box(face+V(1.917f*s,0,-.088f),V(.055f,1.409f,.077f),TerraceInlay.gold);
                // A pair of opposed channels echo the two traces on the recorder.
                var a=face+V(.895f*s,.004f,-.162f);
                var prev=a+V(-.702f,.053f,0);
                for(int j=1;j<=24;j++){
                    var to=a+V(-.702f+j*.0585f,.053f*Cos(PI*j*.25f),0);
                    b.Pole(prev,to,.023f,.025f,s==1?TerraceInlay.glint:sea,6);
                    prev=to;
                }
                var tip=a+V(.742f*s,.053f,-.012f);
                foreach(int k in new[]{-1,1})
                    b.Pole(tip,tip+V(-s*.116f,k*.095f,0),.015f,.026f,s==1?TerraceInlay.glint:sea,6);
                var end=face+V(1.824f*s,0,-.144f);
                b.Pole(end-TerraceInlay.H(.587f),end+TerraceInlay.H(.588f),.041f,.041f,TerraceInlay.gold,9);
            }
            // The handwheel is mounted on the face, clear of the interaction point.
            var axle=face+V(0,0,-.356f);
            b.Pole(face,axle-Vector3.forward*.086f,.18f,.096f,TerraceInlay.gold,16);
            TerraceInlay.Rim(b,axle,Vector3.up,Vector3.right,.528f,.041f,TerraceInlay.gold,32);
            for(int j=0;j<8;j++){
                var tip=axle+Quaternion.Euler(0,0,45*j)*Vector3.up*.524f;
                b.Pole(axle,tip,.032f,.021f,TerraceInlay.glint,8);
                b.Pole(tip,tip+(tip-axle)*.234f,.032f,.043f,umber,8);
            }
            b.surface=FinishID.Porcelain;
            for(int i=-4;i<=4;i++){
                var beam=p+V(i*1.87f,0,5.383f);
                b.Box(beam+TerraceInlay.H(5.801f),V(.17f,11.61f,.248f),TerraceInlay.ink);
                for(int j=0;j<5;j++){
                    var tile=beam+V(0,1.17f+j*2.019f,-.125f);
                    TerraceInlay.Iris(b,tile,Vector3.up,Vector3.right,.859f,j%2==0?cream:sea,12);
                }
            }
            b.Scenery("Hanging Gardens • the waterwork",parent,enamel);
            GardenStalls(enamel);
            BurialInlays(enamel);
        }

        void GardenStalls(Material enamel)
        {
            var m=new BayMesh();
            foreach(int s in new[]{-1,1}){
                for(int j=0;j<5;j++){
                    var p=V(30+s*(15+10*j),5,461);
                    m.surface=FinishID.Oak;
                    for(int i=-9;i<=9;i++){
                        var stave=p+V(i*.401f,.771f,-1.806f);
                        m.Box(stave,V(.392f,1.403f,.078f),C(0x855337)*(.78f+.18f*Cos(i*14+j)));
                    }
                    foreach(float h in new[]{.166f,1.361f}){
                        var plank=p+V(0,h,-1.878f);
                        m.Box(plank,V(7.748f,.15f,.078f),C(0x563831));
                        m.surface=FinishID.Brass;
                        for(int i=-4;i<=4;i++)m.Pole(plank+V(i*.85f,0,0),plank+V(i*.85f,0,-.061f),.038f,.031f,TerraceInlay.gold,7);
                        m.surface=FinishID.Oak;
                    }
                    m.Box(p+TerraceInlay.H(1.486f),V(7.949f,.082f,3.783f),C(0xc48646));
                    m.Pole(p+V(-3.91f,3.76f,-1.56f),p+V(3.91f,3.76f,-1.56f),.087f,.096f,umber,7);
                    for(int k=-4;k<=4;k++){
                        var basket=p+V(.72f*k,2.021f,0);
                        m.surface=FinishID.Linen;
                        for(int l=0;l<5;l++)
                            m.Pole(basket+TerraceInlay.H(-.42f+l*.091f),basket+TerraceInlay.H(-.395f+l*.091f),.306f+l*.013f,.312f+l*.013f,l%2==0?TerraceInlay.bone:umber,12);
                        var fruit=(j+k+12)%3==0?C(0x9c3437):(j+k+12)%3==1?C(0xa3a84e):C(0xee9d3e);
                        m.surface=FinishID.Leaf;
                        for(int l=0;l<8;l++){
                            var q=l==7?basket+TerraceInlay.H(.14f):basket+Ring(l*PI*.286f)*.237f+TerraceInlay.H(.037f);
                            m.Oval(q,V(.107f,.101f,.108f),fruit*(.89f+.11f*Cos(l+7*k)),7,4);
                            if(l%2==1)TerraceInlay.Blade(m,q+TerraceInlay.H(.084f),Ring(l)*.163f, Ring(l+.5f*PI)*.045f,TerraceInlay.H(.061f),olive);
                        }
                        m.surface=FinishID.Linen;
                        var hem=p+V(k*.96f,3.322f,-2.31f);
                        for(int i=-3;i<=3;i++){
                            var q=hem+V(i*.117f,0,0);
                            m.Pole(q,q+V(.024f,-.194f+.079f*Abs(i)/3,-.021f),.012f,.024f,i%2==0?TerraceInlay.gold:cream,5);
                        }
                    }
                    // Two stitched runners drape over the front of each stand.
                    foreach(int k in new[]{-1,1}){
                        var f=p+V(k*2.281f,1.516f,-1.69f);
                        var cloth=j%2==0?C(0x873558):C(0x164864);
                        for(int i=-5;i<=5;i++){
                            var a=f+V(i*.124f,0,-.23f-.065f*Cos(4*i));
                            var c=Abs(i)==4?C(0xc49463):cloth*(1+.106f*Sin(i));
                            m.Box(a+V(0,-.309f,0),V(.132f,.668f,.06f),c);
                            m.Box(a+V(0,.018f,.482f),V(.131f,.027f,1.02f),c);
                            m.Pole(a-TerraceInlay.H(.641f),a-TerraceInlay.H(.71f+.038f*Cos(i)),.015f,.009f,cream,5);
                        }
                    }
                }
            }
            m.Scenery("Spice bazaar • folded runners and first harvest",parent,enamel);
            // Recessed glazed courses between the piers; trail the runners
            // on the wet side of the walls, clear of every stair.
            var foliage=new BayMesh();
            for(int j=0;j<5;j++){
                int width=69-12*j;
                foreach(int s in new[]{-1,1}){
                    for(float x=15;x<width-1;x+=5.28f){
                        var q=V(30+s*x,5+j*12,502+j*14);
                        foliage.surface=FinishID.Porcelain;
                        for(int k=0;k<10;k++){
                            var brick=q+V(0,.46f+.96f*k,-.56f);
                            foreach(int i in new[]{-1,1})
                                foliage.Box(brick+V(i*.97f,0,0),V(.746f,.919f,.064f),k%3==0?bronze:TerraceInlay.aqua*.837f);
                        }
                        var crest=q+V(0,8.45f,-.728f);
                        TerraceInlay.Iris(foliage,crest,Vector3.up,Vector3.right,1.21f,TerraceInlay.pigment,12);
                        foliage.surface=FinishID.Leaf;
                        for(int k=-2;k<=2;k++){
                            var start=q+V(k*1.094f,12.41f,-2.216f);
                            var prev=start;
                            float drop=1.75f+3.37f*Abs(Sin(k*8.3f+x+2*j));
                            for(int n=1;n<=10;n++){
                                var leaf=start+V(.107f*Sin(n+k),-drop*.1f*n,-.534f*Sin(.339f*n));
                                foliage.Pole(prev,leaf,.035f,.019f,C(0x3e662d),4);
                                TerraceInlay.Blade(foliage,leaf,V(.241f*(n%2==0?-1:1),-.366f,-.17f),V(.171f,.057f,0),Vector3.back*.217f,
                                    Color.Lerp(C(0x31462e),C(0xaeca58),.5f+.469f*Cos(n+j)));
                                prev=leaf;
                            }
                        }
                    }
                }
            }
            foliage.Scenery("The five gardens • glazed lotus piers",parent,enamel);
        }

        void BurialInlays(Material enamel)
        {
            var relief=new BayMesh{surface=FinishID.Stone};
            // Carved threshold. The small returns stop before the open gates.
            foreach(int s in new[]{-1,1}){
                var side=V(620+3.855f*s,7,496.912f);
                for(int k=0;k<9;k++){
                    var block=side+TerraceInlay.H(.294f+.575f*k);
                    relief.Box(block,V(.88f,.559f,.229f),k%2==0?stone:sandstone);
                    relief.Box(block+V(0,0,-.127f),V(.496f,.429f,.064f),TerraceInlay.pigment);
                    TerraceInlay.Iris(relief,block+V(0,0,-.171f),Vector3.up,Vector3.right,.19f,TerraceInlay.glint,6);
                }
                for(int i=0;i<4;i++){
                    var stall=V(620+s*(7+i*7.8f),7,489);
                    relief.surface=FinishID.Oak;
                    for(int j=-5;j<=5;j++){
                        var plank=stall+V(j*.383f,.45f,-2.14f);
                        relief.Box(plank,V(.363f,.861f,.05f),C(0x934e29)*(.79f+.21f*Cos(j)));
                    }
                    foreach(float h in new[]{.12f,.761f})relief.Box(stall+V(0,h,-2.198f),V(4.23f,.084f,.071f),umber);
                    relief.surface=FinishID.Linen;
                    for(int j=-9;j<=9;j++){
                        var hem=stall+V(j*.325f,3.12f-.61f*Cos(j*PI/20),-2.571f);
                        relief.Pole(hem,hem-TerraceInlay.H(.248f),.011f,.021f,j%2==0?cream:sun,4);
                    }
                    if(i==1)for(int j=-3;j<=3;j++){
                        var spool=stall+V(j*.56f,1.141f,-1.986f);
                        TerraceInlay.Rim(relief,spool,Vector3.up,Vector3.right,.122f,.017f,bronze);
                        TerraceInlay.Rim(relief,spool+V(0,0,.617f),Vector3.up,Vector3.right,.124f,.026f,bronze);
                    }
                }
            }
            relief.Scenery("Sun Kings • door returns and flax fringe",parent,enamel).gameObject.layer=6;

            // The crypt has its own shader with the player's portable lamp.
            var m=new BayMesh();
            var altar=V(620,-15,591);
            for(int i=-8;i<=8;i++){
                var q=altar+V(i*.219f,.537f,-3.238f);
                m.Box(q,V(.119f,.42f,.027f),i%2==0?bronze:lapis);
                TerraceInlay.Iris(m,q+V(0,.041f,-.027f),Vector3.up,Vector3.right,.085f,whitegold,6);
                m.Pole(q+V(0,-.026f,-.031f),q+V(0,-.153f,-.031f),.012f,.008f,sun,5);
            }
            for(int i=-10;i<=10;i++){
                var cut=altar+V(i*.207f,.126f,-3.266f);
                m.Box(cut,V(.198f,.124f,.035f),i%3==0?blue:basalt);
                m.Box(cut+V(0,0,-.023f),V(.059f,.059f,.021f),i%3==0?cream:bronze,Quaternion.Euler(0,0,45));
            }
            foreach(int s in new[]{-1,1}){
                for(int j=0;j<7;j++){
                    var post=V(620+s*7.34f,-15,565.53f+5.8f*j);
                    for(int k=0;k<14;k++){
                        var outward=Ring(2*PI*k/14);
                        var at=post+outward*.882f+TerraceInlay.H(.28f);
                        TerraceInlay.Blade(m,at,TerraceInlay.H(.54f)+outward*.022f,Vector3.Cross(Vector3.up,outward)*.158f,outward*.089f,bronze);
                        m.Pole(post+outward*.851f+TerraceInlay.H(1.03f),post+outward*.67f+TerraceInlay.H(5.362f),.019f,.012f,blue,5);
                    }
                }
                // Folded cloth and open lotus offerings on the lowest step.
                var cloth=altar+V(s*1.41f,.252f,-3.12f);
                for(int i=-5;i<=5;i++){
                    var fold=cloth+V(i*.083f,.009f*Cos(i*2.77f),0);
                    m.Box(fold,V(.084f,.031f,.249f),Abs(i)==4?bronze:silk);
                }
                for(int k=-2;k<=2;k++){
                    var bloom=cloth+V(.167f*k,.04f,.011f*Sin(2.1f*k));
                    TerraceInlay.Iris(m,bloom,Vector3.forward,Vector3.right,.095f,k%2==0?cream:blue);
                }
                for(int k=0;k<67;k++){
                    var line=V(620+s*2.485f,-14.982f,561.74f+k*.577f);
                    m.Box(line,V(.141f,.026f,.543f),k%2==0?bronze:basalt);
                    m.Box(line+V(0,.016f,0),V(.066f,.015f,.066f),k%3==0?cream:sun,rot:Yaw(45));
                }
            }
            m.Scenery("Small offerings • the royal burial",parent,paint,false,false).gameObject.layer=6;
        }
    }

    internal static void SaffronInlays(Transform parent,Vector3 p)
    {
        var enamel=new Material(Resources.Load<Shader>("Aurelia"));
        var m=new BayMesh{surface=FinishID.Paving};
        for(int j=0;j<48;j++){
            for(int i=-4;i<=4;i++){
                var slab=p+V(i*.733f,-.038f,-43.58f+.75f*j);
                m.Box(slab,V(.721f,.108f,.739f),Color.Lerp(C(0xe0ba83),TerraceInlay.bone,.5f+.45f*Sin(i*6.9f+j*2.1f)));
            }
        }
        foreach(int s in new[]{-1,1}){
            // Each channel terminates on either side of the bridge road.
            foreach(int section in new[]{0,1}){
                int n=section==0?8:56;
                for(int i=0;i<n;i++){
                    var w=p+V(s*4.6f,.184f,(section==0?-9.75f:-43.75f)+i*.5f);
                    m.surface=FinishID.Porcelain;
                    foreach(int a in new[]{-1,1}){
                        var coping=w+V(a*1.1f,0,0);
                        m.Box(coping,V(.229f,.039f,.481f),i%3==0?TerraceInlay.aqua:TerraceInlay.pigment);
                        m.Box(coping+TerraceInlay.H(.022f),V(.105f,.009f,.105f),TerraceInlay.bone,Yaw(45));
                    }
                }
            }
            for(int j=0;j<5;j++){
                var tree=p+V(s*9.5f,0,-17-5.47f*j);
                for(int i=0;i<10;i++){
                    var bloom=tree+Ring(i*PI/5)*1.67f+TerraceInlay.H(.51f);
                    TerraceInlay.Rose(m,bloom,i+j*3);
                }
            }
        }
        // Soraya's fixed engraving is kept in full view. Nothing crosses
        // the silver bowl except the existing star and the reflection.
        var bowl=p+V(-1.92f,0,-11);
        m.surface=FinishID.Iron;
        TerraceInlay.Rim(m,bowl+TerraceInlay.H(1.168f),Vector3.forward,Vector3.right,.856f,.031f,C(0xe8f6ee),48);
        for(int j=0;j<48;j++){
            var d=Ring(j*PI/24);
            var a=bowl+d*.458f+TerraceInlay.H(.88f);
            var t=Vector3.Cross(Vector3.up,d);
            var pole=bowl+d*.869f+TerraceInlay.H(1.143f);
            m.surface=FinishID.Iron;
            m.Pole(a,pole,.029f,.017f,j%2==0?C(0xdfeae2):TerraceInlay.gold,6);
            m.surface=FinishID.Porcelain;
            TerraceInlay.Blade(m,bowl+d*.626f+TerraceInlay.H(.03f),TerraceInlay.H(.769f)-d*.139f,t*.044f,d*.06f,j%2==0?TerraceInlay.aqua:TerraceInlay.bone);
            if(j%2==0){
                m.surface=FinishID.Brass;
                m.Pole(pole+d*.009f,pole+TerraceInlay.H(.038f)-d*(j%6==0?.14f:.059f),.009f,.009f,TerraceInlay.gold,5);
            }
        }
        m.surface=FinishID.Brass;
        foreach(float h in new[]{.106f,.795f,.851f})
            TerraceInlay.Rim(m,bowl+TerraceInlay.H(h),Vector3.right,Vector3.forward,.641f-.181f*h,.021f,TerraceInlay.gold,32);
        for(int j=0;j<8;j++){
            var foot=p+Ring((j+.5f)*PI/4)*8.73f;
            for(int k=0;k<10;k++){
                var d=Ring(k*PI/5);
                var a=foot+d*.414f+TerraceInlay.H(.878f);
                var b=foot+d*.328f+TerraceInlay.H(6.97f);
                m.Pole(a,b,.021f,.017f,TerraceInlay.gold,5);
                TerraceInlay.Blade(m,b,d*.128f+TerraceInlay.H(.371f),Vector3.Cross(Vector3.up,d)*.114f,d*.201f,TerraceInlay.bone);
            }
        }
        m.Scenery("Soraya • divisions of the year and the twin rills",parent,enamel).gameObject.layer=6;
    }
}
