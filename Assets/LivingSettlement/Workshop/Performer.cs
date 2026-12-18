using UnityEngine;
using Ascension.Settlers;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    public struct Motion
    {
        public const float CutHeight=.554f;
        public ActionPose action;
        public Goods load;
        public float time, cycle, fraction, reach, turn, contactY;
        public bool walking,running,drill,grain;
        // Distances are fractions of the rendered height for a complete gait cycle.
        public static float CycleLength(bool run,bool laden)=>run?1.18f:laden?.64f:.752f;
        public static float Plant(bool run)=>run?.355f:.5f;
        public static float HoofPlant(bool run)=>run?.42f:.59f;
        public static float HoofStroke(bool run)=>run?.346f:.236f;
        public Motion(ActionPose action,float time,float cycle=0,float fraction=0,Goods load=Goods.None)
        {
            this.action=action; this.time=time; this.cycle=cycle; this.fraction=fraction; this.load=load;
            reach=.62f; contactY=action==ActionPose.Chop?CutHeight:.436f; turn=0;drill=false;grain=false;
            running=action==ActionPose.Run;
            walking=action is ActionPose.Run or ActionPose.Walk or ActionPose.Carry or ActionPose.Turn;
        }
    }

    // Visual-only skeleton. Rest spaces have parallel axes. Two-bone solutions are
    // computed in character coordinates so they never feed back into pathfinding.
    public sealed partial class Performer
    {
        public readonly Transform root;
        readonly bool live;
        SkinnedMeshRenderer body;
        readonly SkinnedMeshRenderer[] liveBodies;
        SkinnedMeshRenderer projection;
        public SkinnedMeshRenderer Skin=>body;
        public int Detail { get; private set; }=-1;
        public Costume outfit { get; private set; }
        public ActionPose Action {get;private set;}
        public Transform[] Bones=>joints;
        public ArtRig Rig=>rig;
        ArtRig rig;
        Transform[] joints;
        Vector3[] bind, pos;
        Quaternion[] rot, from;
        Quaternion grip, offGrip, back;
        Vector3 previousRoot;
        float transition=-1, last=-1;
        Goods cargo;
        bool grain;
        Transform rightTool,leftTool, pack, fruit, bundle, glass, twig, cape;
        Transform accessories;

        public Performer(Transform root,Costume costume,bool live=false)
        {
            this.root=root;this.live=live;
            if (live) liveBodies=new SkinnedMeshRenderer[3];
            Dress(costume);
        }

        static void Retire(SkinnedMeshRenderer skin)
        {
            if (!skin) return;
            skin.gameObject.SetActive(false);
            Drop(skin.gameObject);
        }

        // A role event or reset can arrive after the current frame's skinning
        // work has been queued. Never put a different vertex layout into a
        // queued field renderer. A person keeps at most three detail levels
        // of their current outfit. The gallery has no live role events.
        void Wear(int lod)
        {
            if (live)
            {
                if (body && body!=liveBodies[lod]) body.gameObject.SetActive(false);
                body=liveBodies[lod];
            }
            if (!body)
            {
                body=Child(root,"Work clothes").gameObject.AddComponent<SkinnedMeshRenderer>();
                Settings(body);
                body.updateWhenOffscreen=false;
                body.skinnedMotionVectors=false;
                body.bones=joints;
                body.rootBone=joints[0];
                if (live) liveBodies[lod]=body;
            }
            if (body.sharedMesh!=rig.detail[lod]) body.sharedMesh=rig.detail[lod];
            body.localBounds=new Bounds(Y*.48f,V(1.7f,1.8f,2));
            body.quality=lod==2?SkinQuality.Bone2:SkinQuality.Bone4;
            body.sharedMaterial=Cloth(Mechanism?"Crown-Workshop":rig.name);
            body.SetPropertyBlock(outfit.Palette(live));
            if (!body.gameObject.activeSelf) body.gameObject.SetActive(true);
            if (projection) projection.enabled=lod<2;
        }

        public void Dress(Costume costume)
        {
            outfit=costume;
            var next=Get(costume.asset);
            if (live && rig!=next)
            {
                for(int i=0;i<liveBodies.Length;i++)
                {
                    Retire(liveBodies[i]);
                    liveBodies[i]=null;
                }
                Retire(projection);
                projection=body=null;
            }
            if(rig==null || next.joints.Length!=rig.joints.Length)
            {
                if (!live && body) { Retire(body);body=null; }
                if(joints!=null)Drop(joints[0].gameObject);
                int count=next.joints.Length;
                joints=new Transform[count];pos=new Vector3[count];
                rot=new Quaternion[count];from=new Quaternion[count];
                for(int i=0;i<count;i++)
                {
                    joints[i]=Child(i==0?root:joints[next.parents[i]],next.joints[i]);
                    rot[i]=Quaternion.identity;
                }
                last=-1;
            }
            rig=next;
            bind=next.bind;
            for(int i=0;i<joints.Length;++i)
                joints[i].localPosition=bind[i]-(i==0?O:bind[rig.parents[i]]);
            if(live && !projection && Sunlight.Ink) projection=Sunlight.Project(root,joints,rig.detail[2]);
            Wear(Detail<0 ? live?1:0 : Detail);
            Detail=-1;
            cargo=(Goods)(-1);
        }

        public void Restart()
        {
            last=transition=-1;
        }

        void Solve(int i,Vector3 goal,Vector3 pole)
        {
            var baseA=bind[i+1]-bind[i];
            var baseB=bind[i+2]-bind[i+1];
            float a=baseA.magnitude,b=baseB.magnitude;
            Vector3 delta=goal-pos[i];
            float d=Clamp(delta.magnitude,Abs(a-b)+.0002f,a+b-.0002f);
            Vector3 dir=delta.sqrMagnitude>.000001f?delta.normalized:Vector3.down;
            Vector3 up=Vector3.ProjectOnPlane(pole,dir).normalized;
            float mid=(a*a-b*b+d*d)/(2*d);
            Vector3 reach=dir*mid+up*Sqrt(Max(0,a*a-mid*mid));
            pos[i+1]=pos[i]+reach;pos[i+2]=pos[i]+dir*d;
            rot[i]=Quaternion.FromToRotation(baseA,reach);
            rot[i+1]=Quaternion.FromToRotation(baseB,dir*d-reach);
        }

        void StartJoint(int i,Quaternion rel)
        {
            int p=rig.parents[i];
            pos[i]=pos[p]+rot[p]*(bind[i]-bind[p]);
            rot[i]=rot[p]*rel;
        }

        void Step(int i,int sign,float phase,float stride,float rise,float squat,float lean,bool running)
        {
            StartJoint(i,Quaternion.identity);
            float u=Repeat(phase+(sign<0?.5f:0),1);
            // Stance cancels root travel along a straight route. Return the foot
            // through the air. A stationary worker always plants both feet.
            float plant=Motion.Plant(running);
            float recovery=Clamp01((u-plant)/(1-plant));
            float gait=u<plant?1-2*u/plant:-Cos(recovery*PI);
            float lift=rise>0?Sin(PI*recovery):0;
            float heel=lift*rise;
            float angle=lift*Lerp(34,-15,recovery)*(running?1.7f:1);
            Vector3 ankle=bind[i+2];
            float width=(Abs(ankle.x)-.088f)*.75f;
            ankle.x-=sign*(width-squat*.011f);
            ankle.z+=gait*stride+(stride>0?0:sign*(lean*.038f+.023f));
            ankle.y+=heel+Max(0,angle*.0008f);
            Solve(i,ankle,V(.17f*sign,0,1));
            rot[i+2]=Q(angle,sign*6,0);
            StartJoint(i+3,Q(-Max(0,angle)*.68f));
        }

        void Reach(int i,int sign,Vector3 palm,float gripStrength,float outwards)
        {
            StartJoint(i,Quaternion.identity);
            Vector3 axis=(palm-pos[i]).normalized;
            float length=(bind[i+3]-bind[i+2]).magnitude;
            Vector3 wrist=palm-axis*length*.58f;
            Solve(i,wrist,V(sign*(.42f+outwards),-.58f,-1));
            Vector3 tip=bind[i+3]-bind[i+2];
            var direction=Vector3.Slerp(axis,(pos[i+2]-pos[i+1]).normalized,.24f);
            var wristPose=Quaternion.FromToRotation(tip,direction);
            if(rig.bind.Length!=21)
            {
                rot[i+2]=wristPose*Q(4*gripStrength,0,-16*sign*gripStrength);
                StartJoint(i+3,Q(21*gripStrength,0,-86*sign*gripStrength));
                return;
            }
            // The axis across the knuckles is different for every exported A pose.
            // Twist toward the shaft, folding the fingers toward the thumb in that
            // plane. A diagonal grip leaves the wrist free at the end of a stroke.
            var across=Vector3.Cross(tip.normalized,sign*X).normalized;
            Vector3 handle=(i==5?grip:offGrip)*Y;
            if(i==13 && outfit.role is "Miner" or "Fisher" or "Grove Tender")handle=offGrip*X;
            if(cargo!=Goods.None)handle=Y;
            var baseAxis=wristPose*across;
            var side=Vector3.Cross(direction,baseAxis);
            float cosine=Vector3.Dot(baseAxis,handle),sine=Vector3.Dot(side,handle);
            float spin=Atan2(2*sine*cosine,.59f+cosine*cosine-sine*sine)*Rad2Deg*.5f;
            float strength=InverseLerp(.32f,.91f,gripStrength);
            rot[i+2]=Quaternion.AngleAxis(Clamp(spin,-54,54)*strength,direction)*wristPose;
            StartJoint(i+3,Quaternion.AngleAxis(-Lerp(13,outfit.female?116:outfit.woodlandTrade?133:119,strength),across));
        }

        // Correct for the distance between this particular rig's wrist and its
        // closed fist. Never stretch the bone chain to meet an impossible grip.
        void Hold(int index,int side,Vector3 wanted,float flare)
        {
            var goal=wanted;
            for(int i=0;i<4;i++)
            {
                Reach(index,side,goal,.96f,flare);
                int hand=index+2;
                var offset=wanted-GripCenter(hand,pos[hand],rot[hand]);
                if(offset.sqrMagnitude<.00000004f)break;
                goal+=offset;
            }
        }

        internal static Vector3 Edge(bool axe)=>axe?V(0,.331f,.118f):V(0,.298f,.099f);

        public void Play(Motion m,int lod=0)
        {
            lod=Clamp(lod,0,rig.detail.Length-1);
            bool refresh=Detail!=lod || cargo!=m.load || grain!=m.grain;
            if(refresh)
            {
                bool accessoriesChanged=Detail<0 || (Detail==2)!=(lod==2) || cargo!=m.load || grain!=m.grain;
                if (Detail!=lod) Wear(lod);
                Detail=lod;
                cargo=m.load;
                grain=m.grain;
                if(accessoriesChanged)
                {
                    if(!Mechanism) Equip();
                    else if(accessories){accessories.gameObject.SetActive(false); Drop(accessories.gameObject); accessories=null;}
                }
            }
            if(Mechanism){Action=m.action;Rehearse(m);return;}
            if(last>=0 && m.time>last && m.time-last<.23f && Action!=m.action)
            {
                for(int j=0;j<joints.Length;j++)from[j]=joints[j].localRotation;
                previousRoot=joints[0].localPosition;
                transition=m.time;
            }
            if(m.time<last||m.time-last>=.23f||(m.time==last&&Action!=m.action))transition=-1;
            Action=m.action;
            float t=m.time;
            if(Tree||Centaur||Sprite||Mounted)
            {
                GrovePose(m);
                Finish(m,0,0,0,0);
                return;
            }
            float phase=m.cycle;
            bool running=m.running;
            bool chop=Action==ActionPose.Chop;
            bool making=Action==ActionPose.Build;
            bool gather=Action==ActionPose.Gather;
            bool scan=Action==ActionPose.Scout;
            bool pick=Action==ActionPose.Pickup;
            bool dump=Action==ActionPose.Deposit;
            float take=pick?Sin(Clamp01(m.fraction)*PI):0;
            float put=dump?Sin(Clamp01(m.fraction)*PI):0;
            float walk=m.walking?1:0;
            float breath=Sin(3.3f*t+outfit.person*1.2f);
            float wave=Cos(phase*PI*2)*walk;
            float bob=Abs(Sin(phase*PI*2))*walk;
            float explore=scan?Sin(t*1.92f):0;
            float work=m.fraction*2*PI;
            float pull=chop||making?SmoothStep(0,1,Clamp01((m.fraction-.28f)/.245f))*(1-SmoothStep(0,1,Clamp01((m.fraction-.59f)/.41f))):0;
            float drive=gather?(.55f+.45f*Cos(work)):0;
            float effort=Max(Max(take,put),Max(pull,drive));
            float squat=.092f*take+.045f*put+(making?.046f:0)+.038f*pull+(gather?.052f+.053f*drive:0);
            float stride=walk*Motion.CycleLength(running,m.load!=Goods.None)*Motion.Plant(running)*.5f;
            float lean=(running?13:walk*5)+(m.load!=Goods.None?8:0)+take*31+put*22+(gather?21+drive*13:0)+pull*22+(making?11:0);
            float twist=(chop||making?Lerp(24,-16,pull):0)-wave*8+explore*21+m.turn*14;
            if(Action==ActionPose.Engage)
            {
                bool bow=outfit.role is "Dryad" or "Longbowman";
                float draw=DrawWeight(m.fraction),impact=ImpactWeight(m.fraction);
                lean+=bow?3*draw:15*impact-4*draw;
                twist+=bow?-27*draw:24*draw-43*impact;
                squat+=.022f*draw;
                effort=Max(effort,impact);
            }
            float ease=Action==ActionPose.Wait?1:0;
            float sway=Sin(t*1.7f+outfit.person*.87f);
            float flight=.5f-.5f*Cos(4*PI*(phase-Motion.Plant(true)*.5f));
            // Keep the pelvis down until the stance leg has unloaded.
            float arc=flight*flight*flight;
            float vertical=running?.076f*arc*arc-.074f:.034f*bob-.044f;
            pos[0]=bind[0]+V(.012f*wave+.007f*sway*(1-walk),
                -.020f-squat+walk*vertical+breath*.0023f,
                -.025f*effort);
            rot[0]=Q(lean*.15f,6*wave+twist*.16f,walk*wave*3+(1-walk)*sway*1.4f);
            StartJoint(1,Q(lean*.48f,twist*.43f,-wave*3));
            StartJoint(2,Q(lean*.37f-breath*.93f,twist*.41f,-wave*3+ease*2));
            StartJoint(3,Q(-lean*.28f,explore*8,0));
            StartJoint(4,Q(-lean*.32f+breath*1.6f+(gather?18:0)+ease*9,
                (1-walk)*(sway*(6+ease*19))+explore*11-wave*1.6f,m.turn*-9+breath*2));
            Step(9,1,phase,stride,walk*(running?.122f:.072f),squat,effort,running);
            Step(17,-1,phase,stride,walk*(running?.122f:.072f),squat,effort,running);

            float hang=outfit.female?.167f:.189f;
            float drop=outfit.female?.478f:.455f;
            float swing=(running?.152f:.119f)*wave;
            float pumped=running?.094f:0;
            float shift=(1-walk)*sway*.013f;
            Vector3 a=V(hang+shift,drop+pumped-.015f*wave,.078f+pumped-swing);
            Vector3 b=V(-hang+shift,drop+pumped+.015f*wave,.078f+pumped+swing);
            grip=Q(21+26*wave,0,-6);
            offGrip=Q(49-21*wave,0,11);
            back=Q(9+breath*1.3f,0,-3*wave);
            bool axe=outfit.role=="Lumberjack", mallet=outfit.role=="Builder", ranger=outfit.role=="Ranger";
            if((axe||mallet)&&m.load==Goods.None)
            {
                a=V(hang+.012f,.614f+.019f*bob,.163f-.026f*wave);
                grip=Quaternion.LookRotation(V(1,.34f,.29f),V(.09f,.65f+.062f*wave,-.77f));
                if(mallet){ b+=V(-.011f,.038f,.043f);offGrip=Q(70-wave*13,0,5); }
            }
            if(chop||making)
            {
                float lift=Sin(PI*Clamp01(m.fraction/.47f));
                // Aim the *edge*, not the centre of the hand, at the timber.
                var strike=making?Q(90):Q(64,0,-7);
                var goal=V(making?.1f:0,m.contactY,m.reach)-strike*Edge(chop);
                a=Vector3.Lerp(V(making?.175f:.111f,.775f+lift*.093f,.182f),goal,pull);
                grip=Quaternion.Slerp(Q(-12-lift*18,-24,-19),strike,pull);
                if(chop)
                {
                    offGrip=grip;
                    b=a-grip*Y*.102f;
                }
            }
            if(gather||pick||dump)
            {
                float weight=gather?drive:Max(take,put);
                a=V(.09f+.061f*Sin(work),Lerp(.51f,.242f,weight),.235f+.158f*weight);
                b=V(-.158f,Lerp(.525f,.364f,weight),.254f+.079f*weight);
                grip=Q(24+weight*58,0,-12);
            }
            if(ranger&&cargo==Goods.None)
            {
                b=V(-.197f,.497f,.183f+.033f*wave);
                offGrip=Q(19-6*wave,18,63);
                if(scan)a=pos[4]+rot[4]*(outfit.rank>1?V(.059f,.073f,.17f):V(.111f,.155f,.102f));
            }
            if(twig&&!gather){a=V(.178f,.542f,.177f-wave*.036f);}
            if(outfit.role=="Grove Tender")
            {
                a=V(.232f,.567f,.193f); grip=Q(2,0,-13);
                b=V(-.198f,.519f,.111f);offGrip=Q(0,0,0);
            }
            if(outfit.role=="Dryad")
            {
                b=V(-.178f,.578f,.219f);offGrip=Q(11,9,34);
                a=V(.197f,.541f,.171f);grip=Q(84,-31,-11);
            }
            ArmPose(ref a,ref b,wave,t);
            if(outfit.resource && cargo==Goods.None)HoldTools(ref a,ref b,wave,t);
            if(m.drill)Practice(ref a,ref b,t);
            if(Action==ActionPose.Engage)FieldArms(ref a,ref b,m.fraction);
            if(cargo!=Goods.None)CarryTargets(m,cargo==Goods.Wood,out a,out b);
            else if(pick&&outfit.role is "Lumberjack" or "Gatherer")
            {
                // Approach the two handles before a load is sealed. Until that
                // tick there is no bundle or fruit to show on the worker.
                CarryTargets(m,outfit.role=="Lumberjack",out var x,out var y);
                float grasp=SmoothStep(0,1,InverseLerp(.16f,.57f,m.fraction));
                a=Vector3.Lerp(a,x,grasp); b=Vector3.Lerp(b,y,grasp);
            }
            if(chop&&axe||making&&mallet||cargo!=Goods.None||pick)Hold(5,1,a,effort);
            else Reach(5,1,a,scan&&outfit.rank==1?0:rightTool||twig||cargo!=Goods.None||scan?.96f:.24f,effort);
            if(chop&&axe||cargo!=Goods.None||pick)Hold(13,-1,b,effort);
            else Reach(13,-1,b,leftTool||chop||cargo!=Goods.None?.96f:.25f,effort);
            if(scan&&outfit.rank==1)
                rot[7]=Quaternion.FromToRotation(bind[8]-bind[7],rot[4]*V(-1,.05f,.08f));

            Finish(m,bob,put,take,explore);
        }

        void Finish(Motion m,float bob,float put,float take,float explore)
        {
            float t=m.time;
            float mix=transition<0?1:SmoothStep(0,1,Clamp01((t-transition)/.145f));
            joints[0].localPosition=Vector3.Lerp(previousRoot,pos[0],mix);
            for(int i=0;i<joints.Length;i++)
            {
                Quaternion q=i==0?rot[i]:Quaternion.Inverse(rot[rig.parents[i]])*rot[i];
                joints[i].localRotation=mix>=1?q:Quaternion.Slerp(from[i],q,mix);
            }
            if(mix<1&&cargo!=Goods.None)
            {
                // Blending the rotations of the two arms independently would
                // let them slide off a rigid load. Solve from the blended chest.
                pos[2]=root.InverseTransformPoint(joints[2].position);
                rot[2]=Quaternion.Inverse(root.rotation)*joints[2].rotation;
                CarryTargets(m,cargo==Goods.Wood,out var a,out var b);
                Hold(5,1,a,Max(put,take)); Hold(13,-1,b,Max(put,take));
                for(int arm=5;arm<=13;arm+=8)
                for(int k=arm;k<arm+4;k++)
                    joints[k].localRotation=Quaternion.Inverse(rot[rig.parents[k]])*rot[k];
            }
            ShowEquipment(m,bob,put,take,explore);
            last=t;
        }
    }
}
