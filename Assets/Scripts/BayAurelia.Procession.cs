using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;

public sealed partial class BayIsland
{
    sealed partial class BellTown
    {
        void ProcessionalStair()
        {
            // Match the 23 m grade in AureliaGrade. Formerly the pitched solid
            // rail cut through the stepped cheeks and both rendered at x=4.42.
            // One continuous coping now sits on a separate masonry stringer.
            const int count=58;
            const float run=23f/count, axis=4.16f;
            var a=V(0,4.127f,-297);
            var b=V(0,AureliaGate.y,-274);
            var q=Quaternion.LookRotation(b-a);
            float length=(b-a).magnitude;
            var mid=(a+b)*.5f;
            var stone=new BayMesh();
            void Bed(Vector3 top,float width,float span,Quaternion rot)
            {
                Block(town,top-rot*Up(.19f),V(width,.38f,span),rot);
                town.GetChild(town.childCount-1).gameObject.layer=TerrainLayer;
            }
            Bed(mid,8.32f,length+.024f,q);
            // Level, paved return to the door sill. Preserve the overlap of
            // solid beds below, but stop visible stone before the oak floor.
            var landing=b+V(0,0,1.91f);
            Bed(landing,11.38f,3.86f,Quaternion.identity);
            stone.Box(landing-Up(.162f),V(11.38f,.32f,3.82f),sand);
            for(int k=0;k<5;k++)
            for(int i=-3;i<=3;i++)
            {
                var p=b+V(i*1.626f,0,(k+.5f)*.764f);
                stone.Box(p,V(1.61f,.018f,.75f),(k+i)%2==0?bone:C(0xf6d7ac));
                if(Abs(i)==2)stone.Box(p+Up(.013f),V(.29f,.012f,.29f),azur,Yaw(45));
            }

            for(int k=0;k<count;k++)
            {
                // Treads centred exactly on the smooth walking surface.
                var step=Vector3.Lerp(a,b,(k+.5f)/count);
                stone.Box(step-Up(.23f),V(8.27f,.46f,run),k%2==0?bone:C(0xf4d4a9));
                stone.Box(step+V(0,-.04f,-run*.5f),V(7.79f,.086f,.056f),sand);
                foreach(int s in signs)
                {
                    stone.Box(step+V(2.26f*s,.004f,0),V(.116f,.012f,run),azur);
                    stone.Box(step+V(2.38f*s,.004f,0),V(.047f,.012f,run),brass);
                }
            }
            foreach(int s in signs)
            {
                var center=mid+Vector3.right*(axis*s);
                void Course(float y,float h,float w,Color color)
                    =>stone.Box(center+Up(y),V(w,h,length),color,q);
                Course(-1.19f,2.39f,.52f,sand);
                Course(.085f,.19f,.62f,bone);
                Course(.244f,.072f,.54f,brass);
                Course(1.04f,.09f,.45f,cider);
                Course(1.145f,.132f,.61f,bone);
                Block(town,center+Up(.44f),V(.59f,1.44f,length),q);
                for(int j=0;j<=40;j++)
                {
                    var foot=Vector3.Lerp(a,b,j/40f)+Vector3.right*(axis*s);
                    if(j%10==0)
                    {
                        stone.Box(foot+Up(.255f),V(.748f,2.45f,.754f),sand);
                        stone.Box(foot+Up(1.46f),V(.844f,.14f,.85f),bone);
                        stone.Box(foot+Up(1.345f),V(.778f,.072f,.78f),brass);
                        stone.Box(foot+V(0,.78f,-.389f),V(.29f,.29f,.041f),azur,Quaternion.Euler(0,0,45));
                        Lantern(stone,foot+Up(1.873f));
                        Block(town,foot+Up(.85f),V(.76f,2.77f,.76f));
                    }
                    else
                    {
                        stone.Pole(foot+Up(.22f),foot+Up(.48f),.17f,.087f,bone,8);
                        stone.Pole(foot+Up(.48f),foot+Up(.68f),.087f,.142f,sand,8);
                        stone.Pole(foot+Up(.68f),foot+Up(1.06f),.142f,.097f,bone,8);
                    }
                }
            }
            stone.Finish("Processional stair • carved alabaster and bronze",town,paint);
        }
    }
}
