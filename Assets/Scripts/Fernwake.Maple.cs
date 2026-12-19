using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    static readonly Vector3 LessonMark=V(1075,215.11f,-1025);
    Transform lessonStage,apprentice,teacher,maple,updraft,wave;
    ExplorerArt student;
    void PrepareLesson()
    {
        avatar.gameObject.SetActive(false);
        SunAt(16.8f);
        for(int j=3;j<6;j++)gates[j].gameObject.SetActive(false);
        if(lessonStage){lessonStage.gameObject.SetActive(true);return;}
        lessonStage=new GameObject("An empty hand").transform;
        lessonStage.SetParent(bay.root,false);
        lessonStage.position=LessonMark;
        apprentice=new GameObject("Pupil").transform;
        apprentice.SetParent(lessonStage,false);
        student=ExplorerArt.Create(apprentice);
        teacher=Instantiate(actors[5],lessonStage);
        foreach(var c in teacher.GetComponentsInChildren<Collider>())c.enabled=false;
        teacher.localPosition=V(-1.53f,0,1.31f);
        teacher.localRotation=Yaw(135);
        wave=Instantiate(seal,lessonStage);
        wave.localPosition=Vector3.up*.18f;
        wave.localRotation=Quaternion.identity;
        var leaf=new BayMesh();
        Color spine=C(0xffdf7e);
        leaf.Pole(V(0,-.06f,-.116f),Vector3.zero,.002f,.003f,spine,6);
        for(int l=-3;l<=3;l++)
        {
            float length=.18f-.024f*Abs(l);
            Vector3 Point(float u,int s)
            {
                float width=.214f*Sin(PI*u)*(u<.6f?1:1.18f);
                return Yaw(l*36)*V(length*s*width,length*(.22f*u*u+.07f*Abs(s)*Sin(u*PI)+.05f*Sin(l*u)),length*u);
            }
            for(int j=0;j<12;j++)
            {
                float a=j/12f,b=(j+1)/12f;
                var mid=Point(a,0);var next=Point(b,0);
                leaf.Pole(mid,next,.0017f*(1-a),.0017f*(1-b),spine,5);
                for(int s=-1;s<=1;s+=2)
                {
                    var rim=Point(b,s)*(j%2==0?1.05f:1);
                    leaf.Face(mid,Point(a,s)*(j%2==1?1.05f:1),rim,next,Color.Lerp(C(0xe2601d),C(0xffc738),a));
                    if(j%2==0)leaf.Pole(mid,rim,.0009f,.0002f,spine,4);
                }
            }
        }
        maple=leaf.Finish("Jian's leaf",lessonStage,bay.paint,false,false);
        var light=new BayMesh();
        for(int j=0;j<74;j++)
        {
            Vector3 p=Ring(2.4f*j)*(.36f+.85f*Abs(Sin(j*5.2f)))+Vector3.up*Repeat(j*.421f,2.4f);
            light.Pole(p,p+Vector3.up*.13f,.011f,.0001f,C(0xffec93),5);
        }
        updraft=light.Finish("Room for air",lessonStage,lightInk,false,false);
    }
    void LessonFrame(float t)
    {
        float drop=Ease(0,5.2f,t), rise=Ease(7.35f,10.7f,t), lift=Ease(10,16.5f,t);
        float opening=Ease(11,18,t);
        apprentice.localPosition=Vector3.up*2.55f*lift;
        apprentice.localRotation=Yaw(-13+13*opening);
        student.Pose(0,lift==0,Time.unscaledDeltaTime,flight:lift,focus:Ease(4.5f,6,t)*(1-Ease(11,12,t)));
        maple.localPosition=V(-1.9f+1.41f*drop+.19f*Sin(t*1.8f),5.55f-5.15f*drop+1.48f*rise+2.65f*lift,.69f+.17f*Sin(t));
        maple.localScale=Vector3.one*1.38f;
        maple.localRotation=Quaternion.Euler(41+14*Sin(t*2.3f),25+28*Cos(t*1.7f),29*Cos(t*3));
        wave.gameObject.SetActive(t>8 && t<12.6f);
        wave.localScale=Vector3.one*3.7f*Ease(8,12.6f,t);
        updraft.gameObject.SetActive(t>8 && t<16);
        updraft.localPosition=Vector3.up*Lerp(-2.4f,6,Ease(8,16,t));
        Shader.SetGlobalVector("_Zephyr",new Vector4(LessonMark.x,LessonMark.y,LessonMark.z,rise-lift));
        float withdraw=Ease(3.5f,5.6f,t);
        var gaze=Vector3.Lerp(maple.position,apprentice.position+V(-.61f,1.06f+.35f*rise-.44f*lift,.4f),withdraw);
        float a=.64f+2.58f*Ease(7,18,t);
        var pos=LessonMark+V(3.62f*Sin(a),1.15f+1.4f*(1-drop)+2.8f*lift,3.62f*Cos(a));
        pos=Vector3.Lerp(maple.position+V(.75f,.14f,1.22f),pos,withdraw);
        Vector3 final=LessonMark+V(.47f,3.73f,-5.42f);
        pos=Vector3.Lerp(pos,final,opening);
        gaze=Vector3.Lerp(gaze,final+V(0,.71f,6),Ease(14,18,t));
        eye.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(gaze-pos));
        eye.fieldOfView=36+7*withdraw+13*opening;
        if(takeControl && t>15.7f)
        {
            for(int j=3;j<6;j++)
            {
                gates[j].gameObject.SetActive(true);
                gates[j].localScale=Vector3.one*Ease(15.7f,17.4f,t);
            }
        }
    }
}
