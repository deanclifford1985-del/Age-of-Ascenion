using System;
using static System.Math;

namespace Ascension.Settlers
{
    public sealed partial class Settlement
    {
        // Appending never claims a resource or spends a profession change in
        // advance. Revalidate the original ticket as it reaches the front.
        bool IsRepair(Assignment a)=>a.role==Job.Builder && a.ticket>0 && jobs[a.ticket-1].type==SiteType.Project && jobs[a.ticket-1].complete;

        public bool OrderWork(int id,int cell,bool append=false)
        {
            var p=Find(id);
            var a=PreviewAssignment(id,cell);
            if(!a.Allowed)return false;
            var kind=a.role==Job.Artisan?InstructionKind.Workshop:IsRepair(a)?InstructionKind.Repair:InstructionKind.Work;
            if(p.Current?.kind==kind && p.Current.reference==a.ticket && !append)
            {
                if(p.instructions.Count>1)p.instructions.RemoveRange(1,p.instructions.Count-1);
                return true;
            }
            return Send(p,new Instruction{kind=kind,target=cell,slot=cell,reference=a.ticket},append);
        }

        public bool OrderSurvey(int id,SurveyGoal goal,int cell,int radius=24,bool append=false)
        {
            var p=Find(id);
            if(!Available(p) || !CanScout(p) ||
               (goal==SurveyGoal.Investigate ? KnownEncounter(cell)<0 || PendingSite(KnownEncounter(cell)) :
                  goal!=SurveyGoal.Sweep || radius<6 || radius>48))return false;
            return Send(p,new Instruction{kind=goal==SurveyGoal.Investigate?InstructionKind.Investigate:InstructionKind.Explore,
                target=cell,slot=cell,radius=radius},append);
        }

        static bool AssignedSurvey(Person p,Directive m) => p.Current is
            {kind:InstructionKind.Investigate or InstructionKind.Explore} o && o.reference==m.id;

        void BeginPriority(Person p,Instruction o)
        {
            p.work=Work.Planning;
            ResumeDuty(p);
            if(o.kind is InstructionKind.Work or InstructionKind.Repair or InstructionKind.Workshop)
            {
                var a=PreviewAssignment(p.Id,o.target);
                if(a.Allowed && a.ticket==o.reference && IsRepair(a)==(o.kind==InstructionKind.Repair))
                {
                    if(o.kind==InstructionKind.Workshop && a.role==Job.Artisan && (p.Role==Job.Artisan ||
                        AssignJob(p.Id,CivilianOrder.AssignRole,Job.Artisan,true)))return;
                    if(o.kind==InstructionKind.Work && a.role!=Job.Artisan && CommitWork(p,a,true))return;
                    if(o.kind==InstructionKind.Repair && (p.Role==Job.Builder ||
                        AssignJob(p.Id,CivilianOrder.AssignRole,Job.Builder,true)))
                    {
                        if(p.load==0)PlanRepair(p,o);
                        return;
                    }
                }
                Log(p,a.Offered && !a.Allowed?a.error:"Queued work is no longer available");
            }
            else if(CanScout(p))
            {
                var goal=o.kind==InstructionKind.Investigate?SurveyGoal.Investigate:SurveyGoal.Sweep;
                o.reference=Mark(goal,o.target,p.Id,o.radius);
                if(o.reference!=0)return;
            }
            FinishInstruction(p,"Target unavailable");
        }

        void CheckPriority(Person p,Instruction o)
        {
            if(o.kind==InstructionKind.Workshop)
            {
                if(jobs[o.reference-1].cancelled)FinishInstruction(p,"Workshop removed");
                return;
            }
            if(o.kind==InstructionKind.Work)
            {
                // Completing a pickup includes its delivery. Changing course
                // manually is still safe at any point in the return journey.
                if(p.firstTask!=o.reference && p.ticket+1!=o.reference && p.load==0)
                    FinishInstruction(p,"Work finished");
                return;
            }
            if(o.kind==InstructionKind.Repair)
            {
                var t=jobs[o.reference-1];
                if(t.cancelled || t.damage<=0)FinishInstruction(p,"Repairs ended");
                else if(p.load==0 && p.work is not (Work.Repairing or Work.ToRepair))PlanRepair(p,o);
                return;
            }
            var m=Order(o.reference);
            if(m==null || m.Inaccessible || p.marker!=0 && p.marker!=o.reference)
                FinishInstruction(p,"Survey ended");
            else if(p.marker==0 && m.retryTick>ticks)
            {
                p.work=Work.Pausing;
                p.resumeTick=m.retryTick;
            }
        }

        // Storehouses show mild handling wear. Condition never removes
        // delivered resources or grants any of the original building XP.
        public bool DamageBuilding(int project,int points)
        {
            if((uint)project>=jobs.Count || points<=0)return false;
            var t=jobs[project];
            if(t.type!=SiteType.Project || !t.complete || t.cancelled || t.damage>=100)return false;
            t.damage+=Min(100-t.damage,points);
            return true;
        }

        string RepairAccess(Person p,Ticket t,KnownPaths field,out int at)
        {
            at=-1;
            if(!t.complete || t.cancelled || t.damage<=0)return "No repairs needed";
            foreach(var other in people)
                if(other!=p && !other.bio.dead && other.Current is {kind:InstructionKind.Repair} o && o.reference==t.id+1)
                    return "Another Builder has this repair";
            foreach(int cell in field.reached)
            {
                if(Max(Abs(X(cell)-X(t.cell)),Abs(Z(cell)-Z(t.cell)))!=2 || cell==t.access ||
                    !StandFree(p,cell) || stores.Exists(s=>s.active && s.door==cell) ||
                    people.Exists(q=>q!=p && !q.bio.dead && (q.cell==cell || q.destination==cell)))continue;
                at=cell;
                return "";
            }
            return "No free repair position";
        }

        void PlanRepair(Person p,Instruction o)
        {
            var t=jobs[o.reference-1];
            paths.Search(this,p.cell);
            string reason=RepairAccess(p,t,paths,out int at);
            if(reason!=""){Log(p,reason);FinishInstruction(p,reason);return;}
            p.reason="Repair "+DisplayName(t.facility);
            Travel(p,Work.ToRepair,at,paths);
        }

        void Repair(Person p)
        {
            var t=jobs[p.Current.reference-1];
            p.workDone+=Rates.Rate(p.bio,Job.Builder);
            if(p.workDone<2500)return;
            p.workDone-=2500;
            t.damage--;
            if(t.damage%5==0)p.bio.Contribute(Job.Builder,1,council,250);
            if(t.damage!=0)return;
            Log(p,DisplayName(t.facility)+" fully repaired");
            FinishInstruction(p,"Repaired");
        }
    }
}
