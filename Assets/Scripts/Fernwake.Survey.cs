using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    // Asha's field journal belongs to the survey. The ancient leaves are
    // kept separately and are only translated in the stone book.
    static readonly string[] Sections={"Voyage","Bearings","Natural history","Fieldwork","Motor pool","Memories"};
    int section, nLayers, rubbing;
    bool exhibits;
    static readonly string[] RubbingNames={
        "Sun Kings’ tomb","Hanging Gardens","Bronze Strait","Pearl Sanctuary",
        "Winterglass","The jade altar","The cloud bell","Lionwind Keep","Copper Plains",
        "Seven Wells","Petalfall","Sporelight","Glassback Pass","Singing Vault"};
    float turnTime;
    CameraClearFlags nClear;
    Transform cover;
    void Notes()
    {
        if(page!=Page.Explore || film!=0)return;
        OrbitalArt();
        if(!cover)
        {
            var journal=new BayMesh();
            var indigo=C(0x183851);var brass=C(0xedb962);var teal=C(0x2ae7b4);
            // Raised cloth boards, gilt fore edge, rolled spine and brass corners.
            for(int j=0;j<12;j++)
                journal.Box(V(0,0,.024f*j),V(1.25f-j%2*.034f,1.79f-j%2*.038f,.023f),j==0||j==11?indigo:j%2==0?brass:C(0x89715a));
            journal.Pole(V(-.59f,-.895f,.124f),V(-.59f,.895f,.124f),.147f,.147f,indigo,22);
            for(int i=-2;i<=2;i++)
                journal.Pole(V(-.59f,i*.386f-.024f,.124f),V(-.59f,i*.386f+.024f,.124f),.153f,.153f,brass,22);
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=0;j<2;j++)
                {
                    journal.Box(V(.03f,side*(.805f+j*.024f),-.018f),V(1.068f,.006f,.01f),brass);
                    journal.Box(V(.03f+side*(.51f+j*.024f),0,-.018f),V(.007f,1.662f,.01f),brass);
                }
                for(int k=-1;k<=1;k+=2)
                {
                    var p=V(.03f+.435f*k,.732f*side,-.028f);
                    journal.Pole(p-.08f*V(k,-side,0),p+.08f*V(k,-side,0),.014f,.014f,brass);
                    journal.Oval(p,V(.04f,.04f,.018f),teal,8,4);
                }
            }
            for(int i=0;i<6;i++)
            {
                Vector3 Orbit(float a)=>V(.03f,0,-.039f)+Quaternion.Euler(0,0,36*i)*
                    V(.11f*Sin(a),.434f*Cos(a),0);
                for(int j=0;j<72;j++)
                {
                    float a=j*PI/36;
                    if(i<5)journal.Pole(Orbit(a),Orbit(a+PI/36),.004f,.004f,i%2==0?brass:C(0x93bfa9),5);
                    var r=V(Sin(a),Cos(a),0);
                    var p=V(.03f,0,-.036f);
                    if(i==5)journal.Pole(p+r*.454f,p+r*(j%6==0?.5f:.465f),.004f,.004f,brass,5);
                }
                journal.Oval(Orbit(i*.2f),Vector3.one*.018f,teal,8,5);
            }
            for(int j=-4;j<=4;j++)
            {
                var p=V(.03f+j*.044f,.63f,-.026f);
                journal.Pole(p,p+V(0,.024f+.037f*Cos(j*PI*.25f),0),.009f,.005f,brass,5);
            }
            journal.Oval(V(.03f,0,-.056f),V(.115f,.115f,.036f),brass,25,6);
            journal.Oval(V(.03f,0,-.084f),V(.094f,.094f,.048f),teal,10,5);
            cover=SkyPart(journal,eye.transform,new Material(Resources.Load<Shader>("Siderite")),"The survey of Neral");
        }
        nLayers=eye.cullingMask;nClear=eye.clearFlags;
        eye.clearFlags=CameraClearFlags.SolidColor;eye.cullingMask=1<<OrbitLayer;
        night.gameObject.SetActive(true);
        cover.gameObject.SetActive(true);
        Show(Page.Codex);
        TurnNotes(0);
        PositionCover();
    }
    void PutAway()
    {
        eye.clearFlags=nClear;eye.cullingMask=nLayers;
        cover.gameObject.SetActive(false);
        HideOrbit();
        soundscape?.Turn(true);
    }
    void TurnNotes(int i)
    {
        exhibits=evidence=false;hintLevel=0;
        section=(i+Sections.Length)%Sections.Length;
        turnTime=Time.unscaledTime;
        soundscape?.Turn(false);
    }
    void PositionCover()
    {
        float t=Time.unscaledTime;
        float h=Max(690,1200/eye.aspect);
        float d=1.54f;
        cover.localPosition=V(-370*2*d/h,7*2*d/h,d/Tan(.5f*Deg2Rad*eye.fieldOfView));
        cover.localScale=Vector3.one*(620/h);
        cover.localRotation=Quaternion.Euler(-9,-14+4*Sin(t*.63f)-23*(1-Ease(0,.51f,t-turnTime)),3);
        Galaxy(46+Repeat(t*.1f,90),Vector4.zero,Vector4.zero);
    }
    void NotesKeys(Keyboard k)
    {
        if(k.escapeKey.wasPressedThisFrame || k.lKey.wasPressedThisFrame)Show(Page.Explore);
        else if(k.jKey.wasPressedThisFrame)Journal();
        else if(k.mKey.wasPressedThisFrame)Show(Page.Map);
        else if(k.rightArrowKey.wasPressedThisFrame)TurnNotes(section+1);
        else if(k.leftArrowKey.wasPressedThisFrame)TurnNotes(section-1);
    }
    void FieldNotes()
    {
        float x=width*.5f-535,y=height*.5f-303;
        Text(x,y,322,32,"S U R V E Y    O F    N E R A L",17,gilt,true,TextAnchor.MiddleCenter);
        Text(x,y+527,324,36,"Asha’s field journal",25,paper,false,TextAnchor.MiddleCenter);
        Text(x,y+569,322,22,$"NERAL   /   {LeafCount:00}   OF   10   LEAVES",13,patina,true,TextAnchor.MiddleCenter);
        x+=351;
        Color border=C(0xb0935b).linear,card=C(0x112638).linear;
        Fill(new Rect(x-1,y-1,722,608),border);
        Fill(new Rect(x,y,720,606),card);
        for(int j=0;j<6;j++)
        {
            float a=x+14+(j<2?100*j:j==2?200:344+(j-3)*115);
            var r=new Rect(a,y+6,j<2?100:j==2?144:115,61);
            bool over=r.Contains(Event.current.mousePosition);
            if(j==section)Fill(new Rect(a+7,y+61,r.width-14,2),gilt);
            Text(a,y+4,r.width,58,Sections[j],16,over||j==section?gilt:vellum,j==section,TextAnchor.MiddleCenter);
            if(GUI.Button(r,GUIContent.none,GUIStyle.none))TurnNotes(j);
        }
        Fill(new Rect(x+19,y+65,682,1),border);
        float p=x+41;
        bool ActionAt(float at,float top,float span,string label,bool active=true)
        {
            var r=new Rect(at,top,span,43);
            bool hover=r.Contains(Event.current.mousePosition)&&active;
            Fill(r,hover?patina:active?gilt:C(0x465665).linear,3);
            Text(at,top,span,43,label,16,active?ink:paper,true,TextAnchor.MiddleCenter);
            return active && GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void Entry(int i,string title,string line)
        {
            float a=y+(evidence?161:181)+i*(evidence?98:106);
            Text(p,a,636,28,title,18,patina,true);
            Paragraph(p,a+28,624,64,line,18,paper);
        }
        int id=tracked<0?NextLeaf:tracked;
        string title=section switch{0=>LeafCount==10?"Beyond the observatory":Titles[id],1=>"The lines beneath the water",2=>"Visitors at the edge of day",3=>"Letters in the rock",4=>"Keys to the coast",_=>"Light caught in amber"};
        Text(p,y+95,645,59,title,34,vellum,true);
        if(section==0 && evidence)
        {
            var file=Dossier(id);
            Entry(0,Words.Pair("Confirmed","已确认"),file.fact);
            Entry(1,Words.Pair("Suspicion","推测"),file.theory);
            Entry(2,hintLevel==0?Words.Pair("Open question","待解之谜"):hintLevel==1?Words.Pair("Observation","观察提示"):Words.Pair("Solution","解法"),
                hintLevel==0?file.question:hintLevel==1?file.nudge:file.solution);
            if(ActionAt(p,y+460,250,Words.Pair("Back to voyage","返回旅程")))evidence=false;
            if(ActionAt(p+264,y+460,312,hintLevel==0?Words.Pair("A gentle hint","给点提示"):hintLevel==1?Words.Pair("Show solution","查看解法"):Words.Pair("Hide hints","收起提示")))hintLevel=(hintLevel+1)%3;
        }
        else if(section==0)
        {
            Entry(0,LeafCount==10?HomeTitle:Destination(id),LeafCount==10?HomeClue:Lead(id));
            if(progress.windLeads!=0 && !CanLift)
                Entry(1,"The Wind Has No Direction",progress.jianSent?WindClue:
                    Words.Pair("Aurelia’s clues point to the bell bridge at the Court. Take the first five leaves to Jian at the southern gate.","奥蕾莉亚的线索指向天灯宫的钟桥。带前五张石页去南门找简师父。"));
            else Entry(1,"Practice",HaveFlight?"T to lift or land. Hold Shift to surge. Space and Q change altitude. Keep your gaze near the horizon for level flight.":CanLift?$"Jian’s lesson  /  {progress.windGate} of 3 rings. Rise with Space, then glide north along the bridge.":ReadLeaf(0)?"Press G near old inscriptions. Some stones answer only when you carry the right language.":"Where the first stone fell, a voice knows your name. Follow the amber light.");
            if(ActionAt(p,y+368,530,Words.Pair("Evidence & optional hints","线索与分步提示"))){evidence=true;hintLevel=0;}
            if(ActionAt(p,y+422,270,"J     Open the stone book"))Journal();
            if(ActionAt(p+290,y+422,240,"M     Unfold the map"))Show(Page.Map);
        }
        if(section==1 && !exhibits)
        {
            Entry(0,"From ice to the coast","Meltwater seeps under Winterglass. Follow the river beside the desert to the garden turbines and the bronze harbour.");
            Entry(1,"The north library",matchedSeal?"En’s sister signed the rain register. Across the sky, a letter can take the form of a river.":kettleSong?"Look for En’s seal in the steam of the north library at the Court of Lanterns.":"At night the lamps in Petalfall mark the way to a pot of tea. Follow the little keeper of the road.");
            if(ActionAt(p,y+422,260,"M     Plot a course"))Show(Page.Map);
            if(ActionAt(p+277,y+422,263,"Collected rubbings"))
            {
                exhibits=true;
                soundscape?.Turn(false);
            }
        }
        else if(section==1)
        {
            for(int j=0;j<Relics.Length;j++)
            {
                bool found=(progress.finds&(1<<j))!=0;
                float a=p+45*j;
                var r=new Rect(a,y+183,38,42);
                Fill(r,j==rubbing?gilt:found?patina:C(0x41505a).linear,2);
                Text(a,y+183,38,42,(j+1).ToString(),16,j==rubbing||found?ink:vellum,true,TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){rubbing=j;soundscape?.Turn(false);}
            }
            bool has=(progress.finds&(1<<rubbing))!=0;
            Entry(1,RubbingNames[rubbing],has?Relics[rubbing].story:"No impression yet. Search the region for a place where the stone can speak.");
            if(ActionAt(p,y+422,265,"Close the archive"))exhibits=false;
        }
        if(section==2)
        {
            Entry(0,progress.metYoru?"Yoru   /   Petalfall":"Unknown tracks   /   Petalfall",progress.metYoru?
                Words.Pair("Yoru’s white socks pick up the scent of mint. Follow the tabby through the herb garden to En’s tea room.","夜罗四只白爪都沾着薄荷香。跟着这只橘猫穿过药圃，就能找到恩的茶屋。"):
                Words.Pair("Small paw prints by the southern gate. After eight at night the cat leads the way. Stop and it waits.","南门旁有串小爪印。晚上八点过后，猫儿会来引路。你停下，它也会等你。"));
            Entry(1,"Hornbacks   /   Copper Plains","When one kneels to eat, look at the others. An orange on the ground does not stay there long.");
            Entry(2,"Vents   /   Sporelight",ReadLeaf(2)?"The caps breathe in time with the children inside them. Tavi left a lamp on the highest roof.":"A keeper tends three vent flowers. What happens to the village when they close?");
        }
        if(section==3)
        {
            Entry(0,"A geologist’s rubbing",ReadLeaf(1)?"Five small grooves, cut into untouched bedrock. Their spacing is strangely familiar.":"Find the chamber under the Sun Kings’ road. Take a rubbing before the tide turns.");
            Entry(1,"Sen’s laboratory",marisSamples==3?"I tested both samples myself on the 22nd floor of the Maris Hotel. Five crests. No delay between them. How can stone remember a note?":ReadLeaf(7)?"A sliver of the page and a core from the oldest ocean floor resolved into the same lattice. Sen restarted the instrument twice.":"The night engineer has ordered a second reading on a sample. No results yet.");
            Entry(2,"On the reverse",Revealed?"The pages opened. Light poured out. Even the ground beneath our feet carries that first impression. But who held the binding?":ReadLeaf(8)?"The Choir remembers the light. Nobody on Neral saw where it began.":"A brass catch holds this sheet shut.");
        }
        if(section==4)
        {
            for(int key=1;key<=3;key++)
            {
                int carID=CarKey(key);
                bool empty=carID<0;
                var spec=empty?null:CoastCar.Fleet[carID];
                string assigned=Words.Pair(key+"    /    "+(empty?"Empty slot":spec.en),key+"    /    "+(empty?"空车位":spec.zh));
                Entry(key-1,assigned,key==1?
                    Words.Pair("Press 1–3 on open ground. A and D steer, Space brakes, K changes view and E parks at a stop.","在空地按 1–3 召唤。A、D 转向，空格刹车，K 切换视角。停稳后按 E 下车。"):
                    key==2?Words.Pair("Take the coast run opposite Solana at Port Meridian. Drive south past the wheel and cross to Starling Key for a test drive.",
                    "在子午港晴湾旅馆门前接下海岸试车委托。向南驶过摩天轮，过桥到椋鸟岛，进店免费试驾。"):
                    Words.Pair("Assign owned cars at home or at the club. Reassigning a key keeps your car. Stop and press U for a small nudge.",
                    "在家里车库或车行分配快捷键。换车不会丢失原有车辆。卡住时先停稳，按 U 在原地附近脱困。"));
            }
        }
        if(section==5)
        {
            Entry(0,"The survey reels","Revisit a memory without moving your character. Press Space or Esc at any time to return.");
            if(ActionAt(p,y+297,475,"I      The amber sky     /     1 min 48 s"))BeginFilm(Prologue);
            if(ActionAt(p,y+354,475,CanLift?"II     A maple leaf     /     18 s":"II     Learn from Jian to unlock",CanLift))BeginFilm(LessonCut);
            if(ActionAt(p,y+411,475,Revealed?"III    The other shore     /     22 s":Words.Pair("III    Turn the final page in Aurelia","III    在奥蕾莉亚翻开最后一页"),Revealed))BeginFilm(ReturnCut);
        }
        Fill(new Rect(x+19,y+512,682,1),border);
        if(ActionAt(p,y+538,120,"‹    Back"))TurnNotes(section-1);
        if(ActionAt(p+132,y+538,120,"Next    ›"))TurnNotes(section+1);
        Text(p+289,y+538,120,43,$"{section+1:00}     /     06",16,gilt);
        if(ActionAt(p+478,y+538,156,"L    Close"))Show(Page.Explore);
        float turn=1-Ease(0,.26f,Time.unscaledTime-turnTime);
        if(turn>0)Fill(new Rect(x+2,y+70,715*turn,431),card);
    }
}

sealed partial class BayAudio
{
    AudioClip parchment,clasp;
    public void Turn(bool close)
    {
        if(muted || !effects)return;
        ref AudioClip clip=ref (close?ref clasp:ref parchment);
        if(!clip)
        {
            int n=19000;
            float[] a=new float[n];
            float low=0,prev=0;
            var rng=new System.Random(427);
            for(int i=0;i<n;i++)
            {
                float u=i/(float)n,t=i/44100f;
                low=Lerp(low,(float)rng.NextDouble()-.5f,.34f);
                float grain=(low-prev)*Sin(PI*u)*(.7f+.3f*Sin(60*u));
                a[i]=close?.19f*Sin(2*PI*t*181)*Exp(-18*t)+.11f*Sin(2*PI*t*1761)*Exp(-21*t):grain;
                prev=low;
            }
            clip=AudioClip.Create(close?"Clasp":"Vellum",n,1,44100,false);
            clip.SetData(a,0);
        }
        effects.PlayOneShot(clip,.38f);
    }
}
