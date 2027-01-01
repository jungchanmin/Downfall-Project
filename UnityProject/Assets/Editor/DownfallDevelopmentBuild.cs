using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class DownfallDevelopmentBuild
{
    private const string DayOneScene = "Assets/Scenes/DayOneSurvivalPrototype.unity";
    private const string OutputArgument = "-downfallBuildOutput";

    public static void BuildDayOneWindows() => BuildWindows(DayOneScene, "Day One");

    internal static void BuildWindows(string scenePath, string label)
    {
        var arguments = Environment.GetCommandLineArgs();
        var outputIndex = Array.IndexOf(arguments, OutputArgument) + 1;
        if (outputIndex == 0 || outputIndex == arguments.Length ||
            !Path.IsPathFullyQualified(arguments[outputIndex]) ||
            !string.Equals(Path.GetExtension(arguments[outputIndex]), ".exe", StringComparison.OrdinalIgnoreCase))
        {
            throw new BuildFailedException($"{OutputArgument} requires an absolute path to a Windows .exe.");
        }

        var outputPath = Path.GetFullPath(arguments[outputIndex]);
        var outputDirectory = Path.GetDirectoryName(outputPath);
        if (Directory.Exists(outputDirectory) && Directory.EnumerateFileSystemEntries(outputDirectory).Any())
            throw new BuildFailedException($"Choose an empty build output directory: {outputDirectory}");

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            throw new BuildFailedException($"The {label} scene could not be loaded: {scenePath}");

        Directory.CreateDirectory(outputDirectory);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = outputPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"{label} Windows build ended with {report.summary.result}.");

        Debug.Log($"Downfall {label} Windows development build succeeded: {outputPath}");
    }
}
