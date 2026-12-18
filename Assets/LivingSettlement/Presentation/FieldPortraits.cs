using System.Collections.Generic;
using Ascension.Settlers;
using Ascension.Workshop;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ascension
{
    public partial class Survey
    {
        // Use each company's actual deployed rigs for the field roster.
        // Cache one study per outfit and discard the isolated stage immediately.
        readonly Dictionary<string,Texture2D> fieldPortraits=new();

        void DisposePortraits()
        {
            foreach(var portrait in fieldPortraits.Values)if(portrait)Destroy(portrait);
            fieldPortraits.Clear();
        }

        void EnsurePortraits()
        {
            if(Time.frameCount<2 || RenderPipelineManager.currentPipeline==null)return;
            foreach(var v in residents.Values)
            {
                var outfit=v.actor.outfit;
                if(!fieldPortraits.TryGetValue(outfit.asset,out var face))
                {
                    face=Study(outfit);
                    fieldPortraits.Add(outfit.asset,face);
                }
                v.portrait=face;
            }
        }

        Texture2D Study(Costume outfit)
        {
            const int pixels=256;
            var root=WorkshopLibrary.Child(transform,"Field portrait");
            var frame=RenderTexture.GetTemporary(pixels,pixels,24,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;
            try
            {
                root.position=new Vector3(0,310,0);
                var actor=new Performer(root,outfit);
                actor.Play(new Workshop.Motion(ActionPose.Idle,.48f));
                var lens=WorkshopLibrary.Child(root,"Lens").gameObject.AddComponent<Camera>();
                lens.enabled=false;
                lens.clearFlags=CameraClearFlags.SolidColor;
                lens.backgroundColor=Shapes.RGB(outfit.grove?0x27355a:0x253e58);
                lens.orthographic=true;
                lens.allowHDR=false;
                lens.aspect=1;
                lens.nearClipPlane=.05f;
                lens.farClipPlane=12;
                lens.orthographicSize=outfit.role=="Treewalker"?.28f:outfit.role=="Centaur"?.164f:.211f;
                Vector3 center=actor.Bones[4].position+Vector3.up*(outfit.role=="Treewalker"?.024f:.012f);
                lens.transform.position=center+new Vector3(-1.34f,.31f,3.48f);
                lens.transform.LookAt(center);
                var request=new UniversalRenderPipeline.SingleCameraRequest{destination=frame};
                RenderPipeline.SubmitRenderRequest(lens,request);
                RenderTexture.active=frame;
                var face=new Texture2D(pixels,pixels,TextureFormat.RGB24,true)
                {
                    name=outfit.asset+" portrait",filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp
                };
                face.ReadPixels(new Rect(0,0,pixels,pixels),0,0,false);
                face.Apply(true,true);
                return face;
            }
            finally
            {
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(frame);
                root.gameObject.SetActive(false);
                Destroy(root.gameObject);
            }
        }
    }
}
