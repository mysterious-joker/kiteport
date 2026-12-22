using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        void RidgeStreet()
        {
            mist=new BayMesh();drops=new BayMesh();pools=new BayMesh();
            // Never alter the pilgrim's bed. Only branch at two full flat landings.
            float low=IncenseHeight(695)+.036f,high=IncenseHeight(777)+.036f;
            var village=V(695,178,-1085);
            var weir=V(777,192,-1085);
            var spur=V(777,186,-1014);
            NewShelf();
            TableRock(village,21,lichen);
            TableRock(weir,19,lichen);
            TableRock(spur,13,lichen);
            RopeSpan(V(695,low,-1136),village+V(0,0,-14),1.62f,1.09f,0,11);
            RopeSpan(village+V(15,0,0),weir-V(13,0,0),1.66f,1.37f,10,10);
            // Clear the graded shoulder of the east landing. Boards, rope
            // posts and the continuous walking surface share this runout.
            // The crest sits on the fifth net post back from the step,
            // so no coarse collision triangle cuts across the knuckle.
            var toe=weir-V(0,0,14);
            var landing=V(777,high,-1154.59f);
            float pitch=Abs(landing.z-toe.z)/CeilToInt(Vector3.Distance(toe,landing)/2.43f);
            RopeSpan(toe,landing,1.59f,2.32f,10,5*pitch);
            RopeSpan(weir+V(0,0,13),spur-V(0,0,8),1.31f,1.73f,10,8);
            var dock=V(695,low,-1145.4f);
            mass.Box(dock-Up(.41f),V(15,.82f,19),cedar);
            for(int i=0;i<52;i++)
                orn.Box(dock+V(0,.003f,.361f*i-9.2f),V(6,.015f,.353f),i%4==0?tea:tea*.86f);
            foreach(int s in sides){
                var pad=dock+V(s*4.93f,0,1);
                // The two covered galleries open both to the throat of
                // the bridge and to the terraces visible high on the rim.
                TeaLodge(pad,1,-90*s,true);
                mass.Pole(pad-Up(1),pad-V(0,11,9),.41f,.59f,cedar);
                mass.Pole(pad-Up(1),pad-Up(12),.32f,.54f,indigo);
                mass.Pole(pad+V(0,-.5f,6),pad-Up(8),.23f,.37f,cedar);
                var rail=dock+V(s*4.58f,0,9.41f);
                mass.Box(rail+Up(.55f),V(5.87f,1.1f,.15f),cedar);
                orn.Box(rail+Up(1.11f),V(5.98f,.068f,.22f),bronze);
            }
            TeaLodge(village+V(-8.3f,0,-2),1.29f,90,true);
            TeaLodge(village+V(3.45f,0,9.9f),1.51f,180,true);
            TeaLodge(weir+V(8,0,1.8f),1.26f,-90,false);
            GivingWell(weir+V(-10,0,-10),3.26f);
            GivingWell(village+V(10,0,-12),2.72f);
            RidgePine(village+V(-11,0,7),14,17);
            RidgePine(weir+V(-8,0,6),11,7);
            RidgePine(spur+V(4,0,1),12,35);
            RidgePine(spur+V(-7,0,-1),7,17);
            mass.Box(spur+V(0,.39f,5.9f),V(4,.78f,.93f),indigo);
            orn.Box(spur+V(0,.8f,5.9f),V(4.12f,.13f,.98f),tea);
            for(int i=0;i<6;i++)
            {
                var a=village+V(-5.4f+i*1.12f,0,5.03f);
                mass.surface=FinishID.Soil;
                mass.Box(a+Up(.094f),V(.94f,.19f,5.4f),cedar);
                for(int j=-5;j<=5;j++){
                    var p=a+V(.032f*Sin(j+i),.18f,j*.45f);
                    var shade=Color.Lerp(lichen,C(0xd7c151),WindRange(0,1));
                    for(int k=0;k<6;k++){
                        var d=Ring(k*1.04f);
                        var q=p+Up(.34f)+d*.18f;
                        vines.Face(p,q+Ring((k-1)*1.04f)*.095f,q+Up(.079f),q+Ring((k+1)*1.04f)*.095f,shade);
                    }
                }
            }
            GreenBank(village,17.4f,404,2); GreenBank(weir,15.42f,323,2);GreenBank(spur,10.2f,312,2);
            ThresholdGarden(village+V(0,0,-14),Vector3.forward,12.46f);
            ThresholdGarden(village+V(15,0,0),Vector3.left,13.51f);
            ThresholdGarden(weir+V(-13,0,0),Vector3.right,11.48f);
            ThresholdGarden(weir+V(0,0,-14),Vector3.forward,12.46f);
            RidgePine(weir+V(7,0,-7),13,19);
            RidgePine(village+V(-6,0,-10),11,49);
            TreeLine();
            EndShelf("Cloud acres • the two tea villages");

            // Occluding ridge above the ninth landing, and a gate of water.
            NewShelf();
            var cap=V(639,226,-1158);
            TableRock(cap,24,lichen);
            RidgePine(cap+V(-16,0,2),12,8);
            TeaLodge(cap+V(2,0,2),1.46f,-90,true);
            GivingWell(cap+V(-8,0,18),3,1);
            for(int j=0;j<13;j++)
            {
                var p=V(356+j*33.1f,IncenseHeight(356+j*33.1f)-7,-1160);
                Wisp(mist,p,Vector3.right*35,Vector3.up*14,pearl,.149f);
                foreach(int s in sides)
                    Wisp(mist,p+V(0,-7,s*32),Vector3.right*44,Up(14),snow,.228f);
            }
            for(int i=0;i<23;i++)
            {
                var p=V(WindRange(605,842),WindRange(111,153),WindRange(-1110,-980));
                Wisp(mist,p,Ring(.71f*i)*60,Up(18),snow,.19f);
            }
            EndShelf("Incense Steps • well above the ninth landing");
            MarketAscent();
            HighPasture();
            mist.Scenery("Rain shed • bank",root,VeilMaterial(0),false,false);
            drops.Scenery("Rain shed • fall",root,VeilMaterial(1),false,false);
            pools.Scenery("Rain shed • three springs",root,VeilMaterial(3),false,false);
            mass=orn=vines=mist=drops=pools=null;
        }

        // The spring, channel and fall share their actual edge vertices.
        // Generate a clipped radial fan with a chord in place of the mouth.
        // Its curved banks continue directly from the ends of the masonry;
        // the spill length follows the surveyed rock rim on each shelf.
        void GivingWell(Vector3 p,float r,int direction=-1)
        {
            var forward=Vector3.forward*direction;
            var lateral=Vector3.Cross(Vector3.up,forward);
            float run=direction>0?5.61f:p.x>750?8.11f:6.52f;
            const int steps=52;
            const float mouth=.432f;
            float span=r*Sin(mouth),join=r*Cos(mouth);
            const float level=.728f;
            var slate=C(0x607476);
            var slateEdge=C(0xc4c7ae);
            var teal=C(0x398888);
            Vector3 At(float x,float y,float z)=>p+forward*z+lateral*x+Up(y);
            void Water(Vector3 q,Color tint,float a)=>pools.Point(q,Vector3.up,tint,a);
            Vector3 Rim(int i,float extra,float y){
                float a=Lerp(mouth,PI*2-mouth,i/(float)steps);
                float b=r+extra+r*.033f*Sin(i*PI*5/steps)*Sin(i*.92f);
                return At(b*Sin(a),y,b*Cos(a));
            }
            // Bed under the water, parapet in split stone, shallow copper
            // inlay only on the end pieces where a trough was mortised in.
            mass.surface=FinishID.Stone;
            orn.surface=FinishID.Stone;
            for(int i=0;i<steps;i++){
                float top=.911f+.026f*Sin(i*2.39f);
                Vector3 a=Rim(i,0,.41f),b=Rim(i+1,0,.41f);
                Vector3 c=Rim(i,0,top),d=Rim(i+1,0,top);
                Vector3 e=Rim(i,.37f,top-.043f),f=Rim(i+1,.37f,top-.043f);
                mass.Face(a,c,d,b,slate);
                mass.Face(c,e,f,d,i%2==0?slateEdge:pearl);
                mass.Face(e,Rim(i,.61f,-.21f),Rim(i+1,.61f,-.21f),f,slate*(1+.14f*Cos(i*3.7f)));
                RoofTriangle(mass,p+Up(.41f),a,b,malachite);
                orn.Pole(c,d,.022f,.022f,slateEdge,6);
                orn.Pole(c,e,.011f,.011f,slate,5);
                orn.Pole(c-Up(.167f),d-Up(.167f),.019f,.019f,lichen,6);
                if(i<3 || i>=steps-3)orn.Pole(e,f,.032f,.032f,bronze,7);
                if(i%4==2 && i!=6 && i!=38){
                    var edge=Rim(i,.52f,.219f+.133f*Cos(i));
                    Knuckle(orn,edge,V(.64f+.16f*Sin(1.77f*i),.51f,.57f),i,slate);
                    Knuckle(orn,edge+Up(.38f),V(.49f,.112f,.513f),i,lichen);
                    MountainFlowers(edge+Up(.37f),.37f,3+i%5);
                }
                var id=pools.Point(p+Up(level),Vector3.up,teal,.82f);
                Water(Rim(i,0,level),ice,.61f);
                Water(Rim(i+1,0,level),ice,.61f);
                pools.Tri(id,id+1,id+2);
            }
            // Constrain the flow to an S-shaped stone runnel, with a
            // dressed sill at the outermost tangent, beyond the cliff.
            Vector3 Bank(int s,float t,float edge,float y){
                float u=Sin(PI*t);
                float z=Lerp(join,run,t)-edge*Sin(mouth)*.23f*u;
                float x=s*(span*(1-.41f*t-.139f*u)+edge*Cos(mouth))+.34f*u*u;
                return At(x,y-.119f*t,z+edge*Cos(mouth)*Tan(mouth)*(1-t));
            }
            // Close the fan's one remaining sector with the exact inlet chord.
            var pin=pools.Point(p+Up(level),Vector3.up,teal,.82f);
            Water(Bank(-1,0,0,level),ice,.61f);Water(Bank(1,0,0,level),ice,.61f);
            pools.Tri(pin,pin+1,pin+2);
            RoofTriangle(mass,p+Up(.41f),Bank(-1,0,0,.41f),Bank(1,0,0,.41f),malachite);
            for(int j=0;j<16;j++){
                float u=j/16f,v=(j+1)/16f;
                Color aTone=Color.Lerp(ice,aqua,u),bTone=Color.Lerp(ice,aqua,v);
                var id=pools.Point(Bank(-1,u,0,level),Vector3.up,aTone,.61f+.12f*u);
                Water(Bank(1,u,0,level),aTone,.61f+.12f*u);
                Water(Bank(1,v,0,level),bTone,.61f+.12f*v);
                Water(Bank(-1,v,0,level),bTone,.61f+.12f*v);
                pools.Quad(id,id+3,id+2,id+1);
                foreach(float bed in new[]{.41f,-.23f}){
                    var a=Bank(-1,u,0,bed);var b=Bank(1,u,0,bed);
                    var c=Bank(-1,v,0,bed);var d=Bank(1,v,0,bed);
                    if(bed>0)mass.Face(a,c,d,b,malachite);else mass.Face(a,b,d,c,slate);
                }
                foreach(int s in sides){
                    Vector3 A(float edge,float h)=>Bank(s,s>0?u:v,edge,h);
                    Vector3 B(float edge,float h)=>Bank(s,s>0?v:u,edge,h);
                    mass.Face(A(0,.41f),B(0,.41f),B(0,.91f),A(0,.91f),slate);
                    mass.Face(A(0,.91f),B(0,.91f),B(.37f,.868f),A(.37f,.868f),slateEdge);
                    mass.Face(A(.37f,.868f),B(.37f,.868f),B(.61f,-.23f),A(.61f,-.23f),slate);
                    mass.Face(A(.61f,-.23f),B(.61f,-.23f),B(0,-.23f),A(0,-.23f),slate);
                    orn.Pole(A(.37f,.868f),B(.37f,.868f),.027f,.027f,j<4?bronze:slate,7);
                    if(j%2==0)orn.Pole(A(0,.91f),A(.37f,.868f),.012f,.012f,slate,5);
                }
            }
            var lip=At(0,level-.119f,run);
            mass.Box(lip-Up(.536f),V(1.18f*span+1.15f,.62f,.061f),slate);
            foreach(int s in sides){
                var end=Bank(s,1,.18f,.667f);
                Knuckle(mass,end,V(.25f,.26f,.186f),s,slateEdge);
                Knuckle(orn,end-Up(.33f),V(.28f,.14f,.23f),s,lichen);
            }
            Channel(lip-Up(.065f),span*.59f,64,forward,false);
            // Water emerges from a gap in the layered root rock. A smaller
            // sheet falls into the reservoir, sending rings across its face.
            var source=At(-.33f,1.67f,-r*.59f);
            for(int i=-2;i<=2;i++){
                var q=At(i*.68f-.37f,1.03f,-r*.90f-.16f*Cos(i));
                Knuckle(mass,q,V(.79f,.72f+.13f*i,.96f),i,slate,.23f);
                Knuckle(orn,q+Up(.58f+.1f*i),V(.82f,.216f,.81f),i,lichen);
                MountainFlowers(q+Up(.69f+.12f*i),.41f,7);
                if(Abs(i)==1)Knuckle(mass,q+Up(.87f),V(.392f,.63f,.45f),i,slate);
            }
            for(int j=0;j<=12;j++){
                float u=j/12f;
                var q=source+forward*(.65f*u)-Up(.986f*u*u);
                drops.Point(q-lateral*.39f,V(-1,u*.82f,0),aqua,.84f);
                int id=drops.Point(q+lateral*.39f,V(1,u*.82f,0),ice,.84f);
                if(j>0)drops.Quad(id-3,id-2,id,id-1);
            }
            var foam=source+forward*.604f-Up(.923f);
            for(int j=0;j<3;j++)for(int k=0;k<32;k++){
                if((k+j)%5==2)continue;
                float a=PI*k/16f,radius=.38f+j*.259f;
                Water(foam+Ring(a)*radius,pearl,.45f);
                Water(foam+Ring(a+.197f)*radius,pearl,.61f);
                Water(foam+Ring(a+.197f)*(radius+.027f),ice,.19f);
                int id=pools.Point(foam+Ring(a)*(radius+.027f),Vector3.up,ice,.22f);
                pools.Quad(id-3,id-2,id-1,id);
            }
            orn.surface=FinishID.Oak;
        }

        // Deep eaves, recessed joinery, tea chests and a roof of broad
        // glazed pans. The open side is the local positive Z axis.
        void TeaLodge(Vector3 at,float scale,float yaw,bool upper)
        {
            Quaternion rot=Yaw(yaw);
            Vector3 T(float x,float h,float z)=>at+rot*V(x,h,z)*scale;
            void Beam(BayMesh m,Vector3 p,float x,float y,float z,Color c)=>m.Box(p,V(x,y,z)*scale,c,rot);
            mass.surface=orn.surface=FinishID.Oak;
            int floors=upper?2:1;
            Beam(mass,T(0,.037f,0),6,.074f,4.9f,tea);
            for(int i=-8;i<=8;i++)
                Beam(orn,T(.35f*i,.076f,0),.342f,.012f,4.89f,(i%3==0?tea:tea*.88f));
            for(int j=0;j<floors;j++){
                float f=j*3.19f;
                foreach(int s in sides)
                {
                    for(int t=-1;t<=1;t++)
                    {
                        var post=T(2.82f*s,f,t*2.19f);
                        Beam(mass,post+Up(1.58f*scale),.23f,3.16f,.23f,cedar);
                        for(int k=0;k<3;k++)
                            Beam(orn,post+Up((2.7f+k*.136f)*scale),.4f+k*.25f,.145f,.39f+k*.25f,k==1?cherry:indigo);
                        Beam(orn,post+Up(.29f*scale),.28f,.51f,.28f,indigo);
                        Beam(orn,post+Up(.551f*scale),.297f,.054f,.297f,bronze);
                        if(t==1)continue;
                        Beam(mass,T(2.83f*s,f+.66f,2.2f*t+1.1f),.18f,1.32f,2.1f,tea);
                        Beam(orn,T(2.83f*s,f+2.9f,2.2f*t+1.1f),.19f,.54f,2.1f,cherry);
                        for(int k=0;k<8;k++)
                            Beam(orn,T(2.83f*s,f+1.98f,2.2f*t+.18f+.267f*k),.08f,1.34f,.054f,indigo);
                    }
                    Beam(orn,T(2.81f*s,f+1.21f,0),.36f,.1f,4.33f,cedar);
                    var p=T(s*2.63f,f+2.89f,2.43f);
                    orn.Pole(p,p-Up(.99f*scale),.014f,.015f,bronze,6);
                    orn.surface=FinishID.Glow;
                    orn.Oval(p-Up(.49f*scale),V(.171f,.26f,.171f)*scale,C(0xffb850),12,7);
                    orn.surface=FinishID.Oak;
                    for(int i=-1;i<=1;i++)orn.Pole(p-Up((.515f+i*.176f)*scale),p-Up((.484f+i*.176f)*scale),.18f*scale,.18f*scale,cherry,12);
                    if(j>0){
                        if(s>0)Beam(mass,T(0,f,0),6,.16f,5.72f,cedar);
                        if(s>0)Beam(mass,T(0,f+.58f,2.71f),6,1.08f,.11f,tea);
                        for(int k=0;k<14;k++)
                            Beam(orn,T(s*(k+.54f)*.208f,f+.58f,2.81f),.072f,1.08f,.11f,indigo);
                        if(s>0)Beam(orn,T(0,f+1.14f,2.71f),6.1f,.106f,.26f,bronze);
                    }
                }
                Beam(mass,T(0,f+1.51f,-2.29f),5.91f,3.09f,.18f,vellum);
                for(int k=-3;k<=3;k++)
                    Beam(orn,T(k*.83f,f+1.54f,-2.15f),.051f,3.12f,.11f,cedar);
                Beam(mass,T(0,f+3.1f,2.25f),6.4f,.24f,.33f,cedar);
                Beam(orn,T(0,f+1.16f,-2.43f),6,.135f,.149f,cherry);
                Beam(orn,T(0,f+2.84f,-2.43f),6,.163f,.173f,cherry);
                for(int k=-3;k<=3;k++){
                    float centre=k*.847f;
                    Beam(orn,T(centre,f+1.56f,-2.419f),.106f,3.13f,.139f,cedar);
                    if(Abs(k)>2)continue;
                    Beam(orn,T(centre+.416f,f+1.91f,-2.409f),.696f,1.35f,.053f,indigo);
                    for(int l=0;l<4;l++)Beam(orn,T(centre+.139f+.185f*l,f+1.91f,-2.449f),.045f,1.35f,.062f,tea);
                    Beam(orn,T(centre+.416f,f+2.26f,-2.47f),.701f,.069f,.083f,bronze);
                }
            }
            float level=floors*3.19f;
            mass.surface=orn.surface=FinishID.Slate;
            foreach(int s in sides){
                Vector3 Tile(float u,float v)=>T(u*3.67f,level+.13f+1.56f*v*v+.47f*u*u*u*u*(1-v),s*3.22f*(1-v));
                for(int i=0;i<27;i++)
                {
                    float x=2*i/27f-1;
                    for(int j=0;j<4;j++){
                        var a=Tile(x,j*.25f);var b=Tile(x,(j+1)*.25f);
                        var c=Tile(x+2f/27,(j+1)*.25f);var d=Tile(x+2f/27,j*.25f);
                        if(s>0)mass.Face(a,d,c,b,indigo);else mass.Face(a,b,c,d,indigo);
                        orn.Pole(a,b,.047f*scale,.047f*scale,malachite,5);
                        if(j==0){
                            orn.Box((a+d)*.5f-Up(.09f*scale),V(.286f,.22f,.142f)*scale,cedar,rot);
                            orn.Pole(a,d,.066f*scale,.066f*scale,bronze,6);
                        }
                    }
                }
                var p=T(s*3.67f,level+1.71f,0);
                orn.Pole(p,p+rot*V(s*.26f,.64f,0)*scale,.19f,.028f,gold,9);
            }
            orn.Pole(T(-3.67f,level+1.71f,0),T(3.67f,level+1.71f,0),.105f*scale,.105f*scale,bronze,8);
            mass.surface=orn.surface=FinishID.Oak;
            Beam(mass,T(.27f,.51f,-1.27f),4,.84f,1.14f,cedar);
            Beam(orn,T(.27f,.98f,-1.27f),4.14f,.14f,1.21f,tea);
            for(int j=-2;j<=2;j++){
                float x=.65f*j;
                Beam(orn,T(.27f+x,.54f,-.68f),.63f,.63f,.06f,tea);
                Beam(orn,T(.27f+x,.7f,-.64f),.23f,.11f,.04f,bronze);
                var t=T(.29f+x,1.05f,-1.4f);
                float h=(.16f+.24f*(j%2==0?1:.3f))*scale;
                orn.surface=FinishID.Porcelain;
                orn.Pole(t,t+Up(.71f*h),.143f*scale,.216f*scale,j%2==0?malachite:moon,14);
                orn.Pole(t+Up(.71f*h),t+Up(h),.216f*scale,.14f*scale,j%2==0?malachite:moon,14);
                orn.Pole(t+Up(h),t+Up(h+.04f),.157f*scale,.145f*scale,bronze,14);
            }
            orn.surface=FinishID.Oak;
            GreenBank(T(-3.18f,0,0),.7f,28);
        }
    }
}
