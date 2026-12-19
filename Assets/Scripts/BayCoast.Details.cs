using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    static void CanalHouse(BayMesh structure,BayMesh glass,BayMesh led,Vector3 p,Quaternion q,int house)
    {
        Vector3 P(float x,float y,float z)=>p+q*V(x,y,z);
        var cedar=C(house==0?0xb77853:house==1?0x875538:0x724136);
        var plaster=C(0xfbf3df);
        var blush=C(0xffb4a0);
        // Cantilevered sun screens over a continuous marina-facing loggia.
        for(int i=-2;i<=2;i++)
        {
            float x=i*4.63f;
            for(int j=-1;j<=1;j+=2)
            {
                structure.Box(P(x+j*.86f,2.192f,10.57f),V(.049f,3.38f,.148f),MSteel,q);
                structure.Box(P(x+j*.984f-1.76f,6.539f,10.59f),V(.054f,3.35f,.149f),cedar,q);
            }
            if((i+6+house)%3==1)
            {
                for(int j=-6;j<=6;j++)
                    structure.Box(P(x+j*.307f,2.149f,10.984f),V(.081f,3.865f,.361f),cedar,q*Yaw(-32));
                led.Box(P(x,3.945f,11.095f),V(3.716f,.067f,.045f),MGold,q);
            }
            structure.Box(P(x,4.71f,11.937f),V(4.62f,.48f,.34f),plaster,q);
            for(int j=-4;j<=4;j++)
                structure.Box(P(x+j*.495f,5.226f,11.929f),V(.055f,.625f,.066f),MSteel,q);
            structure.Box(P(x,5.556f,11.929f),V(4.622f,.092f,.089f),cedar,q);
            if(i%2==0)
            {
                structure.Box(P(x,4.647f,12.106f),V(3.792f,.554f,.639f),plaster,q);
                for(int j=-2;j<=2;j++)
                {
                    var leaf=P(x+j*.747f,4.918f,12.336f);
                    structure.Oval(leaf,V(.603f,.28f,.395f),C(j%2==0?0x397447:0x578633),8,5,.125f,.08f);
                    if(j%2==0)structure.Oval(leaf+V(0,.191f,0),V(.331f,.171f,.299f),house==0?blush:C(0xbd5083),7,4,.235f);
                }
            }
        }
        for(int j=0;j<4;j++)
        {
            float x=house==1?-10.38f+j*.684f:3.372f+j*.689f;
            structure.Box(P(x,4.557f,11.13f),V(.32f,8.991f,1.716f),plaster,q);
            led.Box(P(x,5.188f,11.993f),V(.038f,7.191f,.05f),MGold,q);
        }
        var roof=P(house==1?-6.1f:1.43f,9.82f,4.886f);
        if(house==2)
        {
            structure.Box(roof,V(6.73f,2.637f,6.13f),plaster,q);
            glass.Box(roof+q*V(0,.086f,.59f),V(6.775f,1.86f,5.381f),MGlass,q);
            structure.Box(roof+V(0,1.363f,0),V(8.322f,.387f,7.71f),plaster,q);
        }
        else
        {
            for(int a=-1;a<=1;a+=2)for(int b=-1;b<=1;b+=2)
                structure.Box(roof+q*V(a*3.566f,.4f,b*2.32f),V(.168f,2.628f,.168f),cedar,q);
            for(int i=-10;i<=10;i++)
                structure.Box(roof+q*V(i*.387f,1.709f,0),V(.15f,.275f,5.656f),cedar,q*Quaternion.Euler(0,0,27));
        }
    }

    static void SideApartments(BayMesh m,BayMesh trim,BayMesh led,BayMesh glass,int count,Color stucco,Color trimHue)
    {
        // Follow the balcony datum round the corner into the service alley,
        // including the smaller near-circular landing windows and a stair fin.
        for(int s=-1;s<=1;s+=2)
        {
            trim.Box(V(17.833f*s,4.361f,5),V(.56f,.602f,12.22f),trimHue);
            m.Box(V(17.928f*s,2.22f,5.2f),V(.326f,4.46f,10.71f),stucco);
            for(int i=0;i<count;i++)
            {
                var p=V(17.81f*s,4.88f+i*3.54f,5.66f);
                trim.Box(p,V(.67f,.241f,11.05f),MStone);
                for(int j=-1;j<=1;j++)
                {
                    var window=p+V(0,1.641f,j*3.279f);
                    (j==1 && i%2==1?led:glass).Box(window,V(.194f,2.041f,2.635f),j==1 && i%2==1?MGold:MGlass);
                    trim.Box(window,V(.256f,2.17f,.074f),trimHue);
                    trim.Box(window+V(0,1.096f,0),V(.72f,.13f,2.899f),MStone);
                }
                // Recessed windows and shades along the railway.
                for(int j=0;j<5;j++)
                {
                    var back=V((3.72f+j*3.01f)*s,p.y+1.64f,11.042f);
                    glass.Box(back,V(2.53f,1.91f,.16f),MGlass);
                    trim.Box(back+V(0,1.026f,0),V(2.741f,.14f,.44f),MStone);
                }
            }
            for(int i=0;i<4;i++)
            {
                var p=V(18.12f*s,2.184f,1.72f+i*2.235f);
                trim.Pole(p,p+Vector3.right*s*.093f,.797f,.797f,MStone,24);
                glass.Pole(p,p+Vector3.right*s*.134f,.649f,.649f,MGlass,20);
                trim.Box(p+Vector3.right*s*.147f,V(.079f,.045f,1.369f),MStone);
            }
            // Green screens separate the café tables from each service yard.
            var bed=V(s*17,.34f,-1.6f);
            m.Box(bed,V(.78f,.676f,2.83f),trimHue);
            for(int i=-4;i<=4;i++)
            {
                var sprig=bed+V(0,.357f,i*.285f);
                trim.Oval(sprig,V(.376f,.417f,.34f),C(i%2==0?0x285f36:0x579344),8,5,.22f,.126f);
                if(i%2==0)trim.Oval(sprig+Vector3.up*.33f,V(.214f,.115f,.161f),C(0xe84a75),6,4,.21f,.123f);
            }
        }
    }

    static void LightPool(BayMesh mesh,Vector3 p,float x,float z,Color tone)
    {
        for(int i=0;i<=20;i++)
        {
            var delta=Ring(i*PI/10);
            delta=V(x*delta.x,0,z*delta.z);
            int k=mesh.Point(p,Vector3.up,tone);
            mesh.Point(p+delta*.37f,Vector3.up,tone*.8f);
            mesh.Point(p+delta,Vector3.up,Color.black);
            if(i==0)continue;
            mesh.Tri(k-3,k-2,k+1);mesh.Quad(k-2,k-1,k+2,k+1);
        }
    }

    void Boulevard()
    {
        var m=new BayMesh();var glow=new BayMesh();var wood=new BayMesh();
        var pools=new BayMesh();var decals=new BayMesh();
        var blue=C(0x125665);var stone=C(0xe1d1b7);
        void Marker(Vector3 p,float rotation,string en,string zh)
        {
            var q=Yaw(rotation);
            m.Pole(p,p+Vector3.up*3.71f,.105f,.074f,MSteel,7);
            m.Box(p+Vector3.up*3.397f,V(4.207f,1.211f,.141f),blue,q);
            glow.Box(p+Vector3.up*4.031f,V(4.324f,.063f,.174f),MGold,q);
            Words.Sign(root,p+q*V(0,3.386f,-.081f),rotation,.374f,en,zh);
        }
        Marker(V(-1643.2f,5.08f,-115.56f),180,"STARLING  ↑","椋鸟岛  ↑");
        Marker(V(-1639.74f,5.16f,-668.22f),180,"STARLING   →","椋鸟岛   →");
        Marker(V(-1822.73f,5.12f,-705.71f),90,"←   MOTOR CLUB","←  汽车会所");
        Marker(V(-1846.39f,5.09f,-808.34f),180,"←   DOWNTOWN","←  市中心");
        Marker(V(-1459.66f,5.14f,-843.44f),-90,"BAY TERRACE   →","海湾露台  →");
        // The windward curb has wide planted beds and lamp canopies.
        for(int j=0;j<13;j++)
        {
            float z=-62-27*j;
            float road=ShoreRoad(z);
            float off=(j%2==0?-1:1);
            if(j%2==0)
            {
                var p=V(road-8.27f,5,z);
                MLamp(m,glow,p,Vector3.right);
                for(int s=-1;s<=1;s+=2)
                {
                    var bed=p+V(-.361f,.193f,s*2.217f);
                    m.Box(bed,V(1.83f,.42f,3.26f),stone);
                    for(int k=0;k<5;k++)
                    {
                        var q=bed+V(.072f*Cos(k*4),.235f,-1.12f+k*.586f);
                        wood.Oval(q,V(.815f,.515f,.522f),C(k%2==0?0x366e41:0x679642),8,5,.211f,.105f);
                        if(k%2==1)wood.Oval(q+V(0,.337f,0),V(.516f,.258f,.32f),C(j%4==0?0xf36a87:0xedb952),8,4,.27f,.18f);
                    }
                }
            }
            LightPool(pools,V(road+3*off,5.202f,z),3.86f,6.91f,MGold);
            LightPool(pools,V(road+5.08f*off,5.203f,z),2.54f,4.16f,MFrost);
        }
        for(int i=0;i<6;i++)
        {
            var p=V(decoX[i]-3.756f,5.157f,decoZ[i]);
            LightPool(pools,p,3.03f,11.24f,MGold);
        }
        // Curving arrow: make the turn before the bridge rails begin.
        for(int s=-1;s<=1;s+=2)
        {
            var p=V(-1636,5.213f,-691);
            decals.Box(p+V(1.26f,0,s*.841f),V(3.14f,.024f,.274f),MStone,Yaw(-33.74f*s));
            decals.Box(V(-1831.43f,5.228f,-828.19f+s*.815f),V(2.92f,.027f,.27f),MStone,Yaw(34.7f*s));
        }
        decals.Box(V(-1632.689f,5.218f,-691),V(5.95f,.028f,.28f),MStone);
        decals.Box(V(-1829.89f,5.222f,-828.24f),V(.25f,.028f,.285f),MStone);
        m.Finish("Route signs and planted curbs",root,paint,true);
        wood.Finish("Beach morning glories",root,paint,false,false);
        glow.Finish("Road signs after dark",root,metroLights,false,false);
        decals.Finish("Turn guides",root,paint,false,false);
        var light=new Material(clubGlazing);light.SetFloat("_Wet",-3);
        pools.Finish("Lantern pools",root,light,false,false);
    }
}
