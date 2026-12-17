using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ascension.Settlers
{
    public static class SettlementScene
    {
        public const string Path = "Assets/Scenes/M1B Living Settlement.unity";

        [MenuItem("Ascension/Open living settlement")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Leave Play mode first");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Open scene has unsaved work");
            if (File.Exists(Path)) { EditorSceneManager.OpenScene(Path); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var go = new GameObject("Crownmere Settlement");
            go.AddComponent<LivingSettlement>();
            if (!EditorSceneManager.SaveScene(scene,Path)) throw new IOException("Failed to create settlement scene");
        }
    }
}
