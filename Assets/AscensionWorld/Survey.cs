using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace Ascension
{
    public partial class Survey : MonoBehaviour
    {
        Basin w;
        Camera cam;
        Material mat;
        Texture2D fog, mini;
        Color32[] seen, pixels, displayed;
        Vector3 focus, scout;
        int cell, map = 1, gold, people, token, relic;
        bool east, soil, all, follow;
        float yaw, travel;
        string message;
        List<int> route = new List<int>();
        Landmark pending, leaving;
        int lastVisible = -1;
        int Sight => relic == 1 ? 18 : 11;
        int Speed => relic == 2 ? 74 : 52;
        const float InitialZoom = 10f;

        void Start()
        {
            cam = new GameObject("Survey camera").AddComponent<Camera>();
            cam.transform.SetParent(transform, false);
            cam.orthographic = true;
            cam.farClipPlane = 430;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Shapes.RGB(0x121f2b);
            cam.allowHDR = false;
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            mat = new Material(Resources.Load<Shader>("Survey"));
            Texture2D Grid(bool linear) => new Texture2D(161,161,TextureFormat.RGBA32,false,linear)
                { wrapMode=TextureWrapMode.Clamp };
            land = Grid(true); fog = Grid(true); mini = Grid(false);
            mini.filterMode = FilterMode.Point;
            mat.SetTexture("_FogMap", fog);
            mat.SetTexture("_Land", land);
            surface = new Color32[161*161];
            seen = new Color32[surface.Length];
            displayed = new Color32[surface.Length];
            pixels = new Color32[surface.Length];
            PrepareModels();
            if (TryGetComponent(out living)) BeginSettlement();
            else LoadMap();
        }

        void LoadMap()
        {
            w = JsonUtility.FromJson<Basin>(Resources.Load<TextAsset>("AOAMap" + map).text);
            w.Prepare();
            cell = w.StartCell(east);
            focus = scout = w.Pos(cell);
            route.Clear();
            yaw = travel = 0;
            cam.orthographicSize = InitialZoom;
            gold = people = token = relic = 0;
            pending = leaving = null;
            all = soil = false;
            follow = true;
            SelectScout();
            figure.rotation = Quaternion.Euler(0, east ? -126 : 148, 0);
            lastVisible = -1;
            Array.Clear(seen, 0, seen.Length);
            message = "Right-click a clearing near the mist to explore.";
            Build();
            Reveal(true);
            CameraPose();
            Pose();
        }

        void Shade(int i)
        {
            byte value = all ? (byte)255 : seen[i].r;
            displayed[i] = new Color32(value,0,0,255);
            int t = w.tiles[i];
            int rgb = t==4 ? 0x378da5 : t==5 ? 0xffdda0 : t==1 ? 0x355936 : t==0 ? 0xb1bb65 : 0x82776a;
            Color c = value == 0 ? Shapes.RGB(0x12202e) : Shapes.RGB(rgb) * (value<255 ? .63f : 1);
            c.a=1;
            pixels[i] = c;
        }

        void Reveal(bool full = false)
        {
            int x = cell%w.n, z = cell/w.n;
            int radius = Sight;
            int old = lastVisible < 0 ? cell : lastVisible;
            int x0 = full ? 0 : Mathf.Max(0, Mathf.Min(x,old%w.n)-radius);
            int z0 = full ? 0 : Mathf.Max(0, Mathf.Min(z,old/w.n)-radius);
            int x1 = full ? w.n-1 : Mathf.Min(w.n-1, Mathf.Max(x,old%w.n)+radius);
            int z1 = full ? w.n-1 : Mathf.Min(w.n-1, Mathf.Max(z,old/w.n)+radius);
            for(int j=z0;j<=z1;j++)
            for(int i=x0;i<=x1;i++)
            {
                int id = w.ID(i,j);
                bool now = (i-x)*(i-x)+(j-z)*(j-z)<radius*radius;
                seen[id].r = (byte)(now ? 255 : seen[id].r>0 ? 139 : 0);
                Shade(id);
            }
            lastVisible = cell;
            foreach(var site in w.sites)
            {
                if (!all && seen[w.Site(site)].r==0) continue;
                displayed[w.Site(site)].b=220;
            }
            fog.SetPixels32(displayed);
            fog.Apply(false);
            mini.SetPixels32(pixels);
            mini.Apply(false);
        }

        bool Near(Landmark a) => (w.Pos(w.Site(a))-w.Pos(cell)).sqrMagnitude < 2.1f*2.1f;
        void Inspect()
        {
            if (leaving != null && !Near(leaving)) leaving = null;
            foreach (var a in w.sites)
            {
                if (a.used || a == leaving || !Near(a)) continue;
                pending = a;
                route.Clear();
                travel = 0;
                message = Explain(a);
                return;
            }
        }

        string Explain(Landmark a)
        {
            switch(a.k)
            {
                case "Refugees": return "A family by the fire offers to join your expedition.";
                case "Chest": return "Choose one reward. The key opens a crypt.";
                case "Crypt": return relic!=0 ? "You already carry a relic." :
                    token==0 ? "The guardian requires a key from a chest." : "Spend one key for a relic this expedition.";
                case "Ruins": return "Survey the surrounding 19 tiles or recover the gold.";
                case "Fish": return "Silver shoal   /   Potential catch 1.5× normal";
                case "Island": return "Crownmere   /   Dry ground between the two bridges";
                default: return "Record this discovery in the expedition log.";
            }
        }

        // Only the currently offered choices may change expedition counters.
        void Choose(int option)
        {
            var a = pending;
            if (a == null || a.used || option<0 || option>1) return;
            string result;
            switch(a.k)
            {
                case "Chest":
                    if (option==0) { gold+=50; result="Recovered 50 gold."; }
                    else { token++; result="Key acquired. Seek a crypt."; }
                    break;
                case "Refugees":
                    people+=3;
                    result="Three people joined the expedition.";
                    break;
                case "Ruins":
                    if(option==1) { gold+=35; result="Recovered 35 gold."; }
                    else
                    {
                        for(int j=0;j<seen.Length;j++)
                        {
                            int x=j%w.n-a.x,z=j/w.n-a.z;
                            if(x*x+z*z<19*19 && seen[j].r==0) seen[j].r=139;
                        }
                        Reveal(true);
                        result="The beacon revealed the valley.";
                    }
                    break;
                case "Crypt":
                    if (token<=0 || relic!=0) return;
                    token--;
                    relic=option+1;
                    result=option==0 ? "Far sight   /   Vision raised to 18 tiles." : "Swift step   /   Travel speed increased by 42%.";
                    Reveal(true);
                    break;
                default: result=a.k+" recorded."; break;
            }
            a.used=true;
            pending=null;
            route.Clear();
            message=result;
        }

        void ToggleReveal()
        {
            all=!all;
            if (!all)
            {
                route.Clear();
                travel=0;
                scout=w.Pos(cell);
            }
            Reveal(true);
            if (pending==null) message=all ? "QA reveal active. Restart for a blind survey." : "Fog restored. Restart to clear explored ground.";
        }

        bool MoveTo(int target)
        {
            if (living) return false;
            if(target<0 || target>=seen.Length || (!all && seen[target].r==0))
            {
                if (pending==null) message="Choose a point inside the explored frontier.";
                return false;
            }
            var path=w.Route(cell,target,all?null:seen);
            if(path==null)
            {
                if (pending==null) message="No known route. Try a nearer clearing or bridge.";
                return false;
            }
            if (pending!=null && path.Count>0) leaving=pending;
            pending=null;
            route=path;
            travel=0;
            follow=true;
            message=path.Count==0 ? "Holding position." : "Travelling";
            if(path.Count==0) { scout=w.Pos(cell); leaving=null; Inspect(); }
            return true;
        }

        void Advance(float dt)
        {
            float budget=dt*Speed;
            while(route.Count>0 && budget>0)
            {
                int next=route[0];
                Vector3 a=w.Pos(cell), b=w.Pos(next);
                var bearing=b-a; bearing.y=0;
                figure.rotation=Quaternion.Slerp(figure.rotation,Quaternion.LookRotation(bearing),dt*14);
                float remaining=w.cost[next]*(1-travel);
                if (budget<remaining)
                {
                    travel+=budget/w.cost[next];
                    scout=Vector3.Lerp(a,b,travel);
                    break;
                }
                budget-=remaining;
                travel=0;
                cell=next;
                route.RemoveAt(0);
                scout=b;
                Reveal();
                if(route.Count==0) message=w.tiles[cell]==5 ? "On the crossing. Choose your next route." : "Reached the clearing. Choose your next route.";
                Inspect();
            }
        }

        void CameraPose()
        {
            focus.x=Mathf.Clamp(focus.x,0,160);
            focus.z=Mathf.Clamp(focus.z,0,160);
            mat.SetFloat("_SoilToggle",soil?1:0);
            mat.SetVector("_Scout",new Vector4(scout.x,scout.z,Mathf.Clamp(cam.orthographicSize*.085f,1,2.1f),0));
            float tilt=Mathf.Lerp(45,85,Mathf.InverseLerp(5,65,cam.orthographicSize));
            cam.transform.rotation=Quaternion.Euler(tilt,yaw,0);
            cam.transform.position=focus-cam.transform.forward*195;
        }

        int Pick(Vector2 point)
        {
            Ray ray=cam.ScreenPointToRay(point);
            var hit=ray.GetPoint(-ray.origin.y/ray.direction.y);
            for(int j=0;j<3;j++) hit=ray.GetPoint((w.Pos(w.At(hit)).y-ray.origin.y)/ray.direction.y);
            if (hit.x<0 || hit.z<0 || hit.x>160 || hit.z>160) return -1;
            return w.At(hit);
        }

        void Update()
        {
            if(w==null) return;
            if (living) { UpdateSettlement(); return; }
            var k=Keyboard.current;
            var m=Mouse.current;
            float dt=Time.deltaTime;
            if(k!=null)
            {
                if(k.fKey.wasPressedThisFrame) soil=!soil;
                if(k.spaceKey.wasPressedThisFrame) { focus=scout; follow=true; }
                yaw+=(k.eKey.isPressed?1:k.qKey.isPressed?-1:0)*dt*75;
                var axis=V((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                if(axis.sqrMagnitude>0)
                {
                    follow=false;
                    focus+=Quaternion.Euler(0,yaw,0)*axis.normalized*(dt*cam.orthographicSize*1.6f);
                }
            }
            if (m!=null)
            {
                float scroll=Mathf.Clamp(m.scroll.ReadValue().y,-1,1);
                cam.orthographicSize=Mathf.Clamp(cam.orthographicSize*Mathf.Pow(.86f,scroll),5,103);
                if (m.rightButton.wasPressedThisFrame)
                {
                    Vector2 pt=m.position.ReadValue();
                    if(!OverHud(pt)) MoveTo(Pick(pt));
                }
            }
            Advance(dt);
            if(follow) focus=Vector3.Lerp(focus,scout,1-Mathf.Exp(-dt*7));
            CameraPose();
            Pose();
        }
        void OnDestroy()
        {
            foreach(var mesh in owned) if(mesh) Destroy(mesh);
            if(mat) Destroy(mat);
            if(fog) Destroy(fog);
            if(land) Destroy(land);
            if(mini) Destroy(mini);
        }
    }
}
