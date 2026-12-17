using UnityEngine;
using Ascension.Settlers;
using static UnityEngine.Mathf;
using static Ascension.Workshop.Sculpt;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    // Only the simulation owns the clearing and its single delivery door. This
    // rig reads the saved deployment countdown, even after a mid-roll reload.
    internal sealed class SettlementWagon
    {
        readonly Transform root;
        readonly Transform[] skeleton;
        readonly Vector3 clearing;
        readonly SkinnedMeshRenderer renderer;
        readonly ArtRig rig;
        int detail=-1;

        public SettlementWagon(Transform owner,Vector3 center)
        {
            clearing=center;
            rig=Get("Crown-B01");
            root=Child(owner,"B01 • Settlement wagon");
            root.rotation=Q(0,171);
            root.localScale=Vector3.one*1.91f;
            var contact=Footing.Create(root,true,.565f);
            contact.localScale=V(.49f,1,.63f);
            skeleton=new Transform[rig.joints.Length];
            for(int i=0;i<skeleton.Length;i++)
            {
                var parent=i==0?root:skeleton[rig.parents[i]];
                skeleton[i]=Child(parent,rig.joints[i]);
                skeleton[i].localPosition=rig.bind[i]-(i==0?O:rig.bind[rig.parents[i]]);
            }
            renderer=Child(root,"Road kit").gameObject.AddComponent<SkinnedMeshRenderer>();
            Settings(renderer);
            renderer.skinnedMotionVectors=false;
            renderer.sharedMaterial=Cloth("Crown-Workshop");
            renderer.bones=skeleton;
            renderer.rootBone=skeleton[0];
            Sunlight.Project(root,skeleton,rig.detail[2]);
        }

        public void Update(int remaining,float clock,float distance)
        {
            int level=distance<10?0:distance<24?1:2;
            if(detail!=level)
            {
                detail=level;
                renderer.sharedMesh=rig.detail[detail];
                renderer.localBounds=new Bounds(Y*.48f,V(1.2f,1.2f,1.95f));
            }
            float phase=remaining<=0?0:1-(remaining-Mathf.Repeat(clock/Settlement.Step,1))/Settlement.DeployDuration;
            float travel=SmoothStep(0,.205f,phase*1.58f);
            root.position=clearing+root.forward*((travel-.224f)*root.localScale.z);
            var roll=Q(travel/.17f*Rad2Deg);
            skeleton[1].localRotation=skeleton[2].localRotation=roll;
            skeleton[4].localRotation=Q(Sin(clock*3.75f)*2+Sin(phase*PI*4)*9*Sin(PI*phase));
            float stow=SmoothStep(0,1,(phase-.42f)*1.8f);
            skeleton[3].localScale=V(1,1-.60f*stow,1-.87f*stow);
            skeleton[3].localPosition=rig.bind[3]-Z*(.36f*stow);
        }

        public void Release()
        {
            root.gameObject.SetActive(false);
            Drop(root.gameObject);
        }
    }
}
