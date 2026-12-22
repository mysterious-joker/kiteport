using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using static BayMesh;
using static UnityEngine.Mathf;


public sealed partial class Fernwake
{
    [Serializable] public struct Piece
    {
        public int id, kind;
        public Vector3 position;
        public int quarterTurns;
    }
    [Serializable] sealed class SaveData
    {
        public int relayBrake,reliefPin;
        public bool libraryLoan, librarySky, millClosed;
        public bool balanced, riverLit, treasuryOpen, nightBoat, organMemory, barrelMemory, liftUp;
        public int version, observed, tested, gates, focused, motorTrials;
        public float motorBest;
        public List<int> fleet=new(), raceWins=new();
        public List<string> paid=new();
        public TradeData trade=new();
        public int ownedCars, carOne, carTwo, carThree, coastRuns;
        public int frostNotes,windWest,windEast,starWheel;
        public bool stagSafe;
        public int reached, resolved, apples, pears, harvestMask, pickedDay;
        public float health, spirit, stairYaw;
        public double surge;
        public int surgeStone;
        public bool onStair, hasSafe, reefSong, bridgeEcho;
        public Vector3 stair, safe, lastFoot;
        public float lastYaw;
        public bool localResume, wasDiving;
        public List<Record> records=new();
        public int finds;
        // New fields default to zero for a 0.4/0.5 save. Never derive rewards from locale.
        public int windLeads, vane, iceEvidence, iceChoice, clockRepair, goodbye, homecoming, waterOath, canopyPact;
        public bool jianSent, flowRead, expedition, clockProof, airSolved, watchSet;

        // Zero is a new story on both fresh and pre-0.4 saves.
        public int leaves, blooms, currentGate, windGate, bargains, ending;
        public bool watched, kettleSong, matchedSeal, metYoru;
        public int samples;
        public bool rootRequest, divingLesson, liftLesson, reserveRequested, backup, gridCut, listened, translated, frost;
        public int coins, fruit, decor, loaves, bouquets, books, tea, lumber, dayNumber;
        public float hour;
        public List<int> harvested=new();
        public List<Piece> home=new();
    }
    SaveData progress;
    string saveFile;
    List<Piece> visible;
    readonly Dictionary<int,Transform> placed=new();
    readonly string[] types={"Bench","Lantern","Flowers","Fence","Boardwalk"};
    readonly Vector3[] dimensions={V(1.79f,.91f,.53f),V(.27f,2.75f,.27f),V(.79f,.8f,.79f),V(1.95f,1.07f,.18f),V(2,.16f,2)};
    readonly Transform[] prefabs=new Transform[5];
    Transform preview;
    Material ghost;
    int kind,turns;
    bool building;
    string buildHint;
    const int Capacity=128;

    bool archive08;
    bool snapshotPending, archive06, archive07, resetting;
    void ReadProgress()
    {
        snapshotPending=archive06=archive07=archive08=false;
        if(File.Exists(saveFile))
        {
            try
            {
                var data=Validated(saveFile);
                progress=data;
                progress.records??=new();
                progress.harvested??=new();
                archive06=data.version<3 && !File.Exists(saveFile+".pre-0.6");
                if(data.version<4)
                {
                    archive07=!File.Exists(saveFile+".pre-0.7");
                    MigrateJourney();
                }
                archive08=progress.version<5;
                UpgradeWallet();
                NormalizeGarage();
                // Only existing, validated, pre-opening saves need a snapshot.
                // Keep the original bytes until the first successful atomic save.
                snapshotPending=!data.watched && !File.Exists(saveFile+".pre-0.5");
            }
            catch(Exception ex)
            {
                Debug.LogWarning("Retained unreadable save. "+ex.Message);
                saveFile=null;
                Notice("Could not read the save. Playing without saving.");
            }
        }
    }

    void PreparePlots()
    {
        saveFile=ActiveProfile;
        if(testRun) saveFile=developerTrialResume ?? Path.Combine(Application.temporaryCachePath,"fernwake-check-"+Guid.NewGuid().ToString("N")+".json");
        progress=new SaveData();
        if(!testRun)
        {
            try { ImportOnce(saveFile,OldProfile); }
            catch(Exception e){Debug.LogWarning("Profile import paused. "+e.Message); saveFile=null;Notice("Could not read the save. Playing without saving.");}
        }
        ReadProgress();
        if(progress.version==0)
        {
            NewAdventure();
            progress.hour=9.5f;
            progress.dayNumber=1;
        }
        progress.harvested ??= new();
        worldHours=progress.hour+24*(progress.dayNumber-1);
        ghost=new Material(bay.paint);
        for(int i=0;i<types.Length;i++)
        {
            var shape=new BayMesh();
            switch(i)
            {
                case 0: BayIsland.Bench(shape); break;
                case 1: BayIsland.Lamp(shape,Vector3.zero); break;
                case 2: BayIsland.Planter(shape); break;
                case 3: BayIsland.Fence(shape); break;
                case 4:
                    for(int j=0;j<8;j++) shape.Box(V(0,.071f,(j-3.5f)*.25f),V(2,.15f,.242f),C(j%2==0?0xc5844c:0xcf955e));
                    break;
            }
            prefabs[i]=shape.Finish(types[i],transform,bay.paint);
            prefabs[i].gameObject.SetActive(false);
        }
        Display(progress.home);
    }

    void Save()=>TrySave();

    bool TrySave()
    {
        if(developerMode || saveFile==null || resetting) return false;
        progress.onStair=body && body.enabled && !swimming && !flying && ride==null && BayIsland.OnIncenseSteps(Here);
        if(progress.onStair){progress.stair=Here;progress.stairYaw=yaw;}
        if(body && body.enabled && !welcome && film==0 && !InTestDrive && page!=Page.Recovery){
            progress.localResume=!flying && ride==null && !Sledding && !sailing && (body.isGrounded || swimming) &&
                (Lionwind.Near(Here) || BayIsland.DryVault(Here) || BayIsland.ReadingOrCouncilFloor(Here) || Here.z>1000 && Here.x>100 && Here.x<1400 || swimming && Abs(Here.x+490)<105 && Abs(Here.z-215)<108);
            if(progress.localResume){
                bool below=Lionwind.BelowFoundations(Here);
                progress.lastYaw=yaw;
                progress.lastFoot=below?KeepFoothold(ref progress.lastYaw):Here;
                progress.wasDiving=swimming && !below;
            }
        }
        if(!welcome && film==0 && ride==null && !flying && page!=Page.Recovery && NearTower &&
            (passenger || body && body.enabled && body.isGrounded))
        {
            progress.localResume=true;
            progress.lastFoot=passenger?BayIsland.BelfryBase+Vector3.up*(progress.liftUp?BayIsland.BelfryRise:0):Here;
            progress.lastYaw=yaw;progress.wasDiving=false;
        }
        progress.hour=Day; progress.dayNumber=DayNumber;
        try
        {
            if(archive06 && File.Exists(saveFile))
            {
                if(!File.Exists(saveFile+".pre-0.6"))File.Copy(saveFile,saveFile+".pre-0.6");
                archive06=false;
            }
            if(archive07 && File.Exists(saveFile))
            {
                if(!File.Exists(saveFile+".pre-0.7"))File.Copy(saveFile,saveFile+".pre-0.7");
                archive07=false;
            }
            if(archive08 && File.Exists(saveFile) && !File.Exists(saveFile+".pre-0.8"))File.Copy(saveFile,saveFile+".pre-0.8");
            archive08=false;
            progress.version=5;
            string temp=saveFile+".tmp";
            File.WriteAllText(temp,JsonUtility.ToJson(progress));
            if(File.Exists(saveFile))
            {
                string backup=snapshotPending && !File.Exists(saveFile+".pre-0.5")?saveFile+".pre-0.5":null;
                File.Replace(temp,saveFile,backup);
                snapshotPending=false;
            }
            else File.Move(temp,saveFile);
            return true;
        }
        catch (IOException ex) { Debug.LogWarning(ex.Message); Notice("Could not write the local save."); }
        catch (UnauthorizedAccessException ex) { Debug.LogWarning(ex.Message); Notice("Save folder is read-only."); }
        return false;
    }

    void Display(List<Piece> list)
    {
        visible=list;
        foreach(var item in placed.Values) Destroy(item.gameObject);
        placed.Clear();
        foreach(var p in list)
        {
            if(p.kind>=types.Length) continue;
            var t=Instantiate(prefabs[p.kind],p.position,Yaw(90*p.quarterTurns),bay.root);
            var box=t.gameObject.AddComponent<BoxCollider>();
            box.size=dimensions[p.kind]; box.center=.5f*box.size.y*Vector3.up;
            t.gameObject.SetActive(true);
            placed.Add(p.id,t);
        }
    }

    static bool IsPlot(Vector3 p) =>
        Abs(p.x)<=30 && p.z<=-22 && p.z>=-42 && Abs(p.y-6.5f)<.1f &&
        !(Abs(p.x+22)<4.5f && Abs(p.z+36)<4.7f);

    static bool NearEnough(Vector3 from, Vector3 p) => (from-p).sqrMagnitude<36f;

    bool Free(Vector3 p)
    {
        if(!IsPlot(p)) return false;
        foreach(var item in visible) if((item.position-p).sqrMagnitude<3.85f) return false;
        return true;
    }

    bool Build(int type,Vector3 p,int orientation)
    {
        if(type<0 || type>=types.Length || !NearEnough(Here,p) || progress.home.Count>=Capacity) return false;
        if(!Free(p) || Abs(p.x-Round(p.x))>.001f || Abs(p.z-Round(p.z))>.001f) return false;
        int id=1;
        foreach(var item in progress.home) id=Max(id,item.id+1);
        progress.home.Add(new Piece{id=id,kind=type,position=BayIsland.Ground(p.x,p.z),quarterTurns=orientation});
        Display(progress.home);
        Save();
        return true;
    }

    bool Remove(int id)
    {
        int index=progress.home.FindIndex(piece=>piece.id==id);
        if(index<0 || !NearEnough(Here,progress.home[index].position)) return false;
        progress.home.RemoveAt(index);
        Display(progress.home);
        Save();
        return true;
    }

    void SetBuild(bool on)
    {
        building=on;
        if(preview) Destroy(preview.gameObject);
        if(!on)return;
        preview=Instantiate(prefabs[kind],transform);
        preview.GetComponent<Renderer>().sharedMaterial=ghost;
        preview.gameObject.SetActive(true);
    }

    void PlotInput(Keyboard k)
    {
        if(k.rKey.wasPressedThisFrame) turns=(turns+1)%4;
        for(int i=0;i<types.Length;i++)
            if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame){kind=i; SetBuild(true);}
        Vector3 raw=Here+Aim*2.86f;
        Vector3 at=BayIsland.Ground(Round(raw.x),Round(raw.z));
        bool allowed=Free(at) && visible.Count<Capacity;
        preview.SetPositionAndRotation(at,Yaw(turns*90));
        ghost.SetColor("_Tint",allowed?new Color(.63f,1.6f,1.05f):new Color(2,.22f,.16f));
        buildHint=!IsPlot(at) ? "Protected land   /   H to go to your meadow" : visible.Count>=Capacity ? "Plot full" :
            allowed ? "F   Place" : "Occupied   /   Backspace to remove";
        if(k.backspaceKey.wasPressedThisFrame || k.deleteKey.wasPressedThisFrame)
        {
            foreach(var p in visible)
                if((p.position-at).sqrMagnitude<3.85f) { Remove(p.id); break; }
        }
        else if(allowed && k.fKey.wasPressedThisFrame)
        {
            Build(kind,at,turns);
            Chime();
        }
    }
}
