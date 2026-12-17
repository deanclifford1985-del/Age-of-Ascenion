using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.AssetImporters;

namespace Ascension.Workshop
{
    [ScriptedImporter(2, "aoa")]
    public sealed class ArtRigImporter : ScriptedImporter
    {
        static Vector3 ReadPoint(BinaryReader data)
        {
            var p = new Vector3(data.ReadSingle(), data.ReadSingle(), data.ReadSingle());
            if (!float.IsFinite(p.sqrMagnitude)) throw new InvalidDataException("Invalid character vertex");
            return p;
        }

        static int Count(int n, int limit) => n > 0 && n <= limit ? n
            : throw new InvalidDataException("Invalid rig data length");

        public override void OnImportAsset(AssetImportContext ctx)
        {
            using var file = File.OpenRead(ctx.assetPath);
            using var data = new BinaryReader(file);
            if (Encoding.ASCII.GetString(data.ReadBytes(4)) != "AOR1") throw new InvalidDataException("Unsupported character version");
            int bones = Count(data.ReadInt32(), 255);
            int lods = Count(data.ReadInt32(), 6);
            ArtRig rig = ScriptableObject.CreateInstance<ArtRig>();
            rig.name = Path.GetFileNameWithoutExtension(ctx.assetPath);
            rig.parents = new int[bones];
            rig.joints = new string[bones];
            rig.bind = new Vector3[bones];
            rig.detail = new Mesh[lods];
            var matrices = new Matrix4x4[bones];
            for (int i = 0; i < bones; ++i)
            {
                rig.joints[i] = Encoding.ASCII.GetString(data.ReadBytes(data.ReadByte()));
                int parent = rig.parents[i] = data.ReadInt32();
                if (parent >= i || (i == 0 ? parent != -1 : parent < 0)) throw new InvalidDataException("Invalid bone hierarchy");
                rig.bind[i] = ReadPoint(data);
                matrices[i] = Matrix4x4.Translate(-rig.bind[i]);
            }
            bool quadruped = bones>28 && rig.joints[24]=="Hind hoof.R" && rig.joints[28]=="Hind hoof.L";
            if (quadruped) rig.soleHeights = new Vector4[lods];
            for (int level = 0; level < lods; level++)
            {
                int n = Count(data.ReadInt32(), 500000);
                int count = Count(data.ReadInt32(), 3000000);
                var points = new Vector3[n];
                var normals = new Vector3[n];
                var uv = new Vector2[n];
                var rest = new System.Collections.Generic.List<Vector3>(n);
                var skin = new BoneWeight[n];
                for (int i = 0; i < n; i++)
                {
                    points[i] = ReadPoint(data);
                    rest.Add(points[i]);
                    normals[i] = ReadPoint(data);
                    uv[i] = new Vector2(data.ReadSingle(), data.ReadSingle());
                    var bw = skin[i] = new BoneWeight
                    {
                        boneIndex0 = data.ReadByte(), boneIndex1 = data.ReadByte(),
                        boneIndex2 = data.ReadByte(), boneIndex3 = data.ReadByte(),
                        weight0 = data.ReadSingle(), weight1 = data.ReadSingle(),
                        weight2 = data.ReadSingle(), weight3 = data.ReadSingle()
                    };
                    float sum = bw.weight0 + bw.weight1 + bw.weight2 + bw.weight3;
                    if (bw.boneIndex0 >= bones || bw.boneIndex1 >= bones || bw.boneIndex2 >= bones || bw.boneIndex3 >= bones
                        || !float.IsFinite(sum) || Mathf.Abs(sum - 1) > .0001f)
                        throw new InvalidDataException("Invalid bone influence");
                }
                if (quadruped) rig.soleHeights[level] = GroundHooves(points,skin,rig.bind);
                var indices = new int[count];
                for (int i = 0; i < count; i++)
                    if ((uint)(indices[i] = data.ReadInt32()) >= n) throw new InvalidDataException("Triangle outside mesh");
                var mesh = new Mesh
                {
                    name = rig.name + " LOD " + level,
                    indexFormat = n > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16,
                    vertices = points, normals = normals, uv = uv, triangles = indices, bindposes = matrices, boneWeights = skin
                };
                mesh.SetUVs(1, rest);
                mesh.RecalculateTangents();
                mesh.RecalculateBounds();
                mesh.Optimize();
                mesh.UploadMeshData(true);
                ctx.AddObjectToAsset("LOD" + level, mesh);
                rig.detail[level] = mesh;
            }
            if (file.Position != file.Length) throw new InvalidDataException("Unexpected data after character");
            ctx.AddObjectToAsset("Character", rig);
            ctx.SetMainObject(rig);
        }

        static Vector4 GroundHooves(Vector3[] points,BoneWeight[] skin,Vector3[] bind)
        {
            // The long tail can be very close to the rear hoof at rest. A
            // distance-weighted rig can then drag the underside with the tail.
            // Use the hoof's short rigid section and blend up into the pastern.
            var lowest=Vector4.one;
            int[] ankle={11,19,23,27};
            for (int v=0; v<points.Length; v++)
            {
                var p=points[v];
                if (p.y>.13f) continue;
                int foot=-1;
                float best=.09f*.09f;
                for(int leg=0;leg<4;leg++)
                {
                    var pivot=bind[ankle[leg]];
                    float x=p.x-pivot.x,z=p.z-pivot.z;
                    float d=x*x+z*z;
                    if (d>=best) continue;
                    foot=leg;
                    best=d;
                }
                if(foot<0)continue;
                int anchor=ankle[foot];
                lowest[foot]=Mathf.Min(lowest[foot],p.y);
                var b=skin[v];
                if (p.y<=.052f)
                {
                    skin[v]=new BoneWeight{boneIndex0=anchor,weight0=1};
                    continue;
                }
                // Keep the knee free to bend. There is no tail articulation
                // within a hoof, including when its outer edge touches the hair.
                int Correct(int bone)=>bone==29||bone==30 ? anchor : bone;
                b.boneIndex0=Correct(b.boneIndex0);
                b.boneIndex1=Correct(b.boneIndex1);
                b.boneIndex2=Correct(b.boneIndex2);
                b.boneIndex3=Correct(b.boneIndex3);
                skin[v]=b;
            }
            for(int i=0;i<4;i++)
                if (lowest[i]>.04f) throw new InvalidDataException("Missing hoof contact surface");
            return lowest;
        }
    }

    public sealed class WorkshopTextures : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/LivingSettlement/Resources/Workshop/")) return;
            var importer = (TextureImporter)assetImporter;
            bool normal = assetPath.EndsWith("_n.jpg");
            bool orm = assetPath.EndsWith("_orm.jpg");
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = !normal && !orm;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.maxTextureSize = normal ? 1024 : orm ? 512 : 2048;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 2;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.isReadable = false;
        }
    }
}
