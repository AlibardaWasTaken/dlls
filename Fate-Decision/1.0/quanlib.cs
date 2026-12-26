
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace QuanLib{
    public static class Functions{
        public static GameObject FirePrefab = ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("fire").transform.gameObject;
        public static TMP_FontAsset Font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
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

        public static object GetFieldRef(this object obj, string nameField)
        {
            return obj.GetType().GetField(nameField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(obj);
        }

        public static A GetField<T, A>(this T obj, string nameField)
        {
            return (A)typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).Where(field => field.Name == nameField).FirstOrDefault().GetValue(obj);
        }

        public static string[] GetDirectories(string path, string searchPattern){
            return Directory.Exists(path) ? Directory.GetDirectories(path, searchPattern) : new string[0];
        }

        public static string[] GetDirectories(string path){
            return Directory.Exists(path) ? Directory.GetDirectories(path) : new string[0];
        }        

        public static void CreateCyclingDialog(string label, DialogButton[] Buttons, int ButtonsPerPage = 3){
            if (Buttons.Length > 0){
                List<DialogButton[]> Pages = new List<DialogButton[]>();

                int index = 0;

                List<DialogButton> CPage = new List<DialogButton>(){
                    new DialogButton("<size=50%>Previous", true, ()=>{
                        index-=1;
                        index = index<0 ? 0 : index;
                        DialogBoxManager.Dialog(label, Pages[index].ToArray());
                    })
                };

                for (int i = 0; i<Buttons.Length; ++i){
                    CPage.Add(Buttons[i]);
                    if ((i+1) % ButtonsPerPage == 0){
                        CPage.Add(new DialogButton("<size=50%>Next", true, ()=>{
                            index+=1;
                            index = index>(Pages.Count-1) ? (Pages.Count-1) : index;
                            DialogBoxManager.Dialog(label, Pages[index].ToArray());
                        }));
                        CPage.Add(new DialogButton("<size=50%>Close", true, ()=>{}));
                        Pages.Add(CPage.ToArray());
                        CPage = new List<DialogButton>(){
                            new DialogButton("<size=50%>Previous", true, ()=>{
                                index-=1;
                                index = index<0 ? 0 : index;
                                DialogBoxManager.Dialog(label, Pages[index].ToArray());
                            })
                        };
                    }
                }
                if (CPage.Count > 0){
                    CPage.Add(new DialogButton("<size=50%>Next", true, ()=>{
                        index+=1;
                        index = index>(Pages.Count-1) ? (Pages.Count-1) : index;
                        DialogBoxManager.Dialog(label, Pages[index].ToArray());
                    }));
                    CPage.Add(new DialogButton("<size=50%>Close", true, ()=>{}));
                    Pages.Add(CPage.ToArray());
                    CPage = new List<DialogButton>(){
                        new DialogButton("<size=50%>Previous", true, ()=>{
                            index-=1;
                            index = index<0 ? 0 : index;
                            DialogBoxManager.Dialog(label, Pages[index].ToArray());
                        })
                    };
                }                
                DialogBoxManager.Dialog(label, Pages[0]);
            }else{
                DialogBoxManager.Dialog($"{label}\nNone", new DialogButton[1]{
                    new DialogButton("Close", true)
                });
            }
        }
        public static SpriteRenderer CreateAccessory(string name, Transform parent, Sprite sprite, string LayerName = "Foreground", int sortingOrder = 0){
            var childObject = new GameObject(name);

            childObject.transform.position = parent.position;
            childObject.transform.SetParent(parent);

            childObject.transform.localPosition = new Vector3(0f, 0f);
            childObject.transform.rotation = parent.rotation;
            childObject.transform.localScale = new Vector3(1f, 1f);

            var childSprite = childObject.AddComponent<SpriteRenderer>();
            childSprite.sprite = sprite;
            childSprite.sortingLayerName = LayerName;
            childSprite.sortingOrder += sortingOrder;

            return childSprite;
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
            GameObject Fire = GameObject.Instantiate(FirePrefab, parent);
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
        public static void CreatePicker(Action<GameObject> PickedFunction, Type RequiredType)
        {
            GameObject Picker = new GameObject("Picker");
            Picker PickerComponent = Picker.AddComponent<Picker>();
            PickerComponent.RequiredType = RequiredType;
            PickerComponent.PickedFunction = PickedFunction;
        }        
        public static void CreatePicker<T>(Action<GameObject> PickedFunction, Type RequiredType)
        {
            GameObject Picker = new GameObject("Picker");
            Picker PickerComponent = Picker.AddComponent<Picker>();
            PickerComponent.RequiredType = RequiredType;
            PickerComponent.PickedFunction = PickedFunction;
            PickerComponent.T = typeof(T);
        }
        public static IEnumerator CreateText(string Message, Transform Parent, float Duration, Color color){
            var textstorageobject = new GameObject("Text");
            textstorageobject.transform.SetParent(Parent);
            textstorageobject.transform.localRotation = Quaternion.Euler(0,0,0);
            var textstorage = textstorageobject.AddComponent<TextMeshPro>();
            textstorageobject.transform.localPosition = new Vector3(0f, 0.5f);
            textstorage.fontSize = 2.5f;
            textstorage.font = Font;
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
        public class Picker : MonoBehaviour{
            public Action<GameObject> PickedFunction;
            public Type RequiredType;
            public Type T;
            private LightSprite Light;
            public void Start(){
                Light = ModAPI.CreateLight(null, Color.yellow, 1, 3);
            }
            public void Update(){
                Light.transform.position = Global.main.MousePosition;
                if (Input.GetMouseButtonDown(0)){
                    var cast = Physics2D.OverlapCircle(Global.main.MousePosition, ModAPI.PixelSize, LayerMask.GetMask("Objects", "CollidingDebris", "Debris"));
                    if (cast){
                        var other = cast.transform.gameObject;

                        if (other.GetComponent(RequiredType)){
                            if (T!=null){
                                other.AddComponent(T);
                            }

                            PickedFunction.Invoke(other);

                            Destroy(Light.gameObject);
                            Destroy(gameObject);
                        }
                    }
                }            
            }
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
            public float TargetAlpha = 1f;
            IEnumerator Start(){
                SpriteRenderer SR = gameObject.GetComponent<SpriteRenderer>();
                SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, 0);
                while (SR.color.a < TargetAlpha){
                    SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, SR.color.a + Time.deltaTime);
                    yield return new WaitForEndOfFrame();
                }
                SR.color = new Color(SR.color.r, SR.color.g, SR.color.b, TargetAlpha);
                Destroy(this);
            }
        }        
    }
    public static class HumanoidBehaviours{
        public class TransformationPixelToPixel : MonoBehaviour{
            public Texture2D TextureTo;
            public Texture2D SelfTexture;
            private PersonBehaviour Person;
            private Texture2D clone;
            private List<SpriteRenderer> OAccessories = new List<SpriteRenderer>();
            private SpriteRenderer[] Accessories = new SpriteRenderer[]{};
            private void Start(){
                Person = gameObject.GetComponent<PersonBehaviour>();

                foreach (SpriteRenderer SR in transform.GetComponentsInChildren<SpriteRenderer>()){
                    if (SR.gameObject.HasComponent<LimbBehaviour>()) continue;
                    OAccessories.Add(SR);
                }

                SelfTexture = Person.Limbs[0].PhysicalBehaviour.spriteRenderer.sprite.texture;

                TextureTo = Scale(TextureTo, SelfTexture.width, SelfTexture.height);

                clone = new Texture2D(SelfTexture.width, SelfTexture.height, SelfTexture.format, false){
                    filterMode = FilterMode.Point
                };

                for (int y = 0; y < SelfTexture.height; ++y){
                    for (int x = 0; x < SelfTexture.width; ++x){
                        clone.SetPixel(x,y, SelfTexture.GetPixel(x,y));
                        clone.Apply();
                    }
                }                
            }
            public void ChangeToTarget(){
                ChangeAccessoriesToTarget();
                StartCoroutine(Animate(TextureTo));
                StartCoroutine(Animate2(TextureTo));
            }
            public void ChangeBack(){
                ChangeAccessoriesBack();
                StartCoroutine(Animate(SelfTexture));
                StartCoroutine(Animate2(SelfTexture));
            }
            private void ChangeAccessoriesToTarget(){
                foreach (SpriteRenderer SR in OAccessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowHide>();
                }
                foreach (SpriteRenderer SR in Accessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowShow>();
                }                
            }
            private void ChangeAccessoriesBack(){
                foreach (SpriteRenderer SR in Accessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowHide>();
                }
                foreach (SpriteRenderer SR in OAccessories){
                    SR.gameObject.AddComponent<OtherBehaviours.SlowShow>();
                }
            }            
            private Texture2D Scale(Texture2D source, int newWidth, int newHeight){
                Texture2D scaledTexture = new Texture2D(newWidth, newHeight, source.format, false){
                    filterMode = FilterMode.Point
                };
                
                float ratioX = (float)source.width / newWidth;
                float ratioY = (float)source.height / newHeight;

                for (int y = 0; y < newHeight; y++){
                    for (int x = 0; x < newWidth; x++){
                        int nearestX = Mathf.FloorToInt(x * ratioX);
                        int nearestY = Mathf.FloorToInt(y * ratioY);

                        Color color = source.GetPixel(nearestX, nearestY);
                        scaledTexture.SetPixel(x, y, color);
                    }
                }

                scaledTexture.Apply();
                return scaledTexture;
            }
            private IEnumerator Animate(Texture2D Texture2){
                Person.SetBodyTextures(clone);
                for (int y=0; y<Mathf.CeilToInt(clone.height/2)+5; ++y){
                    for (int x=0; x<clone.width; ++x){
                        Color TargetPixel = Texture2.GetPixel(x,y);
                        clone.SetPixel(x,y, TargetPixel);
                        clone.Apply();
                        if (TargetPixel.a > 0){
                            yield return new WaitForSeconds(.001f / clone.height);
                        }
                    }
                    yield return new WaitForSeconds(.001f / clone.height);
                }
                yield return new WaitForSeconds(((float)clone.height)/79f);
                Person.SetBodyTextures(Texture2);
            }
            private IEnumerator Animate2(Texture2D Texture2){
                for (int y=0; y<Mathf.CeilToInt(clone.height/2)+5; ++y){
                    for (int x=0; x<clone.width; ++x){
                        Color TargetPixel = Texture2.GetPixel(x,clone.height-y);
                        clone.SetPixel(x,clone.height-y, TargetPixel);
                        clone.Apply();
                        if (TargetPixel.a > 0){
                            yield return new WaitForSeconds(.001f / clone.height);
                        }
                    }
                    yield return new WaitForSeconds(.001f / clone.height);
                }
            }    
        }
        public class TextureAnimation : MonoBehaviour{
            public List<Texture2D> Textures = new List<Texture2D>();
            public string TexturesLocation;
            public int TexturesQuanity;
            public float FPS;
            public bool Loop = true;
            private PersonBehaviour Person;
            private void Start(){
                for (int i = 0; i < TexturesQuanity; ++i){
                    Textures.Add(Mod.ModResources.GetTexture2D($"{TexturesLocation}{i}"));
                }

                Person = gameObject.GetComponent<PersonBehaviour>();

                StartCoroutine(Animate());
            }
            private IEnumerator Animate(){
                for (int i = 0; i < TexturesQuanity; ++i)
                {
                    Person.SetBodyTextures(Textures[i]);
                    yield return new WaitForSeconds(1/FPS);
                }

                if (Loop) StartCoroutine(Animate());
            }
        }        
    }
}
