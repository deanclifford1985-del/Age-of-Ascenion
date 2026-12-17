using UnityEngine;
using static Ascension.Workshop.WorkshopLibrary;
using static Ascension.Workshop.Sculpt;
namespace Ascension.Workshop
{
    public static class Footing
    {
        static Material floor, shadow;
        static Mesh Plane()
        {
            var m=new Mesh {name="Ground projection"};
            m.vertices=new[]{-X-Z,X-Z,X+Z,Z-X};
            m.uv=new[]{Vector2.zero, Vector2.right, Vector2.one, Vector2.up};
            m.triangles=new[]{0,2,1,0,3,2};
            m.RecalculateBounds();m.UploadMeshData(true);
            return m;
        }
        public static Transform Create(Transform owner,bool contact=true,float size=.42f)
        {
            Transform part=Child(owner,contact?"Contact":"Backdrop");
            MeshFilter filter=part.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh=WorkshopLibrary.Object("Projection",Plane);
            var r=part.gameObject.AddComponent<MeshRenderer>();
            Settings(r);
            var mat=contact?shadow:floor;
            if(!mat)
            {
                mat=new Material(Resources.Load<Shader>("WorkshopGround"))
                {
                    hideFlags=HideFlags.DontSave,enableInstancing=true,renderQueue=contact?2960:2910
                };
                mat.SetFloat("_Contact",contact?1:0);
                if(contact)shadow=mat;else floor=mat;
            }
            r.sharedMaterial=mat;
            part.localScale=V(size,1,size*.76f);
            part.localPosition=contact?V(.014f,.009f,.014f):Vector3.down*.004f;
            return part;
        }
        internal static void Course(bool on,float origin=0)
        {
            if(floor)floor.SetVector("_Course",new Vector4(on?1:0,origin,0,0));
        }
        internal static void Clear(){Drop(floor);Drop(shadow);}
    }
}
