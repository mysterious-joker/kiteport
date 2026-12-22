using System;
using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static BayMesh;

public sealed partial class Fernwake
{
    IEnumerator LionReview(Action<bool,string> check,Func<string,IEnumerator> photo,string folder)
    {
        if(!testRun) yield break;
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-lionRamp")>=0){
            yield return RampChecks(check,photo);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-lionMechanism")>=0){
            yield return MillStudy(check,folder);yield break;
        }
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-lionWalk")>=0 || Array.IndexOf(Environment.GetCommandLineArgs(),"-lionFilm")>=0){
            yield return LionWalk(check,folder);yield break;
        }
        welcome=false;hud=false;worldHours=11;Show(Page.Explore);SetLight();
        var o=V(-1330,14,605);
        Place(o+V(0,.14f,-18),0);
        yield return null;
        architectureCamera=true;
        avatar.gameObject.SetActive(false);
        IEnumerator Study(string label,Vector3 from,Vector3 to,float angle=58)
        {
            eye.transform.SetPositionAndRotation(o+from,Quaternion.LookRotation(to-from));
            eye.fieldOfView=angle;
            yield return photo("Lion"+Application.version+label);
        }
        yield return Study("Court",V(0,2,-25),V(0,8,20),67);
        yield return Study("Gate",V(-4,2.5f,-62),V(0,7,-32),63);
        yield return Study("Air",V(-65,59,-107),V(0,8,8),61);
        yield return Study("Sword",V(-6,1.7f,-5),V(0,3,0),64);
        yield return Study("Entry",V(0,1.7f,7),V(0,6,24),72);
        yield return Study("Mills",V(37,5,-71),V(76,11,-51),59);
        check(CheckKeepRoster(out var roster),roster);
        void StageHere(float x,float y,float z){
            Place(o+V(x,y+.13f,z),0);Physics.SyncTransforms();
            bay.keep.Tick(time+.6f,.05f,Here,Braked,Day);
        }
        StageHere(-28,0,-15);yield return Study("Stable",V(-28,1.6f,-15),V(-33,1.3f,-13),76);
        StageHere(72,0,-54);yield return Study("Brake",V(72,1.7f,-54),V(74,1.17f,-52.5f),79);
        StageHere(0,6,26);yield return Study("Audience",V(-1.15f,7.55f,28.6f),V(2.55f,8.45f,34.2f),71);
        yield return Study("Stair",V(-16,2,6),V(-10,5,18),78);
        StageHere(0,12,26);yield return Study("Window",V(.36f,13.69f,24.63f),V(0,2,0),61);
        yield return Study("Both",V(0,13.94f,24.37f),V(0,5.6f,-47),73);
        StageHere(-24,12,30);yield return Study("Library",V(-22.8f,13.61f,27.8f),V(-25,14.15f,33.75f),74);
        StageHere(0,6,42);yield return Study("Council",V(.63f,7.7f,41.92f),V(-.48f,7.6f,45.7f),79);
        StageHere(0,-10,-4);yield return Study("Grille",V(-1.34f,-8.47f,-4.72f),V(-1,-5.1f,0),76);
        yield return Study("Seal",V(-.7f,-6.76f,-2.1f),V(0,-6.6f,-.26f));
        yield return Study("Glass",V(.65f,-8.16f,-3.85f),V(-.17f,-8.55f,-1.73f),71);
        StageHere(26,9,46);yield return Study("Return",V(25,10.54f,43.2f),V(26,10.37f,47.6f),61);
        StageHere(0,24,51);yield return Study("Regulator",V(-.8f,25.9f,50.02f),V(0,26.3f,54),67);
        StageHere(0,30,63);yield return Study("Platform",V(-1,32.65f,50.2f),V(0,13,0),66);
        StageHere(0,0,-20);worldHours=19;SetLight();
        yield return Study("Dusk",V(-9,2,-17),V(0,9,23),64);
        worldHours=22;SetLight();
        StageHere(-1,0,-18);yield return Study("Night",V(7,2,-21),V(-1,8,22),64);
        worldHours=11;SetLight();
        architectureCamera=false;avatar.gameObject.SetActive(true);eye.fieldOfView=56;
        const float dt=1/40f;
        bool Go(float x,float z,float h=-100)
        {
            Vector3 delta=V(x+o.x-Here.x,0,z+o.z-Here.z);
            int steps=CeilToInt(delta.magnitude*15)+52;
            while(steps-->0 && delta.magnitude>.175f)
            {
                Move(delta.normalized,false,false,dt);
                delta=V(x+o.x-Here.x,0,z+o.z-Here.z);
            }
            if(delta.magnitude>.18f || h> -99 && Abs(Here.y-o.y-h)>.36f){
                Debug.LogWarning("Lion stopped "+(Here-o)+" towards "+V(x,h,z));return false;
            }
            return true;
        }
        bool Steps(int s,float y,bool down=false)
        {
            float a=s*(down?28:24),b=s*(down?24:28);
            return Go(a,38)&&Go(a,46.8f)&&Go(b,46.8f)&&Go(b,38,y);
        }
        // Sweep the actual terrain layer over the footprint and margins. An
        // overhead ray spanning the planet alone could hide a missing deck.
        int samples=0,misses=0;
        for(int ix=-208;ix<=208;ix++)for(int iz=-217;iz<=215;iz++){
            var start=o+V(ix*.25f+.032f,.7f,iz*.25f+.026f);
            samples++;
            if(Physics.Raycast(start,Vector3.down,11.1f,1<<3,QueryTriggerInteraction.Ignore))continue;
            if(misses++<3) Debug.LogWarning("Missing ground at "+(start-o));
        }
        check(misses==0,$"ground below {samples} points in and around the excavation, {misses} misses");
        StageHere(0,0,-99);
        check(Go(0,-4,0),"road to blade "+(Here-o));
        Interact();Decide(0);check(Braked && !ResolvedStop(13),"brake before proof");
        for(int i=0;i<110;i++)bay.keep.Tick(time,dt,Here,Braked,Day);
        check(bay.keep.Speed==0,"stop test axle");
        bool approach=Go(-6,-4)&&Go(-14,10);
        for(int j=1;j<=24 && approach;j++)approach=GoPoint(Lionwind.Curve(-1,j/24f));
        bool GoPoint(Vector3 p)=>Go(p.x,p.z,p.y);
        check(approach && Go(0,20.4f,6)&&Go(0,38,6),"west horseshoe through audience "+(Here-o));
        check(Steps(-1,12)&&Steps(-1,17.5f),"upper flights "+(Here-o));
        check(Go(-16,38)&&Go(-16,58,24)&&Go(-7.8f,58)&&Go(-7.8f,51)&&Go(-5,51)&&Go(-5,65.7f,30),"signal stair "+(Here-o));
        check(Go(5,65.7f)&&Go(5,51,24)&&Go(7.8f,51)&&Go(7.8f,58)&&Go(16,58)&&Go(16,38,17.5f),"cross roof to other stair "+(Here-o));
        check(Steps(1,12,true)&&Steps(1,6,true)&&Steps(1,0,true)&&Steps(1,-5,true)&&Steps(1,-10,true),"full service descent "+(Here-o));
        check(Go(0,38)&&Go(0,4,-10)&&!swimming,"rock tunnel to gallery "+(Here-o));
        StageHere(0,-10,38);
        check(Go(0,13)&&Go(0,3,-10)&&!swimming,"foundations from cistern");
        StageHere(-35,0,22);check(Go(-35,38,-5)&&Go(-24,38,-5),"service ramp into kitchens");
        StageHere(10.5f,0,-13);
        check(Go(10.5f,13,-10)&&Go(0,13)&&Go(0,3,-10)&&Go(-4,3)&&Go(-4,-4)&&Go(0,-4,-10),"court stair to records "+(Here-o));
        eye.transform.position=o+V(.63f,-8.42f,-4.54f);eye.transform.LookAt(o+V(-.1f,-8.54f,-1.36f));
        architectureCamera=true;avatar.gameObject.SetActive(false);yield return photo("SmokedGlass");
        architectureCamera=false;avatar.gameObject.SetActive(true);
        Save();ReadProgress();check(RestoreFoothold()&&Braked && !swimming,"reload in gallery");
        int coins=progress.coins,leaves=LeafCount;
        Interact();yield return photo("RelayProof");Words.Set(true);yield return photo("RelayZH");Words.Set(false);Decide(0);Show(Page.Explore);
        check(ResolvedStop(13)&&progress.coins==coins+400&&LeafCount==leaves,"Miran and report, one lead without leaf");
        Interact();Decide(0);Show(Page.Explore);
        check(progress.coins==coins+400 && progress.records.FindAll(r=>r.key=="trace.13").Count==1,"replay without duplicates");
        check(Go(-4,-4)&&Go(-4,3)&&Go(0,3)&&Go(0,13)&&Go(10.5f,13)&&Go(10.5f,-13,0),"court stair return "+(Here-o));
        StageHere(5,0,-27);
        check(Go(42,-27)&&Go(47,-22)&&Go(66,-22)&&Go(66,-51)&&Go(72,-51),"east tunnel to control mill "+(Here-o));
        StageHere(-64,0,-67);check(Go(-73,-67),"grain mill from east");
        StageHere(-47.5f,0,-11);check(Go(-47.5f,14,8)&&Go(-52,14,8)&&Go(-52,-35,8)&&Go(52,-35,8)&&Go(52,77,8)&&Go(-52,77,8)&&Go(-52,14,8),"circuit of ramparts "+(Here-o));
        for(int level=0;level<4;level++){
            float y=new[]{-5f,0,6,12}[level];
            StageHere(-24,y,38);
            for(int x=-24;x<=24;x+=12){
                check(Go(x,38)&&Go(x,30,y)&&Go(x,38,y),"room "+x+" floor "+y+" return via gallery "+(Here-o));
            }
        }
        foreach(int side in new[]{-1,1}){
            StageHere(12*side,12,29);
            check(Go(12*side,21.53f,12)&&!Go(12*side,20.12f)&&Go(12*side,29,12),"balcony and guard rail "+side);
        }
        StageHere(0,12,26);
        check(!Go(0,23),"casement holds");
        velocity=Vector3.zero;Interact();for(int n=0;n<32;n++)Follow(.05f);
        check(atCasement&&casementBlend==1,"inspection at study window");
        yield return photo("Casement");
        Interact();
        StageHere(0,36,62);int oldLeaves=progress.leaves;progress.leaves|=32;
        ToggleLift();ToggleLift();
        for(int n=0;n<300 && flying;n++)Fly(Vector3.zero,false,dt);
        check(!flying && Abs((Here-o).y-30)<.14f,"flight landing on parapet "+(Here-o));
        progress.leaves=oldLeaves;
        StageHere(10.5f,0,-13);keepPlan=true;hud=true;Words.Set(true);
        yield return photo("LionPlanCN");Words.Set(false);hud=false;keepPlan=false;
        foreach(int side in new[]{-1,1}){
            StageHere(21*side,0,-27);
            check(Go(21*side,-9)&&Go(28*side,-9,0)&&Go(21*side,-9)&&Go(21*side,3)&&Go(28*side,3,0)&&Go(21*side,3)&&Go(21*side,21),"wing halls "+side);
        }
        StageHere(35,-4,-46);check(Go(50,-46,0),"ditch exit");
        StageHere(74,0,-52);Interact();Decide(1);check(!Braked,"release at mill");
        Interact();Decide(0);check(Braked,"reapply at mill");
        Save();ReadProgress();
        check(ResolvedStop(13) && Braked && progress.coins==coins+400,"resolved lead and mill retained on disk");
        // Model the prior JSON schema by omitting just the two new fields.
        // The lead, stamped trace and money came from the interaction above.
        if(saveFile!=null){
            var data=File.ReadAllText(saveFile);
            var old=System.Text.RegularExpressions.Regex.Replace(data,"\"(relayBrake|reliefPin)\"\\s*:\\s*[0-9]+,","");
            check(!old.Contains("relayBrake") && !old.Contains("reliefPin"),"old-format test fixture");
            File.WriteAllText(saveFile,old);
            ReadProgress();
            check(Braked && progress.relayBrake==0 && ResolvedStop(13) && progress.coins==coins+400,"legacy completed lead uses isolated line");
            StageHere(0,-10,-4);Interact();Decide(0);Show(Page.Explore);
            check(progress.coins==coins+400 && progress.records.FindAll(r=>r.key=="trace.13").Count==1,"old-format replay pays nothing");
        }
    }
    IEnumerator MillStudy(Action<bool,string> check,string folder)
    {
        if(!testRun)yield break;
        var o=Lionwind.Origin;
        welcome=false;hud=false;worldHours=11;Show(Page.Explore);SetLight();
        Place(o+V(0,.14f,-4),0);
        Time.captureFramerate=24;
        yield return null;
        architectureCamera=true;
        avatar.gameObject.SetActive(false);
        eye.transform.SetPositionAndRotation(o+V(0,13.94f,24.37f),Quaternion.LookRotation(V(0,-8.34f,-71.37f)));
        eye.fieldOfView=73;
        string path=Path.Combine(folder,"MillStudy");
        Directory.CreateDirectory(path);
        var end=new WaitForEndOfFrame();
        var site=bay.keep;
        var grain=site.SailRotation(0);var relay=site.SailRotation(1);
        for(int i=0;i<300;i++){
            if(i==40){
                check(Quaternion.Angle(grain,site.SailRotation(0))>10 && Quaternion.Angle(relay,site.SailRotation(1))>10,"both sails turn before braking");
                Interact();Decide(0);Show(Page.Explore);
            }
            if(i==68)check(Braked && site.Speed>.12f && site.Speed<.91f,"east sails coasting");
            if(i==108){grain=site.SailRotation(0);relay=site.SailRotation(1);}
            if(i==180){
                float west=Quaternion.Angle(grain,site.SailRotation(0)),east=Quaternion.Angle(relay,site.SailRotation(1));
                check(west>22 && east<.1f && site.Speed==0,$"after brake west {west:F2} deg, east {east:F2} deg over 72 frames");
                Place(o+V(0,-9.9f,-4),0);
                avatar.gameObject.SetActive(false);
                eye.transform.SetPositionAndRotation(o+V(.35f,-8.21f,-3.9f),Quaternion.LookRotation(V(-.44f,-.31f,2.31f)));
                eye.fieldOfView=74;
                site.Replay();
            }
            if(i==231){
                var at=V(-1.34f,-8.47f,-4.72f);
                eye.transform.SetPositionAndRotation(o+at,Quaternion.LookRotation(V(-1,-5.1f,0)-at));
                eye.fieldOfView=76;
            }
            yield return end;
            var shot=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(path,i.ToString("0000")+".jpg"),shot.EncodeToJPG(95));
            Destroy(shot);
        }
        Time.captureFramerate=0;
        SetMuted(false);SetMusicVolume(0);
        var mix=eye.gameObject.AddComponent<BayMixCheck>();
        site.Replay();
        yield return new WaitForSecondsRealtime(7.92f);
        check(mix.Finish(Path.Combine(folder,"Relay.wav")),"listening gallery audio");
    }

    IEnumerator RampChecks(Action<bool,string> check,Func<string,IEnumerator> photo)
    {
        if(!testRun || saveFile==null || !Path.GetFileName(saveFile).StartsWith("fernwake-check-",StringComparison.Ordinal))
            throw new InvalidOperationException("Ramp checks require a disposable profile.");
        welcome=false;hud=true;worldHours=6.6f;SetLight();Show(Page.Explore);
        var o=Lionwind.Origin;
        string tag="B1-"+Application.version;
        Words.Set(true);
        void StartAt(float x,float z,float direction)
        {
            Place(o+V(x,-4.88f,z),direction);
            Physics.SyncTransforms();
            velocity=Vector3.zero;Follow(.08f);
        }
        // Start inside the service door. Walk out, turn into each wall return,
        // keep pushing, then release the controls and let momentum settle.
        foreach(int sign in new[]{1,-1}){
            StartAt(-29.74f,38.64f,270);
            for(int i=0;i<10;i++)Move(Vector3.left,false,false,1/30f);
            for(int i=0;i<52;i++)Move(Vector3.forward*sign,false,false,1/30f);
            for(int i=0;i<30;i++)Move(Vector3.zero,false,false,1/30f);
            yaw=sign>0?0:180;pitch=4;
            for(int i=0;i<20;i++)Follow(.05f);
            var at=Here-o;
            check(!swimming && body.isGrounded && Abs(at.y+5)<.2f && at.z>35 && at.z<40,
                "B1 delivery door "+sign+" "+at+" swimming="+swimming);
            yield return photo(tag+(sign>0?"-North":"-South"));
        }
        // The stone roof hides both gaps from vertical probes. Exercise the
        // wall joins with the player capsule, including angled running jumps.
        foreach(int hz in new[]{15,30,60}){
            int misses=0,runs=0;
            foreach(int sign in new[]{1,-1})
            foreach(float x in new[]{-31.87f,-31.5f,-31.1f,-30.65f,-30.27f})
            foreach(float dx in new[]{0f,.25f,-.25f})
            foreach(bool hop in new[]{true,false}){
                runs++;
                StartAt(x,37.5f,0);
                progress.hasSafe=false;
                var dir=V(dx,0,sign).normalized;
                for(int i=0;i<2*hz;i++){
                    Move(i<hz?dir:Vector3.zero,true,i==0 && hop,1f/hz);
                    var q=Here-o;
                    // A diagonal run can take the ramp up or pass through the
                    // kitchen door onto the first six metres of the B2 stairs.
                    // Check the actual slope. A rescue must never mask a fall.
                    bool ramp=q.z<35 && q.z>=24 && q.x>=-38 && q.x<=-32;
                    bool stair=q.z>40 && q.z<=48 && q.x> -30 && q.x<=-26;
                    bool landing=q.z>=35 && q.z<=40 && q.x>=-38 && q.x<=-26;
                    float floor=-5+(ramp?(35-q.z)*5/11:stair?-Min(q.z-40,6)*2.5f/6:0);
                    if(swimming || q.y<floor-.12f || !(landing || ramp || stair) || progress.hasSafe || i==2*hz-1 && !body.isGrounded){
                        if(misses++<3)Debug.LogWarning("Ramp seam "+q+" from "+x+" dir "+dir);
                        break;
                    }
                }
            }
            check(misses==0,$"B1 landing {hz} Hz / {runs} approaches / {misses} escapes");
        }
        // Save during an invalid dive, then simulate an old build that
        // missed the check. Never use the regular adventure for this.
        var underwater=o+V(-36.44f,-14.896f,42.65f);
        var kitchen=o+V(-29.76f,-4.962f,38.636f);
        Place(underwater,176.68f);swimming=true;swimAmount=1;
        progress.hasSafe=true;progress.safe=kitchen;
        progress.health=3;progress.spirit=88;progress.relayBrake=1;progress.leaves=15;
        int balance=progress.coins;
        Save();ReadProgress();
        check(progress.localResume && !progress.wasDiving && Vector3.Distance(progress.lastFoot,kitchen)<.12f,"save guard uses dry foothold");
        progress.localResume=true;progress.wasDiving=true;progress.lastFoot=underwater;progress.lastYaw=176.68f;
        File.WriteAllText(saveFile,JsonUtility.ToJson(progress));
        ReadProgress();Place(BayIsland.AureliaSpawn,0);
        bool restored=RestoreFoothold();
        for(int i=0;i<12;i++)Follow(.05f);
        check(restored && !swimming && body.isGrounded && Vector3.Distance(Here,kitchen)<.12f && Abs(yaw-90)<.1f && cameraArm>2,
            "restore undercroft save "+Here+" swimming="+swimming);
        yield return photo(tag+"-Resume");
        Save();ReadProgress();
        check(RestoreFoothold() && !progress.wasDiving && !swimming && Vector3.Distance(Here,kitchen)<.12f &&
            progress.health==3 && progress.spirit==88 && progress.coins==balance && progress.leaves==15 && progress.relayBrake==1,
            "second reload keeps health, spirit, wallet, leaves and mill");
        foreach(bool missing in new[]{false,true}){
            progress.lastFoot=underwater;progress.wasDiving=true;
            progress.hasSafe=!missing;progress.safe=o+V(-31,-4.96f,40);
            check(RestoreFoothold() && !swimming && body.isGrounded && Vector3.Distance(Here,o+V(-35,-4.96f,38))<.12f,
                "safe landing when prior foothold is "+(missing?"missing":"inside the repaired wall"));
        }
        foreach(bool airborne in new[]{false,true}){
            Place(o+V(-36.44f,-10.7f,42.65f),10);fallDistance=18;
            if(airborne){flying=true;Fly(Vector3.zero,false,.03f);}
            else Move(Vector3.zero,false,false,.03f);
            check(!flying && !swimming && body.isGrounded && Here.y>8.9f && progress.health==3 && fallDistance==0,"intercept below B2, flying="+airborne);
        }
        Place(o+V(0,-9.87f,-4),0);Save();ReadProgress();
        check(RestoreFoothold() && !swimming && Abs(Here.y-4)<.12f,"legitimate B2 gallery resume");
        Place(V(-490,-22,194),0);swimming=true;Save();ReadProgress();
        check(RestoreFoothold() && swimming && Here.y< -21,"legitimate Pearl Sanctuary dive resume");
    }
}
