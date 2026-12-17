#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ascension.Settlers
{
    // Explicit internal build smoke test. A normal launch has no QA actions.
    static class PlayerVerification
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(),"-verifySettlement") < 0) return;
            Application.runInBackground = true;
            var controller = UnityEngine.Object.FindAnyObjectByType<LivingSettlement>();
            if (!controller) { Fail("Missing scene controller"); return; }
            controller.StartCoroutine(Check(controller));
        }

        static void Fail(string reason)
        {
            Debug.LogError("M1B FAIL  " + reason);
            Application.Quit(1);
        }

        static IEnumerator Check(LivingSettlement controller)
        {
            yield return null;
            var s = controller.Game;
            if (s == null || s.people.Count != 5 || s.stores.Count != 1 || !s.people.TrueForAll(p => p.Role == Job.Idle))
            { Fail("Unexpected opening"); yield break; }
            Debug.Log($"M1B START  Unity {Application.unityVersion}, {Screen.width} x {Screen.height}, " +
                $"{SystemInfo.graphicsDeviceName}, five idle founders");
            var roles = new[] { Job.Lumber, Job.Lumber, Job.Harvester, Job.Builder, Job.Scout };
            foreach (var p in s.people)
            {
                controller.Select(p.Id);
                if (!controller.Assign(roles[p.Id-1])) { Fail("Assignment"); yield break; }
            }
            controller.Select(1);
            controller.TogglePlacement();
            if (!controller.PlaceShed(s.Map.ID(14,81))) { Fail("Placement"); yield break; }
            controller.SetRate(4);
            int initial = s.discovered;
            var times = new List<float>();
            int responses = 0;
            float deadline = Time.realtimeSinceStartup + 120;
            string screenshot = Path.GetFullPath(Path.Combine(Application.dataPath,"..",
                "Player-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+".png"));
            bool attempted = false, captured = false;
            while (s.clock < 100)
            {
                if (s.choices.Count > 0)
                {
                    var c = s.choices[0];
                    if (!s.Resolve(c.site,c.kind is "Ruins" or "Refugees" ? 1 : 0)) { Fail("Discovery"); yield break; }
                    responses++;
                }
                if (Time.realtimeSinceStartup > deadline) { Fail("Timeout"); yield break; }
                if (s.clock > 5) times.Add(Time.unscaledDeltaTime*1000);
                if (!attempted && s.completedProjects == 1 && s.Find(1).store > 0 && s.Find(1).load > 0)
                {
                    attempted = true;
                    try { captured = controller.GetComponent<Survey>().CapturePlayerFrame(screenshot); }
                    catch (Exception error) { Debug.LogException(error); }
                }
                yield return null;
            }
            controller.SetRate(0);
            bool valid = false;
            try
            {
                s.Validate();
                var copy = Settlement.Restore(s.Map,s.Snapshot());
                valid = copy.wood == s.wood && copy.food == s.food && copy.ticks == s.ticks &&
                    s.people.TrueForAll(p => p.bio.xp > 0) && s.food > 0 && s.completedProjects == 1 &&
                    s.spentWood == 24 && s.wood > 0 && s.discovered > initial && responses > 0;
            }
            catch (Exception error) { Debug.LogException(error); }
            if (!valid || times.Count == 0) { Fail("Stock, career or snapshot"); yield break; }
            times.Sort();
            Debug.Log($"M1B GAMEPLAY PASS  {s.clock:F1}s at 4x, {s.woodDelivered} wood delivered, {s.wood} free, {s.food} food, " +
                $"{s.completedProjects} shed, {s.discovered-initial} new tiles, {responses} decisions, snapshot restored");
            Debug.Log($"M1B PLAYER LOOP  {times.Count} samples after 5 simulation seconds, " +
                $"median {times[times.Count/2]:F2} ms, p95 {times[(int)Math.Ceiling(times.Count*.95)-1]:F2} ms");
            if (!captured) { Fail("No verifiable camera frame"); yield break; }
            Debug.Log("M1B RENDER PASS  " + Path.GetFileName(screenshot));
            Application.Quit(0);
        }
    }
}

namespace Ascension
{
    public partial class Survey
    {
        // A hidden window may lack a swap chain. Render the same camera to
        // a private target. The Game view replay tests the HUD separately.
        internal bool CapturePlayerFrame(string path)
        {
            var buffer = RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
            var frame = new Texture2D(buffer.width,buffer.height,TextureFormat.RGB24,false);
            var prior = RenderTexture.active;
            try
            {
                LateUpdate();
                var request = new UniversalRenderPipeline.SingleCameraRequest { destination = buffer };
                RenderPipeline.SubmitRenderRequest(cam, request);
                RenderTexture.active = buffer;
                frame.ReadPixels(new Rect(0,0,buffer.width,buffer.height),0,0);
                frame.Apply();
                var palette = new HashSet<Color32>();
                for (int y = 0; y < frame.height; y += 16)
                for (int x = 0; x < frame.width; x += 16)
                    palette.Add(frame.GetPixel(x,y));
                if (palette.Count < 64) return false;
                File.WriteAllBytes(path,frame.EncodeToPNG());
                // This known, still-standing patch was invisible in the first
                // stripped Windows player even though the meadow rendered.
                var wood = cam.WorldToScreenPoint(w.Pos(w.ID(13,76)) + Vector3.up);
                int foliage = 0;
                for (int z = -9; z <= 9; z++)
                for (int x = -9; x <= 9; x++)
                {
                    float step = frame.height / 168f;
                    var c = frame.GetPixel((int)(wood.x + step*x), (int)(wood.y + step*z));
                    if (c.g > .12f && c.g > c.r*1.14f && c.g > c.b*1.15f) foliage++;
                }
                Debug.Log($"M1B FOREST  {foliage}/361 canopy samples near 13,76");
                return foliage >= 20;
            }
            finally
            {
                RenderTexture.active = prior;
                RenderTexture.ReleaseTemporary(buffer);
                Destroy(frame);
            }
        }
    }
}
#endif
