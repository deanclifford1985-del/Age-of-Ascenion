using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ascension
{
    // Models and terrain share one vertex-colour material. Alpha zero identifies ground.
    internal class Shapes
    {
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color32> colors = new List<Color32>();
        readonly List<Vector2> anchors = new List<Vector2>();
        readonly List<int> faces = new List<int>();
        public Vector2 anchor = new Vector2(-1, -1);
        public static Color RGB(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
        public static Color Tint(int rgb, float amount)
        {
            var c = RGB(rgb) * amount;
            c.a = 1;
            return c;
        }
        public int Point(Vector3 p, Color c)
        {
            int i = vertices.Count;
            vertices.Add(p);
            colors.Add(c);
            anchors.Add(anchor);
            return i;
        }
        public void Face(int a, int b, int c) { faces.Add(a); faces.Add(b); faces.Add(c); }
        public void Tri(Vector3 a, Vector3 b, Vector3 c, Color tint)
        {
            int i = Point(a, tint);
            Point(b, tint);
            Point(c, tint);
            Face(i, i + 1, i + 2);
        }
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color tint)
        {
            int i = Point(a, tint);
            Point(b, tint); Point(c, tint); Point(d, tint);
            Face(i, i + 1, i + 2);
            Face(i, i + 2, i + 3);
        }
        public void Box(Vector3 p, float x, float y, float z, int rgb)
        {
            var a = p - new Vector3(x, 0, z) * .5f;
            var b = a + Vector3.right * x;
            var c = b + Vector3.forward * z;
            var d = a + Vector3.forward * z;
            var up = Vector3.up * y;
            Quad(a, b, b + up, a + up, Tint(rgb, .94f));
            Quad(c, d, d + up, c + up, Tint(rgb, .78f));
            Quad(a, d, d + up, a + up, Tint(rgb, 1.02f));
            Quad(b, c, c + up, b + up, Tint(rgb, .72f));
            Quad(a + up, b + up, c + up, d + up, Tint(rgb, 1.13f));
            Quad(a, b, c, d, Tint(rgb, .58f));
        }

        // A tapered, optionally leaning or scalloped profile, lit from the upper left.
        public void Cone(Vector3 p, float r, float h, int rgb, int sides = 7,
                         float taper = 0, float depth = 1, float lean = 0, float fringe = 0)
        {
            var top = p + new Vector3(lean, h, 0);
            for (int j = 0; j < sides; j++)
            {
                float a = 2 * Mathf.PI * j / sides, b = 2 * Mathf.PI * (j + 1) / sides;
                Vector3 u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a) * depth) * r;
                Vector3 v = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b) * depth) * r;
                var l = p + u;
                var q = p + v;
                var m = top + u * taper;
                var n = top + v * taper;
                float light = .89f - .18f * Mathf.Cos(a + 1.03f) - .09f * Mathf.Sin(b);
                if (fringe > 0)
                {
                    var tip = p + (u + v) * .63f - Vector3.up * fringe;
                    Tri(l, tip, m, Tint(rgb, light));
                    Tri(tip, q, n, Tint(rgb, light * .90f));
                    Tri(m, n, tip, Tint(rgb, light * 1.08f));
                }
                else if (taper > 0) Quad(l, q, n, m, Tint(rgb, light));
                else Tri(l, q, m, Tint(rgb, light));
                if (taper > 0) Tri(top, m, n, Tint(rgb, 1.14f));
            }
        }

        public void Ring(Vector3 p, float r, float width, int rgb, int count = 36)
        {
            for (int j = 0; j < count; j++)
            {
                var a = Quaternion.Euler(0, j * 360f / count, 0) * Vector3.right;
                var b = Quaternion.Euler(0, (j + 1) * 360f / count, 0) * Vector3.right;
                Quad(p + a * r, p + b * r, p + b * (r - width), p + a * (r - width), RGB(rgb));
            }
        }
        public void Apply(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = vertices.Count >= 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(vertices); mesh.SetColors(colors); mesh.SetUVs(0, anchors);
            mesh.SetTriangles(faces, 0);
            vertices.Clear(); colors.Clear(); anchors.Clear(); faces.Clear();
        }
    }

    public partial class Survey
    {
        readonly Shapes draw = new Shapes();
        readonly List<Mesh> owned = new List<Mesh>();
        readonly List<Mesh> ground = new List<Mesh>();
        readonly List<Batch>[] groups = new List<Batch>[13];
        readonly Mesh[] models = new Mesh[13];
        readonly int[] counts = new int[13];
        Mesh sitesMesh;
        Texture2D land;
        Transform figure, legs, halo;
        RenderParams renderParams;
        Color32[] surface;
        class Batch { public Matrix4x4[] matrices = new Matrix4x4[512]; }

        Mesh MakeMesh(string label, bool attach = true)
        {
            var mesh = new Mesh {name = label};
            owned.Add(mesh);
            if (attach)
            {
                var part = new GameObject(label);
                part.transform.SetParent(transform, false);
                part.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = part.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            return mesh;
        }

        void PrepareModels()
        {
            mat.enableInstancing = true;
            renderParams = new RenderParams(mat) { shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
            for (int i = 0; i < models.Length; i++)
            {
                groups[i] = new List<Batch>();
                models[i] = MakeMesh("Grove " + i, false);
                if(i>=9)
                {
                    if(i<=10)
                    {
                        draw.Cone(V(0,-.19f,0),.14f,1.34f,0x563728,6,.57f);
                        if(i==9)
                            for(int j=0;j<4;j++)
                                draw.Cone(V(0,.49f+j*.48f,0),.88f-j*.145f,1.15f,0x26442b+j*0x191909,9,.035f,1,.045f,.31f);
                        else for(int j=0;j<4;j++)
                        {
                            var p=V(.44f*Mathf.Cos(2*j),.68f+j*.21f,.41f*Mathf.Sin(2*j));
                            draw.Cone(p,.34f,.48f,0x374a32,7,1.82f);
                            draw.Cone(p+Vector3.up*.47f,.63f,.57f,0x617737+j*0x0b0703,7,.42f,1,.14f);
                        }
                    }
                    else
                    {
                        float h=i==11?1.23f:2.28f;
                        draw.Cone(V(0,-.3f,0),.94f,h,0x4d5861,5,.64f,.85f,.32f);
                        draw.Cone(V(.32f,h-.30f,0),.60f,.34f,0x89918c,5,.76f,.85f,-.14f);
                        draw.Cone(V(-.4f,-.26f,.28f),.53f,h*.73f,0x636769,6,.52f,.72f,-.28f);
                    }
                }
                else if (i < 4)
                {
                    int leaf = new[] {0x415b32, 0x496138, 0x38533a, 0x566535}[i];
                    draw.Cone(new Vector3(0,-.21f,0),.115f,1,0x614027,6,.64f);
                    draw.Cone(Vector3.up*.52f,.70f,1.08f,leaf,8,.10f,1,.04f,.18f);
                    draw.Cone(Vector3.up*.93f,.61f,1.01f,leaf+0x0c0d02,8,.07f,1,-.06f,.16f);
                    draw.Cone(Vector3.up*1.37f,.45f,1,leaf+0x201c06,7,0,1,.026f,.13f);
                }
                else if (i == 4)
                {
                    draw.Cone(Vector3.down*.15f,.13f,1.4f,0x694228,5,.69f);
                    for (int j=0; j<6; j++)
                    {
                        var p=Quaternion.Euler(0,j*60,0)*Vector3.right*.38f+Vector3.up*(.83f+j%2*.19f);
                        draw.Cone(p,.5f,.54f,0xb27b2e,7,.50f);
                        draw.Cone(p+Vector3.up*.31f,.46f,.40f,0xdba53d,7,.48f);
                    }
                    draw.Cone(Vector3.up*1.42f,.59f,.55f,0xedbc4a,7,.38f);
                }
                else
                {
                    float h = i < 7 ? 1.12f : 2.44f;
                    int rock = i % 2 == 0 ? 0x928778 : 0x857e72;
                    draw.Cone(Vector3.down*.33f,.86f,h+.33f,rock,7,.66f,.91f,.10f);
                    draw.Cone(new Vector3(.1f,h-.05f,0),.57f,h*.34f,rock+0x171812,7,i<7?.71f:.29f,.91f,-.18f);
                    draw.Cone(new Vector3(-.43f,-.21f,-.38f),.41f,h*.62f,rock+0x0d0c0b,5,.53f);
                }
                draw.Apply(models[i]);
            }
            sitesMesh = MakeMesh("Crossings and discoveries");
            BuildScout();
            BuildHerald();
        }

        void Place(int kind, Vector3 p, float scale, float rotation)
        {
            int slot = counts[kind]++;
            int g = slot / 512;
            if (groups[kind].Count <= g) groups[kind].Add(new Batch());
            groups[kind][g].matrices[slot%512] = Matrix4x4.TRS(p, Quaternion.Euler(0, rotation, 0), Vector3.one*scale);
        }
        void LateUpdate()
        {
            if (w == null) return;
            for (int kind = 0; kind < models.Length; kind++)
            {
                for (int j = 0; j*512 < counts[kind]; j++)
                {
                    int n = Mathf.Min(512, counts[kind]-j*512);
                    var matrices = groups[kind][j].matrices;
                    if (SystemInfo.supportsInstancing)
                        Graphics.RenderMeshInstanced(renderParams, models[kind], 0, matrices, n);
                    else for (int a=0; a<n; a++)
                        Graphics.RenderMesh(renderParams, models[kind], 0, matrices[a]);
                }
            }
        }

        void Build()
        {
            System.Array.Clear(counts, 0, counts.Length);
            var rng = new System.Random(w.seed);
            float Rand() => (float)rng.NextDouble();
            for (int i = 0; i < surface.Length; i++)
            {
                int tile = w.tiles[i];
                bool wet = w.Water(i);
                int near = 0;
                if (wet)
                {
                    for (int x=-2; x<=2; x++)
                    for (int z=-2; z<=2; z++)
                    {
                        int j=i+z*w.n+x;
                        if (j>=0 && j<surface.Length && Mathf.Abs(j%w.n-i%w.n)<=2 && !w.Water(j)) near++;
                    }
                }
                surface[i] = new Color32((byte)Mathf.Min(255,near*16), (byte)(w.soil[i]*2.55f),
                                         (byte)(wet?0:255), 0);
                // Smooth the bank contour without moving passability boundaries.
                int value=0;
                for(int z=-1;z<=1;z++)
                for(int x=-1;x<=1;x++)
                {
                    int j=w.ID(Mathf.Clamp(i%w.n+x,0,160),Mathf.Clamp(i/w.n+z,0,160));
                    if(!w.Water(j)) value+=(x==0?3:1)*(z==0?3:1);
                }
                surface[i].b=(byte)(value*255/25);
                if (tile < 1 || tile > 3) continue;
                Vector3 p = w.Pos(i) + new Vector3((Rand()-.5f)*.57f, -.05f, (Rand()-.5f)*.57f);
                bool tree = tile == 1;
                int kind = tree ? (rng.Next(11)==0 ? 4 : rng.Next(4)) : (tile==2?5:7)+rng.Next(2);
                float scale = tree ? .69f+Rand()*.47f : .74f+Rand()*.52f;
                if(map==12)
                {
                    float patch=Mathf.PerlinNoise(p.x*.22f,p.z*.22f);
                    if(tree && kind!=4) kind=patch>.55f?10:9;
                    if(!tree && i%3!=0) kind=tile==2?11:12;
                    scale*=.54f+.85f*patch;
                }
                Place(kind, p, scale, Rand()*360);
                if (living && tree) TrackTree(i, kind, counts[kind]-1);
            }
            for (int i = 0; i < surface.Length; i++)
            {
                if (w.tiles[i] < 1 || w.tiles[i] > 3) continue;
                surface[i].a = 236;
                if (i%w.n < w.n-1 && !w.Water(i+1)) surface[i+1].a = (byte)Mathf.Max(surface[i+1].a, 99);
                if (i >= w.n && !w.Water(i-w.n)) surface[i-w.n].a = (byte)Mathf.Max(surface[i-w.n].a, 65);
            }
            mat.SetFloat("_Crownmere",map==12?1:0);
            // Small verge clusters leave both bridge mouths and the founding area clear.
            // The separate survey keeps its original decorative verge. In
            // settlements every visible tree must correspond to a harvestable tile.
            if(map==12 && !living) for(int k=0;k<52;k++)
            {
                float a=k*2*Mathf.PI/52;
                if(Mathf.Abs(Mathf.Sin(a))<.38f || k%7<2) continue;
                float r=11.45f+.62f*Mathf.Sin(k*35);
                int id=w.At(V(80+Mathf.Cos(a)*r,0,80+Mathf.Sin(a)*r));
                if(w.tiles[id]!=0)continue;
                Place(k%4==0?4:k%3==0?10:9,w.Pos(id),.83f+.25f*Mathf.Sin(k*5),k*137);
                surface[id].a=184;
                for(int j=0;j<3;j++)
                {
                    float angle=a+(j-1)*.074f;
                    float distance=r+.63f*j-.72f;
                    int neighbor=w.At(V(80+Mathf.Cos(angle)*distance,0,80+Mathf.Sin(angle)*distance));
                    if(w.tiles[neighbor]!=0 || neighbor==id)continue;
                    Place(9,w.Pos(neighbor),.48f+.22f*Mathf.Sin(k+j),k*52+j);
                    surface[neighbor].a=140;
                }
            }
            if(map==12)
            {
                var detail=new System.Random(207);
                for(int i=0;i<surface.Length;i++)
                {
                    if(w.tiles[i]!=0)continue;
                    Vector3 point=w.Pos(i);
                    bool shore=surface[i].b<224;
                    if(shore && detail.Next(7)==0)
                    {
                        for(int j=0;j<3;j++)
                            Place(11,point+V(.29f*j,-.09f,j%2*.32f),.13f+.18f*(float)detail.NextDouble(),detail.Next(360));
                        surface[i].a=105;
                    }
                    else if(detail.Next(41)==0 && Mathf.Abs(point.z-80)>2)
                    {
                        for(int j=0;j<7;j++)
                        {
                            float x=(float)detail.NextDouble()-.5f;
                            draw.Cone(point+V(x*.75f,-.08f,j%3*.11f),.077f,.2f+.19f*(float)detail.NextDouble(),
                                j%2==0?0x7b8b39:0x56662d,4,0,1,x*.4f);
                        }
                    }
                }
            }
            land.SetPixels32(surface);
            land.Apply(false);
            int part = 0;
            const int span = 32;
            for (int z = 0; z < w.n-1; z += span)
            for (int x = 0; x < w.n-1; x += span)
            {
                if (part >= ground.Count) ground.Add(MakeMesh("Terrain " + part));
                for (int v = 0; v <= span; v++)
                for (int u = 0; u <= span; u++)
                {
                    int i = w.ID(x+u,z+v);
                    Vector3 p = w.Pos(i);
                    if (w.Water(i)) p.y = 0;
                    float gradient = x+u==0 || x+u==160 ? 0 : w.elevation[i+1]-w.elevation[i-1];
                    float tone = Mathf.Clamp(.969f+.065f*p.y+gradient*.12f,.87f,1);
                    int a = draw.Point(p,new Color(tone,tone,tone,0));
                    if (u == 0 || v == 0) continue;
                    draw.Face(a-span-2,a-1,a);
                    draw.Face(a-span-2,a,a-span-1);
                }
                draw.Apply(ground[part++]);
            }
            BuildBridges();
            foreach (var site in w.sites)
            {
                if (living && site.k is "Berries" or "Stone" or "Gold" or "Deer" or "Fish") continue; // Depletable sites use a separate batch.
                draw.anchor = new Vector2(site.x,site.z);
                BuildSite(site);
            }
            draw.anchor = new Vector2(-1,-1);
            draw.Apply(sitesMesh);
        }
    }
}
