using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// Optional Winterglass preview. The game uses its regular keyboard, movement, collision,
// lighting and conversation code. Only the checks add an input device or take pictures.
public sealed partial class Fernwake
{
    bool atelierPlay,atelierChecks;

    void StartAtelier()
    {
        if(!testRun || string.IsNullOrEmpty(saveFile) ||
           !Path.GetFileName(saveFile).StartsWith("fernwake-check-",StringComparison.Ordinal) ||
           Path.GetDirectoryName(Path.GetFullPath(saveFile))!=Path.GetFullPath(Application.temporaryCachePath).TrimEnd(Path.DirectorySeparatorChar))
        {
            saveFile=null;
            Debug.LogError("NERAL ATELIER refused a non-test profile.");
            Application.Quit(1);
            return;
        }

        // A traveller needs the clasp to meet any of the remote speakers. No rewards,
        // completed investigations, or choices are imported into this temporary visit.
        progress.watched=true;
        progress.leaves=1;
        tracked=pin=-1;
        worldHours=11.8f;
        storm=0;
        SetLight();
        welcome=false;
        Show(Page.Explore);
        Place(Stations[8].at+new Vector3(-3.3f,.1f,0),90);
        pitch=6;
        zoom=desiredZoom=3.52f;
        Follow(.1f);
        if(atelierChecks)StartCoroutine(AtelierChecks());
        else
        {
            Debug.Log("NERAL ATELIER temporary visit ready");
            Notice(Words.Pair("Preview   ·   Hold Z for you or Y for Vey   ·   E to talk",
                              "临时预览   ·   按住 Z 看主角，按住 Y 看薇雅   ·   E 交谈"));
        }
    }

    // Temporary lens only in the independent visit. It never writes back the view,
    // moves anyone or replaces the main game's collision or interaction camera.
    bool atelierLens;
    void AtelierPortrait(Keyboard k)
    {
        if(page!=Page.Explore || k==null || !body.isGrounded || ride || flying || swimming ||
           sailing || seated || building || film!=0 || (!k.zKey.isPressed && !k.yKey.isPressed))return;
        bool princess=k.yKey.isPressed;
        if(princess && AtStation()!=8)return;
        var subject=princess?actors[8]:body.transform;
        var focus=subject.position+Vector3.up*(princess?1.077f:1.255f);
        var dir=(BayMesh.Yaw(princess?8:-14)*subject.forward+Vector3.up*.027f).normalized;
        float distance=princess?.89f:.975f;
        if(Physics.SphereCast(focus,.095f,dir,out var hit,distance,WorldMask,QueryTriggerInteraction.Ignore))
            distance=Mathf.Min(distance,hit.distance-.045f);
        if(distance<.51f)return;
        eye.fieldOfView=35;
        eye.transform.SetPositionAndRotation(focus+dir*distance,Quaternion.LookRotation(-dir));
        castCloseup=atelierLens=true;
    }

    // Fail closed if a missing asset or a capture failure interrupts the sequence.
    IEnumerator AtelierChecks()
    {
        bool failed=false;
        void Watch(string line,string stack,LogType kind)
        {
            if(kind==LogType.Error || kind==LogType.Exception || kind==LogType.Assert)failed=true;
        }
        Application.logMessageReceived+=Watch;
        var sequence=AtelierCapture();
        while(!failed)
        {
            try { if(!sequence.MoveNext())break; }
            catch(Exception error){Debug.LogException(error);failed=true;break;}
            yield return sequence.Current;
        }
        Application.logMessageReceived-=Watch;
        if(scriptedKeys!=null){InputSystem.RemoveDevice(scriptedKeys);scriptedKeys=null;}
        Time.captureFramerate=0;
        if(failed)Debug.LogError("NERAL ATELIER FAIL");
        else Debug.Log("NERAL ATELIER PASS");
        Application.Quit(failed?1:0);
    }

    IEnumerator AtelierCapture()
    {
        const int rate=30;
        bool filmOut=Array.IndexOf(Environment.GetCommandLineArgs(),"-neralAtelierFilm")>=0;
        string folder=Path.Combine(Application.temporaryCachePath,"NeralAtelier",Path.GetFileNameWithoutExtension(saveFile));
        Directory.CreateDirectory(folder);
        if(filmOut)Directory.CreateDirectory(Path.Combine(folder,"Frames"));
        Debug.Log("NERAL ATELIER OUTPUT "+folder);
        var end=new WaitForEndOfFrame();
        Time.captureFramerate=rate;
        scriptedKeys=InputSystem.AddDevice<Keyboard>();
        void Require(bool ok,string label)
        {
            if(!ok)throw new InvalidOperationException("NERAL ATELIER "+label);
            Debug.Log("NERAL ATELIER checked "+label);
        }
        void Snap(string file)
        {
            var photo=ScreenCapture.CaptureScreenshotAsTexture();
            try {File.WriteAllBytes(Path.Combine(folder,file),file.EndsWith(".jpg",StringComparison.Ordinal)?
                photo.EncodeToJPG(94):photo.EncodeToPNG());}
            finally {Destroy(photo);}
        }
        AtelierRig CheckActor(Transform root,string label)
        {
            var rig=root.GetComponentInChildren<AtelierRig>();
            Require(rig && rig.Pivot("Head"),label+" active with head pivot");
            int count=0;
            foreach(var r in rig.GetComponentsInChildren<Renderer>())
            {
                if(!r.enabled || !(r is MeshRenderer || r is SkinnedMeshRenderer))continue;
                var filter=r.GetComponent<MeshFilter>();
                var mesh=r is SkinnedMeshRenderer skin ? skin.sharedMesh : filter ? filter.sharedMesh : null;
                if(!mesh || mesh.vertexCount==0 || r.sharedMaterials.Length==0)
                    throw new InvalidOperationException(label+" missing mesh or material on "+r.name);
                foreach(var mat in r.sharedMaterials)
                    if(!mat || !mat.shader || !mat.shader.isSupported || mat.shader.name=="Hidden/InternalErrorShader")
                        throw new InvalidOperationException(label+" missing material or shader on "+r.name);
                count++;
            }
            Require(count>0,label+" mesh and shader bindings ("+count+" renderers)");
            return rig;
        }
        bool OnScreen(Vector3 p)
        {
            var point=eye.WorldToViewportPoint(p);
            return point.z>0 && point.x>.015f && point.x<.985f && point.y>.015f && point.y<.985f;
        }
        for(int i=0;i<24;i++)yield return end;
        var vey=actors[8];
        var thigh=CheckActor(body.transform,"Explorer").Pivot("ThighA");
        var face=CheckActor(vey,"Vey").Pivot("Expression").GetComponent<SkinnedMeshRenderer>();
        int speech=face.sharedMesh.GetBlendShapeIndex("Speech");
        Require(speech>=0,"Vey speech morph");
        Require(body.isGrounded && AtStation()==8 && page==Page.Explore,"on foot at Winterglass");
        var playerEye=Here+Vector3.up*1.285f;
        var veyEye=vey.position+Vector3.up*1.10f;
        Require(OnScreen(playerEye) && OnScreen(veyEye),"both faces in frame");
        Snap("Winterglass.png");

        // Exercise the same temporary close-up keys as a visitor.
        foreach(Key key in new[]{Key.Z,Key.Y})
        {
            InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(key));
            for(int j=0;j<4;j++)yield return end;
            // Wait out a natural blink for the still without altering the performance.
            var portrait=key==Key.Y?face:avatar.GetComponentInChildren<AtelierRig>().Pivot("Expression").GetComponent<SkinnedMeshRenderer>();
            for(int j=0;j<10 && portrait.GetBlendShapeWeight(0)>10;j++)yield return end;
            Require(atelierLens,"live portrait "+key);
            Snap(key==Key.Z?"Player-Detail.png":"Vey-Detail.png");
            InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState());
            yield return end;
            Require(!atelierLens,"release portrait "+key);
        }
        // A side view of the same speaking actor, without changing her pose.
        architectureCamera=true;
        var pivot=vey.position+Vector3.up*1.073f;
        eye.fieldOfView=35;
        eye.transform.SetPositionAndRotation(pivot+vey.right*.96f,Quaternion.LookRotation(-vey.right));
        yield return end;
        Snap("Vey-Profile.png");
        architectureCamera=false;eye.fieldOfView=56;Follow(.1f);
        bool firstLanguage=Words.Chinese;
        var origin=Here;
        var resting=thigh.localRotation;
        float walkAngle=0,voice=0;
        for(int i=0;i<120;i++)
        {
            switch(i)
            {
                case 9:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(Key.W));break;
                case 23:case 40:case 100:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState());break;
                case 39:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(Key.E));break;
                case 74:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(Key.F2));break;
                case 75:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState());break;
                case 99:InputSystem.QueueStateEvent(scriptedKeys,new KeyboardState(Key.Escape));break;
            }
            yield return end;
            if(i<32)walkAngle=Mathf.Max(walkAngle,Quaternion.Angle(resting,thigh.localRotation));
            if(page==Page.Talk)voice=Mathf.Max(voice,face.GetBlendShapeWeight(speech));
            if(filmOut)Snap("Frames/"+i.ToString("D4")+".jpg");
            if(i==19)Snap("Walking.png");
            if(i==32)Require(Vector3.Distance(origin,Here)>.4f && AtStation()==8,"walk to Vey with W");
            if(i==63)
            {
                Require(page==Page.Talk && encounter==8 && OnScreen(veyEye),"E opens Vey's conversation");
                Snap("Vey-Dialogue.png");
            }
            if(i==88)
            {
                Require(Words.Chinese!=firstLanguage && page==Page.Talk && encounter==8 && LeafCount==1,
                    "F2 keeps the same conversation and fragment");
                Snap("Vey-Switch.png");
            }
        }
        Require(walkAngle>2 && voice>1,"moving leg and speech morph ("+walkAngle+" degrees, "+voice+"%)");
        Require(page==Page.Explore && avatar.gameObject.activeInHierarchy && body.isGrounded,"Esc resumes exploration");
        Snap("Return.png");
        // Inspect skinning extremes separately from the input-driven passage.
        // Only the artwork is posed here. Movement tests use the real input above.
        InputSystem.RemoveDevice(scriptedKeys);scriptedKeys=null;
        architectureCamera=castCloseup=true;
        var cameraOffset=(body.transform.right+.42f*body.transform.forward).normalized;
        var center=Here+Vector3.up*.87f;
        eye.fieldOfView=42;
        eye.transform.SetPositionAndRotation(center+cameraOffset*2.9f,Quaternion.LookRotation(-cameraOffset));
        var samples=new Mesh();
        foreach(string pose in new[]{"Run","Air","Swim","Sit","Focus"})
        {
            // Apply after the regular Update pose but before this frame renders.
            yield return null;
            for(int tick=0;tick<24;tick++)
                avatar.Pose(pose=="Run"?6:pose=="Air"?18:pose=="Swim"?3:0,pose!="Air",.0333f,
                    swim:pose=="Swim"?1:0,sitting:pose=="Sit",flight:pose=="Air"?1:0,focus:pose=="Focus"?1:0);
            if(pose=="Focus")
            {
                var lens=body.transform.forward;
                eye.fieldOfView=34;
                eye.transform.SetPositionAndRotation(Here+Vector3.up*1.25f+lens,Quaternion.LookRotation(-lens));
            }
            yield return end;
            var costume=avatar.GetComponentInChildren<AtelierRig>().Pivot("Costume").GetComponent<SkinnedMeshRenderer>();
            costume.BakeMesh(samples);
            samples.RecalculateBounds();
            Require(samples.vertexCount>10000 && samples.bounds.size.magnitude<2 && samples.bounds.size.y>.35f,
                "bounded skinned pose "+pose);
            Snap("Rig-"+pose+".png");
        }
        Destroy(samples);
    }
}
