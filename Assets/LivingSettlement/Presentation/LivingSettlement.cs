using System;
using System.IO;
using UnityEngine;

namespace Ascension.Settlers
{
    // Scene opt-in. The exploration sandbox has only a Survey component.
    [DisallowMultipleComponent, RequireComponent(typeof(Survey))]
    public sealed class LivingSettlement : MonoBehaviour
    {
        internal readonly ProfessionPins Pins=new();
        public Settlement Game { get; private set; }
        public Person Selected => Game.Find(SelectedId);
        public int SelectedId { get; private set; }
        public int Rate { get; private set; } = 1;
        public bool Placing { get; private set; }
        public string Feedback { get; private set; } = "";
        [SerializeField] bool startWithWagon;
        [SerializeField] bool trainingYard;
        public bool TrainingScenario => trainingYard || Array.IndexOf(Environment.GetCommandLineArgs(),"-training")>=0;
        public bool WagonScenario => startWithWagon || Array.IndexOf(Environment.GetCommandLineArgs(),"-wagon")>=0;
        public string SavePath => testSlot ?? Path.Combine(Application.persistentDataPath,
            TrainingScenario ? (WagonScenario ? "Crownmere-Wagon-Training.json" : "Crownmere-Training.json") :
            WagonScenario ? "Crownmere-Wagon.json" : "Crownmere-M1B.json");
        [NonSerialized] internal string testSlot; // Editor replay uses its own temporary save.
        float accumulated, feedbackUntil;
        int feedbackTick;
        internal float PresentationClock => Game.clock + accumulated;
        internal float SimulationRemainder => accumulated;
        internal float Interpolation => accumulated / Settlement.Step;
        internal event Action BeforeStep;
        internal event Action Replaced;
        internal event Action<int, Job> Changed;

        void Adopt(Settlement settlement)
        {
            if (Game != null) Game.RoleChanged -= Forward;
            Game = settlement;
            Game.RoleChanged += Forward;
            Select(1);
            accumulated = 0;
            Rate = 1;
            Replaced?.Invoke();
        }

        void Forward(int id, Job role) => Changed?.Invoke(id, role);

        void OnDestroy()
        {
            if (Game != null) Game.RoleChanged -= Forward;
            Pins.Clear();
            Workshop.WorkshopLibrary.Clear();
        }

#if UNITY_EDITOR
        // The existing selection, pause state, placement and partial tick survive
        // script recompilation. Reconnect the simulation without a new opening.
        internal void ResumeAfterReload(Basin map, string json, string slot)
        {
            Game = Settlement.Restore(map, json);
            Game.RoleChanged += Forward;
            testSlot = string.IsNullOrEmpty(slot) ? null : slot;
        }
#endif

        internal void Begin(Basin map) => Adopt(Settlement.Start(map,wagon:WagonScenario));
        internal void Notice(string text)
        {
            Feedback = text;
            feedbackUntil = Time.unscaledTime + 4;
            feedbackTick = Game.ticks + 40;
        }

        public void ResetSettlement()
        {
            Begin(Game.Map);
            Notice(Game.wagon ? "New wagon at the clearing. Your disk save is unchanged." : "New settlement founded. Your disk save is unchanged.");
        }

        public void Select(int id)
        {
            if (Game.Find(id) == null) return;
            SelectedId = id;
            Placing = false;
        }

        public bool Assign(Job job)
        {
            Placing = false;
            return Game.Issue(SelectedId, CivilianOrder.AssignRole, job);
        }

        public void TogglePlacement() => Placing = Game.founded && !Placing;
        public bool PlaceShed(int cell)
        {
            if (!Placing) return false;
            if (!Game.Place(cell, out var problem)) { Notice(problem); return false; }
            Placing = false;
            Notice("Lumber Shed queued. A Builder will claim the site.");
            return true;
        }

        public void SetRate(int rate)
        {
            if (rate == 0 || rate == 1 || rate == 2 || rate == 4) Rate = rate;
        }

        internal void Advance(float delta)
        {
            if (Time.unscaledTime > feedbackUntil || Game.ticks >= feedbackTick) Feedback = "";
            accumulated += Mathf.Min(delta, .25f) * Rate;
            while (accumulated >= Settlement.Step)
            {
                BeforeStep?.Invoke();
                Game.Tick();
                accumulated -= Settlement.Step;
            }
        }

        public bool SaveGame()
        {
            try
            {
                Game.Save(SavePath);
                Notice("Settlement saved locally.");
                return true;
            }
            catch (Exception error) { Notice("Save failed. " + error.Message); return false; }
        }

        public bool LoadGame()
        {
            if (!File.Exists(SavePath)) { Notice("No local save yet."); return false; }
            try
            {
                Adopt(Settlement.Load(Game.Map,SavePath));
                Notice("Restored your saved settlement.");
                return true;
            }
            catch (Exception error) { Notice("Load failed. " + error.Message); return false; }
        }
    }
}
