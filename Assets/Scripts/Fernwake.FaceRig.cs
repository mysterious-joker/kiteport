using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    sealed partial class Figure
    {
        // The corneal patch spans the actual gap between two articulated lid arcs.
        // UV in iris radii preserves a round pupil during a blink. The lid has
        // its own pair of coordinates, the displacement needed to meet its mate.
        void EyeAndBrow(BayMesh m,BayMesh gaze,int side,Color shadow)
        {
            float span=Young?.0389f:elder?.034f:.0354f+.0018f*Sin(Identity);
            float rise=Young?.00765f:elder?.0043f:id==4?.0055f:id==7?.0056f:.0059f+.00034f*Cos(Identity*2);
            float tilt=Young?.0018f:elder?-.0008f:id==4?.0032f:.0022f+.0011f*Cos(Identity);
            float size=Young?.00985f:elder?.00763f:.00819f;
            float corner=Socket-.5f*span;
            const float BlinkY=-.0024f;
            var pearlWhite=C(0xe3d3c7);
            var lidColor=Color.Lerp(skin,shadow,.21f);
            var darkLid=Color.Lerp(hair,ink,elder?.6f:.33f)*.73f;
            var lashTone=Color.Lerp(darkLid,C(0x431b16),.43f);
            int count=Villager && !resident?14:24;
            const int height=8;
            float Arc(float t)=>Pow(Max(.0001f,Sin(PI*t)),.82f);
            float LevelY(float t,float v)
            {
                float cap=Arc(t);
                return (t-.5f)*tilt+cap*v*rise*(v>0?1.14f-.29f*t:.72f+.056f*t);
            }
            Vector3 Globe(float t,float v)
            {
                float x=corner+span*t,y=LevelY(t,v);
                float cap=Arc(t);
                float lift=.0011f+cap*(.0086f-.0022f*v*v);
                return Cheek(side*x,y,lift);
            }
            Vector3 Normal(float t,float v)
            {
                float x=(.47f*(2*t-1)+.19f)*side;
                return V(x,v*.39f,1).normalized;
            }
            for(int j=0;j<=count;j++){
                float t=j/(float)count;
                for(int i=0;i<=height;i++){
                    float v=2f*i/height-1;
                    var p=Globe(t,v);
                    var uv=new Vector2((p.x-side*(Socket-.00121f))/size,(p.y-.00077f)/size);
                    int k=pupilMesh.Point(p,Normal(t,v),iris,uv,Vector3.right,.95f);
                    if(j>0 && i>0)pupilMesh.Quad(k-height-2,k-1,k,k-height-1);
                }
            }
            // The upper lid travels further than the lower one. Each lid folds
            // toward the same curved seam; the outer crease stays on the skull.
            foreach(int sign in both)
            {
                for(int i=0;i<=count;i++)
                {
                    float t=i/(float)count,cap=Arc(t);
                    var edge=Globe(t,sign);
                    var closed=Globe(t,0);
                    closed.y+=BlinkY*cap;
                    var uv=new Vector2(closed.y-edge.y,closed.z-edge.z);
                    var normal=Normal(t,sign);
                    float thick=sign>0?.00115f:.00048f;
                    float lid=sign>0?(elder?.0091f:.0079f):.0049f;
                    var a=edge+V(0,sign*thick*cap,.00075f*cap);
                    var b=Cheek(edge.x,a.y+sign*.56f*cap*lid,.00379f*cap+.00116f);
                    var end=Cheek(edge.x,a.y+sign*cap*lid,.00033f);
                    var outer=Cheek(edge.x,a.y+sign*cap*lid*1.27f,.00026f);
                    var darkFold=Color.Lerp(shadow,skin,Young?.94f:elder?.61f:sign>0?.6f:.90f);
                    var rimColor=sign>0?darkLid:Color.Lerp(lidColor,pearlWhite,.16f);
                    int k=gaze.Point(edge+V(0,0,.00014f),normal,rimColor,uv,Vector3.right,.58f);
                    gaze.Point(a,normal,rimColor,uv,Vector3.right,.58f);
                    gaze.Point(a+V(0,sign*.0004f,0),normal,lidColor,uv,Vector3.right,.42f);
                    gaze.Point(b,Normal(t,sign*.69f),Color.Lerp(skin,lidColor,.3f),uv*.59f,Vector3.right,.42f);
                    gaze.Point(end,Normal(t,-sign*.22f),darkFold,Vector2.zero,Vector3.right,.42f);
                    gaze.Point(outer,Normal(t,.35f),lidColor,Vector2.zero,Vector3.right,.42f);
                    if(i>0)for(int j=0;j<5;j++)gaze.Quad(k-6+j,k-5+j,k+1+j,k+j);
                }
                // Tapered lash fans and a reflected lower waterline.
                for(int i=2;i<count;i++){
                    float t=(i+.04f*Sin(i*3))/(float)count;
                    var a=Globe(t,sign);var closed=Globe(t,0);
                    closed.y+=BlinkY*Arc(t);
                    var uv=new Vector2(closed.y-a.y,closed.z-a.z);
                    float len=sign>0?.0036f+.0022f*t:.00133f;
                    len*=Arc(t)*(.93f+.175f*Sin(7*i))*(StrongJaw?.71f:1);
                    var tip=a+V(side*len*(t-.26f),sign*len*.71f,len*.69f);
                    float w=sign>0?.00033f:.00016f;
                    var norm=Normal(t,sign);
                    int k=gaze.Point(a+V(-w,0,.00028f),norm,lashTone,uv,Vector3.right,.58f);
                    gaze.Point(a+V(w,0,.00032f),norm,lashTone,uv,Vector3.right,.58f);
                    gaze.Point(tip,norm,lashTone,uv*1.3f,Vector3.right,.58f);
                    gaze.Tri(k,k+1,k+2);
                }
            }
            // Brow follows the orbital ridge with a raised outside arch. Short
            // individual hairs lean outwards and lie flatter toward the temple.
            float radius=Young?.0019f:StrongJaw?.00345f:.00238f;
            float arch=Young?.0047f:StrongJaw?.0021f:.0052f;
            Vector3 Brow(float t,float offset)
            {
                float y=(Young?.0192f:elder?.014f:.0169f)+arch*Sin(PI*t)-.0014f*t+.00096f*side;
                return Cheek(side*(.016f+.045f*t),y+offset,.00138f);
            }
            Color tone=elder?C(0x887a6e):Color.Lerp(hair,C(0x48302a),.36f);
            for(int i=0;i<=20;i++){
                float t=i/20f;
                float wide=radius*(1-t*t)*(.87f+.31f*Sin(2*PI*t));
                var n=V(side*(.19f+.41f*t),.1f,1).normalized;
                int k=browMesh.Point(Brow(t,-wide),n,tone*.94f);
                browMesh.Point(Brow(t,wide),n,Color.Lerp(tone,skin,.17f));
                if(i>0)browMesh.Quad(k-2,k-1,k+1,k);
            }
            for(int i=0;i<30;i++){
                float t=i/30f;
                var root=Brow(t,-radius*(1-t)*(.71f+.42f*Sin(7*i)))+V(0,0,.0003f);
                var tip=Brow(t+.038f+.061f*t,radius*(1-t)*(.76f+.66f*Cos(9*i)))+V(0,0,.00034f);
                var hue=tone*(.85f+.23f*Sin(i));
                int k=browMesh.Point(root,V(0,0,1),hue);
                browMesh.Point(root+V(.00076f*side,0,.00009f),V(0,.2f,1),hue);
                browMesh.Point(tip,V(side*.4f,.4f,1),hue);
                browMesh.Tri(k,k+1,k+2);
            }
        }

        // Separate upper vermilion, teeth, occluded inner mouth and soft lower lip.
        // Coordinates of the movable strip are relative to the upper lip. Alpha
        // marks the anatomical region used by the jaw and cheek deformation.
        void LipSeam(BayMesh m,Color tone)
        {
            float width=LipHalf;
            float depth=Young?.0047f:elder?.0041f:id==7?.0061f:.0054f;
            var inside=C(0x652c29);
            float y0=MouthLine;
            for(int i=0;i<=42;i++){
                float t=i/21f-1,s=Abs(t),x=t*width;
                float edge=1-t*t,corner=Young?.00115f:elder?-.0012f:.00008f;
                float y=-y0+corner*t*t-.00044f*Cos(2*t*PI)*edge;
                float bow=depth*(.87f+.23f*Sin(s*PI*2))*edge;
                float bulge=.00233f*edge;
                Vector3 P(float d,float z)=>Cheek(x,y+d,.00067f+z);
                Vector3 A(float d,float z)=>P(d,z)+V(0,y0,0);
                int k=m.Point(P(bow+.00109f,.13f*bulge),V(.34f*t,.34f,1),Color.Lerp(tone,skin,.82f),.33f);
                m.Point(P(bow,.54f*bulge),V(.41f*t,.28f,1),tone,.33f);
                m.Point(P(bow*.53f,bulge),V(.46f*t,-.18f,1),tone*.93f,.33f);
                m.Point(P(0,.97f*bulge),V(.36f*t,-.62f,1),Color.Lerp(tone,inside,.52f),.33f);
                if(i>0)for(int j=0;j<3;j++)m.Quad(k-4+j,k-3+j,k+j+1,k+j);
                float ds=.00056f*edge;
                int q=mouthMesh.Point(A(0,.99f*bulge),Vector3.forward,inside,.10f);
                mouthMesh.Point(A(-ds*.12f,.96f*bulge),Vector3.forward,inside,.11f);
                mouthMesh.Point(A(-ds*.21f,.91f*bulge),Vector3.forward,C(0xd4bbab),.12f);
                mouthMesh.Point(A(-ds*.23f,.9f*bulge),Vector3.forward,C(0xd4bbab),.13f);
                mouthMesh.Point(A(-ds*.27f,.89f*bulge),Vector3.forward,inside,.14f);
                mouthMesh.Point(A(-ds,.88f*bulge),Vector3.forward,inside*.79f,.15f);
                mouthMesh.Point(A(-ds-.001f*edge,1.05f*bulge),V(.42f*t,.18f,1),tone,.36f);
                mouthMesh.Point(A(-ds-depth*.72f*edge,1.31f*bulge),V(.51f*t,.26f,1),Color.Lerp(tone,pearl,.082f),.36f);
                mouthMesh.Point(A(-ds-depth*1.22f*edge,.77f*bulge),V(.49f*t,-.15f,1),tone,.36f);
                mouthMesh.Point(A(-ds-depth*1.49f*edge,.04f*bulge),V(.45f*t,-.34f,1),Color.Lerp(tone,skin,.69f),.36f);
                if(i>0)for(int j=0;j<9;j++)mouthMesh.Quad(q-10+j,q-9+j,q+j+1,q+j);
            }
        }

        MeshRenderer lidRenderer,corneaRenderer;
        readonly MaterialPropertyBlock glance=new();
        void PrepareFace()
        {
            skinRenderer=head.GetComponent<MeshRenderer>();
            lipRenderer=mouth.GetComponent<MeshRenderer>();
            lidRenderer=eyes.GetComponent<MeshRenderer>();
            corneaRenderer=pupils.GetComponent<MeshRenderer>();
            expression=new MaterialPropertyBlock();
            // Only the rig and GPU buffers survive generation. Court clones
            // recolour garments, leaving all these head meshes unchanged.
            foreach(var part in new[]{head,mouth,brows,eyes,pupils})
                part.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
        }
        void EyeMotion(float blink)
        {
            // A brief saccade leads the slower head turn. Keep the eye socket attached
            // to the skull even when a glance shifts across the corneal surface.
            float saccade=Sin(phase*3.09f+.12f*Identity);
            var motion=new Vector4(
                Clamp(pupils.localPosition.x*76+.036f*SmoothStep(-1,1,InverseLerp(-.2f,.2f,saccade)),-.24f,.24f),
                Clamp(pupils.localPosition.y*72,-.21f,.22f),blink,0);
            pupils.localPosition=Vector3.zero;
            eyes.localScale=Vector3.one;
            glance.SetVector("_Glance",motion);
            lidRenderer.SetPropertyBlock(glance);
            corneaRenderer.SetPropertyBlock(glance);
        }
    }
}
