using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class BayIsland
{
    sealed partial class CanopyWalk
    {
        // Follow the uphill side of the route. Keep the old bridge, riverbank,
        // thresholds, plots and the camera's line down each street unobstructed.
        void Windbreaks()
        {
            var bed=new BayMesh();
            void Plant(Vector3 p,float height,int kind,float radius,int count,bool forest=false)
            {
                TreeAt(p,height,kind);
                for(int j=0;j<count;j++){
                    var v=p+Ring(j*2.399f)*J(.21f,radius);
                    var q=forest?Soil(v.x,v.z):V(v.x,p.y,v.z);
                    Tuft(bed,q,J(.23f,.62f),Color.Lerp(C(0x4f7c44),C(0xc6b958),J(.01f,.85f)),j%5==1);
                }
            }
            foreach(int s in sides){
                foreach(int i in new[]{0,1,2,3,4}){
                    float x=s*J(9.8f,18.3f),z=J(-405,-390);
                    var foot=Soil(x,z);
                    if(foot.y>1.5f)Plant(foot,J(6.3f,12.8f),i%3,3.4f,70,true);
                }
                for(int j=0;j<29;j++){
                    var p=Soil(s*J(55,93),J(-386,-288));
                    if(p.y<4 || Abs(p.z+333)<9||Abs(p.z+360)<7||Abs(p.z+312)<9||s<0&&p.z> -328)continue;
                    Plant(p,J(7,16),j%3,3.65f,22,true);
                }
            }
            foreach(var v in new[]{V(-4.66f,4.05f,-343.41f),V(4.73f,4.05f,-356.55f),V(4.71f,4.05f,-330.76f),V(-5.33f,4.05f,-369.63f)}){
                Plant(v,6.48f,v.x>0?1:0,.66f,34);
            }
            Batch(bed,"Aurelia • quince and lakeside coppice",bough,false,false);
            bed=new();
            foreach(var v in new[]{V(18.91f,6.59f,-2.16f),V(18.83f,6.46f,8.73f),V(18.94f,7.12f,19.77f),V(25.48f,8,35.64f),V(31.61f,7.5f,29.5f)}){
                var p=Ground(v.x,v.z);
                if(p.y>1)Plant(p,v.y,6,.73f,36);
            }
            for(int j=0;j<46;j++){
                var p=Ground(J(44,88),J(-6,39));
                if(p.y<2||Abs(p.z-23)<4.65f)continue;
                Plant(p,J(6.6f,12),j%2==1?6:0,.66f,16);
            }
            // Sun on the upper roofs, deep trellis shade on the rear lane.
            var joinery=new BayMesh{surface=FinishID.Oak};
            for(int k=0;k<3;k++){
                float z=3+8.05f*k;
                float h=Ground(25.7f,z).y+3.63f;
                for(int n=0;n<6;n++)
                    joinery.Box(V(31.96f,h,z+1.32f*n-1.23f),V(3.54f,.132f,.127f),timber);
                for(int j=0;j<27;j++){
                    float u=J(-2.54f,2.54f);
                    var a=V(30.39f,h+.136f,z+u);
                    var d=V(J(.42f,2.81f),-.26f,Sin(j*1.73f)*.22f);
                    Limb(joinery,a,a+.53f*d+Up(.41f),a+d,.042f,.024f,jade,3,5);
                    for(int n=0;n<5;n++){
                        var tip=a+d*n*.22f+Up(.19f*Sin(n*.77f));
                        SprayCard(bed,tip,V(.33f,-J(.07f,.39f),.251f*Cos(n)),V(.16f,.24f,.45f),Up(1),j%3==2?C(0x95ac50):C(0x4e8137),n%2);
                    }
                }
            }
            Batch(joinery,"Quay • vine bower",surface,true);
            Batch(bed,"Salt wind • vine runners",bough,true);
            bed=new();
            for(int j=0;j<55;j++){
                float x=J(-1372,-1283),z=J(465,518);
                if(Abs(x+1330)<11||Roadside(x,z,out _) <12)continue;
                var p=Soil(x,z);
                if(p.y>3)Plant(p,J(6,15),j%4,2.87f,33,true);
            }
            for(int j=0;j<1850;j++){
                float z=J(492,530),u=(z-501)/48.5f;
                float dx=4.3f*Sin(2*PI*u)*Sin(PI*u);
                float x=-1330-dx+sides[j%2]*J(5.22f,13.2f);
                if(Abs(x+1340)<7&&z>517||z<499&&z>494||Abs(x+1316)<3&&z>519)continue;
                var p=Soil(x,z);
                Tuft(bed,p,J(.15f,.65f),Color.Lerp(leaf,C(0xe2ad52),PerlinNoise(x*.23f,z*.12f)),j%13==2);
            }
            Batch(bed,"Lionwind • orchards in the windbreak",bough,false,false);
            bed=new();
            foreach(var spot in new[]{Slip+V(-3.33f,13.78f,14.54f),Slip+V(-18.87f,10.38f,6.18f),Slip+V(24.9f,6.95f,8.7f),Slip+V(-41.91f,6.95f,15.03f)}){
                TreeAt(spot,4.62f,6,false);
                for(int j=0;j<120;j++)
                    Tuft(bed,spot+V(J(-1.77f,1.68f),-.12f,J(-2.38f,2.63f)),J(.26f,.91f),C(0x84ad46),j%3!=1);
            }
            Batch(bed,"Dry docks • green roofs",bough,true);
            Cuttings();
        }

        // Faulted column groups with irregular, sloping cap planes. Sharper
        // where newly split, broken foot slopes along the old pass.
        void Cuttings()
        {
            var talus=new BayMesh{surface=FinishID.Slate};
            for(int i=0;i<72;i++){
                float a=J(954,1272);
                float z=a<1100?-560-(a-935)*.667f:-670+(a-1100)*.25f;
                z+=sides[i%2]*J(36,115);
                float rise=J(9,23)+24*PerlinNoise(a*.021f,z*.023f);
                if(Roadside(a,z,out _)<30)continue;
                var axis=Ring(a*.348f);
                for(int j=0;j<8;j++){
                    var w=V(a,0,z)+Ring(j*2.39f)*J(2,16);
                    if(Roadside(w.x,w.z,out _)<19)continue;
                    var p=Soil(w.x,w.z);
                    float h=rise*J(.37f,1.17f);
                    float r=J(2.75f,6.3f);
                    var lean=axis*h*.097f;
                    var col=Color.Lerp(C(0x343048),C(0x865142),J(.02f,.81f));
                    var lip=p+Up(h)+lean;
                    talus.Pole(p-Up(9),lip,r*1.44f,r,col,7,col*1.24f);
                    talus.Pole(lip,lip+Up(J(.33f,1.83f))+.13f*lean,r,r*.83f,C(0xaf8065),7);
                    var joint=p+Up(.78f*h)+.78f*lean;
                    talus.Pole(joint,joint+Up(.26f),r*1.122f,r*1.128f,col*.57f,7);
                    talus.Oval(p+Up(1),V(r*1.83f,J(3,7),r*1.63f),col*.84f,8,4,.32f);
                }
            }
            Batch(talus,"Glassback • columns and scree",surface,true,true,true);
        }
    }
}
