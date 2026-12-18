#if UNITY_EDITOR
using System;
using Ascension.Workshop;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ascension
{
    public partial class Survey
    {
        // Unity hot reload preserves private serializable fields. Readonly collections,
        // delegates, elevation and path caches are lost. These fields live only across
        // the reload, never in a scene asset, campaign slot or Windows player.
        Mesh[] savedModels, savedTerrain, savedMeshes;
        bool[] savedUses;
        int pendingIndex, leavingIndex;
        string savedGame, savedTestSlot, savedField;

        [InitializeOnLoadMethod]
        static void WatchPlayReload()
        {
            AssemblyReloadEvents.beforeAssemblyReload += () =>
            {
                if (!EditorApplication.isPlaying || !EditorApplication.isPlayingOrWillChangePlaymode) return;
                foreach (var view in Resources.FindObjectsOfTypeAll<Survey>())
                    if (Application.IsPlaying(view) && view.cam && view.w?.elevation != null)
                        view.BeforePlayReload();
                foreach (var stage in Resources.FindObjectsOfTypeAll<UnitShowcase>())
                    if (Application.IsPlaying(stage) && stage.Lens)
                        WorkshopLibrary.Clear();
            };
        }

        void BeforePlayReload()
        {
            savedModels = models;
            savedTerrain = ground.ToArray();
            savedMeshes = owned.ToArray();
            savedUses = Array.ConvertAll(w.sites, site => site.used);
            pendingIndex = Array.IndexOf(w.sites, pending);
            leavingIndex = Array.IndexOf(w.sites, leaving);
            if (!living) return;

            DisposeHud();
            savedGame = living.UnderlyingSnapshot();
            savedField = living.Battle?.Snapshot();
            savedTestSlot = living.testSlot;
            // The playable rigs and their cloth, props and shadows depend on managed
            // controllers. Release only these runtime objects. Retain the terrain,
            // owner-authored scene objects, camera and the existing fog textures.
            ClearYards();
            RemoveFieldActors(opposing);
            foreach (var view in residents.Values)
            {
                view.body.gameObject.SetActive(false);
                Destroy(view.body.gameObject);
            }
            living.Pins.Clear();
            WorkshopLibrary.Clear();
        }

        void OnEnable()
        {
            if (savedModels == null || savedModels.Length == 0 || !Application.IsPlaying(this)) return;
            try
            {
                w.Prepare();
                for (int i = 0; i < savedUses.Length; ++i) w.sites[i].used = savedUses[i];
                pending = pendingIndex >= 0 ? w.sites[pendingIndex] : null;
                leaving = leavingIndex >= 0 ? w.sites[leavingIndex] : null;
                Array.Copy(savedModels, models, models.Length);
                for (int i = 0; i < groups.Length; ++i) groups[i] = new System.Collections.Generic.List<Batch>();
                ground.AddRange(savedTerrain);
                owned.AddRange(savedMeshes);
                renderParams = new RenderParams(mat) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
                Build();
                if (living)
                {
                    living.ResumeAfterReload(w, savedGame, savedTestSlot);
                    if(!string.IsNullOrEmpty(savedField))living.ResumeField(w,savedField);
                    Sunlight.SetTerrain(w, fog);
                    living.BeforeStep += RememberPositions;
                    living.Replaced += ResetView;
                    living.Changed += RoleLabel;
                    var cameraState = (focus, yaw, follow, soil, cam.orthographicSize);
                    var panels = (hidePanels, hideTags, sheet, projectIndex);
                    int currentReport=shownDecision?.Id??0;
                    var resume=(beforeReport,hiddenBeforeReport,reportNumber,reportTotal);
                    var dock = (rosterFolded,buildOpen,listStart,careerTab,historyPage,journalPage,returnSpeed);
                    ResetView();
                    (focus, yaw, follow, soil, cam.orthographicSize) = cameraState;
                    (hidePanels, hideTags, sheet, projectIndex) = panels;
                    (rosterFolded,buildOpen,listStart,careerTab,historyPage,journalPage,returnSpeed) = dock;
                    if(sheet==Sheet.Discovery)
                    {
                        sheet=Sheet.Closed;
                        ShowDecision(Village.choices.Find(c=>c.Id==currentReport)??Village.NextReport);
                        (beforeReport,hiddenBeforeReport,reportNumber,reportTotal)=resume;
                    }
                }
                else
                {
                    Reveal(true);
                    CameraPose();
                    Pose();
                }
                savedModels = savedTerrain = savedMeshes = null;
                savedUses = null;
                savedGame = savedTestSlot = savedField = null;
            }
            catch
            {
                // Keep the snapshot for a retry. Do not run an invalid frame or
                // silently found a new settlement after an incompatible script edit.
                enabled = false;
                throw;
            }
        }
    }
}
#endif
