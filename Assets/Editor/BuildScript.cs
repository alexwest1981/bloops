using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    public static void BuildAndroid()
    {
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Builds");
        Directory.CreateDirectory(outDir);
        string apk = Path.Combine(outDir, "the-bloops.apk");

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.westcode.thebloops");
        PlayerSettings.bundleVersion = "0.8.53";
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "user.keystore");
        string pass = Environment.GetEnvironmentVariable("BLOOP_KEYSTORE_PASS");
        if (!string.IsNullOrEmpty(pass)) { PlayerSettings.Android.keystorePass = pass; PlayerSettings.Android.keyaliasPass = pass; }
        PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("BLOOP_KEY_ALIAS") ?? "thebloops";

        string[] scenes = { "Assets/Bloop.unity" };
        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apk,
            targetGroup = BuildTargetGroup.Android,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        Debug.Log("BUILD_RESULT:" + report.summary.result);
        Debug.Log("BUILD_SIZE:" + report.summary.totalSize);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Android build failed: " + report.summary.result);
    }
}
