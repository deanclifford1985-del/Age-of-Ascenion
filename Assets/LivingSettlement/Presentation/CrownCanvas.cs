using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Ascension.Settlers;
using Object = UnityEngine.Object;

namespace Ascension
{
    // Coordinates are in the 1600 x 900 art grid. Resolve every edge once to
    // a native pixel. Neither the scene camera nor the font atlas is scaled.
    internal sealed class CrownCanvas : IDisposable
    {
        internal const int Ivory=0xfff5db, Amber=0xffd488, Pale=0xc4d6eb, Sea=0x87f0dc,
            Night=0x08182b, Brass=0xc99c55, Denim=0x1a3859, Ice=0x4b6986, Warning=0xffba86;
        internal const TextAnchor Left=TextAnchor.MiddleLeft, Center=TextAnchor.MiddleCenter, Right=TextAnchor.MiddleRight;
        internal readonly struct Target
        {
            internal readonly string key;
            internal readonly Rect rect;
            internal Target(string key,Rect rect){this.key=key;this.rect=rect;}
        }
        internal readonly List<Target> controls=new();
        internal readonly List<Target> panels=new();
        internal readonly Dictionary<string,Sprite> art=new(StringComparer.Ordinal);
        readonly Canvas canvas;
        readonly Dictionary<Texture,RenderTexture> smaller=new();
        readonly Font body, display;
        readonly Pool<Image> plates=new();
        readonly Pool<RawImage> maps=new();
        readonly Pool<CrownIcon> badges=new();
        readonly Pool<Text> words=new();
        readonly Pool<ExperienceArc> arcs=new();
        readonly List<Copy> cache=new();
        readonly TextGenerator measure=new();
        readonly Dictionary<(string text,int pixels),float> lengths=new();
        int order;
        internal float U {get; private set;}
        internal float W => Screen.width/U;
        internal float H => Screen.height/U;
        internal Vector2 pointer;
        internal string focus="", pressed="", tip="";
        internal bool allowInput=true;
        internal int modalStart;
        internal int Clipped {get;private set;}
        internal int Minimum {get;private set;}
        internal int Percent {get;private set;}
        internal bool Visible => canvas && canvas.enabled;
        internal string BodyName => body.name;
        internal string HeadingName => display.name;

        sealed class Copy
        {
            public string text;
            public int size,pxWidth,pxHeight;
            public Font font;
            public bool heavy, multi, clipped;
        }

        // One pool per graphic type. Reuse both the graphic and the last text
        // measurement. Expanding a drawer allocates only its first visit.
        sealed class Pool<T> where T:Graphic
        {
            internal int used;
            readonly List<T> items=new();
            public T Get(Transform parent,int order)
            {
                if (items.Count==used)
                {
                    var obj=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
                    var t=obj.GetComponent<T>();
                    t.raycastTarget=false;
                    var rt=t.rectTransform;
                    rt.SetParent(parent,false);
                    rt.anchorMin=rt.anchorMax=new Vector2(0,1);
                    rt.pivot=Vector2.one*.5f;
                    items.Add(t);
                }
                T item=items[used++];
                if(!item.gameObject.activeSelf)item.gameObject.SetActive(true);
                if(item.transform.GetSiblingIndex()!=order)item.transform.SetSiblingIndex(order);
                return item;
            }
            public void Finish()
            {
                for(int i=used;i<items.Count && items[i].gameObject.activeSelf;i++)
                    items[i].gameObject.SetActive(false);
                used=0;
            }
        }

        internal CrownCanvas(Transform parent)
        {
            var obj=new GameObject("Crownmere  •  Settlement",typeof(RectTransform),typeof(Canvas));
            obj.transform.SetParent(parent,false);
            canvas=obj.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect=true;
            canvas.sortingOrder=8;
            foreach(var sprite in Resources.LoadAll<Sprite>("CrownmereUI")) art[sprite.name]=sprite;
            body=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial","Liberation Sans"},18);
            display=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman","Liberation Serif"},23);
            if(!body)body=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if(!display)display=body;
            if(art.Count!=30)Debug.LogError($"Expected 30 Crownmere sprites, found {art.Count}.");
        }

        internal void Hide()
        {
            if(canvas)canvas.enabled=false;
            controls.Clear();
            panels.Clear();
            ClearInput();
        }
        internal void ClearInput(){focus=pressed=tip="";}
        internal void Begin(int percent,Vector2 screenPoint)
        {
            if(!canvas.enabled)canvas.enabled=true;
            Percent=percent;
            U=Mathf.Min(Screen.width/1600f,Screen.height/900f)*percent*.01f;
            pointer=screenPoint/U;
            panels.Clear();
            controls.Clear();
            order=0;
            allowInput=true;
            modalStart=0;
            tip="";
            Minimum=int.MaxValue;
            Clipped=0;
        }
        internal void End()
        {
            plates.Finish();maps.Finish();badges.Finish();words.Finish();arcs.Finish();
            if(focus.Length>0 && Find(focus).key==null)focus="";
        }
        public void Dispose()
        {
            Hide();
            ((IDisposable)measure).Dispose();
            foreach(var target in smaller.Values)
                if(target){target.Release();Object.Destroy(target);}
            smaller.Clear();
            foreach(var item in blueprints.Values)if(item)Object.Destroy(item);
            blueprints.Clear();
            foreach(var item in gearIcons.Values)if(item)Object.Destroy(item);
            gearIcons.Clear();
            if(rocks)Object.Destroy(rocks);
            if(farmer)Object.Destroy(farmer);
            if(miner)Object.Destroy(miner);
            if(canvas) Object.Destroy(canvas.gameObject);
            if(display && display!=body && display.dynamic)Object.Destroy(display);
            if(body && body.name!="LegacyRuntime" && body.dynamic)Object.Destroy(body);
        }
        internal Target Find(string key)
        {
            for(int i=controls.Count-1;i>=modalStart;--i)
                if(controls[i].key==key)return controls[i];
            return default;
        }
        internal string At(Vector2 screenPoint)
        {
            var p=screenPoint/U;
            for(int i=controls.Count-1;i>=modalStart;--i)
                if(controls[i].rect.Contains(p))return controls[i].key;
            return "";
        }
        internal bool Blocks(Vector2 screenPoint)
        {
            if(!Visible)return false;
            if(modalStart>0)return true;
            var p=screenPoint/U;
            foreach(var panel in panels)if(panel.rect.Contains(p))return true;
            return false;
        }
        internal bool Intersects(Rect screenRect)
        {
            if(!Visible)return false;
            var q=new Rect(screenRect.position/U,screenRect.size/U);
            foreach(var p in panels)if(p.rect.Overlaps(q))return true;
            return false;
        }
        internal void Cycle(int step)
        {
            int count=controls.Count-modalStart;
            if(count==0)return;
            int at=step>0 ? -1 : 0;
            for(int i=0;i<count;i++) if(controls[modalStart+i].key==focus){at=i;break;}
            focus=controls[modalStart+(at+step+count)%count].key;
        }

        static Color Shade(int rgb,float opacity=1) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),
            (byte)rgb,(byte)Mathf.RoundToInt(255*opacity));
        static Rect Inner(Rect r,float n) => Rect.MinMaxRect(r.x+n,r.y+n,r.xMax-n,r.yMax-n);
        internal Rect Pixels(Rect r) => Rect.MinMaxRect(Mathf.Round(r.x*U),Mathf.Round(r.y*U),
            Mathf.Round(r.xMax*U),Mathf.Round(r.yMax*U));
        T Draw<T>(Pool<T> pool,Rect r,int tint,float alpha=1,float angle=0) where T:Graphic
        {
            var g=pool.Get(canvas.transform,order++);
            var rt=g.rectTransform;
            var p=Pixels(r);
            Vector2 pos=new Vector2(p.center.x,-p.center.y);
            var size=new Vector2(Mathf.Max(1,p.width),Mathf.Max(1,p.height));
            if(rt.anchoredPosition!=pos)rt.anchoredPosition=pos;
            if(rt.sizeDelta!=size)rt.sizeDelta=size;
            var rot=Quaternion.Euler(0,0,-angle);
            if(rt.localRotation!=rot)rt.localRotation=rot;
            g.color=Shade(tint,alpha);
            return g;
        }
        internal void Fill(Rect r,int tint,float alpha=1,float angle=0)
        {
            if(r.width<=0 || r.height<=0)return;
            var g=Draw(plates,r,tint,alpha,angle);
            g.sprite=null;g.type=Image.Type.Simple;
        }
        internal void Line(Vector2 a,Vector2 b,float thickness,int color,float alpha=1)
        {
            Vector2 dir=b-a,c=(a+b)*.5f;
            Fill(new Rect(c.x-dir.magnitude*.5f,c.y-thickness*.5f,dir.magnitude,thickness),
                color,alpha,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg);
        }
        internal void Outline(Rect r,int tint,float stroke=1)
        {
            Fill(new Rect(r.x,r.y,r.width,stroke),tint);
            Fill(new Rect(r.x,r.yMax-stroke,r.width,stroke),tint);
            Fill(new Rect(r.x,r.y,stroke,r.height),tint);
            Fill(new Rect(r.xMax-stroke,r.y,stroke,r.height),tint);
        }
        internal void Skin(Rect r,string name)
        {
            if(!art.TryGetValue(name,out var sprite)){Fill(r,Denim);return;}
            var g=Draw(plates,r,0xffffff);
            g.sprite=sprite;
            g.type=Image.Type.Sliced;
            float mult=(name=="Panel"?2.55f:3.6f)/U;
            if(!Mathf.Approximately(g.pixelsPerUnitMultiplier,mult))g.pixelsPerUnitMultiplier=mult;
        }
        internal void Panel(string id,Rect r)
        {
            panels.Add(new Target(id,r));
            Fill(new Rect(r.x+1,r.y+4,r.width,r.height),0x020712,.32f);
            Skin(r,"Panel");
        }
        internal void Map(Rect r,Texture tex,Rect? crop=null)
        {
            var image=Draw(maps,r,0xffffff);
            image.texture=tex;
            image.uvRect=crop??new Rect(0,0,1,1);
        }
        internal void Disk(Rect r,int color)
            => Draw(badges,r,color).Set(null,new Rect(0,0,1,1));
        // Opaque illustrated portraits and icons have fine ink lines. Sampling
        // their 300–443 px textures directly at 28 px produces speckles. Halve
        // them with bilinear GPU passes, caching only the sizes actually used.
        // Source imports, founder alternatives and the world camera stay intact.
        Texture Prefilter(Texture source,float pixels)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)
                return source;
            while(Mathf.Min(source.width,source.height)>Mathf.Max(32,pixels*1.95f))
            {
                if(!smaller.TryGetValue(source,out var target))
                {
                    target=new RenderTexture((source.width+1)/2,(source.height+1)/2,0,RenderTextureFormat.ARGB32)
                    {
                        filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,
                        useMipMap=false,autoGenerateMips=false,hideFlags=HideFlags.HideAndDontSave
                    };
                    smaller.Add(source,target);
                }
                if(!target.IsCreated())
                {
                    var prior=RenderTexture.active;
                    if(!target.Create())break;
                    try { Graphics.Blit(source,target); }
                    finally { RenderTexture.active=prior; }
                }
                source=target;
            }
            return source;
        }

        readonly Dictionary<(Facility,Nation),Texture2D> blueprints=new();
        Texture2D rocks,farmer,miner;
        internal void WorkBadge(Rect rect,bool grain,int border)
        {
            if(grain && !farmer)farmer=Workshop.Equipment.WorkIcon(true);
            if(!grain && !miner)miner=Workshop.Equipment.WorkIcon(false);
            Badge(rect,"",border,grain?farmer:miner,true);
        }
        internal void RockBadge(Rect rect)
        {
            if(!rocks)
            {
                var mound=new Workshop.Sculpt();
                mound.Bead(new Vector3(-.19f,.08f,.26f),new Vector3(.66f,.84f,.57f),0x8295b1,6,4,Quaternion.Euler(25,38,-25));
                mound.Bead(new Vector3(.50f,-.17f,-.07f),new Vector3(.57f,.61f,.58f),0x9eaec4,6,4,Quaternion.Euler(-13,33,-9));
                mound.Bead(new Vector3(-.14f,-.36f,-.39f),new Vector3(.56f,.41f,.47f),0xc8cecf,6,4,Quaternion.Euler(16,30,11));
                rocks=mound.Icon("Stone");
            }
            Badge(rect,"",Brass,rocks,true);
        }
        readonly Dictionary<(Kit,int),Texture2D> gearIcons=new();
        internal void GearBadge(Rect r,Kit kind,int level,int ring=Brass)
        {
            var key=(kind,level);
            if(!gearIcons.TryGetValue(key,out var image))gearIcons.Add(key,image=Workshop.GearIcons.Draw(kind,level));
            Badge(r,"",ring,image,true);
        }
        internal void ModelBadge(Rect r,Facility type,int ring=Brass,Nation nation=Nation.Crown)
        {
            if(type==Facility.LumberShed){Badge(r,"Shed",ring);return;}
            var key=(type,nation);
            if(!blueprints.TryGetValue(key,out var tex))
                blueprints.Add(key,tex=Workshop.CrownPlots.Carve(type,2,true,nation).Icon(Settlement.BuildingName(type)));
            Badge(r,"",ring,tex,true);
        }
        internal void Badge(Rect r,string key,int ring=Brass,Texture original=null,bool useOriginal=false)
        {
            art.TryGetValue(key,out var icon);
            Texture tex=useOriginal && original ? original : icon ? icon.texture : original;
            if(!tex)return;
            Disk(r,ring);
            var uv=new Rect(0,0,1,1);
            if(icon && tex==icon.texture)
            {
                var source=icon.textureRect;
                uv=new Rect(source.x/tex.width,source.y/tex.height,source.width/tex.width,source.height/tex.height);
            }
            var inside=Inner(r,Mathf.Max(1.4f,1.25f/U));
            if(icon && tex==icon.texture)tex=Prefilter(tex,inside.width*U);
            Draw(badges,inside,0xffffff).Set(tex,uv);
        }
        internal void Experience(Rect r,float value)
        {
            float line=Mathf.Max(2.3f,4*U);
            Draw(arcs,r,0x485576).Set(1,line);
            Draw(arcs,r,0xffdf28).Set(value,line);
        }

        internal void Meter(Rect r,float progress,int color)
        {
            Fill(r,0x030e1e);
            var well=Inner(r,1);
            Fill(well,0x2b4057);
            well.width*=Mathf.Clamp01(progress);
            Fill(well,color);
            if(well.width>1)Fill(new Rect(well.x,well.y,well.width,1),0xffffff,.44f);
        }
        // Nameplates have to reserve space before the camera overlay is
        // drawn. Measure the same glyphs as the visible labels, at screen size.
        internal float LabelWidth(string value,float size)
        {
            int px=Mathf.Max(14,Mathf.RoundToInt(size*U));
            if(!lengths.TryGetValue((value,px),out float width))
            {
                if(lengths.Count>=256)lengths.Clear();
                width=measure.GetPreferredWidth(value,new TextGenerationSettings
                {
                    font=body,fontSize=px,fontStyle=FontStyle.Bold,scaleFactor=1,
                    lineSpacing=1,richText=false,color=Color.white
                });
                lengths[(value,px)]=width;
            }
            return width/U;
        }

        // Render Segoe UI and Georgia from the system at native pixel sizes.
        // Names and activity can grow with the save. Fit first, then elide,
        // retaining the complete text for pointer inspection.
        internal void Text(Rect r,string text,float size=17,int tint=Ivory,bool heavy=false,
            TextAnchor align=Left,bool serif=false,bool multiline=false)
        {
            // The Windows dynamic fonts include descent space below the glyphs.
            // Keep single lines optically centered, including the 14 px floor.
            r.y-=Mathf.Round(Mathf.Max(14,size*U)*(serif?.055f:.15f))/U;
            var t=Draw(words,r,tint);
            int index=words.used-1;
            if(cache.Count==index)cache.Add(new Copy());
            var c=cache[index];
            var face=serif?display:body;
            var box=t.rectTransform.sizeDelta;
            int min=14, wanted=Mathf.Max(min,Mathf.RoundToInt(size*U));
            t.alignment=align;
            if(c.text!=text || c.size!=wanted || c.font!=face || c.heavy!=heavy || c.multi!=multiline ||
                c.pxWidth!=(int)box.x || c.pxHeight!=(int)box.y)
            {
                c.text=text;c.size=wanted;c.font=face;c.heavy=heavy;c.multi=multiline;
                c.pxWidth=(int)box.x;c.pxHeight=(int)box.y;
                t.font=face;
                t.supportRichText=false;
                t.fontStyle=heavy ? FontStyle.Bold : FontStyle.Normal;
                t.fontSize=wanted;
                t.horizontalOverflow=multiline ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
                t.verticalOverflow=VerticalWrapMode.Overflow;
                t.text=text;
                bool Fits() => multiline ? t.preferredHeight<=box.y+1 : t.preferredWidth<=box.x+.25f;
                while(t.fontSize>min && !Fits())t.fontSize--;
                c.clipped=!Fits();
                if(c.clipped && !string.IsNullOrEmpty(text))
                {
                    int lo=0,hi=text.Length;
                    while(hi>lo)
                    {
                        int mid=(lo+hi+1)/2;
                        t.text=text.Substring(0,mid)+"…";
                        if(Fits())lo=mid;else hi=mid-1;
                    }
                    if(lo>0 && char.IsHighSurrogate(text[lo-1]))lo--;
                    t.text=text.Substring(0,lo).TrimEnd()+"…";
                }
            }
            if(c.clipped)
            {
                Clipped++;
                if(allowInput && r.Contains(pointer) && tip=="")tip=text;
            }
            Minimum=Mathf.Min(Minimum,t.fontSize);
        }

        internal bool Hot(string key,Rect r,bool enabled=true)
        {
            if(!enabled || !allowInput)return false;
            controls.Add(new Target(key,r));
            return focus!=""?focus==key:r.Contains(pointer);
        }
        internal void Focus(string key,Rect r)
        {
            if(allowInput && focus==key)Outline(Inner(r,2),Sea,2);
        }
        internal void Button(string key,Rect r,string caption,bool selected=false,bool enabled=true,float size=17)
        {
            bool hover=Hot(key,r,enabled);
            bool gold=enabled && (selected || pressed==key);
            Skin(r,!enabled?"Disabled":gold?"Selected":hover?"Hover":"Button");
            Text(new Rect(r.x+7,r.y,r.width-14,r.height),caption,size,
                !enabled?0x9baabc:gold?Night:hover?0xffedc3:Ivory,true,Center);
            Focus(key,r);
        }
    }
}
