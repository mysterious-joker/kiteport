using System.IO;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using static BayMesh;
using static Words;

public sealed partial class Fernwake
{
    const string ProfileFile="fernwake-01.json";
    static string MacProfile(string folder)=>Path.GetFullPath(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Personal),
        "Library","Application Support","Kiteport",folder,ProfileFile));
    static string OldProfile=>MacProfile("Kiteport");
    // Keep Neral on the 0.8.x save, including its reset marker and all snapshots.
    // Unity's default Mac directory may change when the public product name changes.
    static string ActiveProfile=>Application.platform is RuntimePlatform.OSXPlayer or RuntimePlatform.OSXEditor
        ? MacProfile("Zilora") : Path.GetFullPath(Path.Combine(Application.persistentDataPath,ProfileFile));
    // Validate before choosing a newer file. Never roll back a profile from a later release.
    SaveData Validated(string path)
    {
        var json=File.ReadAllText(path);
        var d=JsonUtility.FromJson<SaveData>(json);
        if(d!=null && d.version>5)throw new NotSupportedException("Adventure saved by a newer build");
        if(d==null || d.version<1 || !json.Contains("\"home\"") ||
            d.home==null || d.home.Count>Capacity || d.coins<0 || d.dayNumber<1 ||
            d.leaves<0 || d.leaves>1023 || d.homecoming<0 || d.homecoming>5 ||
            !float.IsFinite(d.hour) || d.hour<0 || d.hour>=24 ||
            (d.version==5 && (!json.Contains("\"fleet\"") || d.fleet==null)))
            throw new InvalidDataException("Unknown or incomplete profile");
        var ids=new HashSet<int>();
        foreach(var p in d.home)
            if(p.id<1 || p.kind<0 || p.kind>=prefabs.Length || !IsPlot(p.position) || !ids.Add(p.id))
                throw new InvalidDataException("Invalid piece");
        return d;
    }

    void ImportOnce(string target,string source)
    {
        if(target==source || File.Exists(target+".imported"))return;
        Directory.CreateDirectory(Path.GetDirectoryName(target));
        var suffixes=new[]{".last-night",".pre-0.5",".pre-0.6",".pre-0.7"};
        string best=null;
        bool any=false;
        void Candidate(string path)
        {
            if(!File.Exists(path))return;
            any=true;
            try{Validated(path);}
            catch(ArgumentException){return;}
            catch(InvalidDataException){return;}
            if(best==null || File.GetLastWriteTimeUtc(path)>File.GetLastWriteTimeUtc(best))best=path;
        }
        Candidate(target);Candidate(source);
        // A complete pending atomic write can be newer than a checkpoint.
        Candidate(target+".tmp");Candidate(source+".tmp");
        if(best==null)foreach(string suffix in suffixes){Candidate(target+suffix);Candidate(source+suffix);}
        if(any && best==null)throw new InvalidDataException("No readable adventure");
        if(best!=null && best!=target)
        {
            string staged=target+".import.tmp";
            File.Copy(best,staged,true);
            Validated(staged);
            if(File.Exists(target))
            {
                if(!File.Exists(target+".before-import"))File.Copy(target,target+".before-import");
                File.Replace(staged,target,null);
            }
            else File.Move(staged,target);
            if(File.ReadAllText(best)!=File.ReadAllText(target))throw new IOException("Import verification failed");
        }
        foreach(string suffix in suffixes)
            if(File.Exists(source+suffix) && !File.Exists(target+suffix))File.Copy(source+suffix,target+suffix);
        File.WriteAllText(target+".imported",best==null?"new":best==target?"local":"verified");
    }

    static int OldCoins(int amount)
    {
        int[] was={390,350,0,74,80,139,460,410,432,298,159,219,269,110,640};
        int[] now={65000,40000,0,0,6500,7000,28000,55000,48000,30000,14000,23000,26000,7500,52000};
        long value=(amount*325L+3)/4;
        for(int i=0;i<was.Length;i++)if(amount>=was[i])value=Math.Max(value,now[i]);
        return (int)Math.Min(int.MaxValue,value);
    }
    void UpgradeWallet()
    {
        progress.paid??=new();progress.fleet??=new();progress.trade??=new();progress.raceWins??=new();
        if(progress.version>=5)return;
        for(int id=0;id<=14;id++)
            if(id!=2 && (progress.ownedCars & 1<<id)!=0 && !progress.fleet.Contains(id))progress.fleet.Add(id);
        progress.coins=OldCoins(progress.coins);
        progress.observed=progress.tested=progress.resolved;
        if(ReadLeaf(9) || Stage>0)progress.focused=1;
        if(progress.hasSafe)progress.safe=BayIsland.Regrade(progress.safe);
        // A previously earned conclusion remains completed even if its evidence changed.
        foreach(var r in progress.records)
            if(r.key!=null && r.key.StartsWith("proof.") && r.port>=0 && r.port<Journey.Length)
            {var note=Journey[NumberFor(r.port)-1];r.en=note.result;r.zh=note.resultZh;}
        progress.version=5;
    }
    bool Credit(string id,int coins)
    {
        if(coins<=0 || progress.paid.Contains(id))return false;
        progress.paid.Add(id);
        progress.coins=(int)Math.Min(int.MaxValue,(long)progress.coins+coins);
        return true;
    }

    bool RestoreFoothold()
    {
        var p=progress.lastFoot;
        if(!progress.localResume || !float.IsFinite(p.x+p.y+p.z+progress.lastYaw) || p.magnitude>4000)return false;
        Physics.SyncTransforms();
        // A pre-0.8.6 fall could be saved as a dive, bypassing the floor check.
        if(Lionwind.BelowFoundations(p)){
            ReturnToKeep(progress.lastYaw);
            resumedBelowKeep=true;
            return true;
        }
        if(Physics.CheckCapsule(p+Vector3.up*.31f,p+Vector3.up*1.16f,.21f,WorldMask,QueryTriggerInteraction.Ignore))return false;
        if(!progress.wasDiving && !Physics.Raycast(p+Vector3.up*.23f,Vector3.down,.72f,WorldMask,QueryTriggerInteraction.Ignore))return false;
        Place(p,progress.lastYaw);
        if(progress.wasDiving){swimming=true;swimAmount=1;vertical=0;}
        return true;
    }

    void ImportTrial(Action<bool,string> expect)
    {
        if(!testRun)throw new InvalidOperationException();
        if(Application.platform is RuntimePlatform.OSXPlayer or RuntimePlatform.OSXEditor)
            expect(ActiveProfile==Path.GetFullPath(Path.Combine(Path.GetDirectoryName(OldProfile),
                "..","Zilora","fernwake-01.json")),"Mac rename keeps the 0.8.2 save and its sidecars in place");
        string original=saveFile;
        var current=progress;
        string target=Path.Combine(Application.temporaryCachePath,"fernwake-check-"+Guid.NewGuid().ToString("N")+".json");
        string legacy=target+".old";
        string raw="{\"version\":4,\"coins\":80,\"dayNumber\":9,\"leaves\":63,\"ownedCars\":16395,\"carOne\":14,\"carTwo\":1,\"carThree\":3,\"watched\":true,\"home\":[]}";
        File.WriteAllText(legacy,raw);
        File.WriteAllText(legacy+".last-night",raw);
        File.WriteAllText(target,"{}");
        ImportOnce(target,legacy);saveFile=target;ReadProgress();
        expect(progress.coins==6500 && OwnCar(14) && OwnCar(3) && !OwnCar(2) && HaveFlight && progress.carOne==14,"verified import, legacy Halcyon and flight");
        Save();ReadProgress();
        expect(progress.coins==6500 && File.ReadAllText(target+".pre-0.8")==raw && File.ReadAllText(target+".last-night")==raw && OldCoins(390)>=65000 && OldCoins(79)==6419,"unchanged rollback bytes, affordability and once-only scaling");
        Show(Page.LastChance);ClearAdventure();ImportOnce(target,legacy);
        expect(!File.Exists(target) && File.ReadAllText(target+".imported")=="reset" &&
            !File.Exists(target+".last-night") && File.ReadAllText(legacy)==raw,"reset suppresses import, rollback intact");
        File.Delete(target+".imported");File.Delete(legacy);File.Delete(legacy+".last-night");
        File.WriteAllText(target,raw);File.WriteAllText(legacy,raw.Replace("80","12"));
        File.SetLastWriteTimeUtc(legacy,DateTime.UtcNow.AddMinutes(-5));
        ImportOnce(target,legacy);expect(File.ReadAllText(target)==raw,"prefer newer valid local progress");
        foreach(string ext in new[]{"",".old",".before-import",".imported"})File.Delete(target+ext);
        File.WriteAllText(target,raw.Replace("4,","6,"));
        File.WriteAllText(legacy,raw);
        bool future=false;
        try{ImportOnce(target,legacy);}catch(NotSupportedException){future=true;}
        expect(future && !File.Exists(target+".imported") && File.ReadAllText(target)!=raw &&
            !string.Equals(ActiveProfile,OldProfile,StringComparison.OrdinalIgnoreCase),"protect a later save version and use separate application folders");
        File.Delete(target);File.Delete(legacy);
        saveFile=original;progress=current;worldHours=(progress.dayNumber-1)*24+progress.hour;
    }
}
