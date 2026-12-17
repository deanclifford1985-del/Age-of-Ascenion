using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Ascension.Workshop
{
    static class ShowcasePlayer
    {
        internal static bool Option(string name)=>Array.IndexOf(Environment.GetCommandLineArgs(),name)>=0;

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void SelectScene()
        {
            if(!Option("-showcase")&&!Option("-profileWorkshop")&&!Option("-recordWorkshop"))return;
            if(SceneManager.GetActiveScene().buildIndex!=0||SceneManager.sceneCountInBuildSettings<2)return;
            var camp=UnityEngine.Object.FindAnyObjectByType<Settlers.LivingSettlement>();
            if(!camp)return;
            camp.gameObject.SetActive(false);
            SceneManager.LoadScene(1);
        }
#endif
    }
}
