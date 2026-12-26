using System.Collections;
using System.Collections.Generic;
using System.Linq;
using QuanLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Mod{
    public class Mod{
        public static string ModLocation = ModAPI.Metadata.MetaLocation;
        public static Material VeryBright = ModAPI.FindMaterial("VeryBright");
        public static GameObject BlackHole = ModAPI.FindSpawnable("Decimator").Prefab.GetComponent<DecimatorBehaviour>().BlackHole;
        public static readonly Fate[] AvailableFates = new Fate[]{
            new Fate("Instant Death", 5, (person)=>{
                person.Braindead = true;
                person.BrainDamaged = true;
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.InitialHealth = float.NegativeInfinity;
                    Limb.Health = float.NegativeInfinity;
                    Limb.LungsPunctured = true;
                    Limb.CirculationBehaviour.Drain(float.PositiveInfinity);
                }
            }),
            new Fate("Explode", 5, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.PhysicalBehaviour.Disintegratable = true;
                    Limb.Crush();
                }
                ExplosionCreator.CreateFragmentationExplosion(new ExplosionCreator.ExplosionParameters(10, person.Limbs[0].transform.position, 100, 100, true, ExplosionCreator.EffectSize.Large));
            }),
            new Fate("Rapid Decay", 5, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.gameObject.AddComponent<SmoothAcid>().Skin = Limb.SkinMaterialHandler;
                }
            }),
            new Fate("Lightning Strike", 10, (person)=>{
                GameObject obj = new GameObject("Strike");
                LineRenderer Line = obj.AddComponent<LineRenderer>();
                Line.positionCount = 64;

                Vector3[] Points = new Vector3[64];

                Vector3 position1 = person.Limbs[0].transform.position + new Vector3(0,50,0);
                Vector3 position2 = person.Limbs[0].transform.position;
                float x = UnityEngine.Random.Range(-100f, 100f);
                for (int index = 0; index < 64; ++index){
                    float t = index / 63f;
                    Points[index] = Vector3.Lerp(position1, position2, t);
                    if (index != 0 && index != 63){
                        Points[index] += Utils.GetPerlin2Mapped(x, index * 2.95f) * 2f;
                        Points[index] += 0.2f * 2f * Utils.GetPerlin2Mapped(x, index * 2.95f * 8f);
                    }
                }
                Line.SetPositions(Points);
                
                Color color = Color.red;
                color.a = .2f;

                Line.startColor = color;
                Line.endColor = color;
                Line.sharedMaterial = VeryBright;

                person.Braindead = true;
                person.BrainDamaged = true;
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.InitialHealth = float.NegativeInfinity;
                    Limb.Health = float.NegativeInfinity;
                    Limb.LungsPunctured = true;
                    Limb.CirculationBehaviour.Drain(float.PositiveInfinity);
                    Limb.PhysicalBehaviour.Charge += 100f;
                }                

                ExplosionCreator.CreateFragmentationExplosion(new ExplosionCreator.ExplosionParameters(10, person.Limbs[0].transform.position, 10, 10, true, ExplosionCreator.EffectSize.Large));

                obj.AddComponent<DeleteAfterTime>().Life = 0;
            }),
            new Fate("Shot", 5, (person)=>{
                GameObject Rifle = GameObject.Instantiate(ModAPI.FindSpawnable("Sniper Rifle").Prefab);
                Rifle.transform.position = person.Limbs[0].transform.position - new Vector3(5, 0, 0);
                GhostRifle GR = Rifle.AddComponent<GhostRifle>();
                GR.Target = person.Limbs[0].transform;
                GR.PB = Rifle.GetComponent<PhysicalBehaviour>();
                GR.Person = person;

                GR.PB.rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
                GR.PB.SpawnSpawnParticles = false;
            }),
            new Fate("Firework", 10, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.PhysicalBehaviour.rigidbody.AddForce(Vector2.up * 1000f * Limb.PhysicalBehaviour.rigidbody.mass);
                    Limb.StartCoroutine(Utils.DelayCoroutine(1.5f, ()=>{
                        Limb.PhysicalBehaviour.Disintegratable = true;
                        Limb.Crush();
                    }));
                }
                person.StartCoroutine(Utils.DelayCoroutine(1.5f, ()=>{
                    ExplosionCreator.CreateFragmentationExplosion(new ExplosionCreator.ExplosionParameters(10, person.Limbs[0].transform.position, 100, 100, true, ExplosionCreator.EffectSize.Large));
                }));
            }),
            new Fate("Blood Spill", 5, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.CirculationBehaviour.CreateBleedingParticle(Vector2.zero, Vector2.left, 4, true);
                    Limb.CirculationBehaviour.BleedingRate = Limb.CirculationBehaviour.BloodFlow * 100f * Mathf.Clamp(Limb.CirculationBehaviour.BloodRegenerationPerSecond,1,Limb.CirculationBehaviour.BloodRegenerationPerSecond);
                }
            }),
            new Fate("Gravitional Pull", 10, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.PhysicalBehaviour.rigidbody.gravityScale *= 500f;
                    Limb.StartCoroutine(Utils.DelayCoroutine(1f, ()=>{
                        Limb.PhysicalBehaviour.rigidbody.gravityScale /= 500f;
                        Limb.PhysicalBehaviour.Disintegratable = true;
                        Limb.Crush();
                    }));
                }
            }),
            new Fate("Endless Burning", 5, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.gameObject.AddComponent<InfiniteBurn>().PhysicalBehaviour = Limb.PhysicalBehaviour;
                }
            }),
            new Fate("Ice Shatter", 10, (person)=>{
                foreach (LimbBehaviour Limb in person.Limbs){
                    Limb.gameObject.AddComponent<IceShatter>().Limb = Limb;
                }
            })            
        };
        public static void OnLoad(){

            bool flag = PlayerPrefs.GetInt("REALENFATE_AD") != 1;
            if (flag)
            {
                string text = "Check out our Discord server for more mods and new sneak peeks.";
                DialogButton[] array = new DialogButton[4];
                int num = 0;
                string text2 = "Discord Server.";
                bool flag2 = false;
                UnityAction[] array2 = new UnityAction[1];
                array2[0] = delegate
                {
                    Application.OpenURL("https://discord.gg/batrixstudio");
                };
                array[num] = new DialogButton(text2, flag2, array2);
                int num2 = 1;
                string text3 = "Patreon.";
                bool flag3 = false;
                UnityAction[] array3 = new UnityAction[1];
                array3[0] = delegate
                {
                    Application.OpenURL("https://patreon.com/BatrixStudio");
                };
                array[num2] = new DialogButton(text3, flag3, array3);
                int num3 = 2;
                string text4 = "Boosty.";
                bool flag4 = false;
                UnityAction[] array4 = new UnityAction[1];
                array4[0] = delegate
                {
                    Application.OpenURL("https://boosty.to/batrixgroup");
                };
                array[num3] = new DialogButton(text4, flag4, array4);
                int num4 = 3;
                string text5 = "Close.";
                bool flag5 = true;
                UnityAction[] array5 = new UnityAction[1];
                array5[0] = delegate
                {
                    string text6 = "You seem new to the mod, would you like to see a quick guide video?";
                    DialogButton[] array6 = new DialogButton[2];
                    int num5 = 0;
                    string text7 = "Open video";
                    bool flag6 = false;
                    UnityAction[] array7 = new UnityAction[1];
                    array7[0] = delegate
                    {
                        Application.OpenURL("https://youtu.be/DBOG6byYJmE");
                    };
                    array6[num5] = new DialogButton(text7, flag6, array7);
                    int num6 = 1;
                    string text8 = "No thanks & Close Forever";
                    bool flag7 = true;
                    UnityAction[] array8 = new UnityAction[1];
                    array8[0] = delegate
                    {
                        DialogBoxManager.Notification("Thanks for downloading our mod - Batrix Studio.");
                    };
                    array6[num6] = new DialogButton(text8, flag7, array8);
                    DialogBoxManager.Dialog(text6, array6);
                };
                array[num4] = new DialogButton(text5, flag5, array5);
                DialogBoxManager.Dialog(text, array);
                PlayerPrefs.SetInt("REALENFATE_AD", 1);
            }

            ModResources.LoadAllPngs();
        }
        public static void Main(){
            ModAPI.OnItemSpawned += (_, args)=>{
                if (!args.Instance.TryGetComponent(out PersonBehaviour Person)) return;
                args.Instance.AddComponent<FateBehaviour>().Person = Person;
            };
        }
    }
    public class IceShatter : MonoBehaviour{
        public LimbBehaviour Limb;
        IEnumerator Start(){
            while (Limb.PhysicalBehaviour.Temperature > -200f){
                Limb.PhysicalBehaviour.Temperature -= 50f;
                yield return new WaitForSeconds(.1f);
            }
            yield return new WaitForSeconds(1f);
            Limb.PhysicalBehaviour.Disintegratable = true;
            Limb.Crush();
        }
    }
    public class InfiniteBurn : MonoBehaviour{
        public PhysicalBehaviour PhysicalBehaviour;
        public void FixedUpdate(){
            if (!PhysicalBehaviour.OnFire) PhysicalBehaviour.Ignite(true);
        }
    }
    public class GhostRifle : MonoBehaviour{
        public Transform Target;
        public PersonBehaviour Person;
        public PhysicalBehaviour PB;
        public IEnumerator Start(){
            gameObject.AddComponent<OtherBehaviours.SlowShow>().TargetAlpha=.5f;
            yield return new WaitForSeconds(2);
            bool state = Person.IsAlive();
            while (state){
                PB.ForceSendUse();
                if (Person) state = Person.IsAlive();
                else state = false;
                yield return new WaitForSeconds(1);
            }
            gameObject.AddComponent<OtherBehaviours.SlowHide>();
            yield return new WaitForSeconds(1.1f);
            Destroy(gameObject);
        }
        public void FixedUpdate(){
            transform.LookAt2D(Target.position);
        }
    }
    public class SmoothAcid : MonoBehaviour{
        public SkinMaterialHandler Skin;
        public IEnumerator Start(){
            while (Skin.AcidProgress<1f){
                Skin.AcidProgress+=Time.deltaTime * 10f;
                yield return new WaitForSeconds(.1f);
            }
            Skin.AcidProgress = 1f;
            Skin.limb.InitialHealth = float.NegativeInfinity;
            Skin.limb.Health = float.NegativeInfinity;
            Skin.limb.LungsPunctured = true;
            Skin.limb.CirculationBehaviour.Drain(float.PositiveInfinity);
            Skin.limb.Person.Braindead = true;
            Skin.limb.Person.BrainDamaged = true;

            Destroy(this);
        }
    }
    public class FateBehaviour : MonoBehaviour{
        public PersonBehaviour Person;
        public void Start(){
            Person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons.Add(new ContextMenuButton("decidefate", "<color=red>Decide Fate", "<color=red>Decide Fate", ()=>{
                if (gameObject.HasComponent<FateProceed>()){
                    ModAPI.Notify($"\"{name}\" already has a <color=red>Fate");
                    return;
                }
                DialogButton[] Buttons = Mod.AvailableFates.Select(fate=>{
                    return new DialogButton("<size=50%>"+fate.Name, true, ()=>{
                        DialogBox Dialog = null;
                        Dialog = DialogBoxManager.TextEntry("Set time to proceed (Measured in Seconds)", $"Range : {fate.MinTime} - {(fate.HasLimit?fate.MaxTime.ToString():"Unlimited")} seconds", new DialogButton("Apply", false, ()=>{
                            if (uint.TryParse(Dialog.EnteredText, out uint result)){
                                if (result<fate.MinTime || (result>fate.MaxTime && fate.HasLimit)){
                                    DialogBoxManager.Notification($"Time outside of the range! ({fate.MinTime} - {(fate.HasLimit?fate.MaxTime.ToString():"Unlimited")} seconds)");
                                    return;
                                }
                                FateProceed Fate = gameObject.AddComponent<FateProceed>();
                                Fate.DesiredFate = fate;
                                Fate.Person = Person;
                                Fate.WaitTime = result;

                                ModAPI.CreateParticleEffect("Disintegration", Person.Limbs[0].transform.position);

                                Dialog.Close();
                            }else{
                                DialogBoxManager.Notification("Invalid format : Please enter an non-negative interger!");
                            }
                        }), new DialogButton("Cancel", true));
                    });
                }).Concat(new DialogButton[1]{new DialogButton("<size=50%><color=green>Random", true, ()=>{
                    DialogBox Dialog = null;
                    Dialog = DialogBoxManager.TextEntry("Set time to proceed (Measured in Seconds)", $"No range", new DialogButton("Apply", false, ()=>{
                        if (uint.TryParse(Dialog.EnteredText, out uint result)){
                            FateProceed Fate = gameObject.AddComponent<FateProceed>();
                            Fate.DesiredFate = Mod.AvailableFates.PickRandom();
                            Fate.Person = Person;
                            Fate.WaitTime = result;

                            ModAPI.CreateParticleEffect("Disintegration", Person.Limbs[0].transform.position);

                            Dialog.Close();
                        }else{
                            DialogBoxManager.Notification("Invalid format : Please enter an non-negative interger!");
                        }
                    }), new DialogButton("Cancel", true));
                })}).ToArray();
                Functions.CreateCyclingDialog($"Decide <color=red>Fate<color=white> of \"{name}\"", Buttons);
            }));
        }
    }
    public class FateProceed : MonoBehaviour{
        public Fate DesiredFate;
        public PersonBehaviour Person;
        public uint WaitTime;
        public ImmortalLimb[] IL = new ImmortalLimb[(int)1e6];
        public ImmortalPerson IP;
        public IEnumerator Start(){
            for (int i=0; i<Person.Limbs.Length; ++i){
                IL[i] = Person.Limbs[i].gameObject.AddComponent<ImmortalLimb>();
                IL[i].Limb = Person.Limbs[i];
            }

            IP = gameObject.AddComponent<ImmortalPerson>();
            IP.Person = Person;

            GameObject textstorageobject = new GameObject("Text");
            textstorageobject.transform.SetParent(Person.Limbs[0].transform);
            textstorageobject.transform.localRotation = Quaternion.Euler(0,0,0);

            TextMeshPro textstorage = textstorageobject.AddComponent<TextMeshPro>();
            textstorageobject.transform.localPosition = new Vector3(0f, 0.5f);
            textstorage.fontSize = 2.5f;
            textstorage.font = Functions.Font;
            textstorage.text = "";
            textstorage.alignment = TextAlignmentOptions.Center;
            textstorage.color = Color.red;
            textstorage.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textstorage.verticalAlignment = VerticalAlignmentOptions.Middle;

            for (int i=(int)WaitTime; i>=0; --i){
                textstorage.text = $"Time Left : {i}";
                yield return new WaitForSeconds(1);
            }

            DesiredFate.Action.Invoke(Person);

            Destroy(textstorageobject);

            for (int i=0; i<Person.Limbs.Length; ++i){
                Destroy(IL[i]);
            }
            Destroy(IP);

            ModAPI.Notify($"\"{name}<color=white>\" has met their \"<color=red>{DesiredFate.Name}<color=white>\" Fate.");
            
            Destroy(this);
        }
    }
    public class ImmortalLimb : MonoBehaviour{
        public LimbBehaviour Limb;
        private Liquid BloodType;
        public void Start(){
            BloodType = Limb.GetOriginalBloodType();
        }
        public void FixedUpdate(){
            Limb.Health = Mathf.Clamp(Limb.Health, 1, Limb.Health);
            if (!Limb.IsConsideredAlive){
                Limb.CirculationBehaviour.BloodFlow = 1f;
                Limb.CirculationBehaviour.IsPump = Limb.CirculationBehaviour.WasInitiallyPumping;
                Limb.CirculationBehaviour.AddLiquid(BloodType, 1000f);
            }
        }
    }
    public class ImmortalPerson : MonoBehaviour{
        public PersonBehaviour Person;
        public void FixedUpdate(){
            Person.Braindead = false;
        }
    }
    public struct Fate{
        public string Name;
        public uint MaxTime;
        public uint MinTime;
        public bool HasLimit;
        public UnityAction<PersonBehaviour> Action;
        public Fate(string name, uint minTime, uint maxTime, UnityAction<PersonBehaviour> action){
            Name = name;
            MaxTime = maxTime;
            MinTime = minTime;
            Action = action;
            HasLimit = true;
        }
        public Fate(string name, uint minTime, UnityAction<PersonBehaviour> action){
            Name = name;
            MaxTime = 0;
            MinTime = minTime;
            Action = action;
            HasLimit = false;
        }        
    }
}
