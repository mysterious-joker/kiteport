using System.Collections;
using UnityEngine.InputSystem.LowLevel;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    // Keyboard events reach the same Update / Walk / Interact pipeline as human play.
    // Only inter-region travel is staged. Never open a real profile in this mode.
    Keyboard scriptedKeys;
    bool LiveInput=>!testRun || atelierPlay || scriptedKeys!=null;
    IEnumerator InputRoute(Action<bool,string> verify,Func<string,IEnumerator> photo)
    {
        if(!testRun)throw new InvalidOperationException();
        SetMuted(true);scriptedKeys=InputSystem.AddDevice<Keyboard>();welcome=true;Follow(.1f);
        bool failed=false;
        void Check(bool ok,string note){failed|=!ok;verify(ok,"keys / "+note+" "+Here+" "+page);}
        var frame=new WaitForEndOfFrame();
        IEnumerator Keypress(Key key,int frames=1)
        {
            InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(key));
            for(int i=0;i<frames;i++)yield return frame;
            InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState());
            yield return frame;
        }
        IEnumerator Keys(params Key[] keys)
        {
            foreach(var key in keys)yield return Keypress(key);
        }
        void StageAt(Vector3 p,float facing=0)
        {
            Place(p,facing);Follow(.1f);
        }
        yield return frame;
        yield return Keys(Key.Enter,Key.F2,Key.Space,Key.J);
        Check(page==Page.Explore && progress.watched && LeafCount==0 && progress.coins==1000 && !OwnCar(1),"skip to fresh outdoor start");
        yield return Keypress(Key.A,17);
        for(int i=0;i<60 && AtStation()!=0;i++)yield return Keypress(Key.W,4);
        yield return Keys(Key.E,Key.E,Key.Space);
        Check(page==Page.Book && LeafCount==1 && progress.surge==300 && OpenStop==16,"first leaf, skip pickup, no inference");
        yield return Keys(Key.Escape);
        for(int i=0;i<15 && !At(FirstEcho,2.4f);i++)yield return Keypress(Key.S,4);
        yield return Keys(Key.E);
        yield return photo("OrenPlate");
        Check(page==Page.Inquiry && OpenStop==0,"walk back to loose plate");
        yield return Keys(Key.F2,Key.Digit1);
        StageAt(BayGaugeGround+Vector3.back*1.6f);
        yield return Keys(Key.E,Key.Digit1,Key.E,Key.E);
        Check(!ResolvedStop(0) && page==Page.Inquiry,"repeated interact never chooses");
        for(int i=0;i<88;i++)yield return frame;
        yield return photo("PenReplay");
        yield return Keys(Key.F2);
        yield return photo("PenReplayCN");
        yield return Keys(Key.Digit1,Key.Digit1,Key.Digit2);
        Check(OpenStop==3,"canal after a local retry");
        yield return Keys(Key.Escape);
        StageAt(Relics[1].p+Vector3.back);
        yield return Keys(Key.E,Key.Digit1,Key.Digit2,Key.Digit1);
        Check(progress.backup && OpenStop==18,"two channels and early wheel");
        StageAt(Instrument(1)+Vector3.back);
        yield return Keys(Key.E,Key.Digit1);
        yield return photo("SaffronTest");
        yield return Keys(Key.Digit1);
        StageAt(Witness(1)+Vector3.back);
        yield return Keys(Key.E,Key.Digit1,Key.E,Key.E);
        Check(progress.waterOath==1,"uncommitted choice");
        yield return Keys(Key.Digit2,Key.Escape);
        Check(progress.waterOath==3 && OpenStop==1,"eastern grove");
        StageAt(V(620,-14.88f,578),90);
        yield return Keys(Key.G,Key.E);
        yield return photo("EchoLock");
        yield return Keys(Key.Digit2,Key.Digit3,Key.Digit1,Key.Space,Key.Escape);
        Check(progress.leaves==3 && OpenStop==17 && !swimming,"correct seal order");
        yield return Keys(Key.L,Key.F2);yield return photo("FiveLeads");
        yield return Keys(Key.Escape);
        Save();ReadProgress();
        Check(RestoreFoothold() && progress.waterOath==3 && progress.backup && OpenStop==17 && progress.coins==8000,"reloaded dry checkpoint and wallet");
        if(!failed && Array.IndexOf(Environment.GetCommandLineArgs(),"-bayTownKeys")>=0)
        {
            // Leave branch choices uncommitted across a language change.
            StageAt(BayIsland.Stacks(0,.06f,12.05f),270);
            yield return Keys(Key.E,Key.F2);
            Check(page==Page.Inquiry && progress.libraryLoan,"lending card after language switch");
            yield return photo("LedgerKeys");
            yield return Keys(Key.Escape);
            StageAt(BayIsland.Stacks(5.4f,.06f,1.68f),270);
            for(int i=0;i<35 && Here.x> -41.2f;i++)yield return Keypress(Key.W,4);
            Check(Here.y>8 && Here.x< -40.7f,"climb the reading gallery");
            yield return photo("OnGallery");
            StageAt(BayIsland.Stacks(0,4.06f,12.91f),270);
            yield return Keys(Key.E,Key.E,Key.F2);
            Check(page==Page.Inquiry && !progress.librarySky,"E and F2 do not choose the sky");
            yield return Keys(Key.Digit1,Key.E,Key.Digit2);
            Check(progress.librarySky && page==Page.Explore,"retry and open the swan");
            StageAt(V(0,4.16f,-298.2f));
            for(int i=0;i<80 && Here.z< -268;i++)yield return Keypress(Key.W,5);
            Check(Here.z> -269 && Here.y>14,"enter Crown Hall up the stone stair");
            yield return photo("EnteringHall");
            StageAt(V(1.94f,14.2f,-265),90);
            yield return Keys(Key.E);
            Check(progress.millClosed,"lower the miniature sluice");
            yield return Keys(Key.E);
            Check(!progress.millClosed,"restart the mill");
        }
        if(!failed && Array.IndexOf(Environment.GetCommandLineArgs(),"-bayAllKeys")>=0)
        {
            // Use the level's interactions. Arrival points shorten the empty travel intervals.
            var one=Key.Digit1;var two=Key.Digit2;var three=Key.Digit3;var e=Key.E;var back=Key.Escape;
            var skip=Key.Space;
            IEnumerator AtSite(Vector3 p,params Key[] buttons)
            {
                StageAt(p);yield return frame;
                yield return Keys(buttons);
            }
            IEnumerator Done(int n,int expected)
            {
                Check(ResolvedStop(Journey[n-1].port) && LeafCount==expected,"lead "+n.ToString("00"));
                if(page!=Page.Explore)yield return Keys(back);
                yield return Keys(Key.F2);
            }
            yield return AtSite(Instrument(0)+Vector3.back,e,one,one);
            yield return AtSite(Witness(0)+Vector3.back,e,two,one);
            yield return Done(6,2);
            yield return AtSite(V(453,12.1f,-850),e,one);
            foreach(var point in Roots)yield return AtSite(point+Vector3.back,Key.G);
            yield return AtSite(V(453,12.1f,-850),e,two,skip);yield return Done(7,3);
            yield return AtSite(Relics[2].p+Vector3.back,e,one,two);yield return Done(8,3);
            StageAt(V(-490,-22,194));swimming=true;yield return Keys(e,one);
            foreach(var point in Currents)
            {
                StageAt(point+Vector3.back);swimming=true;yield return frame;yield return frame;
            }
            StageAt(PilotBell+Vector3.right*2.8f);swimming=true;yield return Keys(e,one);
            Check(TraceDone(5) && !ReadLeaf(3),"bell plinth before Iru’s mark");
            yield return Keys(back);
            StageAt(V(-490,-22,194));swimming=true;yield return Keys(e,one,skip);yield return Done(9,4);
            yield return AtSite(V(-433.2f,9.14f,-795),e,Key.G,three,one,two,skip);yield return Done(10,5);
            yield return AtSite(Weights+Vector3.right*1.25f,e,one);yield return Done(11,5);
            yield return AtSite(V(937,215.15f,-1156),e,one);
            yield return AtSite(WindStone+Vector3.back*2.5f,e,one,one,three,one,skip);
            Check(flying,"control after lesson");
            yield return Keypress(Key.W,215);
            if(page==Page.Taking)yield return Keys(skip);
            yield return Done(12,6);
            yield return AtSite(Relics[12].p+Vector3.back,e,one,one);yield return Done(13,6);
            yield return AtSite(V(1251,9.1f,108),e,one,skip);yield return Done(14,7);
            yield return AtSite(Relics[8].p+Vector3.back,e,one,two);yield return Done(15,7);
            yield return AtSite(TideGauge+Vector3.right*1.25f,e,one,two);yield return Done(16,7);
            yield return AtSite(V(-970,5.16f,-529),Key.N,e,one,skip);yield return Done(17,8);
            yield return AtSite(Relics[7].p+Vector3.back,e,one);
            for(int n=0;n<230 && bay.keep.Speed>0;n++)yield return frame;
            yield return AtSite(Lionwind.Origin+V(0,-9.86f,-4),e,one);yield return Done(18,8);
            yield return AtSite(V(622,32.1f,1287),e,one);
            yield return AtSite(Tracks,e,one);yield return AtSite(IceSeam,Key.G,one);
            yield return AtSite(V(622,32.1f,1287),e,two);
            yield return photo("VeyDecision");
            yield return Keys(one,skip);yield return Done(19,9);
            yield return AtSite(WinterVista.Horn+Vector3.back*2,e,two);
            yield return AtSite(WinterVista.Vane(0)+Vector3.back*2,e,one);
            yield return AtSite(WinterVista.Vane(1)+Vector3.back*2,e,two);
            yield return AtSite(WinterVista.Horn+Vector3.back*2,e,one);yield return Done(20,9);
            yield return AtSite(WinterVista.Chart+V(0,.26f,-2),e,one,e,one,e,three);yield return Done(21,9);
            yield return AtSite(Stations[9].at-Vector3.right*2.5f,e,one,e,e);
            Check(!ReadLeaf(9) && progress.focused==1,"repeated E holds the last decision");
            yield return Keys(two,skip,back);
            Check(progress.ending==2 && LeafCount==10 && !Revealed,"blank tenth face");
            Vector3 shop=BayIsland.AureliaWatch+Vector3.left*2.57f;
            yield return AtSite(shop,e,one);
            yield return AtSite(BayIsland.AureliaClock,e,two,one);
            yield return AtSite(shop,e,one);
            yield return AtSite(BayIsland.AureliaClock,e,two,one);
            yield return AtSite(BayIsland.AureliaFountain,e,skip);
            Check(Stage==2 && !Revealed,"watch test and first chime");
            yield return AtSite(BayIsland.AureliaVault,e,one,one,skip);
            Check(Stage==4 && Revealed,"late reverse shot");
            yield return AtSite(BayIsland.AureliaShore,e,one,skip);
            yield return AtSite(BayIsland.AureliaBed,e,two,skip);
            Check(Stage==5 && welcome && System.IO.File.Exists(saveFile+".last-night"),"assembly and returnable departure");
            System.IO.File.Delete(saveFile+".last-night");
        }
        else if(!failed)
        {
            StageAt(V(617,-14.94f,603));yield return frame;
            yield return Keys(Key.E,Key.Digit2);
            Check(progress.balanced,"open the balance wall");
            StageAt(V(592,-25.94f,646));yield return frame;
            yield return Keys(Key.E,Key.Digit1);
            Check(progress.riverLit,"call the boatwrights");
            StageAt(V(623,-25.94f,645));yield return frame;
            yield return Keys(Key.E,Key.Digit3);
            Check(progress.treasuryOpen,"turn disk to sunset");
            int treasuryStart=progress.coins;
            StageAt(V(669,-36.94f,643.86f));yield return frame;
            yield return Keys(Key.E,Key.E,Key.F2,Key.E);
            Check(progress.coins==treasuryStart+3600,"one royal payment");
            StageAt(V(-14,4.19f,-297.7f));yield return frame;
            yield return Keys(Key.E);
            Check(progress.organMemory && !progress.barrelMemory,"play organ first");
            StageAt(V(14,4.19f,-308.18f));yield return frame;
            for(int i=0;i<18 && Here.z< -304.7f;i++)yield return Keypress(Key.W,3);
            yield return Keys(Key.E);
            Check(passenger && liftRunning,"walk into the hoist and ride");
            for(int i=0;i<390 && liftRunning;i++)yield return frame;
            Check(progress.liftUp && !passenger && Here.y>26,"arrive at the belfry");
            for(int i=0;i<18 && Here.z> -308.22f;i++)yield return Keypress(Key.S,3);
            yield return Keys(Key.E);
            Check(BothMelodies,"wind the roll second");
            StageAt(V(-14,4.19f,-302.3f));yield return frame;
            for(int i=0;i<155 && drawer<1;i++)yield return frame;
            yield return Keys(Key.E);
            Check(page==Page.Inquiry && progress.records.Exists(r=>r.key=="chapel.letter"),"open the brass drawer");
            yield return photo("Programme");
            yield return Keys(Key.Escape);
            // Only stage arrival. Exercise the actual key bindings, including
            // both U handlers, before exiting the disposable profile.
            StageAt(V(BayIsland.BayBridgeX,BayIsland.TownDeck+.05f,-123),90);
            yield return Keys(Key.Digit1);
            Check(Offroad,"starter Jeep on Blossom River");
            var onDeck=Here;
            yield return Keys(Key.U);
            Check(Offroad && Vector3.Distance(onDeck,Here)<.02f,"U on clear bridge");
            yield return Keypress(Key.W,68);
            yield return Keypress(Key.Space,10);
            var parked=Here;
            yield return Keys(Key.K,Key.Escape);
            Check(page==Page.Menu && cockpit,"pause at bridge rail");
            yield return Keys(Key.U);
            Check(page==Page.Explore && Offroad && cockpit && Here.x<parked.x &&
                Vector3.Distance(parked,Here)<=NudgeLimit,"U in pause menu clears rail locally");
            yield return Keys(Key.E);
            Check(!ride && body.enabled,"walk out on the same deck");

            Visit(4);yield return frame;
            yield return Keys(Key.V);
            Check(Afloat && !swimming,"raise sail from surface");
            var launch=Here;
            yield return Keypress(Key.W,65);
            yield return Keypress(Key.D,19);
            Check(Afloat && trackCount>3 && (Here-launch).magnitude>3 && steering>0,"powered sailing and turn");
            yield return photo("HelmKeys");
            yield return Keys(Key.V);
            Check(swimming && !Afloat && trackCount==0,"return to swimming");
        }
        InputSystem.RemoveDevice(scriptedKeys);scriptedKeys=null;
        Debug.Log(failed?"KEYBOARD FAILED":"KEYBOARD COMPLETE");
        System.IO.File.Delete(saveFile);Application.Quit(failed?1:0);
    }
}
