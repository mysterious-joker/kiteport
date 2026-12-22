using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        Transform basket, counter, rope, weightCord, spindle;
        readonly Vector3 crane=V(217.55f,20.73f,-437.94f);
        void Rod(BayMesh m,Vector3 a,Vector3 b,float diameter,Color tone)
        {
            m.Box((a+b)*.5f,V(diameter,diameter,Vector3.Distance(a,b)+.022f),tone,Quaternion.LookRotation(b-a));
        }
        void Rail(Vector3 a,Vector3 b,bool solid=true)
        {
            frame.surface=FinishID.Oak;
            var d=b-a;
            float run=Vector3.Scale(d,V(1,0,1)).magnitude;
            var q=Quaternion.LookRotation(d);
            if(solid)Solid((a+b)*.5f+Up(.49f),V(.109f,1.09f,d.magnitude),q);
            Rod(frame,a+Up(1),b+Up(1),.115f,oak);
            Rod(frame,a+Up(.26f),b+Up(.26f),.078f,timber);
            int count=CeilToInt(run/1.7f);
            for(int j=0;j<=count;j++)
            {
                var v=a+d*(j/(float)count);
                frame.Box(v+Up(.45f),V(.138f,1.32f,.138f),timber);
                frame.Pole(v+Up(1.08f),v+Up(1.19f),.122f,.02f,brass,6);
                if(j==count)break;
                foreach(int s in sides)Rod(close,v+Up(.62f-.28f*s),v+Up(.62f+.28f*s)+d/count,.042f,oak);
            }
        }
        void Deck(float x,float y,float z,float w,float l)
        {
            frame.surface=FinishID.Oak;
            Solid(V(x,y-.165f,z),V(w,.33f,l));
            frame.Box(V(x,y-.214f,z),V(w,.244f,l),timber);
            int n=CeilToInt(w/.34f);
            for(int k=0;k<n;k++)
            {
                var p=V(x+w*((k+.5f)/n-.5f),y-.052f,z);
                frame.Box(p,V(w/n-.007f,.104f,l),oak*Pick(.89f,1.12f));
                for(int j=-1;j<=1;j+=2)close.Oval(p+V(0,.046f,(l*.5f-.14f)*j),V(.018f,.012f,.018f),iron,6,3);
            }
        }
        void Steps(int side)
        {
            float x=222+12*side;
            var a=V(x,7,-409);var b=V(x,17,-434);
            Vector3 d=b-a;
            var q=Quaternion.LookRotation(d);
            Solid((a+b)*.5f+q*V(0,-.118f,0),V(3.5f,.295f,d.magnitude+.02f),q);
            frame.surface=FinishID.Oak;
            for(int n=0;n<60;n++)
            {
                var at=a+d*((n+.5f)/60f);
                frame.Box(at-Up(.064f),V(3.5f,.229f,.423f),oak*Pick(.93f,1.11f));
                close.Box(at+V(0,.02f,.212f),V(3.51f,.041f,.033f),timber);
                foreach(int s in sides)close.Oval(at+V(1.27f*s,.046f,.084f),V(.024f,.01f,.024f),iron,6,3);
            }
            foreach(int s in sides)
            {
                var dx=Vector3.right*(s*1.46f);
                Rod(frame,a+dx-Up(.28f),b+dx-Up(.28f),.256f,timber);
                Rail(a+dx,b+dx);
            }
            for(int n=0;n<5;n++)
            {
                var v=b-d*(n*.185f);
                var p=V(x-side,6.76f,v.z);
                frame.Pole(p,v-Up(.4f),.284f,.196f,timber);
                frame.Pole(v-Up(1.36f),v+V(-2*side,-.42f,0),.157f,.125f,oak);
                Solid(p+Up((v.y-7)*.5f),V(.35f,v.y-7,.35f));
            }
        }
        void Window(Vector3 p,float r,Quaternion q)
        {
            var n=q*Vector3.forward;
            frame.Pole(p-n*.05f,p+n*.18f,r,r,timber,24);
            frame.Pole(p+n*.18f,p+n*.22f,r*.88f,r*.88f,brass,24);
            frame.surface=FinishID.Glow;
            frame.Pole(p+n*.22f,p+n*.23f,r*.8f,r*.8f,C(0xffba59),24);
            frame.surface=FinishID.Oak;
            for(int i=0;i<6;i++)
            {
                Vector3 P(float k)=>p+n*.253f+q*V(r*.78f*Sin(k*PI/3),r*.78f*Cos(k*PI/3),0);
                close.Pole(P(i),p+n*.253f,.034f,.025f,oak,6);
                close.Pole(P(i),P(i+1),.036f,.036f,timber,7);
            }
            close.Oval(p+n*.253f,Vector3.one*(r*.113f),brass);
        }
        void Lantern(Vector3 p)
        {
            close.surface=FinishID.Brass;
            close.Pole(p,p+Up(.15f),.12f,.17f,brass,8);
            close.Pole(p+Up(.14f),p+Up(.48f),.132f,.147f,straw,8);
            close.Pole(p+Up(.49f),p+Up(.68f),.235f,.027f,timber,8);
            shine.Pole(p+Up(.14f),p+Up(.49f),.137f,.149f,C(0xffcc56),8);
            for(int j=0;j<4;j++)close.Pole(p+Ring(PI*.5f*j)*.137f+Up(.14f),p+Ring(PI*.5f*j)*.145f+Up(.5f),.012f,.012f,brass,5);
            close.surface=FinishID.Oak;
        }
        void Lodge(Vector3 p,Quaternion turn,bool mossy)
        {
            Vector3 At(float x,float y,float z)=>p+turn*V(x,y,z);
            void Wall(float x,float y,float z,float w,float h,float l)
            {
                frame.Box(At(x,y,z),V(w,h,l),cream,turn);
                Solid(At(x,y,z),V(w,h,l),turn);
            }
            frame.surface=FinishID.Plaster;
            Wall(0,1.53f,2,6.11f,3.06f,.27f);
            Wall(0,2.78f,-2,2.18f,.61f,.27f);
            foreach(int s in sides)
            {
                Wall(2.07f*s,1.53f,-2,1.98f,3.06f,.28f);
                Wall(3*s,1.53f,0,.26f,3.06f,4);
            }
            frame.surface=FinishID.Oak;
            foreach(int s in sides)
            {
                Window(At(2.05f*s,1.46f,-2.12f),.665f,turn*Yaw(180));
                Window(At(3.12f*s,1.6f,0),.73f,turn*Yaw(90*s));
                for(int i=-1;i<=1;i+=2)frame.Box(At(3*s,1.46f,2*i),V(.254f,3.29f,.31f),timber,turn);
                frame.Box(At(s*1.07f,1.26f,-2),V(.22f,2.58f,.41f),timber,turn);
                Rod(frame,At(s*1.07f,1.78f,-2.16f),At(.58f*s,2.49f,-2.16f),.144f,oak);
                for(int i=0;i<5;i++)
                {
                    close.surface=FinishID.Stone;
                    close.Box(At(s*3,.16f,-1.7f+.84f*i),V(.49f,.34f,.81f),rock*Pick(.87f,1.3f),turn);
                }
                close.surface=FinishID.Oak;
                close.Box(At(1.53f*s,.34f,.45f),V(.92f,.12f,1.82f),oak,turn);
                close.Box(At(1.53f*s,.13f,.45f),V(.76f,.31f,1.66f),timber,turn);
                Solid(At(1.53f*s,.24f,.45f),V(.88f,.45f,1.79f),turn);
                close.surface=FinishID.Linen;
                close.Oval(At(1.53f*s,.49f,.48f),V(.46f,.143f,.55f),mossy?jade:straw,13,8,.022f);
                Lantern(At(2.45f*s,.05f,1.4f));
            }
            frame.Box(At(0,2.56f,-2.18f),V(2.54f,.19f,.261f),timber,turn);
            // Closed gable caps and bell-curved rafters with layered verge stones.
            var roof=new BayMesh{surface=FinishID.Slate};
            for(int j=0;j<10;j++)
            {
                float u=j/10f;
                Vector3 Edge(int s,float t,float z)=>At((3.78f-3.78f*t)*s,2.64f+3.43f*t*t+.21f*Sin(t*PI),z);
                foreach(int s in sides)
                {
                    var a=Edge(s,u,-2.8f);var b=Edge(s,u+.1f,-2.8f);
                    var c=Edge(s,u+.1f,2.8f);var d=Edge(s,u,2.8f);
                    roof.Face(a,b,c,d,timber);
                    Rod(roof,a,b,.18f,oak);Rod(roof,c,d,.18f,oak);
                    var high=(a+b)*.5f;
                    int n=j%2==0?11:12;
                    for(int k=0;k<n;k++)
                    {
                        var centre=high+turn*V(0,.107f,5.6f*(k+.5f)/n);
                        var rot=Quaternion.LookRotation(turn*Vector3.forward,(turn*V(s*(b.y-a.y),.378f,0)).normalized);
                        roof.Box(centre,V((b-a).magnitude+.08f,.14f,5.6f/n-.009f),
                            (mossy?C(0x71823e):C(0xbf5e2f))*Pick(.86f,1.17f),rot);
                        if(mossy && k%3==j%3)BellTown.Spray(close,centre+Up(.098f),.29f,leaf,j+k,7);
                    }
                }
                foreach(int sign in sides)
                {
                    var e=Edge(1,u,sign*2);var f=Edge(1,u+.1f,sign*2);
                    roof.Face(e,Edge(-1,u,sign*2),Edge(-1,u+.1f,sign*2),f,cream);
                }
            }
            Batch(roof,"Split shingles • moss and terracotta",surface,true,true,true);
            Window(At(0,4,-2),.566f,turn*Yaw(180));
            // The firebox opens onto the main room and meets the chimney.
            frame.surface=FinishID.Stone;
            frame.Box(At(0,3.26f,1.62f),V(1.33f,6.52f,.73f),rock,turn);
            Solid(At(0,2.6f,1.41f),V(1.67f,5.28f,1.28f),turn);
            for(int k=0;k<6;k++)
            {
                close.Box(At(0,6.51f-.19f*k,1.62f),V(k==0?1.58f:1.36f,.17f,k==0?.938f:.77f),k%2==0?oak:timber,turn);
                foreach(int s in sides)frame.Box(At(.69f*s,.117f+.211f*k,1.08f),V(.286f,.207f,.61f),k%2==0?rock:rock*1.09f,turn);
            }
            frame.Box(At(0,.66f,1.23f),V(1.23f,1.32f,.08f),iron,turn);
            frame.Box(At(0,1.29f,1.03f),V(1.99f,.19f,.87f),oak,turn);
            for(int k=0;k<5;k++)
            {
                var log=At(0,.09f+.085f*k,.987f);
                close.Pole(log-turn*V(.392f,0,.11f),log+turn*V(.392f,0,.11f),.072f,.073f,iron,9,timber);
                shine.Pole(log,log+V(.11f*Sin(k*4),.416f,.02f),.149f,.008f,C(0xff8324),7);
            }
            Cloth(At(0,6.31f,1.62f),At(.82f,9,1.62f),turn*V(1.2f,0,0),cream,2);
        }
        void Stall(Vector3 p)
        {
            frame.surface=FinishID.Oak;
            foreach(int s in sides)
            {
                var q=p+V(1.6f*s,0,0);
                frame.Pole(q,q+Up(3.35f),.092f,.07f,oak,8);
                frame.Pole(q+V(0,0,-2.77f),q+V(0,2.46f,-2.77f),.072f,.05f,timber);
                Solid(q+V(0,1.2f,-2.77f),V(.126f,2.4f,.126f));
                Rod(frame,q+Up(3),q+V(0,2.32f,-2.77f),.119f,oak);
                Lantern(q+V(0,.83f,-2.41f));
            }
            frame.Box(p+V(0,.414f,-2),V(3.48f,.828f,1.13f),timber);
            Solid(p+V(0,.45f,-2),V(3.48f,.9f,1.13f));
            for(int i=0;i<11;i++){
                float x=i*.308f-1.69f;
                var tint=i%2==0?straw:cream;
                frame.surface=FinishID.Linen;
                Vector3 Fold(float a,float b)=>p+V(a,3.14f-.78f*b-.22f*Sin(PI*b)+.078f*Sin(10*a),-2.94f*b);
                for(int k=0;k<7;k++)
                {
                    var a=Fold(x,k/7f);var b=Fold(x+.308f,k/7f);
                    frame.Face(a,b,Fold(x+.308f,(k+1)/7f),Fold(x,(k+1)/7f),tint);
                }
                var end=Fold(x+.154f,1);
                frame.Oval(end-Up(.064f),V(.161f,.192f,.037f),tint,9,5);
                close.Box(p+V(x+.154f,.44f,-2.59f),V(.29f,.79f,.085f),oak*Pick(.88f,1.09f));
            }
            for(int i=0;i<4;i++)
            {
                var q=p+V(-1.18f+.79f*i,.86f,-2.04f);
                close.Box(q,V(.74f,.16f,.89f),oak);
                for(int k=0;k<18;k++)
                {
                    var fruit=q+V((k%4-1.5f)*.147f,k<16?.117f:.248f,(k/4%4-1.5f)*.165f);
                    close.Oval(fruit,V(.089f,.115f,.091f),C((new[]{0xd84624,0xe1ad32,0x89a425,0x643564})[i])*Pick(.81f,1.13f),8,5,.047f);
                    close.Pole(fruit+Up(.09f),fruit+V(.034f,.146f,0),.009f,.006f,timber,4);
                }
            }
        }
        void Crane()
        {
            var p=crane;
            frame.surface=FinishID.Oak;
            foreach(int s in sides)
            {
                var beam=p+V(.41f*s,0,0);
                Rod(frame,beam,beam+V(0,0,2.87f),.192f,oak);
                Rod(frame,beam+V(0,-3.88f,1.64f),beam+V(0,0,1.64f),.19f,timber);
                Rod(frame,beam+V(0,-1.44f,1.64f),beam+V(0,0,-.1f),.176f,timber);
            }
            var drum=new BayMesh();
            drum.Pole(V(-.47f,0,0),V(.47f,0,0),.28f,.28f,oak,17);
            for(int i=0;i<8;i++)drum.Pole(Ring(i*PI/4)*.31f,Vector3.zero,.033f,.033f,brass,6);
            spindle=Batch(drum,"Pulley",surface);spindle.position=p;
            var carton=new BayMesh{surface=FinishID.Oak};
            for(int i=0;i<14;i++)
            {
                carton.Pole(Up(.042f*i),Up(.042f*i+.039f),.39f+.01f*i,.391f+.01f*i,i%2==0?straw:oak,17);
                var d=Ring(i*PI/7);
                carton.Pole(d*.386f,d*.536f+Up(.61f),.019f,.019f,timber,5);
                if(i%3==0)carton.Pole(d*.46f+Up(.58f),Up(1.32f),.021f,.021f,timber,5);
                carton.Oval(d*.314f+Up(.57f),V(.15f,.141f,.14f),i%2==0?C(0xd86529):straw);
            }
            basket=Batch(carton,"For the terrace",surface);
            var ball=new BayMesh();
            ball.Pole(Vector3.zero,Up(.58f),.19f,.19f,iron,9,brass);
            counter=Batch(ball,"Counterweight",surface);
            var cord=new BayMesh();cord.Pole(Vector3.zero,Up(1),.023f,.023f,timber,7);
            rope=Batch(cord,"Lifting cord",surface);
            weightCord=Object.Instantiate(rope,root);
        }
        void Lift(float t)
        {
            Handovers(t);
            float run=10*SmoothStep(0,1,Clamp01(.5f+.67f*Sin(t*.42f)));
            basket.position=V(crane.x,7.14f+run,crane.z-.28f);
            counter.position=V(crane.x,17.14f-run,crane.z+.28f);
            spindle.localRotation=Quaternion.Euler(run*203,0,0);
            rope.position=basket.position+Up(1.27f);
            rope.localScale=V(1,crane.y-rope.position.y,1);
            weightCord.position=counter.position+Up(.56f);
            weightCord.localScale=V(1,crane.y-weightCord.position.y,1);
        }
    }
}
