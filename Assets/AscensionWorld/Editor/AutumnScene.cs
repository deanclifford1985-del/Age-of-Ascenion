using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Ascension {
public static class AutumnScene {
 [MenuItem("Ascension/Open exploration sandbox")]
 public static void Open(){
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  var root=new GameObject("Autumn Ford survey");
  root.AddComponent<Survey>();
  EditorSceneManager.MarkSceneDirty(scene);
  Debug.Log("Press Play. Save this new scene under a unique name if desired.");
 }
}}
