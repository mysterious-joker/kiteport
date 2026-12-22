using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

internal sealed partial class Lionwind
{
    // Seven bays lie on the mill road. Leave the final six metres
    // entirely open beneath the eaves to connect to the grand stair hall.
    readonly Transform[] remounts=new Transform[3], plume=new Transform[3];
    void Wings()
    {
        foreach(int side in Mirror)
        {
            for(int j=0;j<8;j++)
            {
                float z=-21+j*6;
                GalleryArch(V(19*side,0,z),side);
                if(j==7)continue;
                bool entrance=(j%2==0);
                Portal(V(24*side,0,z),6,5.97f,1,cut,entrance,!entrance,.47f);
                Portal(V(38*side,0,z),6,5.97f,1,cut,false,true,.47f);
            }
            foreach(float z in new[]{-24f,0,18})
                Portal(V(31*side,0,z),14,5.94f,0,cut,true,false,.51f);
            // Oak tie beams pin the feet of the slate roof. Keep the passage
            // at z 18..24 open to the main front on the north side.
            for(int j=0;j<9;j++)
            {
                float z=-24+6*j;
                var foot=V(19*side,0,z);
                Box(foot+V(0,1.46f,0),.87f,2.92f,.81f,sill,true);
                Box(foot+V(0,.26f,0),1.25f,.52f,1.12f,cut);
                Post(foot+V(-.36f*side,.53f,0),1.99f,.34f,.263f,cap,10);
                Box(foot+V(0,2.69f,0),1.15f,.31f,1.14f,capstone);
                Box(V(31*side,5.63f,z),14,.34f,.273f,oak);
                if(j==8)continue;
                foreach(int end in Mirror)
                {
                    var a=V((31+6.94f*end)*side,4.23f,z);
                    Bent(a,a+V(-1.58f*side*end,1.4f,0),.18f,clay);
                }
            }
            Slab(28.4f*side-9.82f,28.4f*side+9.82f,-24,23.8f,6,cut,.22f);
            Cornice(5.68f,19.64f,47.78f,V(28.4f*side,0,-.1f));
            WingSlate(side);
            Finish(side<0?"West gallery • remounts and coaches":"East gallery • smiths and ordnance");
            for(int j=0;j<70;j++)
            {
                var pos=V(31*side,.005f,-23.64f+j*.594f);
                Box(pos,13.74f,.022f,.583f,j%3==0?sill:course);
            }
            Detail("Wing • worn flags",V(31*side,0,0),53);
        }
        HorseCourt();
        WainCourt();
        ForgeCourt();
    }

    void GalleryArch(Vector3 foot,int side)
    {
        // Shape the void between two imposts. The top has a broad horizontal
        // shadow line to visually carry the pale entablature over the arcade.
        for(int j=0;j<16;j++)
        {
            float a=j*PI/16,c=(j+1)*PI/16;
            var o=foot+V(0,2.84f,0);
            Vector3 Ray(float t)=>V(0,Sin(t),Cos(t));
            var v=o+Ray(a)*2.61f;var w=o+Ray(c)*2.61f;
            var u=V(v.x,5.89f,v.z);var z=V(w.x,5.89f,w.z);
            var x=V(.38f,0,0);
            b.Face(v-x,u-x,z-x,w-x,cut);
            b.Face(w+x,z+x,u+x,v+x,cut);
            b.Face(v-x,w-x,w+x,v+x,sill);
            var turn=Quaternion.Euler(90-(a+c)*90/PI,0,0);
            var low=o+Ray((a+c)*.5f)*2.71f;
            b.Box(low,V(1.06f,.365f,.515f),j%2==0?course:cap,turn);
            Solid(low,V(.95f,.365f,.517f),turn);
        }
        for(int s=-1;s<=1;s+=2)
            Box(foot+V(0,4.36f,s*2.792f),.76f,2.97f,.414f,cut,true);
        var lamp=foot+V(2.54f*side,3.86f,0);
        Post(lamp,1.94f,.023f,.021f,dusk,7);
        Post(lamp,.47f,.16f,.23f,fire,6);
        Post(lamp+V(0,.46f,0),.18f,.297f,.063f,slate,6);
        Post(lamp-V(0,.15f,0),.16f,.045f,.197f,dusk,6);
    }

    void WingSlate(float side)
    {
        var ridge=V(28.5f*side,11.48f,-3);
        var cover=new BayMesh();
        foreach(int s in Mirror)
        {
            var a=V(18.04f*side,6.03f,-.2f+s*24.28f);
            var c=V(38.96f*side,6.03f,-.2f+s*24.28f);
            var peak=ridge+V(0,0,s*13.65f+2.8f);
            var end=ridge+V(0,0,-s*13.65f+2.8f);
            int v=cover.Point(a,V(0,1,s*.52f).normalized,slate);
            cover.Point(c,V(0,1,s*.52f).normalized,slate);
            cover.Point(peak,V(0,1,s*.52f).normalized,slate);
            if(s*side<0)cover.Tri(v+1,v,v+2);
            else cover.Tri(v,v+1,v+2);
            Bent(peak,a,.174f,lead);Bent(peak,c,.174f,lead);
            Post(peak,.78f,.091f,.037f,brasswork,8);
            Blob(peak+V(0,.81f,0),.125f,.173f,.125f,brasswork,7);
            float x=28.5f*side+s*10.46f;
            Vector3 edge=V(x,6.03f,-.2f);
            Vector3 run=V(0,0,24.28f);
            if(s>0)cover.Face(edge+run,edge-run,end,peak,slate);
            else cover.Face(edge-run,edge+run,end,peak,slate);
            for(int k=-8;k<=8;k++)
                Bent(edge+V(0,0,k*1.61f),V(ridge.x,ridge.y+.04f,-.2f+1.61f*k),.059f,lead*.84f);
        }
        Bent(V(ridge.x,ridge.y,-13.85f),V(ridge.x,ridge.y,13.45f),.22f,lead);
        cover.Finish("Slate • stable hip",root,paint,true);
    }

    void HorseCourt()
    {
        for(int k=0;k<4;k++)
        {
            var p=V(-37.26f,0,-21.6f+6*k);
            Box(p+V(2.93f,.63f,0),6.24f,1.23f,.146f,oak,true);
            for(int j=0;j<15;j++)Box(p+V(.21f+.404f*j,.71f,0),.389f,1.36f,.168f,clay*(.94f+.1f*(j%2)));
            Box(p+V(2.94f,1.39f,0),6.27f,.111f,.245f,umber);
            Post(p+V(6,0,0),1.71f,.157f,.157f,oak);
            Blob(p+V(6,1.72f,0),.163f,.15f,.163f,brasswork);
            if(k==3)continue;
            var center=p+V(3.89f,0,3);
            Box(center+V(0,.035f,0),4.63f,.061f,4.21f,C(0xaa8549));
            for(int j=0;j<145;j++)
            {
                var a=center+V(MRange(-2.29f,2.07f),.074f,MRange(-2.02f,1.96f));
                var end=a+Ring(j*2.41f)*.394f;
                Bent(a,end,.018f,j%3==0?capstone:course);
                Bent(a,end+V(.063f,.015f,.118f),.025f,j%2==0?clay:course);
            }
            var rack=center+V(-3.57f,0,0);
            for(int j=-3;j<=3;j++)
                Bent(rack+V(.111f,.392f,j*.38f),rack+V(.76f,1.451f,j*.38f),.067f,clay);
            Box(rack+V(.76f,1.45f,0),.1f,.121f,2.6f,oak);
            Box(rack+V(.41f,.85f,0),.123f,.1f,2.6f,oak);
            Box(rack+V(.112f,.412f,0),.37f,.132f,2.62f,clay);
            foreach(int edge in Mirror)
            {
                Post(rack+V(.101f,0,1.18f*edge),.472f,.093f,.078f,oak);
                Bent(rack+V(-.79f,1.43f,1.19f*edge),rack+V(.73f,1.43f,1.19f*edge),.121f,oak);
                Bent(rack+V(-.79f,.66f,1.18f*edge),rack+V(.17f,1.43f,1.18f*edge),.112f,clay);
            }
            for(int j=0;j<6;j++)
                Blob(rack+V(.244f,1.17f,-.94f+j*.374f),.329f,.39f,.235f,C(0xc79a4c),8,.15f);
            Solid(rack+V(.19f,.81f,0),V(.93f,1.41f,2.52f));
            Box(center+V(2.162f,1.39f,-3.004f),.152f,.39f,.571f,oak);
            Box(center+V(2.261f,1.39f,-3.004f),.048f,.256f,.449f,brasswork);
            for(int j=0;j<=k;j++)
                Box(center+V(2.301f,1.39f,-3.004f+(j-.5f*k)*.088f),.041f,.112f,.033f,umber);
            for(int j=0;j<16;j++)
            {
                float z=-.61f+j*.153f;
                Box(center+V(2.369f,.421f,z),.04f,.707f,.142f,j%3==0?clay:oakGate);
            }
            foreach(int s in Mirror)
            {
                Box(center+V(2.015f,.423f,.53f+1.076f*s),.812f,.841f,.091f,ironGate);
                Box(center+V(2.36f,.434f+s*.32f,.53f),.11f,.094f,2.52f,umber);
            }
            Box(center+V(2.019f,.421f,.53f),.68f,.812f,2.43f,oak,true);
            Box(center+V(2.019f,.841f,.53f),.79f,.1f,2.52f,clay);
            Box(center+V(2.019f,.897f,.53f),.61f,.026f,2.38f,C(0x77918c));
            Solid(center+V(0,.78f,0),V(2.21f,1.55f,.87f));
        }
        for(int k=0;k<3;k++)
        {
            var rack=V(-24.27f,1.74f,-18+k*6);
            Box(rack,.106f,.68f,1.9f,clay);
            for(int s=-1;s<=1;s+=2)
            {
                var hook=rack+V(-.134f,.17f,s*.52f);
                b.Pole(hook,hook+V(-.219f,0,0),.043f,.068f,brasswork);
                Vector3 Rope(int n)=>hook+V(-.09f,-.42f+.51f*Sin(n*PI/12),.189f*Cos(n*PI/12));
                for(int i=0;i<24;i++)Bent(Rope(i),Rope(i+1),.038f,umber);
                Box(hook+V(-.09f,-.89f,0),.067f,.15f,.129f,brasswork);
            }
        }
        Detail("Straw and bridle racks",V(-31,0,-11),87);
        for(int k=0;k<3;k++)
            Remount(k,V(-33.37f,.061f,-18.6f+k*6),k==0?C(0x8f4f2e):k==1?C(0xd7cec1):C(0x3b302d));
    }

    // The long axis of a standing remount is +X. Join ears, forelock,
    // muzzle and bridle to the poll so the whole head dips to the trough.
    void Remount(int k,Vector3 p,Color coat)
    {
        var mane=coat*.43f;
        // Profile stations are given as x, mid-height, half-height, half-girth.
        void Loft(Vector3 o,Vector4[] stations)
        {
            for(int i=1;i<stations.Length;i++)
            {
                Vector3 Section(Vector4 a,float t)=>o+V(a.x,a.y+a.z*Cos(t),a.w*Sin(t));
                for(int j=0;j<14;j++)
                {
                    float a=j*PI/7,c=(j+1)*PI/7;
                    var left=stations[i-1];var right=stations[i];
                    b.Face(Section(left,a),Section(left,c),Section(right,c),Section(right,a),
                        coat*(.93f+.089f*Cos(a)));
                }
            }
        }
        Loft(p,new Vector4[]{
            new(-1.19f,1.26f,.025f,.026f),new(-1.1f,1.23f,.312f,.246f),
            new(-.851f,1.24f,.412f,.364f),new(-.61f,1.259f,.343f,.332f),
            new(-.312f,1.211f,.37f,.372f),new(.112f,1.21f,.39f,.392f),
            new(.395f,1.226f,.447f,.361f),new(.689f,1.25f,.385f,.31f),
            new(.796f,1.31f,.23f,.244f),new(.845f,1.3f,.018f,.015f)});
        foreach(int s in Mirror)
        {
            for(int j=-1;j<=1;j+=2)
            {
                bool hind=j<0;
                var a=p+V(hind?-.85f:.501f,1.27f,s*.185f);
                var knee=a+V(hind?.22f:-.025f,-.482f,0);
                var hock=knee+V(hind?-.312f:.035f,-.332f,0);
                var ankle=p+V(hock.x-a.x+(hind?-.74f:.505f)+.073f*s,.168f,s*.188f);
                b.Pole(a,knee,.187f,.106f,coat);
                b.Pole(knee,hock,.113f,.065f,coat);
                Blob(hock,.081f,.095f,.072f,coat);
                b.Pole(hock,ankle,.058f,.043f,k==1?course:mane);
                Blob(ankle,.061f,.072f,.059f,mane);
                b.Pole(ankle,ankle+V(.044f,-.088f,0),.051f,.072f,k==0?marl:mane);
                Post(ankle+V(.047f,-.165f,0),.1f,.101f,.073f,ironGate);
            }
        }
        if(k!=1)
        {
            // The blanket drapes over the flanks without closing the leg gap.
            var saddle=p+V(-.13f,1.57f,0);
            var color=k==0?jadeSilk:imperial;
            Box(saddle,.924f,.091f,.597f,color);
            for(int s=-1;s<=1;s+=2)
            {
                var q=Quaternion.Euler(-s*17,0,0);
                b.Box(saddle+V(0,-.243f,s*.36f),V(.931f,.549f,.048f),color,q);
                b.Box(saddle+V(0,-.46f,s*.438f),V(.93f,.039f,.049f),brasswork,q);
                Blob(saddle+V(0,-.263f,s*.395f),.091f,.091f,.03f,cap,9);
            }
        }
        var poll=p+V(.918f,1.954f,0);
        b.Pole(p+V(.52f,1.43f,0),poll,.331f,.163f,coat,14);
        for(int j=0;j<12;j++)
        {
            var t=j/12f;
            var q=Vector3.Lerp(p+V(.262f,1.58f,0),poll-V(.086f,-.087f,0),t);
            b.Pole(q,q+V(-.06f,.013f,.21f-.072f*t),.09f,.039f,mane,7);
        }
        Finish("Imperial remount");
        Loft(Vector3.zero,new Vector4[]{
            new(-.127f,-.03f,.061f,.063f),new(.041f,-.03f,.212f,.184f),
            new(.183f,-.02f,.199f,.135f),new(.355f,-.161f,.132f,.116f),
            new(.55f,-.285f,.118f,.129f),new(.594f,-.29f,.08f,.09f),
            new(.621f,-.294f,.023f,.026f)});
        for(int s=-1;s<=1;s+=2)
        {
            b.Pole(V(0,.103f,s*.091f),V(-.04f,.346f,s*.134f),.077f,.009f,coat,8);
            Blob(V(.176f,.031f,s*.139f),.044f,.033f,.026f,ironGate);
            b.Pole(V(.086f,.117f,s*.139f),V(.239f,.039f,s*.131f),.031f,.018f,coat*.69f,8);
            b.Pole(V(.523f,-.337f,s*.111f),V(.61f,-.319f,s*.081f),.008f,.005f,mane,6);
            Blob(V(.194f,.04f,s*.155f),.01f,.009f,.008f,cap);
            Blob(V(.557f,-.257f,s*.123f),.029f,.019f,.012f,mane);
            Bent(V(.047f,.096f,s*.161f),V(.445f,-.234f,s*.137f),.023f,oakGate);
            Blob(V(.114f,.04f,s*.168f),.033f,.037f,.019f,copperGate);
        }
        b.Pole(V(.448f,-.21f,-.136f),V(.448f,-.21f,.136f),.022f,.022f,oakGate);
        remounts[k]=Finish("Bridle and poll");
        remounts[k].localPosition=poll;
        for(int j=-1;j<=1;j++)b.Pole(V(.023f,0,0),V(-.169f+.044f*j,-.873f,.065f*j),.073f,.031f,mane);
        plume[k]=Finish("Horsehair");plume[k].localPosition=p+V(-1.101f,1.42f,0);
    }


    void Wheelwright(Vector3 p,float r,Color wood)
    {
        Vector3 Rim(float k,float radius)=>p+V(0,Cos(k*PI/16),Sin(k*PI/16))*radius;
        for(int j=0;j<32;j++)
        {
            Bent(Rim(j,r*.94f),Rim(j+1,r*.94f),.077f,wood);
            Bent(Rim(j,r),Rim(j+1,r),.054f,ironGate);
            if(j%2==0)b.Pole(p,Rim(j,r*.94f),.034f,.019f,wood,6);
        }
        b.Pole(p-V(.143f,0,0),p+V(.143f,0,0),.121f,.121f,brasswork,10);
    }
    void WainCourt()
    {
        for(int j=0;j<2;j++)
        {
            var p=V(-34.59f+j*6.84f,0,9.8f+j*1.5f);
            var livery=j==0?imperial:jadeSilk;
            Box(p+V(0,.811f,0),1.96f,.14f,3.92f,umber);
            Box(p+V(0,1.2f,0),1.67f,.708f,2.35f,livery);
            Box(p+V(0,1.57f,0),1.73f,.07f,2.41f,brasswork);
            Box(p+V(0,2.55f,0),1.92f,.21f,2.58f,umber);
            Box(p+V(0,2.45f,0),1.91f,.081f,2.59f,copperGate);
            Solid(p+V(0,1.48f,0),V(2.12f,2.25f,3.61f));
            Solid(p+V(0,.68f,-2.77f),V(1.44f,.4f,2.59f));
            for(int s=-1;s<=1;s+=2)
            {
                var seat=p+V(0,1.57f,.781f*s);
                Box(seat,1.57f,.18f,.602f,imperial);
                Box(seat+V(0,.287f,s*.251f),1.49f,.58f,.167f,clay);
                Box(p+V(s*.833f,1.22f,0),.107f,.679f,1.03f,brasswork);
                Box(p+V(s*.862f,1.22f,0),.103f,.598f,.953f,livery);
                Blob(p+V(s*.942f,1.22f,0),.054f,.19f,.137f,brasswork,9);
                Bent(p+V(.63f*s,.51f,-4.18f),p+V(.7f*s,.82f,-1.58f),.111f,clay);
                var lamp=p+V(1.013f*s,1.44f,-1.19f);
                Post(lamp,.39f,.116f,.126f,fire,6);
                Post(lamp+V(0,.39f,0),.17f,.17f,.028f,brasswork,6);
                var axle=p+V(0,s>0?.823f:.666f,s*1.453f);
                b.Pole(axle+V(-1.17f,0,0),axle+V(1.17f,0,0),.061f,.061f,ironGate);
                for(int t=-1;t<=1;t+=2)
                {
                    Wheelwright(axle+V(1.14f*t,0,0),axle.y-.019f,livery);
                    Post(p+V(t*.794f,1.59f,s*1.105f),.911f,.056f,.051f,umber);
                    Post(p+V(t*.834f,1.59f,s*.52f),.911f,.033f,.033f,copperGate);
                }
            }
            Box(p+V(0,1.3f,-1.61f),1.41f,.95f,.61f,oakGate);
            Box(p+V(0,1.76f,-1.64f),1.53f,.16f,.645f,imperial);
        }
        Detail("Governor’s berlin and courier coach",V(-31,0,9),80);
    }

    void ForgeCourt()
    {
        // Broad soot crown tapers to the one chimney between the wings.
        var firepit=V(36.77f,0,-11.65f);
        Box(firepit+V(0,.469f,0),1.754f,.936f,4.29f,escarp,true);
        Box(firepit+V(0,1.841f,0),.524f,2.01f,4.29f,ironGate,true);
        for(int i=0;i<7;i++)
            Box(firepit+V(-.16f,2.39f+.318f*i,0),1.9f-.165f*i,.328f,4.62f-.523f*i,escarp*(.55f+i*.062f));
        Box(firepit+V(-.17f,7.42f,0),.92f,6.07f,1.33f,escarp,true);
        Box(firepit+V(-.17f,10.45f,0),1.22f,.373f,1.67f,sill);
        Finish("March forge • stone flue");
        for(int k=0;k<22;k++)
        {
            var hot=firepit+V(MRange(-.81f,-.365f),.995f,MRange(-1.92f,1.92f));
            Blob(hot,.16f,.085f,.124f,k%2==0?C(0xe55f17):fire,7);
        }
        var block=firepit+V(-3.24f,0,.649f);
        Post(block,.72f,.489f,.409f,clay);
        Post(block+V(0,.7f,0),.15f,.318f,.193f,ironGate,8);
        Box(block+V(0,.924f,0),.31f,.196f,.766f,ironGate);
        Solid(block+V(0,.52f,0),V(.73f,1.024f,.833f));
        b.Pole(block+V(0,.923f,.366f),block+V(0,.98f,.711f),.15f,.022f,ironGate);
        for(int j=0;j<2;j++)
        {
            var bench=V(33.5f,0,-1.37f-j*21.5f);
            Box(bench+V(0,.84f,0),5.98f,.113f,1.18f,clay);
            Solid(bench+V(0,.47f,0),V(5.98f,.88f,1.12f));
            foreach(int s in Mirror)foreach(int t in Mirror)
                Post(bench+V(s*2.8f,0,t*.411f),.818f,.127f,.127f,oak,6);
            for(int i=-3;i<=3;i++)
            {
                var shoe=bench+V(i*.69f,.931f,.042f);
                for(int k=0;k<10;k++)Bent(shoe+Ring(-2+k*.41f)*.153f,shoe+Ring(-1.59f+k*.41f)*.153f,.05f,ironGate);
            }
        }
        Detail("Farrier • half-finished shoes",V(31,0,-11),67);

        // Wheels for a field piece. One gun is stripped to its oak carriage.
        for(int j=0;j<2;j++)
        {
            var hub=V(28.23f+j*6,.93f,10.57f);
            b.Pole(hub-V(1.4f,0,0),hub+V(1.4f,0,0),.12f,.121f,ironGate);
            foreach(int s in Mirror)
            {
                Wheelwright(hub+V(1.22f*s,0,0),.912f,C(0x546344));
                var r=hub+V(.626f*s,.319f,0);
                Bent(r+V(0,0,-.52f),r+V(0,-1.101f,3.4f),.28f,C(0x546344));
                Post(r-V(0,.356f,0),.7f,.141f,.143f,ironGate);
            }
            Solid(hub,V(2.53f,1.79f,1.83f));
            Solid(hub+V(0,-.27f,2.04f),V(1.36f,1.17f,2.53f));
            if(j==0)continue;
            var bore=hub+V(0,.547f,.86f);
            b.Pole(bore,bore-V(0,0,3.71f),.42f,.289f,C(0x756147),15);
            for(int i=0;i<4;i++)
                b.Pole(bore-V(0,0,1.196f*i),bore-V(0,0,1.196f*i+.13f),.459f-.03f*i,.459f-.03f*i,copperGate,15);
            b.Pole(bore-V(0,0,3.68f),bore-V(0,0,3.735f),.2f,.2f,ironGate,15);
            Solid(bore-V(0,0,2),V(.77f,.71f,3.3f));
        }
        for(int j=0;j<3;j++)Wheelwright(V(37.311f,.93f,4.29f+4*j),.916f,clay);
        Detail("Limbers • artillery repairs",V(31,0,9),80);
    }
}
