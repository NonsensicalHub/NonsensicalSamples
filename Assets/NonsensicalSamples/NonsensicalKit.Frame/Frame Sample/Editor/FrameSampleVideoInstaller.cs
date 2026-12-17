#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Frame.Sample
{
    /// <summary>
    /// 监控示例读的是 StreamingAssets/Video，而示例视频跟 Sample 走。
    /// 目标文件不存在或为空时，询问是否从本 Sample 的 Video 目录复制。
    /// </summary>
    static class FrameSampleVideoInstaller
    {
        const string PromptedKey = "FrameSampleVideoInstaller.Prompted";

        [InitializeOnLoadMethod]
        static void Schedule()
        {
            EditorApplication.delayCall += OfferCopyMissingVideos;
        }

        static void OfferCopyMissingVideos()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += OfferCopyMissingVideos;
                return;
            }

            if (SessionState.GetBool(PromptedKey, false))
                return;

            var guids = AssetDatabase.FindAssets("FrameSampleVideoInstaller t:MonoScript");
            if (guids.Length == 0)
                return;

            var scriptAsset = AssetDatabase.GUIDToAssetPath(guids[0]).Replace('\\', '/');
            var editorDir = Path.GetDirectoryName(scriptAsset)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(editorDir))
                return;

            var slash = editorDir.LastIndexOf('/');
            if (slash < 0)
                return;

            var sourceAssetDir = editorDir.Substring(0, slash) + "/Video";
            var sourceFull = Path.GetFullPath(Path.Combine(Application.dataPath, "..", sourceAssetDir));
            if (!Directory.Exists(sourceFull))
                return;

            var destFull = Path.Combine(Application.streamingAssetsPath, "Video");
            var missing = new List<string>();
            foreach (var file in Directory.GetFiles(sourceFull, "*.mp4"))
            {
                var dest = Path.Combine(destFull, Path.GetFileName(file));
                var info = new FileInfo(dest);
                if (info.Exists && info.Length > 0)
                    continue;

                missing.Add(file);
            }

            if (missing.Count == 0)
                return;

            SessionState.SetBool(PromptedKey, true);
            var names = string.Join("、", missing.ConvertAll(Path.GetFileName));
            if (!EditorUtility.DisplayDialog(
                    "导入 Frame 示例视频",
                    $"监控示例需要从 StreamingAssets/Video 读取视频。是否将以下文件复制到该目录？\n\n{names}",
                    "导入",
                    "暂不"))
                return;

            Directory.CreateDirectory(destFull);
            foreach (var file in missing)
                File.Copy(file, Path.Combine(destFull, Path.GetFileName(file)), true);

            AssetDatabase.Refresh();
        }
    }
}
#endif
