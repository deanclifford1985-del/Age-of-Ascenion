using UnityEngine;
using Ascension.Settlers;
using static Ascension.Workshop.WorkshopLibrary;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    // Render the existing site ticket. No collider, inventory or extra path obstacle.
    internal sealed class CrownYard
    {
        const int Finished=6;
        const string Camp="Crown-Camp",Shed="Crown-Shed";

        internal static void Prepare()
        {
            WorkshopLibrary.Prepare(Camp);
            WorkshopLibrary.Prepare(Shed);
        }
        internal const float BenchTop=.7225f;
        internal static float BenchDepth(float x)=>1.2f+(x-.057f)*Tan(5*Deg2Rad);
        readonly Transform root;
        readonly MeshFilter frame,shadow;
        readonly MeshRenderer surface;
        readonly Transform shading;
        readonly bool camp;
        readonly Facility facility;
        readonly Nation nation;
        int cropStage=-1;
        int current=-2,detail=-1;

        internal CrownYard(Transform owner,Vector3 where,bool camp,Facility facility=Facility.LumberShed,Nation nation=Nation.Crown)
        {
            this.camp=camp;
            this.facility=facility;
            this.nation=nation;
            root=Child(owner,camp?"Crown campsite & supplies":Settlement.BuildingName(facility));
            root.position=where;
            shading=Footing.Create(root,true,2.38f);
            frame=Attach(root,"Carpentry",false,null);
            surface=frame.GetComponent<MeshRenderer>();
            shadow=Sunlight.Project(frame.transform);
        }
        internal void Release()
        {
            root.gameObject.SetActive(false);
            Drop(root.gameObject);
        }
        internal void Update(int progress,int total,float distance,int crop=0)
        {
            int stage=camp||progress>=total?Finished:progress==0?0:1+progress*5/total;
            int tier=distance<10?0:distance<27?1:2;
            if(current==stage&&detail==tier&&cropStage==crop)return;
            cropStage=crop;
            current=stage;detail=tier;
            shading.localScale=V(2.91f,1,2.84f)*(stage==0?.55f:1);
            if(stage==Finished && !camp && facility!=Facility.LumberShed)
            {
                frame.transform.localScale=Vector3.one;
                frame.transform.localRotation=Quaternion.identity;
                frame.sharedMesh=CrownPlots.Model(facility,crop,tier==2,nation);
                shadow.sharedMesh=tier<2?CrownPlots.Model(facility,crop,true,nation):null;
                surface.sharedMaterial=Accessories(false);
            }
            else if(stage==Finished)
            {
                string id=camp?Camp:Shed;
                var reference=Get(id);
                var size=reference.detail[0].bounds.size;
                frame.sharedMesh=reference.detail[tier];
                shadow.sharedMesh=tier<2?reference.detail[2]:null;
                frame.transform.localScale=Vector3.one*(2.96f/Max(size.x,size.z));
                frame.transform.localRotation=Q(0,180);
                surface.sharedMaterial=Cloth(id);
            }
            else
            {
                bool low=tier==2;
                frame.transform.localScale=Vector3.one;
                frame.transform.localRotation=Quaternion.identity;
                frame.sharedMesh=WorkshopLibrary.Object("Construction "+stage+(low?" far":""),
                    ()=>Frame(stage,low));
                shadow.sharedMesh=stage>0&&tier<2?frame.sharedMesh:null;
                surface.sharedMaterial=Accessories(false);
            }
        }

        static Mesh Frame(int stage,bool low)
        {
            var s=new Sculpt(low);
            const int Oak=0xa85a2a, Sap=0xde9444, Light=0xebb974, Dark=0x713925;
            const float edge=1.27f;
            void Beam(Vector3 from,Vector3 to,float thick,int color)
            {
                var size=V(thick,thick,(to-from).magnitude+thick*.46f);
                var q=Quaternion.LookRotation(to-from,Abs((to-from).normalized.y)>.91f?Z:Y);
                s.Panel((from+to)*.5f,size,color,q);
                if(low||thick<.09f)return;
                Vector3 rim=q*V(thick*.47f,thick*.48f,0);
                s.Band(from+rim,to+rim,.009f,Light,5);
            }
            void Pile(Vector3 basePoint)
            {
                for(int i=0;i<3;i++)
                {
                    Vector3 a=basePoint+V(i==2?0:(i-.5f)*.21f,i==2?.29f:.115f,-.56f+i*.027f);
                    s.Turn(a,a+Z*1.1f,.10f,.093f,i==1?Dark:Oak);
                    if(low)continue;
                    s.Band(a-Z*.005f,a,.087f,Light);
                    s.Band(a-Z*.008f,a,.044f,Sap);
                    for(int j=0;j<2;++j)s.Band(a+Z*(.18f+j*.71f),a+Z*(.217f+j*.71f),.105f,Hide);
                }
            }
            // Survey stakes and sagging tie lines follow the three by three plot.
            for(int i=0;i<4;i++)
            {
                var p=Q(0,90*i)*V(edge,.43f,edge);
                var b=Q(0,90)*p;
                s.Turn(p-Y*.5f,p,.061f,.048f,stage==0?Blue:Dark,7);
                s.Band(p-Y*.053f,p+Y*.01f,.056f,Gold,7);
                if(stage<2)
                {
                    var a=p-Y*.11f; b-=Y*.11f;
                    s.Cord(.018f,stage==0?Jade:Linen,a,Vector3.Lerp(a,b,.5f)-Y*.074f,b);
                    for(int j=1;j<6;j++)
                    {
                        var k=Vector3.Lerp(a,b,j/6f)-Y*(.074f*(1-Abs(j-3)/3f));
                        s.Leaflet(k,k-Y*.146f,b-a,.049f,Blue,.32f);
                    }
                }
            }
            if(stage==0)
            {
                for(int i=0;i<4;i++)
                {
                    float v=Lerp(-edge,edge,i/3f);
                    s.Band(V(v,.048f,edge),V(v,.048f,-edge),.014f,Ice,6);
                    s.Band(V(-edge,.048f,v),V(edge,.048f,v),.014f,Ice,6);
                }
                s.Cord(.036f,Gold,V(-.27f,.078f,-1.37f),V(0,.078f,-1.12f),V(.27f,.078f,-1.37f));
                s.Panel(V(.68f,.09f,.36f),V(.52f,.1f,.46f),Blue,Q(0,14));
                for(int j=0;j<2;++j)s.Band(V(.42f,.167f,.18f+j*.36f),V(.97f,.167f,.18f+j*.36f),.05f,Linen);
                Pile(V(-.78f,0,.16f));
            }
            else
            {
                for(int i=0;i<12;i++)
                {
                    float x=-1.21f+i*.22f;
                    s.Panel(V(x,.06f,0),V(.211f,.142f,2.45f+.055f*Sin(30*i)),i%3==0?Oak:i%2==0?Honey:Sap);
                    if(!low)for(int j=-1;j<=1;j+=2)s.Band(V(x,.128f,j*1.105f),V(x,.144f,j*1.105f),.017f,Iron,6);
                }
                Pile(V(-.68f,.128f,.14f));
                // Low trestle at the real southern work face under the hammer.
                for(int d=-1;d<=1;d+=2)
                {
                    Beam(V(.41f*d,.04f,-.93f),V(.41f*d,.55f,-1.16f),.084f,Dark);
                    Beam(V(.41f*d,.04f,-1.34f),V(.41f*d,.55f,-1.16f),.084f,Dark);
                }
                Beam(V(-.68f,.56f,-1.16f),V(.68f,.56f,-1.16f),.17f,Oak);
                s.Panel(V(.057f,BenchTop-.0425f,-BenchDepth(.057f)),V(1.19f,.085f,.16f),Light,Q(0,5));
                if(stage>=2)for(int d=-1;d<=1;d+=2)
                {
                    float x=d*1.09f;
                    for(int j=-1;j<=1;j+=2)
                    {
                        var foot=V(x,.1f,j*1.065f);
                        Beam(foot,foot+Y*1.26f,.154f,Oak);
                        for(int k=0;k<2;k++)
                        {
                            var mid=foot+Y*(.16f+k*.94f);
                            s.Panel(mid,V(.168f,.068f,.168f),Iron);
                            if(!low)s.Oval(mid-Z*.087f,.021f,Amber);
                        }
                        if(stage>=3)Beam(foot+Y*.86f,foot+Y*1.28f-Z*(j*.45f),.094f,Honey);
                    }
                    Beam(V(x,1.32f,-1.2f),V(x,1.32f,1.2f),.154f,Dark);
                    if(stage>=3)
                    {
                        for(int j=0;j<5;j++)Beam(V(x,.22f+.175f*j,-1),V(x,.22f+.175f*j,1),.167f,j%2==0?Honey:Oak);
                        Beam(V(-1.13f,1.3f,d*1.05f),V(1.13f,1.3f,d*1.05f),.15f,Dark);
                    }
                    if(stage>=4)for(int j=-1;j<=1;j++)
                    {
                        var eave=V(d*1.31f,1.23f,j*1.06f);
                        var ridge=V(0,1.985f,j*1.06f);
                        Beam(eave,ridge,.146f,Oak);
                        if(stage==5&&j!=1)for(int k=0;k<4;k++)
                        {
                            var at=Vector3.Lerp(eave,ridge,.11f+.244f*k)+V(.056f*d,.085f,.53f);
                            s.Panel(at,V(.406f,.074f,1.057f),k%2==0?Navy:Blue,Q(0,0,-30*d));
                        }
                    }
                }
                if(stage>=4)Beam(V(0,1.99f,-1.24f),V(0,1.99f,1.24f),.16f,Honey);
            }
            return s.Finish("Lumber Shed "+stage);
        }
    }
}
