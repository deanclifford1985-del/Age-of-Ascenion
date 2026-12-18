using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Ascension.Workshop.Sculpt;

namespace Ascension.Workshop
{
    public enum ActionPose { Idle, Walk, Run, Carry, Chop, Gather, Pickup, Deposit, Build, Scout, Turn, Wait, Engage }

    public readonly struct Costume
    {
        public readonly string role, asset;
        public readonly bool grove, female;
        public readonly int rank, person, dye, trim;
        internal bool resource=>role is "Farmer" or "Fisher" or "Miner";
        internal bool woodlandTrade=>grove && role is "Lumberjack" or "Gatherer" or "Builder";
        public Costume(string role,int rank=1,int person=0,bool grove=false)
        {
            this.role=role; this.grove=grove; this.rank=Mathf.Clamp(rank,1,4);
            this.person=person;
            female=person==0 ? grove && (role is "Farmer" or "Fisher" or "Miner") || role is "Gatherer" or "Grove Tender" or "Dryad" or "Centaur" or "Sprite" or "Nymph" or "Cleric" or "Wood Elf Warrior" : person==1 || person==3;
            asset=(grove?"Grove-":"")+role.Replace(" ","")+"-I";
            if(!grove && role is "Catapult" or "Trebuchet")
                asset=role+"-"+(this.rank switch { 1=>"I",2=>"II",3=>"III",_=>"IV" });
            if(grove&&role=="Ancient Treewalker"&&this.rank==4)asset="Grove-AncientTreewalker-IV";
            dye=trim=0;
            // The three tool sets can be worn on either faction's working body.
            // Gallery entries are independent of the playable job enum.
            if(role is "Farmer" or "Fisher" or "Miner")
            {
                asset=grove?"Grove-WoodElfWarrior-I":role=="Farmer"?"Settler-I":"Lumberjack-I";
                dye=grove?10:role=="Farmer"?9:11;
            }
            else if(grove && role is "Lumberjack" or "Builder" or "Gatherer")
            {
                asset=role=="Gatherer"?"Grove-GroveTender-I":"Grove-GroveWarden-I";
                dye=role=="Gatherer"?13:role=="Lumberjack"?12:14;
            }
            else if(!grove)
            {
                trim=role switch { "Settler"=>1, "Builder"=>2, "Ranger"=>3, "Gatherer" or "Lumberjack"=>4, _=>0 };
                if(trim>0 && female)
                {
                    asset="Gatherer-I";
                    dye=role switch { "Settler"=>1, "Lumberjack"=>2, "Builder"=>3, "Ranger"=>4, _=>0 };
                }
                // Keep each founder's civilian skin and face in the training preview.
                // The course selects the kit, independent of career XP or command.
                if(person!=0 && role is "Swordsman" or "Longbowman" or "Archmage")
                {
                    trim=4;
                    asset=female?"Gatherer-I":role=="Archmage"?"Ranger-I":role.Replace(" ","")+"-I";
                    if(female && role=="Swordsman")dye=7;
                    if(role=="Archmage")dye=8;
                }
                if(role=="Gatherer"&&!female)
                {
                    asset="Settler-I";
                    dye=5;
                }
            }
        }

        internal MaterialPropertyBlock Palette(bool live)
        {
            var properties=new MaterialPropertyBlock();
            var hair=person switch
            {
                1=>new Color(.50f,.39f,.37f), 2=>new Color(1.32f,.84f,.55f),
                3=>new Color(1.22f,.94f,.73f),4=>new Color(.65f,.70f,.72f),
                5=>new Color(1.15f,1.44f,1.74f),_=>Color.white
            };
            var skin=person switch
            {
                1=>new Color(.81f,.73f,.67f), 2=>new Color(.95f,.87f,.82f),4=>new Color(.71f,.62f,.54f),
                _=>Color.white
            };
            properties.SetFloat("_Founder",!female && role=="Swordsman"?0:person);
            properties.SetColor("_Hair",hair);
            properties.SetColor("_Skin",skin);
            properties.SetVector("_Profile",new Vector4(dye,rank,trim,
                role=="Ancient Treewalker"?3:role=="Treewalker"?2:grove?1:0));
            properties.SetFloat("_DepthLift",live?4.9f:0);
            return properties;
        }
    }

    public static class WorkshopLibrary
    {
        static readonly Dictionary<string,ArtRig> rigs=new();
        static readonly Dictionary<string,Material> paints=new();
        static readonly Dictionary<string,Mesh> objects=new();
        static Material studio,field;
        public static ArtRig Get(string name)
        {
            if(!rigs.TryGetValue(name,out var r)||r==null)
            {
                r=Resources.Load<ArtRig>("Workshop/"+name);
                if(!r)throw new InvalidOperationException("Missing production rig "+name);
                rigs[name]=r;
            }
            return r;
        }
        // Load the shared rig and its three maps while the new scene is opening.
        // This creates no visible object and does not touch a campaign or save.
        internal static void Prepare(string name)
        {
            Get(name);
            Cloth(name);
        }
        static Material NewPaint(string label) => new Material(Resources.Load<Shader>("CrownWorkshop"))
        {
            name=label, hideFlags=HideFlags.DontSave,enableInstancing=true
        };
        internal static Material Cloth(string name)
        {
            if(!paints.TryGetValue(name,out var m)||m==null)
            {
                m=NewPaint(name);
                Texture2D Load(string suffix)=>Resources.Load<Texture2D>("Workshop/"+name+suffix) ??
                    throw new InvalidOperationException("Missing texture for "+name+suffix);
                m.SetTexture("_BaseMap",Load("_d")); m.SetTexture("_NormalMap",Load("_n"));
                m.SetTexture("_Surface",Load("_orm"));
                paints[name]=m;
            }
            return m;
        }
        internal static Material Accessories(bool live)
        {
            var paint=live?field:studio;
            if(paint)return paint;
            paint=NewPaint(live?"Crownmere field gear":"Showcase equipment");
            paint.SetFloat("_Paint",1);paint.SetFloat("_DepthLift",live?4.9f:0);
            if(live)field=paint;else studio=paint;
            return paint;
        }
        internal static Mesh Object(string key,Func<Mesh> build)
        {
            if(!objects.TryGetValue(key,out var mesh)||mesh==null)
            {
                mesh=build(); mesh.hideFlags=HideFlags.DontSave;
                objects[key]=mesh;
            }
            return mesh;
        }
        internal static Transform Child(Transform root,string name)
        {
            Transform t=new GameObject(name).transform;
            t.SetParent(root,false);
            return t;
        }
        internal static void Settings(Renderer r)
        {
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            r.lightProbeUsage=LightProbeUsage.Off;
            r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            r.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        internal static MeshFilter Attach(Transform parent,string name,bool live,Mesh mesh)
        {
            var child=Child(parent,name);
            var mf=child.gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh=mesh;
            var r=child.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial=Accessories(live);
            Settings(r);
            return mf;
        }
        internal static void Drop(UnityEngine.Object item)
        {
            if(!item)return;
            if(Application.isPlaying)UnityEngine.Object.Destroy(item);
            else UnityEngine.Object.DestroyImmediate(item);
        }

        public static void Clear()
        {
            foreach(var obj in objects.Values)Drop(obj);
            foreach(var paint in paints.Values)Drop(paint);
            Drop(studio);Drop(field);Footing.Clear();Woodland.Clear();Sunlight.Clear();Meadow.Clear();
            objects.Clear();paints.Clear();rigs.Clear();
        }
    }
}
