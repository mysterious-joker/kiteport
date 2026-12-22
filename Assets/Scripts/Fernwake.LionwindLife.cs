using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Household positions derive from the saved local hour. A conversation stops
    // the route clock, but leaves hands, expression and breathing animated.
    enum KeepDuty { Watch, Relief, Courier, Bake, Tray, Copy, Flute, Linen, Grain, Relay }
    sealed class KeepPost
    {
        public KeepDuty duty;
        public string name, prompt;
        public int face;
        public float height, yaw;
        public Figure figure;
        public Transform tool;
        public Vector3[] path;
        public float[] lengths;
        public float length;
        public KeepPost(KeepDuty duty,int face,float height,string en,string zh,float yaw,params Vector3[] path)
        {
            this.duty=duty;this.face=face;this.height=height;this.yaw=yaw;
            name=Pair(en,zh);
            prompt=Pair("E    "+en,"E    "+zh);
            this.path=path;
            lengths=new float[path.Length];
            for(int i=1;i<path.Length;i++)lengths[i]=length+=Vector3.Distance(path[i-1],path[i]);
        }
        public Vector3 Along(float metres,out Vector3 direction)
        {
            float d=Clamp(metres,0,length);
            int i=1;
            while(i<path.Length-1 && lengths[i]<d)i++;
            direction=path[i]-path[i-1];
            return path[i-1]+direction*InverseLerp(lengths[i-1],lengths[i],d);
        }
    }

    static Vector3 DutyOrigin=>Lionwind.Origin;
    KeepPost[] keepPosts;
    readonly Transform[] lionPanels=new Transform[2];
    bool householdVisible;
    void Roster()
    {
        keepPosts=new[]{
            new KeepPost(KeepDuty.Watch,3,1.03f,"Luc   /   Lion Guard","吕克   /   雄狮卫队",180,
                V(-3.2f,0,-29),V(-3.2f,0,-25.4f),V(3.2f,0,-25.4f),V(3.2f,0,-29)),
            new KeepPost(KeepDuty.Relief,0,.984f,"Berthe   /   Lion Guard","贝尔特   /   雄狮卫队",180,
                V(3.2f,0,-29),V(3.2f,0,-23.5f),V(-3.2f,0,-23.5f),V(-3.2f,0,-29)),
            new KeepPost(KeepDuty.Courier,4,.937f,"Gaspard   /   Dispatch rider","加斯帕尔   /   驿使",0,
                V(-6,0,-27),V(-6,0,-23),V(-17,0,-19),V(-17,0,21),V(-12,0,21),V(-12,0,29.8f)),
            new KeepPost(KeepDuty.Bake,1,.965f,"Clément   /   Bread oven","克莱芒   /   面包师",180,V(-27,-5,27)),
            new KeepPost(KeepDuty.Tray,6,.982f,"Odile   /   Steward","奥迪尔   /   侍从",180,
                V(26.75f,-5,32.135f),V(24,-5,32.135f),V(24,-5,40),V(24,-2.5f,46),V(24,-2.5f,46.8f),
                V(28,-2.5f,46.8f),V(28,-2.5f,46),V(28,0,40),V(28,0,38),
                V(24,0,38),V(24,0,40),V(24,3,46),V(24,3,46.8f),
                V(28,3,46.8f),V(28,3,46),V(28,6,40),V(28,6,38),
                V(24,6,38),V(24,6,34.93f),V(27.354f,6,34.93f)),
            new KeepPost(KeepDuty.Copy,5,1,"Rémi   /   Orderly room","雷米   /   文书",0,V(-9,0,32.15f)),
            new KeepPost(KeepDuty.Flute,2,.965f,"Anaïs   /   Court flute","阿娜伊丝   /   宫廷笛手",0,V(-27,6,32)),
            new KeepPost(KeepDuty.Linen,8,.954f,"Solène   /   Chambermaid","索莱娜   /   侍女",180,V(24,12,24.91f)),
            new KeepPost(KeepDuty.Grain,7,.967f,"Bastien   /   Grain mill","巴斯蒂安   /   磨坊主",0,
                V(-76,0,-76),V(-76,0,-68.9f)),
            new KeepPost(KeepDuty.Relay,1,1.018f,"Éloi   /   Relay L","埃卢瓦   /   L 号中继站",0,
                V(76,0,-60),V(76,0,-52.9f)),
        };
        // Pocket shutters slide in the interior reveal. Handles and the maid's
        // target are evaluated from the same track even across time skips.
        for(int i=0;i<2;i++)
        {
            var m=new BayMesh();
            var green=C(0x243b38);var brass=C(0xb78946);
            float s=i==0?-1:1;
            m.Box(Vector3.zero,V(1.046f,3.4f,.056f),green);
            for(int j=-1;j<=1;j++)
            {
                float y=j*1.09f;
                m.Box(V(0,y,.029f),V(.867f,.948f,.029f),brass);
                m.Box(V(0,y,.047f),V(.853f,.935f,.021f),green*.83f);
                m.Box(V(0,y,.061f),V(.702f,.802f,.024f),green*1.21f);
            }
            m.Box(V(-s*.448f,-1.21f,.083f),V(.064f,.192f,.032f),brass);
            m.Oval(V(-s*.448f,-1.21f,.12f),V(.029f,.042f,.033f),brass);
            lionPanels[i]=m.Finish("Guest chamber • sliding shutter",bay.root,bay.paint);
        }
    }
    static float BlindTravel(float hour,int index)
    {
        // West leaf drawn first at sunset, east leaf released first at dawn.
        return SmoothStep(0,1,InverseLerp(0,2,(hour-17.8f)*68-index*4))+
               1-SmoothStep(0,1,InverseLerp(0,2,(hour-6.15f)*68-(1-index)*4));
    }
    // Provide a resident's world-space station, heading and actual walking
    // speed without advancing any quest state or writing extra save fields.
    bool Rota(KeepPost post,out Vector3 p,out float heading,out float speed,out float task)
    {
        float h=Day;
        p=post.path[0];heading=post.yaw;speed=0;task=1;
        switch(post.duty)
        {
            case KeepDuty.Linen:
                bool dawn=h<12;
                float moment=(h-(dawn?6.15f:17.8f))*68;
                if(moment< -5 || moment>12)return false;
                int panel=moment<3?0:1;
                if(dawn)panel=1-panel;
                float x0=dawn?.077f:-1.127f,x1=dawn?1.127f:-.077f;
                float a=SmoothStep(0,1,InverseLerp(0,2,moment));
                float b=SmoothStep(0,1,InverseLerp(2,4,moment));
                float c=SmoothStep(0,1,InverseLerp(4,6,moment));
                p.x+=Lerp(x0,x1,a)-b*(x0+x1)+c*(x0-x1);
                speed=moment>0 && moment<6?.51f:0;
                if(moment<0 || moment>6)
                {
                    float travel=moment<0?-moment:moment-6;
                    p.z+=Min(4.3f,travel*.83f);
                    speed=travel<5.19f?.83f:0;
                    heading=moment<0?180:0;
                }
                task=moment<0 || moment>6 || (moment>2 && moment<4)?0:panel==0?-1:1;
                return true;
            case KeepDuty.Copy:return h>=7 && h<20.5f;
            case KeepDuty.Flute:return h>=16 && h<22;
            case KeepDuty.Bake:return h>=4.5f && h<14;
            case KeepDuty.Watch:
            case KeepDuty.Relief:
                float forward=(h-5.875f)*68,back=(h-17.875f)*68;
                float step=Clamp(forward,0,post.length)-Clamp(back,0,post.length);
                p=post.Along(step,out var line);
                if(step>0 && step<post.length)
                {
                    speed=1;
                    heading=Atan2(line.x,line.z)*Rad2Deg+(back>0?180:0);
                    task=0;
                }
                else task=Abs(h-6)<.4f || Abs(h-18)<.4f?1:0;
                return true;
        }
        bool tray=post.duty==KeepDuty.Tray;
        bool courier=post.duty==KeepDuty.Courier;
        if(tray && (h<6 || h>21.5f) || courier && (h<11 || h>14.5f) ||
            post.duty==KeepDuty.Grain && (h<4 || h>19))return false;
        float rate=tray?.983f:courier?1.55f:1.03f;
        float dwell=tray?8:courier?12:17;
        float run=post.length/rate;
        float pos=Repeat(h*68+(int)post.duty*6.19f,2*(run+dwell));
        bool inbound=pos>=run+dwell;
        float age=inbound?pos-run-dwell:pos;
        p=post.Along((inbound?run-age:age)*rate,out var aim);
        if(age<run)
        {
            speed=rate;
            heading=Atan2(aim.x,aim.z)*Rad2Deg+(inbound?180:0);
        }
        else if(inbound)heading=tray?0:180;
        if(tray || courier)
            task=inbound?SmoothStep(0,1,InverseLerp(run+dwell-2,run+dwell-1,age)):
                          1-SmoothStep(0,1,InverseLerp(run+1,run+2,age));
        return true;
    }

    Transform lionBreadFire;
    void HearthAndDispatches()
    {
        var fire=new BayMesh();
        for(int i=-4;i<=4;i++)
        {
            var coal=V(i*.106f,0,.046f*Sin(3.7f*i));
            fire.Oval(coal,V(.102f,.032f,.053f),C(0xf27b2e),9,5,.14f);
            var tongue=coal+V(.039f*Sin(i),.194f+.127f*Cos(i*2.85f),0);
            fire.Pole(coal,tongue,.052f,.001f,C(0xff9e47),7);
            fire.Pole(coal,tongue*.7f+coal*.3f,.032f,.002f,C(0xffed95),6);
        }
        lionBreadFire=fire.Finish("Dawn coals",bay.root,lightInk,false,false);
        lionBreadFire.position=DutyOrigin+V(-27,-4.15f,26.28f);
        var sheets=new BayMesh();
        var desk=DutyOrigin+V(-9,.836f,32.8f);
        sheets.Box(desk,V(.361f,.008f,.243f),C(0xeac995),Yaw(-4));
        sheets.Box(desk+V(0,.007f,0),V(.361f,.006f,.242f),C(0xffe5b3));
        for(int i=0;i<6;i++)sheets.Box(desk+V(-.051f,.011f,.088f-.022f*i),
            V(.16f+.063f*Sin(i*3.76f),.002f,.003f),C(0x523935));
        sheets.Finish("Duplicate orders",bay.root,bay.paint,false,false);
    }
    void LionLifeTick(float t,float dt)
    {
        if(!At(DutyOrigin,198))
        {
            if(!householdVisible)return;
            foreach(var off in keepPosts)if(off.figure!=null)off.figure.actor.gameObject.SetActive(false);
            lionBreadFire.gameObject.SetActive(false);
            householdVisible=false;
            return;
        }
        if(keepPosts==null){Roster();HearthAndDispatches();}
        householdVisible=true;
        for(int i=0;i<2;i++)
            lionPanels[i].position=DutyOrigin+V(24+(2*i-1)*(1.575f-1.05f*BlindTravel(Day,i)),14.5f,24.45f);
        bool fire=Day>=4.5f && Day<15 && At(lionBreadFire.position,43);
        if(lionBreadFire.gameObject.activeSelf!=fire)lionBreadFire.gameObject.SetActive(fire);
        if(fire)lionBreadFire.localScale=V(1,.85f+.125f*Sin(t*21)+.11f*Sin(t*13.17f),1);
        // Allocate at most one speaking rig per frame, on first approach.
        bool born=false;
        foreach(var post in keepPosts)
        {
            bool duty=Rota(post,out var local,out var bearing,out float speed,out float action);
            if(duty && post.duty==KeepDuty.Courier && page==Page.Explore)bay.keep.ExpectDoor(local);
            var at=DutyOrigin+local;
            bool indoors=post.duty is KeepDuty.Tray or KeepDuty.Bake or KeepDuty.Copy or KeepDuty.Flute or KeepDuty.Linen;
            float range=indoors?43:76;
            if(!duty || !At(at,range))
            {
                if(post.figure!=null && post.figure.actor.gameObject.activeSelf)
                    post.figure.actor.gameObject.SetActive(false);
                continue;
            }
            if(post.figure==null)
            {
                if(born)continue;
                born=true;
                bool baker=post.duty==KeepDuty.Bake;
                post.figure=Neighbor(post.face,post.name,at,bearing,post.height,resident:baker,guest:!baker);
                post.figure.OutfitKeep(post);
            }
            // Only sample a surface close to this floor. Never snap a cook to
            // the court above him or to the stair return on the next level.
            if(Physics.Raycast(at+Vector3.up*.31f,Vector3.down,out var floor,.61f,
                WorldMask,QueryTriggerInteraction.Ignore) && floor.normal.y>.72f)at.y=floor.point.y;
            var actor=post.figure.actor;
            bool fresh=!actor.gameObject.activeSelf || (actor.position-at).sqrMagnitude>1;
            if(!actor.gameObject.activeSelf)actor.gameObject.SetActive(true);
            bool speaking=page==Page.Inquiry && subject==post.name;
            var toward=Here-at;
            if(speaking && post.duty!=KeepDuty.Linen && (post.duty!=KeepDuty.Tray || action>=1) && toward.sqrMagnitude>.04f)
                bearing=Atan2(toward.x,toward.z)*Rad2Deg;
            actor.SetPositionAndRotation(at,Quaternion.Slerp(actor.rotation,Yaw(bearing),fresh?1:1-Exp(-dt*9)));
            post.figure.Perform(dt,speaking,speaking?0:speed/1.35f,true);
            post.figure.OnDuty(post,t,action,speaking);
        }
    }

    // Disposable-player QA. Check against the actual collision scene, including
    // furniture, the lower landing and both sides of every service flight.
    bool CheckKeepRoster(out string report)
    {
        if(!testRun)throw new System.InvalidOperationException();
        if(keepPosts==null){Roster();HearthAndDispatches();}
        Physics.SyncTransforms();
        int samples=0,blocked=0,departures=0;
        var notes=new System.Text.StringBuilder();
        bool Probe(Vector3 p)
        {
            samples++;
            Vector3 foot=DutyOrigin+p;
            if(!Physics.Raycast(foot+Vector3.up*.32f,Vector3.down,out var hit,.64f,WorldMask,
                QueryTriggerInteraction.Ignore) || hit.normal.y<.71f)
            {
                notes.Append(" lacks a floor at ").Append(p.ToString("F2"));return false;
            }
            var low=hit.point+Vector3.up*.39f;
            var high=hit.point+Vector3.up*1.59f;
            if(!Physics.CheckCapsule(low,high,.225f,WorldMask,QueryTriggerInteraction.Ignore))return true;
            var obstruction=Physics.OverlapCapsule(low,high,.225f,WorldMask,QueryTriggerInteraction.Ignore);
            notes.Append(" blocked at ").Append(p.ToString("F2"));
            if(obstruction.Length>0)
                notes.Append(" by ").Append(obstruction[0].name).Append(" near ")
                     .Append((obstruction[0].bounds.center-DutyOrigin).ToString("F2"));
            return false;
        }
        foreach(var post in keepPosts)
        {
            bool pass=Probe(post.path[0]);
            for(int j=1;j<post.path.Length && pass;j++)
            {
                int n=CeilToInt((post.path[j]-post.path[j-1]).magnitude/.22f);
                for(int k=1;k<=n && pass;k++)pass=Probe(Vector3.Lerp(post.path[j-1],post.path[j],(float)k/n));
            }
            if(post.duty==KeepDuty.Linen && pass)
                for(int k=0;k<=20 && pass;k++)
                    pass=Probe(post.path[0]+V(-1.127f+2.254f*k/20,0,0));
            if(!pass){blocked++;notes.Append(" (").Append(post.duty).Append(") ");}
            if(post.length>0)departures++;
        }
        bool shutters=BlindTravel(12,0)==0 && BlindTravel(23,0)==1 &&
                      BlindTravel(12,1)==0 && BlindTravel(23,1)==1;
        report=$"Lionwind household • {keepPosts.Length} posts, {departures} routes, {samples} floor and clearance probes, {blocked} obstructions, shutters {shutters}"+notes;
        return blocked==0 && shutters;
    }

    string LionLifeFocus(bool use)
    {
        if(keepPosts==null || !householdVisible)return "";
        KeepPost found=null;
        float nearest=2.77f*2.77f;
        foreach(var post in keepPosts)
        {
            if(post.figure==null || !post.figure.actor.gameObject.activeSelf)continue;
            var pos=post.figure.actor.position;
            float dist=(Here-pos).sqrMagnitude;
            if(dist>=nearest || Physics.Linecast(Here+Vector3.up*1.21f,pos+Vector3.up*1.36f,
                WorldMask,QueryTriggerInteraction.Ignore))continue;
            nearest=dist;
            found=post;
        }
        if(found==null)return "";
        if(use)Ask(found.name,found.duty switch{
            KeepDuty.Watch=>Pair("A gale catches in those lions’ throats before it reaches the pass. My grandfather knew to reef his sails at the first growl.",
                "大风还没进山口，就先灌进石狮的喉咙。我爷爷一听见低吼，就知道该收起风车上的帆了。"),
            KeepDuty.Relief=>Pair("The first guards carved those lions. The Bréval governors came centuries later. See how the palace bends round our old sword court?",
                "石狮是最早的守军凿的。过了好几百年，布雷瓦尔王朝才派来总督。瞧，整座宫殿都绕着咱们的剑庭盖呢。"),
            KeepDuty.Courier=>Pair("Take an order down to the listening gallery and they'll know you're bringing it. Every boot on the paving carries down through that grille.",
                "去听音廊送信，信还没到，人家就知道你来了。靴底一踩上石砖，脚步声就从铁栅传下去了。"),
            KeepDuty.Copy=>ResolvedStop(13)?
                Pair("The Board would only let me copy the date. Vey should see both records. She'll know which sound was his.",
                    "理事会只准我抄日期。两份记录都给薇雅看看吧，她认得出哥哥的声音。"):
                Pair("I keep a copy of every order. The expedition dispatch went downstairs to the listening gallery. Try the steps east of the sword.",
                    "每道命令我都留了副本。考察队的公文送到地下听音廊去了。从剑东边的台阶下去吧。"),
            KeepDuty.Bake=>Pair("That rumble under the dough board? The west mill. My first master could tell the grain by the way his bench shook.",
                "揉面板底下咕隆隆的，听见没？那是西磨坊。我师父光凭案板怎么抖，就知道今天磨的是什么粮。"),
            KeepDuty.Tray=>Pair("Two flights with a bowl of broth. That's how they test you for the governor's table. Come along if you like. Mind the turns!",
                "端着一碗清汤上两层楼，半滴不洒，才能去总督的宴席上侍餐。想跟就来吧，拐弯可得留神！"),
            KeepDuty.Flute=>Pair("I learned this tune at the gate. On storm nights the lions sing a third below me. Sometimes I let them have the last note.",
                "这支曲子是我在城门口学的。风暴来时，石狮的歌比我低三度。有时我会把最后一个音留给它们。"),
            KeepDuty.Linen=>Pair("Run your hand down the silk and you'll feel the old fort behind it. The governor wanted the arrow slits hidden, not filled.",
                "顺着丝绸摸下去，还能摸到老堡的墙。总督吩咐把箭孔遮住，可没说要填平。"),
            KeepDuty.Grain=>Pair("Please leave my sails alone! It's the other mill that works the brass line. Look for an L on the eastern brake.",
                "可别停了我的风车！连着铜线的是东边那座，制动杆上有个 L。"),
            _=>ResolvedStop(13)?
                Pair("You heard it too? Even with our shaft still. I'd take that recording to Vey at Winterglass.",
                    "你也听见了？明明咱们的轴都停了。把那段录音带去霜镜王国，给薇雅听听吧。"):
                Pair("Our engineers put the lions’ trick to work. Steel carries a vibration as well as stone. The lever by the sword works this very brake.",
                    "工程师从石狮身上学了一招。钢和石头一样，都能传递震动。剑旁的拉杆连的就是这道刹车。")
        },null);
        return found.prompt;
    }

    sealed partial class Figure
    {
        // The Bréval guard wears two curls of gilt wire around a lion's mask,
        // repeated on the courier's cockade and the seal on the dispatch.
        void ParadeDress(bool courier)
        {
            var m=new BayMesh();
            var braid=C(0xc58f42);var facing=C(0x731e2a);var plume=courier?pearl:facing;
            var indigo=C(0x16243c);
            float crown=courier?.222f:.296f;
            Loft(m,indigo,0,30,.005f,Level(.075f,.122f,.125f),Level(.09f,.125f,.137f),
                Level(crown,.147f,.154f),Level(crown+.004f,.001f,.001f));
            m.Oval(V(0,.078f,.123f),V(.124f,.014f,.092f),ink,22,6);
            for(int j=0;j<2;j++)
            {
                float y=crown-j*.016f;
                Loft(m,j==0?braid:facing,0,30,0,Level(y-.011f,.148f,.155f),Level(y,.149f,.156f));
            }
            var pom=V(-.107f,crown+.013f,.076f);
            for(int j=-3;j<=3;j++)
                Strand(m,Color.Lerp(plume,pearl,.05f*(j+3)),.013f,.001f,pom,
                    pom+V(.012f*j,.046f,.002f),pom+V(.015f*j,.099f,-.053f),
                    pom+V(.011f*j,.142f-.012f*Abs(j),-.113f),12);
            m.Oval(pom,Vector3.one*.033f,braid);
            float mid=(crown+.07f)*.5f;
            var badge=V(0,mid,.149f);
            m.Oval(badge,V(.032f,.035f,.009f),braid,13,8);
            m.Oval(badge+V(0,-.011f,.009f),V(.018f,.013f,.007f),gold);
            foreach(int s in both)
            {
                m.Oval(badge+V(.011f*s,.006f,.009f),V(.004f,.003f,.002f),ink);
                m.Oval(badge+V(.022f*s,.024f,0),V(.01f,.009f,.007f),gold);
                Strand(m,braid,.004f,.004f,badge,badge+V(.045f*s,-.064f,.023f),
                    V(.127f*s,mid-.049f,.096f),V(.121f*s,crown-.026f,.064f),15);
            }
            m.Finish("Bréval • watch plume",head,finish);
            var coat=new BayMesh();
            foreach(int s in both)
            {
                var pommel=V(Shoulders*s,1.476f,0);
                coat.Oval(pommel,V(.091f,.021f,.096f),braid,15,6);
                coat.Oval(pommel+V(0,.014f,0),V(.082f,.012f,.082f),facing,14,6);
                for(int i=-5;i<=5;i++)
                {
                    float angle=.25f*i;
                    var pt=pommel+V(s*.083f*Cos(angle),0,.082f*Sin(angle));
                    coat.Pole(pt,pt+V(s*.013f,-.074f,0),.0061f,.003f,gold,5);
                }
                for(int j=0;j<5;j++)
                {
                    float y=1.1f+.073f*j;
                    var start=V(.056f*s,y,.168f);
                    coat.Pole(start,V(0,y-.014f,.191f),.004f,.004f,braid,6);
                    coat.Oval(start,V(.012f,.012f,.01f),gold,10,6);
                }
                Strand(coat,indigo,.047f,.029f,V(.096f*s,.939f,-.137f),V(.119f*s,.802f,-.185f),
                    V(.056f*s,.691f,-.208f),V(.172f*s,.573f,-.22f),15,.54f);
            }
            Loft(coat,facing,0,24,.012f,Level(.984f,.197f,.147f),Level(1.018f,.187f,.145f),
                Level(1.057f,.181f,.142f));
            coat.Finish("Gilt epaulettes and frogging",body,finish);
        }

        public void OutfitKeep(KeepPost post)
        {
            if(post.duty is KeepDuty.Watch or KeepDuty.Relief or KeepDuty.Courier)
                ParadeDress(post.duty==KeepDuty.Courier);
            var m=new BayMesh();
            var wood=C(0x69351d);
            switch(post.duty)
            {
                case KeepDuty.Tray:
                    m.Box(Vector3.zero,V(.432f,.018f,.305f),wood);
                    foreach(int s in both)
                    {
                        m.Box(V(0,.011f,.149f*s),V(.432f,.017f,.007f),gold);
                        m.Box(V(.212f*s,.012f,0),V(.007f,.019f,.303f),gold);
                        m.Pole(V(.223f*s,.033f,-.062f),V(.223f*s,.033f,.062f),.009f,.009f,gold,9);
                        var dish=V(s*.104f,.012f,0);
                        m.Pole(dish,dish+V(0,.012f,0),.075f,.098f,pearl,20);
                        if(s<0)
                        {
                            m.Pole(dish+V(0,.011f,0),dish+V(0,.094f,0),.043f,.087f,pearl,22);
                            m.Pole(dish+V(0,.094f,0),dish+V(0,.096f,0),.081f,.081f,C(0x9d511f),22);
                            for(int i=0;i<4;i++)m.Oval(dish+Ring(i*2.3f)*.039f+V(0,.097f,0),V(.011f,.003f,.005f),C(0x406e3b));
                        }
                        else
                        {
                            m.Oval(dish+V(0,.067f,0),V(.084f,.045f,.071f),C(0xbe6428),17,8);
                            for(int i=-1;i<=1;i++)m.Oval(dish+V(i*.028f,.11f-.005f*Abs(i),0),V(.007f,.005f,.038f),C(0xf9c277));
                        }
                    }
                    break;
                case KeepDuty.Copy:
                    var nib=V(-.035f,-.217f,.189f);
                    var tip=V(.062f,.282f,-.115f);
                    m.Pole(nib,tip,.0024f,.004f,wood,8);
                    for(int j=0;j<34;j++)
                    {
                        float d=.631f+.011f*j;
                        var root=Vector3.Lerp(nib,tip,d);
                        var extent=Sin(j*PI/34)*.037f;
                        foreach(int s in both)m.Pole(root,root+V(s*extent,extent,-.017f),.004f,.001f,pearl,5);
                    }
                    break;
                case KeepDuty.Flute:
                    m.Pole(Vector3.zero,V(.536f,0,0),.012f,.013f,wood,16);
                    for(int j=0;j<=12;j++)
                    {
                        float x=.04f*j+.017f;
                        m.Pole(V(x,0,0),V(x+.006f,0,0),.014f,.014f,gold,12);
                        m.Oval(V(x,.012f,0),Vector3.one*.005f,ink,8,5);
                    }
                    break;
                case KeepDuty.Courier:
                    m.Pole(V(-.149f,0,0),V(.149f,0,0),.026f,.026f,pearl,15);
                    m.Pole(V(-.013f,0,0),V(.013f,0,0),.028f,.028f,rust,14);
                    m.Oval(V(0,0,.027f),V(.022f,.02f,.008f),rust);
                    m.Oval(V(0,0,.033f),V(.011f,.012f,.002f),gold);
                    break;
                case KeepDuty.Bake:
                    // A baker's peel passes right through the oven mouth.
                    m.Pole(V(.122f,.092f,-.33f),V(-.123f,-.096f,.33f),.017f,.017f,wood,10);
                    m.Oval(V(-.129f,-.1f,.381f),V(.178f,.014f,.211f),wood,21,7);
                    m.Oval(V(-.131f,-.061f,.395f),V(.101f,.048f,.177f),C(0xcc7837),18,9);
                    for(int i=-2;i<3;i++)m.Oval(V(-.131f,-.013f-.004f*Abs(i),.395f+.041f*i),
                        V(.061f,.003f,.006f),C(0xfaca83));
                    break;
                case KeepDuty.Grain:
                case KeepDuty.Relay:
                    m.Pole(V(-.105f,0,0),V(.105f,0,0),.016f,.016f,wood,12);
                    for(int k=-1;k<=1;k++)
                    {
                        m.Pole(V(k*.022f-.011f,0,0),V(k*.022f+.011f,0,0),.081f,.081f,k==0?wood:gold,17);
                        for(int j=0;j<12;j++)m.Oval(V(.04f*Sign(k),.066f*Sin(j*PI/6),.066f*Cos(j*PI/6)),
                            Vector3.one*.006f,ink,7,5);
                    }
                    break;
                default:return;
            }
            post.tool=m.Finish(post.duty+" • hand work",actor,finish);
        }

        public void OnDuty(KeepPost post,float t,float state,bool speaking)
        {
            float work=1-talking;
            float pulse=Sin(t*2.41f);
            // Attach props to the body for free travel and to the world for a
            // fixed work surface. Solve both palms against the same geometry.
            void Hold(Vector3 point,Quaternion turn,Vector3 left,Vector3 right)
            {
                post.tool.SetLocalPositionAndRotation(point,turn);
                Reach(-1,StreetGrip(point+turn*left));
                Reach(1,StreetGrip(point+turn*right));
            }
            switch(post.duty)
            {
                case KeepDuty.Relief:
                case KeepDuty.Watch:
                    if(state>0 && !speaking)Reach(1,V(.126f,1.696f,.184f));
                    break;
                case KeepDuty.Linen:
                    if(state!=0)Reach(state<0?1:-1,StreetGrip(V(0,1.37f,.35f)));
                    break;
                case KeepDuty.Copy:
                    var pen=V(.064f+.068f*Sin(1.42f*t),1.066f+.011f*Sin(t*16)+.19f*talking,.463f-.131f*talking+.021f*Sin(2.8f*t));
                    post.tool.localPosition=pen;
                    Reach(1,StreetGrip(pen));
                    Reach(-1,V(-.114f,.996f,.323f));
                    head.localRotation*=Quaternion.Euler(work*28,4*work*pulse,0);
                    break;
                case KeepDuty.Tray:
                    // The tray stays beside the banquet place while Odile
                    // takes the service stair back to collect her next order.
                    if(state<=0)
                    {
                        post.tool.SetPositionAndRotation(DutyOrigin+V(27.354f,6.855f,34.442f),Yaw(180));
                        break;
                    }
                    float bend=1-state;
                    var waist=Vector3.up*.94f;
                    var before=body.localRotation*waist;
                    body.localRotation*=Quaternion.Euler(bend*32,0,0);
                    body.localPosition+=before-body.localRotation*waist;
                    Hold(V(0,1.099f-.228f*bend,.389f+.108f*bend),Quaternion.identity,
                        V(-.223f,.033f,0),V(.223f,.033f,0));
                    break;
                case KeepDuty.Courier:
                    if(post.tool.gameObject.activeSelf!=(state>0))post.tool.gameObject.SetActive(state>0);
                    if(state>0)Hold(V(.024f,1.2f,.276f),Quaternion.Euler(0,0,12),V(-.119f,0,0),V(.103f,0,0));
                    break;
                case KeepDuty.Flute:
                    var lip=head.TransformPoint(V(0,-.045f,.132f));
                    var start=Vector3.Lerp(V(-.165f,1.26f,.35f),actor.InverseTransformPoint(lip),work);
                    Hold(start,Quaternion.Euler(0,-36*work,-9-4*pulse),V(.091f,0,0),V(.312f,0,0));
                    break;
                case KeepDuty.Bake:
                    Hold(V(.036f,1.116f+.033f*pulse+.036f*talking,.319f+.09f*pulse*work),
                        Quaternion.identity,V(-.059f,-.049f,.16f),V(.079f,.065f,-.211f));
                    head.localRotation*=Quaternion.Euler(17*work,0,0);
                    break;
                case KeepDuty.Grain:
                case KeepDuty.Relay:
                    Hold(V(0,1.181f+.049f*pulse,.335f),Quaternion.Euler(37*t,0,0),
                        V(-.085f,0,0),V(.085f,0,0));
                    head.localRotation*=Quaternion.Euler(15*work,0,0);
                    break;
            }
        }
    }
}
