#if UNITY_EDITOR || CROWNMERE_ACCEPTANCE
using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ascension.Workshop
{
    // Every frame is a new camera render of the pose and world for this instant.
    // A second player or renderer is not needed. The timeline records edit points.
    internal sealed class Film : IDisposable
    {
        internal const int Fps=30;
        internal const float Step=1f/Fps;
        readonly string output;
        readonly RenderTexture target;
        readonly UniversalRenderPipeline.SingleCameraRequest request;
        readonly Texture2D image;
        readonly StreamWriter log;
        internal int Frames {get;private set;}

        internal Film(string reel)
        {
            string root=Application.isEditor?"Builds/Production":Path.Combine(Application.dataPath,"..");
            output=Path.GetFullPath(Path.Combine(root,reel+"-"+DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32){antiAliasing=1};
            if(!target.Create())throw new InvalidOperationException("Capture texture unavailable");
            request=new UniversalRenderPipeline.SingleCameraRequest{destination=target};
            image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            log=new StreamWriter(Path.Combine(output,"Timeline.tsv")){AutoFlush=true};
            log.WriteLine("frame\tsection\tdetail");
            Debug.Log("TRIAL FILM "+output);
        }

        internal void Mark(string chapter,string action)
        {
            Debug.Log($"TRIAL SCENE {Frames}  {chapter}");
            log.WriteLine($"{Frames}\t{chapter}\t{action}");
        }

        internal void Shoot(Camera lens)
        {
            var old=RenderTexture.active;
            try
            {
                RenderPipeline.SubmitRenderRequest(lens,request);
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,image.width,image.height),0,0,false);
                File.WriteAllBytes(Path.Combine(output,$"{Frames:D5}.jpg"),image.EncodeToJPG(96));
                Frames++;
            }
            finally{RenderTexture.active=old;}
        }

        public void Dispose()
        {
            Mark("End",Frames+" frames");
            log.Dispose();
            target.Release();
            WorkshopLibrary.Drop(target);
            WorkshopLibrary.Drop(image);
        }
    }
}
#endif
