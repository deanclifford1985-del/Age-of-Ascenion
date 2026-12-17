using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Ascension.Tests
{
    public sealed class CrownmereInterfaceTests
    {
        const string Root="Assets/LivingSettlement/Resources/CrownmereUI/";
        const string Source="Docs/Production/Crownmere-UI/";

        [TestCase("Skin",6,36)]
        [TestCase("Sprites",24,0)]
        public void ApprovedIllustrations(string folder,int count,int inset)
        {
            var files=Directory.GetFiles(Root+folder,"*.png");
            Assert.AreEqual(count,files.Length);
            foreach(string file in files)
            {
                string path=file.Replace('\\','/');
                var texture=AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(texture,path);
                Assert.AreEqual(TextureImporterType.Sprite,texture.textureType,path);
                Assert.AreEqual(SpriteImportMode.Single,texture.spriteImportMode,path);
                Assert.IsTrue(texture.sRGBTexture,path);
                Assert.IsFalse(texture.mipmapEnabled,path);
                Assert.AreEqual(FilterMode.Bilinear,texture.filterMode,path);
                var settings=new TextureImporterSettings();
                texture.ReadTextureSettings(settings);
                Assert.AreEqual(SpriteMeshType.FullRect,settings.spriteMeshType,path);
                var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
                Assert.IsNotNull(sprite,path);
                Assert.AreEqual(Vector4.one*inset,sprite.border,path);
                string reference=Source+folder+"/"+Path.GetFileName(path);
                // Minimal Play Mode copies can omit Docs. Full checkouts must match.
                if(Directory.Exists(Source))
                    Assert.IsTrue(File.ReadAllBytes(reference).SequenceEqual(File.ReadAllBytes(path)),path);
            }
            var sprites=Resources.LoadAll<Sprite>("CrownmereUI");
            Assert.AreEqual(30,sprites.Length);
            Assert.AreEqual(30,sprites.Select(sprite=>sprite.name).Distinct().Count());
        }

        static string FromView(string method,object argument)
        {
            var type=Type.GetType("Ascension.Survey, Assembly-CSharp",true);
            return (string)type.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Static)
                .Invoke(null,new[]{argument});
        }

        [Test]
        public void BothPortraitSetsFollowFounderIds()
        {
            string[] names={"Ada","Bram","Cora","Edric","Linn"};
            foreach(int id in new[]{5,2,1,3,4})
            {
                string portrait=FromView("FaceKey",id);
                Assert.AreEqual(names[id-1],portrait);
                Assert.IsNotNull(Resources.Load<Sprite>("CrownmereUI/Sprites/"+portrait));
                Assert.IsNotNull(Resources.Load<Texture2D>("Founders/"+id));
            }
        }

        [TestCase("0s Ada  Wood at 16, 80 via 15, 80, INT 70, cost 32", "tree")]
        [TestCase("5s Bram  Building at 14, 81, 24 wood reserved", "Lumber Shed")]
        [TestCase("12s Linn  Frontier 34, 73, cost 98, 15 routes", "Scouting")]
        [TestCase("15s Cora  Delivered 8 Food to Campsite after 2 steps", "Delivered 8 Food")]
        public void ReadableActivityInEarlierSaves(string line,string visible)
        {
            string player=FromView("PlayerEntry",line);
            StringAssert.Contains(visible,player);
            StringAssert.DoesNotContain("cost ",player);
            StringAssert.DoesNotContain(", ",player);
            StringAssert.DoesNotContain("INT ",player);
        }
    }
}
