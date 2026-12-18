using System;
using System.Collections.Generic;
using static System.Math;

namespace Ascension.Settlers
{
    public enum Autonomy { Autonomous, Directed, Hold }
    public enum InstructionKind { Move, Home, Work, Investigate, Explore, Repair, Workshop }

    // Coordinates, never hidden terrain or discovery data, can be queued into fog.
    [Serializable]
    public sealed class Instruction
    {
        public InstructionKind kind;
        public int target, slot, reference, radius;
        public int attempts, lastReveal, started, blockedUntil;
        public bool active, frontier;
        public bool Travel => kind==InstructionKind.Move || kind==InstructionKind.Home;
    }

    [Serializable]
    public sealed class ControlGroup
    {
        public int number;
        public List<int> members = new List<int>();
    }

    public sealed partial class Person
    {
        public Autonomy control;
        public List<Instruction> instructions = new List<Instruction>();
        public int resumeTick;
        public Instruction Current => instructions.Count==0?null:instructions[0];
        public bool InTransit => work is Work.Moving or Work.Pausing or Work.Holding;
    }

    public sealed partial class Settlement
    {
        public const int QueueLimit=32;
        public int commandSchema;
        public List<ControlGroup> groups=new List<ControlGroup>();

        public bool Controllable(Person p) => founded && !wagon && p!=null && !p.bio.dead;
        public bool Available(Person p) => Controllable(p) && !p.confirmService && p.work!=Work.Discovering;

        public void RememberGroup(int number,IEnumerable<int> ids)
        {
            if(number<1 || number>9)return;
            var g=new ControlGroup{number=number};
            foreach(int id in ids)
                if(Controllable(Find(id)) && !g.members.Contains(id))g.members.Add(id);
            groups.RemoveAll(c=>c.number==number);
            if(g.members.Count!=0)groups.Add(g);
        }

        public List<int> RecallGroup(int number)
        {
            var g=groups.Find(c=>c.number==number);
            return g==null ? new List<int>() : g.members.FindAll(id=>Controllable(Find(id)));
        }

        void ForgetInstructions(Person p)
        {
            p.control=Autonomy.Autonomous;
            p.resumeTick=0;
            p.instructions.Clear();
        }

        // Stop an unfinished approach, never a sealed batch or an enrollment.
        // A shared survey stays on the map for its other observers.
        void Interrupt(Person p)
        {
            var m=Order(p.marker);
            if(m!=null && m.preferred==p.Id && AssignedScouts(m)<=1)CancelMarker(m.id);
            LeaveScout(p);
            ReleaseWork(p);
            p.firstTask=0;
            p.reconsider=false;
            p.blocked="";
            p.stalledAt=0;
        }

        void ReturnToDuty(Person p)
        {
            ForgetInstructions(p);
            p.reconsiderAt=0;
            p.work=p.bio.commanding?Work.Command:p.Enrolled?Work.Planning:p.Military?Work.Ready:
                p.Role==Job.Idle?Work.Idle:Work.Planning;
            ResumeDuty(p);
        }

        public bool SetControl(int id,Autonomy state)
        {
            var p=Find(id);
            if(!Available(p) || (uint)state>(uint)Autonomy.Hold)return false;
            if(state==Autonomy.Autonomous && p.control==state && p.marker==0)return true;
            Interrupt(p);
            ForgetInstructions(p);
            if(state==Autonomy.Autonomous)ReturnToDuty(p);
            else if(state==Autonomy.Hold)
            {
                p.control=state;
                p.work=Work.Holding;
                p.reason="Holding this position until released";
            }
            else PauseOrders(p,"Stopped");
            return true;
        }

        void PauseOrders(Person p,string reason)
        {
            p.control=Autonomy.Directed;
            p.work=Work.Pausing;
            p.reason=reason;
            p.resumeTick=ticks+rules.resumeDelayTicks;
        }

        public bool MoveTo(int id,int cell,bool append=false,bool home=false)
        {
            var p=Find(id);
            return Send(p,new Instruction{kind=home?InstructionKind.Home:InstructionKind.Move,
                slot=cell,target=cell},append);
        }

        bool Send(Person p,Instruction request,bool append)
        {
            if(!Available(p) || (uint)request.slot>=fog.Length || (uint)request.target>=fog.Length ||
               append && p.instructions.Count>=QueueLimit)return false;
            if(!append || p.Current==null)
            {
                Interrupt(p);
                ForgetInstructions(p);
            }
            p.control=Autonomy.Directed;
            p.instructions.Add(request);
            if(p.Current==request)
            {
                p.resumeTick=0;
                p.work=Work.Pausing;
                StartInstruction(p,request);
            }
            return true;
        }

        void StartInstruction(Person p,Instruction o)
        {
            o.active=true;
            o.started=ticks;
            if(o.Travel)PlotCourse(p,o);
            else BeginPriority(p,o);
        }

        void FinishInstruction(Person p,string reason)
        {
            bool pause=p.Current!=null && p.Current.Travel;
            p.instructions.RemoveAt(0);
            ReleaseWork(p);
            p.stalledAt=0;
            p.blocked="";
            if(p.Current==null && !pause)ReturnToDuty(p);
            else
            {
                PauseOrders(p,reason);
                if(p.Current!=null)p.resumeTick=ticks;
            }
        }

        // Re-evaluate a fog edge only AFTER this tick's sight reveal. A report
        // can interrupt a walk. Its resolution resumes the same instruction.
        bool ProcessOrders(Person p)
        {
            if(p.control==Autonomy.Autonomous)return false;
            if(p.control==Autonomy.Hold || p.work==Work.Discovering)return true;
            var o=p.Current;
            if(o==null)
            {
                if(ticks<p.resumeTick)return true;
                ReturnToDuty(p);
                return false;
            }
            if(!o.active)StartInstruction(p,o);
            else if(!o.Travel)CheckPriority(p,o);
            else if(p.Next<0)
            {
                if(p.cell==o.slot)FinishInstruction(p,"Destination reached");
                else if(o.blockedUntil<=ticks)PlotCourse(p,o);
            }
            return p.work==Work.Pausing || p.work==Work.Holding;
        }

        void ArriveOnFoot(Person p)
        {
            var o=p.Current;
            if(o.frontier && p.cell!=o.slot)
            {
                p.work=Work.Pausing;
                p.reason="Checking the newly visible path";
                p.resumeTick=ticks+1;
                return;
            }
            p.nearbyUntil=ticks+rules.resumeDelayTicks+Thinking.localTicks;
            p.lastChoice=0;
            FinishInstruction(p,p.cell==o.slot?"Destination reached":"Nearest accessible ground");
        }

        void CheckInstructions(Person p)
        {
            if(p.work is Work.ToRepair or Work.Repairing)
                Require(p.Current is {kind:InstructionKind.Repair} && p.Role==Job.Builder &&
                        p.load==0 && (p.work==Work.ToRepair?p.Next>=0:p.cell==p.destination),"repair order");
            Require(p.instructions!=null && p.instructions.Count<=QueueLimit &&
                (uint)p.control<=(uint)Autonomy.Hold &&
                (p.control==Autonomy.Hold)==(p.work==Work.Holding) &&
                (p.control==Autonomy.Directed || p.Current==null && !p.InTransit || p.work==Work.Holding && p.Current==null) &&
                (p.work!=Work.Moving || p.Current!=null && p.Current.Travel && p.Next>=0 &&
                    p.destination==p.route[p.route.Count-1]) &&
                (p.control!=Autonomy.Directed || p.Current!=null || p.work==Work.Pausing) &&
                (p.work is not (Work.Holding or Work.Pausing) || p.Next<0) && p.resumeTick>=0,"direct orders");
            for(int i=0;i<p.instructions.Count;i++)
            {
                var o=p.instructions[i];
                Require(o!=null && (uint)o.kind<=(uint)InstructionKind.Workshop && (uint)o.target<fog.Length &&
                    (uint)o.slot<fog.Length && (!o.active || i==0) && o.attempts>=0 &&
                    o.started>=0 && o.started<=ticks && o.reference>=0 &&
                    (o.kind is not (InstructionKind.Work or InstructionKind.Repair or InstructionKind.Workshop) || (uint)(o.reference-1)<jobs.Count) &&
                    (o.kind!=InstructionKind.Explore || o.radius>=6 && o.radius<=48),"queued target");
            }
        }

        void RestoreControls()
        {
            if(commandSchema!=0)return;
            rules.resumeDelayTicks=new PlaytestSettings().resumeDelayTicks;
            groups=new List<ControlGroup>();
            foreach(var p in people)
            {
                p.instructions=new List<Instruction>();
                ForgetInstructions(p);
            }
            commandSchema=1;
        }
    }
}
