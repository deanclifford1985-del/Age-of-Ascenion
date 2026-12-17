using UnityEngine;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    // The field shares one elevation lookup and shadow material. The skinned
    // projection uses the lightest rig, even when examining the full body.
    internal static class Sunlight
    {
        internal static Material Ink {get;private set;}
        static Texture2D elevations;
        internal static void SetTerrain(Basin w,Texture2D fog)
        {
            Clear();
            elevations=new Texture2D(w.n,w.n,TextureFormat.RFloat,false,true)
            {
                filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.DontSave
            };
            var h=(float[])w.elevation.Clone();
            for(int i=0;i<h.Length;i++)if(w.Water(i))h[i]=0;
            elevations.SetPixelData(h,0);
            elevations.Apply(false,true);
            Ink=new Material(Resources.Load<Shader>("WorkshopShadow"))
            {
                hideFlags=HideFlags.DontSave,enableInstancing=true
            };
            Ink.SetTexture("_Heights",elevations);
            Ink.SetTexture("_Known",fog);
            Ink.SetFloat("_Grid",w.n);
        }
        internal static SkinnedMeshRenderer Project(Transform root,Transform[] bones,Mesh mesh)
        {
            var image=Child(root,"Cast shadow").gameObject.AddComponent<SkinnedMeshRenderer>();
            image.sharedMaterial=Ink;
            image.skinnedMotionVectors=false;
            image.bones=bones;
            image.rootBone=bones[0];
            image.quality=SkinQuality.Bone2;
            image.sharedMesh=mesh;
            image.localBounds=new Bounds(Vector3.up*.48f,new Vector3(2.6f,2.4f,2.8f));
            Settings(image);
            return image;
        }
        internal static MeshFilter Project(Transform parent)
        {
            var image=Child(parent,"Cast shadow");
            var brush=image.gameObject.AddComponent<MeshRenderer>();
            brush.sharedMaterial=Ink;
            Settings(brush);
            return image.gameObject.AddComponent<MeshFilter>();
        }
        internal static void Clear()
        {
            Drop(elevations);
            Drop(Ink);
            Ink=null;
            elevations=null;
        }
    }
}
