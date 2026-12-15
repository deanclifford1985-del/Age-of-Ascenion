using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ascension
{
    public static class AutumnScene
    {
        const string ScenePath = "Assets/Scenes/M1A Exploration.unity";

        [MenuItem("Ascension/Open exploration sandbox", true)]
        static bool CanOpen() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem("Ascension/Open exploration sandbox")]
        public static void Open()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Autumn Ford survey").AddComponent<Survey>();
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Save this exploration scene under a unique name, then press Play.");
        }
    }
}
