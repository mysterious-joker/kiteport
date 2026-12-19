using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        // Cross section shared by the two faces of every curved shell. No
        // invisible collider closes a doorway, a glazed recess or a light well.
        void ConchHouse(Vector3 p,float h,float r,int use=0)
        {
            bool pilot=use==1,workshop=use==2;
            var trim=Color.Lerp(rose,gold,Rand());
            var cream=Color.Lerp(pearl,aqua,.18f);
            var finish=Color.Lerp(blue,midnight,.37f);
            float entrance=pilot?12:workshop?3.2f:h*.11f;
            float lintel=pilot?20.6f:workshop?12.9f:h*.48f;
            float gallery=pilot?21.1f:workshop?13.35f:h*.57f;
            float cap=pilot?25.4f:workshop?16.88f:h*.8f;
            float[] heights={-.36f,entrance,lintel,gallery,cap,h*.94f,h};
            float[] widths={.91f,1,1.03f,1.02f,.89f,.62f,.35f};
            const int n=24;
            Vector3 At(int j,int l,bool inner=false)
            {
                float theta=2*PI*j/n;
                float rr=r*widths[l]+(j%2==0?.047f:-.047f)*r;
                return p+Ring(theta)*(rr-(inner?.42f:0))+Up(heights[l]+Sin(theta*3)*Max(0,l-3)*.17f);
            }
            for(int j=0;j<n;j++)
            {
                // Opposing entrances face along the avenue. Clerestory
                // windows and an annular upper gallery share the open centre.
                bool through=(j+2)%12<4;
                bool window=(j+1)%12==6 || (j+1)%12==7;
                for(int l=0;l<6;l++)
                {
                    var a=At(j,l);var b=At(j+1,l);var c=At(j+1,l+1);var d=At(j,l+1);
                    var ai=At(j,l,true);var bi=At(j+1,l,true);
                    var ci=At(j+1,l+1,true);var di=At(j,l+1,true);
                    if(l==1 && (through||window) || l==3 && j%3!=1)
                    {
                        body.Face(a,b,bi,ai,cream);
                        body.Face(d,di,ci,c,cream);
                        if(j%2==0)detail.Pole(d,c,.16f,.16f,trim,6);
                        continue;
                    }
                    Color tone=l==0?stone:l==2?trim:l>=4?cream:C(0x7dc5ca);
                    body.Face(a,b,c,d,tone*(j%2==0?1:.93f));
                    body.Face(ai,di,ci,bi,finish*(l<4?.78f:1.02f));
                    if(l==1 || l==3)
                    {
                        body.Face(a,d,di,ai,trim);
                        body.Face(b,bi,ci,c,trim);
                    }
                    if(l==5)body.Face(d,di,ci,c,trim);
                    if(j%2==0 && l>=3)detail.Pole(a,d,.11f,.09f,trim,6);
                }
                if(j%2==0)
                {
                    // Scalloped balcony skirts and a vaulted brow. The
                    // lower buttresses double as anchor points for the nets.
                    var rib=At(j,0);
                    detail.Pole(rib,At(j,1),r*.068f,.12f,finish,8,cream);
                    detail.Pole(At(j,2),At(j,3),.14f,.19f,trim,7);
                    var pearlTip=At(j,5)+Ring(j*PI/12)*.23f;
                    detail.Oval(pearlTip,V(.12f,.25f,.12f),light,7,4);
                }
                if(pilot||workshop)
                {
                    for(int k=1;k<6;k++)
                    {
                        var a=Vector3.Lerp(At(j,0),At(j,1),k*.158f);
                        var b=Vector3.Lerp(At(j+1,0),At(j+1,1),k*.158f);
                        detail.Pole(a,b,.061f,.065f,k%2==0?trim:cream,5);
                    }
                    var origin=p+Up(entrance+.31f);
                    for(int step=0;step<2;step++)
                    {
                        var a=At(j,1+step,true);var b=At(j+1,1+step,true);
                        detail.Pole(a,b,.15f,.16f,step==0?green:trim,6);
                    }
                    if(!through && !window)
                    {
                        var a=At(j,1,true);var pedestal=Vector3.Lerp(a,origin,.12f);
                        var glass=pedestal+Up((lintel-entrance)*.69f);
                        detail.Pole(a,glass,.24f,.051f,green,6,gold);
                        detail.Oval(glass,V(.27f,.79f,.29f),aqua,9,6);
                        Glimmer(glass,1.09f,aqua);
                    }
                }
                var outer=At(j,3,true);
                var next=At(j+1,3,true);
                var well=p+Up(gallery);
                var inner=Vector3.Lerp(well,outer,.62f);
                var near=Vector3.Lerp(well,next,.62f);
                body.Face(outer,next,near,inner,trim);
                body.Face(outer-Up(.23f),inner-Up(.23f),near-Up(.23f),next-Up(.23f),finish);
                body.Face(inner,near,near-Up(.23f),inner-Up(.23f),cream);
                detail.Pole(inner,near,.11f,.108f,light,6);
                if(j%6==0)
                {
                    var bulb=inner-Up(.61f);
                    detail.Pole(inner,bulb,.036f,.031f,gold,5);
                    detail.Oval(bulb,V(.18f,.37f,.18f),aqua,8,5);
                    Glimmer(bulb,.89f,aqua);
                }
            }
            if(pilot || workshop)
            {
                foreach(int side in sides)
                {
                    var entry=p+Up(lintel-2.22f)+V(0,0,(r+.27f)*side);
                    for(int tooth=0;tooth<=12;tooth++)
                    {
                        float x=(tooth-6)/6f;
                        var tip=entry+V(x*r*.49f,1.96f*(1-x*x),-.68f*side*x*x);
                        var root=tip+Up(1.35f+1.41f*x*x);
                        detail.Pole(tip,root,.15f,.33f,pearl,6,trim);
                        detail.Oval(tip,V(.16f,.31f,.185f),aqua,7,5);
                    }
                }
                // Suspended, pearl-strung shelves above the sunken avenue.
                // Four metres of open water separate the shelves from Iru.
                foreach(int side in sides)
                {
                    var shelf=p+V(side*(r-.95f),entrance-.28f,0);
                    body.Box(shelf,V(2.16f,.34f,r*.88f),stone);
                    for(int j=-3;j<=3;j++)
                    {
                        var chain=shelf+V(-side*.82f,0,j*.69f);
                        detail.Pole(chain,chain+Up(lintel-entrance+.44f),.027f,.023f,gold,5);
                        for(int k=0;k<8;k++)
                        {
                            var bead=chain+Up(.52f+k*.413f);
                            detail.Oval(bead,Vector3.one*(.091f+.025f*Cos(k+j)),k%4==0?trim:cream,6,4);
                            if(j<3)detail.Pole(bead,bead+V(0,j%2==0?.28f:-.28f,.69f),.022f,.023f,green,4);
                        }
                    }
                    var desk=shelf+Up(2.56f);
                    detail.Box(desk,V(2.18f,.17f,r*.88f),green);
                    for(int i=0;i<5;i++)
                    {
                        var tool=desk+V(side*.55f,.13f,i*.71f-1.4f);
                        detail.Pole(tool,tool+Up(.18f),.26f,.31f,trim);
                        detail.Oval(tool+Up(.24f),V(.22f,.24f,.22f),i%3==1?aqua:pearl,10,5);
                    }
                }
                var beacon=p+V(r*.47f,lintel-.8f,-r*.9f);
                detail.Pole(beacon-Up(1),beacon+Up(1),.13f,.132f,gold);
                detail.Oval(beacon,V(.43f,.61f,.43f),workshop?rose:aqua);
                Glimmer(beacon,1.5f,workshop?rose:aqua);
                if(workshop)
                {
                    var bell=p+V(-4.1f,7.04f,.05f);
                    body.Pole(bell-Up(6.84f),bell,.32f,.28f,stone);
                    detail.Pole(bell,bell+Up(.29f),1.61f,1.56f,gold,19);
                    detail.Pole(bell+Up(.31f),bell+Up(1.85f),1.47f,.42f,green,19,trim);
                    detail.Pole(bell+Up(1.85f),bell+Up(2.19f),.467f,.16f,trim);
                }
            }
            else
            {
                var cradle=p+Ring(2.37f)*(r*.56f)+Up(1.04f);
                body.Oval(cradle,V(1.23f,.58f,1.88f),rose,11,6);
                detail.Oval(cradle+Up(.29f),V(1.13f,.44f,1.78f),cream,10,5);
                for(int j=0;j<=9;j++)
                {
                    var tip=cradle+V(-1.21f,1.91f+Sin(j*.41f),j*.41f-1.85f);
                    detail.Pole(cradle,tip,.27f,.25f,cream,6,trim);
                }
                var loom=p+V(r*.53f,1.27f,r*.31f);
                for(int j=0;j<9;j++)
                {
                    var row=loom+V(0,.24f*j,0);
                    detail.Pole(row,row+Vector3.right*1.13f,.027f,.027f,trim,4);
                    row=loom+Vector3.right*.143f*j;
                    detail.Pole(row,row+Up(2.12f),.032f,.025f,gold,4);
                }
            }
        }

        void PilotsQuarter()
        {
            ConchHouse(V(0,0,-84),29,7.5f,1);
            ConchHouse(V(0,0,-24),20,7.6f,2);
            // A protected nursery under a collapsed roof, ringed by
            // pressure ribbons that point along the current.
            var center=V(24,0,-48);
            for(int i=0;i<9;i++)
            {
                var p=center+Ring(i*.698f)*9;
                body.Pole(p,p+Up(16),.77f,.48f,stone,9);
                detail.Pole(p+Up(15),center+Up(18),.72f,1.84f,pearl,7);
                var cradle=center+Ring(i*.698f)*6+Up(6+Cos(i)*2);
                body.Oval(cradle,V(1.89f,.9f,1.34f),green,10,6);
                detail.Oval(cradle+Up(.71f),V(.86f,.91f,.85f),aqua,10,5);
                Glimmer(cradle+Up(.71f),1.61f,aqua);
                detail.Pole(cradle,center+Up(18),.041f,.029f,gold,5);
            }
            for(int j=0;j<4;j++)
            {
                var stall=V(-22-j*6,4,-39);
                body.Box(stall,V(4.42f,.42f,2.4f),green);
                foreach(int side in sides)
                {
                    body.Pole(stall+V(side*2,-4,0),stall+V(side*2,5,0),.19f,.153f,stone,8);
                    detail.Pole(stall+V(side*2,5,0),stall+V(0,6,0),2.03f,.65f,j%2==0?pearl:rose,7);
                }
                for(int i=0;i<7;i++)
                {
                    var p=stall+V(i*.51f-1.5f,.49f,0);
                    detail.Oval(p,V(.27f,.29f,.3f),j%2==1?gold:aqua,8,6);
                    detail.Pole(p,p+Up(.74f),.17f,.115f,rose,7);
                }
            }
        }
    }
}
