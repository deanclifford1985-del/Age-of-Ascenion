using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Ascension.Workshop
{
    public static class CameraCapture
    {
        public static void Take(Camera camera,string path,int width,int height)
        {
            var buffer=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            var prior=RenderTexture.active;
            try
            {
                RenderPipeline.SubmitRenderRequest(camera,new UniversalRenderPipeline.SingleCameraRequest {destination=buffer});
                RenderTexture.active=buffer;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active=prior;
                RenderTexture.ReleaseTemporary(buffer);
                WorkshopLibrary.Drop(image);
            }
        }
    }
}
