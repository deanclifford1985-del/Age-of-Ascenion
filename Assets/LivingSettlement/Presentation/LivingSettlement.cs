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
        static readonly string[] Arguments = Environment.GetCommandLineArgs();
        internal static bool Option(string name) => Array.IndexOf(Arguments,name)>=0;
        public bool TrainingScenario => trainingYard || Option("-training");
        public bool WagonScenario => startWithWagon || Option("-wagon");
        internal FirstPlay Review { get; private set; }
        CampaignSlot Campaign => new(Application.persistentDataPath,WagonScenario,TrainingScenario);
        public string SavePath => testSlot ?? (Review!=null
            ? Path.Combine(Application.persistentDataPath,Review.Slot) : Campaign.current);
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
            Select(Game.people.Find(p=>!p.bio.dead)?.Id ?? 1);
            accumulated = 0;
            Rate = 1;
            Replaced?.Invoke();
        }

        void Forward(int id, Job role)
        {
            Review?.Role(Game,id,role);
            Changed?.Invoke(id,role);
        }

        void OnDestroy()
        {
            if (Game != null) Game.RoleChanged -= Forward;
            GetComponent<Survey>()?.DisposeHud();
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

        internal void Begin(Basin map)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (!TrainingScenario && !WagonScenario && Option("-firstPlay"))
                Review ??= new FirstPlay(Option("-east"));
#endif
            bool reset = Game != null;
            Adopt(Settlement.Start(map,east:Review?.east==true,wagon:WagonScenario));
            Review?.Begin(Game,reset ? "Settlement reset" : "Founded camp");
        }

        internal void ExportReview()
        {
            if (Review == null) return;
            try
            {
                Review.Export(Game,Option("-screenTrial") || Option("-verifySettlement") || Option("-reviewTrial"));
                Notice("Local notes saved in Review Reports beside the game.");
            }
            catch (Exception) { Notice("Cannot write Review Reports. Extract the game to a writable folder."); }
        }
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
            if (Game.Find(id) is not {bio:{dead:false}}) return;
            SelectedId = id;
            Placing = false;
        }

        internal void ClearSelection()
        {
            SelectedId = 0;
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
            Review?.Note(Game,"Lumber Shed planned at "+Game.Tile(cell));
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
                Review?.Observe(Game);
                accumulated -= Settlement.Step;
            }
        }

        public bool SaveGame()
        {
            try
            {
                Game.Save(SavePath);
                Review?.Note(Game,"Saved");
                Notice("Settlement saved locally.");
                return true;
            }
            catch (Exception error) { Notice("Save failed. " + error.Message); return false; }
        }

        public bool LoadGame()
        {
            string path=testSlot!=null || Review!=null ? SavePath : Campaign.ReadPath;
            if (!File.Exists(path)) { Notice("No local save yet."); return false; }
            try
            {
                var loaded = Settlement.Load(Game.Map,path);
                if (Review != null && (loaded.east != Review.east || !loaded.founded || loaded.nation != Nation.Crown))
                    throw new InvalidDataException("This save is for a different review start.");
                Adopt(loaded);
                Review?.Begin(Game,"Loaded a saved settlement");
                Notice(path==SavePath?"Restored your saved settlement.":"Earlier save restored. Saving here keeps the original file.");
                return true;
            }
            catch (Exception error) { Notice("Load failed. " + error.Message); return false; }
        }
    }
}
