using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    // The two existing concession markers now lead through the actual podium
    // on the north face. Local Z points outwards, towards the pavement.
    public static Vector3 ArcadeFront(int index)=>index==0?V(-925,5.12f,-40.5f):V(-1052,5.12f,-580.5f);
    public readonly Transform[,] arcadeDoors=new Transform[2,2];
    public readonly GameObject[] arcadeGoods=new GameObject[2];

    void Arcade(int index,Vector3 basePos,Color trim,BayMesh shell,BayMesh lights)
    {
        bool flowers=index==0;
        var p=ArcadeFront(index);
        var paper=C(0xffefcf);var wood=C(0x724738);
        var ground=flowers?C(0xe9c5b3):C(0x58848f);
        var accent=flowers?C(0xd86785):C(0x11daca);
        var line=flowers?C(0xffcb91):C(0x86ffe0);
        var deep=flowers?C(0x295852):C(0x202541);
        const float w=7.3f,z=14.4f;
        // Three large solids leave one floor-to-ceiling notch in the parcel.
        // The slab remains continuous right across the threshold.
        shell.Box(basePos+V(0,5,-z*.5f),V(44,10,46-z),trim);
        shell.Box(p+V(0,7.12f,-z*.5f),V(2*w,4.97f,z),trim);
        foreach(int s in new[]{-1,1})
        {
            float d=22-w+(basePos.x-p.x)*s;
            shell.Box(p+V(s*(w+d*.5f),4.88f,-z*.5f),V(d,10,z),trim);
            // Deep shaded window recesses in the portions that remain private.
            for(int j=0;j<FloorToInt(d/3.8f);j++)
            {
                var win=p+V(s*(w+2+3.8f*j),2.81f,.037f);
                MPanel(shell,win,Vector3.forward,3.41f,4.39f,deep);
                for(int k=-1;k<=1;k++)
                    MPanel(lights,win+V(0,k*1.45f,.023f),Vector3.forward,3.24f,.063f,line);
            }
        }
        var podium=new GameObject(Shops[flowers?1:3]).transform;
        podium.SetParent(root,false);podium.localPosition=p;
        var b=new BayMesh();var goods=new BayMesh();
        void Solid(Vector3 at,Vector3 size,Color c)
        {
            b.Box(at,size,c);
            Block(podium,at,size);
        }
        // Door jambs are solid. The display glass has a transparent sight
        // line to the real pavement and separate collision from the door.
        for(int s=-1;s<=1;s+=2)
        {
            Block(podium,V(s*4.47f,2.26f,-.16f),V(5.68f,4.53f,.18f));
            b.Box(V(s*4.47f,.285f,-.14f),V(5.78f,.57f,.28f),deep);
            for(int i=0;i<4;i++)
                b.Box(V(s*(1.63f+i*1.883f),2.31f,-.14f),V(i==0?.13f:.079f,4.62f,.19f),MGold);
            foreach(float y in new[]{.58f,3.64f,4.16f})
                b.Box(V(s*4.47f,y,-.1f),V(5.68f,.074f,.15f),MGold);
            var door=new BayMesh();
            foreach(float y in new[]{.19f,3.42f})
                door.Box(V(0,y,0),V(1.61f,.38f,.115f),deep);
            foreach(float x in new[]{-.77f,.77f})
                door.Box(V(x,1.8f,0),V(.064f,3.6f,.118f),MGold);
            for(int j=0;j<3;j++)
                door.Box(V(0,1.12f+j*.075f,0),V(1.54f,.023f,.034f),line);
            door.Box(V(-s*.631f,1.49f,.092f),V(.042f,1.19f,.064f),MGold);
            var leaf=door.Finish("Sliding brass frame",podium,paint);
            leaf.localPosition=V(.805f*s,0,.093f);
            var panel=leaf.gameObject.AddComponent<BoxCollider>();
            panel.center=V(0,1.8f,0);panel.size=V(1.61f,3.6f,.113f);
            arcadeDoors[index,(s+1)/2]=leaf;
        }
        Solid(V(0,4.11f,-.089f),V(3.34f,.93f,.24f),deep);
        b.Box(V(0,5.91f,.13f),V(14.76f,2.37f,.35f),deep);
        b.Box(V(0,4.61f,1.2f),V(15.1f,.28f,3.23f),paper);
        lights.Box(p+V(0,4.61f,2.833f),V(15.1f,.15f,.032f),accent);
        lights.Box(p+V(0,7.13f,.27f),V(14.95f,.083f,.063f),line);
        Words.Sign(podium,V(0,5.94f,.332f),180,1.35f,Shops[flowers?1:3],flowers?"野花坊":"杜松茶馆");
        b.Box(V(0,.012f,-7.2f),V(14.58f,.021f,14.39f),ground);
        b.Box(V(0,2.3f,-14.36f),V(14.59f,4.64f,.064f),deep);
        for(int j=-4;j<=4;j++)
        {
            b.Box(V(j*1.6f,.026f,-7.19f),V(.018f,.009f,14.32f),paper);
            b.Box(V(0,.026f,-7.19f+j*1.6f),V(14.5f,.009f,.018f),paper);
        }
        Solid(V(0,.535f,-9.55f),V(8.48f,1.07f,1.26f),wood);
        b.Box(V(0,1.073f,-9.55f),V(8.59f,.118f,1.39f),paper);
        for(int k=-21;k<=21;k++)b.Box(V(k*.193f,.531f,-8.897f),V(.047f,.915f,.052f),MGold);
        for(int j=-3;j<=3;j++)
        {
            var a=V(j*1.66f,3.4f+.386f*Cos(j*1.67f),-8.7f);
            b.Pole(a,a+Vector3.up*1.7f,.017f,.017f,MGold,6);
            b.Pole(a,a+Vector3.up*.321f,.291f,.134f,deep,16);
            lights.Oval(p+a,V(.239f,.178f,.239f),line,10,7);
        }
        // Arrangements, tins, cups and different-height racks remain visible
        // through the front windows on either side of the doorway.
        void Vase(Vector3 at,int variety,float scale)
        {
            var vessel=variety%2==0?deep:paper;
            goods.Pole(at,at+Vector3.up*(.295f*scale),.135f*scale,.167f*scale,vessel,10);
            goods.Pole(at+Vector3.up*(.27f*scale),at+Vector3.up*(.295f*scale),.168f*scale,.168f*scale,MGold,10);
            if(!flowers)
            {
                goods.Pole(at+Vector3.up*(.295f*scale),at+Vector3.up*(.308f*scale),.137f*scale,.137f*scale,wood,10);
                if(scale<1)goods.Oval(at+V(.171f,.168f,0)*scale,V(.069f,.061f,.027f)*scale,vessel,7,5);
                return;
            }
            for(int j=0;j<5;j++)
            {
                var tip=at+(Ring(2.4f*j)*.167f+V(0,.63f+.105f*Sin(1.9f*j),0))*scale;
                goods.Pole(at+Vector3.up*.17f*scale,tip,.016f,.01f,deep,5);
                goods.Oval(tip,V(.094f,.069f,.094f)*scale,(variety+j)%3==0?MGold:j%2==0?accent:paper,8,5,.14f);
            }
        }
        for(int j=-6;j<=6;j++)
        {
            var shelf=V(0,.54f+.548f*((j+6)%4),-13.97f);
            if(j< -2) b.Box(shelf,V(12,.075f,.72f),wood);
            for(int k=0;k<4;k++)Vase(V(.914f*j,.58f+.548f*k,-13.95f),j+k,.78f);
        }
        for(int s=-1;s<=1;s+=2)
        for(int j=0;j<3;j++)
        {
            var table=V(s*(j==0?3.89f:4.99f),0,-1.26f-2.85f*j);
            Solid(table+V(0,.401f,0),V(2.4f,.802f,1.13f),deep);
            b.Box(table+V(0,.817f,0),V(2.52f,.083f,1.24f),paper);
            for(int k=-1;k<=1;k++)Vase(table+V(.72f*k,.861f,0),k,j==0?1.27f:.91f);
            if(!flowers && j>0)for(int k=-1;k<=1;k+=2)
            {
                var stool=table+V(.42f*k,0,1.04f);
                Solid(stool+V(0,.252f,0),V(.409f,.504f,.388f),wood);
                b.Oval(stool+V(0,.504f,0),V(.287f,.073f,.28f),accent,12,7);
            }
        }
        for(int j=-3;j<=3;j++)if(j!=0)Vase(V(1.12f*j,1.136f,-9.427f),j,.89f);
        b.Finish("Walk-in arcade",podium,paint);
        arcadeGoods[index]=goods.Finish("Window stock",podium,paint,false,false).gameObject;
        arcadeGoods[index].SetActive(false);
    }
}
