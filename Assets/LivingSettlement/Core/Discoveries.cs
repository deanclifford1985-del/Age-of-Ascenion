using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Decision
    {
        public int site, person;
        // A site can generate exactly one choice in a settlement. Its ID
        // survives arbitrary queue order, deferral and every save format.
        public int Id => site+1;
        public int observedTick,seenSwords,seenBows;
        public byte[] observation;
        [NonSerialized] internal bool needsView;
        public bool deferred;
        public string kind;
        public string Left => kind switch
        {
            "Ruins" => "Light the beacon",
            "Chest" => "Take 50 gold",
            "Crypt" => "Far sight",
            "Refugees" => "Welcome",
            _ => "Record"
        };
        public string Right => kind switch
        {
            "Ruins" => "Take 35 gold",
            "Chest" => "Take a key",
            "Crypt" => "Swift step",
            "Refugees" => "Decline",
            _ => ""
        };
        public string Explanation => kind switch
        {
            "Ruins" => "Reveal 19 tiles around these ruins or take gold.",
            "Chest" => "A key opens a guarded crypt.",
            "Crypt" => "Spend a key for wider sight or faster exploration.",
            "Refugees" => "A family asks to join your settlement.",
            _ => ""
        };
    }

    public sealed partial class Settlement
    {
        public int gold, keys;
        public List<int> discoveries = new List<int>();
        public List<int> guarded = new List<int>();
        public List<Decision> choices = new List<Decision>();
        public string discoveryNote = "";
        [NonSerialized] List<int> knownSites;

        partial void BindWorld()
        {
            unknownRevision = -1;
            knownSites = new List<int>();
            for (int i = 0; i < map.sites.Length; i++)
                if (fog[map.Site(map.sites[i])] != 0) knownSites.Add(i);
        }

        void RecordSite(Person p, int index, string message)
        {
            discoveries.Add(index);
            string type = map.sites[index].k;
            council.Record(p.bio, Deed.Discovery, type, clock);
            p.bio.Contribute(Job.Scout, 24, council,4800);
            discoveryNote = $"{p.bio.name}  /  {message}";
            Log(p, message);
            visualRevision++;
        }

        public Decision DecisionAt(int index) => choices.Find(q=>q.site==index);
        public Decision NextReport => choices.Find(q=>!q.deferred);
        public bool Current(Decision c) => c!=null && (uint)c.site<map.sites.Length &&
            DecisionAt(c.site)==c && !discoveries.Contains(c.site) && map.sites[c.site].k==c.kind &&
            IsEncounter(c.kind) && fog[map.Site(map.sites[c.site])]!=0 && Find(c.person)!=null;
        public IReadOnlyList<int> KnownSites => knownSites;
        public bool Guarded(int index) => map.sites[index].k=="Crypt" && !CryptAvailable && !PendingSite(index);

        public bool Later(int index)
        {
            var c=DecisionAt(index);
            if(c==null || c.deferred)return false;
            c.deferred=true;
            ResumeScout(Find(c.person));
            discoveryNote=c.kind+" saved in the Scout log";
            return true;
        }

        void ResumeScout(Person p)
        {
            if(p.work!=Work.Discovering || choices.Exists(q=>q.person==p.Id && !q.deferred))return;
            p.work=Work.Planning;
            p.due=clock;
        }

        void Spot(int i)
        {
            string kind=map.sites[i].k;
            if(!IsEncounter(kind) || discoveries.Contains(i))return;
            if(kind=="Crypt" && !CryptAvailable && !guarded.Contains(i))guarded.Add(i);
            surveyNote=kind+" sighted • "+(kind=="Crypt" && !CryptAvailable?"guarded":"Scout log");
        }

        bool PendingSite(int index)
        {
            foreach (var c in choices) if (c.site == index) return true;
            return false;
        }

        bool CryptAvailable
        {
            get
            {
                if (farSight || swiftStep || keys == 0) return false;
                foreach (var c in choices) if (c.kind == "Crypt") return false;
                return true;
            }
        }

        bool InRange(int position,int site)
        {
            float dh=map.elevation[position]-map.elevation[site];
            return SquaredDistance(position,site)+dh*dh<2.1f*2.1f;
        }

        // Encounters use the observer's local distance, the original survey radius
        // and already known sites. The planner never inspects the data behind fog.
        partial void ScoutStep(Person p)
        {
            bool stop=false;
            foreach (var choice in choices)
                if (choice.person==p.Id && !choice.deferred)stop=true;
            foreach (int i in knownSites)
            {
                if(discoveries.Contains(i) || PendingSite(i))continue;
                var site=map.sites[i];
                if(!InRange(p.cell,map.Site(site)))continue;
                if(site.k=="Crypt" && !CryptAvailable)
                {
                    if(!guarded.Contains(i)){guarded.Add(i);Log(p,"Guarded crypt marked");}
                    if(Order(p.marker) is {goal:SurveyGoal.Investigate} m && m.site==i)
                        FinishMarker(m,farSight || swiftStep?"Relic already claimed":"Crypt guarded • a key is required");
                    continue;
                }
                if(IsEncounter(site.k))
                {
                    choices.Add(ObserveEncounter(p,i));
                    if(Order(p.marker) is {goal:SurveyGoal.Investigate} m && m.site==i)
                        FinishMarker(m,site.k+" reached");
                    stop=true;
                    Log(p,site.k+" discovery awaits a choice");
                }
                else if(site.k=="Fish") RecordSite(p,i,"Silver shoal  /  Fishing shore located");
                else if(site.k=="Island") RecordSite(p,i,"Crownmere island between two bridges");
                else RecordSite(p,i,site.k+" recorded at "+Tile(map.Site(site)));
            }
            if(!stop)return;
            ReleaseWork(p);
            p.lookingFor=p.sweepTarget=0;
            p.work=Work.Discovering;
        }

        // Free Scouts approach observed encounters, never hidden rewards.
        // Reserve a destination and a site. Spend nothing until the player chooses.
        bool InvestigateNearby(Person p,Directive circle=null)
        {
            p.lookingFor=0;
            int best=-1,stop=-1,least=int.MaxValue;
            bool searched=false;
            foreach(int i in knownSites)
            {
                var site=map.sites[i];
                if(!IsEncounter(site.k) || discoveries.Contains(i) || PendingSite(i) ||
                   site.k=="Crypt" && !CryptAvailable)continue;
                if(circle!=null && SquaredDistance(map.Site(site),circle.cell)>circle.radius*circle.radius)continue;
                bool claimed=false;
                foreach(var q in people)if(q!=p && CanScout(q) &&
                    (q.lookingFor==i+1 || Order(q.marker) is {goal:SurveyGoal.Investigate} d && d.site==i))
                    {claimed=true;break;}
                if(claimed)continue;
                if(!searched){paths.Search(this,p.cell);searched=true;}
                int center=map.Site(site);
                for(int dz=-2;dz<=2;dz++)for(int dx=-2;dx<=2;dx++)
                {
                    if((uint)(site.x+dx)>=map.n || (uint)(site.z+dz)>=map.n)continue;
                    int cell=map.ID(site.x+dx,site.z+dz);
                    int cost=paths.Cost(cell);
                    if(cost>=least || cell==p.cell || !InRange(cell,center) || DestinationInUse(p,cell))continue;
                    least=cost;
                    best=i;
                    stop=cell;
                }
            }
            if(stop<0)return false;
            p.lookingFor=best+1;
            p.reason="Approaching a known "+map.sites[best].k;
            Travel(p,Work.Exploring,stop,paths);
            return true;
        }

        // Stable site IDs make a repeated click after a choice safe, even when
        // another scout is simultaneously awaiting a different decision.
        public bool Resolve(int index, int option)
        {
            var c = choices.Find(q => q.site == index);
            if (!Current(c) || option < 0 || option > 1 || option == 1 && c.Right == "") return false;
            var p = Find(c.person);
            string message;
            switch (c.kind)
            {
                case "Refugees":
                    if(option==1)message="The family continued its journey";
                    else if(!AdmitGroup(index,GroupSize,false,out message))
                    {
                        Later(index);
                        discoveryNote=message+"  ·  Saved in the Scout log";
                        return false;
                    }
                    break;
                case "Chest":
                    if (option == 0) { gold += 50; otherGold+=50; message = "Recovered 50 gold"; }
                    else { keys++; message = "Found a crypt key"; }
                    break;
                case "Ruins":
                    if (option == 0)
                    {
                        Illuminate(map.Site(map.sites[index]),19,true);
                        sightDirty = true;
                        message = "The beacon revealed the valley";
                    }
                    else { gold += 35; otherGold+=35; message = "Recovered 35 gold"; }
                    break;
                case "Crypt":
                    if (keys <= 0 || farSight || swiftStep) return false;
                    keys--;
                    farSight = option == 0;
                    swiftStep = option == 1;
                    sightDirty = true;
                    message = farSight ? "Far sight  /  18 tiles" : "Swift step  /  42% faster";
                    break;
                default: return false;
            }
            choices.Remove(c);
            RecordSite(p, index, message);
            ResumeScout(p);
            return true;
        }
    }
}
