using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class KiteportBuild
{
    const string Scene="Assets/Scenes/FernwakeBay.unity";
    [MenuItem("Kiteport/Build for Mac")]
    public static void Mac()=>Build("Builds/Kiteport.app");

    // Leave an active game session's bundle untouched when testing a patch.
    public static void SideBySide()=>Build("Builds/"+PlayerSettings.bundleVersion+"/Kiteport.app");

    static void Build(string output)
    {
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Scene}, target=BuildTarget.StandaloneOSX, locationPathName=output,
            options=BuildOptions.None
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new Exception("Mac build failed: "+report.summary.result);
        Debug.Log("KITEPORT MAC READY "+report.summary.totalSize+" bytes");
    }
}
