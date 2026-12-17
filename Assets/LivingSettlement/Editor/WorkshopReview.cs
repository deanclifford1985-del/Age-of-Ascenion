using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Ascension.Workshop
{
    public static class WorkshopReview
    {
        public const string Study="Assets/Scenes/Production Review.unity";
        public const string Hall="Assets/Scenes/Unit Showcase.unity";
        [MenuItem("Ascension/Art/Open production review")]
        public static void OpenStudy()=>Create(false);
        [MenuItem("Ascension/Art/Open unit showcase")]
        public static void OpenHall()=>Create(true);

        static UnitShowcase Create(bool full)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Leave play mode first");
            for(int i=0;i<SceneManager.sceneCount;i++)
                if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Open scene has unsaved work");
            string path=full?Hall:Study;
            if(File.Exists(path))
            {
                var current=EditorSceneManager.OpenScene(path);
                return current.GetRootGameObjects()[0].GetComponent<UnitShowcase>();
            }
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var stage=new GameObject(full?"Unit showcase":"Crown production review").AddComponent<UnitShowcase>();
            stage.allRanks=full;
            stage.columns=full?12:5;
            if(full)stage.roles=UnitShowcase.Roster();
            stage.preview=full?0:-1;
            if(!EditorSceneManager.SaveScene(scene,path))throw new IOException(path);
            return stage;
        }

        public static string Render(bool full=false,int action=0,float time=.34f,float angle=162,
            float pitch=8,float zoom=1,int lod=0,string label="rank-I",int width=1920,int height=650)
        {
            string name=full?Hall:Study;
            var scene=Create(full);
            try
            {
                scene.Angle=angle;
                scene.forceLod=lod;
                scene.preview=action;
                scene.Assemble();
                scene.View((float)width/height,pitch,zoom);
                scene.Sample(time);
                string path=Path.GetFullPath("Builds/Production/"+label+".png");
                CameraCapture.Take(scene.Lens,path,width,height);
                return path;
            }
            finally
            {
                // All dynamic content here belongs to the newly opened clean review scene.
                EditorSceneManager.OpenScene(name);
                WorkshopLibrary.Clear();
            }
        }
    }
}
