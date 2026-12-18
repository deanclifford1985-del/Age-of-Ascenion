using UnityEngine;
using static Ascension.Workshop.Sculpt;
using static UnityEngine.Mathf;

namespace Ascension.Workshop
{
    public sealed partial class Performer
    {
        bool Tree=>outfit.role is "Treewalker" or "Ancient Treewalker" or "Bark Guardian";
        bool Centaur=>outfit.role is "Centaur" or "Elder Centaur";
        bool Sprite=>outfit.role=="Sprite";
        bool AncientIV=>outfit.role=="Ancient Treewalker" && outfit.rank==4;
        Transform wingR,wingL,flanks;
        void GrovePose(Motion m)
        {
            float t=m.time;
            float beat=m.cycle*PI*2;
            float breath=Sin(t*2.2f);
            float beatWeight=m.walking?1:0;
            float walk=Sin(beat)*beatWeight;
            float stride=Cos(beat)*beatWeight;
            float look=Sin(t*1.3f);
            bool run=Action==ActionPose.Run;
            float draw=Action==ActionPose.Engage?DrawWeight(m.fraction):0;
            float hit=Action==ActionPose.Engage?ImpactWeight(m.fraction):0;
            grip=offGrip=Quaternion.identity;
            if(Centaur||Mounted)
            {
                pos[0]=bind[0]+V(.005f*stride,.005f*breath-.019f+beatWeight*(Abs(walk)*.024f-.016f),0);
                rot[0]=Q(walk*2.2f,0,stride*1.2f);
                // The four legs have different segment lengths. A symmetric
                // stroke about an already outstretched bind pose overextends
                // the leading foot. Centre travel below each shoulder/hip and
                // lower the barrel to the most restrictive chain before IK.
                var soles=rig.soleHeights[Detail];
                Vector3 FootGoal(int i,float phase,float floor,out float lift)
                {
                    float angle=Repeat(m.cycle+phase,1);
                    float plant=Motion.HoofPlant(run);
                    float step=angle<plant?1-2*angle/plant:-Cos(PI*(angle-plant)/(1-plant));
                    lift=Sin(PI*Clamp01((angle-plant)/(1-plant)))*beatWeight;
                    var goal=bind[i+2];
                    goal.y+=lift*(run?.137f:.067f)-floor;
                    goal.z+=beatWeight*(bind[i].z-goal.z+step*Motion.HoofStroke(run)*.5f);
                    var hip=pos[0]+rot[0]*(bind[i]-bind[0]);
                    float reach=(bind[i+1]-bind[i]).magnitude+(bind[i+2]-bind[i+1]).magnitude-.0006f;
                    float dx=hip.x-goal.x,dz=hip.z-goal.z;
                    float high=goal.y+Sqrt(Max(0,reach*reach-dx*dx-dz*dz));
                    pos[0].y-=Max(0,hip.y-high);
                    return goal;
                }
                var right=FootGoal(9,0,soles.x,out float frontR);
                var left=FootGoal(17,run?.17f:.5f,soles.y,out float frontL);
                var backRight=FootGoal(21,run?.55f:.68f,soles.z,out float rearR);
                var backLeft=FootGoal(25,run?.71f:.18f,soles.w,out float rearL);
                StartJoint(1,Q((run?11:3)+16*hit-9*draw,4*stride+10*draw-14*hit));
                StartJoint(2,Q(-breath*1.8f,-4*stride,1.4f*look));
                StartJoint(3,Q(-1,look*5));
                StartJoint(4,Q(breath*2,look*14));
                StartJoint(29,Q(-9+breath*8,12*Sin(t*2.89f),0));
                StartJoint(30,Q(7*Sin(t*3.21f),12*Sin(t*2.89f-1),0));
                StartJoint(31,Q(-3*breath+walk*8,4*look));
                if(Mounted)
                {
                    StartJoint(32,Q(2.3f*breath-3.5f*walk,2*look));
                    StartJoint(33,Q(-5*breath+8*beatWeight,3*look));
                    StartJoint(34,Q(stride*3));StartJoint(35,Q(-stride*3));
                }
                void Hoof(int i,Vector3 goal,float lift,bool front)
                {
                    StartJoint(i,Quaternion.identity);
                    Solve(i,goal,front?Z:-Z);
                    rot[i+2]=Q(lift*(front?34:23),0,0);
                    StartJoint(i+3,Q(-12*lift));
                }
                Hoof(9,right,frontR,true);
                Hoof(17,left,frontL,true);
                Hoof(21,backRight,rearR,false);
                Hoof(25,backLeft,rearL,false);
                if(Mounted)
                {
                    for(int j=5;j<=13;j+=8)
                    {
                        StartJoint(j,Q(1.5f*breath+walk*2,1.5f*look));
                        StartJoint(j+1,Q(walk*3-breath));
                        StartJoint(j+2,Q(breath*1.3f));
                        StartJoint(j+3,Q(32,0,j==5?-42:42));
                    }
                    grip=outfit.role=="Mounted Knight"?Q(36+walk*4,0,-4):Q(29+4*breath,0,-5);
                    return;
                }
                Reach(5,1,V(.204f-.049f*hit,.55f+.026f*walk+.04f*draw,.51f-.115f*draw+.159f*hit),1,.1f);
                Reach(13,-1,V(-.125f,.526f,.348f),.58f,.73f);
                grip=Q(63-8*breath-(run?-12:0)+28*hit-9*draw,9-13*hit,-8);
                return;
            }
            if(Sprite)
            {
                pos[0]=bind[0]+V(.025f*look,.101f+.039f*Sin(3.65f*t),0);
                rot[0]=Q(8+beatWeight*14,look*12,breath*6);
                StartJoint(1,Q(-4,0,0));
                StartJoint(2,Q(-5,0,-look*5));
                StartJoint(3,Q(-5,5*look));
                StartJoint(4,Q(-2*breath,12*look));
                for(int i=5;i<=13;i+=8)
                {
                    int d=i==5?1:-1;
                    StartJoint(i,Q(3*breath,7*look,(23+9*breath)*d));
                    StartJoint(i+1,Q(-12,0,4*d));StartJoint(i+2,Q(10,2,7*d));StartJoint(i+3,Q(6));
                    StartJoint(i+4,Q(19+11*look*d,0,-d*8)); StartJoint(i+5,Q(13+8*d*breath));
                    StartJoint(i+6,Q(16));StartJoint(i+7,Q(12));
                }
                return;
            }
            if(outfit.role=="Bark Guardian")offGrip=Q(-4,-19,7);
            // Weight of the canopy lags the chest. The fingers curl independently
            // as each foot takes the load, while the beard follows the neck.
            pos[0]=bind[0]+V(walk*.019f,breath*.004f-.013f+beatWeight*(Abs(walk)*.027f-.033f),0);
            rot[0]=Q(0,4*stride,walk*3);
            StartJoint(1,Q(1.5f+breath*1.3f+16*hit-7*draw,-stride*7+19*draw-27*hit));
            StartJoint(2,Q(breath*1.2f,-stride*6,-walk*6));
            StartJoint(3,Q(-2*breath,look*4));
            StartJoint(4,Q(breath*1.7f,look*5));
            StartJoint(21,Q(-2*Sin(t*2.2f-.48f),stride*5,3*Sin(t*1.4f)));
            for(int i=5;i<=13;i+=8)
            {
                int d=i==5?1:-1;
                float lift=d>0?draw*97+hit*52:draw*41-hit*19;
                StartJoint(i,Q(-d*stride*22-lift,breath*d*3,-d*(3+2*breath+draw*15)));
                StartJoint(i+1,Q(-3-3*look,2*look*d,-4*d));
                StartJoint(i+2,Q(6*look,0,d*breath*3));
                StartJoint(i+3,Q(-11+5*look,0,-7*d));
                int leg=i+4;
                StartJoint(leg,Quaternion.identity);
                float up=Max(0,-d*walk);
                Solve(leg,bind[leg+2]+V(0,up*.075f,(run?.144f:.089f)*stride*d),V(.18f*d,0,1));
                rot[leg+2]=Q(12*up);
                StartJoint(leg+3,Q(-7*up));
            }
        }

        void GroveKit()
        {
            wingR=wingL=flanks=null;
            if(!outfit.grove)return;
            switch(outfit.role)
            {
                case "Sprite":
                    wingR=Add(Part.Wing);wingL=Add(Part.Wing);
                    wingL.localScale=new Vector3(-1,1,1);
                    break;
                case "Centaur":case "Elder Centaur":
                    rightTool=Add(Part.Spear);
                    if(outfit.rank>1)flanks=Add(Part.Flanks);
                    break;
                case "Grove Tender":
                    rightTool=Add(Part.Branch);
                    leftTool=Add(Part.Hamper);
                    break;
                case "Dryad":
                    leftTool=Add(Part.Bow);rightTool=Add(Part.Arrow);
                    break;
            }
        }
        void GroveFit(float time)
        {
            if(wingR)
            {
                float flap=13+Sin(time*16)*18;
                var p=root.InverseTransformPoint(joints[2].position);
                var q=Quaternion.Inverse(root.rotation)*joints[2].rotation;
                wingR.SetLocalPositionAndRotation(p+q*V(.018f,.043f,-.045f),q*Q(0,flap,6));
                wingL.SetLocalPositionAndRotation(p+q*V(-.018f,.043f,-.045f),q*Q(0,-flap,-6));
            }
            if(flanks)flanks.SetLocalPositionAndRotation(joints[0].localPosition,joints[0].localRotation);
        }
    }
}
