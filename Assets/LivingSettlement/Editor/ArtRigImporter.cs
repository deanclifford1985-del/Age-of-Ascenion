using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.AssetImporters;

namespace Ascension.Workshop
{
    [ScriptedImporter(1, "aoa")]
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
