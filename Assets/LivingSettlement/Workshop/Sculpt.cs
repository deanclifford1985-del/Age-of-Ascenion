using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // Swept profiles and stitched panels for wearable equipment. Distances relative
    // to body height keep each socket usable across differently proportioned bodies.
    internal sealed partial class Sculpt
    {
        internal const int Gold=0xf4ae36, Gilt=0xffdf88, Bronze=0x975020, Amber=0xd27825,
            Blue=0x244daa, Navy=0x162e72, Ice=0xd8e8ff, Steel=0x8695ac, Iron=0x374057,
            Bark=0x572b1d, Hide=0x824025, Honey=0xc77c37, Linen=0xffefce, Ink=0x2b1b21,
            Leaf=0x4c8b3e, Apple=0xc81833, Jade=0x29ead6, Violet=0x673b9b, Plum=0x3d2858;
        internal static readonly Vector3 X=Vector3.right, Y=Vector3.up, Z=Vector3.forward, O=Vector3.zero;
        internal static Vector3 V(float x,float y,float z=0)=>new Vector3(x,y,z);
        internal static Quaternion Q(float x=0,float y=0,float z=0)=>Quaternion.Euler(x,y,z);
        internal static Color32 RGB(int value, float ao=1) =>
            new Color32((byte)(value>>16),(byte)(value>>8),(byte)value,(byte)(255*Clamp01(ao)));
        readonly List<Vector3> points=new();
        readonly List<int> triangles=new();
        readonly List<Color32> colors=new();
        readonly List<Vector2> surface=new();
        internal readonly bool low;
        internal Sculpt(bool far=false) { low=far; }
        internal int Count => points.Count;
        public int Point(Vector3 p, int color, float ao=1)
        {
            points.Add(p);
            colors.Add(RGB(color,ao));
            float metal=color switch
            {
                Gold or Gilt or Bronze or Steel or Ice or Iron or Amber=>.83f, Jade=>.23f, _=>0
            };
            surface.Add(new Vector2(metal,color==Jade ? .58f : color==0xffdf68?1.46f:0f));
            return points.Count-1;
        }
        public void Tri(int a,int b,int c) { triangles.Add(a); triangles.Add(b); triangles.Add(c); }
        public void Face(int a,int b,int c,int d) { Tri(a,b,c); Tri(c,d,a); }
        public void Flat(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,float occlusion=1)
        {
            int k=Point(a,color,occlusion);
            Point(b,color,occlusion);Point(c,color);Point(d,color);
            Face(k,k+1,k+2,k+3);
        }
        public void Reverse(int start=0)
        {
            for(int i=0;i<triangles.Count;i+=3)
                if(triangles[i]>=start) (triangles[i+1],triangles[i+2])=(triangles[i+2],triangles[i+1]);
        }
        public void Transform(int start, Vector3 offset, Quaternion rotation, float scale=1)
        {
            for(int i=start;i<points.Count;++i) points[i]=offset+rotation*(points[i]*scale);
        }
        // Press raised heraldry into the curved surface of its garment.
        public void Emboss(int start, System.Func<Vector3,Vector3> project)
        {
            for(int i=start;i<points.Count;++i) points[i]=project(points[i]);
        }
        public void Stretch(int start, Vector3 origin, Vector3 scale)
        {
            for(int i=start;i<points.Count;++i) points[i]=origin+Vector3.Scale(points[i]-origin,scale);
            if(scale.x*scale.y*scale.z<0) Reverse(start);
        }

        // Continuous parallel-transport frame along a carved handle, braid or bow.
        public void Sweep(IReadOnlyList<Vector3> path,IReadOnlyList<float> widths,int color,
            int sides=9, float flat=1, Vector3 initial=default, bool caps=true)
        {
            int n=path.Count, begin=Count;
            if(low) sides=Max(3,sides/2);
            Vector3 side=initial, up;
            for(int r=0;r<n;++r)
            {
                var axis=(path[Min(r+1,n-1)]-path[Max(r-1,0)]).normalized;
                side=Vector3.ProjectOnPlane(side,axis);
                if(side.sqrMagnitude<.0001f) side=Vector3.Cross(axis,Abs(axis.y)<.85f?Y:Z);
                side.Normalize();
                up=Vector3.Cross(axis,side);
                for(int j=0;j<sides;j++)
                {
                    float t=j*(2*PI/sides);
                    Point(path[r]+widths[r]*(Cos(t)*side+flat*Sin(t)*up),color,r==0?.76f:.97f+.03f*Cos(t*3));
                    if(r==0) continue;
                    int a=begin+sides*(r-1)+j, b=begin+sides*(r-1)+(j+1)%sides;
                    Face(a,b,b+sides,a+sides);
                }
            }
            if(!caps) return;
            for(int j=1;j<sides-1;++j)
            {
                int end=begin+sides*(n-1);
                Tri(begin,begin+j+1,begin+j); Tri(end,end+j,end+j+1);
            }
        }
        public void Cord(float radius,int color,params Vector3[] knots)
        {
            float[] widths=new float[knots.Length];
            System.Array.Fill(widths,radius);
            Sweep(knots,widths,color,6);
        }
        public void Turn(Vector3 a, Vector3 b,float r,float r2,int color,int sides=10,float flat=1)
            => Sweep(new[]{a,b},new[]{r,r2},color,sides,flat);
        public void Band(Vector3 a, Vector3 b,float r,int color,int sides=10) => Turn(a,b,r,r,color,sides);
        public void Bead(Vector3 p,Vector3 scale,int color,int sides=9,int rings=5,Quaternion q=default)
        {
            if(q==default) q=Quaternion.identity;
            if(low){rings=Max(3,rings/2);sides=Max(4,sides/2);}
            int k=Count;
            for(int a=0;a<=rings;a++)
            {
                float u=PI*a/rings, rad=Max(.008f,Sin(u));
                for(int b=0;b<sides;b++)
                {
                    float t=2*PI*b/sides;
                    var pos=Vector3.Scale(V(Sin(t)*rad,-Cos(u),Cos(t)*rad),scale);
                    Point(p+q*pos,color,.83f-.17f*Cos(u));
                    if(a==0)continue;
                    int j=k+(a-1)*sides+b,next=k+(a-1)*sides+(b+1)%sides;
                    Face(j,next,next+sides,j+sides);
                }
            }
        }
        public void Oval(Vector3 p,float size,int color)=>Bead(p,Vector3.one*size,color);
        public void Panel(Vector3 p,Vector3 size,int color,Quaternion q=default)
        {
            if(q==default)q=Quaternion.identity;
            Vector3 a=q*X*(size.x*.5f),b=q*Y*(size.y*.5f),c=q*Z*(size.z*.5f);
            void S(Vector3 x,Vector3 y,Vector3 z)
            {
                Flat(p+z-x-y,p+z+x-y,p+z+x+y,p+z-x+y,color,.78f);
                Flat(p-z+x-y,p-z-x-y,p-z-x+y,p-z+x+y,color,.78f);
            }
            S(a,b,c);S(b,c,a);S(c,a,b);
        }
        // Pinched central ridge and bevel perimeter on a leaf, feather or blade.
        public void Leaflet(Vector3 start,Vector3 end,Vector3 tangent,float width,int color,float ridge=.23f)
        {
            var mid=Vector3.Lerp(start,end,.47f);
            var spine=(end-start).normalized;
            var right=Vector3.ProjectOnPlane(tangent,spine).normalized*width;
            var face=Vector3.Cross(right,spine).normalized*ridge*width;
            int a=Point(start,color,.66f),b=Point(mid+right,color),c=Point(end,color),d=Point(mid-right,color);
            int f=Point(mid+face,color),g=Point(mid-face,color,.85f);
            Tri(a,b,f);Tri(b,c,f);Tri(c,d,f);Tri(d,a,f);
            Tri(b,a,g);Tri(c,b,g);Tri(d,c,g);Tri(a,d,g);
        }
        public Mesh Finish(string name)
        {
            var m=new Mesh { name=name,indexFormat=Count>65535?IndexFormat.UInt32:IndexFormat.UInt16 };
            // Broad painted variation travels with each object. Bake into vertex
            // colour once, so distant formations share the same simple material.
            for(int i=0;i<points.Count;i++)
            {
                var p=points[i];var dye=colors[i];
                float stroke=Cos(35*p.y+8*p.z+Sin(24*p.x))*.057f+Sin(84*p.x+56*p.z+17*p.y)*.047f;
                float grain=Sin(292*p.x+128*p.z+32*p.y)*Cos(162*p.y-21*p.x)*.044f;
                float finish=Lerp(.945f,.90f,surface[i].x)+stroke+grain;
                dye.a=(byte)Min(255,RoundToInt(dye.a*finish));
                colors[i]=dye;
            }
            m.SetVertices(points);m.SetColors(colors);m.SetUVs(0,surface);m.SetTriangles(triangles,0);
            m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);
            return m;
        }
    }
}
