using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ascension
{
    public partial class Survey
    {
        // M1B reuses the existing Crownmere renderer, camera and landmarks.
        // Nothing in the simulation depends on these temporary views.
        sealed class PersonView
        {
            public Transform body, feet;
            public string role;
            public Rect label;
        }

        readonly Dictionary<int, PersonView> residents = new Dictionary<int, PersonView>();
        readonly Dictionary<int, (int kind, int slot, Matrix4x4 original)> forest =
            new Dictionary<int, (int, int, Matrix4x4)>();
        LivingSettlement living;
        Settlement Village => living.Game;
        Mesh campBatch;
        int appliedTerrain = -1, appliedFog = -1;

        void BeginSettlement()
        {
            map = 12;
            w = JsonUtility.FromJson<Basin>(Resources.Load<TextAsset>("AOAMap12").text);
            w.Prepare();
            SelectScout();
            // Use the five founding IDs as the entire population of visible units.
            // Never leave a survey pawn, active or inactive, in the settlement.
            Destroy(originalScout.gameObject);
            Destroy(originalLegs.gameObject);
            halo.name = "Selected settler";
            Build();
            campBatch = MakeMesh("Settlement and berry sites");
            living.Replaced += ResetView;
            living.Changed += RoleLabel;
            living.Begin(w);
        }

        void RoleLabel(int id, Job role)
        {
            if (residents.TryGetValue(id, out var view)) view.role = role.ToString();
        }

        void ResetView()
        {
            foreach (var p in Village.people)
            {
                if (!residents.TryGetValue(p.Id, out var view))
                {
                    view = new PersonView
                    {
                        body = p.Id == 1 ? herald : Instantiate(herald, transform),
                        feet = p.Id == 1 ? heraldLegs : Instantiate(heraldLegs, transform)
                    };
                    residents.Add(p.Id, view);
                }
                view.body.name = "Settler " + p.Id;
                view.feet.name = "Feet " + p.Id;
                view.body.rotation = view.feet.rotation = Quaternion.Euler(0, 148, 0);
                RoleLabel(p.Id, p.Role);
            }
            yaw = 0;
            all = follow = soil = false;
            cam.orthographicSize = 9f;
            FocusHome();
            appliedFog = appliedTerrain = -1;
            ResetPanels();
            RenderSettlement();
        }

        void TrackTree(int i, int kind, int slot)
        {
            forest[i] = (kind, slot, groups[kind][slot/512].matrices[slot%512]);
        }

        void RefreshVillage()
        {
            foreach (var pair in forest)
            {
                var slot = pair.Value;
                bool felled = Village.Felled(pair.Key);
                groups[slot.kind][slot.slot/512].matrices[slot.slot%512] = felled
                    ? Matrix4x4.Translate(Vector3.down * 1000) : slot.original;
            }
            void Existing(string kind, int id)
            {
                int x = Village.X(id), z = Village.Z(id);
                draw.anchor = new Vector2(x,z);
                BuildSite(new Landmark { k = kind, x = x, z = z });
            }
            foreach (var landmark in w.sites)
                if (landmark.k == "Berries" && Village.Node(w.Site(landmark))?.complete != true)
                    Existing("Berries", w.Site(landmark));
            Existing("Refugees", Village.Home);
            foreach (int index in Village.projects)
            {
                var t = Village.jobs[index];
                if (t.cancelled) continue;
                if (t.complete) Existing("Chest", t.cell);
                draw.anchor = new Vector2(Village.X(t.cell),Village.Z(t.cell));
                Flag(w.Pos(t.cell), 1.8f);
            }
            draw.anchor = new Vector2(-1,-1);
            draw.Apply(campBatch);
            appliedTerrain = Village.visualRevision;
        }

        void VillageFog(bool force)
        {
            for (int i = 0; i < seen.Length; i++)
            {
                if (!force && seen[i].r == Village.fog[i]) continue;
                seen[i].r = Village.fog[i];
                Shade(i);
                if (Village.Felled(i) && seen[i].r > 0)
                    pixels[i] = Shapes.RGB(0xb1bb65) * (seen[i].r == 255 ? 1f : .63f);
            }
            foreach (var landmark in w.sites)
            {
                int id = w.Site(landmark);
                if (seen[id].r > 0 && Village.Node(id)?.complete != true) displayed[id].b = 220;
            }
            fog.SetPixels32(displayed);
            fog.Apply(false);
            mini.SetPixels32(pixels);
            mini.Apply(false);
            appliedFog = Village.fogRevision;
        }

        void RenderSettlement()
        {
            bool changed = appliedTerrain != Village.visualRevision;
            if (changed) RefreshVillage();
            if (changed || appliedFog != Village.fogRevision) VillageFog(changed);
            float size = Mathf.Clamp(cam.orthographicSize*.085f,1,2.1f);
            foreach (var p in Village.people)
            {
                var unit = residents[p.Id];
                var point = w.Pos(p.cell);
                if (p.Next >= 0)
                {
                    var end = w.Pos(p.Next);
                    var delta = end - point;
                    delta.y = 0;
                    unit.body.rotation = unit.feet.rotation = Quaternion.LookRotation(delta);
                    point = Vector3.Lerp(point, end, p.fraction);
                }
                unit.body.position = unit.feet.position = point;
                unit.body.localScale = unit.feet.localScale = Vector3.one * size;
                if (p.Id == living.SelectedId) scout = point;
            }
            halo.position = scout + Vector3.up * .035f;
            halo.localScale = Vector3.one * Mathf.Max(size,cam.orthographicSize * .039f);
            if (follow) focus = Vector3.Lerp(focus,scout,1-Mathf.Exp(-Time.unscaledDeltaTime*9));
            CameraPose();
        }

        void FocusHome()
        {
            follow = false;
            focus = w.Pos(Village.Home) + V(-1.55f,0,-1.5f);
        }

        void FollowSelected()
        {
            focus = residents[living.SelectedId].body.position;
            follow = true;
        }

        void UpdateSettlement()
        {
            var k = Keyboard.current;
            var mouse = Mouse.current;
            float dt = Time.unscaledDeltaTime;
            if (k != null)
            {
                if (k.fKey.wasPressedThisFrame) soil = !soil;
                if (k.spaceKey.wasPressedThisFrame) FollowSelected();
                if (k.homeKey.wasPressedThisFrame) FocusHome();
                if (k.escapeKey.wasPressedThisFrame) CancelPanel();
                if (k.pKey.wasPressedThisFrame) living.SetRate(living.Rate == 0 ? 1 : 0);
                yaw += (k.eKey.isPressed ? 1 : k.qKey.isPressed ? -1 : 0) * dt * 75;
                var pan = V((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,
                    (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                if (pan.sqrMagnitude > 0)
                {
                    follow = false;
                    focus += Quaternion.Euler(0,yaw,0)*pan.normalized*(dt*cam.orthographicSize*1.6f);
                }
            }
            if (mouse != null)
            {
                float wheel = Mathf.Clamp(mouse.scroll.ReadValue().y,-1,1);
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize*Mathf.Pow(.86f,wheel),5,103);
            }
            living.Advance(dt);
            RenderSettlement();
        }

        void SettlementMarkers(Rect bounds)
        {
            Vector2 Point(Vector3 p) => bounds.position + new Vector2(p.x,160-p.z)*(bounds.width/160);
            foreach (var s in Village.stores)
                if (s.active) Diamond(Point(w.Pos(s.cell)),4,Gold);
            foreach (var view in residents.Values)
                Diamond(Point(view.body.position),2,Cream);
            Diamond(Point(scout),4,Deep);
            Diamond(Point(scout),3,Aqua);
        }
    }
}
