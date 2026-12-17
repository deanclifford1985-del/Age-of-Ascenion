using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        readonly List<Rect> occupied = new List<Rect>();
        bool OnPanel(Vector2 pointer) => pointer.y <= 74 || RosterPanel.Contains(pointer)
            || InspectorPanel.Contains(pointer) || ProjectsPanel.Contains(pointer) || NotesPanel.Contains(pointer)
            || HomePanel.Contains(pointer) || pointer.x < 225 && pointer.y > High - 226
            || sheet != Sheet.Closed && MiddlePanel.Contains(pointer);

        Rect Tag(Vector2 center, string caption, float width, int color, bool highlight = false)
        {
            if (center.x < 0 || center.y < 0 || center.x > Wide || center.y > High) return Rect.zero;
            var r = new Rect();
            for (int attempt = 0; attempt < 48; attempt++)
            {
                int column = attempt%3;
                float offset = column == 0 ? 0 : (column == 1 ? 1 : -1)*(width*.5f+26);
                r = new Rect(center.x-width/2+offset,center.y-23-(attempt/3)*26,width,23);
                if (r.y < 74 || r.x < 3 || r.xMax > Wide-3 || r.Overlaps(RosterPanel) || r.Overlaps(InspectorPanel)
                    || r.Overlaps(NotesPanel) || r.Overlaps(ProjectsPanel)) continue;
                bool overlap = false;
                foreach (var taken in occupied) if (taken.Overlaps(r)) { overlap = true; break; }
                if (!overlap) break;
            }
            if (r.y < 74) return Rect.zero;
            occupied.Add(r);
            if (Event.current.type == EventType.Repaint)
            {
                var source = new Vector2(Mathf.Clamp(center.x,r.x+2,r.xMax-2),r.yMax);
                var delta = center-source;
                if (delta.magnitude > 5)
                {
                    var matrix = GUI.matrix;
                    GUI.matrix = matrix*Matrix4x4.TRS(source,Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg),Vector3.one);
                    Bar(new Rect(0,0,delta.magnitude,1),color,.46f);
                    GUI.matrix = matrix;
                }
                Bar(r,Deep,.92f);
                Bar(new Rect(r.x,r.yMax-2,r.width,2),color,highlight ? 1 : .67f);
                Label(r,caption,13,color,true);
            }
            return r;
        }

        void BlueprintPreview(int cell, Vector2 mousePosition)
        {
            string error = Village.PlotError(cell);
            int tint = error.Length == 0 ? Jade : Alert;
            if (cell >= 0 && Village.fog[cell] > 0)
            {
                for (int z = -1; z <= 1; z++)
                for (int x = -1; x <= 1; x++)
                {
                    int id = cell + x + z*w.n;
                    if ((uint)id >= w.cost.Length || Village.fog[id] == 0 || Village.Taxicab(cell,id) > 2) continue;
                    var point = ToUI(w.Pos(id));
                    Diamond(point,9,Deep);
                    Diamond(point,7,tint);
                }
                if (error == "")
                {
                    Vector2 door = ToUI(w.Pos(cell - 2*w.n));
                    Diamond(door,8,Gold);
                    Diamond(door,5,Deep);
                }
            }
            var hint = new Rect(Mathf.Clamp(mousePosition.x-121,10,Wide-252),
                Mathf.Clamp(mousePosition.y+46,75,High-42),242,32);
            Bar(hint,Deep,.96f);
            Label(hint,error.Length == 0 ? "Place at " + Village.Tile(cell) : error,14,tint,true);
        }

        void WorldUI()
        {
            var ev = Event.current;
            var pointer = ev.mousePosition;
            bool world = !OnPanel(pointer);
            bool clicked = world && ev.type == EventType.MouseDown && ev.button == 0;
            int pick = world ? Pick(new Vector2(pointer.x*Scale,Screen.height-pointer.y*Scale)) : -1;
            bool near = cam.orthographicSize <= 18;
            var selected = living.Selected;
            occupied.Clear();
            if (ev.type == EventType.Repaint)
            {
                for (int i = selected.cursor; i < selected.route.Count; i++)
                {
                    int id = selected.route[i];
                    if (Village.fog[id] == 0) break;
                    Vector2 step = ToUI(w.Pos(id));
                    Diamond(step,3,Deep);
                    Diamond(step,2,Aqua);
                }
                if (selected.destination >= 0 && Village.fog[selected.destination] > 0)
                {
                    var goal = ToUI(w.Pos(selected.destination));
                    Diamond(goal,6,Deep);
                    Diamond(goal,4,Gold);
                }
            }
            if (near && !hideTags)
            {
                // Leave the bodies clickable when nearby workers share a depot.
                foreach (var unit in residents.Values)
                {
                    var ground = ToUI(unit.body.position);
                    var top = ToUI(unit.body.position + Vector3.up*unit.body.localScale.x*2.4f);
                    float half = Mathf.Clamp(210/cam.orthographicSize,12,40);
                    occupied.Add(Rect.MinMaxRect(ground.x-half,top.y,ground.x+half,ground.y));
                }
                Tag(ToUI(w.Pos(Village.Home)+Vector3.up*2.84f),Village.wagon?"Settlement Wagon":"Campsite · Storage",148,Gold);
                foreach (int i in Village.projects)
                {
                    var t = Village.jobs[i];
                    if (t.cancelled) continue;
                    string caption = t.complete ? "Lumber Shed" : "Shed   " + (t.progress*100/Settlement.BuildUnits) + "%";
                    Tag(ToUI(w.Pos(t.cell)+Vector3.up*(t.complete?2.72f:2.16f)),caption,110,t.complete ? Gold : Jade);
                }
            }
            if (!near && !hideTags)
            {
                // Keep every body visible even when four workers share a depot.
                foreach (var worker in residents.Values)
                {
                    var anchor = ToUI(worker.body.position + Vector3.up*worker.body.localScale.x);
                    occupied.Add(new Rect(anchor.x-8,anchor.y-8,16,16));
                }
            }
            int target = -1;
            float distance = float.MaxValue;
            foreach (var p in Village.people)
            {
                var unit = residents[p.Id];
                bool active = p.Id == living.SelectedId;
                Vector3 pos = unit.body.position;
                float size = unit.body.localScale.x;
                Vector2 center = ToUI(pos+Vector3.up*size);
                if (hideTags) unit.label = Rect.zero;
                else if (near)
                {
                    string label = p.bio.name + "  /  " + unit.role + (unit.shownRank > 1 ? "  " + Stage[unit.shownRank] : "");
                    unit.label = Tag(ToUI(pos + Vector3.up*(size*2.5f)),label,Mathf.Max(85,label.Length*7.5f+9),
                        active ? Aqua : Cream,active);
                }
                else
                {
                    unit.label = RolePin(center,unit.dressed,active);
                    if (!living.Placing && unit.label.Contains(pointer)) pick = -1;
                }
                if (!clicked || living.Placing) continue;
                float d = Vector2.Distance(pointer,center);
                if (unit.label.Contains(pointer)) { target = p.Id; distance = -1; }
                else if (d < distance && d < Mathf.Clamp(410f/cam.orthographicSize,15,66))
                { target = p.Id; distance = d; }
            }

            if (world && living.Placing)
            {
                if (ev.type == EventType.Repaint) BlueprintPreview(pick,pointer);
                if (clicked)
                {
                    if (living.PlaceShed(pick)) projectIndex = Village.projects.Count-1;
                    ev.Use();
                }
            }
            else if (clicked && target >= 0) { InspectPerson(target); ev.Use(); }
            else if (world && pick >= 0 && Village.fog[pick] != 0 && ev.type == EventType.Repaint)
            {
                string caption = "";
                var node = Village.Node(pick);
                if (node != null)
                {
                    caption = (node.type == SiteType.Tree ? "Timber" : "Berries") + "   /   " + node.remaining;
                    if (node.owner != 0) caption += "   /   " + Village.Find(node.owner).bio.name;
                }
                else if (Village.sitesByCell.TryGetValue(pick, out int index))
                    caption = w.sites[index].k + (Village.discoveries.Contains(index) ? "   /   Recorded" : "");
                else if (soil && !w.Water(pick)) caption = "Fertility   /   " + w.soil[pick] + " of 100";
                if (caption != "") Tag(pointer-Vector2.up*16,caption,195,Gold);
            }
        }
    }
}
