using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    CanopyWalk glade;
    sealed partial class CanopyWalk
    {
        readonly Transform[] browsers=new Transform[3], crowns=new Transform[3], flock=new Transform[10];
        Transform roots;
        Material response;
        float pulse=-20;
        bool first=true, restored;
        void Pool()
        {
            // Keep the open line of water between the falling root and the arch.
            // Pink light travels down the trail on the first nursery recovery.
            for(int j=0;j<14;j++)
            {
                float x=487+j*2.3f;
                foreach(int s in sides)
                {
                    var p=Soil(x,-768+s*Pick(2.84f,4.11f));
                    Ginger(p,Pick(.61f,1.24f),j);
                    if(j%3!=1)continue;
                    Palm(p,Pick(4.3f,8.2f),j);
                }
            }
            School();
            var blossoms=new BayMesh();
            for(int k=0;k<62;k++){
                var c=Ring(k*.094f)*26.2f;
                var bed=Soil(546+c.x,-768+c.z);
                if(bed.y<.02f || Abs(c.z)<5)continue;
                for(int j=0;j<4;j++){
                    var tip=bed+Up(.39f+.21f*j)+Ring(2.4f*j)*.41f;
                    close.Pole(bed,tip,.026f,.012f,jade,5);
                    blossoms.Oval(tip,V(.084f,.139f,.084f),C(0x9affcc),7,4);
                }
            }
            response=Batch(blossoms,"The answering shore",new Material(lamp),false,false).GetComponent<MeshRenderer>().sharedMaterial;
            response.SetFloat("_Strength",.32f);
            var curtain=new BayMesh{surface=FinishID.Leaf};
            for(int j=0;j<=32;j++){
                float v=j*.37f-5.92f;
                var q=V(493,18.62f-.065f*v*v,-768+v);
                frame.surface=FinishID.Oak;
                if(j>0)frame.Pole(q,q+V(0,.048f*v,-.37f),.56f,.54f,timber,8);
                var foot=q-Up(Abs(v)<2.48f?Pick(1.3f,3.37f):Pick(3,7));
                curtain.Pole(q,foot,.102f,.023f,jade,5);
                for(int k=0;k<=4;k++)BellTown.Spray(curtain,Vector3.Lerp(q,foot,k*.188f),.451f,leaf,k,9);
            }
            roots=Batch(curtain,"Roots in the slipstream",surface);
            foreach(int s in sides){
                var at=V(493,12,-768+s*5.91f);
                frame.Pole(at-Up(.66f),at+Up(4.6f),.82f,.62f,timber);
                Solid(at+Up(2),V(1.3f,4.62f,1.31f));
            }
            for(int j=0;j<83;j++)
            {
                float a=2*PI*j/83;
                var d=Ring(a);
                float distance=Pick(28,40);
                var p=Soil(546+d.x*distance,-768+d.z*distance);
                if(Abs(p.z+768)<6 || p.x>568)continue;
                Palm(p,Pick(4.9f,13.8f),j);
                if(j%3!=1)Ginger(p+Up(.05f),Pick(.88f,2.33f),j);
                if(j%2==0){
                    frame.surface=FinishID.Stone;
                    frame.Oval(p,V(1.41f,.823f,1.24f),Color.Lerp(rock,jade,Pick(.14f,.63f)),9,5,.15f);
                }
            }
            for(int j=0;j<35;j++)
            {
                var q=V(546,0,-768)+Ring(2.4f*j)*Pick(42,51);
                if(q.x<512 && Abs(q.z+768)<12 || q.x>568)continue;
                var p=Soil(q.x,q.z);
                var h=Pick(13.4f,28.3f);
                h=ReedHeight(p,h);
                Palm(p,h,3*j);
                for(int k=0;k<4;k++){
                    var n=p+Up(h-1.2f)+Ring(1.57f*k)*2;
                    var tint=Color.Lerp(jade,leaf,Pick(.12f,1));
                    for(int m=0;m<4;m++)Frond(frame,n,1.57f*k+.61f*(m-2),3.51f+1.84f*Sin(m+j),tint,.974f,1.18f);
                }
            }
            for(int i=0;i<68;i++)
            {
                var at=Ring(i*2.4f)*Pick(16.5f,22.3f)+V(546,0,-768);
                if(Soil(at.x,at.z).y>-.18f || Abs(at.z+768)<4)continue;
                var radius=Pick(.186f,.57f);
                close.surface=FinishID.Leaf;
                close.Oval(at+Up(.013f),V(radius,.021f,radius*.89f),leaf*Pick(.7f,1.24f),12,4,.075f);
                if(i%2==0){
                    for(int j=0;j<8;j++){
                        float a=PI*.25f*j;
                        close.Pole(at+Up(.027f),at+Ring(a)*.17f+Up(.13f+.061f*Cos(3*a)),.056f,.021f,C(0xfab4a5),6,cream);
                    }
                    shine.Oval(at+Up(.125f),V(.062f,.047f,.062f),straw);
                }
            }
            for(int j=0;j<16;j++)
            {
                var p=Soil(546+Pick(-2,2),-753+Pick(-6,6));
                if(p.y<.08f)continue;
                for(int k=0;k<7;k++)
                {
                    var n=V(.42f*Sin(k),1.84f+.61f*Cos(k*.61f),.44f*(k-3));
                    close.Pole(p,p+n,.093f,.056f,C(0xa24421),7,C(0xe6aa45));
                    Frond(close,p,k*2.4f+j,.84f,C(0xec8037),2.76f,.52f);
                    shine.Oval(p+n,Vector3.one*.067f,C(0x8affcd));
                }
            }
            Rookery();
            Ravine();
        }
        void Ravine()
        {
            var basalt=new BayMesh{surface=FinishID.Stone};
            var hanging=new BayMesh();
            // The stair-stepped lava core retains its exact collision profile.
            // Projecting lips and seepage on the inward faces catch grazing
            // light beneath the canopy. Separate salt, moss and basalt layers.
            void Seep(Vector3 at,float r,int side,float phase,int count){
                for(int u=0;u<count;u++){
                    float f=phase+u*2.39f;
                    var normal=V(Sin(f)*.94f,0,-side*Cos(.89f*Sin(f*1.16f))).normalized;
                    var cross=Vector3.Cross(normal,Vector3.up);
                    var toe=at+normal*(r-.42f)+Up(.76f*Cos(3*f)-.43f);
                    var stratum=Color.Lerp(C(0x4d5f60),C(0x898678),.53f+.41f*Sin(f));
                    frame.surface=FinishID.Stone;
                    float depth=.54f+.28f*Sin(f+.76f);
                    frame.Oval(toe,V(1.37f+.33f*Cos(f),depth*1.61f,1.03f),stratum,9,5,.21f);
                    var lip=toe+Up(depth*.89f)+normal*.43f;
                    frame.surface=FinishID.Soil;
                    frame.Oval(lip,V(1.25f,.41f,.76f),C(0x536641),9,4,.23f);
                    var tint=Color.Lerp(C(0xc3b145),C(0x53915d),.52f+.45f*Sin(f*.86f));
                    for(int t=0;t<5;t++){
                        float a=f+t*2.417f;
                        var stem=lip+cross*(.77f*Cos(a));
                        var growth=Up(.76f+.41f*Cos(4*a))+normal*(.83f+.29f*Sin(a));
                        SprayCard(hanging,stem,growth,cross*(.67f+.27f*Sin(3*a))+Up(Cos(3*a)*.21f),
                            (normal+Vector3.up).normalized,tint*(.78f+.31f*Cos(a)),t%3==0?0:3);
                    }
                    if(u%2!=0)continue;
                    Vector3 trail=lip+normal*.59f;
                    for(int t=0;t<5;t++){
                        var tip=trail+cross*(.13f*Sin(t+phase))-Up(.46f+.13f*Cos(f))+normal*(.16f/(t+1));
                        frame.surface=FinishID.Oak;
                        frame.Pole(trail,tip,.027f,.021f,C(0x565733),5);
                        SprayCard(hanging,trail,tip-trail+cross*(t%2==0?.44f:-.48f)-Up(.49f),
                            cross*.46f,normal,tint*(.8f-.09f*t),1);
                        trail=tip;
                    }
                }
            }
            // Keep a clear flight aperture over the same trail used by walkers.
            for(int i=0;i<19;i++)
            {
                float a=i*PI/18;
                float z=-768+21*Cos(a);
                float h=17+19*Sin(a);
                var q=V(580+.61f*Sin(a*4),h,z);
                float r=3.51f+.59f*Sin(i*2.31f);
                var tint=Color.Lerp(rock*.48f,jade,Pick(.15f,.8f));
                basalt.Oval(q,V(6,r,5.3f),tint,14,8,.17f);
                frame.surface=FinishID.Leaf;
                frame.Oval(q+Up(2.65f),V(6.56f,1.83f,4.23f),leaf*Pick(.66f,1.22f),13,6,.17f);
                for(int k=0;k<7;k++)Frond(frame,q+Up(3.49f),k*2.4f+i,3.7f,leaf,1.31f,1.54f);
                for(int k=0;k<5;k++){
                    var top=q+V(-5,2.46f,k*.99f-2);
                    var tip=top-Up(Pick(3,9));
                    frame.Pole(top,tip,.095f,.027f,jade,4);
                    BellTown.Spray(close,tip,.67f,leaf,i,9);
                }
            }
            foreach(int s in sides)
            {
                for(int j=0;j<7;j++){
                    var p=V(575+j*1.34f,-2,-768+s*(16+4*Sin(j)+j*1.44f));
                    float y=22+11*Sin(j*.52f);
                    for(int k=0;k<7;k++){
                        var a=p+Up(y*k/7);
                        var b=p+Up(y*(k+1)/7);
                        float r=Pick(3.83f,5.25f);
                        basalt.Pole(a,b,r,r*1.07f,Color.Lerp(rock*.64f,jade,Pick(.06f,.91f)),9);
                        if(k>0)Seep(b,r,s,j*1.69f+k*.96f,j<4?5:3);
                    }
                    var crown=p+Up(y);
                    for(int k=0;k<15;k++){
                        float a=k*2.4f+j;
                        var rootlet=crown+Ring(a)*3.73f;
                        var reach=Ring(a+.44f)*2.51f;
                        var side=Ring(a+1.57f);
                        Frond(frame,rootlet,a,1.47f+.77f*Cos(a),leaf,1.16f,1.38f+.22f*Sin(a));
                        SprayCard(hanging,rootlet,reach+Up(1.15f+Sin(3*a)),side*1.52f,
                            (Vector3.up+Ring(a)).normalized,C(0x81a143),1);
                        SprayCard(hanging,rootlet,reach-Up(.69f+.82f*Cos(a)),side*1.41f,
                            Ring(a),C(0x4f8345),0);
                    }
                    if(j%2==0){
                        for(int k=0;k<12;k++){
                            float a=k*2.4f+j;
                            var at=crown+Ring(a)*2.6f;
                            SprayCard(hanging,at,Up(2.3f+Sin(a))+Ring(a)*2.1f,
                                Ring(a+1.57f)*1.93f,(Ring(a)+Vector3.up).normalized,C(0xa2a54d),1);
                        }
                    }
                }
                // Capture pool under a lip of fern, a free fall and the lower
                // cataract. Walk behind the north strand along the buttress.
                var cup=s==1?V(572,26.76f,-754.2f):V(577.1f,31.21f,-786.7f);
                basalt.Pole(V(580,23.61f,cup.z),cup,3.44f,2.51f,rock,10,jade);
                var lip=cup+V(-2.34f,.18f,0);
                Cloth(cup+V(3,.48f,0),lip,Vector3.forward*1.88f,jade,3);
                var midway=V(567,9,-768+s*12.41f);
                basalt.Pole(midway-Up(12),midway,2.63f,2.25f,rock,11,jade);
                // Broken shoulders behind the sheets avoid a freestanding
                // pipe silhouette. Moss and trailing vines follow the seep.
                for(int j=0;j<28;j++){
                    float f=(j%7)*.156f;
                    var d=Ring(j*2.4f);
                    var v=midway+Up(-9.63f+9.17f*f)+d*(3.94f-1.36f*f)+Vector3.right*1.19f;
                    var tint=Color.Lerp(rock,jade,.5f+.29f*Sin(j));
                    basalt.Oval(v,V(2.44f,1.36f,1.87f),tint,11,6,.19f);
                    for(int k=0;k<5;k++)Frond(frame,v+Up(.99f),k*1.257f+j,1.74f+.39f*Sin(k),leaf,1.42f,1.64f);
                    var top=v+d*1.66f+Up(.73f);
                    Limb(frame,top,top+d*.39f-Up(1),top-Up(2.8f),.084f,.023f,C(0x496338),5,5);
                    BellTown.Spray(close,top-Up(2.01f),.73f,leaf,j,8);
                }
                Cascade(lip,midway,Vector3.forward*(s==1?1.21f:2.44f));
                Cloth(midway+Up(.056f),midway+V(-2.4f,0,0),Vector3.forward*1.4f,jade,3);
                Cascade(midway+V(-2.28f,0,0),V(562,.01f,-768+s*11),Vector3.forward*1.17f);
                if(s>0){
                    Cascade(cup+V(-1,-.07f,-2.36f),V(568,0,-762),Vector3.forward*.74f);
                }
            }
            Batch(basalt,"Basalt • twin falls",surface,true,true,true);
            Batch(hanging,"Lip ferns • seep gardens",bough,true);
        }

        void LivingPool(float t,bool healthy)
        {
            if(!first && healthy && !restored)pulse=t;
            first=false;restored=healthy;
            float age=t-pulse;
            response.SetFloat("_Strength",.32f+3.54f*Line(age,.01f,.76f)*(1-Line(age,.82f,1.66f)));
            RookeryTick(t,age);
            HomeTick(t);
            // Anticipate a swimmer or a pilot in the central channel. A
            // skimmer climbs over the camera. The upper flock dips underneath
            // the pilot to leave headroom below the hanging garden and arch.
            Vector3 foot=Shader.GetGlobalVector("_ExplorerFoot");
            Vector3 lens=bay.metroEye?bay.metroEye.transform.position:foot+Up(1.4f);
            float Clearance(Vector3 q,Vector3 viewer,bool low)
            {
                float y=Abs(q.y-viewer.y);
                Vector3 d=q-viewer;d.y=0;
                float near=1-Line(d.magnitude,low?2.7f:7.1f,low?10:18);
                return near*(1-Line(y,low?4:6.6f,low?9:13));
            }
            for(int i=1;i<=5;i++)
            {
                var skate=bay.skates[i];
                float lag=i==3?0:i==4?1.1f:2.1f;
                float a=i<3?t*.37f+i*.21f:(t-lag)*.22f;
                Vector3 At(float v)
                {
                    if(i<3)return V(544+16*Sin(v),.56f+.26f*Sin(4*v),-768+5*Cos(v)+(i==1?-1.35f:1.35f));
                    float h=14+8*Sin(v)+1.5f*Cos(2*v+i);
                    return V(552+31*Sin(v),h,-768+4*Cos(v)+(i-3)*1.24f);
                }
                Vector3 Path(float angle)
                {
                    var q=At(angle);
                    if(i>2)q.y+=3.7f*Line(age,1.62f,4.1f)*(1-Line(age,4.1f,8));
                    float clear=Max(Clearance(q,foot+Up(.84f),i<3),Clearance(q,lens,i<3));
                    float target=i<3?Min(8,Max(lens.y,foot.y+1)+2.45f):Max(4.6f,Min(lens.y,foot.y)-5.45f);
                    if(i<3)q.y=Lerp(q.y,Max(q.y,target),clear);
                    else if(Min(lens.y,foot.y)>4)q.y=Lerp(q.y,Min(q.y,target),clear*Line(Min(lens.y,foot.y),4,10));
                    return q;
                }
                var p=Path(a);
                var forward=Path(a+.012f)-p;
                skate.SetPositionAndRotation(p,Quaternion.LookRotation(forward)*Quaternion.Euler(0,0,18*Sin(a)));
                float span=i<3?.37f:i==3?1.61f:.71f;
                skate.localScale=Vector3.one*span;
                for(int s=0;s<2;s++){
                    float stroke=i<3?Sin(t*3.8f+i):Sin((t-lag)*1.54f)*Line(Cos(a-.75f),-.66f,.72f);
                    bay.fins[i,s].localRotation=Quaternion.Euler(0,0,(s==0?1:-1)*(stroke*(i<3?12:27)+3));
                }
                if(i==3)Shader.SetGlobalVector("_GladeWing",new Vector4(p.x,p.z,skate.forward.x,skate.forward.z));
            }
            var one=bay.skates[1].position;var two=bay.skates[2].position;
            Shader.SetGlobalVector("_GladeKites",new Vector4(one.x,one.z,two.x,two.z));
            Shader.SetGlobalVector("_GladeSkim",new Vector4(1-Line(one.y,.8f,1.73f),1-Line(two.y,.8f,1.73f),0,0));
            Undulate(t);
            roots.localPosition=V(.19f*Sin(1.67f*t),0,.13f*Cos(1.41f*t));
        }
        public void Tick(float t,bool healthy)
        {
            Lift(t);
            LivingPool(t,healthy);
            roller.localScale=V(1,1-.78f*YardShift(t),1);
        }
    }
}
