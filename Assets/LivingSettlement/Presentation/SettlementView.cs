using System.Collections.Generic;
using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ascension
{
    public partial class Survey
    {
        // M1B reuses the existing Crownmere renderer, camera and landmarks.
        // The actor and transform registry stay keyed by persistent person ID.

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
            // Use the named resident records as the only sources of unit bodies.
            // Never leave a survey pawn, active or inactive, in the settlement.
            Destroy(originalScout.gameObject);
            Destroy(originalLegs.gameObject);
            Destroy(herald.gameObject);
            Destroy(heraldLegs.gameObject);
            halo.name = "Selected settler";
            Build();
            // A job change or the first completed shed must not trigger a disk
            // read for a new body or building during the simulation tick.
            foreach(string job in Wardrobe)
                Workshop.WorkshopLibrary.Prepare(new Workshop.Costume(job).asset);
            Workshop.CrownYard.Prepare();
            Workshop.Sunlight.SetTerrain(w,fog);
            campBatch = MakeMesh("Settlement and berry sites");
            living.BeforeStep += RememberPositions;
            living.Replaced += ResetView;
            living.Changed += RoleLabel;
            living.Begin(w);
        }

        internal void DisposeHud() { DisposePortraits();ClearReportViews();hud?.Dispose();hud=null; }

        void RoleLabel(int id, Job role)
        {
            if (residents.TryGetValue(id, out var view)) FitRole(Village.Find(id),view);
        }

        void ResetView()
        {
            ClearYards();
            if(SwitchFieldView())return;
            foreach(int id in new List<int>(residents.Keys))
            {
                if (Village.Find(id) is { bio: { dead: false } }) continue;
                var body=residents[id].body.gameObject;
                body.SetActive(false);
                Destroy(body);
                residents.Remove(id);
            }
            foreach (var p in Village.people)
            {
                if (!p.bio.dead) PrepareResident(p);
            }
            hidePanels = hideTags = false;
            yaw = 0;
            all = follow = soil = false;
            cam.orthographicSize = 9f;
            FocusHome();
            RestoreTownCamera();
            appliedFog = appliedTerrain = -1;
            ResetPanels();
            RenderSettlement();
        }

        PersonView PrepareResident(Person p)
        {
            if (!residents.TryGetValue(p.Id, out var view))
            {
                view = new PersonView { body = Workshop.WorkshopLibrary.Child(transform,"Settler " + p.Id) };
                residents.Add(p.Id, view);
            }
            view.body.rotation = Quaternion.Euler(0, 151+6*p.Id, 0);
            view.previousTick = -1;
            view.phase = 0;
            view.positioned = false;
            view.paid = p.lastPaid;
            view.receiving = -1;
            view.actor?.Restart();
            FitRole(p,view);
            return view;
        }

        void TrackTree(int i, int kind, int slot)
        {
            forest[i] = (kind, slot, groups[kind][slot/512].matrices[slot%512]);
        }

        byte[] fullCanopy;
        float ResourceScale(int cell)
        {
            var t=Village.Node(cell);
            if(t==null)return 1;
            if(t.complete)return 0;
            float fill=Mathf.Clamp01((float)t.remaining/Village.InitialYield(t.type,cell));
            return .66f+.34f*fill;
        }

        Matrix4x4 StandingTree(int cell,Matrix4x4 original)
        {
            float amount=ResourceScale(cell);
            return amount<=0?buried:amount>=1?original:original*Matrix4x4.Scale(Vector3.one*amount);
        }

        void RefreshVillage()
        {
            if(fullCanopy==null)
            {
                fullCanopy=new byte[surface.Length];
                for(int i=0;i<surface.Length;i++)fullCanopy[i]=surface[i].a;
            }
            for(int i=0;i<surface.Length;i++)surface[i].a=fullCanopy[i];
            foreach (var pair in forest)
            {
                var slot = pair.Value;
                int cell=pair.Key;
                groups[slot.kind][slot.slot/512].matrices[slot.slot%512]=StandingTree(cell,slot.original);
                if(!Village.Felled(cell))continue;
                surface[cell].a=0;
                if(cell%w.n<w.n-1 && surface[cell+1].a==99)surface[cell+1].a=0;
                if(cell>=w.n && surface[cell-w.n].a==65)surface[cell-w.n].a=0;
            }
            land.SetPixels32(surface);
            land.Apply(false);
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
            foreach(int cell in Village.fruitCells)
                if(seen[cell].r>0 && Village.Node(cell)?.complete==false)displayed[cell].b=220;
            fog.SetPixels32(displayed);
            fog.Apply(false);
            mini.SetPixels32(pixels);
            mini.Apply(false);
            appliedFog = Village.fogRevision;
        }

        void RenderSettlement()
        {
            if(Field!=null){RenderCompanies();return;}
            bool changed = appliedTerrain != Village.visualRevision;
            if (changed) RefreshVillage();
            RenderBuildings();
            if (changed || appliedFog != Village.fogRevision) VillageFog(changed);
            float size = Mathf.Clamp(cam.orthographicSize*.085f,1,2.1f);
            foreach (var p in Village.people)
            {
                if (p.bio.dead) continue;
                if (!residents.TryGetValue(p.Id,out var unit)) unit=PrepareResident(p);
                PoseResident(unit,p,size);
                if (p.Id == living.SelectedId) scout = unit.body.position;
            }
            bool showRing = !hidePanels && HasPerson;
            if (halo.gameObject.activeSelf != showRing) halo.gameObject.SetActive(showRing);
            if (!HasPerson) follow = false;
            halo.position = scout + Vector3.up * .035f;
            halo.localScale = Vector3.one * Mathf.Max(size,cam.orthographicSize * .039f);
            if (follow && !ReportActive && Village.NextReport==null && Time.frameCount!=reportFrame) focus = Vector3.Lerp(focus,scout,1-Mathf.Exp(-Time.unscaledDeltaTime*9));
            CameraPose();
            if (cam.orthographicSize < 5)
            {
                float close = Mathf.InverseLerp(5,1.8f,cam.orthographicSize);
                cam.transform.rotation = Quaternion.Euler(Mathf.Lerp(45,23,close),yaw,0);
                cam.transform.position = focus+Vector3.up*(.76f*close)-cam.transform.forward*195;
            }
#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
            // An off-screen trial renders after the normal camera pass, when
            // Unity has already released the frame's immediate mesh requests.
            if(manualScenery){pendingChange|=changed;return;}
#endif
            PaintClearing(changed);
            NearWoodland(changed);
        }

        void FocusHome()
        {
            follow = false;
            if(Field!=null){focus=w.Pos(Field.Own.Home);return;}
            focus = w.Pos(Village.Home) + V(-1.55f,0,-1.5f);
        }

        void FollowSelected()
        {
            if (!residents.TryGetValue(living.SelectedId,out var person))return;
            focus = person.body.position;
            follow = true;
        }

        void UpdateSettlement()
        {
#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
            if(recording)return;
#endif
            if(Field==null){SyncReports();SyncPromotion();}
            bool reading=ReportActive || sheet==Sheet.Promotion;
            var k = Keyboard.current;
            var mouse = Mouse.current;
            float dt = Time.unscaledDeltaTime;
            living.Review?.Frame(Application.isFocused,living.Rate,dt);
            bool activating = hud!=null && hud.focus!="";
            living.PruneSelection();
            var current=Field;
            bool handled = HudInput(k, mouse);
            if(current!=Field)
            {
                RenderSettlement();
                DrawSettlement();
                return;
            }
            bool captured=reading || Field!=null && Modal || ReportActive || sheet==Sheet.Promotion || reportFrame==Time.frameCount;
            if (!captured && k != null)
            {
                if (k.f8Key.wasPressedThisFrame) living.ExportReview();
                if (Field==null && !Modal && k.fKey.wasPressedThisFrame) soil = !soil;
                if (k.lKey.wasPressedThisFrame)
                {
                    hideTags = !hideTags;
                    living.Review?.Once(Village,hideTags?"Labels hidden":"Labels shown");
                }
                if (k.f2Key.wasPressedThisFrame)
                {
                    hidePanels = !hidePanels;
                    if (hidePanels)
                    {
                        OpenSheet(Sheet.Closed);
                        hud?.Hide();
                    }
                    halo.gameObject.SetActive(!hidePanels && HasPerson);
                }
                if (!Modal && !activating && k.spaceKey.wasPressedThisFrame) FollowSelected();
                if (!Modal && k.homeKey.wasPressedThisFrame) FocusHome();

                if (k.pKey.wasPressedThisFrame) PauseGame();
                if (!Modal) yaw += (k.eKey.isPressed ? 1 : k.qKey.isPressed ? -1 : 0) * dt * 75;
                bool navigate=!HasPerson || k.altKey.isPressed;
                var pan = V((k.dKey.isPressed?1:0)-(k.aKey.isPressed && navigate?1:0),0,
                    (k.wKey.isPressed?1:0)-(k.sKey.isPressed && navigate?1:0));
                if (!Modal && pan.sqrMagnitude > 0)
                {
                    follow = false;
                    focus += Quaternion.Euler(0,yaw,0)*pan.normalized*(dt*cam.orthographicSize*1.6f);
                }
            }
            if (!captured && mouse != null && !handled && !Modal)
            {
                float wheel = Mathf.Clamp(mouse.scroll.ReadValue().y,-1,1);
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize*Mathf.Pow(.86f,wheel),1.8f,103);
            }
            if(living.SharedClock || !captured)living.Advance(dt);
            RenderSettlement();
            DrawSettlement();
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
