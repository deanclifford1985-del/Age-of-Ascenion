#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ascension
{
    public partial class Survey
    {
        sealed class KingdomProbe
        {
            internal Mouse mouse;
            internal Keyboard keys;
            internal string folder;
            internal Func<int,IEnumerator> draw;
            internal Func<string,IEnumerator> tap;
            internal Func<Vector2,MouseButton,Vector2?,IEnumerator> point;
            internal Action<bool,string> check;
            internal Action layout;
            internal Action<string> shot;
            internal Func<IEnumerator> save;
            internal Func<int,Job,IEnumerator> role;
            internal Func<Facility,int,bool,IEnumerator> build;
            internal Action<Func<bool>,int> advance;
            internal Func<Facility,int,int> plot;

            internal IEnumerator KeyDown(params Key[] controls)
            {
                InputSystem.QueueStateEvent(keys,new KeyboardState(controls));
                yield return draw(1);
            }

            internal IEnumerator Press(params Key[] controls)
            {
                yield return KeyDown(controls);
                yield return KeyDown();
            }

            internal IEnumerator AtPoint(Vector2 at,bool right=false)=>point(at,right?MouseButton.Right:MouseButton.Left,null);
        }

        IEnumerator SettlerTrial(KingdomProbe t)
        {
            int origin=Village.Home;
            int d=Village.east?-1:1;
            Vector2 Minimap(int cell)=>(hudMap.position+new Vector2(Village.X(cell),160-Village.Z(cell))*(hudMap.width/160))*hud.U;
            Vector2 World(int cell)=>ToUI(w.Pos(cell))*Scale;
            t.check(Village.Population==5 && living.Rate==0 && Village.FreeBeds==3,"Five idle founders, eight beds");
            t.layout();
            t.shot("Opening");
            yield return t.tap("Person/1");
            yield return t.KeyDown(Key.LeftShift);
            yield return t.tap("Person/2");
            yield return t.KeyDown();
            t.check(living.Selection.SequenceEqual(new[]{1,2}),"Shift adds a single roster member");
            yield return t.Press(Key.LeftCtrl,Key.Digit2);
            yield return t.Press(Key.Escape);
            t.check(!HasPerson && hud.Find("Walk").key==null,"Escape clears selection and hides the order strip");
            yield return t.Press(Key.Digit2);
            t.check(living.Selection.SequenceEqual(new[]{1,2}),"Group recall retains member order");
            yield return t.AtPoint(Minimap(w.ID(90,70)));
            var panWas=focus;
            yield return t.Press(Key.Digit2);
            yield return t.Press(Key.Digit2);
            t.check((focus-panWas).sqrMagnitude>25,"Double-tap recenters on the group");
            yield return t.tap("Home");
            yield return t.KeyDown(Key.LeftCtrl);
            yield return t.tap("Person/5");
            yield return t.KeyDown();
            t.check(living.Selection.Count==5,"Ctrl click selects five matching types");
            yield return t.Press(Key.Escape);
            yield return t.tap("Person/4");
            yield return t.tap("Person/4");
            t.check(living.Selection.Count==5,"Double-click selects visible matches");
            yield return t.Press(Key.Escape);
            Vector2 lo=new Vector2(Screen.width,Screen.height),hi=Vector2.zero;
            foreach(var q in Village.people)
            {
                t.check(VisibleMember(q,out var screen),"Visible drag target "+q.Id);
                lo=Vector2.Min(lo,screen);hi=Vector2.Max(hi,screen);
            }
            lo-=Vector2.one*12;hi+=Vector2.one*12;
            t.check(!hud.Blocks(lo),"Box begins on ground");
            yield return t.point(lo,MouseButton.Left,hi);
            t.check(living.Selection.Count==5,"Drag rectangle selects all five bodies");
            yield return t.Press(Key.LeftCtrl,Key.Digit1);
            int visible=Enumerable.Range(0,Village.fog.Length).Where(i=>Village.KnownWalkable(i) &&
                Village.Taxicab(origin,i)>=5 && Village.Taxicab(origin,i)<9 && !hud.Blocks(World(i)) &&
                SurveyPoint(World(i)/hud.U)==i && WorkTarget(World(i)/hud.U,i)==i && Village.KnownEncounter(i)<0 &&
                !Village.PreviewAssignment(1,i).Offered).OrderBy(i=>Village.Taxicab(i,origin+6*d)).First();
            yield return t.AtPoint(World(visible),true);
            t.check(!Modal && ping==visible && Village.people.All(q=>q.control==Autonomy.Directed && q.Role==Job.Idle),
                "Ground moves the full formation immediately with no Visit dialog");
            yield return t.KeyDown(Key.LeftShift);
            yield return t.AtPoint(Minimap(origin+8*w.n*d),true);
            yield return t.KeyDown();
            t.check(Village.people.All(q=>q.instructions.Count==2) && previews.Count>0,"Shift on minimap adds visible waypoints");
            t.layout();
            t.shot("Formation");
            yield return t.Press(Key.S);
            t.check(Village.people.All(q=>q.Next<0 && q.Current==null),"S stops the group and clears its queue");
            yield return t.Press(Key.H);
            t.advance(()=>Village.ticks==70,75);
            t.check(Village.people.All(q=>q.control==Autonomy.Hold && q.Next<0),"H holds position through the resume delay");
            yield return t.save();
            yield return t.Press(Key.Digit1);
            t.check(living.Selection.Count==5 && Village.people.All(q=>q.control==Autonomy.Hold),"Groups and Hold load intact");
            yield return t.tap("Autonomous");
            yield return t.Press(Key.Digit2);
            yield return t.tap("Role/1");
            t.check(Village.people.Count(q=>q.Role==Job.Lumber)==2,"Group assignment through normal role controls");
            yield return t.role(3,Job.Harvester);
            yield return t.role(4,Job.Builder);
            yield return t.role(5,Job.Scout);
            int goal=origin+25*d;
            yield return t.AtPoint(Minimap(goal),true);
            t.check(!Modal && living.Selected.Current?.Travel==true && Village.orders.Count==0,
                "Minimap moves a Scout directly");
            yield return t.tap("SearchArea");
            yield return t.AtPoint(Minimap(goal));
            t.check(Village.orders.Single().goal==SurveyGoal.Sweep && Village.orders[0].radius==24,
                "Explicit circular exploration replaces a direct move");
            foreach(int value in Sizes)
            {
                scalePercent=value;
                yield return t.draw(3);
                t.layout();
                if(hud.Clipped>0)t.shot("Check-"+value);
                string cuts=string.Join(" / ",GetComponentsInChildren<UnityEngine.UI.Text>().Where(q=>q.text.EndsWith("…")).Select(q=>q.text));
                t.check(hud.Minimum>=14 && hud.Clipped==0,"Scout controls at "+value+"%, clipped "+hud.Clipped+" "+cuts);
            }
            scalePercent=90;
            yield return t.draw(3);
            t.shot("Scout");
            yield return t.tap("ReturnHome");
            t.check(living.Selected.Current?.kind==InstructionKind.Home && Village.orders.Count==0,"Scout returns on command");
            yield return t.tap("Autonomous");
            yield return t.tap("Person/1");
            t.advance(()=>living.Selected.load>0 && living.Selected.Next>=0,700);
            yield return t.draw(3);
            var worker=living.Selected;
            int deadline=worker.dutyUntil,load=worker.load,receipt=worker.batch,paid=worker.lastPaid;
            yield return t.AtPoint(Minimap(origin+7*d),true);
            yield return t.tap("Hold");
            t.check(worker.control==Autonomy.Hold && worker.dutyUntil==deadline &&
                worker.load==load && worker.lastPaid==paid,"Loaded worker redirected and held without early credit");
            yield return t.save();
            worker=living.Selected;
            yield return t.tap("Autonomous");
            t.advance(()=>worker.lastPaid==receipt,800);
            t.check(worker.dutyUntil==deadline && worker.load==0 && !Village.Deposit(worker),
                "Original cargo settles once after resuming");
            yield return t.draw(4);
            t.shot("Productive");
            t.advance(()=>worker.work==Work.Approach && worker.choiceScore>0,700);
            yield return t.draw(2);
            yield return t.tap("Career");
            yield return t.tap("CareerTab/4");
            var prior=Village.Snapshot();
            foreach(int percent in Sizes)
            {
                scalePercent=percent;
                yield return t.draw(3);
                t.layout();
                if(hud.Clipped>0)t.shot("CheckThought-"+percent);
                t.check(hud.Minimum>=14 && hud.Clipped==0 && careerTab==4 && prior==Village.Snapshot(),
                    "Current Thought is read-only and fits at "+percent+"%");
            }
            scalePercent=90;
            yield return t.draw(3);
            t.shot("CurrentThought");
            yield return t.tap("Close");
            Village.Validate();
            File.WriteAllText(Path.Combine(t.folder,"Replay.json"),Village.DiskSnapshot());
        }
    }
}
#endif
