using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        Transform tailTip, muzzle, eyes;
        readonly Transform[] beaks=new Transform[6];

        Transform HomeCat()
        {
            var catBody=new BayMesh();var head=new BayMesh();var pupils=new BayMesh();
            Color amber=C(0xe88737), apricot=C(0xffb867), russet=C(0x9e4822),cream=C(0xffecd4);
            // Resting hind legs take the weight. The two white front mitts
            // point down the street, close together and slightly splayed.
            catBody.Oval(V(0,.189f,-.072f),V(.149f,.168f,.207f),amber,13,8);
            catBody.Pole(V(0,.172f,-.084f),V(0,.384f,.081f),.144f,.093f,amber,12,apricot);
            catBody.Oval(V(0,.277f,.097f),V(.093f,.141f,.084f),cream,11,6);
            foreach(int s in signs)
            {
                catBody.Oval(V(.103f*s,.136f,-.123f),V(.089f,.122f,.139f),amber,9,6);
                catBody.Oval(V(.124f*s,.043f,-.043f),V(.062f,.036f,.107f),apricot,9,5);
                catBody.Pole(V(.052f*s,.028f,.108f),V(.077f*s,.289f,.091f),.029f,.051f,apricot);
                catBody.Oval(V(.054f*s,.035f,.133f),V(.04f,.032f,.062f),cream);
                foreach(float h in new[]{.168f,.211f})
                    catBody.Pole(V(.069f*s,h,.101f),V(.069f*s,h+.017f,.101f),.042f,.039f,russet);
                var ear=V(s*.068f,.077f,-.031f);
                head.Pole(ear,ear+V(s*.036f,.105f,-.02f),.054f,.006f,amber,6);
                head.Face(ear+V(.037f,.006f,.043f),ear-V(.037f,-.006f,-.043f),
                    ear+V(s*.033f,.089f,0),ear+V(s*.033f,.089f,0),C(0xea9a84));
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
            muzzle=head.Finish("Marmalade • ears",baseT,paint);
            muzzle.localPosition=V(0,.434f,.116f);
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

        void CatTick(float t)
        {
            tailTip.localRotation=Yaw(7*Sin(2.34f*t));
            muzzle.localRotation=Quaternion.Euler(4*Sin(1.88f*t),11*Sin(1.03f*t),6*Cos(.74f*t));
            eyes.localScale=V(1,Max(.04f,1-Pow(Max(0,Cos(1.45f*t)),305)),1);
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
                face.Oval(V(.096f*s,.009f,.017f),Vector3.one*.017f,dark);
            }
            face.Oval(Vector3.zero,V(.107f,.111f,.119f),head,14,8);
            face.Oval(V(0,-.033f,.138f),V(.066f,.027f,.108f),C(0xf7a31b));
            var body=m.Finish("Lake duck",town,paint);
            beaks[i]=face.Finish("Dabbling",body,paint);
            beaks[i].localPosition=V(0,.348f,.233f);
            if(young)body.localScale=Vector3.one*.55f;
            return body;
        }

        void DuckTick(int i,float t)=>
            beaks[i].localRotation=Quaternion.Euler(48*Pow(Max(0,Sin(.83f*t+i)),8),12*Cos(t+i),0);
    }
}
