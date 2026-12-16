using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Ascension.Art
{
    public static class RosterImporter
    {
        private const string Root = "Assets/AscensionRoster";
        private const string Models = Root + "/Models";
        private const string Output = Root + "/Prefabs";

        [MenuItem("Ascension/Build roster prefabs")]
        public static void Build()
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(Models + "/AscensionPalette.png");
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!palette || !shader)
                throw new InvalidOperationException("Import the Models folder under Assets/AscensionRoster in a URP project.");
            if (!AssetDatabase.IsValidFolder(Output))
                AssetDatabase.CreateFolder(Root, "Prefabs");
            var path = Output + "/Roster.mat";
            var shared = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!shared)
            {
                shared = new Material(shader);
                shared.SetTexture("_BaseMap", palette);
                shared.SetFloat("_Smoothness", .24f);
                shared.SetFloat("_Cull", 0f);
                AssetDatabase.CreateAsset(shared, path);
            }
            int created = 0;
            foreach (string file in Directory.GetFiles(Models, "*.fbx"))
            {
                string asset = file.Replace('\\', '/');
                string name = Path.GetFileNameWithoutExtension(asset);
                string target = Output + "/" + name + ".prefab";
                if (File.Exists(target)) continue;
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(asset);
                if (!model) throw new InvalidOperationException("Missing model " + asset);
                var root = new GameObject(name);
                try
                {
                    var child = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
                    var skins = child.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    if (skins.Length != 1 || skins[0].bones.Length == 0)
                        throw new InvalidOperationException("Check rig import for " + asset);
                    skins[0].sharedMaterial = shared;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(skins[0]);
                    PrefabUtility.SaveAsPrefabAsset(root, target, out bool success);
                    if (!success) throw new IOException("Unable to save " + target);
                    created++;
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"Ascension created {created} roster prefabs. Existing prefabs were skipped.");
        }
    }
}
