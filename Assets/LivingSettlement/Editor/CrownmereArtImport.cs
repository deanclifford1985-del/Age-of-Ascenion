using UnityEditor;
using UnityEngine;

namespace Ascension.Settlers
{
    // Scoped to the approved UI folder. Never touch founder renders or world textures.
    internal sealed class CrownmereArtImport : AssetPostprocessor
    {
        public const string Root = "Assets/LivingSettlement/Resources/CrownmereUI/";
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root, System.StringComparison.Ordinal)) return;
            bool skin = assetPath.StartsWith(Root + "Skin/", System.StringComparison.Ordinal);
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Sprite;
            t.spriteImportMode = SpriteImportMode.Single;
            t.npotScale = TextureImporterNPOTScale.None;
            var settings = new TextureImporterSettings();
            t.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteExtrude = 0;
            settings.spriteGenerateFallbackPhysicsShape = false;
            t.SetTextureSettings(settings);
            t.spriteBorder = skin ? Vector4.one * 36 : Vector4.zero;
            t.spritePixelsPerUnit = 100;
            t.alphaIsTransparency = skin;
            t.sRGBTexture = true;
            t.mipmapEnabled = false;
            t.isReadable = false;
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = TextureWrapMode.Clamp;
            t.maxTextureSize = 1024;
            t.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
