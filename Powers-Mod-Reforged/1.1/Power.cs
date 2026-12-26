using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace Power
{
    public static class ABloader
    {
        private static Type _ABType;
        private static MethodInfo _loadFromFile;
        private static MethodInfo _loadFromBundle;
        private static MethodInfo _unloadBundle;

        public static T LoadFromAB<T>(object AB, string name)
        {
            return (T)_loadFromBundle.Invoke(AB, new object[] { name, typeof(T) });
        }

        public static object LoadFromFile(string patch)
        {
            return _loadFromFile.Invoke(null, new object[] { patch });
        }

        public static void UnloadAB(object AB)
        {
            _unloadBundle.Invoke(AB, new object[] { false });
        }

        static ABloader()
        {
            _ABType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");

            _loadFromFile = _ABType.GetMethod("LoadFromFile", new[] { typeof(string) });
            _loadFromBundle = _ABType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
            _unloadBundle = _ABType.GetMethod("Unload");
        }
    }

    public class Power : MonoBehaviour
    {
        public static GameObject PowerCirclePrefab;
        public static GameObject PowerCircle;
        public static ParticleSystem PowerCircleSystem;

        public static void OnLoad()
        {
            var ab = ABloader.LoadFromFile(Path.Combine(ModAPI.Metadata.MetaLocation, "powereffects"));
            PowerCirclePrefab = ABloader.LoadFromAB<GameObject>(ab, "PowerCircle");
        }

        public static void Main()
        {


            PowerCircle = Instantiate(PowerCirclePrefab);
            PowerCircle.SetActive(true);
            PowerCircleSystem = PowerCircle.GetComponent<ParticleSystem>();
            PowerCircleSystem.Stop();

            var title = " Reforged";

            ModAPI.RegisterPower<HealPowerRefored>("Heal Power" + title, "Heals all life nearby.", ModAPI.LoadSprite("sprites/heal.png"));
            ModAPI.RegisterPower<PressurePowerRefored>("Pressure" + title, "", ModAPI.LoadSprite("sprites/grav.png"), "Push");
            ModAPI.RegisterPower<CurePowerRefored>("Cure" + title, "Cure all zombies nearby.", ModAPI.LoadSprite("sprites/Cure.png"), "Heal Power" + title);
            ModAPI.RegisterPower<PainPowerRefored>("Pain" + title, "Inflicts pain to all life nearby.", ModAPI.LoadSprite("sprites/Pain.png"), "Acid" + title);
            ModAPI.RegisterPower<SuffocationPowerRefored>("Suffocate" + title, "Suffocates all life nearby.", ModAPI.LoadSprite("sprites/suf.png"), "Acid" + title);
            ModAPI.RegisterPower<DetachPowerRefored>("Detach" + title, " ", ModAPI.LoadSprite("sprites/decay.png"), "Acid" + title);
            ModAPI.RegisterPower<AcidPowerRefored>("Acid" + title, "Inflicts acid damage to all life nearby", ModAPI.LoadSprite("sprites/acid.png"));
            ModAPI.RegisterPower<CrushRefored>("Crush Power" + title, " ", ModAPI.LoadSprite("sprites/Crushj.png"), "Acid" + title);
            ModAPI.RegisterPower<HeadExpRefored>("Head Explosion" + title, " ", ModAPI.LoadSprite("sprites/HeadBang.png"), "Acid" + title);
            ModAPI.RegisterPower<RotRefored>("Rot" + title, " ", ModAPI.LoadSprite("sprites/zombie.png"), "Acid" + title);
            ModAPI.RegisterPower<BoneHealRefored>("Bone Heal" + title, "Heals bones", ModAPI.LoadSprite("sprites/BoneHeal.png"), "Heal Power" + title);
            ModAPI.RegisterPower<BloodOffRefored>("Vampire Power" + title, "Removes blood", ModAPI.LoadSprite("sprites/Vampire.png"), "Acid" + title);
            ModAPI.RegisterPower<ElectroRefored>("Charge" + title, " ", ModAPI.LoadSprite("sprites/electro.png"), "Lightning");
            ModAPI.RegisterPower<GoldRefored>("Midas Touch" + title, " ", ModAPI.LoadSprite("sprites/gold.png"), "Acid" + title);
            ModAPI.RegisterPower<DamagePowerRefored>("Damage" + title, " ", ModAPI.LoadSprite("sprites/wound.png"), "Acid" + title);
            ModAPI.RegisterPower<ZombieMaker>("Zombie Infection" + title, " ", ModAPI.LoadSprite("sprites/zombie.png"), "Acid" + title);
            ModAPI.RegisterPower<OrbitalRefored>("Fire cannon" + title, " ", ModAPI.LoadSprite("sprites/cannon.png"), "Lift");
            ModAPI.RegisterPower<SuperPushRefored>("Super Push" + title, " ", ModAPI.LoadSprite("sprites/Exp.png"), "Push");
            ModAPI.RegisterPower<ExploRefored>("Explosion" + title, " ", ModAPI.LoadSprite("sprites/Explos.png"), "Pyrokinesis");
            ModAPI.RegisterPower<UnFreezeRefored>("UnFreeze" + title, " ", ModAPI.LoadSprite("sprites/UnFreeze.png"), "Heal Power" + title);
            ModAPI.RegisterPower<FreezeRefored>("Freeze" + title, " ", ModAPI.LoadSprite("sprites/Freeze.png"), "Acid" + title);
            ModAPI.RegisterPower<AndroidtransformationRefored>("Transform human to Android" + title, " ", ModAPI.LoadSprite("sprites/HumantoA.png"));
            ModAPI.RegisterPower<HumantransformationRefored>("Transform Android to human" + title, " ", ModAPI.LoadSprite("sprites/AtoHu.png"), "Transform human to Android" + title);
            ModAPI.RegisterPower<ColdPowerRefored>("Cryokinesis" + title, " ", ModAPI.LoadSprite("sprites/ColdPower.png"), "Pyrokinesis");
            ModAPI.RegisterPower<BulletPowerRefored>("Bullet Power" + title, "", ModAPI.LoadSprite("sprites/Bullet.png"), "Pyrokinesis");
            ModAPI.RegisterPower<TimeSetTool>("Time Setter" + title, "", ModAPI.LoadSprite("sprites/Time.png"));
            

            new GameObject("oldPowerRemover").AddComponent<OldPowerRemover>();
            new GameObject("PaticlePowerControllReforged").AddComponent<PaticlePowerControllReforged>();
        }
    }

    internal class PaticlePowerControllReforged : MonoBehaviour
    {
        private bool _canStart = true;
        public bool canReanable = false;
        private WaitForSeconds cash;
        public PowerToolWithEffect CurrenPower;
        public static PaticlePowerControllReforged Instance;

        private void Awake()
        {
            Instance = this;
            cash = new WaitForSeconds(1);
        }

        private void Update()
        {
            if (CurrenPower == null)
                return;

            if (InputSystem.Held("drag"))
            {
                Power.PowerCircle.transform.position = Global.main.MousePosition;

                if (canReanable == true)
                {
                    Power.PowerCircleSystem.Play();
                    canReanable = false;
                }

                if (_canStart == true)
                    StartCoroutine(StopPlay());
            }
        }

        private IEnumerator StopPlay()
        {
            _canStart = false;
            yield return cash;
            if (InputSystem.Held("drag") == false)
            {
                canReanable = true;
                Power.PowerCircleSystem.Stop();
            }

            _canStart = true;
        }
    }

    internal class OldPowerRemover : MonoBehaviour
    {
        private void Start()
        {
            StartCoroutine(DeleteOld());
        }

        private IEnumerator DeleteOld()
        {
            yield return null;
            var PowersObj = GameObject.Find("Canvas").transform.Find("Toolbar").Find("Powers");
            List<string> neededNames = new List<string>()
    {
        "Acid",
        "Heal Power",
        "Transform human to Android",
        "Time Acceleration power (x2)",
        "Bullet Power"
    };

            for (int i = PowersObj.childCount - 1; i >= 0; i--)
            {
                Transform child = PowersObj.GetChild(i);
                string childName = child.name;

                if (neededNames.Contains(childName) == false)
                    continue;

                Destroy(child.gameObject);
            }
            Destroy(this.gameObject);
        }
    }

    public class TimeSetTool : ToolBehaviour
    {
        public DialogBox dialog = null;
        public float speed = 1;
        public bool Timeenabled = false;

        public void ShowDialog()
        {
            if (!Global.main.GetPausedMenu() && !DialogBox.IsAnyDialogboxOpen)
            {
                dialog = DialogBoxManager.TextEntry("Enter time scale (1 is default speed, 2 is 2x speed, etc)", speed.ToString(), new DialogButton("Apply", true, new UnityAction[1]
            {
                            (() =>
                            {
                                speed = float.Parse(dialog.EnteredText);
                            })
                }),
                new DialogButton("Stop", true, (UnityAction)(() => { dialog.Close(); Timeenabled = false; })));
                ;
            }
        }

        public override void OnToolChosen()
        {
            Timeenabled = false;
            if (!DialogBox.IsAnyDialogboxOpen && !Global.ActiveUiBlock)
            {
                ShowDialog();
            }
        }

        public int nextUpdate = 1;

        private void FixedUpdate()
        {
            if (Timeenabled && !Global.main.Paused)
            {
                Time.timeScale = speed;
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    Timeenabled = false;
                }
            }
        }

        public override void OnSelect()
        {
        }

        public override void OnHold()
        {
            Timeenabled = true;
        }

        public override void OnFixedHold()
        {
        }

        public override void OnDeselect()
        {
        }

        public override void OnToolUnchosen()
        {
            
        }
    }

    internal class PowerToolWithEffect : AOEPowerTool
    {
        public virtual Color GetpowerColor()
        {
            return new Color32(255, 255, 255, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
        }

        public override void OnToolChosen()
        {
            base.OnToolChosen();
            PaticlePowerControllReforged.Instance.CurrenPower = this;
            PaticlePowerControllReforged.Instance.canReanable = true;
            Power.PowerCircle.transform.localScale = new Vector3(Radius / 2.5f, Radius / 2.5f);
            Power.PowerCircle.transform.position = Global.main.MousePosition;
            var main = Power.PowerCircleSystem.main;
            main.startColor = GetpowerColor();
        }

        public override void OnToolUnchosen()
        {
            base.OnToolUnchosen();
            PaticlePowerControllReforged.Instance.CurrenPower = null;
            Power.PowerCircleSystem.Stop();
            PaticlePowerControllReforged.Instance.canReanable = true;
        }
    }

    internal class UnFreezeRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            var limb = phys.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.Frozen = false;
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class SuperPushRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(255, 130, 5, 93);
        }

        public override float Radius => 1f;

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            Vector2 a = Global.main.MousePosition - phys.transform.position;
            float magnitude = a.magnitude;
            if (magnitude < this.DampeningRadius)
            {
                phys.rigidbody.velocity *= 3.95f;
                phys.rigidbody.angularVelocity *= 3.95f;
            }
            Vector2 a2 = -a / magnitude;
            phys.rigidbody.AddForce((this.GetFalloff(this.Force, a.sqrMagnitude, this.MaxForce) * a2 + this.GetFalloff(4f, a.sqrMagnitude, 4f) * this.mouseMovement) * phys.rigidbody.mass, ForceMode2D.Force);
        }
    }

    internal class SuffocationPowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(37, 58, 92, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null && limb.IsAndroid == false)
            {
                if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                {
                    limb.Person.OxygenLevel -= Time.deltaTime;
                }
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class RotRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(255, 179, 179, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null && limb.IsAndroid == false)
            {
                limb.SkinMaterialHandler.RottenProgress += Time.deltaTime * 0.8f;
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class PressurePowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(60, 179, 113, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);

            phys.rigidbody.AddForce(Vector2.down * 20f);
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class PainPowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(220, 20, 60, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.Person.PainLevel = 1f;
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    public class OrbitalRefored : AOEPowerTool
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {

            phys.Ignite();
            phys.burnIntensity = 1f;
            
            Vector2 vector = Global.main.MousePosition - phys.transform.position;
            phys.rigidbody.AddForce((this.GetFalloff(this.Force, vector.sqrMagnitude, this.MaxForce) * Vector2.up + this.GetFalloff(0.1f, vector.sqrMagnitude, 0.1f) * this.mouseMovement) * phys.rigidbody.mass, ForceMode2D.Force);
        }

        protected override GameObject CreateEffectObject()
        {
            return UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Lift tool effect"));
        }
    }

    internal class HumantransformationRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            var physe = GetComponent<PhysicalBehaviour>();

            if (limb != null && limb.IsAndroid == true)
            {
                limb.IsAndroid = false;
                limb.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);

                physe.Properties = ModAPI.FindPhysicalProperties("Human");
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class HealPowerRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.LungsPunctured = false;
                limb.HealBone();
                limb.Person.Braindead = false;
                limb.Health = limb.InitialHealth;
                limb.Wince(DampeningRadius);
                limb.Numbness = 0f;
                limb.CirculationBehaviour.HealBleeding();
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BloodFlow = 5f;
                if (limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType()) < 1f)
                {
                    limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), 0.2f);
                }

                limb.BruiseCount = 0;
                limb.CirculationBehaviour.GunshotWoundCount = 0;
                limb.CirculationBehaviour.StabWoundCount = 0;
 
                limb.Person.Consciousness = 1f;
                limb.Person.ShockLevel = 0f;
                limb.Person.PainLevel = 0f;
                limb.Person.OxygenLevel = 1f;
                limb.Person.AdrenalineLevel = 1f;
                

                if (limb.PhysicalBehaviour.BurnProgress > 0f)
                {
                    limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.16f;
                }

                if (limb.SkinMaterialHandler.AcidProgress > 0f)
                {
                    limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.8f;
                }

                if (limb.SkinMaterialHandler.RottenProgress > 0f)
                {
                    limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.8f;
                }
                if ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.damagePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
                {
                    for (int index = 0; index < limb.SkinMaterialHandler.damagePoints.Length; ++index)
                        limb.SkinMaterialHandler.damagePoints[index].z -= Time.deltaTime * 0.7f;
                    limb.SkinMaterialHandler.Sync();
                }
            }
        }

        public override float Radius
        {
            get
            {
                return 0.9f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class HeadExpRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(220, 20, 60, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                if (limb.RoughClassification == LimbBehaviour.BodyPart.Head)
                {
                    limb.Crush();
                }
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class GoldRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(255, 215, 0, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.Frozen = true;
                limb.GetComponent<SpriteRenderer>().color = new Color(1f, 0.9f, 0f, 1f);
                phys.Properties = ModAPI.FindPhysicalProperties("Metal");
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class FreezeRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(10, 186, 181, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.Frozen = true;
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    public class FireWorksRefored : AOEPowerTool
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                var boom = phys.gameObject.GetOrAddComponent<ExplosiveBehaviour>();
                boom.ArmOnAwake = true;
                boom.DestroyOnExplode = true;
                boom.Delay = 2;
            }
            Vector2 vector = Global.main.MousePosition - phys.transform.position;
            phys.rigidbody.AddForce((this.GetFalloff(this.Force, vector.sqrMagnitude, this.MaxForce) * Vector2.up + this.GetFalloff(0.1f, vector.sqrMagnitude, 0.1f) * this.mouseMovement) * phys.rigidbody.mass, ForceMode2D.Force);
        }

        public override float Radius
        {
            get
            {
                return 2f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }

        protected override GameObject CreateEffectObject()
        {
            var part = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Lift tool effect"));
            var main = part.GetComponent<ParticleSystem>().main;
            main.startColor = Color.red;
            return part;
        }
    }

    internal class ExploRefored : ToolBehaviour
    {
        public float MouseMoveInfluence = 45f;
        private WaitForSeconds Cash;
        private ExplosionCreator.ExplosionParameters parameter;

        private void Awake()
        {
            this.layers = LayerMask.GetMask(new string[]
            {
            "Debris",
            "Objects",
            "CollidingDebris"
            });

            Cash = new WaitForSeconds(1.2f);

            parameter = new ExplosionCreator.ExplosionParameters();
            parameter.Position = oldMousePos;

            parameter.Range = 15f;
            parameter.EffectSize = ExplosionCreator.EffectSize.Medium;
            parameter.BallisticShrapnelCount = 4;
            parameter.DismemberChance = 0.15f;

            parameter.CreateParticlesAndSound = true;

            parameter.FragmentForce = 1f;
        }

        
        private void FixedUpdate()
        {
            this.mouseMovement = this.MouseMoveInfluence * (Global.main.MousePosition - oldMousePos);
            this.oldMousePos = Global.main.MousePosition;
        }

        private bool cd = false;

        public override void OnFixedHold()
        {
            if (DialogBox.IsAnyDialogboxOpen || Global.ActiveUiBlock || Global.main.UILock || TriggerEditorBehaviour.IsBeingEdited)
            {
                return;
            }
            if (cd == false)
            {
                cd = true;
                parameter.Position = oldMousePos;
                ExplosionCreator.Explode(parameter);
                ExplosionCreator.CreatePulseExplosion(oldMousePos, 5, 15, true);
                StartCoroutine(expCD());
            }
        }

        private IEnumerator expCD()
        {
            yield return Cash;
            cd = false;
        }

        protected virtual float GetFalloff(float intensity, float sqrDistance, float max)
        {
            return Mathf.Min(max, 4f * intensity / sqrDistance + this.mouseMovement.sqrMagnitude * 0.05f);
        }

        protected virtual GameObject CreateEffectObject()
        {
            return null;
        }

        public override void OnSelect()
        {
        }

        public override void OnDeselect()
        {
        }

        public override void OnHold()
        {
        }

        public override void OnToolChosen()
        {
        }

        public override void OnToolUnchosen()
        {
        }

        protected Collider2D[] buffer = new Collider2D[256];

        protected LayerMask layers;

        protected Vector3 mouseMovement;

        protected Vector3 oldMousePos;
    }

    internal class ElectroRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(139, 249, 246, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            phys.Charge = 50;
        }

        public override float Radius
        {
            get
            {
                return 0.6f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class DetachPowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(143, 53, 148, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.BreakBone();
                limb.Wince();
                limb.Slice();
            }
        }

        public override float Radius
        {
            get
            {
                return 0.4f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class CurePowerRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.IsZombie = false;
                limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.8f;
                limb.SkinMaterialHandler.RottenProgress = 0f;
            }
        }

        public override float Radius => 0.9f;
    }


    internal class ZombieMaker : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(0, 130, 0, 93);
        }
        public override float Radius => 0.9f;
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            if (limb != null)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("REANIMATION AGENT"),0.2f);
            }
        }
    }



    internal class CrushRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(102, 28, 54, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.Crush();
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class ColdPowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(10, 103, 186, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            phys.Temperature -= 30f * Time.deltaTime;
        }

        public override float Radius
        {
            get
            {
                return 1.5f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class BoneHealRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.HealBone();
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class BloodOffRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(255, 0, 0, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.Wince(1.5f);
                limb.CirculationBehaviour.Drain(Time.deltaTime * 0.1f);
            }
        }

        public override float Radius
        {
            get
            {
                return 1f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class AndroidtransformationRefored : PowerToolWithEffect
    {
        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();
            var physe = GetComponent<PhysicalBehaviour>();
            if (limb != null && limb.IsAndroid == false)
            {
                limb.IsAndroid = true;
                limb.GetComponent<SpriteRenderer>().color = new Color(0.71960391156f, 0.76906360784f, 0.8053431725f, 1f);
                physe.Properties = ModAPI.FindPhysicalProperties("Metal");
            }
        }

        public override float Radius
        {
            get
            {
                return 2f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }

    internal class DamagePowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(255, 0, 0, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                
                limb.SkinMaterialHandler.AddDamagePoint(DamageType.Bullet, GetRandomPoint(limb.Collider), 15f);
                limb.SkinMaterialHandler.Sync();
                limb.Damage(5f * Time.deltaTime);
                limb.Wince(2f);
                
            }
        }

        public override float Radius
        {
            get
            {
                return 0.5f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }

        public Vector3 GetRandomPoint(Collider2D collider)
        {
            Bounds b = collider.bounds;

  
                b.Encapsulate(collider.bounds);
            

            var target = new Vector3(
                UnityEngine.Random.Range(b.min.x, b.max.x),
                UnityEngine.Random.Range(b.min.y, b.max.y),
                UnityEngine.Random.Range(b.min.z, b.max.z)
            );

            return b.ClosestPoint(target);
        }
    }

    internal class BulletPowerRefored : ToolBehaviour
    {
        public bool Started = false;
        private BallisticsEmitter ballisticsEmitter;
        private Cartridge customCartridge = ModAPI.FindCartridge("9mm");
        private Vector3 stickpos;

        private void Awake()
        {
            this.ballisticsEmitter = new BallisticsEmitter(this, customCartridge)
            {
                MaxRange = 5f,
                TracerWidth = 0.1f,
                DoTraversal = true
            };
        }

        
        private void FixedUpdate()
        {
            if (InputSystem.Held("drag"))
            {
                return;
            }

            Started = false;
        }

        public override void OnFixedHold()
        {
            if (DialogBox.IsAnyDialogboxOpen || Global.ActiveUiBlock || Global.main.UILock || TriggerEditorBehaviour.IsBeingEdited)
            {
                return;
            }

            if (Started == false)
            {
                Started = true;
                stickpos = Global.main.MousePosition;
            }

            this.mouseMovement = Global.main.MousePosition - stickpos;

            ModAPI.CreateParticleEffect("Vapor", stickpos);

            this.ballisticsEmitter.Emit(stickpos, this.mouseMovement.normalized);
        }

        public override void OnSelect()
        {
        }

        public override void OnDeselect()
        {
        }

        public override void OnHold()
        {
        }

        public override void OnToolChosen()
        {
        }


        public override void OnToolUnchosen()
        {
        }

        protected Vector3 mouseMovement;
    }

    internal class SunRayPowerRefored : ToolBehaviour
    {
        public float MouseMoveInfluence = 45f;
        private LineRenderer line;

        private LayerMask bounds;

        private RaycastHit2D ray;

        private void Awake()
        {
            bounds = LayerMask.GetMask("Bounds");

            line = gameObject.AddComponent<LineRenderer>();
            line.material = ModAPI.FindMaterial("VeryBright");
            line.numCapVertices = 2;
            line.startColor = new Color(1.1f, 0f, 0f, 0.25f);
            line.endColor = new Color(1.1f, 0f, 0f, 0.25f);
            line.startWidth = 0.45f;
            line.endWidth = 0.45f;
            line.rendererPriority = 5;
        }

        public void Shoot()
        {
            line.startColor = new Color(0f, 0f, 1.1f, 0.25f);
            line.endColor = new Color(0f, 0f, 1.1f, 0.25f);
            line.startWidth = 0.10f;
            line.endWidth = 0.10f;

            if (ray.collider.gameObject.layer == 9)
            {
                ray.transform.GetComponent<PhysicalBehaviour>().Temperature = 5000f;

                float mass = 0f;
                for (int i = 0; i < ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>().Length; i++)
                {
                    mass += ray.collider.transform.root.GetComponentsInChildren<Rigidbody2D>()[i].mass;
                }

            }
        }

        
        private void FixedUpdate()
        {
            this.mouseMovement = this.MouseMoveInfluence * (Global.main.MousePosition - oldMousePos);
            this.oldMousePos = Global.main.MousePosition;
        }

        private void Update()
        {
            ray = Physics2D.Raycast(oldMousePos, mouseMovement, Mathf.Infinity);
            line.SetPosition(0, oldMousePos);
            line.SetPosition(1, ray.point);
            line.startWidth = Mathf.MoveTowards(line.startWidth, 0f, Time.deltaTime);
            line.endWidth = Mathf.MoveTowards(line.endWidth, 0f, Time.deltaTime);
        }

        public override void OnFixedHold()
        {
            if (DialogBox.IsAnyDialogboxOpen || Global.ActiveUiBlock || Global.main.UILock || TriggerEditorBehaviour.IsBeingEdited)
            {
                return;
            }
            Shoot();
        }

        protected virtual float GetFalloff(float intensity, float sqrDistance, float max)
        {
            return Mathf.Min(max, 4f * intensity / sqrDistance + this.mouseMovement.sqrMagnitude * 0.05f);
        }

        protected virtual GameObject CreateEffectObject()
        {
            return null;
        }

        public override void OnSelect()
        {
        }

        public override void OnDeselect()
        {
        }

        public override void OnHold()
        {
        }

        public override void OnToolChosen()
        {
        }

        public override void OnToolUnchosen()
        {
        }

        protected Vector3 mouseMovement;

        protected Vector3 oldMousePos;
    }

    internal class AcidPowerRefored : PowerToolWithEffect
    {
        public override Color GetpowerColor()
        {
            return new Color32(0, 130, 0, 93);
        }

        protected override void HandleObject(PhysicalBehaviour phys)
        {
            base.HandleObject(phys);
            var limb = phys.GetComponent<LimbBehaviour>();

            if (limb != null)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("ACID"), 0.2f);
            }
        }

        public override float Radius
        {
            get
            {
                return 0.7f;
            }
        }

        public override float DampeningRadius
        {
            get
            {
                return 1f;
            }
        }
    }
}
