using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class DistantRealms
    {
        void Monsoon()
        {
            var shade=new Material(Resources.Load<Shader>("Cumulus"));
            void Front(Vector3 center,float span,float incline,int count)
            {
                var m=new BayMesh();
                // Sculpt upward cauliflower turrets, with young lobes
                // growing from mature ones toward the prevailing wind.
                for(int i=0;i<count;i++){
                    float a=i*2.398f, h=WindRange(.61f,1.21f)*span;
                    var column=center+Ring(a)*WindRange(.16f,1.18f)*span;
                    int height=RoundToInt(h*incline/(span*.4f))+1;
                    for(int l=0;l<height;l++){
                        var peak=column+V(.094f,.352f,.034f)*span*l;
                        var radius=span*WindRange(.376f,.549f)*(1-l*.46f/height);
                        Color color=new Color(l/(float)height,.12f+.73f*l/height,WindRange(.23f,.71f));
                        Knuckle(m,peak,V(radius*1.21f,radius,radius),a+l,color,.114f);
                        for(int j=0;j<4;j++){
                            var pos=peak+Ring(j*1.57f+a)*radius*.78f+Up(radius*WindRange(.04f,.72f));
                            float size=radius*WindRange(.29f,.58f);
                            Knuckle(m,pos,V(size,size*.93f,size),j+a,color,.17f);
                        }
                    }
                }
                m.Scenery("Monsoon • strata",root,shade,false,false);
            }
            var gleam=new BayMesh();
            void Break(Vector3 foot,float width,float length)
            {
                foreach(var lateral in new[]{Vector3.right,Vector3.forward}){
                    for(int j=0;j<3;j++){
                        var origin=foot+lateral*(j-1)*width*.65f;
                        float w=width/(j+1);
                        var top=origin+Up(length);
                        int i=gleam.Point(origin-lateral*w,V(-1,0,0),snow,.086f);
                        gleam.Point(origin+lateral*w,V(1,0,0),snow,.086f);
                        gleam.Point(top+lateral*w*.47f,V(1,1,length),snow,.086f);
                        gleam.Point(top-lateral*w*.47f,V(-1,1,length),snow,.086f);
                        gleam.Quad(i,i+1,i+2,i+3);
                    }
                }
            }
            Break(V(931,202,-1178),17,112);
            Break(V(1101,172,-1210),29,165);
            Break(V(777,178,-1095),15,113);
            Break(V(1198,202,-1437),27,139);
            gleam.Scenery("Cloudbreak • rainlight",root,new Material(Resources.Load<Shader>("SunRain")),false,false);
            // Keep these beyond the walkable silhouette and away from the
            // sightline to the armillary. A separate low cloud sea keeps
            // parallax below suspended bridges and the pasture.
            Front(V(1340,354,-1124),98,1.74f,5);
            Front(V(1385,443,-1122),67,1.24f,3);
            Front(V(1291,295,-1416),63,.85f,4);
            Front(V(1648,228,-966),177,1.66f,6);
            Front(V(1583,329,-1137),117,2.06f,5);
            Front(V(1430,276,-1274),97,1.04f,4);
            Front(V(1502,310,-961),72,.84f,3);
            Front(V(1726,212,-1397),166,1.07f,5);
            Front(V(1328,201,-693),116,1.41f,4);
            Front(V(827,151,-816),103,.87f,3);
            Front(V(694,82,-1070),54,.28f,5);
            Front(V(1151,134,-1569),86,.38f,4);
            Front(V(1375,162,-1233),96,.37f,3);
            Front(V(964,123,-1491),75,.27f,5);
            Front(V(924,148,-1012),76,.21f,3);
        }
    }
}
