using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        // The same round attic vent fronts every workshop. Fretted silhouettes
        // distinguish the trades for walkers coming from the other end of town.
        static void MakersMark(BayMesh b,Vector3 vent,float radius,Shop shop)
        {
            var old=b.surface;
            b.surface=FinishID.Brass;
            var p=vent-V(0,0,.112f);
            var gold=C(0xe6b569);
            Vector3 M(float x,float y)=>p+V(x*radius,y*radius,0);
            void Stem(float x,float y,float u,float v,float r=.034f)
                =>b.Pole(M(x,y),M(u,v),r*radius,r*radius,gold,6);
            void Disk(float x,float y,float r,Color c)
                =>b.Pole(M(x,y),M(x,y)-V(0,0,.045f),r*radius,r*radius,c,12);
            switch(shop){
                case Shop.Bread:
                    foreach(int s in signs){
                        Stem(.064f*s,-.571f,.267f*s,.309f);
                        for(int k=0;k<4;k++){
                            float y=k*.182f-.198f;
                            var at=M((.162f+k*.038f)*s,y);
                            b.Pole(at,at+V(.181f*s,.132f,0),.064f,.011f,gold,7);
                            b.Pole(at,at+V(-.101f*s,.155f,0),.055f,.008f,gold,7);
                        }
                        b.Pole(M(.268f*s,.315f),M(.321f*s,.546f),.068f,.012f,gold,7);
                    }
                    Stem(-.256f,-.384f,.256f,-.384f,.054f);
                    break;
                case Shop.Herb:
                    Stem(0,-.58f,0,.136f,.048f);
                    b.Pole(M(0,-.453f),M(.435f,-.149f),.099f,.01f,gold,8);
                    b.Pole(M(0,-.516f),M(-.39f,-.26f),.079f,.01f,gold,8);
                    for(int i=0;i<6;i++)Disk(.252f*Sin(i*PI/3),.233f+.252f*Cos(i*PI/3),.132f,gold);
                    Disk(0,.233f,.093f,cider);
                    break;
                case Shop.Clock:
                    // A balance cock and toothed wheel, without a second clock face.
                    for(int i=0;i<16;i++){
                        var q=Quaternion.Euler(0,0,i*22.5f);
                        b.Box(p+q*Up(radius*.511f),V(.088f,.156f,.058f),gold,q);
                        var next=Quaternion.Euler(0,0,(i+1)*22.5f);
                        b.Pole(p+q*Up(radius*.444f),p+next*Up(radius*.444f),.048f,.048f,gold,6);
                        if(i%4==0)b.Pole(p,p+q*Up(radius*.446f),.031f,.031f,gold,6);
                    }
                    Disk(0,0,.143f,gold);
                    break;
                case Shop.Cafe:
                    Stem(-.309f,-.526f,.202f,.289f,.056f);
                    b.Oval(M(.222f,.324f),V(.137f,.193f,.047f),gold,12,7);
                    Stem(.336f,-.519f,-.199f,.244f,.047f);
                    for(int i=-1;i<=1;i++)Stem(-.197f+i*.104f,.197f-i*.071f,-.385f+i*.104f,.458f-i*.071f,.026f);
                    break;
                case Shop.Book:
                    foreach(int s in signs){
                        Stem(0,-.361f,.531f*s,-.177f,.054f);
                        Stem(.535f*s,-.19f,.535f*s,.41f);
                        Stem(0,.218f,.546f*s,.41f,.054f);
                        Stem(.073f*s,.025f,.425f*s,.157f,.024f);
                        Stem(.073f*s,-.151f,.425f*s,-.022f,.022f);
                    }
                    Stem(0,-.375f,0,.237f);
                    break;
                default:
                    foreach(int s in signs)Stem(0,.26f,.55f*s,0,.046f);
                    Stem(-.59f,-.106f,.59f,-.106f);
                    Stem(-.442f,-.11f,-.442f,-.422f);
                    Stem(.442f,-.11f,.442f,-.422f);
                    Disk(0,.453f,.107f,gold);
                    break;
            }
            b.surface=old;
        }

        static void Signboard(BayMesh b,float z,Shop trade)
        {
            var old=b.surface;
            var p=V(0,3.65f,z);
            b.surface=FinishID.Oak;
            b.Box(p,V(4.57f,1.06f,.158f),C(0x613628));
            Color pigment=trade==Shop.Herb?C(0x184745):trade==Shop.Book?C(0x5a2632):trade==Shop.Bread?C(0x4b2b26):ink;
            b.Box(p-V(0,0,.079f),V(4.396f,.912f,.109f),pigment);
            foreach(int s in signs){
                b.surface=FinishID.Brass;
                b.Box(p+V(0,.474f*s,-.087f),V(4.511f,.049f,.078f),brass);
                b.Box(p+V(0,.411f*s,-.138f),V(3.856f,.015f,.012f),C(0xd8aa60));
                b.Box(p+V(2.211f*s,0,-.114f),V(.052f,.963f,.043f),brass);
                foreach(int i in signs){
                    var k=p+V(2.103f*s,i*.367f,-.139f);
                    b.Box(k,V(.116f,.116f,.037f),brass,Quaternion.Euler(0,0,45));
                    b.Pole(k-V(0,0,.016f),k-V(0,0,.034f),.03f,.024f,cider,7);
                }
            }
            b.surface=old;
        }
    }
}
