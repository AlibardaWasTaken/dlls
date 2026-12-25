
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace QuanLib{
    public static class ABloader{
        private static Type _ABType;
        private static MethodInfo _loadFromFile;
        private static MethodInfo _loadFromBundle;
        private static MethodInfo _unloadBundle;
        private static MethodInfo _GetAllLoadedAssetBundles;
        public static T LoadFromAB<T>(object AB, string name)
        {
            return (T)_loadFromBundle.Invoke(AB, new object[] { name, typeof(T) });
        }

        public static object LoadFromFile(string patch)
        {
            object bundle = null;
            foreach (object i in ABloader.GetAllLoadedAssetBundles()){
                if (i.GetPropertyRef<string>("name") == Path.GetFileName(patch)){
                    bundle=i;
                    break;
                }
            }
            if (bundle == null) bundle = _loadFromFile.Invoke(null, new object[] { Path.Combine(StaticValues.MetaData.MetaLocation, patch) });
            return bundle;
        }

        public static void UnloadAB(object AB)
        {
            _unloadBundle.Invoke(AB, new object[] { false });
        }

        public static Assembly DllActivator(string path){
            var Loaderbytes = File.ReadAllBytes(path);
            return Assembly.Load(Loaderbytes);
        }

        public static object[] GetAllLoadedAssetBundles()=>(object[])_GetAllLoadedAssetBundles.Invoke(null, null);

        static ABloader(){
            _ABType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");

            _loadFromFile = _ABType.GetMethod("LoadFromFile", new[] { typeof(string) });
            _loadFromBundle = _ABType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
            _unloadBundle = _ABType.GetMethod("Unload");
            _GetAllLoadedAssetBundles = _ABType.GetMethod("GetAllLoadedAssetBundles");
        }
    }
    public static class StaticValues{
        public static ModMetaData MetaData = ModAPI.Metadata;
        public static GameObject FirePrefab;
        public static TMP_FontAsset Font;

        static StaticValues(){
            FirePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").transform.gameObject;
            Font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
        }
    }
    public static class Production{
        public static bool State = false;
        public static Dictionary<string,string> Links = new Dictionary<string, string>();
        public static string Name;
        public static void ShowAds(){
            if (!State) return;
            if (PlayerPrefs.GetInt($"{StaticValues.MetaData.Name}_QL_AD")!=1){
                DialogBoxManager.Dialog($"{StaticValues.MetaData.Name}<color=white>\nCheck out our Discord server for more mods and new sneak peeks.",
                    Links.Select(i => new DialogButton(i.Key, false, () => UnityEngine.Application.OpenURL(i.Value))).Concat(
                        new DialogButton[1]{new DialogButton("Close", true, ()=>{
                            DialogBoxManager.Notification($"Thanks for downloading our mod - {Name}");
                        })}
                    ).ToArray()
                );
                PlayerPrefs.SetInt($"{StaticValues.MetaData.Name}_QL_AD",1);
            }
        }
    }
    public static class Functions{
        public static void TeleportTo(this PersonBehaviour self, Vector3 position){
            self.transform.position=position-(self.Limbs[0].transform.position-self.transform.position);
        }
        public static object InvokeMethodRef(this object obj, string nameMethod, params object[] args)
        {
            return obj.GetType().GetMethod(nameMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(obj, args);
        }
        public static object InvokeMethodRef(this object obj, string nameMethod)
        {
            return obj.GetType().GetMethod(nameMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(obj, Array.Empty<object>());
        }
        public static object InvokeMethodRef(this Type type, string nameMethod)
        {
            return type.GetMethod(nameMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, Array.Empty<object>());
        }
        public static object InvokeMethodRef(this Type type, string nameMethod, params object[] args)
        {
            return type.GetMethod(nameMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, args);
        }
        public static T InvokeMethodRef<T>(this Type type, string nameMethod)
        {
            return (T)InvokeMethodRef(type, nameMethod);
        }
        public static T InvokeMethodRef<T>(this object obj, string nameMethod)
        {
            return (T)InvokeMethodRef(obj, nameMethod);
        }
        public static T InvokeMethodRef<T>(this Type type, string nameMethod, params object[] args)
        {
            return (T)InvokeMethodRef(type, nameMethod, args);
        }
        public static T InvokeMethodRef<T>(this object obj, string nameMethod, params object[] args)
        {
            return (T)InvokeMethodRef(obj, nameMethod, args);

        }
        public static float GetDir(float n){
            return n>0?1:-1;
        }
        public static void SetFieldRef(this object obj, string nameField, object value)
        {
            obj.GetType().GetField(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).SetValue(obj, value);
        }
        public static object GetFieldRef(this object obj, string nameField)
        {
            return obj.GetType().GetField(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(obj);
        }

        public static T GetPropertyRef<T>(this object obj, string nameField)
        {
            return (T)obj.GetType().GetProperty(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(obj);
        }

        public static void SetPropertyRef(this object obj, string nameField, object value)
        {
            obj.GetType().GetProperty(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).SetValue(obj, value);
        }

        public static A GetFieldRef<T, A>(string nameField)
        {
            return (A)typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(null);
        }
        public static A GetFieldRef<A>(this Type type,string nameField)
        {
            return (A)type.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(null);
        }

        public static string[] GetDirectories(string path, string searchPattern){
            return Directory.Exists(path) ? Directory.GetDirectories(path, searchPattern) : new string[0];
        }

        public static string[] GetDirectories(string path){
            return Directory.Exists(path) ? Directory.GetDirectories(path) : new string[0];
        }        
        public static void CreateCyclingDialog(string label, DialogButton[] Buttons, int ButtonsPerPage = 3, UnityAction OnClose = null){
            if (Buttons.Length > 0){
                List<DialogButton[]> Pages = new List<DialogButton[]>();

                int index = 0;

                List<DialogButton> CPage = new List<DialogButton>(){
                    new DialogButton("Previous", true, ()=>{
                        index-=1;
                        index = index<0 ? 0 : index;
                        DialogBox dlg1=DialogBoxManager.Dialog(label, Pages[index].ToArray());
                        dlg1.ApplyVerticalDialog();
                    })
                };

                for (int i = 0; i<Buttons.Length; i++){
                    CPage.Add(Buttons[i]);
                    if ((i+1) % ButtonsPerPage == 0){
                        CPage.Add(new DialogButton("Next", true, ()=>{
                            index+=1;
                            index = index>(Pages.Count-1) ? (Pages.Count-1) : index;
                            DialogBox dlg1=DialogBoxManager.Dialog(label, Pages[index].ToArray());
                            dlg1.ApplyVerticalDialog();
                        }));
                        CPage.Add(new DialogButton("Close", true, ()=>OnClose?.Invoke()));
                        Pages.Add(CPage.ToArray());
                        CPage = new List<DialogButton>(){
                            new DialogButton("Previous", true, ()=>{
                                index-=1;
                                index = index<0 ? 0 : index;
                                DialogBox dlg1=DialogBoxManager.Dialog(label, Pages[index].ToArray());
                                dlg1.ApplyVerticalDialog();
                            })
                        };
                    }
                }
                if (CPage.Count >= 1){
                    CPage.Add(new DialogButton("Next", true, ()=>{
                        index+=1;
                        index = index>(Pages.Count-1) ? (Pages.Count-1) : index;
                        DialogBox dlg1=DialogBoxManager.Dialog(label, Pages[index].ToArray());
                        dlg1.ApplyVerticalDialog();
                    }));
                    CPage.Add(new DialogButton("Close", true, ()=>OnClose?.Invoke()));
                    Pages.Add(CPage.ToArray());
                    CPage = new List<DialogButton>(){
                        new DialogButton("Previous", true, ()=>{
                            index-=1;
                            index = index<0 ? 0 : index;
                            DialogBox dlg1=DialogBoxManager.Dialog(label, Pages[index].ToArray());
                            dlg1.ApplyVerticalDialog();
                        })
                    };
                }                
                DialogBox dlg=DialogBoxManager.Dialog(label, Pages[0]);
                dlg.ApplyVerticalDialog();
            }else{
                DialogBoxManager.Dialog($"{label}\nNone", new DialogButton[1]{
                    new DialogButton("Close", true, ()=>OnClose?.Invoke())
                });
            }
        }
        public static void ApplyVerticalDialog(this DialogBox Dialog){
            UnityEngine.Object.DestroyImmediate(Dialog.DialogButtonHolder.GetComponent<HorizontalLayoutGroup>());
            Dialog.DialogButtonHolder.GetComponent<LayoutElement>().preferredHeight = Dialog.Buttons.Length * 100;
            VerticalLayoutGroup vert = Dialog.DialogButtonHolder.gameObject.AddComponent<VerticalLayoutGroup>();
            vert.padding = new RectOffset(10, 10, 10, 10);
            vert.spacing = 10;
            vert.childAlignment = TextAnchor.MiddleCenter;
        }
        public static float DirToDeg(Vector2 Dir){
            Vector2 dir = Dir.normalized;
            return Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
        }
        public static Vector2 DegToDir(float Deg){
            float rad = Deg * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(rad),Mathf.Cos(rad));
        }
        public static SpriteRenderer CreateAccessory(string name, Transform parent, Sprite sprite, bool Advanced = true, string LayerName = "Foreground", int sortingOrder = 0, bool Glow = false){
            var childObject = new GameObject(name);
            childObject.AddComponent<Optout>();

            childObject.transform.position = parent.position;
            childObject.transform.SetParent(parent);

            childObject.transform.localPosition = new Vector3(0f, 0f);
            childObject.transform.rotation = parent.rotation;
            childObject.transform.localScale = new Vector3(1f, 1f);

            var childSprite = childObject.AddComponent<SpriteRenderer>();
            childSprite.sprite = sprite;
            childSprite.sortingLayerName = LayerName;
            childSprite.sortingOrder = sortingOrder;

            Color col;

            if (Glow){
                col = MostUsedColor(sprite);
                SpriteRenderer glow = CreateAccessory(name+" Glow Sprite", childObject.transform, sprite, false, LayerName, sortingOrder, false);
                glow.material = ModAPI.FindMaterial("VeryBright");
                ModAPI.CreateLight(childObject.transform, new Color(col.r, col.g, col.b, 1f), 0.5f, 0.6f);
            }

            if (!parent.gameObject.TryGetComponent(out LimbBehaviour Limb)) return childSprite;

            return childSprite;
        }
        public static bool HasOneOfComponents(this GameObject gameObject, params Type[] types){
            foreach (Component Comp in gameObject.GetComponents<Component>()){
                if (types.Contains(Comp.GetType())) return true;
            }
            return false;
        }
        public static void OpenColourInputDialog(Color initialValue, string title, string description, Action<Color> setValueFunction)
        {
            ColorpickerDialogBehaviour instance = ColorpickerDialogBehaviour.Instance;

            instance.Title.text = title;
            instance.Description.text = description;
            instance.Open(initialValue);

            instance.OnApply.RemoveAllListeners();
            instance.OnCancel.RemoveAllListeners();
            instance.OnApply.AddListener(color =>
            {
                setValueFunction(color);
            });
        }
        public static void QLFixColliders(this GameObject self, float Accurate=10f, bool RefreshOutline = true){
            self.transform.localScale*=Accurate;
            self.FixColliders();
            if (RefreshOutline){
                self.GetComponent<PhysicalBehaviour>().RefreshOutline();
            }
            self.transform.localScale/=Accurate;
        }
        public static ParticleSystem CreateFire(Color Color, Transform parent=null, Vector3 Offset=default){
            GameObject Fire = GameObject.Instantiate(StaticValues.FirePrefab, parent);
            ParticleSystem particle = Fire.GetComponent<ParticleSystem>();

            ParticleSystem.ColorOverLifetimeModule ColorOverLifetime = particle.colorOverLifetime;
            ColorOverLifetime.color = new ParticleSystem.MinMaxGradient(Color, Color);

            ParticleSystem.MainModule main_light = Fire.transform.Find("SpriteLightFlash").gameObject.GetComponent<ParticleSystem>().main;
            main_light.startColor = Color;
            
            if (Offset!=default){
                Fire.transform.localPosition = Offset;
            }

            return particle;
        }
        public static void CreatePicker<T>(UnityAction<T> PickedFunction) where T:Component{
            GameObject Picker = new GameObject("Picker");
            OtherBehaviours.Picker PickerComponent = Picker.AddComponent<OtherBehaviours.Picker>();
            PickerComponent.Upds(PickedFunction);
        }
        public static IEnumerator CreateText(string Message, Transform Parent, float Duration, Color color){
            var textstorageobject = new GameObject("Text");
            textstorageobject.transform.SetParent(Parent);
            textstorageobject.transform.localRotation = Quaternion.Euler(0,0,0);
            var textstorage = textstorageobject.AddComponent<TextMeshPro>();
            textstorageobject.transform.localPosition = new Vector3(0f, 0.5f);
            textstorage.fontSize = 2.5f;
            textstorage.font = StaticValues.Font;
            textstorage.text = Message;
            textstorage.alignment = TextAlignmentOptions.Center;
            textstorage.color = color;
            textstorage.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textstorage.verticalAlignment = VerticalAlignmentOptions.Middle;

            yield return new WaitForSeconds(Duration);
            GameObject.Destroy(textstorageobject);
        }
        public static void LookAt2D(this Transform self, Vector3 targetPosition)
        {
            Vector3 direction = targetPosition - self.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            self.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        public static void Heal(this LimbBehaviour Limb){
            Limb.HealBone();
            Limb.Health = Limb.InitialHealth;
            Limb.Numbness = 0.0f;
            Limb.CirculationBehaviour.HealBleeding();
            Limb.CirculationBehaviour.IsPump = Limb.CirculationBehaviour.WasInitiallyPumping;
            Limb.CirculationBehaviour.BloodFlow = 1f;
            Limb.CirculationBehaviour.AddLiquid(Limb.GetOriginalBloodType(), Mathf.Max(0.0f, 1f - Limb.CirculationBehaviour.GetAmount(Limb.GetOriginalBloodType())));
            Limb.BruiseCount = 0;
            Limb.CirculationBehaviour.GunshotWoundCount = 0;
            Limb.CirculationBehaviour.StabWoundCount = 0;

            Limb.LungsPunctured = false;

            Limb.PhysicalBehaviour.Temperature = Limb.BodyTemperature;
            Limb.PhysicalBehaviour.BurnProgress = 0f;

            Limb.SkinMaterialHandler.AcidProgress = 0f;
            Limb.SkinMaterialHandler.RottenProgress = 0f;

            for (int i=0; i<128; ++i){
                Limb.SkinMaterialHandler.damagePoints[i].z = 0f;
            }
            Limb.SkinMaterialHandler.Sync();

            if (Limb.PhysicalBehaviour.OnFire) Limb.PhysicalBehaviour.Extinguish();
        }
        public static void Heal(this PersonBehaviour Person){
            Person.Braindead = false;
            Person.BrainDamaged = false;
            Person.BrainDamagedTime = 0f;
            Person.SeizureTime = 0f;

            Person.Consciousness = 1f;
            Person.ShockLevel = 0f;
            Person.PainLevel = 0f;
            Person.OxygenLevel = 1f;
            Person.AdrenalineLevel = 1f;
        }
        public static void Modify(this List<ContextMenuButton> Buttons, string Identity, ContextMenuButton New){
            for (int i=0; i<Buttons.Count; ++i){
                if (Buttons[i].Identity == Identity){
                    Buttons[i] = new ContextMenuButton(Identity, New.LabelGetter(), New.Description, New.Actions.ToArray());
                    break;
                }
            }
        }
        private static Texture2D SpriteToTexture(Sprite sprite)
        {
            if (sprite == null) return null;

            Texture2D sourceTexture = sprite.texture;
            if (sourceTexture == null) return null;

            Texture2D readableTex = new Texture2D(
                (int)sprite.rect.width,
                (int)sprite.rect.height,
                TextureFormat.RGBA32,
                false
            );

            var pixels = sourceTexture.GetPixels(
                (int)sprite.textureRect.x,
                (int)sprite.textureRect.y,
                (int)sprite.textureRect.width,
                (int)sprite.textureRect.height
            );
            readableTex.SetPixels(pixels);
            readableTex.Apply();

            return readableTex;
        }        
        private static Dictionary<Sprite, Color[]> colorCache = new Dictionary<Sprite, Color[]>();
        public static Color[] GetThreeMostUsedColors(Sprite sprite)
        {
            if (colorCache.TryGetValue(sprite, out Color[] cachedColors))
            {
                return cachedColors;
            }

            Texture2D texture = SpriteToTexture(sprite);
            if (texture == null)
            {
                return new Color[0];
            }

            Color32[] pixels = texture.GetPixels32();

            Dictionary<Color32, int> frequencyDict = new Dictionary<Color32, int>();
            foreach (var pixel in pixels)
            {
                if (pixel.a == 0)
                {
                    continue;
                }

                if (!frequencyDict.ContainsKey(pixel))
                {
                    frequencyDict[pixel] = 0;
                }
                frequencyDict[pixel]++;
            }

            var sortedFrequencies = frequencyDict.OrderByDescending(kvp => kvp.Value).Take(3);

            List<Color> topColors = new List<Color>();
            foreach (var kvp in sortedFrequencies)
            {
                topColors.Add(kvp.Key);
            }

            Color[] threeMostUsed = topColors.ToArray();
            colorCache[sprite] = threeMostUsed;

            return threeMostUsed;
        }
        public static Dictionary<Texture2D, Color> MostUsedColorCache = new Dictionary<Texture2D, Color>();
        public static Color MostUsedColor(Texture2D Texture){
            if (MostUsedColorCache.TryGetValue(Texture, out Color color)) return color;
            Dictionary<Color,int> Counter = new Dictionary<Color, int>();
            Color result = Color.black;
            int maxA = 0;
            for (int i=0; i<Texture.width; ++i){
                for (int j=0; j<Texture.height; ++j){
                    Color pix = Texture.GetPixel(i,j);
                    if (pix.a==0) continue;
                    if (!Counter.ContainsKey(pix)) Counter.Add(pix, 0);
                    ++Counter[pix];
                    if (Counter[pix]>maxA){
                        result = pix;
                        maxA = Counter[pix];
                    }
                }
            }
            MostUsedColorCache[Texture] = result;
            return result;
        }
        public static Color MostUsedColor(Sprite Sprite){
            Texture2D Texture = SpriteToTexture(Sprite);
            if (MostUsedColorCache.TryGetValue(Texture, out Color color)) return color;
            Dictionary<Color,int> Counter = new Dictionary<Color, int>();
            Color result = Color.black;
            int maxA = 0;
            for (int i=0; i<Texture.width; ++i){
                for (int j=0; j<Texture.height; ++j){
                    Color pix = Texture.GetPixel(i,j);
                    if (pix.a==0) continue;
                    if (!Counter.ContainsKey(pix)) Counter.Add(pix, 0);
                    ++Counter[pix];
                    if (Counter[pix]>maxA){
                        result = pix;
                        maxA = Counter[pix];
                    }
                }
            }
            MostUsedColorCache[Texture] = result;
            return result;
        }        
        public static Dictionary<Color, Texture2D> TextureColorCache = new Dictionary<Color, Texture2D>();
        public static void CreateCollider(SpriteRenderer sr, float alphaThreshold = 0.1f)
        {
            if (sr == null || sr.sprite == null)
                return;

            var go = sr.gameObject;
            var collider = go.GetComponent<PolygonCollider2D>() ?? go.AddComponent<PolygonCollider2D>();
            collider.pathCount = 0;

            Sprite sprite = sr.sprite;
            Texture2D tex = sprite.texture;
            if (!tex.isReadable)
                return;

            Rect tRect = sprite.textureRect;
            Vector2 tOffset = sprite.textureRectOffset;
            int w = (int)tRect.width;
            int h = (int)tRect.height;

            Color[] pixels = tex.GetPixels((int)tRect.x, (int)tRect.y, w, h);
            bool[,] mask = new bool[w, h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    mask[x, y] = pixels[y * w + x].a >= alphaThreshold;

            var segments = new Dictionary<Edge, int>();
            void AddSeg(int x1, int y1, int x2, int y2)
            {
                var e = new Edge(x1, y1, x2, y2);
                if (segments.ContainsKey(e)) segments[e]++;
                else segments[e] = 1;
            }

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (!mask[x, y]) continue;
                    if (y == 0 || !mask[x, y - 1]) AddSeg(x, y, x + 1, y);
                    if (y == h - 1 || !mask[x, y + 1]) AddSeg(x + 1, y + 1, x, y + 1);
                    if (x == 0 || !mask[x - 1, y]) AddSeg(x, y + 1, x, y);
                    if (x == w - 1 || !mask[x + 1, y]) AddSeg(x + 1, y, x + 1, y + 1);
                }

            var border = new List<Edge>();
            foreach (var kv in segments)
                if (kv.Value == 1)
                    border.Add(kv.Key);

            var loops = BuildLoops(border);

            float ppu = sprite.pixelsPerUnit;
            Vector2 pivot = sprite.pivot;
            collider.pathCount = loops.Count;

            for (int i = 0; i < loops.Count; i++)
            {
                var pts = loops[i];
                var path = new Vector2[pts.Count];
                for (int j = 0; j < pts.Count; j++)
                {
                    Vector2 fullSpacePx = new Vector2(pts[j].x, pts[j].y) + tOffset;
                    path[j] = (fullSpacePx - pivot) / ppu;
                }
                collider.SetPath(i, path);
            }
        }

        private struct Edge
        {
            public readonly int x1, y1, x2, y2;
            public Edge(int ax, int ay, int bx, int by)
            {
                if (ax < bx || (ax == bx && ay < by))
                {
                    x1 = ax; y1 = ay; x2 = bx; y2 = by;
                }
                else
                {
                    x1 = bx; y1 = by; x2 = ax; y2 = ay;
                }
            }
            public override bool Equals(object obj)
            {
                return obj is Edge e && e.x1 == x1 && e.y1 == y1 && e.x2 == x2 && e.y2 == y2;
            }
            public override int GetHashCode()
            {
                unchecked { return (x1 * 397 ^ y1) * 397 ^ x2 * 397 ^ y2; }
            }
        }

        private static List<List<Vector2>> BuildLoops(List<Edge> edges)
        {
            var loops = new List<List<Vector2>>();
            var edgeList = new List<Edge>(edges);

            while (edgeList.Count > 0)
            {
                var loop = new List<Vector2>();
                var e = edgeList[0]; edgeList.RemoveAt(0);
                Vector2 start = new Vector2(e.x1, e.y1);
                Vector2 curr = new Vector2(e.x2, e.y2);
                loop.Add(start);
                loop.Add(curr);

                bool closed = false;
                while (!closed)
                {
                    bool match = false;
                    for (int i = 0; i < edgeList.Count; i++)
                    {
                        var ne = edgeList[i];
                        Vector2 a = new Vector2(ne.x1, ne.y1);
                        Vector2 b = new Vector2(ne.x2, ne.y2);
                        if (a == curr || b == curr)
                        {
                            Vector2 next = (a == curr) ? b : a;
                            loop.Add(next);
                            curr = next;
                            edgeList.RemoveAt(i);
                            match = true;
                            if (curr == start) closed = true;
                            break;
                        }
                    }
                    if (!match) break;
                }

                loops.Add(loop);
            }

            return loops;
        }
        public static string ColorText(string color, string text)=>$"<color={color}>{text}<color=white>";        
        public static Texture2D CreateTextureFromSprite(Sprite sprite, Texture2D Tex, Rect targetRect){
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)sprite.rect.width) / 2;
            int yOffset = (height - (int)sprite.rect.height) / 2;

            for (int y = 0; y < (int)sprite.rect.height; y++)
            {
                for (int x = 0; x < (int)sprite.rect.width; x++)
                {
                    Color color = Tex.GetPixel((int)sprite.rect.x + x, (int)sprite.rect.y + y);
                    texture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }
            texture.Apply();
            return texture;
        }
        public static Texture2D Clone(Texture2D Tex)
        {
            RenderTexture rt = RenderTexture.GetTemporary(Tex.width, Tex.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
            Graphics.Blit(Tex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D clone = new Texture2D(Tex.width, Tex.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            clone.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            clone.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return clone;
        }
        public static Texture2D Clone(Texture2D Tex, Rect rect)
        {
            RenderTexture rt = RenderTexture.GetTemporary(Tex.width, Tex.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
            Graphics.Blit(Tex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            Texture2D clone = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            clone.ReadPixels(rect, 0, 0);
            clone.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            return clone;
        }
        public static Texture2D DeepClone(Texture2D Tex){
            Texture2D texture = new Texture2D(Tex.width, Tex.height, TextureFormat.RGBA32, false){
                filterMode = FilterMode.Point,
                anisoLevel = 0
            };
            texture.SetPixels(Tex.GetPixels());
            return texture;
        }
        public static Sprite Clone(Sprite spr)
        {
            return Sprite.Create(Clone(spr.texture), new Rect(spr.rect.position, spr.rect.size), Vector2.one * .5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
        }
        public static Sprite Clone(Sprite spr, Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(spr.rect.position, spr.rect.size), Vector2.one * .5f, spr.pixelsPerUnit, 0U, SpriteMeshType.FullRect, spr.border, false);
        }
        public static Sprite CreateSprite(Rect rect, Texture2D tex)
        {
            return Sprite.Create(tex, new Rect(rect.x, rect.y, rect.width, rect.height), Vector2.one * .5f, 35f);
        }
        public static Sprite CreateSprite(Texture2D tex, float ppu = 35f) {
            return Sprite.Create(
                tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                ppu,
                0U,
                SpriteMeshType.FullRect,
                Vector4.zero,
                false
            );
        }
        public static int GetArea(Texture2D Tex, Rect rect = default){
            int res = 0;
            if (rect != default){
                foreach (Color i in Tex.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height)){
                    if (i.a > 0) ++res;
                }
            }
            else{
                foreach (Color i in Tex.GetPixels()){
                    if (i.a > 0) ++res;
                }
            }
            return res;
        }
    }
    public static class OtherBehaviours{
        public class SlowHide : MonoBehaviour{
            IEnumerator Start(){
                SpriteRenderer SR = gameObject.GetComponent<SpriteRenderer>();
                while (SR.color.a > 0){
                    SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, SR.color.a - Time.deltaTime);
                    yield return new WaitForEndOfFrame();
                }
                Destroy(this);
            }
        }
        public class SlowShow : MonoBehaviour{
            IEnumerator Start(){
                SpriteRenderer SR = gameObject.GetComponent<SpriteRenderer>();
                SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, 0);
                while (SR.color.a < 1){
                    SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, SR.color.a + Time.deltaTime);
                    yield return new WaitForEndOfFrame();
                }
                Destroy(this);
            }
        }
        public class Picker : MonoBehaviour{
            private LightSprite Light;
            public void Upds<T>(UnityAction<T> Action) where T:Component{
                Light = ModAPI.CreateLight(null, Color.yellow, 1, 3);
                StartCoroutine(Upd(Action));
            }
            public IEnumerator Upd<T>(UnityAction<T> Action) where T:Component{
                Light.transform.position = Global.main.MousePosition;
                if (Input.GetMouseButtonDown(0) && SelectionController.Main.CurrentlyUnderMouse){
                    Component Comp = SelectionController.Main.CurrentlyUnderMouse.gameObject.GetComponent(typeof(T));
                    if (Comp){
                        Action.Invoke((T)Comp);

                        Destroy(Light.gameObject);
                        Destroy(gameObject);
                    }
                }
                yield return new WaitForEndOfFrame();
                StartCoroutine(Upd(Action));
            }
        }
        public class LinkedRopeDecor : DecalableObj
        {
            public RopeDecorManager linked;

            public override void Shoot(Shot shot)
            {
                if (this.limb != null)
                {
                    Color computedColor = limb.CirculationBehaviour.GetComputedColor(limb.GetOriginalBloodType().Color);
                    Decal(new DecalInstruction(limb.BloodDecal, shot.point, computedColor, 1f));
                }
            }

            public override void Decal(DecalInstruction instruction)
            {
                if (linked == null)
                {
                    Destroy(this);
                    return;
                }

                if (!UserPreferenceManager.Current.Decals)
                {
                    return;
                }
                if(linked.shouldbeDirty == false)
                {
                    return;
                }

                var rand = UnityEngine.Random.Range(1, 4);
                for (int i = 0; i < rand; i++)
                {
                    var closestClothPieces = linked.clothPieces.PickRandom();

                    if (piecedic.ContainsKey(closestClothPieces) == false)
                    {
                        var decalcont = new CoolHashSet<DecalControllerBehaviour>();
                        piecedic.Add(closestClothPieces, decalcont);
                    }
                    piecedic.TryGetValue(closestClothPieces, out var hashset);

                    if (!hashset.Any(e => e.DecalDescriptor == instruction.type))
                    {
                        DecalControllerBehaviour decalControllerBehaviour = closestClothPieces.gameObject.AddComponent<DecalControllerBehaviour>();
                        decalControllerBehaviour.DecalDescriptor = instruction.type;
                        decalControllerBehaviour.Decal(instruction);
                        hashset.PAdd(decalControllerBehaviour);
                    }
                }
            }

            private Dictionary<Rigidbody2D, CoolHashSet<DecalControllerBehaviour>> piecedic = new Dictionary<Rigidbody2D, CoolHashSet<DecalControllerBehaviour>>();
        }        
        public class RopeDecorManager : MonoBehaviour
        {
            public List<Rigidbody2D> clothPieces = new List<Rigidbody2D>();
            public List<SpriteRenderer> renderers = new List<SpriteRenderer>();

            public bool isDynamic = true;
            public bool IsDunAltMode = true;
            public LimbBehaviour lmb;

            public bool shouldbeDirty = true;

            private void Start()
            {
                lmb.gameObject.AddComponent<LinkedRopeDecor>().linked = this;
            }

            public void AddRB(Rigidbody2D rb)
            {
                clothPieces.Add(rb);
                renderers.Add(rb.GetComponent<SpriteRenderer>());
            }

            private void Update()
            {
                if (Global.main.Paused == true && clothPieces[0].interpolation == RigidbodyInterpolation2D.Interpolate)
                {
                    foreach (var decor in clothPieces)
                    {
                        decor.interpolation = RigidbodyInterpolation2D.None;
                    }
                }
                else if (Global.main.Paused == false && clothPieces[0].interpolation == RigidbodyInterpolation2D.None)
                {
                    foreach (var decor in clothPieces)
                    {
                        decor.interpolation = RigidbodyInterpolation2D.Interpolate;
                    }
                }
            }
        }        
        public class DamagableLinked : MonoBehaviour
        {
            public LimbBehaviour limb;
            public SpriteRenderer spr;
            public Material Material;
            public float DamageMultiplier = 0.4f;

            public void Start()
            {
                var newmat = Instantiate(Material);
                newmat.SetTexture("_MainTex", spr.sprite.texture);
                newmat.SetFloat("_DamageMultiplier", DamageMultiplier);
                newmat.SetColor("_BloodColor", limb.CirculationBehaviour.GetComputedColor());
                spr.material = newmat;

                if(this.gameObject.TryGetComponent<LinkedDynamicDecor>(out var dec))
                {
                    dec.Linked.shouldBeDirty = false;
                }
                if (this.transform.parent.TryGetComponent<RopeDecorManager>(out var ropeman))
                {
                    ropeman.shouldbeDirty = false;
                }
            }

            protected void Update()
            {
                if (limb == null)
                {
                    Destroy(this);
                }

                if(limb.SkinMaterialHandler.renderer.material.shader.name != "Jaap/BodyShader")
                {
                    return;
                }

                var combinedprog = Mathf.Clamp01(limb.SkinMaterialHandler.renderer.material.GetFloat("_BurnProgress") + limb.SkinMaterialHandler.renderer.material.GetFloat("_AcidProgress"));

                spr.material.SetFloat("_BurnProgress", combinedprog);
          

                spr.material.SetVectorArray(ShaderProperties.Get("_DamagePoints"), limb.SkinMaterialHandler.renderer.material.GetVectorArray(ShaderProperties.Get("_DamagePoints")));
                spr.material.SetInt(ShaderProperties.Get("_DamagePointCount"), limb.SkinMaterialHandler.renderer.material.GetInt(ShaderProperties.Get("_DamagePointCount")));
            }
        }
        public abstract class AbstractDecor : MonoBehaviour{
        }
        public class DynamicDecoration : AbstractDecor
        {
            public float BurnHold = 0.5f;
            public float AcidHold = 0.4f;
            private LimbBehaviour limb;

            [SkipSerialisation]
            public GameObject _obj;

            public bool IsinAltMod;
            public LightSprite Lsprite;
            public bool IsActive = true;
            public SpriteRenderer sprrend;
            public bool shouldBeDirty = true;
            public void Init(LimbBehaviour Fromlimb, GameObject obj, bool isinAltMod = false)
            {
                limb = Fromlimb;
                _obj = obj;
                IsinAltMod = isinAltMod;
            }

            public void ChangeColor(Color color)
            {
                if (sprrend != null)
                    sprrend.color = color;

                if (Lsprite != null)
                    Lsprite.Color = new Color(color.r, color.g, color.b, 1f);
            }
        }
        public class LinkedDynamicDecor : DecalableObj
        {
            public DynamicDecoration Linked;

            public override void Shoot(Shot shot)
            {
                if (this.limb != null)
                {
                    Color computedColor = limb.CirculationBehaviour.GetComputedColor(limb.GetOriginalBloodType().Color);
                    Decal(new DecalInstruction(limb.BloodDecal, shot.point, computedColor, 1f));
                }
            }

            public override void Decal(DecalInstruction instruction)
            {
                if (Linked == null)
                {
                    Destroy(this);
                    return;
                }

                if (!UserPreferenceManager.Current.Decals)
                {
                    return;
                }

                if (Linked.shouldBeDirty == false)
                    return;

                if (Linked.IsActive == false || Linked.IsinAltMod == false)
                {
                    return;
                }

                if (!this.decalControllers.Any(e => e.DecalDescriptor == instruction.type))
                {
                    DecalControllerBehaviour decalControllerBehaviour = Linked._obj.gameObject.AddComponent<DecalControllerBehaviour>();
                    decalControllerBehaviour.DecalDescriptor = instruction.type;
                    decalControllerBehaviour.Decal(instruction);
                    this.decalControllers.Add(decalControllerBehaviour);
                }
            }
        }
        public class DecalableObj : MonoBehaviour
        {
            public readonly CoolHashSet<DecalControllerBehaviour> decalControllers = new CoolHashSet<DecalControllerBehaviour>();
            public float cleantimer;
            public float cleanuptime = 35;
            public LimbBehaviour limb;

            public void Awake()
            {
                limb = this.GetComponent<LimbBehaviour>();
            }

            public virtual void Shoot(Shot shot)
            {
                if (this.limb != null)
                {
                    Color computedColor = limb.CirculationBehaviour.GetComputedColor(limb.GetOriginalBloodType().Color);
                    Decal(new DecalInstruction(limb.BloodDecal, shot.point, computedColor, 1f));
                }
            }

            public virtual void Decal(DecalInstruction instruction)
            {
                if (!UserPreferenceManager.Current.Decals)
                {
                    return;
                }
                if (!this.decalControllers.Any((DecalControllerBehaviour e) => e.DecalDescriptor == instruction.type))
                {
                    DecalControllerBehaviour decalControllerBehaviour = gameObject.AddComponent<DecalControllerBehaviour>();
                    decalControllerBehaviour.DecalDescriptor = instruction.type;
                    decalControllerBehaviour.Decal(instruction);
                    this.decalControllers.PAdd(decalControllerBehaviour);
                }
            }

            private void Update()
            {
                cleantimer += Time.deltaTime;
                if (this.cleantimer > cleanuptime)
                {
                    cleantimer = 0;
                    if (this.decalControllers != null && this.decalControllers.Any<DecalControllerBehaviour>())
                    {
                        decalControllers.ElementAt(UnityEngine.Random.Range(0, decalControllers.Count)).Clear();
                    }
                }
            }
        }
    }
    public static class HumanoidBehaviours{
        public class TransformationPixelToPixel : MonoBehaviour{
            public Texture2D TextureTo;
            public Texture2D SelfTexture;
            public PersonBehaviour Person;
            private Texture2D clone;
            private List<SpriteRenderer> OAccessories = new List<SpriteRenderer>();
            public SpriteRenderer[] Accessories = new SpriteRenderer[]{};
            private void Start(){
                if (Person==null){
                    Person = gameObject.GetComponent<PersonBehaviour>();
                }

                SelfTexture = Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture;

                clone = Functions.Clone(SelfTexture);
            }
            public void ChangeToTarget(){
                StopAllCoroutines();
                OAccessories = new List<SpriteRenderer>();
                foreach (SpriteRenderer SR in transform.GetComponentsInChildren<SpriteRenderer>()){
                    if (SR.gameObject.HasComponent<LimbBehaviour>()) continue;
                    OAccessories.Add(SR);
                }
                if (Accessories!=null){
                    ChangeAccessoriesToTarget();
                }
                StartCoroutine(Animate(TextureTo));
            }
            private void ChangeAccessoriesToTarget(){
                foreach (SpriteRenderer SR in OAccessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowHide>();
                }
                foreach (SpriteRenderer SR in Accessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowShow>();
                }                
            }
            private IEnumerator Animate(Texture2D Texture2){
                Person.SetBodyTextures(clone);
                for (int y=clone.height-1; y>=0; --y){
                    for (int x=clone.width-1; x>=1; x-=2){
                        Color TargetPixel = Texture2.GetPixel(x,y);
                        clone.SetPixel(x,y, TargetPixel);
                        Color TargetPixel2 = Texture2.GetPixel(x-1,y);
                        clone.SetPixel(x-1,y, TargetPixel2);
                        clone.Apply();
                        if (Mathf.Max(TargetPixel.a, TargetPixel2.a) > 0){
                            yield return new WaitForSeconds(.0001f);
                        }
                    }
                    yield return new WaitForSeconds(.0001f);
                }
                Person.SetBodyTextures(Texture2);
            }
        }
    }
    public class CoolHashSet<T> : List<T>{
        public void PAdd(T Value){
            if (!Contains(Value)) this.Add(Value);
        }
    }
}
