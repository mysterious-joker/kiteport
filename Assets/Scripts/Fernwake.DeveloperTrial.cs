using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public sealed partial class Fernwake
{
    // -bayCheck owns a GUID-named disposable profile. The reload test only
    // hands that path to the next scene instance, never to a normal launch.
    static string developerTrialResume;
    string developerTrialFile;
    bool DeveloperTrial=>testRun && Array.IndexOf(Environment.GetCommandLineArgs(),"-bayDeveloper")>=0;
    IEnumerator DeveloperChecks(Action<bool,string> verify,Func<string,IEnumerator> photo)
    {
        if(!DeveloperTrial || !Path.GetFileName(saveFile).StartsWith("fernwake-check-",StringComparison.Ordinal)
           || Path.GetDirectoryName(saveFile)!=Path.GetFullPath(Application.temporaryCachePath).TrimEnd('/'))
            throw new InvalidOperationException("Disposable adventure required.");
        if(developerTrialResume!=null){
            verify(saveFile==developerTrialResume && progress.watched && progress.coins==1273 &&
                LeafCount==0 && !developerMode && !CanLift && !CanEcho && !CanFrost && !CanRefract && !CanWeave &&
                progress.fleet.Count==1 && CarKey(1)==3 && CarKey(2)==-1 && CarKey(3)==-1 && progress.lumber==4 &&
                progress.trade.paint.Count==0 && progress.tea==0 && !SeedAvailable(7),"reload normal adventure, inventory, powers and keys");
            developerTrialResume=null;
            progress.coins++;
            Save();
            verify(Validated(saveFile).coins==1274,"normal saving resumes after leaving");
            File.Delete(saveFile);
            yield break;
        }

        string code=Environment.GetEnvironmentVariable("NERAL_TEST_PIN");
        if(code==null || code.Length!=6){verify(false,"provide six test digits in the player environment");yield break;}
        bool failure=false;
        void Check(bool value,string what){failure|=!value;verify(value,what);}
        var frame=new WaitForEndOfFrame();
        scriptedKeys=InputSystem.AddDevice<Keyboard>();
        IEnumerator Keys(params Key[] keys)
        {
            foreach(var key in keys){
                InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(key));
                yield return frame;
                InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState());
                yield return frame;
            }
        }
        IEnumerator Type(string text)
        {
            foreach(char c in text)InputSystem.QueueTextEvent(scriptedKeys,c);
            yield return frame;
        }
        welcome=true;
        Follow(.1f);
        // Focus can arrive after the first frame on macOS. Wait for the title
        // and verify the opening actually finished before testing Settings.
        for(int i=0;i<10;i++)yield return frame;
        for(int i=0;i<3 && welcome;i++)yield return Keys(Key.Enter);
        if(film==Prologue)yield return Keys(Key.Space);
        Check(!welcome && film==0 && progress.watched && page==Page.Explore,"entered fresh adventure");
        if(failure)yield break;
        progress.coins=1273;progress.lumber=4;Save();
        yield return Keys(Key.Escape);
        yield return photo("DevSettings");
        yield return Keys(Key.D);
        Check(page==Page.Developer && !developerMode,"settings opens locked");
        string original=File.ReadAllText(saveFile);
        yield return Type("04");
        yield return Keys(Key.Backspace,Key.Enter);
        Check(developerDigits==1 && developerError==PinError.Short,"short code and backspace");
        yield return Keys(Key.Escape,Key.D);
        Check(developerDigits==0 && !developerMode,"cancel clears digits");
        yield return Type("999999");
        yield return Keys(Key.Enter);
        Check(!developerMode && developerError==PinError.Wrong && !CanLift && progress.coins==1273 &&
            File.ReadAllText(saveFile)==original,"wrong password leaves save and unlocks alone");
        string normalFile=saveFile;
        saveFile=null;
        yield return Type(code);
        yield return Keys(Key.Enter);
        Check(!developerMode && developerError==PinError.Save && !CanEcho && progress.coins==1273,
            "unavailable checkpoint refuses grants");
        saveFile=normalFile;
        yield return Type(code);
        yield return photo("DevPin");
        yield return Keys(Key.F2);
        Check(developerDigits==6 && !developerMode,"language change retains masked digits without submitting");
        yield return Keys(Key.Enter);
        Check(developerMode && saveFile==null && developerDigits==0,"explicit confirmation activates isolated session");
        if(!developerMode)yield break;
        string saved=File.ReadAllText(developerTrialFile);
        Check(Validated(developerTrialFile).coins==1273 && CanonicalDeveloperInventory(),"supplies, all seeds, paint and every car including reward vehicles");
        Check(LeafCount==0 && progress.resolved==0 && !HaveFlight && !progress.clockProof && !progress.reefSong && !progress.frost &&
              !Surging && ArtsKnown==9 && FullFlight && !CanLift && CanFrost && CanEcho && TideBreathing && CanWeave && CanRefract && CanResonate && SledAvailable,
              "nine powers and sled without false progress or surge");
        Check(CarKey(1)==3 && CarKey(2)==1 && CarKey(3)==6,"preserve current key and fill empty slots");
        yield return Keys(Key.LeftArrow,Key.Digit2);
        Check(CarKey(2)==48 && OwnCar(1),"assign high ID to key 2");
        yield return photo("DevKitCN");
        developerView=DeveloperView.Arts;
        yield return photo("DevArtsCN");
        developerView=DeveloperView.Watches;
        comparisonAt=Time.unscaledTime;
        for(int i=0;i<38;i++)yield return frame;
        yield return photo("DevWatchCN");
        yield return Keys(Key.Escape,Key.Escape);
        Check(page==Page.Developer && developerView==DeveloperView.Kit && !progress.clockProof,"time comparison without marking clock solved");
        yield return Keys(Key.Digit1,Key.F2);
        Check(CarKey(1)==48 && CarKey(2)==3 && developerMode,"swap without losing a car across language change");
        yield return photo("DevKit");
        yield return Keys(Key.Escape,Key.Escape);
        float previous=pulseAt;
        yield return Keys(Key.G);
        Check(page==Page.Explore && pulseAt!=previous && progress.spirit==100,"G casts Echo before first leaf for free");
        yield return Keys(Key.T);
        for(int i=0;i<12;i++)yield return frame;
        Check(flying && progress.spirit==100 && SpendSpirit(12) && progress.spirit==100,"T launches, hovers and permits utility spells at full spirit");
        yield return photo("DevFlight");
        yield return Keys(Key.H,Key.B,Key.Digit4);
        Check(building && kind==3 && preview && !flying,"build tool and piece selection at the meadow");
        yield return Keys(Key.Escape);
        Visit(6);yield return frame;
        yield return Keys(Key.Digit1);
        Check(ride!=null && model==48 && !Afloat,"summon the earned car through the chosen key");
        yield return photo("DevCar");
        Visit(4);yield return frame;
        yield return Keys(Key.V);
        Check(Afloat && ride!=null,"V still launches the sloop");
        Visit(4);yield return frame;
        yield return Keys(Key.G);
        for(int j=0;j<30 && !floe.gameObject.activeSelf;j++)yield return frame;
        Check(floe.gameObject.activeSelf && iceCount>0 && progress.spirit==100 && !progress.frost,"cast Frostpath in open water before the mill lesson");
        Visit(19);yield return frame;
        TurnIce(0);
        yield return Keys(Key.Digit3);
        Check(progress.windWest==2 && progress.frostNotes==0 && progress.spirit==100,"wind weaving at a vane before learning from Mael");
        TurnStars();
        yield return Keys(Key.Digit2);
        Check(progress.starWheel==2 && progress.spirit==100 && LeafCount==0,"refraction before visiting the water calendar");
        progress.coins=0;progress.tea=0;progress.health=12;progress.spirit=5;
        RefillDeveloper();
        Check(CanonicalDeveloperInventory() && progress.health==100 && progress.spirit==100,"refill restores supplies and vitals");
        Show(Page.LastChance);
        Check(!ClearAdventure(),"cannot reset a real profile inside temporary session");
        Save();
        Check(Checkpoint() && File.ReadAllText(developerTrialFile)==saved && !File.Exists(developerTrialFile+".last-night"),
              "save and last night leave checkpoint byte identical");
        RequestDeveloperExit();
        yield return Keys(Key.Escape);
        Check(developerMode && developerView==DeveloperView.Kit,"cancel leave keeps session");
        RequestDeveloperExit();
        yield return photo("DevExit");
        InputSystem.RemoveDevice(scriptedKeys);scriptedKeys=null;
        if(failure)yield break;
        LeaveDeveloperMode();
        // The new scene continues the check. A failed reload must not report success.
        yield return new WaitForSecondsRealtime(8);
        verify(false,"scene reload timeout");
    }
    bool CanonicalDeveloperInventory()=>progress.coins==9999999 && progress.fruit==999 && progress.apples==999 &&
        progress.pears==999 && progress.tea==999 && progress.books==999 && progress.loaves==999 && progress.lumber==999 &&
        progress.bouquets==999 && Trades.soil==999 && Array.TrueForAll(SeedOrders,SeedAvailable) && Trades.paint.Count==3 &&
        progress.fleet.Count==48 && Array.TrueForAll(CoastCar.Order,OwnCar) && !OwnCar(2);
}
