using UnityEngine;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal sealed partial class Sculpt
    {
        // Once per building, draw the actual craft geometry into an icon without
        // a second camera, scene objects, lighting changes or a GPU readback.
        internal Texture2D Icon(string title,bool tool=false)
        {
            const int n=192;
            var pixels=new Color32[n*n];
            var depth=new float[n*n];
            for(int y=0;y<n;y++)for(int x=0;x<n;x++)
            {
                int index=y*n+x;
                depth[index]=float.PositiveInfinity;
                pixels[index]=RGB(tool?0x070f29:y>n*.42f?0x173165:0x132542);
            }
            var eye=tool?Q(-9,188):Q(-30,27);
            var dirs=new Vector3[points.Count];
            var min=new Vector3(5,5,5);
            var max=-min;
            for(int i=0;i<points.Count;i++)
            {
                dirs[i]=eye*points[i];
                min=Vector3.Min(min,dirs[i]);max=Vector3.Max(max,dirs[i]);
            }
            var center=(min+max)*.5f;
            float scale=n*(tool?.78f:.91f)/Max(max.x-min.x,max.y-min.y);
            for(int i=0;i<dirs.Length;i++)dirs[i]=(dirs[i]-center)*scale+V(n/2,n/2);
            for(int face=0;face<triangles.Count;face+=3)
            {
                int first=triangles[face];
                var a=dirs[first];var b=dirs[triangles[face+1]];var c=dirs[triangles[face+2]];
                var u=b-a;var v=c-a;
                var normal=Vector3.Cross(u,v);
                if(normal.z>=-.0001f)continue;
                float inv=1f/normal.z;
                float light=.78f+.48f*Vector3.Dot(normal.normalized,V(-.48f,.74f,-.47f));
                Color dye=colors[first];
                Color32 pixel=dye*Clamp(light,.53f,1.26f);
                pixel.a=255;
                int x0=Max(0,FloorToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(n-1,CeilToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,FloorToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(n-1,CeilToInt(Max(a.y,Max(b.y,c.y))));
                for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)
                {
                    float f=((x-a.x)*v.y-(y-a.y)*v.x)*inv;
                    float g=((y-a.y)*u.x-(x-a.x)*u.y)*inv;
                    if(f<0 || g<0 || f+g>1)continue;
                    float z=a.z+f*u.z+g*v.z;
                    int index=y*n+x;
                    if(z>=depth[index])continue;
                    pixels[index]=pixel;
                    depth[index]=z;
                }
            }
            var t=new Texture2D(n,n,TextureFormat.RGBA32,true)
            {
                name=title,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            t.SetPixels32(pixels);
            t.Apply(true,true);
            return t;
        }
    }
}
