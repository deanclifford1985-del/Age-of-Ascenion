using UnityEngine;
using Ascension.Settlers;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    public struct Motion
    {
        public ActionPose action;
        public Goods load;
        public float time, cycle, fraction, reach, turn;
        public bool walking,drill;
        public Motion(ActionPose action,float time,float cycle=0,float fraction=0,Goods load=Goods.None)
        {
            this.action=action; this.time=time; this.cycle=cycle; this.fraction=fraction; this.load=load;
            reach=.62f; turn=0;drill=false;
            walking=action is ActionPose.Run or ActionPose.Walk or ActionPose.Carry or ActionPose.Turn;
        }
    }

    // Visual-only skeleton. Rest spaces have parallel axes. Two-bone solutions are
    // computed in character coordinates so they never feed back into pathfinding.
    public sealed partial class Performer
    {
        public readonly Transform root;
        readonly bool live;
        readonly SkinnedMeshRenderer body;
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
        Transform rightTool,leftTool, pack, fruit, bundle, glass, twig, cape;
        Vector3 packHome;
        Quaternion packTilt;
        Transform accessories;

        public Performer(Transform root,Costume costume,bool live=false)
        {
            this.root=root;this.live=live;
            body=Child(root,"Work clothes").gameObject.AddComponent<SkinnedMeshRenderer>();
            Settings(body);
            body.updateWhenOffscreen=false;
            body.skinnedMotionVectors=false;
            body.quality=SkinQuality.Bone4;
            Dress(costume);
        }

        public void Dress(Costume costume)
        {
            outfit=costume;
            var next=Get(costume.asset);
            if(rig==null || next.joints.Length!=rig.joints.Length)
            {
                if(joints!=null)Drop(joints[0].gameObject);
                int count=next.joints.Length;
                joints=new Transform[count];pos=new Vector3[count];
                rot=new Quaternion[count];from=new Quaternion[count];
                for(int i=0;i<count;i++)
                {
                    joints[i]=Child(i==0?root:joints[next.parents[i]],next.joints[i]);
                    rot[i]=Quaternion.identity;
                }
                body.bones=joints; body.rootBone=joints[0];
                if(live&&Sunlight.Ink)
                {
                    if(projection)Drop(projection.gameObject);
                    projection=Sunlight.Project(root,joints,next.detail[2]);
                }
                last=-1;
            }
            rig=next;
            bind=next.bind;
            for(int i=0;i<joints.Length;++i)
                joints[i].localPosition=bind[i]-(i==0?O:bind[rig.parents[i]]);
            if(projection)projection.sharedMesh=next.detail[2];
            body.sharedMaterial=Cloth(Mechanism?"Crown-Workshop":next.name);
            body.SetPropertyBlock(costume.Palette(live));
            body.localBounds=new Bounds(Y*.48f,V(1.6f,1.7f,1.8f));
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
            float gait=u<.5f ? 1-u*4 : -Cos((u-.5f)*2*PI);
            float lift=Sin(PI*Clamp01((u-.5f)*2));
            float heel=lift*rise;
            float angle=lift*Lerp(34,-15,(u-.5f)*2)*(running?1.7f:1);
            Vector3 ankle=bind[i+2];
            float width=(Abs(ankle.x)-.088f)*.75f;
            ankle.x-=sign*(width-squat*.011f);
            ankle.z+=gait*stride+sign*(lean*.038f+.023f);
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

        public void Play(Motion m,int lod=0)
        {
            lod=Clamp(lod,0,rig.detail.Length-1);
            bool refresh=Detail!=lod || cargo!=m.load;
            if(refresh)
            {
                bool accessoriesChanged=Detail<0 || (Detail==2)!=(lod==2) || cargo!=m.load;
                Detail=lod;
                body.sharedMesh=rig.detail[lod];
                if(projection)projection.enabled=lod<2;
                body.localBounds=new Bounds(Y*.48f,V(1.7f,1.8f,2));
                body.quality=lod==2?SkinQuality.Bone2:SkinQuality.Bone4;
                cargo=m.load;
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
            bool running=Action==ActionPose.Run;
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
            float stride=walk*(running?.213f:m.load!=Goods.None?.115f:.151f);
            float lean=(running?13:walk*5)+(m.load!=Goods.None?8:0)+take*31+put*22+(gather?21+drive*13:0)+pull*22+(making?11:0);
            float twist=(chop||making?Lerp(24,-16,pull):0)-wave*8+explore*21+m.turn*14;
            float ease=Action==ActionPose.Wait?1:0;
            float sway=Sin(t*1.7f+outfit.person*.87f);
            pos[0]=bind[0]+V(.012f*wave+.007f*sway*(1-walk),
                -.020f-squat+walk*(bob*(running?.073f:.034f)-(running?.063f:.038f))+breath*.0023f,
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
                a=Vector3.Lerp(V(.175f,.775f+lift*.093f,.182f),
                    V(making?.101f:.03f,making?.344f:.486f,Clamp(m.reach-.334f,.244f,.314f)),pull);
                grip=Q(Lerp(-12-lift*18,making?110:98,pull),Lerp(-24,6,pull),Lerp(-19,-5,pull));
                if(chop)b=a-grip*Y*.10f-X*.024f;
            }
            if(gather||pick||dump)
            {
                float weight=gather?drive:Max(take,put);
                a=V(.09f+.061f*Sin(work),Lerp(.51f,.242f,weight),.235f+.158f*weight);
                b=V(-.158f,Lerp(.525f,.364f,weight),.254f+.079f*weight);
                grip=Q(24+weight*58,0,-12);
            }
            if(cargo!=Goods.None&&!dump)
            {
                a=V(.116f,.69f+.02f*bob,.127f);
                b=V(-.116f,.677f,.126f);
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
            Reach(5,1,a,scan&&outfit.rank==1?0:rightTool||twig||cargo!=Goods.None||scan?.96f:.24f,effort);
            Reach(13,-1,b,leftTool||chop||cargo!=Goods.None?.96f:.25f,effort);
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
            ShowEquipment(m,bob,put,take,explore);
            last=t;
        }
    }
}
