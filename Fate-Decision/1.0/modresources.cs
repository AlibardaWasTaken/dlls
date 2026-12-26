using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Mod{
    public class ModResources
    {

        public static Dictionary<string, Texture2D> Textures2D = new Dictionary<string, Texture2D>();

        public static Dictionary<string, Sprite> Sprites = new Dictionary<string, Sprite>();

        public static void LoadAllPngs()
        {
            string Location = ModAPI.Metadata.MetaLocation;
            string[] Files = Directory.GetFiles(Location, "*.png", SearchOption.AllDirectories);

            foreach (string file in Files)
            {
                var path = file.Substring(Location.Length + 1);

                Sprites.Add(Path.GetFileName(path), ModAPI.LoadSprite(path));
                Textures2D.Add(Path.GetFileName(path), ModAPI.LoadTexture(path));

                Debug.Log($"Loaded {path} successfully as {Path.GetFileName(path)}!");
            }
        }

        public static Sprite GetSprite(string name)
        {
            return Sprites.ContainsKey(name+".png") ? Sprites[name+".png"] : null;
        }

        public static Texture2D GetTexture2D(string name)
        {
            return Textures2D.ContainsKey(name+".png") ? Textures2D[name+".png"] : null;
        }
    }
}
