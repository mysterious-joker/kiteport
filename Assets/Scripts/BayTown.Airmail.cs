using UnityEngine;
using static BayMesh;
using static UnityEngine.Mathf;
public sealed partial class BayIsland
{
    Transform mailCable,propeller;
    AudioSource postalBell;
    float lastGust;
    // A gust has a quiet rise, a single pull and a longer release. Same
    // envelope reaches the upper pasture one breath after the silk lifts.
    static float ShoreGust(float seconds)=>Exp(-Pow((seconds-9.7f)*.68f,2));
    void WindChime()
    {
        const int hz=22050;
        var samples=new float[hz*2];
        for(int i=0;i<samples.Length;i++){
            float x=i/(float)hz,a=2*PI*716*x;
            samples[i]=Clamp01(x*330)*(.41f*Sin(a)*Exp(-3.5f*x)+.18f*Sin(2.41f*a)*Exp(-5*x)+.12f*Sin(4.12f*a)*Exp(-11*x));
        }
        postalBell=bellCup.gameObject.AddComponent<AudioSource>();
        postalBell.clip=AudioClip.Create("The packet bell",samples.Length,1,hz,false);
        postalBell.clip.SetData(samples,0);postalBell.spatialBlend=1;postalBell.minDistance=2;
        postalBell.maxDistance=19;postalBell.rolloffMode=AudioRolloffMode.Linear;
        postalBell.volume=.21f;postalBell.playOnAwake=false;
    }
    void BuildPacket()
    {
        var m=new BayMesh{surface=FinishID.Linen};
        var shell=C(0xffedce);var U=Vector3.up;
        // Longitudinal sewn gores on a slightly tail-heavy pressure envelope.
        Vector3 Skin(float u,float a,float offset=0){
            float r=4.79f*Cos(u)*(1+.139f*Sin(u))*(1+.016f*Sin(a*20))+offset;
            return V(r*Cos(a),r*Sin(a),12.5f*Sin(u));}
        const int rows=32,sectors=60;
        for(int j=0;j<sectors;j++)
        for(int i=0;i<rows;i++){
            float a=j*2*PI/sectors,b=(j+1)*2*PI/sectors;
            float u=-PI*.5f+PI*i/rows,v=u+PI/rows;
            var p=Skin(u,a);var q=Skin(v,a);
            m.surface=FinishID.Linen;
            var c=i<6?verdigris:i==7||i==26?alloy:i==25?claret:Color.Lerp(plaster,shell,.81f+.19f*Cos(j*3.61f));
            m.Face(p,Skin(u,b),Skin(v,b),q,c);
            m.surface=FinishID.Brass;
            if(j%3==0)m.Pole(p,q,.038f,.038f,alloy,6);
            if(i%6==1)m.Pole(p,Skin(u,b),.056f,.055f,alloy,6);
        }
        for(int i=-3;i<=3;i++){

            for(int s=-1;s<=1;s+=2){

                // Suspension stays and brass turnbuckles.
                float z=i*1.27f;
                var stem=V(s*1.3f,-6.94f,z*.83f);var lift=V(3.85f*s,-2.47f,z);
                m.Pole(lift,stem,.035f,.031f,gunmetal,6);
                m.Pole(Vector3.Lerp(lift,stem,.69f),Vector3.Lerp(lift,stem,.78f),.069f,.059f,alloy,7);
                var ring=V(1.476f*s,-5.866f,z*.85f);
                m.Pole(ring,ring+Vector3.right*.11f*s,.429f,.426f,alloy,16);
                m.Pole(ring+Vector3.right*.11f*s,ring+Vector3.right*.131f*s,.347f,.347f,glass,16);
                m.Pole(ring-U*.54f,ring+U*.69f,.048f,.042f,alloy,7);
            }
        }
        for(int i=0;i<7;i++){
            float y=-5.23f-i*.295f;
            m.surface=i==0||i==4?FinishID.Brass:FinishID.Oak;
            m.Box(V(0,y,0),V(i==0||i==4?3.33f:2.99f,.288f,8.1f),i==0||i==4?alloy:i<4?verdigris:chestnut);
            for(int s=-1;s<=1;s+=2)
                m.Pole(V(0,y-.146f,4*s),V(0,y+.146f,4*s),1.51f,1.5f,i==0||i==4?alloy:oak,16);
        }
        m.Oval(V(0,-7.01f,0),V(1.45f,.84f,5.38f),chestnut,28,12);
        for(int i=0;i<4;i++){
            float a=PI*i*.5f;
            var wing=V(Cos(a),Sin(a),0);
            Vector3 P(float h,float z)=>wing*h+Vector3.forward*z;
            m.surface=FinishID.Linen;
            m.Face(P(1,-11.75f),P(4.89f,-12.86f),P(4.85f,-11.95f),P(1.9f,-7.4f),verdigris);
            m.Pole(P(4.85f,-11.95f),P(1.9f,-7.4f),.071f,.071f,alloy,7);
        }
        m.Pole(V(0,0,-11.9f),V(0,0,-13.55f),.83f,.17f,gunmetal);
        m.Pole(V(0,0,12.18f),V(0,0,13.34f),.87f,.023f,alloy,16);
        airship=m.Scenery("Pearl Post • stitched hull and cabin",root,BayStone);
        var rotor=new BayMesh{surface=FinishID.Oak};
        for(int j=0;j<4;j++)rotor.Box(V(Sin(j*PI*.5f),Cos(j*PI*.5f),0),V(.26f,2,.126f),chestnut,Quaternion.Euler(0,18,-90*j));
        propeller=rotor.Scenery("Pusher",airship,BayStone);
        propeller.localPosition=V(0,0,-13.49f);
        var load=new BayMesh{surface=FinishID.Linen};
        load.Oval(Vector3.zero,V(.39f,.52f,.35f),claret,15,10,.05f);
        load.Pole(U*.34f,U*.58f,.116f,.18f,claret);
        load.Pole(-U*.016f,U*.064f,.394f,.394f,chalk,12);
        load.Pole(U*.42f,U*.485f,.176f,.168f,alloy);
        postBag=load.Scenery("Express • letters for the upper terraces",root,BayStone);
        var line=new BayMesh();line.Pole(Vector3.zero,U,.024f,.024f,chestnut,6);
        mailCable=line.Scenery("Mooring rope",root,BayStone);
    }

    void BuildPostCart()
    {
        var cart=new BayMesh{surface=FinishID.Oak};
        cart.Box(V(0,.51f,0),V(1.03f,.22f,1.67f),chestnut);
        for(int i=0;i<4;i++)cart.Box(V(0,.66f+.13f*i,0),V(1.16f,.116f,1.92f),i==3?alloy:verdigris);
        for(int j=0;j<6;j++){
            var p=V((j%2-.5f)*.53f,1.17f,(j/2-1)*.59f);
            cart.Box(p,V(.5f,.29f,.55f),j%2==0?plaster:oak);
            cart.Box(p,V(.052f,.308f,.56f),chalk);
            cart.Box(p,V(.511f,.311f,.048f),chestnut);
        }
        parcelCart=cart.Scenery("Green parcel funicular",root,BayStone);
        var wheel=new BayMesh{surface=FinishID.Iron};
        for(int j=0;j<18;j++){
            Vector3 Rim(int n)=>V(0,.318f*Sin(n*PI/9),.318f*Cos(n*PI/9));
            wheel.Pole(Rim(j),Rim(j+1),.041f,.041f,gunmetal,6);
            if(j%2==0)wheel.Pole(Vector3.zero,Rim(j),.027f,.021f,alloy,6);}
        wheel.Pole(Vector3.left*.089f,Vector3.right*.089f,.083f,.083f,alloy);
        for(int j=0;j<4;j++){
            var spoke=spokes[j]=j==0?wheel.Scenery("Carriage wheel",parcelCart,BayStone):Object.Instantiate(spokes[0],parcelCart);
            spoke.localPosition=V((j%2-.5f)*.806f,.35f,(j/2-.5f)*1.14f);}
    }

    void MailTime(float t)
    {
        var eye=Camera.main;
        if(eye){
            float d=(eye.transform.position-V(16,10,52)).sqrMagnitude;
            if(nearWork.gameObject.activeSelf!=(d<86*86))nearWork.gameObject.SetActive(d<86*86);
        }
        float phase=Repeat(t-9.5f,54);
        float approach=SmoothStep(0,1,InverseLerp(2,15,phase));
        float retreat=SmoothStep(0,1,InverseLerp(23,49,phase));
        float idle=1-approach+retreat;
        // A lowering tackle, followed by the return trip on the opposite tack.
        var hull=V(18.8f+45*idle,19.14f+10*idle+.21f*Sin(.83f*t),60.52f-18*idle);
        airship.SetPositionAndRotation(hull,Quaternion.Euler(0,-90+idle*21,Sin(.49f*t)*1.37f));
        propeller.localRotation=Quaternion.Euler(0,0,t*146);
        var anchor=airship.TransformPoint(V(-1.83f,-5.43f,-2.64f));
        // The line pays out only while the hull is berthed.
        float drop=SmoothStep(0,1,InverseLerp(13,16,phase))*(1-SmoothStep(0,1,InverseLerp(17,22,phase)));
        var bag=Vector3.Lerp(anchor-Vector3.up*.64f,V(21.48f,10.38f,55.09f),drop);
        postBag.position=bag;
        var rope=anchor-bag;
        mailCable.SetPositionAndRotation(bag,Quaternion.FromToRotation(Vector3.up,rope.normalized));
        mailCable.localScale=V(1,rope.magnitude,1);
        float gust=ShoreGust(phase);
        if(lastGust<.86f && gust>=.86f && !postalBell.isPlaying)postalBell.Play();
        lastGust=gust;
        Shader.SetGlobalVector("_Packet",new Vector4(hull.x,hull.y,hull.z,phase));
        canvasLift.localRotation=Quaternion.Euler(2+2*Sin(t*2.41f)+gust*16,0,0);
        bellCup.localRotation=Quaternion.Euler(0,0,(5+31*gust)*Sin(6.3f*t));
        float f=.506f-.375f*Cos(t*.256f);
        parcelCart.SetPositionAndRotation(PostPoint(f)-PostTurn(f)*Vector3.right*1.36f,PostTurn(f,true));
        for(int j=0;j<4;j++)spokes[j].localRotation=Quaternion.Euler(f*4800,0,0);
    }
}
