using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        void Rowan()
        {
            // A buttressed trunk, alternate stairways and a supply pulley.
            // Nothing crosses the hearing experiment or either of Mael's roots.
            var tree=V(222,7,-421);
            MakeSprays();
            Valley();
            // Two flights meet across a shallow bridge. Main lane is z=-434.
            Steps(-1);Steps(1);
            foreach(int s in sides)
            {
                // Open west and east ends feed the sagging elevated crossings.
                Rail(V(222+13.46f*s,17,-437),V(222+5.14f*s,17,-437));
                var foot=tree+V(7.3f*s,0,-11);
                frame.Pole(foot-Up(.51f),foot+Up(10),.35f,.235f,timber);
                Solid(foot+Up(5),V(.44f,10,.44f));
                Rod(frame,tree+V(s,2,-2),foot+Up(9.72f),.71f,timber);
                for(int k=0;k<3;k++)Rod(frame,foot+Up(6),foot+V(s*(k-1)*2.47f,9.8f,-3.87f),.31f,oak);
            }
            Rail(V(216.86f,17,-437),V(227.14f,17,-437));
            Deck(222,17,-435.5f,27,3);
            Deck(218.225f,17,-430.5f,12.45f,7);
            Deck(230.2f,17,-430.5f,3.6f,7);
            Deck(226.4f,17,-433.29f,4,1.43f);
            // Iron-bound timber bows beneath the front rail.
            foreach(float z in new[]{-437.02f,-434.04f}){
                Vector3 Bow(float u)=>V(222+u*8,16.47f-u*u*3.18f,z);
                for(int i=-9;i<9;i++){
                    Rod(frame,Bow(i/9f),Bow((i+1)/9f),.39f,oak);
                    Rod(frame,Bow(i/9f),V(222+i*8/9f,16.8f,z),.147f,timber);
                }
            }
            Lodge(V(220.99f,17,-429.8f),Quaternion.identity,false);
            Stall(V(215.32f,17,-429.25f));Stall(V(230.28f,17,-429.25f));
            Crane();
            var lip=V(226.44f,17.02f,-428.52f);
            var pond=V(226.44f,7.21f,-439.1f);
            frame.surface=FinishID.Stone;
            frame.Pole(pond-Up(.43f),pond,2.1f,2.03f,rock,28);
            frame.surface=FinishID.Water;
            frame.Pole(pond,pond+Up(.045f),1.93f,1.93f,jade,28);
            frame.surface=FinishID.Stone;
            for(int i=0;i<16;i++)frame.Oval(pond+Ring(i*PI/8)*2,V(.49f,.189f,.45f),rock*Pick(.82f,1.32f),9,4,.144f);
            var spring=V(225.5f,31,-425.87f);
            frame.Pole(V(223,30,-423),spring,.98f,.72f,rock,8);
            frame.Pole(spring,spring+V(0,0,-.64f),.64f,.57f,brass,12);
            Cascade(spring+V(0,0,-.64f),lip,Vector3.right*.74f);
            // A flume runs below the bridge and empties at the lower path.
            var spout=V(226.44f,16.47f,-437.58f);
            Rod(frame,lip-Up(.83f),spout-Up(.3f),.924f,timber);
            Cloth(lip-Up(.16f),spout,Vector3.right*.51f,jade,3);
            Cascade(spout,pond,Vector3.right*.57f);
            foreach(int s in sides)Rail(lip+V(s*1.93f,-.02f,1.54f),lip+V(s*1.93f,-.02f,-4.1f));
            Rail(V(224.46f,17,-432.61f),V(228.34f,17,-432.61f));

            // The old eastern bower is replaced at its original footprint.
            var hut=V(246,7.59f,-430);
            Deck(246,7.59f,-430,7.61f,6.66f);
            Lodge(hut,Yaw(90),true);
            var pad=hut-Up(.71f);
            frame.surface=FinishID.Stone;
            for(int s=-1;s<=1;s+=2)
            {
                for(int k=-4;k<=4;k++){
                    frame.Box(pad+V(3.6f*s,.18f,.68f*k),V(.45f,.92f,.653f),rock*Pick(.84f,1.38f));
                    frame.Box(pad+V(.81f*k,.18f,3.1f*s),V(.78f,.92f,.51f),rock*Pick(.74f,1.42f));
                }
                var q=V(248,7,-430+s*3.2f);
                var limb=q+V(-.45f,4.7f,-s*.81f);
                frame.surface=FinishID.Oak;frame.Pole(q-Up(.42f),limb,.61f,.22f,timber);
                for(int k=0;k<7;k++){
                    var r=q+V(Pick(-2.4f,2.4f),.43f,s*Pick(.5f,1.66f));
                    frame.Pole(q+Up(1.72f),r,.415f,.184f,timber,8,oak);
                    frame.Pole(r,r+V(.34f,-.73f,s),.189f,.042f,oak,7);
                    BellTown.Spray(close,r,.52f,leaf,k,14);
                }
            }
            {
            var a=V(237.4f,7,-430);var b=V(242.22f,7.59f,-430);
            for(int k=0;k<15;k++){
                var at=Vector3.Lerp(a,b,(k+.5f)/15);
                frame.Box(at-Up(.074f),V(.325f,.183f,2.5f),oak*Pick(.8f,1.2f));
            }
            var q0=Quaternion.LookRotation(b-a);
            Solid((a+b)*.5f+q0*V(0,-.096f,0),V(2.48f,.24f,4.92f),q0);
            foreach(int s in sides){
                var dz=Vector3.forward*(1.12f*s);
                Rail(a+dz,b+dz);
                Lantern(a+dz+Up(1.18f));Lantern(b+dz+Up(1.18f));
                Rod(frame,a+dz-Up(.49f),b+dz-Up(.14f),.23f,timber);
            }
            }
            // Spring at the north rock, runoff into a screened culvert.
            frame.surface=FinishID.Stone;
            frame.Oval(V(240.3f,7,-418),V(1.8f,1.43f,1.83f),rock,11,6,.13f);
            Cascade(V(240.3f,7.94f,-419.42f),V(240.1f,7.06f,-420.8f),Vector3.right*.5f);
            Vector3 Run(float k)=>V(240.1f+.69f*Sin(.64f*k),7.09f,-420.7f-k);
            for(int k=0;k<17;k++)
            {
                Cloth(Run(k),Run(k+1),Vector3.right*1.18f,C(0x267e75),3);
                foreach(int s in sides){
                    var edge=Run(k)+Vector3.right*1.19f*s;
                    frame.Oval(edge,V(.39f,.149f,.586f),rock*Pick(.74f,1.18f),9,4,.238f);
                    if(k<7 || k>12)BellTown.Spray(close,edge,.54f,leaf,k,22);
                }
            }
            frame.Pole(Run(17),Run(17)+Up(.36f),1.3f,.85f,rock,8);
            for(int j=0;j<59;j++){
                var p=V(Pick(205,237),7,-439-Pick(.5f,4.9f));
                if(Abs(p.x-217.55f)<1.24f || Abs(p.x-226.4f)<1.68f || p.x>230)continue;
                BellTown.Spray(close,p,.52f,C(0x678d36),j,24);
                if(j%4==0)OrchardSprig(close,p,j);
            }
        }
    }
}
