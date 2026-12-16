using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Copies this project's imported samples back over each kit's Samples~ folder.
/// Samples live under Assets/NonsensicalSamples. This script stays under Assets/Editor
/// so it remains with the host project and is not shipped inside a kit.
/// </summary>
public static class SyncPackageSamples
{
    const string MenuPath = "Tools/示例覆盖到包里";
    const string SamplesFolderName = "NonsensicalSamples";
    const string AssetPrefix = "NonsensicalKit.";
    const string KitPrefix = "com.nonsensicallab.nonsensicalkit.";

    [MenuItem(MenuPath)]
    public static void CopySamplesToPackages()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string kitsRoot = Path.Combine(projectRoot, "Kits");
        string samplesRoot = Path.GetFullPath(Path.Combine(Application.dataPath, SamplesFolderName));
        string settingsRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "Settings"));

        if (!Directory.Exists(kitsRoot))
        {
            EditorUtility.DisplayDialog("Copy Samples", "Kits folder was not found next to Assets.", "OK");
            return;
        }

        if (!Directory.Exists(samplesRoot))
        {
            EditorUtility.DisplayDialog("Copy Samples", "Assets/NonsensicalSamples was not found.", "OK");
            return;
        }

        var plan = new StringBuilder();
        int pairCount = 0;
        foreach (string assetDir in Directory.GetDirectories(samplesRoot))
        {
            string folderName = Path.GetFileName(assetDir);
            if (!folderName.StartsWith(AssetPrefix, StringComparison.Ordinal))
                continue;

            string fullSource = Path.GetFullPath(assetDir);
            if (IsProjectOnlySettings(fullSource, settingsRoot))
                continue;

            string suffix = folderName.Substring(AssetPrefix.Length).ToLowerInvariant();
            string kitFolderName = KitPrefix + suffix;
            string kitDir = Path.Combine(kitsRoot, kitFolderName);
            if (!Directory.Exists(kitDir))
            {
                Debug.LogWarning("No kit for " + folderName + " at " + kitDir);
                continue;
            }

            plan.AppendLine(folderName + "  ->  " + kitFolderName + "/Samples~");
            pairCount++;
        }

        if (pairCount == 0)
        {
            EditorUtility.DisplayDialog("Copy Samples", "No Assets/NonsensicalSamples/NonsensicalKit.* folders were matched to a kit.", "OK");
            return;
        }

        bool proceed = EditorUtility.DisplayDialog(
            "Copy Samples",
            "Overwrite " + pairCount + " package Samples~ folders from Assets/NonsensicalSamples/NonsensicalKit.*?\n\n"
            + "Each Samples~ is cleared, then the Assets/NonsensicalSamples copy is written in its place, including .meta files.\n"
            + "Assets/Settings and any XCharts folder are not copied.\n\n"
            + plan,
            "Overwrite",
            "Cancel");
        if (!proceed)
            return;

        int copied = 0;
        var report = new StringBuilder();
        try
        {
            foreach (string assetDir in Directory.GetDirectories(samplesRoot))
            {
                string folderName = Path.GetFileName(assetDir);
                if (!folderName.StartsWith(AssetPrefix, StringComparison.Ordinal))
                    continue;

                string fullSource = Path.GetFullPath(assetDir);
                if (IsProjectOnlySettings(fullSource, settingsRoot))
                    continue;

                string suffix = folderName.Substring(AssetPrefix.Length).ToLowerInvariant();
                string kitDir = Path.Combine(kitsRoot, KitPrefix + suffix);
                if (!Directory.Exists(kitDir))
                    continue;

                string samplesDir = Path.Combine(kitDir, "Samples~");
                Directory.CreateDirectory(samplesDir);
                ClearDirectory(samplesDir);
                CopyDirectoryContents(fullSource, samplesDir);
                copied++;
                report.AppendLine(folderName + " -> " + ToProjectRelative(projectRoot, samplesDir));
            }
        }
        finally
        {
            AssetDatabase.Refresh();
        }

        Debug.Log("Copied project samples into Samples~:\n" + report);
        EditorUtility.DisplayDialog("Copy Samples", "Updated " + copied + " Samples~ folders.\n\n" + report, "OK");
    }

    static bool IsXChartsEntry(string name)
    {
        return string.Equals(name, "XCharts", StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "XCharts.meta", StringComparison.OrdinalIgnoreCase);
    }

    static bool IsProjectOnlySettings(string fullPath, string settingsRoot)
    {
        return string.Equals(fullPath, settingsRoot, StringComparison.OrdinalIgnoreCase)
            || fullPath.StartsWith(settingsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }

    static void ClearDirectory(string directory)
    {
        foreach (string file in Directory.GetFiles(directory))
        {
            ClearReadOnly(file);
            File.Delete(file);
        }

        foreach (string child in Directory.GetDirectories(directory))
        {
            ClearReadOnlyRecursive(child);
            Directory.Delete(child, true);
        }
    }

    static void CopyDirectoryContents(string sourceDir, string destDir)
    {
        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string fileName = Path.GetFileName(file);
            if (IsXChartsEntry(fileName))
                continue;

            string destFile = Path.Combine(destDir, fileName);
            File.Copy(file, destFile, true);
            ClearReadOnly(destFile);
        }

        foreach (string child in Directory.GetDirectories(sourceDir))
        {
            string childName = Path.GetFileName(child);
            if (IsXChartsEntry(childName))
                continue;

            string destChild = Path.Combine(destDir, childName);
            Directory.CreateDirectory(destChild);
            CopyDirectoryContents(child, destChild);
        }
    }

    static void ClearReadOnlyRecursive(string directory)
    {
        foreach (string file in Directory.GetFiles(directory, "*", SearchOption.AllDirectories))
            ClearReadOnly(file);
    }

    static void ClearReadOnly(string file)
    {
        FileAttributes attributes = File.GetAttributes(file);
        if ((attributes & FileAttributes.ReadOnly) != 0)
            File.SetAttributes(file, attributes & ~FileAttributes.ReadOnly);
    }

    static string ToProjectRelative(string projectRoot, string fullPath)
    {
        string relative = fullPath.Substring(projectRoot.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return relative.Replace('\\', '/');
    }
}
