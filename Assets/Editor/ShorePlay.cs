using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

// Boot the actual scene on the independent Winterglass profile and validate
// the hierarchy after Awake. Visual proof is always from the signed player.
static class ShorePlay
{
    const string Guard="Neral.ShorePlay";
    const string Scene="Assets/Scenes/FernwakeBay.unity";
    public static void Smoke()
    {
        if(!Application.isBatchMode ||
           System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-neralAtelier")<0)
            throw new System.InvalidOperationException("Smoke needs a batch editor and the disposable Atelier visit.");
        EditorSceneManager.OpenScene(Scene);
        SessionState.SetBool(Guard,true);
        SessionState.SetFloat(Guard+".start",(float)EditorApplication.timeSinceStartup);
        Watch();
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Watch()
    {
        if(Application.isBatchMode && SessionState.GetBool(Guard,false))
        {
            EditorApplication.update-=Poll;
            EditorApplication.update+=Poll;
        }
    }

    static void Poll()
    {
        if(EditorApplication.timeSinceStartup-SessionState.GetFloat(Guard+".start",0)>105){
            Debug.LogError("SHORE PLAY timed out");
            EditorApplication.Exit(2);
            return;
        }
        if(!Application.isPlaying || Time.frameCount<8)return;
        var pilot=GameObject.Find("Explorer");
        var pipeline=GraphicsSettings.currentRenderPipeline;
        var deck=GameObject.Find("Quayside • covered post road");
        var hull=GameObject.Find("Pearl Post • stitched hull and cabin");
        bool ready=pilot && pilot.GetComponent<CharacterController>() && deck &&
            deck.GetComponent<MeshCollider>() && hull && pipeline &&
            SceneManager.GetActiveScene().path==Scene && Camera.main &&
            Mathf.Abs(pilot.transform.position.x-620)<30;
        Debug.Log($"SHORE PLAY ready={ready} scene={SceneManager.GetActiveScene().path} camera={Camera.main} pipeline={pipeline} player={pilot?.transform.position} packet={hull} deck={deck}");
        SessionState.EraseBool(Guard);
        EditorApplication.update-=Poll;
        EditorApplication.Exit(ready?0:1);
    }
}
