using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The Starfish Isle herd can be fed fruit. Their heads follow a nearby
    // explorer while their feet stay planted on the slope.
    readonly Transform[] herdRoots=new Transform[3], heads=new Transform[3];
    readonly Transform[,] hooves=new Transform[3,4];
    readonly float[] fedUntil=new float[3], hoofPhase=new float[3],herdMotion=new float[3];
    readonly Transform[,] tailJoints=new Transform[3,5];
    readonly Transform[] jaw=new Transform[3], mandarin=new Transform[3];
    int visiting=-1;
    public int NearbyAnimal=>visiting;
    Vector3 visitor;
    public int Greeting(Vector3 position)
    {
        visiting=-1;
        visitor=position;
        if(position.z>87)
            for(int i=0;i<3;i++)
                if((herdRoots[i].position-position).sqrMagnitude<12.96f){visiting=i;break;}
        return visiting;
    }
    public void OfferFruit(int who,float now) => fedUntil[who]=now+9;
    public bool Eating(int who,float now) => fedUntil[who]>now;
    public Vector3 GrazerPosition(int who)=>herdRoots[who].position;

    void Hornback(int index)
    {
        var shade=C(index==0?0xad6642:index==1?0x359286:0xb95749);
        var dark=shade*.64f;
        var animal=new BayMesh();
        animal.Oval(V(0,.91f,0),V(.74f,.68f,1.22f),shade,17,11);
        animal.Oval(V(0,.72f,.03f),V(.65f,.43f,1.07f),C(0xf2c47e),14,8);
        for(int stripe=0;stripe<9;stripe++)
        {
            float z= -.83f+stripe*.19f, h=.91f+.68f*Sqrt(1-z*z/1.49f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                var ridge=V(.19f*sign,h-.046f,z);
                animal.Pole(ridge,ridge+V(.057f*sign,.166f,-.167f),.099f,.018f,dark,7,C(0xe3bb60));
            }
        }
        for(int j=0;j<15;j++)
        {
            var p=V(.49f*Sin(j*2.4f),0,.68f*Cos(j*2.4f)*j/15);
            p.y=.91f+.68f*Sqrt(1-p.x*p.x/.55f-p.z*p.z/1.48f);
            animal.Oval(p,V(.097f,.061f,.112f),C(0xe3bb60),7,4);
        }
        var t=herdRoots[index]=animal.Finish("Island hornback",root,paint);
        t.localScale=Vector3.one*(index==0?1.2f:.77f);
        var hit=t.gameObject.AddComponent<CapsuleCollider>();
        hit.center=V(0,.85f,.27f); hit.radius=.73f; hit.direction=2; hit.height=2.9f;
        Transform previous=t;
        for(int j=0;j<5;j++)
        {
            var joint=new BayMesh();
            float width=.416f-j*.077f;
            joint.Pole(Vector3.zero,V(0,0,-.303f),width,width-.075f,shade,10,dark);
            joint.Oval(V(0,width-.013f,-.08f),V(.087f,.062f,.089f),gold,7,4);
            previous=tailJoints[index,j]=joint.Finish("Hornback • tail vertebra",previous,paint);
            previous.localPosition=j==0?V(0,.91f,-.753f):V(0,0,-.276f);
        }
        var skull=new BayMesh();
        skull.Oval(V(0,.35f,.13f),V(.83f,.80f,.21f),dark,20,12,.04f);
        skull.Oval(V(0,.25f,.19f),V(.74f,.78f,.22f),shade,19,12);
        for(int j=-6;j<=6;j++)
        {
            float a=j*.29f;
            var pt=V(.81f*Sin(a),.36f+.79f*Cos(a),.11f);
            skull.Oval(pt,V(.115f,.107f,.094f),C(0xf7d289),8,6);
            skull.Oval(V(pt.x*.84f,.36f+.64f*Cos(a),.285f),V(.092f,.095f,.053f),gold,8,6);
        }
        skull.Oval(V(0,.01f,.51f),V(.575f,.58f,.61f),shade,16,12);
        skull.Oval(V(0,-.17f,.98f),V(.355f,.26f,.39f),C(0xffda9b),14,8);
        skull.Pole(V(0,.03f,1.12f),V(0,.34f,1.22f),.115f,.005f,trim);
        for(int s=-1;s<=1;s+=2)
        {
            Vector3 Horn(float u)=>V(s*(.29f+.13f*u),.46f+.61f*u-.094f*u*u,.66f+.52f*u*u);
            for(int k=0;k<6;k++)
                skull.Pole(Horn(k/6f),Horn((k+1)/6f),.158f-.024f*k,.131f-.024f*k,trim,10,gold);
            var eye=V(s*.41f,.083f,.9f);
            skull.Oval(eye,V(.109f,.157f,.087f),C(0x2b2326),11,7);
            skull.Oval(eye+V(s*.012f,.06f,.076f),Vector3.one*.039f,trim,8,5);
            skull.Oval(V(s*.14f,-.092f,1.31f),Vector3.one*.041f,timber,7,5);
            skull.Oval(V(s*.47f,-.087f,.78f),V(.074f,.06f,.125f),C(0xf59268),9,5);
        }
        heads[index]=skull.Finish("Crown",t,paint);
        var chin=new BayMesh();
        chin.Oval(V(0,-.085f,.192f),V(.32f,.127f,.34f),dark,12,7);
        chin.Oval(V(0,-.12f,.252f),V(.291f,.11f,.31f),C(0xf4c585),12,7);
        jaw[index]=chin.Finish("Lower beak",heads[index],paint);
        jaw[index].localPosition=V(0,-.303f,.739f);
        var fruit=new BayMesh();
        fruit.Oval(Vector3.zero,Vector3.one*.145f,C(0xff7d18));
        fruit.Oval(V(.077f,.14f,0),V(.142f,.033f,.058f),C(0x73b646));
        mandarin[index]=fruit.Finish("Mandarin",jaw[index],paint);
        mandarin[index].localPosition=V(0,.12f,.548f);
        for(int j=0;j<4;j++)
        {
            var foot=new BayMesh();
            foot.Pole(Vector3.zero,V(0,-.73f,0),.215f,.165f,shade,9,dark);
            foot.Oval(V(0,-.75f,.04f),V(.2f,.128f,.23f),dark);
            for(int k=-1;k<=1;k++) foot.Oval(V(.102f*k,-.795f,.22f),V(.058f,.047f,.065f),trim,7,5);
            hooves[index,j]=foot.Finish("Foot",t,paint);
        }
    }

    void Graze(float t)
    {
        for(int i=0;i<3;i++)
        {
            float a=t*.105f+i*2*PI/3+1.65f;
            var obj=herdRoots[i];
            bool near=i==visiting, fed=Eating(i,t);
            var old=obj.position;
            float dt=Min(.1f,Time.deltaTime);
            bool browsing=Repeat(t+i*6.3f,22)<3 && t>4;
            if((!near && !fed && !browsing) || t<.03f)
            {
                var goal=Ground(23+6.2f*Cos(a),103+3.25f*Sin(a));
                var tangent=V(-6.2f*Sin(a),0,3.25f*Cos(a));
                var delta=goal-obj.position;delta.y=0;
                var face=Quaternion.LookRotation(t<.03f?tangent:Vector3.Lerp(tangent.normalized,delta.normalized,Clamp01(delta.magnitude)));
                obj.rotation=t<.03f?face:Quaternion.RotateTowards(obj.rotation,face,dt*77);
                var pos=t<.03f?goal:Vector3.MoveTowards(obj.position,goal,dt*.94f*Clamp01(Vector3.Dot(obj.forward,delta.normalized)));
                obj.position=Ground(pos.x,pos.z);
            }
            float walked=t<.03f?0:Vector3.Distance(obj.position,old)/obj.localScale.x;
            hoofPhase[i]+=walked/.7f;
            herdMotion[i]=MoveTowards(herdMotion[i],walked>.0001f?1:0,dt*4);
            float look=near?Clamp(Vector3.SignedAngle(obj.forward,visitor-obj.position,Vector3.up),-49,49):13*Sin(1.34f*t+i);
            float tilt=fed?16+7*Cos(5*t):near?-9:browsing?23:8+5*Sin(1.98f*t);
            heads[i].localPosition=V(0,.99f+.038f*Sin(3*t+i),.73f);
            heads[i].localRotation=Quaternion.Slerp(heads[i].localRotation,Quaternion.Euler(tilt,look,6*Cos(t*1.7f)),1-Exp(-dt*6));
            jaw[i].localRotation=Quaternion.Euler((fed||browsing)?9+8*Sin(t*9):0,0,0);
            float bite=Clamp01((fedUntil[i]-t-3)/6);
            mandarin[i].gameObject.SetActive(bite>0);
            mandarin[i].localScale=Vector3.one*SmoothStep(0,1,bite);
            for(int j=0;j<5;j++)
                tailJoints[i,j].localRotation=Quaternion.Euler((j-2)*3.3f+2.4f*Cos(t*1.52f-j*.67f),Sin(t*1.7f-j*.562f+i)*(fed?10:5.1f),0);
            for(int j=0;j<4;j++)
            {
                float step=Repeat(hoofPhase[i]+(j%2)*.5f+(j>=2?.74f:0),1);
                float swing=Clamp01((step-.61f)/.39f);
                float stride=(step<.61f?step/.61f:1-SmoothStep(0,1,swing));
                float lift=herdMotion[i]*.148f*Sin(PI*swing);
                var at=V((j%2==0?-1:1)*.39f,0,(j<2?-.65f:.63f)+herdMotion[i]*.427f*(.5f-stride));
                var foot=obj.TransformPoint(at);
                if((visitor-obj.position).sqrMagnitude<72*72)
                    at.y=Clamp((Height(foot.x,foot.z)-obj.position.y)/obj.localScale.y,-.23f,.23f);
                hooves[i,j].localPosition=at+Vector3.up*(.872f+lift);
                hooves[i,j].localRotation=Quaternion.Euler(42*lift,0,0);
            }
        }
    }

    void Biomes(BayMesh b,BayMesh stone)
    {
        for(int index=0;index<3;index++) Hornback(index);
        // Keep each grove in a separate batch so Unity can cull whole hillsides.
        for(int region=0;region<4;region++)
        {
            var leaves=new BayMesh();
            for(int j=0;j<1450;j++)
            {
                float x=region switch {0=>R(-117,-61),1=>R(-49,48),2=>R(71,122),_=>R(1,44)};
                float z=region switch {0=>R(-25,36),1=>R(-112,-59),2=>R(-44,38),_=>R(90,141)};
                var p=Ground(x,z);
                if(p.y<.36f || PathDistance(x,z)<1.88f || region==0 && Abs(x+95)<6&&z<0)continue;
                if(region==2 && Abs(z-(x-89)*.286f)<3)continue;
                float size=R(.31f,.97f);
                var color=Color.Lerp(C(region==2?0x6c713e:0x287037),C(region==2?0xaece87:0xc3d336),R());
                if(j%12==0)
                {
                    for(int i=0;i<4;i++)
                        leaves.Oval(p+Ring(2.4f*i)*size*.46f,V(.53f,.54f,.51f)*size,color*R(.74f,1.27f),8,5,.17f,.5f);
                    for(int i=0;i<7;i++)
                        leaves.Oval(p+Ring(i*2.6f)*size*.53f+Vector3.up*.42f*size,Vector3.one*.104f,
                            i%2==1?C(0xffb235):region==1?C(0xf498bc):trim,6,4);
                }
                else if(region==2 && j%20==0)
                {
                    var top=p+Vector3.up*(size*2.9f);
                    leaves.Pole(p,top,.31f,.20f,lagoon,8);
                    leaves.Oval(top,V(.22f,.24f,.22f),lagoon);
                    leaves.Oval(top+Vector3.up*.25f,Vector3.one*.14f,C(0xf43151));
                    Block(root,(p+top)*.5f,V(.41f,(top-p).y,.41f));
                }
                else for(int k=0;k<7;k++)
                {
                    var d=Ring(k*2.4f+x);
                    Blade(leaves,p,p+size*(d*.16f+Vector3.up*.31f),p+size*(d*.41f+Vector3.up*R(.24f,.52f)),.069f,color*.71f,color,.71f);
                }
            }
            leaves.Finish("Wildflowers "+region,root,paint,false,false);
        }
        // Red-and-gold beams shelter the scenic overlook at the end of the bridge.
        for(int j=0;j<3;j++)
        {
            var p=Ground(0,-99-5*j);
            for(int side=-1;side<=1;side+=2)
            {
                var foot=p+V(2.79f*side,0,0);
                stone.Pole(foot-Vector3.up*3,foot+Vector3.up*5.9f,.32f,.24f,copper,12);
                stone.Pole(foot+Vector3.up*5.65f,foot+Vector3.up*6,.37f,.43f,gold);
            }
            stone.Box(p+Vector3.up*4.62f,V(7.4f,.34f,.29f),copper);
            stone.Box(p+Vector3.up*6.19f,V(8.1f,.49f,.71f),timber);
            for(int i=-4;i<=4;i++) b.Oval(p+V(i*.8f,5.47f+.017f*i*i,0),V(.19f,.29f,.19f),i%2==0?gold:copper,8,5);
        }
    }
}
