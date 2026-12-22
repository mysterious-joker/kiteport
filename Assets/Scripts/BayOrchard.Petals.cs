using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        void MotherCanopy()
        {
            // The support and its pulse retain their old origins. Each spray
            // has a fork and a hanging lantern rather than an opaque mass.
            var tips=new BayMesh();
            var arms=new BayMesh{surface=FinishID.Oak};
            int n=0;
            foreach(var b in bay.heartBuds){
                var elbow=Vector3.Lerp(b.stem,b.bud,.58f)-Up(2.48f);
                Limb(arms,b.stem,elbow,b.bud,1.43f,.41f,C(0x6b3444),6,8);
                float reach=J(4.7f,7.75f);
                Crown(arms,tips,b.bud,reach,b.tint,13,true);
                if(n%3==0){
                    var side=Ring(n*2.4f);
                    var end=b.bud+side*reach-Up(reach*.86f);
                    Limb(arms,b.bud,b.bud+side*reach*.85f,end,.39f,.128f,C(0x60384d),5,6);
                    Crown(arms,tips,end,reach*.69f,b.tint*1.19f,8,true);
                }
                n++;
            }
            bay.heartBuds.Clear();
            Batch(arms,"Hollow Mother • forks",surface,true);
            Batch(tips,"Bell orchids",bough,true);
        }

        void PetalStreet()
        {
            // Retain the three torch gates, entrance lane, porches and Sayo's
            // line of sight. A darker forest behind the pale spring blossoms
            // gives them a silhouette, even under the bright sky at midday.
            var petals=new BayMesh();var grasses=new BayMesh();
            var bark=new BayMesh{surface=FinishID.Oak};
            var overflow=new BayMesh{surface=FinishID.Oak};
            var fallen=new BayMesh{surface=FinishID.Leaf};
            var basePt=V(-435,9,-773);
            var heart=C(0x673c38);
            var warm=C(0xffd1d6);var blush=C(0xf68ea4);var ice=C(0xffedee);
            var green=C(0x4a7840);
            void Blossom(Vector3 pos,float h,int number,bool avenue)
            {
                // Bark spirals slightly before opening into long, almost
                // horizontal scaffolds with light weeping outer sprays.
                float side=Mathf.Sign(pos.x-basePt.x);
                var lean=V(-side*J(.32f,1.47f),0,J(-1.05f,1.13f));
                var rootA=pos-Up(.16f);
                var elbow=pos+Up(.274f*h)+lean*.24f;
                var crown=pos+Up(.633f*h)+lean;
                var wood=Color.Lerp(C(0x352433),heart,J(.34f,.98f));
                float width=J(.044f,.061f)*h;
                Limb(bark,rootA,elbow,crown,width,.137f,wood,7,13);
                if(avenue){
                    var axis=crown-rootA;
                    Solid(rootA+axis*.5f,V(width*1.24f,axis.magnitude,width*1.26f),Quaternion.FromToRotation(Vector3.up,axis));
                    for(int i=0;i<5;i++){
                        var d=Ring(i*2.4f+number);
                        Limb(bark,pos+Up(.94f),pos+d*.46f,pos+d*J(.93f,1.72f)-Up(.145f),width*.57f,.08f,wood,4,7);
                    }
                }
                var colour=Color.Lerp(blush,ice,J(.22f,.91f));
                float start=number*2.4f;
                for(int i=0;i<9;i++){
                    float a=i*2.39996f+start;
                    float u=(i+1)/9f;
                    var along=Ring(a);
                    var across=Ring(a+PI*.5f);
                    var v=Vector3.Lerp(elbow,crown,.35f+.65f*u);
                    var limb=v+along*J(2.14f,3.92f)+Up((.123f+u*.13f)*h);
                    if(avenue&&Abs(limb.x-basePt.x)<4.85f)limb.x=basePt.x+4.85f*side;
                    var bend=v+along*1.34f-Up(.32f);
                    Limb(bark,v,bend,limb,width*.45f,.069f,wood,5,7);
                    float span=J(1.18f,1.94f);
                    var hue=Color.Lerp(colour,ice,.19f*u);
                    Crown(bark,petals,limb,span,hue,9,false);
                    for(int j=0;j<2;j++){
                        float sign=j*2-1;
                        var twig=limb+across*J(.68f,1.59f)*sign+Up(J(-.61f,.66f));
                        var p=Vector3.Lerp(v,limb,.7f);
                        Limb(bark,p,limb+across*sign*.7f,twig,.083f,.027f,wood,3,5);
                        Crown(bark,petals,twig,.874f*span,Color.Lerp(warm,colour,J(.17f,.82f)),4,true);
                        if(i%3==1&&avenue){
                            var hanging=twig-Up(1.39f);
                            Limb(overflow,twig,twig+.31f*along,hanging,.037f,.016f,wood,4,5);
                            for(int k=0;k<4;k++){
                                var v1=Vector3.Lerp(twig,hanging,.31f*k);
                                SprayCard(petals,v1,along*.27f-Up(.67f),across*.38f,(Up(1)+along*.43f).normalized,hue,k%2);
                            }
                        }
                    }
                }
            }

            int num=0;
            foreach(var site in bay.sites.Sakura){
                var p=V(site.x,site.y,site.z);
                if(p.y>12) {
                    // Damp, rocky high woodland, set back from the shrine.
                    var cap=Color.Lerp(jade,green,J(.09f,.79f));
                    var b=p+Up(2.36f);
                    Limb(bark,p-Up(2),p+Up(1),b,.54f,.23f,heart,5,8);
                    Crown(bark,petals,b,5.95f,cap,19,true);
                }else Blossom(p,site.w,num,true);
                num++;
            }
            for(int i=0;i<9;i++)
            {
                var side=i%2==0?-1:1;
                Blossom(basePt+V(side*(11.33f+i*.41f),0,1.82f+i*2.38f),J(7.4f,12.8f),num++,true);
            }
            for(int k=0;k<51;k++)
            {
                var a=basePt+V(J(-92,92),0,J(-98,-86));
                if(Abs(a.x+435)<4.3f)continue;
                TreeAt(Soil(a.x,a.z),J(9,21),k%3,true);
            }
            foreach(int s in sides)
                for(int i=0;i<24;i++)
                {
                    var a=basePt+V(s*J(79,103),0,J(-85,64));
                    TreeAt(Soil(a.x,a.z),J(11,23),i%3,true);
                }
            // Ground-cover massing follows the drip line. Petals collect at
            // joint edges. Leave the middle of the approach and shop sills dry.
            for(int i=0;i<3840;i++){
                int s=i%2==0?-1:1;
                float z=J(-84,16);
                float x=s*J(3.04f,11.8f);
                if(z>-2&&Abs(x)<9.48f)continue;
                var p=basePt+V(x,0,z);
                float h=J(.112f,.613f)*(1-.31f*Cos(z*.51f+x));
                var tint=Color.Lerp(green,C(0xacc657),J(.06f,.89f));
                Tuft(grasses,p,h,tint,i%6==0);
                if(i%27==1){
                    for(int j=0;j<5;j++){
                        var d=Ring(1.27f*j+i);
                        var n=p+d*.21f+Up(.39f+.074f*Sin(j));
                        overflow.Pole(p,n,.008f,.005f,green,5);
                        for(int m=0;m<5;m++){
                            var ray=Ring(m*1.257f);
                            var edge=Vector3.Cross(ray,Vector3.up)*.023f;
                            fallen.Face(n,n+ray*.036f+edge+Up(.016f),n+ray*.061f+Up(.041f),n+ray*.036f-edge+Up(.016f),i%3==0?blush:ice);
                        }
                    }
                }
            }
            for(int i=0;i<1600;i++){
                float z=J(-82,2);
                float x=(i%2==0?1:-1)*(1.22f+1.65f*Pow(J(0,1),.29f));
                var p=basePt+V(x,.081f,z);
                var axis=Ring(i*2.4f)*J(.017f,.046f);
                var edge=Vector3.Cross(axis,Vector3.up)*.64f;
                fallen.Face(p-axis,p-edge+Up(.006f),p+axis+Up(.012f),p+edge+Up(.007f),i%3==0?blush:ice);
            }
            Batch(bark,"Petalfall • bronze bark",surface,true);
            Batch(overflow,"Petalfall • drooping racemes",surface);
            Batch(petals,"Petalfall • wild cherry",bough,true);
            Batch(grasses,"Petalfall • green verge",bough);
            Batch(fallen,"Petalfall • petals on the stones",surface);
            PilgrimsWalk(basePt);
        }

        void PilgrimsWalk(Vector3 p){
            var stone=new BayMesh{surface=FinishID.Paving};
            var line=new BayMesh{surface=FinishID.Oak};
            var metal=new BayMesh{surface=FinishID.Brass};
            var moss=C(0x6b8843);var grey=C(0x8e857d);
            for(int j=0;j<93;j++){
                float z=-82.48f+j;
                for(int k=-1;k<=1;k++){
                    var a=p+V(k*1.94f,.042f,z);
                    stone.Box(a,V(1.927f,.074f,.989f),Color.Lerp(grey,C(0xe6d7b3),J(.21f,.81f)));
                }
                foreach(int s in sides){
                    var a=p+V(s*3,.038f,z);
                    stone.Box(a,V(.149f,.12f,.977f),grey*J(.78f,1.1f));
                }
            }
            foreach(int s in sides)
                for(int k=0;k<12;k++){
                    var a=p+V(3.9f*s,.037f,-82+8*k);
                    for(int j=0;j<8;j++){
                        var pt=a+Ring(j*PI/4)*.456f;
                        line.Pole(pt+Up(1.44f),pt+Up(2.08f),.037f,.027f,timber,6);
                        var stoneEnd=a+Ring((j+1)*PI/4)*.73f+Up(2.13f);
                        var vertex=a+Ring(j*PI/4)*.73f+Up(2.13f);
                        stone.Pole(vertex,stoneEnd,.042f,.037f,moss,6);
                    }
                    stone.Pole(a+Up(.384f),a+Up(.563f),.437f,.33f,grey,12);
                    for(int i=-1;i<=1;i++){
                        line.Box(a+V(.132f*i,1.751f,-.345f),V(.021f,.646f,.033f),timber);
                        line.Box(a+V(.132f*i,1.751f,.345f),V(.021f,.646f,.033f),timber);
                    }
                    metal.Box(a+Up(1.897f),V(.743f,.039f,.743f),brass);
                    metal.Box(a+Up(1.562f),V(.743f,.039f,.743f),brass);
                }
            for(int i=0;i<3;i++){
                var a=p+V(0,0,-60+18*i);
                // Bronze collars reinforce the joint between lintel and king
                // posts. All engraving stays clear of the star counts.
                foreach(int s in sides){
                    for(int j=0;j<4;j++){
                        float y=1.28f+j*.064f;
                        var b=a+V(s*5.79f,y,0);
                        metal.Pole(b,b+Up(.04f),.563f,.562f,j%2==0?brass:timber,16);
                    }
                    var tie=a+V(5.55f*s,5.14f,0);
                    line.Pole(tie,tie+V(-s*1.26f,1.04f,0),.16f,.169f,timber,8);
                    line.Box(a+V(5.52f*s,6.57f,0),V(1.41f,.119f,1.26f),timber);
                }
            }
            Batch(stone,"Petalfall • pale flagstones",surface,true);
            Batch(line,"Petalfall • lantern screens",surface);
            Batch(metal,"Petalfall • bronze collars",surface);
        }
    }
}
