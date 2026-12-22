using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        enum Duty { Pilgrim, Rain, Bell, Seller, Buyer, Carrier, Drover }
        sealed class Pilgrim
        {
            internal Transform person, coat;
            internal Transform[] arm=new Transform[2], leg=new Transform[2];
            internal Duty duty;
            internal Vector3 start, change;
            internal float beat, period;
        }
        readonly System.Collections.Generic.List<Pilgrim> people=new();
        readonly Transform[] flock=new Transform[12];
        readonly Transform[,] quills=new Transform[12,2];
        Transform parcel, stream;
        void Concourse()
        {
            void Add(Duty job,Vector3 p,Vector3 d,Color wool,Color trim,float cycle,float timing=0)
            {
                bool keeper=job is Duty.Rain or Duty.Bell;
                var w=new Pilgrim {duty=job,start=p,change=d,beat=timing,period=cycle};
                people.Add(w);
                w.person=new GameObject("Cloud district • "+job).transform;
                w.person.SetParent(root,false);
                w.person.position=p;
                LivingBody.Person(w.person,d.sqrMagnitude>.01f);
                var m=new BayMesh{surface=FinishID.Linen};
                float seed=people.Count*2.2f;
                var skin=Color.Lerp(C(0xf5c9a2),C(0xbd7b5f),.41f+.38f*Sin(seed));
                RobedFigure(m,m,Vector3.zero,wool,trim,keeper,true,seed);
                if(keeper)
                {
                    m.surface=FinishID.Brass;
                    Vector3 Wheel(float a)=>V(.46f*Cos(a),1.72f+.46f*Sin(a),.243f);
                    for(int j=0;j<40;j++)
                    {
                        float a=PI*j/20;
                        m.Pole(Wheel(a),Wheel(a+PI/20),.014f,.014f,trim,6);
                        if(j%5==0)m.Oval(Wheel(a),V(.033f,.058f,.029f),moon,7,4);
                    }
                    foreach(int side in sides)
                        m.Pole(V(.18f*side,1.07f,.093f),V(.38f*side,.13f,.334f),.054f,.014f,trim,8);
                }
                else if(job is Duty.Carrier or Duty.Drover || people.Count%3==0)
                {
                    m.Pole(Up(1.791f),Up(2.064f),.432f,.029f,straw,29);
                    m.Pole(Up(1.782f),Up(1.796f),.439f,.439f,trim,29);
                }
                if(job==Duty.Carrier)
                {
                    m.surface=FinishID.Oak;
                    var pannier=V(0,1.06f,.347f);
                    m.Pole(pannier,pannier+Up(.61f),.22f,.31f,tea,17);
                    for(int k=0;k<=6;k++)m.Pole(pannier+Up(.1f*k),pannier+Up(.1f*k+.031f),.237f+k*.015f,.237f+k*.015f,straw,16);
                    for(int k=0;k<9;k++)m.Oval(pannier+Up(.6f+.036f*Sin(k*4))+Ring(k*2.4f)*Sqrt(k)*.077f,V(.096f,.113f,.102f),k%3==0?ochre:cherry,10,6);
                }
                w.coat=m.Scenery("Brocade coat",w.person,chisel);
                w.coat.gameObject.layer=6;
                for(int k=0;k<2;k++)
                {
                    int s=k*2-1;
                    m=new BayMesh {surface=FinishID.Linen};
                    m.Oval(Vector3.zero,V(.094f,.088f,.085f),wool,12,8);
                    var elbow=V(s*.058f,-.292f,0);
                    var wrist=V(s*-.035f,-.54f,-.121f);
                    m.Pole(Vector3.zero,elbow,.089f,.116f,wool,12);
                    m.Oval(elbow,V(.114f,.112f,.113f),wool,12,7);
                    m.Pole(elbow,wrist,.112f,.088f,wool,12);
                    m.Pole(Vector3.Lerp(elbow,wrist,.81f),wrist,.093f,.089f,trim,12);
                    m.Oval(wrist+V(0,-.041f,-.025f),V(.039f,.078f,.047f),skin,11,7);
                    m.Oval(wrist+V(-.032f*s,-.023f,-.053f),V(.022f,.039f,.02f),skin,9,6);
                    if(job==Duty.Bell && k==1){
                        m.Pole(wrist-Up(.066f),wrist+V(0,.773f,-1.337f),.023f,.019f,tea,8);
                        m.Oval(wrist+V(0,.773f,-1.337f),V(.116f,.142f,.11f),straw,10,7);
                    }
                    w.arm[k]=m.Scenery("Cuffed sleeve",w.coat,chisel);
                    w.arm[k].gameObject.layer=6;
                    w.arm[k].localPosition=V(s*.209f,1.431f,0);
                    m=new BayMesh {surface=FinishID.Linen};
                    m.Pole(Vector3.zero,-Up(.77f),.105f,.066f,indigo,10);
                    m.Pole(-Up(.62f),-Up(.778f),.071f,.066f,tea,10);
                    m.Oval(V(0,-.776f,-.048f),V(.073f,.064f,.135f),tea,10,6);
                    w.leg[k]=m.Scenery("Felt boot",w.person,chisel);
                    w.leg[k].gameObject.layer=6;
                    w.leg[k].localPosition=V(.104f*s,.844f,0);
                }
            }
            Add(Duty.Rain,V(943,215,-1174.85f),Vector3.zero,malachite,gold,12);
            Add(Duty.Bell,V(1075.2f,215,-925.39f),Vector3.zero,cherry,gold,18);
            Add(Duty.Pilgrim,V(916,215.08f,-1153.7f),V(54,0,0),indigo,moon,94);
            Add(Duty.Pilgrim,V(922,215.08f,-1166),V(49,0,0),cherry,bronze,84,18);
            Add(Duty.Pilgrim,V(1071.7f,215,-941),V(0,0,29),green,ochre,59,31);
            Add(Duty.Seller,V(1078.27f,222,-1261.97f),Vector3.zero,indigo,ochre,12);
            Add(Duty.Buyer,V(1077.24f,222,-1261.97f),V(0,0,7.35f),cherry,bronze,12);
            Add(Duty.Carrier,V(1068,222,-1252.5f),V(14,0,0),green,gold,23,3);
            Add(Duty.Pilgrim,V(1073.25f,222,-1253.44f),V(0,0,-4.13f),ochre,malachite,14,8);
            Add(Duty.Carrier,V(1068,229,-1295.21f),V(14,0,0),cherry,pearl,26,14);
            Add(Duty.Pilgrim,V(1076.79f,229,-1293.87f),V(0,0,6.5f),indigo,straw,18,3);
            Add(Duty.Pilgrim,V(1079.6f,222,-1264.33f),V(4.5f,0,0),indigo,moon,13,1);
            Add(Duty.Pilgrim,V(1070.7f,222,-1263.9f),V(-4.25f,0,0),cherry,moon,10,2);
            Add(Duty.Pilgrim,V(1072.79f,229,-1287.49f),V(0,0,-6.25f),green,moon,16,3);
            Add(Duty.Carrier,V(1071.2f,215.05f,-1221.84f),V(7.12f,0,0),indigo,moon,16,6);
            Add(Duty.Drover,V(1068,246,-1421.6f),V(0,0,-3.4f),cherry,moon,24);
            Add(Duty.Drover,V(1081,246,-1418.7f),V(0,0,-5),green,straw,30,13);
            var gift=new BayMesh{surface=FinishID.Linen};
            gift.Oval(Vector3.zero,V(.153f,.095f,.116f),moon,17,9);
            gift.Pole(Up(.085f),Up(.13f),.027f,.043f,cherry,9);
            gift.Box(Vector3.zero,V(.032f,.189f,.218f),cherry);
            parcel=gift.Scenery("Lotus buns in a knot of linen",root,chisel);
            parcel.gameObject.layer=6;
            var rain=new BayMesh();
            for(int i=0;i<34;i++){
                float f=i/34f;
                rain.Oval(V(.069f*Sin(i*15),1.39f+.95f*Sin(4.1f*f)-.59f*f,-f*2.85f),Vector3.one*(.042f+.033f*Cos(i*17)),ice,7,5);
            }
            stream=rain.Scenery("A measure of rain",root,paint);
            stream.gameObject.layer=6;
            for(int i=0;i<flock.Length;i++)
            {
                flock[i]=Object.Instantiate(birds[0],root);
                flock[i].localScale=Vector3.one*(.58f+.186f*Sin(i*1.9f));
                for(int k=0;k<2;k++)quills[i,k]=flock[i].GetChild(1+k);
            }
        }
        void ConcourseTick(float t,float gust)
        {
            for(int i=0;i<flock.Length;i++)
            {
                float u=t*.078f-i*.032f;
                flock[i].SetPositionAndRotation(V(1075+123*Sin(u),262+4*Sin(u*3+i)+i*.71f,-1346+44*Cos(u)+5*(i%3)),Quaternion.LookRotation(V(123*Cos(u),12*Cos(u*3+i),-44*Sin(u))));
                for(int k=0;k<2;k++)quills[i,k].localRotation=Quaternion.Euler(0,0,(2*k-1)*(8+21*Sin(t*2.51f+i*.73f)));
            }
            foreach(var w in people)
            {
                if(t>0 && herdEye && (herdEye.position-w.start).sqrMagnitude>640*640)continue;
                float phase=Repeat(t+w.beat,w.period)/w.period;
                float a=phase*PI*2;
                float dist=.5f-.5f*Cos(a);
                float turn=90*(1-Clamp(Sin(a)*6,-1,1));
                float speed=Abs(Sin(a));
                var job=w.duty;
                float hand=0;
                if(job==Duty.Buyer || job==Duty.Seller)
                {
                    float u=phase*12;
                    dist=1-Line(u,0,3.9f)+Line(u,7,11.4f);
                    turn=90*Line(u,3.28f,4.07f)+90*Line(u,6.5f,7.31f)+180*Line(u,11.38f,12);
                    speed=Clamp01(1-Line(u,3.1f,4)+Line(u,7,7.6f)-Line(u,10.6f,11.55f));
                    hand=Line(u,4.1f,4.99f)*(1-Line(u,5.37f,6.23f));
                    if(job==Duty.Buyer)hand=Max(hand,Line(u,5.3f,6)*.62f*(1-Line(u,11,11.7f)));
                }
                if(job==Duty.Rain)hand=.81f+.16f*Sin(a);
                if(job==Duty.Bell)hand=.58f+.31f*Pow(Max(0,Sin(a)),4);
                if(job==Duty.Drover)hand=gust*.76f;
                var p=w.start+w.change*dist;
                var rot=w.change.sqrMagnitude>.01f ? Quaternion.LookRotation(-w.change)*Yaw(turn):Yaw(job==Duty.Seller?90:job==Duty.Rain?37*Sin(a):180);
                float stride=Sin(dist*w.change.magnitude*4.81f)*speed;
                w.person.SetPositionAndRotation(p,rot);
                w.coat.localPosition=Up(.011f*Sin(t*1.93f+w.beat)+.028f*stride*stride);
                w.coat.localRotation=Quaternion.Euler(-hand*5,4*stride,2*stride);
                for(int k=0;k<2;k++)
                {
                    float walk=(2*k-1)*stride;
                    w.leg[k].localRotation=Quaternion.Euler(23*walk,0,0);
                    w.arm[k].localRotation=Quaternion.Euler(6-18*walk+47*hand,0,(2*k-1)*(-12*hand+2));
                }
                if(job==Duty.Rain)stream.SetPositionAndRotation(p,rot);
                if((job==Duty.Seller && phase<.43f)||(job==Duty.Buyer && phase>=.43f))
                {
                    var handTip=V(0,-.621f,-.141f);
                    parcel.position=.5f*(w.arm[1].TransformPoint(handTip)+w.arm[0].TransformPoint(handTip));
                    parcel.localScale=Vector3.one*Min(Line(phase,0,.035f),1-Line(phase,.935f,1));
                }
            }
        }
    }
}
