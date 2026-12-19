using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    const int Prologue=1, LessonCut=2, ReturnCut=3;
    int film, savedLayers;
    float filmTime, priorField;
    CameraClearFlags priorClear;
    Vector3 priorEye;
    Vector4 previousStorm;
    Quaternion priorLook;
    bool takeControl, hadWeather, showAvatar;
    Transform shoreWave;
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    float Duration => film==Prologue?108:film==LessonCut?18:22;
    void BeginFilm(int cut,bool first=false)
    {
        if(film!=0 || cut==ReturnCut && !Revealed || cut==LessonCut && !CanLift)return;
        if(page==Page.Codex)Show(Page.Explore);
        if(!cameraReady)Follow(.1f);
        savedLayers=eye.cullingMask;
        priorClear=eye.clearFlags;
        priorEye=eye.transform.position;
        priorLook=eye.transform.rotation;
        priorField=eye.fieldOfView;
        Shader.SetGlobalVector("_Afterfall",Vector4.zero);
        previousStorm=Shader.GetGlobalVector("_Storm");
        Shader.SetGlobalVector("_Storm",Vector4.zero);
        hadWeather=precipitation && precipitation.gameObject.activeSelf;
        if(hadWeather)precipitation.gameObject.SetActive(false);
        showAvatar=avatar.gameObject.activeSelf;
        takeControl=first;
        film=cut;
        MuteMotors(true);
        if(cut==LessonCut) PrepareLesson();
        else
        {
            OrbitalArt();
            if(cut==Prologue)PrepareRain();
        }
        ProjectFilm(0);
    }
    void EndFilm()
    {
        if(film==0)return;
        soundscape?.Score(0,0);
        HideOrbit();
        HideStones();
        if(shoreWave)shoreWave.gameObject.SetActive(false);
        if(lessonStage)lessonStage.gameObject.SetActive(false);
        if(film==LessonCut)for(int k=0;k<3;k++)
        {
            gates[k+3].localScale=Vector3.one;
            gates[k+3].gameObject.SetActive(progress.liftLesson && progress.windGate<=k);
        }
        Shader.SetGlobalVector("_Zephyr",Vector4.zero);
        avatar.gameObject.SetActive(showAvatar);
        if(hadWeather)precipitation.gameObject.SetActive(true);
        Shader.SetGlobalVector("_Storm",previousStorm);
        eye.cullingMask=savedLayers;
        eye.clearFlags=priorClear;
        eye.fieldOfView=priorField;
        eye.transform.SetPositionAndRotation(priorEye,priorLook);
        SetLight();
        int finished=film;
        film=0;
        if(finished==AssemblyCut)
        {
            worldHours=24*(DayNumber-1)+20.5f;
            HomeStep(5);SetLight();
        }
        if(finished==BellCut)HomeStep(2);
        if(finished==DepartureCut){AureliaTime(0);welcome=true;}
        if(finished==Prologue)
        {
            actors[0].gameObject.SetActive(!ReadLeaf(0));
            if(!progress.watched){progress.watched=true;Save();}
            if((Here-BayIsland.AureliaSpawn).sqrMagnitude<20)
            {
                pulseAt=time;
                pulseOrigin=Stations[0].at;
            }
        }
        if(finished==LessonCut && takeControl)
        {
            Place(LessonMark+Vector3.up*2.55f,0);
            flying=true;
            avatar.Pose(0,false,.0333f,flight:1);
            descending=false;
            vertical=launchVertical=diveAxis=0;
            flightBlend=1;
            pitch=-6;
            yaw=0;
            Imprint();
            Follow(.1f);
            Notice(Words.Pair("W   Glide for 5s   /   Space   Rise   /   Q   Sink","W   滑翔五秒    /    空格   上升    /    Q   下降"));
        }
        if(page==Page.Book)flick=Time.unscaledTime;
        takeControl=false;
    }
    void ProjectFilm(float t)
    {
        if(t>=Duration){EndFilm();return;}
        filmTime=t;
        soundscape?.Score(film,t);
        if(film>=BellCut){FinalFrame(t);return;}
        if(film==LessonCut){LessonFrame(t);return;}
        if(film==ReturnCut || t<47 || t>=74 && t<85)
        {
            eye.clearFlags=CameraClearFlags.SolidColor;
            eye.cullingMask=1<<OrbitLayer;
            eye.transform.SetPositionAndRotation(V(0,3200,0),Quaternion.identity);
            eye.fieldOfView=56;
            night.gameObject.SetActive(true);
            if(film==ReturnCut)OtherBank(t);
            else if(t<47)Origin(t);
            else Reentry(t);
        }
        else
        {
            HideOrbit();
            eye.clearFlags=priorClear;
            eye.cullingMask=savedLayers;
            Passage(t);
        }
    }
    void PlateOpen(Vector3 at,Quaternion pose,float angle,bool amberShell)
    {
        bind.gameObject.SetActive(true);
        prison.gameObject.SetActive(amberShell);
        bind.localPosition=at;
        bind.localRotation=pose;
        folioL.localRotation=Yaw(-angle);
        folioR.localRotation=Yaw(angle);
    }
    void Galaxy(float t,Vector4 planet,Vector4 effect)
    {
        cosmos.SetFloat("_Era",t);
        cosmos.SetVector("_WorldDisc",planet);
        cosmos.SetVector("_Event",effect);
    }
    void Origin(float t)
    {
        float close=Ease(16,30,t), dive=Ease(35,48,t);
        float hit=t<32?0:Exp(-2.55f*(t-32));
        float ray=Ease(28.85f,31.95f,t)*(1-Ease(32,32.61f,t));
        Galaxy(t,new Vector4(1.04f-.62f*close-.81f*dive,.04f-.07f*close-.12f*dive,
            .77f*close+2.1f*dive,Ease(35,47,t)),new Vector4(hit,Ease(32,36,t),ray,.64f*Ease(46.1f,47,t)));
    }
    void Reentry(float t)
    {
        float u=Ease(74,83,t),breakup=Max(0,t-83);
        Galaxy(t,new Vector4(-1.48f+.31f*u,-.95f-.33f*u,.91f+.31f*u,1),
            new Vector4(0,0,0,t<83?.14f*Ease(82,83,t):3.1f*Exp(-3*breakup)));
        PlateOpen(V(.74f-.62f*u,.084f*Sin(t*1.8f),8.7f-5.35f*u),Quaternion.Euler(-23+21*u,-56+75*u,19-29*u),56-42*u,true);
        amberTide.SetFloat("_Cracking",Ease(80.5f,83,t));
        bind.gameObject.SetActive(t<83.09f);
        fracture.gameObject.SetActive(t>=82.9f);
        fracture.localPosition=bind.localPosition;
        fracture.localRotation=Quaternion.Euler(12,16,8+5*breakup);
        fracture.localScale=Vector3.one*(.38f+4.3f*breakup);
        Split(t);
    }
    void OtherBank(float t)
    {
        // Reuse the incident from the prologue. Move back along the ray
        // until the near end of it, previously out of frame, is visible.
        float pull=Ease(2,10,t), fire=Ease(9.4f,12,t)*(1-Ease(14,15.8f,t));
        var disc=new Vector4(.42f+.38f*pull,-.03f+.08f*pull,.77f-.32f*pull,Ease(16,23,t));
        Galaxy(28+Max(0,t-10),disc,new Vector4(t<14?0:Exp(-2.55f*(t-14)),Ease(14,18,t),0,0));
        PlateOpen(V(-6.1f+4.69f*pull,-.33f,.4f+3.23f*pull),Quaternion.Euler(-18-9*pull,-33,9),66-55*Ease(5,10,t),false);
        beam.gameObject.SetActive(fire>.001f);
        var start=bind.localPosition+bind.localRotation*V(0,.26f,-.22f);
        var target=V((disc.x-.61f*disc.z)*.53171f,(disc.y+.34f*disc.z)*.53171f,1)*19;
        beam.localPosition=start;
        beam.localRotation=Quaternion.LookRotation(target-start);
        beam.localScale=V(fire,fire,(target-start).magnitude*Ease(10,14,t));
    }
    void PrepareRain()
    {
        if(!shoreWave)shoreWave=Instantiate(seal,bay.root);
        shoreWave.gameObject.SetActive(false);
    }
    void SunAt(float hour)
    {
        float saved=worldHours;
        worldHours=hour;SetLight();worldHours=saved;
    }
    void Dolly(Vector3 a,Vector3 b,Vector3 target,float u,float lens)
    {
        var p=Vector3.Lerp(a,b,u);
        eye.transform.SetPositionAndRotation(p,Quaternion.LookRotation(target-p));
        eye.fieldOfView=lens;
    }
    void Passage(float t)
    {
        // Actual geography, so later world art changes appear in the prologue.
        bool fall=t>=85 && t<100;

        actors[0].gameObject.SetActive(t>=Touchdown[0] && !ReadLeaf(0));
        if(t>=85)Firefall(t);
        if(t<74)SunAt(Lerp(6.8f,18.5f,(t-47)/27));
        if(t<52)Dolly(V(243,83,770),V(255,17,795),V(266,25,825),(t-47)/5,47);
        else if(t<57)Dolly(V(432,19,-863),V(461,43,-831),V(453,49,-733),(t-52)/5,58);
        else if(t<62)Dolly(V(452,41,442),V(550,68,431),V(620,57,590),(t-57)/5,51);
        else if(t<68)Dolly(V(871,224,-1137),V(927,248,-1166),V(1090,259,-1160),(t-62)/6,60);
        else if(t<74)Dolly(V(-877,130,-673),V(-959,114,-586),V(-1152,58,-552),(t-68)/6,60);
        else if(fall)
        {
            SunAt(19.36f);
            float u=Repeat(t-85,3.75f)/3.75f;
            int id=t<88.75f?3:t<92.5f?7:t<96.25f?8:0;
            Vector3 p=Descent(id,t);
            Vector3 arm=id==7?V(-9,67,-19):id==8?V(38,41,11):V(-36,38,23);
            Dolly(p+arm*1.6f,p+arm*.62f,p,u,53);
        }
        else
        {
            SunAt(Lerp(6.3f,Day,Ease(100,106,t)));
            var spot=Stations[0].at;
            float u=1-Pow(1-Clamp01((t-100)/6),3);
            var focus=Descent(0,t);
            if(!ReadLeaf(0))actors[0].SetPositionAndRotation(spot+Vector3.up*.62f,Yaw(203));
            float ring=Ease(Touchdown[0],106.6f,t);
            shoreWave.gameObject.SetActive(ring>0 && ring<1);
            shoreWave.position=spot+Vector3.up*.4f;
            shoreWave.localScale=Vector3.one*12f*ring;
            Dolly(focus+V(-14,32,-32),focus+V(-2,1,-6),focus,u,55);
            float ease=Ease(104.4f,108,t);
            if((Here-BayIsland.AureliaSpawn).sqrMagnitude<8)
            {
                eye.transform.position=Vector3.Lerp(eye.transform.position,priorEye,ease);
                eye.transform.rotation=Quaternion.Slerp(eye.transform.rotation,priorLook,ease);
                eye.fieldOfView=Lerp(55,priorField,ease);
            }
        }
    }
    void FilmCaption()
    {
        float t=filmTime,end=Duration;
        float reveal=film==LessonCut && takeControl || film==Prologue && (Here-BayIsland.AureliaSpawn).sqrMagnitude<8 ? 1-Ease(end-2,end,t):1;
        float bar=height*.088f*reveal;
        Fill(new Rect(0,0,width,bar),Color.black);
        Fill(new Rect(0,height-bar,width,bar),Color.black);
        float fade=0;
        if(film==Prologue)
        {
            foreach(float edit in FilmCuts)fade=Max(fade,1-Ease(0,.51f,Abs(t-edit)));
        }
        if(reveal==1)fade=Max(fade,Ease(end-.93f,end,t));
        if(fade>0)Fill(new Rect(0,0,width,height),new Color(0,0,0,fade));
        void LineAt(float a,float b,string line,int size=21,float y=.956f)
        {
            float alpha=Ease(a,a+.65f,t)*(1-Ease(b-.65f,b,t));
            if(alpha>0)Text(0,height*y-27,width,54,line,size,new Color(1,.922f,.798f,alpha),false,TextAnchor.MiddleCenter);
        }
        if(film==Prologue)
        {
            LineAt(10,16,"Zilora",38,.62f);
            LineAt(21,28,"Neral, before there was ground",20);
            LineAt(39,46,"In the oldest songs, the rain lasted a million years.");
            LineAt(75,81,"Millions of years later, a lake fell out of the sky.");
            LineAt(81.2f,85,Words.Pair("The wave doubled back. The amber split.","波浪折返，琥珀裂开了。"));
            LineAt(100,105.5f,Words.Pair("Aurelia     /     The morning of the fall","奥蕾莉亚     /     星陨之晨"),18);
        }
        else if(film==LessonCut)
        {
            LineAt(.1f,4.6f,"Jian     /     That leaf. Can you keep it from touching the earth?");
            LineAt(5,9.7f,"Close your eyes. Leave a little room under it.");
            LineAt(12,16,"There. Now look beneath your feet.");
        }
        else if(film>=BellCut)
        {
            foreach(var cue in LastLines(film))LineAt(cue.from,cue.until,cue.text,18);
        }
        else
        {
            LineAt(16.8f,21.9f,"It was the book. The light that made our world came from its pages.");
        }
        if(t>1.9f && t<end-1)
        {
            Rect r=new(width-153,3,143,42);
            Text(r.x,r.y,r.width,r.height,"Esc    Skip",15,C(0xc5bdb2),false,TextAnchor.MiddleCenter);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none))EndFilm();
        }
    }
    static readonly float[] FilmCuts={47,52,57,62,68,74,85};
}
