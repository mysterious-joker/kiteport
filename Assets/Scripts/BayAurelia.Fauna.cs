using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    public void PetMarmalade()=>aurelia.PetCat();

    sealed partial class BellTown
    {
        Transform tailTip, muzzle, eyes;
        readonly Transform[] beaks=new Transform[6],ripples=new Transform[6];
        readonly Transform[] ears=new Transform[2];
        float affection;
        public void PetCat()=>affection=2.7f;

        Transform HomeCat()
        {
            var catBody=new BayMesh();var head=new BayMesh();var pupils=new BayMesh();
            Color amber=C(0xe88737), apricot=C(0xffb867), russet=C(0x9e4822),cream=C(0xffecd4);
            // Resting hind legs take the weight. The two white front mitts
            // point down the street, close together and slightly splayed.
            catBody.Oval(V(0,.189f,-.072f),V(.149f,.168f,.207f),amber,13,8);
            catBody.Pole(V(0,.172f,-.084f),V(0,.384f,.081f),.144f,.093f,amber,12,apricot);
            catBody.Oval(V(0,.277f,.097f),V(.093f,.141f,.084f),cream,11,6);
            // Felt ribbon, brass pendant and white bib. The tag faces out from the neckline.
            catBody.Pole(V(0,.318f,.054f),V(0,.348f,.069f),.133f,.128f,jade,18);
            catBody.Oval(V(0,.296f,.186f),V(.027f,.029f,.015f),brass,13,8);
            catBody.Oval(V(0,.296f,.198f),V(.012f,.012f,.006f),ink,10,6);
            var pinnae=new[]{new BayMesh(),new BayMesh()};
            foreach(int s in signs)
            {
                catBody.Oval(V(.103f*s,.136f,-.123f),V(.089f,.122f,.139f),amber,9,6);
                catBody.Oval(V(.124f*s,.043f,-.043f),V(.062f,.036f,.107f),apricot,9,5);
                catBody.Pole(V(.052f*s,.028f,.108f),V(.077f*s,.289f,.091f),.029f,.051f,apricot);
                catBody.Oval(V(.054f*s,.035f,.133f),V(.04f,.032f,.062f),cream);
                foreach(float h in new[]{.168f,.211f})
                    catBody.Pole(V(.069f*s,h,.101f),V(.069f*s,h+.017f,.101f),.042f,.039f,russet);
                for(int k=-1;k<=1;k++)catBody.Oval(V(.055f*s+.02f*k,.025f,.174f),V(.015f,.024f,.025f),cream,8,5);
                var ear=pinnae[s>0?1:0];
                var tip=V(s*.048f,.104f,-.011f);
                for(int j=-4;j<4;j++)
                {
                    Vector3 Cup(int k)=>V(s*.013f*k,.015f-.003f*k*k,.018f+.0017f*k*k);
                    var a=Cup(j);var b=Cup(j+1);
                    ear.Face(a,b,tip,tip,j is -4 or 3?apricot:C(0xca7669));
                    ear.Face(a-Vector3.forward*.047f,b-Vector3.forward*.047f,b,a,amber);
                    ear.Face(a-Vector3.forward*.047f,b-Vector3.forward*.047f,tip,tip,amber);
                }
                foreach(int k in new[]{-4,4})
                    ear.Pole(V(.013f*k*s,-.012f,.045f),tip,.014f,.004f,apricot);
                for(int j=0;j<3;j++)
                {
                    var a=V(s*.111f,.004f-j*.017f,.028f);
                    head.Pole(a,a+V(.035f*s,-.027f,-.044f),.023f,.001f,j%2==0?apricot:amber,7);
                }
                head.Oval(V(.031f*s,-.037f,.106f),V(.041f,.03f,.039f),cream,12,7);
                var eye=V(.053f*s,.011f,.1f);
                pupils.Oval(eye,V(.026f,.022f,.013f),ink);
                pupils.Oval(eye+V(0,0,.007f),V(.022f,.019f,.012f),C(0xb2b855));
                pupils.Oval(eye+V(0,0,.015f),V(.008f,.016f,.008f),dark);
                pupils.Oval(eye+V(.005f,.008f,.023f),Vector3.one*.0046f,cream,6,3);
                for(int k=0;k<3;k++)
                {
                    var whisker=V(.056f*s,-.03f-.009f*k,.13f);
                    head.Pole(whisker,whisker+V(.117f*s,.027f-.028f*k,.011f),.0024f,.0007f,cream,5);
                    head.Pole(V(.027f*k*s,.103f,.002f),V(.016f*k*s,.051f,.1f),.009f,.004f,russet,6);
                }
            }
            head.Oval(Vector3.zero,V(.125f,.112f,.116f),amber,17,11);
            head.Oval(V(0,-.023f,.139f),V(.018f,.011f,.011f),C(0x86443c));
            var baseT=catBody.Finish("Marmalade",town,paint);
            LivingBody.Attach(baseT,V(0,.29f,0),.177f,.556f,1);
            muzzle=head.Finish("Marmalade • ears",baseT,paint);
            muzzle.localPosition=V(0,.434f,.116f);
            for(int i=0;i<2;i++)
            {
                ears[i]=pinnae[i].Finish("Listening",muzzle,paint);
                ears[i].localPosition=V((i==0?-.067f:.067f),.072f,-.009f);
            }
            eyes=pupils.Finish("Watchful",muzzle,paint);
            var tail=new BayMesh();
            for(int k=0;k<15;k++)
            {
                Vector3 Tip(float a)=>V(-.31f*Sin(a*2),.011f+.17f*a*a*a,.27f*(1-Cos(2.7f*a)));
                tail.Pole(Tip(k/15f),Tip((k+1)/15f),.041f-.009f*k/15,.041f-.009f*(k+1)/15,k>12?cream:k%3==0?russet:amber,9);
            }
            tailTip=tail.Finish("A striped question",baseT,paint);
            tailTip.localPosition=V(0,.047f,-.21f);
            baseT.localScale=Vector3.one*1.23f;
            return baseT;
        }

        void CatTick(float t,Vector3 observer,float dt)
        {
            // Match the shopfront paving, not the lower terrain under it.
            cat.position=AureliaCat-Up(.017f);
            cat.rotation=Yaw(126);
            affection=Max(0,affection-dt);
            float pet=SmoothStep(0,1,Clamp01(Min(2.7f-affection,affection)*3.3f));
            var d=cat.InverseTransformPoint(observer);
            float look=1-SmoothStep(0,1,InverseLerp(1.5f,4,d.magnitude));
            float aim=Clamp(Atan2(d.x,d.z)*Rad2Deg,-49,49);
            tailTip.localRotation=Quaternion.Euler(-4*pet,10*Sin(2.34f*t),-4*pet);
            var turn=Quaternion.Euler(4*Sin(1.88f*t)-23*look-16*pet,
                Lerp(16*Sin(1.03f*t),aim,look),6*Cos(.74f*t)+18*pet*Sin(t*4));
            muzzle.localRotation=Quaternion.Slerp(muzzle.localRotation,turn,dt==0?1:1-Exp(-8*dt));
            muzzle.localPosition=V(.017f*pet*Sin(t*4),.434f+.004f*Sin(3.82f*t)+pet*.011f,.116f);
            for(int i=0;i<2;i++)
            {
                float twitch=Pow(Max(0,Sin(t*1.41f+3*i)),47)*Sin(t*28);
                ears[i].localRotation=Quaternion.Euler(-6+15*twitch+pet*15,11*twitch,signs[i]*(9*twitch-pet*22));
            }
            float shut=Max(.04f,1-Pow(Max(0,Cos(1.45f*t)),305));
            eyes.localScale=V(1,Lerp(shut,.067f,pet),1);
        }

        Transform Mallard(int i)
        {
            var m=new BayMesh();var face=new BayMesh();
            bool hen=i==1,young=i>=2;
            Color head=i==0?C(0x0b6246):hen?C(0x915d3d):C(0xe5bb65);
            m.Oval(V(0,.115f,0),V(.189f,.169f,.356f),i==0?C(0x86503c):head,13,8);
            m.Oval(V(0,.128f,-.074f),V(.19f,.166f,.312f),hen?cider:young?brass:C(0xc6bfb3));
            m.Pole(V(0,.128f,-.24f),V(0,.257f,-.426f),.122f,.018f,hen?head:oak,8);
            m.Pole(V(0,.187f,.185f),V(0,.313f,.224f),.098f,.083f,head,9);
            if(i==0)m.Pole(V(0,.208f,.197f),V(0,.244f,.21f),.105f,.099f,bone);
            foreach(int s in signs)
            {
                m.Oval(V(.146f*s,.137f,-.061f),V(.068f,.11f,.24f),hen?oak:young?head:C(0xb6a592));
                if(!young)m.Oval(V(.189f*s,.136f,-.13f),V(.026f,.043f,.132f),azur);
                var eye=V(.096f*s,.009f,.017f);
                face.Oval(eye,Vector3.one*.017f,dark);
                face.Oval(eye+V(.014f*s,.006f,.004f),Vector3.one*.0046f,glow,6,4);
                if(young)face.Pole(eye-V(0,0,.004f),V(.067f*s,-.012f,-.077f),.012f,.007f,oak,7);
                face.Oval(V(.03f*s,-.013f,.169f),V(.007f,.004f,.013f),oak,8,5);
                if(!young)
                    for(int j=0;j<6;j++)
                    {
                        var root=V(.169f*s,.218f,.034f-.041f*j);
                        m.Pole(root,root+V(.016f*s,-.079f,-.168f),.024f,.003f,
                            Color.Lerp(hen?oak:ink,bone,.25f+.074f*j),7);
                    }
            }
            face.Oval(Vector3.zero,V(.107f,.111f,.119f),head,14,8);
            face.Oval(V(0,-.033f,.138f),V(.066f,.027f,.108f),C(0xf7a31b));
            face.Oval(V(0,-.045f,.147f),V(.063f,.017f,.094f),C(0xe86d18));
            face.Oval(V(0,-.043f,.231f),V(.029f,.014f,.016f),oak);
            var ring=new BayMesh();
            for(int j=0;j<2;j++)
            for(int k=-8;k<8;k++)
            {
                Vector3 Curve(int n)=>V(Sin(.18f*n)*(.29f+j*.14f),0,Cos(.18f*n)*.42f-.15f*j);
                ring.Pole(Curve(k),Curve(k+1),.005f,.005f,C(0xa3dce1),4);
            }
            ripples[i]=ring.Finish("Feather wake",town,paint,false,false);
            var body=m.Finish("Lake duck",town,paint);
            LivingBody.Attach(body,V(0,.115f,0),.165f,.671f,2,true,true);
            beaks[i]=face.Finish("Dabbling",body,paint);
            beaks[i].localPosition=V(0,.348f,.233f);
            if(young)body.localScale=Vector3.one*.55f;
            return body;
        }

        void DuckTick(int i,float t)
        {
            // Travel in single file past the tip of the pier. All six birds
            // stay inside the lake, with the water crossing each breast.
            bool young=i>=2;
            float a=t*.155f-.31f*i;
            var p=V(-80+5.84f*Sin(a),0,-342+4.12f*Cos(a));
            var q=Quaternion.LookRotation(V(5.84f*Cos(a),0,-4.12f*Sin(a)));
            float feed=Pow(Max(0,Sin(.83f*t+1.76f*i)),10);
            var pos=p+Up((.011f*Sin(t*2.1f-i)-.012f)*(young?.55f:1));
            ducks[i].SetPositionAndRotation(pos,q*Quaternion.Euler(22*feed,0,3*Sin(t*1.4f+i)));
            beaks[i].localRotation=Quaternion.Euler(45*feed,19*Cos(t+i),0);
            beaks[i].localPosition=V(0,.348f-.115f*feed,.233f+.07f*feed);
            ripples[i].SetPositionAndRotation(p+Up(.012f),q);
            ripples[i].localScale=Vector3.one*((young?.57f:1)*(.93f+.06f*Sin(t*4-i)));
        }
    }
}
