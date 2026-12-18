using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace Ascension.Settlers
{
    // Scene opt-in. The exploration sandbox has only a Survey component.
    [DisallowMultipleComponent, RequireComponent(typeof(Survey))]
    public sealed partial class LivingSettlement : MonoBehaviour
    {
        internal readonly ProfessionPins Pins=new();
        public Settlement Game { get; private set; }
        public Person Selected => Game.Find(SelectedId);
        public int SelectedId { get; private set; }
        readonly List<int> selection=new();
        internal IReadOnlyList<int> Selection=>selection;
        internal bool Includes(int id)=>selection.Contains(id);

        internal void SelectSet(IEnumerable<int> ids,bool add=false)
        {
            if(!add)selection.Clear();
            foreach(int id in ids)
                if(Game.Find(id) is {bio:{dead:false}} && !Includes(id))selection.Add(id);
            SelectedId=selection.Count==0?0:selection[0];
            Placing=false;
        }

        internal void PruneSelection()
        {
            selection.RemoveAll(id=>Game.Find(id) is not {bio:{dead:false}});
            if(!Includes(SelectedId))SelectedId=selection.Count==0?0:selection[0];
        }
        // Pausing a local decision never changes the selected speed, the
        // previous manual pause or Unity's global time scale.
        int requestedRate=1;
        internal bool ReportOpen { get; set; }
        internal bool PromotionOpen { get; set; }
        internal bool SharedClock { get; set; }
        public int Rate => FieldPause || Battle?.Finished==true || (ReportOpen || PromotionOpen) && !SharedClock ? 0 : requestedRate;
        public bool Placing { get; private set; }
        public Facility Planned { get; private set; }
        public bool ClearTrees { get; private set; }
        public string Feedback { get; private set; } = "";
        [SerializeField] bool startWithWagon;
        [SerializeField] bool trainingYard;
        static readonly string[] Arguments = Environment.GetCommandLineArgs();
        internal static bool Option(string name) => Array.IndexOf(Arguments,name)>=0;
        public bool TrainingScenario => trainingYard || Option("-training");
        public bool WagonScenario => startWithWagon || Option("-wagon");
        FirstPlay review;
        internal FirstPlay Review=>Battle==null?review:null;
        public bool IndustryScenario=>!TrainingScenario && !WagonScenario && Option("-industry") && !Option("-firstPlay");
        CampaignSlot Campaign => new(IndustryScenario?Path.Combine(Application.persistentDataPath,"ArmoryPractice"):
            Application.persistentDataPath,WagonScenario,TrainingScenario,Review?.east);
        public string SavePath => testSlot ?? Campaign.current;
        [NonSerialized] internal string testSlot; // Editor replay uses its own temporary save.
        // Store a fraction of a tick, not seconds. At 4x a 250ms catch-up
        // frame is ten exact ticks, without ten rounded subtractions of 0.1f.
        double pendingTicks;
        float feedbackUntil;
        int feedbackTick;
        internal float PresentationClock => Game.clock + SimulationRemainder;
        internal float SimulationRemainder => (float)(pendingTicks/Settlement.TicksPerSecond);
        internal float Interpolation => (float)pendingTicks;
        internal event Action BeforeStep;
        internal event Action Replaced;
        internal event Action<int, Job> Changed;

        internal void Adopt(Settlement settlement)
        {
            if (Game != null) Game.RoleChanged -= Forward;
            Game = settlement;
            Game.RoleChanged += Forward;
            ClearSelection();
            Select(Game.people.Find(p=>!p.bio.dead)?.Id ?? 1);
            pendingTicks = 0;
            ReportOpen=PromotionOpen=false;
            requestedRate=1;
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

        // Optional local trial file, applied at founding only. Keep saved rates,
        // costs and yields untouched. Never modify files supplied by a player.
        static PlaytestSettings LocalRules(out bool invalid)
        {
            invalid=false;
            var original=new PlaytestSettings();
            string file=Path.Combine(Path.GetDirectoryName(Application.dataPath),"Crownmere-trials.json");
            if(!File.Exists(file))return original;
            try
            {
                var parsed=new PlaytestSettings();
                JsonUtility.FromJsonOverwrite(File.ReadAllText(file),parsed);
                return parsed.CheckedCopy();
            }
            catch(Exception e)
            {
                invalid=true;
                Debug.LogWarning("Crownmere-trials.json ignored. "+e.Message);
                return original;
            }
        }

        internal void Begin(Basin map)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (!TrainingScenario && !WagonScenario && Option("-firstPlay"))
                review ??= new FirstPlay(Option("-east"));
#endif
            if(IndustryScenario)
            {
                try
                {
                    var file=Path.Combine(Path.GetDirectoryName(Application.dataPath),"Armory-Practice.json");
                    var session=Settlement.Load(map,file);
                    if(session.wagon || session.practice || !session.HasArmory)throw new InvalidDataException("Expected Armory practice");
                    Adopt(session);
                    SetRate(0);
                    Notice("Armory practice  ·  Press I for production. P resumes play.");
                    return;
                }
                catch(Exception ex)
                {
                    Debug.LogWarning("Practice file unavailable. "+ex.Message);
                }
            }
            bool reset = Game != null;
            var settings=LocalRules(out bool invalid);
            Adopt(Settlement.Start(map,east:Review?.east??Option("-east"),wagon:WagonScenario,settings:settings,practice:TrainingScenario));
            if(invalid)Notice("Invalid Crownmere-trials.json. Using default playtest values.");
            if(IndustryScenario)Notice("Practice file unavailable. Starting from five founders.");
            Review?.Begin(Game,reset ? "Settlement reset" : "Founded camp");
            if(!reset && Option("-battle"))EnterField(Option("-grove")?Nation.Grove:Nation.Crown);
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
            if(Battle!=null){EnterField(Battle.player);return;}
            Begin(Game.Map);
            if(IndustryScenario)return;
            Notice(Game.wagon ? "New wagon at the clearing. Your disk save is unchanged." : "New settlement founded. Your disk save is unchanged.");
        }

        public void Select(int id)
        {
            if (Game.Find(id) is not {bio:{dead:false}}) return;
            selection.Clear();
            selection.Add(id);
            SelectedId = id;
            Placing = false;
        }

        internal void ClearSelection()
        {
            selection.Clear();
            SelectedId = 0;
            Placing = false;
        }

        public bool Assign(Job job)
        {
            Placing = false;
            int applied=0;
            string reason="";
            foreach(int id in selection)
            {
                var p=Game.Find(id);
                if(selection.Count>1 && p.Enrolled){if(reason=="")reason="Training continues";continue;}
                if(Game.Issue(id,CivilianOrder.AssignRole,job) || p.Role==job)applied++;
                else if(reason=="")reason=Game.RoleGate(p,job);
            }
            if(reason!="")Notice((applied>0?applied+" assigned  ·  ":"")+reason);
            return applied>0;
        }

        public void TogglePlacement(Facility type=Facility.LumberShed,bool clear=false)
        {
            Placing=Game.founded && !Placing && Game.Locked(type)=="";
            Planned=type;
            ClearTrees=clear;
        }
        public bool PlaceShed(int cell)=>Planned==Facility.LumberShed && PlaceBuilding(cell);
        public bool PlaceBuilding(int cell)
        {
            if(!Placing)return false;
            if(!Game.Place(cell,out var problem,ClearTrees,Planned)){Notice(problem);return false;}
            string structure=Game.DisplayName(Planned);
            Review?.Note(Game,structure+" planned at "+Game.Tile(cell));
            Placing=false;
            var site=Game.jobs[Game.projects[Game.projects.Count-1]];
            Notice(structure+"  ·  "+Game.Progress(site));
            return true;
        }

        public void SetRate(int rate)
        {
            if (rate == 0 || rate == 1 || rate == 2 || rate == 4) requestedRate = rate;
        }

        internal void Advance(float delta)
        {
            if (Time.unscaledTime > feedbackUntil || Game.ticks >= feedbackTick) Feedback = "";
            if(Rate==0 || !SharedClock && (Game.NextReport!=null || Game.PendingApproval!=null))return;
            pendingTicks += (double)Mathf.Min(delta, .25f)*Rate*Settlement.TicksPerSecond;
            while (pendingTicks >= 1)
            {
                BeforeStep?.Invoke();
                if(Battle!=null)Battle.Tick();
                else Game.Tick();
                Review?.Observe(Game);
                pendingTicks -= 1;
                if(Battle!=null)
                {
                    PruneSelection();
                    if(Battle.Finished){pendingTicks=0;break;}
                    continue;
                }
                if(!SharedClock && (Game.NextReport!=null || Game.PendingApproval!=null))
                {
                    // Stop at the producing tick even during a 4x catch-up
                    // frame. Never fast-forward through the decision on resume.
                    pendingTicks%=1;
                    break;
                }
            }
        }

        public bool SaveGame()
        {
            try
            {
                if(Battle!=null)
                {
                    Battle.Save(FieldSlot);
                    Notice("Battle saved separately.");
                    return true;
                }
                Game.Save(SavePath);
                Review?.Note(Game,"Saved");
                Notice("Settlement saved locally.");
                return true;
            }
            catch (Exception error) { Notice("Save failed. " + error.Message); return false; }
        }

        public bool LoadGame()
        {
            if(Battle!=null)return LoadField();
            string path=testSlot ?? Campaign.ReadPath;
            if (!File.Exists(path)) { Notice("No local save yet."); return false; }
            try
            {
                var loaded = Settlement.Load(Game.Map,path);
                if (Review != null && (loaded.east != Review.east || !loaded.founded || loaded.nation != Nation.Crown))
                    throw new InvalidDataException("This save is for a different review start.");
                if(loaded.originalTerrain && TrainingScenario)loaded.practice=true;
                if(loaded.practice!=TrainingScenario)throw new InvalidDataException("Use the matching training or settlement save.");
                Adopt(loaded);
                Review?.Begin(Game,"Loaded a saved settlement");
                Notice(loaded.serviceNotes!=""?"Check Activity log for earlier service records.":
                    path==SavePath?"Restored your saved settlement.":"Earlier save restored. Saving here keeps the original file.");
                return true;
            }
            catch (Exception error) { Notice("Load failed. " + error.Message); return false; }
        }
    }
}
