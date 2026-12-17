using UnityEngine;
using UnityEngine.UI;

namespace Ascension
{
    // A fitted, antialiased round mask for the opaque midnight-blue plates.
    // Geometry follows the screen, so no stencil or extra per-portrait texture is needed.
    [AddComponentMenu("")]
    internal sealed class CrownIcon : MaskableGraphic
    {
        Texture artwork;
        Rect uv = new Rect(0,0,1,1);
        public override Texture mainTexture => artwork ? artwork : Texture2D.whiteTexture;

        internal void Set(Texture image, Rect coordinates)
        {
            if (image == artwork && uv == coordinates) return;
            bool changed = coordinates != uv;
            artwork = image;
            uv = coordinates;
            SetMaterialDirty();
            if (changed) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            var center = r.center;
            float radius = Mathf.Min(r.width,r.height)*.5f;
            var tint = (Color32)color;
            var rim = tint;
            rim.a = 0;
            vh.AddVert(center,tint,uv.center);
            const int sides = 56;
            for (int i=0;i<sides;i++)
            {
                float a = i * (2*Mathf.PI/sides);
                var v = new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var edge = uv.center + Vector2.Scale(uv.size,v)*.499f;
                vh.AddVert(center+v*(radius-.85f),tint,edge);
                vh.AddVert(center+v*(radius+.15f),rim,edge);
            }
            for (int i=0;i<sides;i++)
            {
                int a = 1+2*i, b = 1+2*((i+1)%sides);
                vh.AddTriangle(0,b,a);
                vh.AddTriangle(a,b,b+1);
                vh.AddTriangle(a,b+1,a+1);
            }
        }
    }
}
