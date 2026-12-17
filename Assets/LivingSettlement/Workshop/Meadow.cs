using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static Ascension.Workshop.WorkshopLibrary;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // The shared terrain meshes and elevation data remain untouched. Only the
    // settlement renders this pass. Visibility and soil modes take precedence.
    internal static class Meadow
    {
        static Material surface;
        static Texture2D mask;
        static byte[] wear;
        const int Samples=4;
        internal static void Clear()
        {
            Drop(surface);Drop(mask);surface=null;mask=null;wear=null;
        }
        internal static Material Surface(Texture2D fog,Texture2D land)
        {
            if(surface)return surface;
            int n=land.width*Samples;
            mask=new Texture2D(n,n,TextureFormat.R8,false,true)
            {
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,hideFlags=HideFlags.DontSave
            };
            wear=new byte[n*n];
            surface=new Material(Resources.Load<Shader>("CrownmereMeadow"))
            {
                hideFlags=HideFlags.DontSave
            };
            surface.SetTexture("_Known",fog);
            surface.SetTexture("_Land",land);
            surface.SetTexture("_Turf",Resources.Load<Texture2D>("Meadow"));
            surface.SetTexture("_Earth",Resources.Load<Texture2D>("Yard"));
            surface.SetTexture("_Wear",mask);
            return surface;
        }
        internal static void Prepare(Settlers.Settlement village)
        {
            System.Array.Clear(wear,0,wear.Length);
            int n=mask.width;
            void Print(int id,bool camp,bool open)
            {
                int k=village.Map.n;
                int x0=(id%k)*Samples+Samples/2,z0=(id/k)*Samples+Samples/2;
                for(int z=Max(0,z0-17);z<=Min(n-1,z0+13);z++)
                for(int x=Max(0,x0-14);x<=Min(n-1,x0+13);x++)
                {
                    float u=(x+.5f-x0)/Samples,v=(z+.5f-z0)/Samples;
                    float yard=Pow(Pow(Abs(u),3)+Pow(Abs(v),3),1f/3);
                    float entrance=Sqrt(u*u*(camp?.46f:.68f)+(v+1.71f)*(v+1.71f));
                    float intensity=Max(1-SmoothStep(0,1,InverseLerp(1.12f,camp?2.59f:2.37f,yard)),
                        1-SmoothStep(0,1,InverseLerp(.59f,1.69f,entrance)));
                    int slot=z*n+x;
                    wear[slot]=(byte)Max(wear[slot],RoundToInt(intensity*(open?255:135)));
                }
            }
            Print(village.Home,true,!village.wagon);
            foreach(int id in village.projects)
            {
                var ticket=village.jobs[id];
                if(!ticket.cancelled)Print(ticket.cell,false,ticket.complete||ticket.paid>0);
            }
            mask.SetPixelData(wear,0);
            mask.Apply(false);
        }
        internal static bool Worn(int x,int z)
        {
            int i=(z*Samples+Samples/2)*mask.width+x*Samples+Samples/2;
            return wear[i]>74;
        }
        internal static Mesh Tuft(int kind)
        {
            string name="Meadow "+kind;
            return WorkshopLibrary.Object(name,()=>
            {
                var s=new Sculpt();
                bool flowers=kind>=2;
                int blades=flowers?18:12;
                for(int j=0;j<blades;j++)
                {
                    float t=j*2.39996f;
                    var side=V(Cos(t),0,Sin(t));
                    var tangent=Vector3.Cross(Y,side);
                    float h=Lerp(.079f,.194f,.5f+.5f*Sin(5.331f*j));
                    var a=side*(.004f+.129f*j/blades)-Y*.025f;
                    var b=a+Y*h*.65f+side*.033f;
                    var c=a+Y*h+side*(.079f+.019f*Cos(j*3));
                    int col=kind==0?0x8ca93d:0x698636;
                    s.Leaflet(a,b,tangent,.022f,col);
                    s.Leaflet(b-Y*.042f-side*.017f,c,tangent,.017f,j%3==1?0xcbd451:0xa6b946);
                }
                if(flowers)
                    for(int i=0;i<(kind==2?3:5);i++)
                    {
                        Vector3 stem=V(.12f*Cos(i*2.399f),.15f+.044f*Sin(i*5),.12f*Sin(i*2.399f));
                        s.Band(stem-Y*.22f,stem,.006f,Leaf,4);
                        int first=s.Count;
                        for(int j=0;j<6;j++)
                        {
                            var q=Q(0,60*j);
                            s.Leaflet(O,q*V(.047f,.009f),q*Z,.016f,kind==2?0xfff5d5:0xface42,.42f);
                        }
                        s.Bead(Y*.007f,V(.012f,.009f,.012f),Gold,5,3);
                        s.Transform(first,stem,Q(17*Cos(i),0,i*7));
                    }
                return s.Finish(name);
            });
        }
    }
}
