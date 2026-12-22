using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        static void StreetLamp(BayMesh b,BayMesh glass,Vector3 p,bool porch=false)
        {
            var old=b.surface;
            b.surface=FinishID.Iron;
            b.Pole(p-Up(.38f),p-Up(.238f),.05f,.189f,C(0x29373f),8);
            b.Pole(p+Up(.274f),p+Up(.431f),.277f,.066f,C(0x31414b),8);
            b.Pole(p+Up(.428f),p+Up(.487f),.082f,.064f,C(0x394847),8);
            if(porch){
                b.Pole(p+Up(.476f),p+Up(.698f),.025f,.023f,ink,7);
                b.Pole(p+Up(.684f),p+V(0,.709f,.419f),.029f,.037f,ink);
            }
            b.surface=FinishID.Brass;
            b.Pole(p+Up(.245f),p+Up(.282f),.248f,.253f,C(0xb88953),8);
            b.Pole(p-Up(.249f),p-Up(.21f),.19f,.19f,C(0xcc9b56),8);
            b.Pole(p+Up(.476f),p+Up(.537f),.041f,.023f,brass,8);
            b.Oval(p+Up(.543f),V(.048f,.061f,.048f),C(0xce9446),8,4);
            b.Pole(p-Up(.226f),p-Up(.114f),.074f,.049f,brass,8);
            b.surface=FinishID.Glow;
            b.Oval(p,V(.079f,.155f,.079f),C(0xffe6a2),10,6);
            b.surface=FinishID.Iron;
            for(int j=0;j<8;j++){
                var v=Ring(PI*(j+.5f)/4);
                var w=Ring(PI*(j+1.5f)/4);
                var a=p+v*.176f-Up(.223f);
                var z=p+v*.233f+Up(.25f);
                b.Pole(a,z,.014f,.013f,C(0x35424b),5);
                if(j==0 || j==7)b.Pole(a+Up(.154f),a+Up(.226f),.019f,.02f,C(0xb98950),6);
                glass.Face(a,z,p+w*.233f+Up(.25f),p+w*.176f-Up(.223f),C(0xcfbea3));
            }
            b.surface=old;
        }

        static void PostBase(BayMesh b,Vector3 p,float height)
        {
            var old=b.surface;
            b.surface=FinishID.Iron;
            b.Pole(p,p+Up(.141f),.291f,.241f,ink,10);
            b.Pole(p+Up(.139f),p+Up(.673f),.213f,.171f,ink,10);
            b.Pole(p+Up(.67f),p+Up(.811f),.186f,.121f,C(0x2b403f),10);
            b.surface=FinishID.Brass;
            b.Pole(p+Up(.149f),p+Up(.201f),.233f,.219f,C(0xae8148),10);
            b.Pole(p+Up(.688f),p+Up(.731f),.194f,.181f,C(0x8d744e),10);
            b.Pole(p+Up(height-.221f),p+Up(height-.137f),.139f,.151f,C(0xb1884e),10);
            b.surface=old;
        }

        static void Pennant(BayMesh b,Vector3 a,Vector3 c,Vector3 tip,Color tint)
        {
            var old=b.surface;
            b.surface=FinishID.Linen;
            tip+=V(.053f,0,.127f*Sin(a.x*11f));
            var v=Vector3.back;
            int k=b.Point(a,v,tint);
            b.Point((a+c)*.5f+V(0,0,.026f),v,tint);
            b.Point(c,v,tint);
            b.Point(Vector3.Lerp(a,tip,.47f),v,tint*.93f,.316f);
            b.Point(Vector3.Lerp((a+c)*.5f,tip,.52f)-V(0,0,.052f),v,tint*1.07f,.36f);
            b.Point(Vector3.Lerp(c,tip,.47f),v,tint*.94f,.316f);
            b.Point(tip,v,tint,.93f);
            b.Quad(k,k+1,k+4,k+3);b.Quad(k+1,k+2,k+5,k+4);
            b.Tri(k+3,k+4,k+6);b.Tri(k+4,k+5,k+6);
            b.surface=old;
        }
    }
}
