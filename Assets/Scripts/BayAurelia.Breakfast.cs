using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    // Dog Ear local (1.37,1.01,3.385). The front edge is close enough to
    // leave the board on the counter from Ada's side of it.
    internal static readonly Vector3 LinCounter=V(-11.385f,5.15f,-335.63f);
    internal const float BreadReady=5.70f, BreadLeft=5.73f;
    internal Transform Breakfast=>aurelia.delivery;

    sealed partial class BellTown
    {
        internal Transform delivery;
        Transform openedBread;

        Transform BreadBoard(bool opened)
        {
            var m=new BayMesh{surface=FinishID.Oak};
            m.Box(Up(.011f),V(.49f,.021f,.281f),cherry);
            m.Box(Up(.023f),V(.49f,.005f,.281f),cider);
            m.surface=FinishID.Linen;
            Color Stripe(float u,float v)
            {
                float a=Abs(u-.5f);
                return a>.289f && a<.356f || Abs(a-.412f)<.022f?piping:flannel;
            }
            if(opened)
            {
                SplitCrust(m,V(-.023f,.021f,0),.42f,true);
                for(int i=0;i<3;i++)
                {
                    var p=V(-.058f,.009f+.014f*i,.278f);
                    m.Box(p,V(.292f,.018f,.154f),flax,Yaw(-4*i));
                }
                Fabric(m,37,9,(u,v)=>V(-.06f+(u-.5f)*.302f,.048f+.023f*Sin(u*PI)*Sin(v*PI),.361f-.17f*v),Stripe);
                m.surface=FinishID.Iron;
                m.Box(V(.064f,.005f,.391f),V(.22f,.011f,.026f),C(0xc4bdb9),Yaw(4));
                m.surface=FinishID.Oak;
                m.Box(V(.217f,.009f,.38f),V(.114f,.018f,.029f),cherry,Yaw(4));
                m.surface=FinishID.Bread;
                for(int k=0;k<16;k++)
                    m.Oval(V(.098f+.111f*Sin(31*k),.028f,-.089f+.032f*Cos(3*k)),V(.006f,.003f,.005f),marigold,6,4);
            }
            else
            {
                SplitCrust(m,Up(.024f));
                m.Box(Up(.027f),V(.395f,.004f,.245f),flax);
                // Roll two edges of the linen around the loaf. Leave the
                // scored ridge and the warm crust visible between the folds.
                foreach(int s in signs)
                {
                    Vector3 Fold(float u,float v)
                    {
                        float a=v*2.25f,height=.112f*(.812f-.168f*Cos(2*PI*u));
                        return V((u-.5f)*.399f,.028f+height*(1-Cos(a))+.005f*Sin(u*33),
                            s*(.058f+.071f*Sin(a*1.406f)+.007f*Sin(26*u)));
                    }
                    Fabric(m,46,12,Fold,Stripe,s>0);
                    Threading(m,t=>Fold(t,.99f),46,.0041f,piping);
                }
            }
            return m.Finish(opened?"Lin's breakfast":"Ada's split loaf",town,warm);
        }

        void BakeForLin()
        {
            delivery=BreadBoard(false);
            openedBread=BreadBoard(true);
            openedBread.SetPositionAndRotation(LinCounter,Yaw(-90));
            delivery.gameObject.SetActive(false);
            openedBread.gameObject.SetActive(false);
        }

        // Time of day owns both props, including on reload, a skipped night,
        // a rapid approach or a clock jump during the final chapter.
        void BreakfastTick(Vector3 player,float hour)
        {
            bool near=(player-LinCounter).sqrMagnitude<49*49;
            bool complete=near && hour>=7.45f && hour<22;
            if(openedBread.gameObject.activeSelf!=complete)openedBread.gameObject.SetActive(complete);
            if(hour>=5 && hour<BreadLeft && near)return; // follows Ada instead
            bool wrapped=near && hour>=BreadLeft && hour<7.45f;
            if(delivery.gameObject.activeSelf!=wrapped)delivery.gameObject.SetActive(wrapped);
            if(wrapped)delivery.SetPositionAndRotation(LinCounter,Yaw(-90));
        }
    }
}
