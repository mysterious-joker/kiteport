using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        readonly Transform[,] vanes=new Transform[6,2],waderWings=new Transform[10,2];
        readonly Transform[] rudder=new Transform[6],tufts=new Transform[3];
        readonly Vector3[] waderRoost=new Vector3[10];

        // Swim fins have a real hydrofoil section. The shorter inner lobe
        // starts each stroke and carries a lagged outer lobe on its hinge.
        void School()
        {
            for(int i=1;i<=5;i++){
                var midnight=C(0x133f52);var pearl=C(0xc2e1a9);
                var tone=i%2==1?C(0x198781):C(0x446498);
                var tip=i<3?C(0xe87c37):C(0xc54e4a);
                var body=new BayMesh{surface=FinishID.Porcelain};
                body.Oval(Vector3.zero,V(.53f,.266f,1.25f),tone,18,10);
                body.Oval(V(0,-.098f,.14f),V(.46f,.204f,1.06f),pearl,15,8);
                for(int j=0;j<7;j++){
                    float v=j*.16f;
                    body.Pole(V(0,.268f-.04f*v,1-v-.72f),V(0,.38f-.09f*v,1-v-.91f),.068f,.009f,C(0x298b83),6,straw);
                }
                foreach(int s in sides){
                    body.Oval(V(.317f*s,.069f,.774f),V(.128f,.127f,.181f),midnight,9,6);
                    body.Oval(V(.399f*s,.096f,.867f),V(.074f,.082f,.091f),straw,10,5);
                    body.Oval(V(.431f*s,.1f,.921f),V(.036f,.033f,.042f),iron,8,5);
                    body.Pole(V(.28f*s,.03f,.88f),V(.43f*s,.081f,1.53f),.113f,.016f,pearl,8,tone);
                }
                var g=bay.skates[i]=body.Scenery("Glasswing • keel",root,surface);
                LivingBody.Attach(g,Vector3.zero,.33f,2.28f,2,true,true);
                var cord=new BayMesh{surface=FinishID.Leather};
                for(int j=0;j<2;j++) {
                    int s=j==0?-1:1;
                    for(int k=0;k<12;k++){
                        Vector3 Strand(float v)=>V(s*(.11f+.39f*v),.14f*Sin(8*v)+.22f*v,-2.98f*v);
                        float x=k/12f;
                        cord.Pole(Strand(x),Strand(x+1/12f),.103f-.094f*x,.094f-.088f*x,Color.Lerp(midnight,straw,x),7);
                    }
                    for(int part=0;part<2;part++){
                        var wing=new BayMesh{surface=FinishID.Leather};
                        for(int face=0;face<2;face++)
                        for(int k=0;k<=16;k++){
                            float f=part*.5f+k/32f;
                            float chord=Pow(1-f,.67f)*(2.17f+1.31f*f);
                            float bend=.27f*Sin(f*PI);
                            float sweep=.962f-2.23f*Pow(f,1.62f);
                            var c=Color.Lerp(tone,tip,Line(f,.48f,.96f));
                            if(k%4==2||k%4==3)c=Color.Lerp(c,midnight,.64f);
                            if(face==1)c=Color.Lerp(c,pearl,.56f);
                            for(int m=0;m<=10;m++){
                                float v=m*.1f;float x=f*3.37f-part*1.685f;
                                var pos=V(s*x,bend-part*.27f+Sin(v*PI)*.116f*chord*(face==0?1:-1),sweep-v*chord);
                                var normal=V(s*(-.15f+.32f*f),face==0?1:-1,.27f-.51f*v).normalized;
                                int a=wing.Point(pos,normal,m==0?cream:m==10?midnight:c);
                                if(k>0&&m>0){
                                    if((s==1)==(face==0))wing.Quad(a-12,a-1,a,a-11);
                                    else wing.Quad(a-11,a,a-1,a-12);
                                }
                            }
                        }
                        if(part==0)bay.fins[i,j]=wing.Scenery("Glasswing • shoulder",g,surface);
                        else{
                            var feather=vanes[i,j]=wing.Scenery("Glasswing • alula",bay.fins[i,j],surface);
                            feather.localPosition=V(s*1.685f,.27f,0);
                        }
                    }
                }
                rudder[i]=cord.Scenery("Glasswing • ribbons",g,surface);
                rudder[i].localPosition=V(0,.017f,-.95f);
            }
        }
        void Undulate(float t){
            for(int i=1;i<6;i++){
                float phase=i<3?t*3.8f+i:(t-(i-3)*1.05f)*1.54f;
                float stroke=i<3?1:Line(Cos(.22f*(t-(i-3)*1.05f)-.75f),-.66f,.72f);
                for(int side=0;side<2;side++)
                    vanes[i,side].localRotation=Quaternion.Euler(0,0,(side==0?1:-1)*Sin(phase-.72f)*stroke*17);
                rudder[i].localRotation=Quaternion.Euler(7*Sin(phase-1.29f),11*Sin(phase*.57f),0);
            }
        }

        // The fans are pleated membranes between two rows of ossicles,
        // the same vein-to-margin rhythm as the amber fronds on the bank.
        void Rookery(){
            for(int j=0;j<3;j++){
                var p=Soil(541+1.68f*Cos(j*3),-757+j*3.35f);
                var q=Yaw(207+j*21);float scale=j==1?1.36f:j==0?1.05f:.92f;
                Color flank=j==0?C(0xad4a28):j==1?C(0x287170):C(0xb87431);
                Color crest=j==1?C(0xe7732b):C(0xdc9e36);
                var skin=new BayMesh{surface=FinishID.Linen};
                skin.Oval(V(0,1.41f,-.012f),V(.465f,.556f,1.065f),flank,19,10);
                skin.Oval(V(0,1.213f,.14f),V(.419f,.396f,.91f),C(0xd6a662),14,8);
                for(int leg=0;leg<4;leg++){
                    float s=leg%2==0?-1:1;bool front=leg<2;
                    var hip=V(.318f*s,1.45f,front?.61f:-.645f);
                    var knee=V(.329f*s,.797f,hip.z+(front?-.078f:.22f));
                    var hock=V(.318f*s,.411f,hip.z+(front?.013f:-.137f));
                    var pad=V(.324f*s,0,hock.z+.058f+.061f*s);
                    var world=p+q*pad*scale;
                    pad.y=(Soil(world.x,world.z).y-p.y)/scale;
                    skin.Oval(hip-Up(.102f),V(.197f,.44f,front?.199f:.298f),flank,10,7);
                    skin.Pole(hip,knee,.201f,.093f,flank,10,crest);
                    skin.Pole(knee,hock,.092f,.067f,crest,9,iron);
                    skin.Pole(hock,pad+Up(.09f),.066f,.061f,iron,8);
                    skin.Oval(hock,V(.074f,.113f,.086f),iron,8,5);
                    for(int k=0;k<2;k++)skin.Oval(pad+V(k*.078f-.039f,.068f,.052f),V(.059f,.076f,.126f),iron,8,5);
                }
                foreach(int s in sides)
                    for(int k=0;k<7;k++){
                        float z=-.51f+k*.164f;
                        skin.Pole(V(s*(.451f-.213f*z*z),1.46f,z),V(s*.303f,1.8f,z+.148f),.022f,.051f,cream,6);
                    }
                var body=browsers[j]=skin.Scenery("Dawnfan • sandbar",root,surface);
                body.SetPositionAndRotation(p,q);
                body.localScale=Vector3.one*scale;
                LivingBody.Attach(body,V(0,1.32f,0),.47f,2.07f);
                var head=new BayMesh{surface=FinishID.Leather};
                head.Pole(Vector3.zero,V(0,.76f,.38f),.33f,.176f,flank,12,cream);
                head.Oval(V(0,.811f,.47f),V(.234f,.258f,.36f),flank,14,9);
                head.Oval(V(0,.687f,.764f),V(.159f,.151f,.243f),cream,12,7);
                head.Oval(V(0,.68f,.924f),V(.133f,.105f,.12f),iron,12,7);
                foreach(int s in sides){
                    head.Oval(V(.197f*s,.834f,.594f),V(.065f,.077f,.093f),iron,9,6);
                    head.Oval(V(.242f*s,.861f,.62f),V(.022f,.022f,.018f),cream,7,4);
                    head.Pole(V(.15f*s,.931f,.32f),V(.532f*s,1.02f,.13f),.12f,.021f,flank,9,cream);
                    for(int i=0;i<=11;i++){
                        float a=1.84f*i/11;
                        float rr=.71f+.361f*Sin(a*1.64f);
                        var foot=V(.13f*s,.928f,.345f);
                        var tip=foot+V(s*(.246f+rr*Sin(a)),rr*Cos(a),-.194f-.29f*Sin(a));
                        head.Pole(foot,tip,.062f,.017f,crest,7,straw);
                        head.Oval(tip,V(.055f,.052f,.046f),C(0x73ffdf),8,4);
                        if(i<11){
                            float b=a+1.84f/11;float next=.71f+.361f*Sin(b*1.64f);
                            var end=foot+V(s*(.246f+next*Sin(b)),next*Cos(b),-.194f-.29f*Sin(b));
                            var n=Vector3.forward;
                            int k=head.Point(foot,n,flank);
                            head.Point(Vector3.Lerp(foot,tip,.906f),n,crest);
                            head.Point(Vector3.Lerp(foot,end,.906f),n,straw);
                            head.Tri(k,k+1,k+2);head.Tri(k+2,k+1,k);
                        }
                    }
                }
                crowns[j]=head.Scenery("Dawnfan • lifted crown",body,surface);
                crowns[j].localPosition=V(0,1.538f,.642f);
                var tail=new BayMesh{surface=FinishID.Linen};
                tail.Pole(Vector3.zero,V(0,-.692f,-.33f),.082f,.027f,flank,7);
                tail.Oval(V(0,-.686f,-.33f),V(.088f,.221f,.09f),crest,10,5);
                tufts[j]=tail.Scenery("Dawnfan • switch",body,surface);
                tufts[j].localPosition=V(0,1.588f,-.91f);
            }
            for(int i=0;i<flock.Length;i++){
                var bird=new BayMesh{surface=FinishID.Linen};
                var hue=i%3==0?C(0xc86531):C(0x17585c);
                bird.Oval(Up(.43f),V(.116f,.117f,.261f),cream,10,6);
                bird.Pole(V(0,.45f,.127f),V(0,.63f,.153f),.065f,.043f,cream,7);
                bird.Oval(V(0,.66f,.18f),V(.077f,.082f,.099f),hue,9,5);
                bird.Pole(V(0,.652f,.24f),V(0,.61f,.53f),.032f,.004f,brass,6);
                foreach(int s in sides){
                    bird.Oval(V(.068f*s,.667f,.211f),Vector3.one*.017f,iron,7,4);
                    bird.Pole(V(.041f*s,0,0),V(.041f*s,.38f,0),.011f,.016f,brass,5);
                    bird.Pole(V(.041f*s,.012f,-.04f),V(.041f*s,.011f,.07f),.016f,.006f,brass,5);
                }
                var g=flock[i]=bird.Scenery("Reed runner",root,surface);
                LivingBody.Attach(g,V(0,.425f,0),.113f,.411f,2,true,true);
                for(int n=0;n<2;n++){
                    int s=n==0?-1:1;
                    var wing=new BayMesh{surface=FinishID.Linen};
                    for(int k=0;k<8;k++){
                        float x=k*.13f;
                        wing.Pole(V(.012f*s,0,.088f-.21f*x),V((.38f-.24f*x)*s,.081f,.081f-.53f*x),.036f,.01f,hue,5,k>3?iron:cream);
                    }
                    waderWings[i,n]=wing.Scenery("Folded pinions",g,surface);
                    waderWings[i,n].localPosition=V(.048f*s,.458f,0);
                }
                waderRoost[i]=Soil(539+i*.68f,-758.16f+.31f*Sin(i*2));
            }
        }
        void RookeryTick(float t,float age){
            for(int i=0;i<crowns.Length;i++){
                float tilt=14+17*Sin(i*2+t*.74f);
                if(i==0)tilt-=26*Line(Sin(.32f*t),.35f,.78f);
                crowns[i].localRotation=Quaternion.Euler(tilt,Sin(t*.81f+i)*16,0);
                tufts[i].localRotation=Quaternion.Euler(-8,0,21*Sin(t*2.42f+i));
            }
            for(int i=0;i<flock.Length;i++){
                float a=Repeat(t-2.6f-.16f*(i%3)-i/4*1.54f,29);
                float f=Max(Line(a,0,4.1f)*(1-Line(a,18,25)),Line(age,1.53f,4f)*(1-Line(age,4,9)));
                float u=2*PI*a/29;
                var q=waderRoost[i]+V(13*Sin(u),8+i*.44f+Sin(3*u+i),6*(Cos(u)-1));
                flock[i].SetPositionAndRotation(Vector3.Lerp(waderRoost[i],q,f),Quaternion.Euler(-5*f*Sin(a),Lerp(132+i*7,90+u*Rad2Deg,f),f*12*Sin(i+t)));
                for(int s=0;s<2;s++)waderWings[i,s].localRotation=Quaternion.Euler(0,(s==0?-1:1)*(1-f)*56,(s==0?-1:1)*Lerp(-27,31*Sin(t*9+i),Min(1,f*4)));
            }
        }
    }
}
