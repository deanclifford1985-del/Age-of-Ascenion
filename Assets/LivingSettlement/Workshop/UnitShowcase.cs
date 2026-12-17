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

        void Start()
        {
            if(!Lens) Assemble();
        }

        public void Assemble()
        {
            if(assembly) { assembly.gameObject.SetActive(false); Drop(assembly.gameObject); }
            actors.Clear();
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
                int rank=n%ranks+1;
                bool grove=key.StartsWith("Grove/");
                string role=grove?key.Substring(6):key;
                var t=Child(assembly,key+" "+rank);
                t.localPosition=V((n%columns-(columns-1)*.5f)*spacing,0,((rows-1)*.5f-n/columns)*2.85f);
                t.localRotation=Q(0,Angle);
                t.localScale=Vector3.one*(role=="Sprite"?1.21f:role is "Catapult" or "Trebuchet"?1.48f:role.Contains("Treewalker")?1.93f:role is "Mounted Knight" or "Royal Paladin"?1.92f:1.8f);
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
            var cargo=a is ActionPose.Carry or ActionPose.Deposit ? (costume.role=="Gatherer"||i%2==0?Goods.Food:Goods.Wood):Goods.None;
            return new Motion(a,t,Mathf.Repeat(t*(a==ActionPose.Run?1.69f:1.15f)+.13f*i,1),Mathf.Repeat(t*frequency,1),cargo);
        }

        public void Sample(float t)
        {
            for(int i=0;i<actors.Count;i++)
            {
                var actor=actors[i];
                Motion m=Demo(actor.outfit,preview,t,i);
                actor.root.localRotation=Q(0,Angle+(m.action==ActionPose.Turn?Mathf.Sin(t*2.2f)*92:0));
                actor.Play(m,forceLod<0?Lens.orthographicSize<6?0:Lens.orthographicSize<19?1:2:forceLod);
            }
        }
        void Update()
        {
            if(!Lens)return;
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
                if(k.homeKey.wasPressedThisFrame)View(Lens.aspect,rows>1?39:8);
            }
            if(Mouse.current!=null)
            {
                float amount=Mathf.Clamp(Mouse.current.scroll.ReadValue().y,-1,1);
                Lens.orthographicSize=Mathf.Clamp(Lens.orthographicSize*Mathf.Pow(.85f,amount),1,110);
            }
            if(!paused)time+=Time.unscaledDeltaTime;
            Sample(time);
        }
        void OnGUI()
        {
            if(!Lens||!labels)return;
            var label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=14,fontStyle=FontStyle.Bold};
            GUI.Box(new Rect(0,0,Screen.width,36),"");
            GUI.Label(new Rect(0,0,Screen.width,36),
                "AGE OF ASCENSION     /     "+(preview<0?"Work cycle":((ActionPose)preview).ToString())+
                "      •      ← →   Action       Q E   Turn       WASD   Pan       Wheel   Zoom       Home   Frame       H   Labels       L   Detail       Space   Pause",label);
            string[] roman={"I","II","III","IV"};
            foreach(var actor in actors)
            {
                Vector3 p=Lens.WorldToScreenPoint(actor.root.position);
                float width=Screen.height*1.75f/(2*Lens.orthographicSize);
                if(width<55||p.x<0||p.y<0||p.x>Screen.width||p.y>Screen.height-40)continue;
                var c=actor.outfit;
                var box=new Rect(p.x-width*.49f,Screen.height-p.y+2,width*.98f,25);
                GUI.Box(box,"");
                label.fontSize=width<110?11:14;
                GUI.Label(box,(width<120?roman[c.rank-1]:c.role+"   "+roman[c.rank-1]),label);
            }
        }
        void OnDestroy()
        {
            if(Application.isPlaying)WorkshopLibrary.Clear();
        }
    }
}
