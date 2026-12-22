using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    public readonly Transform[] shopFloor=new Transform[9], stock=new Transform[9];
    readonly Transform[,] shopPanels=new Transform[9,2];
    readonly float[] shopOpening=new float[9], halfShop=new float[9];

    public int OccupiedShop(Vector3 p)
    {
        if(p.z>54 || p.z< -42 || p.x>43 || p.x< -101 || p.y>15 || p.y<1)return -1;
        for(int i=0;i<9;i++)
        {
            var v=shopFloor[i].InverseTransformPoint(p);
            if(v.y<-.19f || v.y>(i==7?6.68f:3.51f))continue;
            if(i==7?v.sqrMagnitude-v.y*v.y<7.49f*7.49f:Abs(v.x)<halfShop[i] && Abs(v.z)<3.5f)return i;
        }
        return -1;
    }

    public void BayShopTick(Vector3 p,float hour,float dt)
    {
        for(int i=0;i<9;i++)
        {
            var floor=shopFloor[i];
            var local=floor.InverseTransformPoint(p);
            bool active=stock[i].gameObject.activeSelf;
            bool near=local.sqrMagnitude<(active?126*126:94*94);
            if(near!=active)stock[i].gameObject.SetActive(near);
            float door=i==7?-7.57f:-3.5f;
            float width=i==7?1.33f:.748f;
            bool open=hour>=Opens[i] && hour<Closes[i];
            float gap=local.z-door;
            bool want=Abs(local.x)<2.12f && Abs(gap)<(shopOpening[i]>0?5.57f:4.28f) &&
                local.y<3.25f && (open||gap>0||shopOpening[i]>0 && gap>-.56f);
            float t=MoveTowards(shopOpening[i],want?1:0,dt*(want?4.25f:1.95f));
            if(t==shopOpening[i])continue;
            shopOpening[i]=t;
            for(int k=0;k<2;k++)
                shopPanels[i,k].localPosition=V((k*2-1)*width*(.5f+1.036f*SmoothStep(0,1,t)),0,door-.128f);
        }
    }

    void ShopRoom(int i,Vector3 at,Quaternion q,float width)
    {
        bool gallery=i==7;
        float scale=gallery?1:width/12.55f;
        halfShop[i]=width*.5f;
        var floor=shopFloor[i]=new GameObject(Shops[i]).transform;
        floor.SetParent(root,false);
        floor.SetLocalPositionAndRotation(at,q);
        var fittings=stock[i]=new GameObject("Fittings").transform;
        fittings.SetParent(floor,false);
        fittings.localScale=V(scale,1,gallery?1:.657f);
        fittings.gameObject.AddComponent<BayRooms>().Furnish(i,BayStone);
        float span=gallery?1.33f:.748f;
        float h=gallery?3.24f:2.34f;
        float z=gallery?-7.57f:-3.5f;
        var m=new BayMesh();
        if(!gallery)
        {
            Block(floor,V(0,-.159f,0),V(width,.318f,7.032f));
            m.Box(V(0,-.684f,0),V(width,1.31f,7f),timber);
            for(int j=0;j<21;j++)
                m.Box(V(0,-.017f,(j-10)*.3333f),V(width,.034f,.327f),Color.Lerp(oak,trim,.27f+.079f*Cos(j*13)));
            var back=V(0,1.802f,3.41f);
            Block(floor,back,V(width,3.63f,.18f));
            if(i>3)m.Box(back,V(width,3.63f,.18f),plaster);
            else {
                // Keep the continuous collision plane as glazing, see the
                // actual shop and street through a pair of deep reveals.
                var paint=i%2==1?lagoon:C(0x944938);
                void Rear(float x,float y,float z,float w,float h,float d,Color c)
                    =>m.Box(V(x,y,z),V(w,h,d),c);
                Rear(0,.5925f,3.41f,width,1.21f,.18f,plaster);
                Rear(0,3.101f,3.41f,width,1.034f,.18f,plaster);
                Rear(0,1.89f,3.41f,.608f,1.39f,.18f,plaster);
                for(int side=-1;side<=1;side+=2){
                    float x=side*.987f;
                    Rear(side*(width*.25f+.835f),1.89f,3.41f,width*.5f-1.67f,1.39f,.18f,plaster);
                    foreach(int d in new[]{-1,1}){
                        Rear(x+d*.644f,1.89f,3.42f,.09f,1.39f,.272f,timber);
                        Rear(x,1.89f+.656f*d,3.42f,1.34f,.094f,.29f,trim);
                    }
                    Rear(x,1.89f,3.42f,.052f,1.37f,.085f,trim);
                    Rear(x,1.97f,3.42f,1.32f,.063f,.08f,trim);
                    Rear(x,1.139f,3.505f,1.6f,.122f,.388f,oak);
                    if(side==1&&i==1)continue;
                    Rear(x+side,1.89f,3.559f,.569f,1.433f,.073f,paint);
                    for(int l=0;l<12;l++)Rear(x+side,1.283f+l*.11f,3.608f,.461f,.074f,.062f,paint*(.77f+.03f*l));
                }
                Rear(0,2.685f,3.565f,width,.14f,.236f,timber);
                for(int k=-2;k<=2;k++)Rear(k*width*.223f,3.037f,3.574f,.117f,1.1f,.18f,oak);
                if(i!=1)Rear(0,.123f,3.536f,width,.257f,.197f,C(0xb39671));
            }
            m.Box(V(0,1.11f,3.28f),V(width,.124f,.114f),oak);
            float wall=width*.5f-span;
            Block(floor,V(0,2.94f,-3.41f),V(width,1.224f,.18f));
            m.Box(V(0,2.94f,-3.41f),V(width,1.224f,.18f),plaster);
            foreach(int s in new[]{-1,1})
            {
                var edge=V((.5f*width-.091f)*s,1.809f,0);
                Block(floor,edge,V(.182f,3.631f,7.02f));
                m.Box(edge,V(.182f,3.631f,7.02f),plaster);
                for(int k=-2;k<=2;k++)
                    m.Box(edge+V(-.108f*s,0,1.57f*k),V(.14f,3.64f,.167f),oak);
                m.Box(edge+V(-.123f*s,-1.675f,0),V(.159f,.256f,6.99f),timber);
                var face=V(s*(span+wall*.5f),1.17f,-3.41f);
                Block(floor,face,V(wall,2.34f,.192f));
                m.Box(face+V(0,-.785f,0),V(wall,.77f,.184f),plaster);
                foreach(int edgeSign in new[]{-1,1})
                    m.Box(face+V(edgeSign*(.5f*wall-.151f),.372f,0),V(.302f,1.62f,.178f),oak);
                m.Box(face+V(0,.372f,0),V(.066f,1.628f,.181f),timber);
                m.Box(face+V(0,.45f,0),V(wall,.063f,.18f),timber);
                m.Box(face+V(0,-.37f,-.105f),V(wall,.095f,.29f),trim);
            }
            m.Box(V(0,3.631f,0),V(width,.15f,7),timber);
            Block(floor,V(0,3.631f,0),V(width,.15f,7));
            for(int k=-2;k<=2;k++)
                m.Box(V(0,3.492f,k*1.38f),V(width,.157f,.192f),oak);
        }
        for(int s=-1;s<=1;s+=2)
        {
            var leaf=new BayMesh();
            leaf.Box(V(0,.394f,0),V(span,.787f,.084f),lagoon);
            leaf.Box(V(0,h-.19f,0),V(span,.38f,.086f),lagoon);
            foreach(int k in new[]{-1,1})
                leaf.Box(V(k*(.5f*span-.047f),h*.5f,0),V(.096f,h,.093f),timber);
            leaf.Box(V(0,1.304f,0),V(span,.042f,.065f),trim);
            leaf.Oval(V(-s*(span*.5f-.122f),.92f,-.083f),V(.052f,.059f,.062f),gold,8,5);
            var slider=shopPanels[i,(s+1)/2]=leaf.Finish("Split leaf",floor,BayStone);
            slider.localPosition=V(s*.5f*span,0,z-.128f);
            var hit=slider.gameObject.AddComponent<BoxCollider>();
            hit.center=V(0,.5f*h,0);hit.size=V(span,h,.092f);
            m.Box(V(s*(span+.052f),.5f*h,z),V(.115f,h,.15f),timber);
        }
        m.Box(V(0,h,z),V(2*span+.26f,.106f,.155f),gold);
        m.Finish("Street and interior joinery",floor,BayStone);
    }
}

public sealed partial class Fernwake
{
    readonly Figure[] shopkeepers=new Figure[5];
    static readonly int[] trades={1,2,3,4,0};
    void MarketTime(float dt)
    {
        // A low glide can clear the lintel. Settle the capsule on the
        // floor before the player starts shopping or uses the sofa.
        if(flying && Inside && !descending)descending=true;
        bay.BayShopTick(Here,Day,dt);
        PostCrowd(dt);
        for(int i=0;i<5;i++)
        {
            var slot=bay.shopFloor[i];
            bool visible=(Here-slot.position).sqrMagnitude<65*65 && Open(i);
            if(visible && shopkeepers[i]==null)
            {
                var where=slot.TransformPoint(V(0,0,2.286f));
                shopkeepers[i]=Neighbor(trades[i],hosts[i],where,bay.facingDoor[i]+180,.956f);
            }
            var person=shopkeepers[i];
            if(person==null)continue;
            if(person.actor.gameObject.activeSelf!=visible)person.actor.gameObject.SetActive(visible);
            if(visible)person.Perform(dt,page==Page.Shop && room==i);
        }
    }
}
