using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class KiteportBuild
{
    const string Scene="Assets/Scenes/FernwakeBay.unity";
    [MenuItem("Kiteport/Build for Mac")]
    public static void Mac()
    {
        // Netcode generates a temporary preloaded asset for each player build.
        // Keep the project's persistent preload list intact when it is removed.
        var preloaded=Array.FindAll(PlayerSettings.GetPreloadedAssets(),asset=>asset!=null);
        try
        {
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{Scene}, target=BuildTarget.StandaloneOSX, locationPathName="Builds/Kiteport.app",
                options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)
                throw new Exception("Mac build failed: "+report.summary.result);
            Debug.Log("KITEPORT MAC READY "+report.summary.totalSize+" bytes");
        }
        finally
        {
            PlayerSettings.SetPreloadedAssets(preloaded);
            AssetDatabase.SaveAssets();
        }
    }
}
