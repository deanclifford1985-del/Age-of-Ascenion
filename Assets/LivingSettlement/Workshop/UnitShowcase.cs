using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using Ascension.Settlers;
using static Ascension.Workshop.Sculpt;
using static Ascension.Workshop.WorkshopLibrary;

namespace Ascension.Workshop
{
    public sealed class UnitShowcase : MonoBehaviour
    {
        public static string[] Roster()=>new string[]
        {
            "Settler","Lumberjack","Gatherer",
            "Builder","Ranger","Swordsman",
            "Royal Guard","Longbowman","Archmage",
            "Cleric","Field General","Mounted Knight",
            "Royal Paladin","Catapult","Trebuchet",
            "Farmer","Fisher","Miner",
            "Grove/Grove Tender","Grove/Sprite","Grove/Wood Elf Warrior",
            "Grove/Bark Guardian","Grove/Dryad","Grove/Centaur",
            "Grove/Elder Centaur","Grove/Druid","Grove/Nymph",
            "Grove/Grove Warden","Grove/Treewalker","Grove/Ancient Treewalker",
            "Grove/Lumberjack","Grove/Gatherer","Grove/Builder",
            "Grove/Farmer","Grove/Fisher","Grove/Miner"
        };
        public string[] roles={"Settler","Lumberjack","Gatherer","Builder","Ranger"};
        public bool allRanks;
        public int columns=5;
        public Camera Lens {get; private set;}
        public List<Performer> actors {get;}=new();
        public float Angle=166;
        public bool labels=true;
        public int preview=-1;
        public int forceLod=-1;
        float time, span;
        int rows;
        bool paused;
        Transform assembly;

#if UNITY_EDITOR
        void OnEnable()
        {
            // After a script reload the transforms survive, but the managed
            // performers and their pose clocks need to be attached again.
            if (!Application.IsPlaying(this) || !Lens || actors.Count != 0) return;
            var position = Lens.transform.position;
            var facing = Lens.transform.rotation;
            var zoom = Lens.orthographicSize;
            int group = Group;
            Assemble();
            Group = group;
            Lens.transform.SetPositionAndRotation(position, facing);
            Lens.orthographicSize = zoom;
            Sample(time);
        }
#endif

        void Start()
        {
#if CROWNMERE_ACCEPTANCE && UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if(ShowcasePlayer.Option("-recordWorkshop"))
            {
                Application.runInBackground=true;
                StartCoroutine(RenderTrial.Guard(WorkshopFilm.Record(this),true));
                return;
            }
            if(ShowcasePlayer.Option("-profileWorkshop"))
            {
                Application.runInBackground=true;
                QualitySettings.vSyncCount=0;
                Application.targetFrameRate=-1;
                StartCoroutine(RenderTrial.Guard(RenderTrial.Profile(this),true));
                return;
            }
#endif
            if(!Lens) {Assemble();FrameGroup(-1);}
        }

        public void Assemble()
        {
            if(assembly) { assembly.gameObject.SetActive(false); Drop(assembly.gameObject); }
            actors.Clear();Group=-1;lastLevel=-1;
            assembly=Child(transform,"Crownmere gallery");
            Lens=Child(assembly,"Study camera").gameObject.AddComponent<Camera>();
            Lens.orthographic=true; Lens.nearClipPlane=.05f; Lens.farClipPlane=400;
            Lens.clearFlags=CameraClearFlags.SolidColor;
            Lens.backgroundColor=new Color(.17f,.215f,.27f);
            Lens.allowHDR=false; Lens.allowMSAA=true;
            var setup=Lens.GetUniversalAdditionalCameraData();
            setup.renderPostProcessing=false;
            setup.antialiasing=AntialiasingMode.None;
            Footing.Create(assembly,false,260);
            int ranks=allRanks?4:1;
            columns=Mathf.Max(1,columns);
            rows=Mathf.CeilToInt((float)(roles.Length*ranks)/columns);
            float spacing=System.Array.Exists(roles,k=>k is "Catapult" or "Trebuchet" or "Royal Paladin" or "Mounted Knight")?2.38f:1.82f;
            span=columns*spacing;
            for(int n=0;n<roles.Length*ranks;n++)
            {
                string key=roles[n/ranks];
                int rank=!allRanks&&this.ranks?.Length==roles.Length?this.ranks[n]:n%ranks+1;
                bool grove=key.StartsWith("Grove/");
                string role=grove?key.Substring(6):key;
                var t=Child(assembly,key+" "+rank);
                t.localPosition=V((n%columns-(columns-1)*.5f)*spacing,0,((rows-1)*.5f-n/columns)*2.85f);
                t.localRotation=Q(0,Angle);
                t.localScale=Vector3.one*(role=="Sprite"?1.21f:role is "Catapult" or "Trebuchet"?1.48f:role=="Treewalker"?1.435f+rank*.124f:
                    role=="Ancient Treewalker"?1.65f+rank*.123f:role is "Mounted Knight" or "Royal Paladin"?1.92f:1.8f);
                Footing.Create(t);
                actors.Add(new Performer(t,new Costume(role,rank,0,grove)));
            }
            View(Lens.aspect,rows>1?39:8);
            Sample(time);
        }
        public void View(float aspect,float pitch,float zoom=1)
        {
            float height=2.42f+(rows-1)*2.85f*Mathf.Sin(pitch*Mathf.Deg2Rad);
            Lens.orthographicSize=Mathf.Max(height,span/aspect)*.512f*zoom;
            Lens.transform.rotation=Q(pitch);
            Lens.transform.position=transform.position+Y*.94f-Lens.transform.forward*92;
        }

        public static Motion Demo(Costume costume,int sample,float t,int i)
        {
            ActionPose a=sample>=0?(ActionPose)sample:costume.role switch
            {
                "Settler"=>ActionPose.Idle, "Lumberjack"=>ActionPose.Chop,
                "Gatherer"=>ActionPose.Gather, "Builder"=>ActionPose.Build,
                "Ranger"=>ActionPose.Scout,_=>ActionPose.Idle
            };
            float frequency=a==ActionPose.Build?1.43f:a==ActionPose.Chop?.93f:.78f;
            bool worker=costume.role is "Settler" or "Lumberjack" or "Gatherer" or "Builder" or "Ranger";
            bool carrying=worker&&a is ActionPose.Carry or ActionPose.Deposit;
            var cargo=carrying?(costume.role=="Gatherer"||costume.role!="Lumberjack"&&i%2==0?Goods.Food:Goods.Wood):Goods.None;
            return new Motion(a,t,Mathf.Repeat(t*(a==ActionPose.Run?1.69f:1.15f)+.13f*i,1),Mathf.Repeat(t*frequency,1),cargo);
        }

        // A static camera can keep a very large row of performers on screen.
        // Count every visible model. Distant actors advance on staggered samples
        // of the same clock, so animations do not slow down with the frame rate.
        float[] due;
        float lastSample=-10, lastAngle;
        int lastAction=-5, lastLevel=-5;
        public int Visible {get; private set;}
        public int Animated {get; private set;}
        public int Group { get; private set; }=-1;
        public bool Manual {get; set;}
        [System.NonSerialized] public int[] ranks;
        int Ranks=>allRanks?4:1;
        public void Sample(float t)=>Animate(t,false);
        public void Animate(float t,bool stagger)
        {
            if(due==null||due.Length!=actors.Count)due=new float[actors.Count];
            float half=Lens.orthographicSize;
            float wide=half*Lens.aspect;
            Vector3 center=Lens.transform.position,right=Lens.transform.right,up=Lens.transform.up;
            int lod=forceLod>=0?forceLod:half<6?0:half<15?1:2;
            float interval=!stagger||lod==0?0:lod==1?1f/30:1f/15;
            bool jump=preview!=lastAction||Angle!=lastAngle||t<lastSample||lastLevel!=lod;
            Visible=Animated=0;
            var facing=Q(0,Angle);
            for(int i=0;i<actors.Count;i++)
            {
                var actor=actors[i];
                var root=actor.root;
                Vector3 v=root.position+Y*.93f-center;
                bool inFrame=(Group<0||i/Ranks==Group)&&Mathf.Abs(Vector3.Dot(v,right))<wide+1.68f&&
                    Mathf.Abs(Vector3.Dot(v,up))<half+1.57f;
                bool changed=root.gameObject.activeSelf!=inFrame;
                if(changed)root.gameObject.SetActive(inFrame);
                if(!inFrame)continue;
                Visible++;
                bool force=changed||jump||actor.Detail!=lod;
                if(!force&&stagger&&(t<due[i]||t==lastSample))continue;
                Motion m=Demo(actor.outfit,preview,t,i);
                root.localRotation=m.action==ActionPose.Turn?Q(0,Angle+Mathf.Sin(t*2.2f)*92):facing;
                actor.Play(m,lod);
                Animated++;
                if(interval>0)
                {
                    float phase=i*.61803399f;
                    // Keep the phase aligned across frame gaps and pauses.
                    due[i]=t+(1-Mathf.Repeat(t/interval+phase,1))*interval;
                }
                else due[i]=t;
            }
            lastSample=t;lastAction=preview;lastAngle=Angle;lastLevel=lod;
        }
        public void FrameGroup(int group)
        {
            if(group<0)
            {
                Group=-1;
                View(Lens.aspect,rows>1?42:8,rows>1?1.14f:1.01f);
            }
            else
            {
                Group=group%roles.Length;
                int first=Ranks*Group;
                Vector3 center=(actors[first].root.position+actors[first+Ranks-1].root.position)*.5f;
                Lens.orthographicSize=Mathf.Max(1.61f,(Ranks==4?5.08f:1.62f)/Lens.aspect);
                Lens.transform.rotation=Q(9);
                Lens.transform.position=center+Y*.969f-Lens.transform.forward*92;
            }
            lastLevel=-1;
        }
        void StepGroup(int offset)
        {
            FrameGroup((Group<0?offset<0?roles.Length-1:0:Group+offset+roles.Length)%roles.Length);
        }
        int Hit(Vector2 point)
        {
            int index=-1;
            float limit=Screen.height*1.24f/(Lens.orthographicSize*2);
            float distance=limit*limit;
            for(int i=0;i<actors.Count;i++)
            {
                var actor=actors[i];
                if(!actor.root.gameObject.activeSelf)continue;
                Vector2 p=Lens.WorldToScreenPoint(actor.root.position+Y*.89f);
                float d=(point-p).sqrMagnitude;
                if(d<distance){distance=d;index=i;}
            }
            return index;
        }

        void Update()
        {
            if(!Lens||Manual)return;
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.spaceKey.wasPressedThisFrame)paused=!paused;
                if(k.hKey.wasPressedThisFrame)labels=!labels;
                if(k.leftArrowKey.wasPressedThisFrame) preview=preview<0?11:preview-1;
                if(k.rightArrowKey.wasPressedThisFrame)preview=preview==11?-1:preview+1;
                if(k.lKey.wasPressedThisFrame)forceLod=forceLod==2?-1:forceLod+1;
                if(k.qKey.isPressed||k.eKey.isPressed) Angle+=Time.unscaledDeltaTime*(k.qKey.isPressed?-64:64);
                Vector3 pan=V((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,
                    (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                Lens.transform.position+=pan*Lens.orthographicSize*Time.unscaledDeltaTime*2;
                if(k.homeKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame)FrameGroup(-1);
                if(k.upArrowKey.wasPressedThisFrame)StepGroup(-1);
                if(k.downArrowKey.wasPressedThisFrame)StepGroup(1);
            }
            if(Mouse.current!=null)
            {
                if(Mouse.current.leftButton.wasPressedThisFrame)
                {
                    var p=Mouse.current.position.ReadValue();
                    if(p.y>54&&p.y<Screen.height-70)
                    {
                        int i=Hit(p);
                        if(i>=0)FrameGroup(i/Ranks);
                    }
                }
                float amount=Mathf.Clamp(Mouse.current.scroll.ReadValue().y,-1,1);
                Lens.orthographicSize=Mathf.Clamp(Lens.orthographicSize*Mathf.Pow(.85f,amount),1,110);
            }
            if(!paused)time+=Time.unscaledDeltaTime;
            Animate(time,true);
        }
        static readonly string[] Numeral={"I","II","III","IV"};
        GUIStyle caption,wordmark;
        static string NameOf(Costume c)=>(c.grove?"Grove":"Crown")+"   /   "+c.role;
        void OnGUI()
        {
            if(!Lens||Manual||!labels)return;
            caption??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=14,fontStyle=FontStyle.Bold};
            wordmark??=new GUIStyle(caption){alignment=TextAnchor.MiddleLeft,fontSize=16};
            float width=Screen.width,height=Screen.height;
            string action=preview<0?"Work cycle":((ActionPose)preview).ToString();
            string detail=forceLod<0?"Auto":"LOD "+forceLod;
            string title=Group<0?"UNIT SHOWCASE     /     "+actors.Count+" figures":NameOf(actors[Group*Ranks].outfit);
            float d=Mathf.Clamp(width/1440f,.7f,1.45f);
            const int bar=47;
            void Band(Rect box,Color color)
            {
                GUI.color=color;
                GUI.DrawTexture(box,Texture2D.whiteTexture);
                GUI.color=Color.white;
            }
            Color ink=new Color(.047f,.084f,.116f,.96f),gold=new Color(.86f,.672f,.356f);
            Band(new Rect(0,0,width,bar*d),ink);
            Band(new Rect(0,(bar-2)*d,width,2*d),gold);
            wordmark.fontSize=Mathf.RoundToInt(17*d);
            wordmark.normal.textColor=new Color(1,.861f,.563f);
            GUI.Label(new Rect(21*d,0,width*.39f,bar*d),title,wordmark);
            caption.fontSize=Mathf.RoundToInt(15*d);
            GUI.Label(new Rect(width*.35f,0,width*.32f,bar*d),
                (paused?"Paused    /    ":"")+action+"    /    "+detail,caption);
            if(GUI.Button(new Rect(width-273*d,7*d,83*d,30*d),"Previous"))StepGroup(-1);
            if(GUI.Button(new Rect(width-183*d,7*d,76*d,30*d),"Next"))StepGroup(1);
            if(GUI.Button(new Rect(width-100*d,7*d,81*d,30*d),"All ranks"))FrameGroup(-1);
            Band(new Rect(0,height-36*d,width,36*d),ink);
            caption.fontSize=Mathf.RoundToInt(14*d);
            GUI.Label(new Rect(0,height-36*d,width,36*d),width>=950?
                "Click a unit to compare ranks       ↑ ↓   Role       ← →   Action       Q E   Turn       WASD   Pan       Wheel   Zoom       H   Labels       L   Detail       Space   Pause       Home   All":
                "Click to focus    |    Arrows    |    Q E    |    WASD    |    Wheel    |    H    |    L    |    Space    |    Home",caption);
            int hover=Mouse.current!=null?Hit(Mouse.current.position.ReadValue()):-1;
            float pixel=height/(2*Lens.orthographicSize);
            for(int i=0;i<actors.Count;i++)
            {
                var actor=actors[i];
                if(!actor.root.gameObject.activeSelf||Group<0&&i!=hover&&pixel<77)continue;
                Vector3 p=Lens.WorldToScreenPoint(actor.root.position);
                if(p.x<0||p.y<40*d||p.x>width||p.y>height-50*d)continue;
                var c=actor.outfit;
                string text=Group>=0?"Rank "+Numeral[c.rank-1]:NameOf(c)+"   "+Numeral[c.rank-1];
                float w=Group>=0?106*d:244*d;
                if(i!=hover&&Group<0&&pixel*2.13f<w)continue;
                var box=new Rect(Mathf.Clamp(p.x-w*.5f,0,width-w),Mathf.Min(height-65*d,height-p.y+5*d),w,26*d);
                Band(box,ink);
                Band(new Rect(box.x,box.y,3*d,box.height),c.grove?new Color(.875f,.51f,.95f):gold);
                GUI.Label(box,text,caption);
            }
        }
        void OnDestroy()
        {
            if(Application.isPlaying)WorkshopLibrary.Clear();
        }
    }
}
