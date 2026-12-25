using System.Collections;
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Mod;
using UnityEngine.Events;

namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static string ModTag = " [EM]";

        public static void OnLoad()
        {


            bool flag = PlayerPrefs.GetInt("REALENG_AD") != 1;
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
                        Application.OpenURL("https://youtu.be/9CIYEpOrgxM");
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
                PlayerPrefs.SetInt("REALENG_AD", 1);
            }


            ExhaustPipeTool.material = new Material(Resources.Load<Material>("Materials/RigidWire"));
            ExhaustPipeTool.material.mainTextureScale = new Vector2(2.5f, 1);
            ExhaustPipeTool.material.mainTexture = ModAPI.LoadTexture("sprites/ExhaustPipe/ExhaustPipe.png");
            ExhaustPipeTool.material.mainTexture.wrapMode = TextureWrapMode.Repeat;
        }
        public static void Main()
        {
            #region Other
            ModAPI.RegisterCategory("Engine Mod", "Engines and stuff", ModAPI.LoadSprite("sprites/placeholder.png"));

            Liquid.Register("Gasoline [EM]", new GasolineEM());
            Liquid.Register("Hyperfuel [EM]", new HyperFuelEM());
            ModUtils.RegisterMix(HyperFuelEM.ID, 0.3f, Nitroglycerine.ID, GasolineEM.ID);

            ModAPI.RegisterTool<ExhaustPipeTool>("Exhaust Pipe",
                "Used to transfer exhaust gas from engine to muffler",
                ModAPI.LoadSprite("sprites/ExhaustPipe/Thumbnail.png", 1, false),
                "Rigid cable");

            ModAPI.OnWireCreated += (sender, args) =>
            {
                var objects = new List<PhysicalBehaviour> { args.physicalBehaviour, args.otherPhysicalBehaviour };
                if (args.WireMaterialName.ToLower() == "wire")
                {
                    try
                    {
                        objects.GetComponent<DashboardBehaviour>().connectedEngines.Add(objects.GetComponent<EngineBehaviour>());
                    }
                    catch { }
                }
            };
            ModAPI.OnWireDestroyed += (sender, args) =>
            {
                var objects = new List<PhysicalBehaviour> { args.physicalBehaviour, args.otherPhysicalBehaviour };
                if (args.WireMaterialName.ToLower() == "wire")
                {
                    try
                    {
                        objects.GetComponent<DashboardBehaviour>().connectedEngines.Remove(objects.GetComponent<EngineBehaviour>());
                    }
                    catch { }
                }
            };

            var unlockables = UnlockablesController.Main;
            unlockables.modTag = ModTag;
            unlockables.lockedSprite = ModAPI.LoadSprite("sprites/Locked.png");
            unlockables.RegisterUnlockable("Hyperfuel Flask" + ModTag, "\n<b>How to unlock:</b>\nMix gasoline with nitroglycerine");

            ModMenu modMenu = new ModMenu();
            modMenu.AddBoolButton("Overheating", () => GlobalValues.shouldOverheat);
            modMenu.AddBoolButton("Mufflers", () => GlobalValues.requireMuffler);
            modMenu.AddButton("Reset unlockables", () => UnlockablesController.Main.ResetUnlockables());
            #endregion








            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Activation Fuse"),
                NameOverride = "Mod settings" + ModTag,
                DescriptionOverride = "Spawn and confirm to reset unlockables",
                NameToOrderByOverride = "002",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/Settings.png"),
                AfterSpawn = (Instance) =>
                {
                    modMenu.Show();

                    Instance.GetComponent<PhysicalBehaviour>().ForceSendUse();
                    Instance.RemoveAllColliders();
                    Instance.QuickSetSprite(null);
                }
            });

            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rotor"),
                NameOverride = "Small Engine" + ModTag,
                DescriptionOverride = "Small engine for small cars. Pretty fast but with low torque.\n" +
                "<color=#c7c6e7>Signal interactions:\n" +
                "<color=green>green:<color=white> Toggle engine\n" +
                "<color=red>red:<color=white> Toggle clutching\n" +
                "<color=#c7c6e7>(Settings can be toggled in context menu)",
                NameToOrderByOverride = "003",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/SmallEngine/Thumbnail.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.QuickSetSprite(ModAPI.LoadSprite("sprites/SmallEngine/SmallEngine.png"));
                    Instance.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindSpawnable("Rod").Prefab.GetComponent<SpriteRenderer>().sharedMaterial;
                    Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();

                    var wheel = Instance.transform.Find("ServoConnector");
                    wheel.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/SmallEngine/Wheel.png");
                    wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    wheel.transform.localPosition = new Vector2(0.4001f, 0.0713f);
                    Instance.GetComponent<RotorBehaviour>().Hinge.anchor = wheel.transform.localPosition;
                    wheel.gameObject.RemoveAllColliders();
                    wheel.gameObject.AddComponent<CircleCollider2D>();

                    var engine = Instance.GetOrAddComponent<EngineBehaviour>();
                    engine.fuelCapacity = 0.5f;
                    engine.fuelConsumption = 90;
                    engine.RPM = 800;
                    engine.maxTemperature = 400;
                    engine.overheatSpeed = 30;
                    engine.torque = 50;
                    engine.startSFX = ModAPI.LoadSound("sfx/MediumEngine/Start.wav");
                    engine.runningSFX.clip = ModAPI.LoadSound("sfx/MediumEngine/Running.wav");

                    DamagableMachineryBehaviour damagable = Instance.GetOrAddComponent<DamagableMachineryBehaviour>();
                    damagable.CanRepair = true;
                    damagable.ExplodesOnBreak = true;
                    damagable.TemperatureThreshold = engine.maxTemperature;
                    damagable.GameObjectsToToggle = new GameObject[0];
                }
            });

            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rotor"),
                NameOverride = "Medium Engine" + ModTag,
                DescriptionOverride = "Medium power and medium fuel consumption. Perfect for passenger cars.\n" +
                "<color=#c7c6e7>Signal interactions:\n" +
                "<color=green>green:<color=white> Toggle engine\n" +
                "<color=red>red:<color=white> Toggle clutching\n" +
                "<color=#c7c6e7>(Settings can be toggled in context menu)",
                NameToOrderByOverride = "004",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/MediumEngine/Thumbnail.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.QuickSetSprite(ModAPI.LoadSprite("sprites/MediumEngine/MediumEngine.png"));
                    Instance.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindSpawnable("Rod").Prefab.GetComponent<SpriteRenderer>().sharedMaterial;
                    Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();

                    var wheel = Instance.transform.Find("ServoConnector");
                    wheel.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/MediumEngine/Wheel.png");
                    wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    wheel.transform.localPosition = new Vector2(0.5f, 0.014f);
                    Instance.GetComponent<RotorBehaviour>().Hinge.anchor = wheel.transform.localPosition;
                    wheel.gameObject.RemoveAllColliders();
                    wheel.gameObject.AddComponent<CircleCollider2D>();

                    var engine = Instance.GetOrAddComponent<EngineBehaviour>();
                    engine.fuelCapacity = 1;
                    engine.fuelConsumption = 60;
                    engine.RPM = 500;
                    engine.maxTemperature = 500;
                    engine.overheatSpeed = 30;
                    engine.torque = 100;
                    engine.startSFX = ModAPI.LoadSound("sfx/MediumEngine/Start.wav");
                    engine.runningSFX.clip = ModAPI.LoadSound("sfx/MediumEngine/Running.wav");

                    DamagableMachineryBehaviour damagable = Instance.GetOrAddComponent<DamagableMachineryBehaviour>();
                    damagable.CanRepair = true;
                    damagable.ExplodesOnBreak = true;
                    damagable.TemperatureThreshold = engine.maxTemperature;
                    damagable.GameObjectsToToggle = new GameObject[0];
                }
            });

            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rotor"),
                NameOverride = "Large Engine" + ModTag,
                DescriptionOverride = "Big engine for the greatest vehicles.\n" +
                "<color=#c7c6e7>Signal interactions:\n" +
                "<color=green>green:<color=white> Toggle engine\n" +
                "<color=red>red:<color=white> Toggle clutching\n" +
                "<color=#c7c6e7>(Settings can be toggled in context menu)",
                NameToOrderByOverride = "005",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/LargeEngine/Thumbnail.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.QuickSetSprite(ModAPI.LoadSprite("sprites/LargeEngine/LargeEngine.png"));
                    Instance.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindSpawnable("Rod").Prefab.GetComponent<SpriteRenderer>().sharedMaterial;
                    Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();

                    var wheel = Instance.transform.Find("ServoConnector");
                    wheel.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/LargeEngine/Wheel.png");
                    wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    wheel.transform.localPosition = new Vector2(0.757f, -0.13f);
                    Instance.GetComponent<RotorBehaviour>().Hinge.anchor = wheel.transform.localPosition;
                    wheel.gameObject.RemoveAllColliders();
                    wheel.gameObject.AddComponent<CircleCollider2D>();

                    var engine = Instance.GetOrAddComponent<EngineBehaviour>();
                    engine.fuelCapacity = 5f;
                    engine.fuelConsumption = 150;
                    engine.RPM = 750;
                    engine.maxTemperature = 700;
                    engine.overheatSpeed = 30;
                    engine.torque = 220;
                    engine.startSFX = ModAPI.LoadSound("sfx/MediumEngine/Start.wav");
                    engine.runningSFX.clip = ModAPI.LoadSound("sfx/MediumEngine/Running.wav");

                    DamagableMachineryBehaviour damagable = Instance.GetOrAddComponent<DamagableMachineryBehaviour>();
                    damagable.CanRepair = true;
                    damagable.ExplodesOnBreak = true;
                    damagable.TemperatureThreshold = engine.maxTemperature;
                    damagable.GameObjectsToToggle = new GameObject[0];
                }
            });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Muffler" + ModTag,
                    DescriptionOverride = "Exhaust system for engines",
                    NameToOrderByOverride = "006",
                    CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Sprites/Muffler/Thumbnail.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.QuickSetSprite(ModAPI.LoadSprite("Sprites/Muffler/Muffler.png"));
                        Instance.SetMass(10);

                        Instance.GetOrAddComponent<MufflerBehaviour>();
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Flask"),
                    NameOverride = "Gasoline Flask" + ModTag,
                    DescriptionOverride = "Fuel for engines",
                    NameToOrderByOverride = "007",
                    CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Sprites/GasolineFlaskThumbnail.png"),
                    AfterSpawn = (Instance) =>
                    {
                        FlaskBehaviour flask = Instance.GetComponent<FlaskBehaviour>();
                        flask.StartLiquid = new BloodContainer.SerialisableDistribution
                        {
                            LiquidID = GasolineEM.ID,
                            Amount = flask.Capacity,
                        };
                    }
                });

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Flask"),
                    NameOverride = "Hyperfuel Flask" + ModTag,
                    DescriptionOverride = "Boosts engines, but significantly increases overheating and fuel consumptions. Effect scales with the amount of hyperfuel",
                    NameToOrderByOverride = "008",
                    CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                    ThumbnailOverride = ModAPI.LoadSprite("Sprites/HyperfuelFlaskThumbnail.png"),
                    AfterSpawn = (Instance) =>
                    {
                        FlaskBehaviour flask = Instance.GetComponent<FlaskBehaviour>();
                        flask.StartLiquid = new BloodContainer.SerialisableDistribution
                        {
                            LiquidID = HyperFuelEM.ID,
                            Amount = flask.Capacity,
                        };
                    }
                });

            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Dashboard" + ModTag,
                DescriptionOverride = "Shows info about engine. green lamp: engine is running. red lamp: engine is clutching.\n" +
                "<color=#c7c6e7>Signal interactions:\n" +
                "<color=green>green:<color=white> Toggle text display\n" +
                "<color=red>red:<color=white> Toggle displaying stats\n" +
                "<color=#c7c6e7>(Settings can be toggled in context menu)",
                NameToOrderByOverride = "009",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/Dashboard/Thumbnail.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.QuickSetSprite(ModAPI.LoadSprite("sprites/Dashboard/Dashboard.png"));

                    var dashboard = Instance.GetOrAddComponent<DashboardBehaviour>();
                    dashboard.runningGlow = ModUtils.AttachSprite(Instance.transform, ModAPI.LoadSprite("sprites/Dashboard/RunningGlow.png"), true, new Color32(0, 177, 109, 50)).GetComponent<SpriteRenderer>();
                    dashboard.clutchingGlow = ModUtils.AttachSprite(Instance.transform, ModAPI.LoadSprite("sprites/Dashboard/ClutchingGlow.png"), true, new Color32(255, 0, 0, 50)).GetComponent<SpriteRenderer>();
                    dashboard.fuelGlow = ModUtils.AttachSprite(Instance.transform, ModAPI.LoadSprite("sprites/Dashboard/FuelGlow.png"), true, new Color32(128, 84, 0, 50)).GetComponent<SpriteRenderer>();

                    Instance.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                }
            });

            ModAPI.Register(
            new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rotor"),
                NameOverride = "Gearbox" + ModTag,
                DescriptionOverride = "Transfers rotation from one wheel to another.\n" +
                "<color=#c7c6e7>Signal interactions:\n" +
                "<color=green>green:<color=white> toggle rotation transfer\n" +
                "<color=red>red:<color=white> reverse rotation\n" +
                "<color=#c7c6e7>(Settings can be toggled in context menu)",
                NameToOrderByOverride = "010",
                CategoryOverride = ModAPI.FindCategory("Engine Mod"),
                ThumbnailOverride = ModAPI.LoadSprite("sprites/Gearbox/Thumbnail.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.QuickSetSprite(ModAPI.LoadSprite("sprites/Gearbox/Gearbox.png"));
                    Instance.FixColliders(ModAPI.LoadSprite("sprites/Gearbox/GearboxHitbox.png", 10));
                    Instance.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindSpawnable("Rod").Prefab.GetComponent<SpriteRenderer>().sharedMaterial;
                    Instance.GetOrAddComponent<GlowingHotMetalBehaviour>();

                    var wheel = Instance.transform.Find("ServoConnector");
                    wheel.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("sprites/Gearbox/Wheel.png");
                    wheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    wheel.localPosition = new Vector2(-0.485f, -0.0143f);
                    Instance.GetComponent<RotorBehaviour>().Hinge.anchor = wheel.transform.localPosition;
                    wheel.gameObject.RemoveAllColliders();
                    wheel.gameObject.AddComponent<CircleCollider2D>();

                    GameObject mainWheel = ModAPI.CreatePhysicalObject("Wheel", ModAPI.LoadSprite("sprites/Gearbox/WheelMain.png"));
                    Instance.AttachObject<HingeJoint2D>(mainWheel, new Vector2(0.485f, -0.0143f));
                    mainWheel.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                    mainWheel.RemoveAllColliders();
                    mainWheel.AddComponent<CircleCollider2D>();
                    mainWheel.SetMass(wheel.GetComponent<PhysicalBehaviour>().TrueInitialMass * 40);
                    Instance.SerialiseChild(mainWheel);

                    Instance.UpdateAllGridPoints();

                    Instance.transform.Find("Active light").gameObject.SetActive(false);


                    Instance.GetComponent<PhysicalBehaviour>().StartCoroutine(ModUtils.AnonCoroutine(() =>
                    {
                        Instance.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.RemoveAll((button) => button.LabelGetter().ToLower().Contains("rotor"));
                    }, new WaitForEndOfFrame()));

                    UnityEngine.Object.Destroy(Instance.GetComponent<RotorBehaviour>());
                    var GB = Instance.GetOrAddComponent<GearboxBehaviour>();
                    GB.mainWheel = mainWheel.GetComponent<Rigidbody2D>();
                    GB.wheel = wheel.GetComponent<Rigidbody2D>();
                }
            });
        }
    }




}
public class GasolineEM : Liquid
{
    public GasolineEM()
    {
        Color = new Color32(205, 203, 86, 255);
    }

    public override void OnEnterContainer(BloodContainer container)
    {
        foreach (PhysicalBehaviour phys in container.transform.root.GetComponents<PhysicalBehaviour>())
        {
            phys.Wetness = 1;
        }
    }
    public override void OnEnterLimb(LimbBehaviour limb)
    {
        limb.Numbness += 0.5f;
        limb.CirculationBehaviour.IsPump = false;
    }
    public override void OnExitContainer(BloodContainer container) { }

    public const string ID = "Gasoline [EM]";
}
public class HyperFuelEM : GasolineEM
{
    public HyperFuelEM()
    {
        Color = new Color(1.61f, 1.32f, 1.81f);
    }
    public override void OnEnterContainer(BloodContainer container)
    {
        UnlockablesController.Main.Unlock("Hyperfuel Flask [EM]", true);
        foreach (PhysicalBehaviour phys in container.transform.root.GetComponents<PhysicalBehaviour>())
        {
            phys.Wetness = 1;
        }
    }
    public new const string ID = "Hyperfuel [EM]";
}
