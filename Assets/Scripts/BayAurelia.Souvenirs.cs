using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {

        // The house is visited out of order. Each plinth belongs to a
        // specific physical leaf, not the player's ordinal pickup count.
        Transform houseObjects;
        void Collection(Transform f,BayMesh b,BayMesh m)
        {
            BakeForLin();
            var centre=V(5,0,8.5f);
            b.surface=FinishID.Oak;
            b.Box(centre+V(0,1.59f,.49f),V(5.19f,3.072f,.138f),walnut);
            b.Box(centre+Up(.457f),V(5.174f,.836f,.729f),walnut);
            m.surface=FinishID.Linen;
            m.Box(centre+V(0,2.024f,.421f),V(5.186f,2.286f,.032f),C(0x28615b));
            for(int i=0;i<5;i++)
            {
                var row=centre+V(i-2,0,0);
                Drawers(m,row,.972f,.734f,2);
                foreach(int s in signs)
                {
                    var column=row+V(s*.496f,0,.37f);
                    m.surface=FinishID.Oak;
                    m.Box(column+Up(1.971f),V(.04f,2.089f,.078f),cherry);
                }
            }
            for(int k=0;k<=2;k++)
            {
                var shelf=centre+Up(.87f+1.14f*k);
                b.Box(shelf,V(5.19f,.16f,.78f),cherry);
                m.surface=FinishID.Brass;
                m.Box(shelf+V(0,.036f,-.397f),V(5.19f,.011f,.016f),marigold);
                m.surface=FinishID.Oak;
                m.Box(shelf+V(0,-.048f,-.397f),V(5.255f,.055f,.05f),walnut);
                if(k==2)break;
                for(int n=0;n<5;n++)
                {
                    int i=k*5+n;
                    var piece=new BayMesh();
                    var at=shelf+V(n-2,.081f,0);
                    piece.surface=FinishID.Oak;
                    piece.Pole(at,at+Up(.069f),.341f,.307f,walnut,22);
                    piece.surface=FinishID.Brass;
                    piece.Pole(at+Up(.068f),at+Up(.081f),.314f,.309f,marigold,22);
                    piece.surface=FinishID.Leather;
                    piece.Pole(at+Up(.081f),at+Up(.098f),.293f,.286f,lapis,22);
                    Keepsake(piece,at+Up(.099f),i);
                    souvenirs[i]=piece.Finish("Keepsake "+(i+1),f,warm).gameObject;
                    souvenirs[i].GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
                }
            }
            m.surface=b.surface=FinishID.Auto;
        }

        static void Keepsake(BayMesh m,Vector3 p,int i)
        {
            m.surface=FinishID.Brass;
            void Stand(float h) => m.Pole(p,p+Up(h),.028f,.021f,marigold,12);
            var c=p+Up(.4f);
            switch(i)
            {
                case 0: // A little bridge dial with a thirteen-point bezel.
                    Stand(.23f);
                    m.Pole(c,c-V(0,0,.05f),.308f,.306f,marigold,36);
                    m.surface=FinishID.Porcelain;
                    m.Pole(c-V(0,0,.05f),c-V(0,0,.062f),.279f,.279f,flannel,36);
                    for(int j=0;j<13;j++)
                        m.Box(c+DialPoint(2*PI*j/13)*.242f-V(0,0,.069f),V(.02f,.052f,.014f),ink,Quaternion.Euler(0,0,-360f*j/13));
                    m.Pole(c-V(0,0,.08f),c+V(-.162f,.099f,-.08f),.016f,.007f,piping);
                    m.Pole(c-V(0,0,.08f),c+V(.092f,.078f,-.08f),.016f,.007f,piping);
                    break;
                case 1: // Gilded step pyramid
                    m.surface=FinishID.Stone;
                    for(int j=0;j<11;j++)
                    {
                        m.Box(p+Up(.029f+.057f*j),V(.59f-.05f*j,.054f,.59f-.05f*j),j%2==0?sand:flax,Yaw(11));
                        if(j==8)m.surface=FinishID.Brass;
                    }
                    break;
                case 2:
                    for(int j=-1;j<=1;j++)
                    {
                        var root=p+V(j*.187f,0,j*.068f);
                        float h=j==0?.486f:.237f;
                        m.surface=FinishID.Porcelain;
                        m.Pole(root,root+Up(h),.076f,.039f,flannel,18);
                        float r=j==0?.237f:.152f;
                        m.Oval(root+Up(h),V(r,r*.602f,r),j==0?piping:jade,18,9);
                        for(int k=0;k<6;k++)
                            m.Oval(root+Up(h+r*.449f)+Ring(k*PI/3)*(r*.611f),V(.029f,.017f,.029f),flax);
                    }
                    break;
                case 3: // Pearl and hinged shell
                    Stand(.229f);
                    m.surface=FinishID.Porcelain;
                    for(int k=-5;k<=5;k++)
                    {
                        float a=k*.223f;
                        var hinge=p+V(0,.166f,.026f);
                        m.Pole(hinge,hinge+V(.369f*Sin(a),.507f*Cos(a),.192f),.022f,.054f,k%2==0?flannel:flax,10);
                    }
                    m.Oval(p+V(0,.159f,-.083f),V(.298f,.042f,.229f),flax,18,7);
                    m.Oval(p+V(0,.326f,-.116f),Vector3.one*.149f,C(0xa7e3dd),22,14);
                    break;
                case 4:
                    m.surface=FinishID.Oak;
                    foreach(int s in signs)m.Pole(p+V(s*.214f,0,0),p+V(s*.186f,.538f,0),.043f,.038f,piping,12);
                    m.Box(c,V(.582f,.052f,.055f),piping);
                    m.Box(c+Up(.126f),V(.669f,.05f,.085f),piping);
                    Threading(m,t=>c+V((t-.5f)*.777f,.173f+.051f*Pow(1-2*t,2),0),16,.045f,ink);
                    m.surface=FinishID.Brass;
                    m.Box(c+Up(.068f),V(.075f,.152f,.085f),marigold);
                    break;
                case 5:
                    Stand(.214f);
                    var rootPt=p+Up(.123f);var endPt=p+V(.091f,.722f,0);
                    m.Pole(rootPt,endPt,.014f,.006f,marigold);
                    for(int k=1;k<8;k++)
                    {
                        float t=k/9f;
                        var mid=Vector3.Lerp(rootPt,endPt,t);
                        foreach(int s in signs)
                            m.Pole(mid,mid+V(.16f*s*Sin(PI*t),.129f,.019f),.044f,.009f,jade,9);
                    }
                    break;
                case 6: // Two-handled vessel
                    m.surface=FinishID.Porcelain;
                    m.Pole(p,p+Up(.181f),.134f,.171f,lapis,22);
                    m.Oval(p+Up(.243f),V(.208f,.206f,.208f),lapis,22,12);
                    m.Pole(p+Up(.377f),p+Up(.559f),.143f,.087f,lapis,20);
                    m.surface=FinishID.Brass;
                    m.Pole(p+Up(.559f),p+Up(.616f),.122f,.131f,marigold,22);
                    foreach(int s in signs)
                        Threading(m,t=>p+V((.151f+.149f*Sin(t*PI)-t*.064f)*s,.287f+t*.252f,0),23,.018f,marigold);
                    break;
                case 7:
                    Stand(.65f);
                    for(int k=0;k<3;k++)
                    {
                        var a=c+Up(.164f*(k-1));
                        m.surface=FinishID.Copper;
                        Threading(m,t=>a+Ring(t*2*PI)*.214f,24,.025f,cherry);
                        m.surface=FinishID.Glow;
                        m.Oval(a+V(0,0,-.207f),Vector3.one*.046f,glow);
                    }
                    break;
                case 8:
                    Stand(.346f);
                    m.surface=FinishID.Porcelain;
                    for(int j=0;j<6;j++)
                    {
                        var axis=DialPoint(j*PI/3);
                        var along=DialPoint(j*PI/3+PI*.5f);
                        m.Pole(c,c+axis*.345f,.044f,.015f,C(0x84cded));
                        foreach(int s in signs)
                            m.Pole(c+axis*.173f,c+axis*.266f+along*(s*.091f),.021f,.013f,flannel);
                    }
                    m.Oval(c,Vector3.one*.075f,flannel);
                    break;
                case 9:
                    Stand(.416f);
                    m.Oval(c,Vector3.one*.116f,glow);
                    for(int k=0;k<4;k++)
                    {
                        var q=Quaternion.Euler(17+k*28,28,15+k*27);
                        Threading(m,t=>c+q*Ring(t*2*PI)*(.231f+.034f*k),33,.009f,marigold);
                        m.Oval(c+q*Ring(k)*(.231f+.034f*k),Vector3.one*.043f,jade);
                    }
                    break;
            }
        }

        void HomeTick(Vector3 p,int leaves,float hour)
        {
            BreakfastTick(p,hour);
            // Large fixed meshes keep their collision. This only affects drawers,
            // stitching and small props that disappear behind the street façade.
            float distance=(p-AureliaStudy).sqrMagnitude;
            bool visible=distance<(houseObjects.gameObject.activeSelf?39*39:33*33);
            if(houseObjects.gameObject.activeSelf!=visible)houseObjects.gameObject.SetActive(visible);
            int onShelf=visible?leaves:0;
            if(previous!=onShelf)
            {
                previous=onShelf;
                for(int k=0;k<souvenirs.Length;k++)souvenirs[k].SetActive((onShelf&(1<<k))!=0);
            }
        }
    }
}
