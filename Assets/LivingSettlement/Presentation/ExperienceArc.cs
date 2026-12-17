using UnityEngine;
using UnityEngine.UI;

namespace Ascension
{
    // A single pooled UI mesh. Twelve o'clock is zero and the arc extends
    // clockwise to the exact fractional point, even at a single point of XP.
    [AddComponentMenu("")]
    internal sealed class ExperienceArc:MaskableGraphic
    {
        float progress=-1,stroke;
        internal void Set(float value,float thickness)
        {
            if(value==progress && stroke==thickness)return;
            progress=Mathf.Clamp01(value);
            stroke=thickness;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(progress<=0)return;
            var box=rectTransform.rect;
            float r=Mathf.Min(box.width,box.height)*.5f;
            int steps=Mathf.CeilToInt(128*progress);
            Color32 solid=color;
            var edge=solid;
            edge.a=0;
            for(int i=0;i<=steps;i++)
            {
                float a=progress*Mathf.PI*2*i/steps;
                var v=new Vector2(Mathf.Sin(a),Mathf.Cos(a));
                mesh.AddVert(box.center+v*r,edge,Vector2.zero);
                mesh.AddVert(box.center+v*(r-.95f),solid,Vector2.zero);
                mesh.AddVert(box.center+v*(r-stroke),solid,Vector2.zero);
                mesh.AddVert(box.center+v*(r-stroke-.95f),edge,Vector2.zero);
                if(i==0)continue;
                for(int n=0;n<3;n++)
                {
                    int j=4*i+n;
                    mesh.AddTriangle(j-4,j,j+1);
                    mesh.AddTriangle(j-4,j+1,j-3);
                }
            }
        }
    }
}
