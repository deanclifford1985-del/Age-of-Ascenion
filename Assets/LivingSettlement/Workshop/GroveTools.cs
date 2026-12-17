using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    internal static partial class Equipment
    {
        static void GroveTool(Sculpt s,Part part,Costume c)
        {
            int rank=c.rank;
            switch(part)
            {
                case Part.Branch:
                    var path=new[]{V(-.02f,-.56f),V(.01f,-.38f),V(-.018f,-.227f),O,V(.05f,.093f),V(.03f,.201f),V(-.02f,.267f),V(-.018f,.347f),V(.038f,.402f)};
                    s.Sweep(path,new[]{.012f,.014f,.018f,.019f,.023f,.018f,.016f,.012f,.006f},Bark);
                    s.Cord(.011f,Hide,path[5],V(.123f,.268f),V(.101f,.342f));
                    for(int i=5;i<path.Length;i++)
                    {
                        var p=path[i];
                        s.Leaflet(p,p+V(i%2==0?.079f:-.061f,.051f,.006f),Y,.027f,Leaf);
                        if(rank>=2)Blossom(s,p+Z*.009f,.029f,0xe057ce);
                    }
                    if(rank>=3)
                    {
                        s.Cord(.008f,Gold,path[3],V(.043f,.104f,.02f),V(.012f,.192f,.016f),V(.009f,.239f,.01f),V(.04f,.307f));
                        for(int j=0;j<12;j++)Blossom(s,V(.133f*Cos(j*2.4f)+.046f,.38f+.079f*Sin(j*2.4f),j*.005f),.048f,0xe368d5);
                    }
                    break;
                case Part.Hamper:
                    Basket(s,rank,true);
                    s.Stretch(0,O,V(.82f,.45f,.82f));
                    s.Transform(0,V(0,-.167f,0),Q());
                    s.Cord(.009f,Honey,V(-.087f,-.068f),V(-.055f,.006f),V(.055f,.006f),V(.087f,-.068f));
                    for(int i=0;i<7;i++)
                    {
                        var p=V(.08f*Cos(i*2.4f),-.06f,.077f*Sin(i*2.4f));
                        if(rank>=2)Blossom(s,p,.028f+.016f*Sin(i*1.8f),0xd04bdd);
                        else s.Leaflet(p,p+Y*.069f,X,.026f,Leaf);
                    }
                    break;
                case Part.Arrow:
                    s.Band(-Y*.215f,Y*.296f,.0045f,Honey,6);
                    s.Leaflet(Y*.283f,Y*.348f,X,.013f,Steel);
                    s.Leaflet(Y*-.156f,Y*-.22f,X,.012f,Linen);
                    break;
                case Part.Spear:
                    s.Band(-Y*.366f,Y*.399f,.0125f,rank>1?Plum:Bark);
                    s.Turn(-Y*.413f,-Y*.352f,.004f,.021f,Gold,7);
                    s.Band(Y*.32f,Y*.41f,.019f,Gold);
                    s.Leaflet(Y*.36f,Y*.619f,Z,.052f,rank>=3?Gold:Steel,.45f);
                    s.Leaflet(Y*.389f,Y*.595f,X,.023f,rank==4?Jade:Ice,.9f);
                    if(rank>=3)
                        for(int d=-1;d<=1;d+=2)s.Leaflet(Y*.33f,Y*.45f+d*Z*.084f,Z,.025f,Gold);
                    break;
                case Part.Flanks:
                    for(int d=-1;d<=1;d+=2)
                    {
                        int start=s.Count;
                        Tabard(s,c);
                        s.Transform(start,V(d*.008f,.047f,-.113f),Q(0,d*90),.997f);
                        if(rank>=3)
                        {
                            s.Cord(.013f,Gold,V(d*.133f,.031f,-.151f),V(d*.117f,.021f,-.213f),V(d*.093f,.031f,-.264f));
                        }
                    }
                    break;
                case Part.Wing:
                    int ink=rank>2?0x967bf0:0x51dfbd;
                    for(int j=0;j<(rank>1?2:1);j++)
                    {
                        float span=.359f+rank*.072f;
                        int n=s.low?5:13;
                        Vector3 Position(float t,float side)
                        {
                            float v=Sin(t*PI);
                            return V(span*(j==0?1:.81f)*t,(j==0?.262f:-.191f)*t*t+.094f*t+
                                side*v*(j==0?.103f:.073f),-.044f*t+.022f*side*Sin(t*PI));
                        }
                        var tip=new Vector3[n+1];
                        for(int i=0;i<n;i++)
                        {
                            float a=i*1f/n,b=(i+1f)/n;
                            var p=Position(a,-1);var q=Position(b,-1);var r=Position(b,1);var last=Position(a,1);
                            s.Flat(p,q,r,last,ink);
                            s.Flat(last,r,q,p,i>n/2?ink:Jade);
                            tip[i]=Position(a,0);
                            s.Cord(.004f,rank==4?Gold:Linen,last,r);
                            s.Cord(.004f,Ice,p,q);
                            if(i%3==1&&!s.low)s.Cord(.0028f,Linen,tip[i],r);
                        }
                        tip[n]=Position(1,0);
                        s.Cord(.004f,Linen,tip);
                        if(rank>=3)
                        {
                            var jewel=Position(.63f,0)+Z*.005f;
                            s.Bead(jewel,V(.033f,.025f,.009f),Gold);
                            s.Bead(jewel+Z*.008f,V(.023f,.017f,.007f),Jade);
                            if(rank==4)
                            {
                                var a=Position(.78f,-1);
                                var b=a+V(.058f,-.073f,-.031f);
                                s.Cord(.004f,Gold,a,b,tip[n]+V(.048f,-.087f,-.05f));
                                s.Oval(tip[n]+V(.048f,-.087f,-.05f),.016f,0xffdf68);
                            }
                        }
                    }
                    break;
            }
        }
    }
}
