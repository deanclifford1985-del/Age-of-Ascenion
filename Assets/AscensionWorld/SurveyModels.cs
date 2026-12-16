using UnityEngine;

namespace Ascension
{
    public partial class Survey
    {
        const int Brass = 0xe9ab39, Blue = 0x1549ba, Linen = 0xf0d498;
        static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);

        void Flag(Vector3 p, float h)
        {
            draw.Cone(p,.045f,h,0x744327,6,.84f);
            p.y += h;
            draw.Cone(p-Vector3.up*.06f,.092f,.18f,Brass,6,.56f);
            var a=p+V(.03f,-.06f,0);
            var b=a+V(.41f,.035f,-.10f);
            var c=a+V(.84f,-.09f,.05f);
            var d=Vector3.down*.41f;
            draw.Quad(a,b,b+d,a+d,Shapes.RGB(Blue));
            draw.Tri(b,c,b+d,Shapes.RGB(0x1e398c));
            draw.Quad(a,b,b+d*.12f,a+d*.12f,Shapes.RGB(Brass));
            draw.Tri(a+V(.20f,-.075f,-.08f),a+V(.29f,-.21f,-.10f),a+V(.14f,-.22f,-.07f),Shapes.RGB(0xffdc62));
        }

        void BuildScout()
        {
            Transform Part(string title)
            {
                var mesh=MakeMesh(title);
                draw.Apply(mesh);
                return transform.Find(title);
            }
            draw.anchor = new Vector2(-2,-2);
            draw.Ring(Vector3.up*.035f,.67f,.125f,0x183e4c);
            draw.Ring(Vector3.up*.046f,.64f,.065f,0x49faff);
            halo=Part("Scout bearing");
            for (int j=-1;j<=1;j+=2)
            {
                draw.Cone(V(j*.125f,.045f,0),.104f,.48f,0x362638,6,.89f);
                draw.Box(V(j*.125f,.035f,.041f),.19f,.14f,.28f,0x523225);
            }
            legs=Part("Walking boots");
            draw.Cone(V(0,.34f,0),.28f,.52f,Blue,8,.77f,.78f);
            draw.Cone(V(0,.32f,0),.29f,.065f,Brass,8,.96f,.82f);
            draw.Cone(V(0,.57f,0),.268f,.073f,0x692e21,8,.97f,.8f);
            draw.Cone(V(0,.22f,-.28f),.385f,.64f,0x113486,8,.59f,.59f,.04f);
            draw.Cone(V(0,.21f,-.28f),.394f,.06f,Brass,8,.98f,.59f);
            draw.Cone(V(0,.81f,.04f),.227f,.27f,0xf1b37b,8,.93f);
            draw.Cone(V(0,1.02f,0),.31f,.32f,0x1959d8,8,.33f,1,-.08f);
            draw.Cone(V(0,1.01f,0),.32f,.065f,Brass,8,.96f);
            draw.Cone(V(0,.82f,-.135f),.245f,.27f,Blue,8,.96f,.72f);
            for (int j=-1;j<=1;j+=2)
            {
                draw.Box(V(j*.086f,.93f,.252f),.033f,.047f,.024f,0x37221b);
                draw.Cone(V(j*.30f,.54f,.06f),.097f,.30f,0xf6e4bb,6,1);
                draw.Cone(V(j*.30f,.47f,.09f),.107f,.14f,0x8d4626,6,.95f);
                draw.Cone(V(j*.25f,.77f,0),.155f,.14f,Brass,7,.55f);
            }
            Flag(V(.32f,.27f,-.13f),1.57f);
            figure=Part("Royal surveyor");
            draw.anchor = new Vector2(-1,-1);
        }

        void Pose()
        {
            float scale = Mathf.Clamp(cam.orthographicSize*.085f,1,2.1f);
            var size=Vector3.one*scale;
            float stride = route.Count==0 ? 0 : Mathf.Sin(Time.time*18);
            figure.localScale=legs.localScale=size;
            figure.position=scout+Vector3.up*(Mathf.Abs(stride)*.064f);
            legs.position=scout;
            legs.rotation=figure.rotation*Quaternion.Euler(0,stride*38,0);
            halo.position=scout+Vector3.up*.035f;
            halo.localScale=Vector3.one*Mathf.Max(scale,cam.orthographicSize*.039f);
        }

        void BuildBridges()
        {
            var covered=new bool[w.tiles.Length];
            for(int i=0;i<w.tiles.Length;i++)
            {
                if(covered[i] || w.tiles[i]!=5) continue;
                int row=i/w.n, left=i%w.n, right=left, end=row;
                while(right<160 && w.tiles[w.ID(right+1,row)]==5)right++;
                while(end<160 && w.tiles[w.ID((left+right)/2,end+1)]==5)
                {
                    end++;
                    while(left>0 && w.tiles[w.ID(left-1,end)]==5) left--;
                    while(right<160 && w.tiles[w.ID(right+1,end)]==5) right++;
                }
                left--; right++;
                float center=(row+end)*.5f;
                float aHeight=w.elevation[w.ID(left,row)], bHeight=w.elevation[w.ID(right,row)];
                Vector3 Deck(int x)
                {
                    float t=(float)(x-left)/(right-left);
                    return V(x, Mathf.Lerp(aHeight,bHeight,t)+.055f+.84f*4*t*(1-t),center);
                }
                var half=Vector3.forward*((end-row+1)*.5f-.025f);
                for(int j=left;j<=right;j++)
                {
                    Vector3 a=Deck(j), b=Deck(j+1);
                    for(int z=row;z<=end;z++)
                    {
                        int id=w.ID(j,z);
                        covered[id]=true;
                        if(w.tiles[id]==5) w.elevation[id]=a.y;
                    }
                    if(j==right) break;
                    int tint=j%2==0 ? 0xc4af92 : 0xbda98d;
                    if(map==12)
                    {
                        // Staggered pale stone courses above recessed arches.
                        draw.Quad(a-half,b-half,b+half,a+half,Shapes.RGB(0x817768));
                        for(int course=0;course<6;course++)
                        {
                            var lo=half*((course+.024f)/3f-1);
                            var hi=half*((course+.976f)/3f-1);
                            var up=Vector3.up*.022f;
                            var u=Vector3.Lerp(a,b,.012f)+up;
                            var v=Vector3.Lerp(a,b,.988f)+up;
                            draw.Quad(u+lo,v+lo,v+hi,u+hi,Shapes.RGB(0xb5a693+((course*7+j)%4)*0x060606));
                        }
                        foreach(int side in new[]{-1,1})
                        {
                            var edge=half*side;
                            var start=a+edge;
                            var finish=b+edge;
                            int span=(j-left)%4;
                            Vector3 Arch(float t)
                            {
                                var q=Vector3.Lerp(start,finish,t);
                                float x=(span+t)*.5f-1;
                                q.y=Mathf.Max(-.19f,(q.y-.33f)*Mathf.Sqrt(Mathf.Max(0,1-x*x))-.15f*x*x);
                                return q;
                            }
                            for(int n=0;n<4;n++)
                            {
                                float t=n*.25f;
                                var low=Arch(t);
                                var high=Arch(t+.25f);
                                draw.Quad(low,high,Vector3.Lerp(start,finish,t+.25f),Vector3.Lerp(start,finish,t),Shapes.RGB(0x807366));
                                draw.Quad(low,high,high-edge,low-edge,Shapes.RGB(0x413f40));
                                var outwards=V(0,0,side*.025f);
                                var lip=Vector3.up*.18f;
                                draw.Quad(low+outwards,high+outwards,high+outwards+lip,low+outwards+lip,Shapes.RGB(n%2==0?0xcabcaa:0xa99887));
                            }
                            draw.Box((start+finish)*.5f-V(0,.04f,0),.98f,.38f,.32f,0xbbae9e);
                            draw.Box((start+finish)*.5f+V(0,.34f,0),.99f,.09f,.37f,0xe0d5bf);
                            if(span==0 || j==right-1)
                            {
                                var post=span==0?start:finish;
                                draw.Box(V(post.x,-.2f,post.z),.53f,post.y+.84f,.56f,0x9e9081);
                                draw.Box(post+V(0,.61f,0),.65f,.14f,.67f,0xe1d4ba);
                                draw.Cone(post+V(0,.75f,0),.19f,.27f,0xe8dabe,10,.29f);
                            }
                        }
                        continue;
                    }
                    else draw.Quad(a-half,b-half,b+half,a+half,Shapes.RGB(tint));
                    foreach(int side in new[]{-1,1})
                    {
                        var edge=half*side;
                        var d=Vector3.up*.29f;
                        var start=a+edge;
                        var finish=b+edge;
                        draw.Quad(start,finish,finish-d,start-d,Shapes.RGB(0x867361));
                        draw.Box((start+finish)*.5f-V(0,.07f,0),.976f,.31f,.26f,0xc1b199);
                        if((j-left)%4==0 || j==right-1)
                        {
                            var post=start; post.y=-.18f;
                            draw.Box(post,.50f,start.y+.56f,.49f,0x998977);
                            draw.Box(start+Vector3.up*.33f,.56f,.14f,.56f,0xdacaac);
                        }
                        if((j-left)%4==0 || (j-left)%4==3)
                        {
                            var offset=(j-left)%4==0 ? start : finish;
                            draw.Tri(offset-d,offset-Vector3.up*.84f,(start+finish)*.5f-d,Shapes.RGB(0x837364));
                        }
                    }
                }
            }
        }

        void BuildSite(Landmark site)
        {
            int id=w.Site(site);
            Vector3 p=w.Pos(id);
            Vector3 P(float x,float y,float z)=>p+V(x,y,z);
            void Stone(float x,float y,float z,float size,int c)
            {
                draw.Cone(P(x,y-.10f,z),size,size*1.23f,c,6,.64f,.91f,-size*.21f);
                draw.Cone(P(x-size*.21f,y-.105f+size*1.23f,z),size*.64f,size*.37f,c+0x161310,6,.54f,.91f,size*.08f);
            }
            switch(site.k)
            {
                case "Ruins":
                case "Crypt":
                    bool crypt=site.k=="Crypt";
                    int stone=crypt?0x686075:0xa5957a;
                    draw.Box(P(0,-.09f,0),2.32f,.27f,1.36f,stone);
                    for(int j=-1;j<=1;j+=2)
                    {
                        draw.Box(P(j*.76f,.12f,0),.62f,.37f,.87f,stone+0x151512);
                        draw.Box(P(j*.76f,.47f,0),.50f,1.10f,.65f,stone);
                        draw.Box(P(j*.76f,1.49f,0),.66f,.26f,.86f,stone+0x1c1c15);
                        draw.Box(P(j*.76f,1.17f,-.35f),.21f,.23f,.11f,Brass);
                        Stone(j*.97f,.02f,-.6f,.27f,stone);
                    }
                    if(crypt)
                    {
                        draw.Box(P(0,.17f,0),1.12f,1.42f,.34f,0x312837);
                        draw.Box(P(0,1.74f,0),2.24f,.32f,.84f,0x756b83);
                        draw.Cone(P(0,2.05f,0),.76f,.53f,0x453856,4,.43f);
                        draw.Cone(P(0,2.37f,0),.32f,.85f,0xb86bef,5);
                        draw.Ring(P(0,.32f,-.32f),.46f,.055f,Brass);
                    }
                    else
                    {
                        draw.Box(P(-.62f,1.72f,0),1.06f,.34f,.73f,stone);
                        Flag(P(-.79f,1.96f,.1f),1.38f);
                        Stone(.22f,.12f,.17f,.48f,0x867760);
                    }
                    break;
                case "Refugees":
                    for(int j=-1;j<=1;j+=2)
                    {
                        var a=P(j*.88f,0,.35f);
                        draw.Cone(a,1.14f,1.5f,Linen,4,.08f);
                        draw.Tri(a+V(0,0,-1.15f),a+V(.49f,0,-.68f),a+V(.02f,1.18f,-.34f),Shapes.RGB(0x613a27));
                        draw.Cone(a+Vector3.up*1.13f,.37f,.52f,0xac4d26,4);
                    }
                    draw.Ring(P(0,.1f,-.82f),.47f,.16f,0x665145,10);
                    draw.Cone(P(0,.12f,-.82f),.33f,.75f,0xff7527,6,0,1,.13f);
                    draw.Cone(P(.02f,.13f,-1),.22f,.51f,0xffdf55,6,0,1,-.13f);
                    break;
                case "Chest":
                    draw.Box(p,1.32f,.62f,.85f,0x873b1b);
                    draw.Box(P(0,.59f,0),1.39f,.25f,.90f,0xb85b25);
                    draw.Box(P(0,.81f,0),1.27f,.13f,.65f,0xcb7930);
                    for(int j=-1;j<=1;j+=2)draw.Box(P(j*.47f,.01f,0),.12f,.94f,.92f,Brass);
                    draw.Box(P(0,.49f,-.46f),.30f,.32f,.08f,0xffd457);
                    draw.Box(P(0,.58f,-.51f),.068f,.14f,.04f,0x422114);
                    break;
                case "Stone":
                case "Gold":
                    Stone(-.84f,0,.12f,.56f,0x908b83);
                    Stone(.04f,0,.35f,1.07f,0xa19c93);
                    Stone(.74f,0,-.22f,.61f,0x878383);
                    Stone(-.37f,0,-.53f,.48f,0x797875);
                    if(site.k=="Gold")
                    {
                        for(int j=-1;j<=1;j++)
                            draw.Cone(P(j*.38f,.19f,-.56f),.28f,j==0?1.18f:.82f,0xffbb24,5,.27f,1,j*.27f);
                        draw.Cone(P(-.22f,1,.03f),.29f,.76f,0xffcd44,5,.32f);
                    }
                    break;
                case "Berries":
                    for(int j=0;j<6;j++)
                    {
                        var q=p+Quaternion.Euler(0,j*60,0)*Vector3.right*.48f;
                        draw.Cone(q,.48f,.61f,j%2==0?0x52722e:0x376039,7,.64f);
                        draw.Cone(q+V(0,.59f,0),.31f,.17f,0x749335,6,.58f);
                        draw.Cone(q+V(.07f,.67f,-.09f),.14f,.21f,0xc91e37,6,.61f);
                        draw.Cone(q+V(-.11f,.58f,-.21f),.12f,.18f,0xee4431,6,.53f);
                    }
                    break;
                case "Deer":
                    for(int j=-1;j<=1;j+=2)
                    {
                        var a=P(j*.84f,0,j*.38f);
                        for(int x=-1;x<=1;x+=2)
                        for(int z=-1;z<=1;z+=2)
                            draw.Cone(a+V(x*.27f,0,z*.12f),.045f,.60f,0x562d1c,5,1.46f);
                        draw.Cone(a+V(0,.47f,0),.43f,.32f,0xaf6230,8,.83f,.47f);
                        draw.Cone(a+V(.29f,.61f,0),.15f,.46f,0xd08442,6,.78f,1,.15f);
                        draw.Box(a+V(.54f,.96f,0),.38f,.21f,.22f,0xae622c);
                        draw.Box(a+V(.73f,.97f,0),.08f,.1f,.18f,0x33241d);
                        for(int k=-1;k<=1;k+=2)draw.Cone(a+V(.42f,1.12f,k*.08f),.066f,.24f,0x744527,4,0,1,-.12f);
                    }
                    break;
                case "Fish":
                    int water=id;
                    foreach(int delta in new[]{-1,1,w.n,-w.n})
                    {
                        int q=id+delta;
                        if(q>=0 && q<w.tiles.Length && w.tiles[q]==4 && Mathf.Abs(q%w.n-id%w.n)<=1){water=q;break;}
                    }
                    var dir=w.Pos(water)-p; dir.y=0;
                    var shoal=w.Pos(water)+dir*.61f; shoal.y=.061f;
                    draw.Ring(shoal,.83f,.033f,0x96e6dd);
                    draw.Ring(shoal,.55f,.035f,0xbde2db);
                    for(int j=-1;j<=1;j++)
                    {
                        var q=shoal+V(j*.25f,.04f,j*.36f);
                        draw.Cone(q,.31f,.15f,0xcee7df,7,.53f,.42f);
                        draw.Tri(q+V(-.19f,.1f,0),q+V(-.46f,.26f,-.12f),q+V(-.46f,.26f,.12f),Shapes.RGB(0xe5f7ef));
                    }
                    draw.Cone(p,.081f,1.04f,0x91562c,6,.92f);
                    draw.Box(P(0,.69f,0),.78f,.28f,.11f,0xc78b46);
                    break;
                case "Island":
                    if(map==12)
                    {
                        CrownKeep(p);
                        break;
                    }
                    draw.Cone(p,1.15f,.25f,0x928571,9,.91f);
                    draw.Cone(P(0,.25f,0),.74f,.33f,0xceba90,8,.87f);
                    draw.Cone(P(0,.55f,0),.46f,1.07f,0xa2977e,6,.89f);
                    draw.Cone(P(0,1.54f,0),.56f,.22f,Brass,6,.96f);
                    Flag(P(0,1.71f,0),1.61f);
                    break;
            }
        }
    }
}
