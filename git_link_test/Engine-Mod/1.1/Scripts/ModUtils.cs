using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Threading.Tasks;
using static Messages;

namespace Mod
{
    public static class ModUtils
    {
        public static GameObject AttachSprite(this Transform parent, Sprite sprite, bool glow)
        {
            return AttachSprite(parent, sprite, glow, new Color32(255, 255, 255, 255), "Foreground");
        }
        public static GameObject AttachSprite(this Transform parent, Sprite sprite, bool glow, Color32 color, string layer = "Foreground")
        {
            var Light = new GameObject("Glow");
            Light.transform.SetParent(parent);
            Light.transform.rotation = parent.rotation;
            Light.transform.localPosition = Vector3.zero;
            Light.transform.localScale = new Vector3(1f, 1f);

            var LightSprite = Light.AddComponent<SpriteRenderer>();
            LightSprite.sprite = sprite;
            LightSprite.sharedMaterial = ModAPI.FindMaterial(glow ? "VeryBright" : "Sprites-Default");
            LightSprite.color = color;
            LightSprite.sortingLayerName = layer;

            Light.AddComponent<Optout>();

            return Light;
        }

        public static T AttachObject<T>(this GameObject parent, GameObject child, Vector2 offset = default) where T : AnchoredJoint2D
        {
            child.transform.SetParent(parent.transform);
            child.transform.position = parent.transform.position;
            child.transform.localPosition = offset;

            var connectJoint = child.AddComponent<T>();
            connectJoint.connectedBody = parent.GetComponent<Rigidbody2D>();
            connectJoint.anchor = Vector2.zero;

            child.transform.localPosition = offset;
            connectJoint.autoConfigureConnectedAnchor = false;

            return connectJoint;
        }

        public static GameObject SpawnObject(string itemName, Transform parent)
        {
            return SpawnObject(ModAPI.FindSpawnable(itemName), parent);
        }
        public static GameObject SpawnObject(SpawnableAsset item, Transform parent)
        {
            if (item)
            {
                GameObject instance = new GameObject();
                instance = UnityEngine.Object.Instantiate<GameObject>(item.Prefab, parent.position, parent.rotation);
                instance.transform.position = parent.position;
                instance.AddComponent<DeregisterBehaviour>();
                instance.AddComponent<TexturePackApplier>();
                instance.AddComponent<AudioSourceTimeScaleBehaviour>();
                instance.AddComponent<SerialiseInstructions>().OriginalSpawnableAsset = item;
                instance.name = item.name;
                CatalogBehaviour.PerformMod(item, instance);

                return instance;
            }
            else
            {
                return null;
            }
        }

        public static TextMeshPro AttachText(this Transform parent, string text, bool detailViewOnly = true, string layer = "Top")
        {
            TextMeshPro textObject = GameObject.Instantiate(ModAPI.FindSpawnable("Text Display").Prefab.GetComponent<DisplayBehaviour>().TextMesh, parent);
            if (detailViewOnly)
            {
                textObject.gameObject.GetOrAddComponent<ExistInDetailView>();
            }
            textObject.text = text;
            textObject.GetComponent<Renderer>().sortingLayerName = layer;

            return textObject;
        }

        public static void SetMass(this GameObject obj, float massInKG)
        {
            massInKG /= 40;

            var phys = obj.GetComponent<PhysicalBehaviour>();
            phys.TrueInitialMass = massInKG;
            phys.rigidbody.mass = massInKG;
            phys.InitialMass = massInKG;
        }

        public static void DisableCollision(GameObject a, GameObject b, bool shouldCollide = false)
        {
            foreach (var col_a in a.transform.root.GetComponents<Collider2D>())
            {
                foreach (var col_b in b.transform.root.GetComponents<Collider2D>())
                {
                    if (shouldCollide) IgnoreCollisionStackController.RequestDontIgnoreCollision(col_a, col_b);
                    else IgnoreCollisionStackController.RequestIgnoreCollision(col_a, col_b);
                }
            }
        }
        public static void DisableCollision(GameObject a, GameObject[] b_group, bool shouldCollide = false)
        {
            foreach (var col_a in a.transform.root.GetComponents<Collider2D>())
            {
                foreach (var b in b_group)
                {
                    foreach (var col_b in b.transform.root.GetComponents<Collider2D>())
                    {
                        if (shouldCollide) IgnoreCollisionStackController.RequestDontIgnoreCollision(col_a, col_b);
                        else IgnoreCollisionStackController.RequestIgnoreCollision(col_a, col_b);
                    }
                }
            }
        }
        public static void DisableCollision(GameObject[] a_group, GameObject[] b_group, bool shouldCollide = false)
        {
            foreach (var a in a_group)
            {
                foreach (var b in b_group)
                {
                    foreach (var col_a in a.transform.root.GetComponents<Collider2D>())
                    {
                        foreach (var col_b in b.transform.root.GetComponents<Collider2D>())
                        {
                            if (shouldCollide) IgnoreCollisionStackController.RequestDontIgnoreCollision(col_a, col_b);
                            else IgnoreCollisionStackController.RequestIgnoreCollision(col_a, col_b);
                        }
                    }
                }
            }
        }
        public static void DisableCollision(bool shouldCollide = false, params GameObject[] gameObjects)
        {
            foreach (var gameObject in gameObjects)
            {
                var colliders = gameObject.transform.root.GetComponents<Collider2D>();
                foreach (var c1 in colliders)
                {
                    foreach (var c2 in colliders)
                    {
                        if (shouldCollide) IgnoreCollisionStackController.RequestDontIgnoreCollision(c1, c2);
                        else IgnoreCollisionStackController.RequestIgnoreCollision(c1, c2);
                    }
                }
            }
        }

        public static IEnumerator AnonCoroutine<T>(Action callback, T startDelay)
        {
            yield return startDelay;
            callback();
        }

        public static IEnumerator AnonInterval<T>(Action callback, T delayTime)
        {
            while (true)
            {
                yield return delayTime;
                callback();
            }
        }
        public static IEnumerator AnonInterval<T>(Func<bool> callback, T delayTime)
        {
            yield return delayTime;
            while (callback())
            {
                yield return delayTime;
            }
        }

        public static void UpdateAllGridPoints(this GameObject gameObject)
        {
            gameObject.GetComponent<PhysicalBehaviour>().StartCoroutine(AnonCoroutine(() =>
            {
                foreach (PhysicalBehaviour phys in gameObject.transform.root.GetComponentsInChildren<PhysicalBehaviour>())
                {
                    phys.BakeColliderGridPoints();
                }
            }, new WaitForEndOfFrame()));
        }

        public static void RemoveAllColliders(this GameObject gameObject)
        {
            foreach (Collider2D col in gameObject.GetComponents<Collider2D>()) UnityEngine.Object.Destroy(col);
        }

        public static void FixColliders(this GameObject gameObject, Sprite colliderSprite)
        {
            var rend = gameObject.GetComponent<SpriteRenderer>();
            Sprite originalSprite = rend.sprite;

            gameObject.RemoveAllColliders();
            rend.sprite = colliderSprite;
            gameObject.FixColliders();
            rend.sprite = originalSprite;
        }

        public static void QuickSetSprite(this GameObject gameObject, Sprite sprite)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
            gameObject.FixColliders();
            gameObject.UpdateAllGridPoints();
        }

        public static void SerialiseChild(this GameObject parent, GameObject child)
        {
            UnityEngine.Object.Destroy(child.GetComponent<Optout>());
            GameObject[] childrenToSerialise = new[]
            {
                child
            };
            if (parent.TryGetComponent(out ObjectSerialisationHelper serialisationHelper))
            {
                serialisationHelper.ChildrenToSerialise = childrenToSerialise;
                serialisationHelper.InjectStateIntoChildren();
            }
            else
            {
                parent.AddComponent<ObjectSerialisationHelper>().ChildrenToSerialise = childrenToSerialise;
            }
        }

        public static string GetSignalName(this ActivationPropagation activation)
        {
            switch (activation.Channel)
            {
                case 0:
                    return "green";
                case 1:
                    return "red";
                case 2:
                    return "blue";
            }
            return null;
        }

        public static void NotifyMe<T>(this T variable, string name)
        {
            ModAPI.Notify($"{name}: {variable}");
        }

        public static T GetComponent<T>(this List<GameObject> gameObjects) where T : Component
        {
            return gameObjects.First(item => item.HasComponent<T>()).GetComponent<T>();
        }
        public static T GetComponent<T>(this List<PhysicalBehaviour> physicalBehaviours) where T : Component
        {
            return physicalBehaviours.Select(item => item.gameObject).ToList().GetComponent<T>();
        }

        public static Transform RecursiveFind(this Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName)
                {
                    return child;
                }
                else
                {
                    Transform found = RecursiveFind(child, childName);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }
            return null;
        }

        public static Vector2 ToPixels(this Vector2 vector)
        {
            return vector * ModAPI.PixelSize;
        }
        public static Vector3 ToPixels(this Vector3 vector)
        {
            return vector * ModAPI.PixelSize;
        }

        public static Array Map(this Array array, Action<object> action, int dimension = 0, int[] indices = null)
        {
            if (indices == null) indices = new int[array.Rank];

            for (int i = 0; i < array.GetLength(dimension); i++)
            {
                indices[dimension] = i;

                if (dimension == array.Rank - 1)
                {
                    action(array.GetValue(indices));
                }
                else
                {
                    Map(array, action, dimension + 1, indices);
                }
            }
            return array;
        }
        public static Array Map(this Array array, Func<object, object> action, int dimension = 0, int[] indices = null)
        {
            if (indices == null) indices = new int[array.Rank];

            for (int i = 0; i < array.GetLength(dimension); i++)
            {
                indices[dimension] = i;

                if (dimension == array.Rank - 1)
                {
                    var newValue = action(array.GetValue(indices));
                    array.SetValue(newValue, indices);
                }
                else
                {
                    Map(array, action, dimension + 1, indices);
                }
            }
            return array;
        }

        public static LiquidMixInstructions RegisterMix(string Result_ID, float ratePerSecond, params string[] liquids)
        {
            return RegisterMix(Liquid.GetLiquid(Result_ID), ratePerSecond, liquids.Select(item => Liquid.GetLiquid(item)).ToArray());
        }
        public static LiquidMixInstructions RegisterMix(Liquid Result, float ratePerSecond, params Liquid[] liquids)
        {
            var liquidMix = new LiquidMixInstructions(liquids, Result);
            liquidMix.RatePerSecond = ratePerSecond;
            LiquidMixingController.MixInstructions.Add(liquidMix);

            return liquidMix;
        }

        public static float SpecificLiquidScaledAmount<T>(this T container, string liquid_ID) where T : BloodContainer
        {
            return container.SpecificLiquidScaledAmount(Liquid.GetLiquid(liquid_ID));
        }
        public static float SpecificLiquidScaledAmount<T>(this T container, Liquid liquid) where T : BloodContainer
        {
            return container.GetAmount(liquid) / container.Limits.y;
        }

        public static ContextMenuButton AddMenuButton<T>(this T behaviour, string label, string labelWhenMultipleSelected, UnityAction<T> callback, Func<bool> condition = null) where T : MonoBehaviour
        {
            return AddMenuButton(behaviour, () => label, labelWhenMultipleSelected, callback, condition);
        }
        public static ContextMenuButton AddMenuButton<T>(this T behaviour, Func<string> label, string labelWhenMultipleSelected, UnityAction<T> callback, Func<bool> condition = null) where T : MonoBehaviour
        {
            var button = new ContextMenuButton(() => condition == null ? true : condition(), label(), label, labelWhenMultipleSelected, () => callback(behaviour));
            behaviour.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(button);
            return button;
        }
        public static ContextMenuButton AddMenuButton(this GameObject gameObject, string label, string labelWhenMultipleSelected, UnityAction<GameObject> callback, Func<bool> condition = null)
        {
            return AddMenuButton(gameObject, () => label, labelWhenMultipleSelected, callback, condition);
        }
        public static ContextMenuButton AddMenuButton(this GameObject gameObject, Func<string> label, string labelWhenMultipleSelected, UnityAction<GameObject> callback, Func<bool> condition = null)
        {
            var button = new ContextMenuButton(() => condition == null ? true : condition(), label(), label, labelWhenMultipleSelected, () => callback(gameObject));
            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(button);
            return button;
        }

        public static async Task<T> DialogTextEntry<T>(T defaultValue, string title, string textHint)
        {
            string inputText = "";
            bool textInputed = false;

            DialogBox dialog = null;
            dialog = DialogBoxManager.TextEntry(
                title,
                textHint,
                new DialogButton("Apply", true, () => { inputText = dialog.EnteredText; textInputed = true; }),
                new DialogButton("Cancel", true, () => { inputText = defaultValue.ToString(); textInputed = true; }));

            while (!textInputed) await Task.Delay(2);

            if (inputText.Length > 0)
            {
                try
                {
                    return (T)Convert.ChangeType(inputText, typeof(T));
                }
                catch
                {
                    return defaultValue;
                }
            }
            return defaultValue;
        }

        public static class PhysicalPropertiesList
        {
            public static readonly string str_AndroidArmour = "AndroidArmour";
            public static readonly string str_Bottle = "Bottle";
            public static readonly string str_Bowling_ball = "Bowling ball";
            public static readonly string str_Bowling_pin = "Bowling pin";
            public static readonly string str_Brick = "Brick";
            public static readonly string str_Bulletproof = "Bulletproof";
            public static readonly string str_Ceramic = "Ceramic";
            public static readonly string str_Concrete = "Concrete";
            public static readonly string str_Flammable_metal = "Flammable metal";
            public static readonly string str_Glass = "Glass";
            public static readonly string str_Gorse = "Gorse";
            public static readonly string str_Hollow_metal = "Hollow metal";
            public static readonly string str_Human = "Human";
            public static readonly string str_Ice = "Ice";
            public static readonly string str_Incredible = "Incredible";
            public static readonly string str_Insulator = "Insulator";
            public static readonly string str_Metal = "Metal";
            public static readonly string str_Plastic = "Plastic";
            public static readonly string str_Rock = "Rock";
            public static readonly string str_Rubber = "Rubber";
            public static readonly string str_Snow = "Snow";
            public static readonly string str_Soap = "Soap";
            public static readonly string str_Soft = "Soft";
            public static readonly string str_Tempered_Glass = "Tempered Glass";
            public static readonly string str_Weapon = "Weapon";
            public static readonly string str_Wood = "Wood";

            public static readonly PhysicalProperties AndroidArmour = ModAPI.FindPhysicalProperties("AndroidArmour");
            public static readonly PhysicalProperties Bottle = ModAPI.FindPhysicalProperties("Bottle");
            public static readonly PhysicalProperties Bowling_ball = ModAPI.FindPhysicalProperties("Bowling ball");
            public static readonly PhysicalProperties Bowling_pin = ModAPI.FindPhysicalProperties("Bowling pin");
            public static readonly PhysicalProperties Brick = ModAPI.FindPhysicalProperties("Brick");
            public static readonly PhysicalProperties Bulletproof = ModAPI.FindPhysicalProperties("Bulletproof");
            public static readonly PhysicalProperties Ceramic = ModAPI.FindPhysicalProperties("Ceramic");
            public static readonly PhysicalProperties Concrete = ModAPI.FindPhysicalProperties("Concrete");
            public static readonly PhysicalProperties Flammable_metal = ModAPI.FindPhysicalProperties("Flammable metal");
            public static readonly PhysicalProperties Glass = ModAPI.FindPhysicalProperties("Glass");
            public static readonly PhysicalProperties Gorse = ModAPI.FindPhysicalProperties("Gorse");
            public static readonly PhysicalProperties Hollow_metal = ModAPI.FindPhysicalProperties("Hollow metal");
            public static readonly PhysicalProperties Human = ModAPI.FindPhysicalProperties("Human");
            public static readonly PhysicalProperties Ice = ModAPI.FindPhysicalProperties("Ice");
            public static readonly PhysicalProperties Incredible = ModAPI.FindPhysicalProperties("Incredible");
            public static readonly PhysicalProperties Insulator = ModAPI.FindPhysicalProperties("Insulator");
            public static readonly PhysicalProperties Metal = ModAPI.FindPhysicalProperties("Metal");
            public static readonly PhysicalProperties Plastic = ModAPI.FindPhysicalProperties("Plastic");
            public static readonly PhysicalProperties Rock = ModAPI.FindPhysicalProperties("Rock");
            public static readonly PhysicalProperties Rubber = ModAPI.FindPhysicalProperties("Rubber");
            public static readonly PhysicalProperties Snow = ModAPI.FindPhysicalProperties("Snow");
            public static readonly PhysicalProperties Soap = ModAPI.FindPhysicalProperties("Soap");
            public static readonly PhysicalProperties Soft = ModAPI.FindPhysicalProperties("Soft");
            public static readonly PhysicalProperties Tempered_Glass = ModAPI.FindPhysicalProperties("Tempered Glass");
            public static readonly PhysicalProperties Weapon = ModAPI.FindPhysicalProperties("Weapon");
            public static readonly PhysicalProperties Wood = ModAPI.FindPhysicalProperties("Wood");
        }

        private class ObjectSerialisationHelper : MonoBehaviour, IOnBeforeSerialise, IOnAfterDeserialise
        {
            public GameObject[] ChildrenToSerialise;
            public GameObjectState[] ChildrenState;
            private static readonly Type[] _nonSerialisableComponentTypes = new Type[]
            {
                typeof(AudioSourceTimeScaleBehaviour),
                typeof(ContextMenuOptionComponent),
                typeof(DecalControllerBehaviour)
            };
            private List<(MonoBehaviourPrototype, MonoBehaviour)> _foundChildComponents;

            public void InjectStateIntoChildren()
            {
                _foundChildComponents = new List<(MonoBehaviourPrototype, MonoBehaviour)>();
                for (int i = 0; i < ChildrenState.Length; i++)
                {
                    var childState = ChildrenState[i];
                    var child = ChildrenToSerialise[i];

                    var childTransform = child.transform;
                    childTransform.localPosition = childState.Transform.RelativePosition;
                    childTransform.localEulerAngles = new Vector3(0f, 0f, childState.Transform.RelativeRotation);
                    childTransform.localScale = childState.Transform.LocalScale;

                    var childComponents = new List<MonoBehaviour>();
                    child.GetComponents(childComponents);
                    foreach (var childComponentState in childState.Components)
                    {
                        MonoBehaviour foundComponent = null;

                        var isComponentFound = false;
                        for (int j = 0; j < childComponents.Count; j++)
                        {
                            var component = childComponents[j];
                            if (component.GetType() == childComponentState.Type)
                            {
                                isComponentFound = true;
                                childComponents.RemoveAt(j--);
                                foundComponent = component;
                                break;
                            }
                        }
                        if (!isComponentFound)
                            foundComponent = (MonoBehaviour)child.AddComponent(childComponentState.Type);

                        childComponentState.InjectIntoMonoBehaviour(foundComponent);
                        _foundChildComponents.Add((childComponentState, foundComponent));
                    }
                }
                ChildrenState = null;
            }
            public void OnBeforeSerialise()
            {
                ChildrenState = new GameObjectState[ChildrenToSerialise.Length];
                for (int i = 0; i < ChildrenToSerialise.Length; i++)
                {
                    var child = ChildrenToSerialise[i];
                    var childTransform = child.transform;

                    var childComponentsState = new List<MonoBehaviourPrototype>();
                    foreach (var childComponent in child.GetComponents<MonoBehaviour>())
                    {
                        var componentType = childComponent.GetType();
                        if (Array.IndexOf(_nonSerialisableComponentTypes, componentType) == -1 && componentType.GetCustomAttribute<SkipSerialisationAttribute>() == null)
                            childComponentsState.Add(new MonoBehaviourPrototype(childComponent));
                    }
                    ChildrenState[i] = new GameObjectState
                    {
                        Transform = new TransformPrototype(childTransform.localPosition, childTransform.localEulerAngles.z, childTransform.localScale),
                        Components = childComponentsState.ToArray()
                    };
                }
            }
            public void OnAfterDeserialise(List<GameObject> gameObjects)
            {
                var referencePool = new List<SerialisableIdentity>();
                foreach (var gameObject in gameObjects)
                    referencePool.AddRange(gameObject.GetComponentsInChildren<SerialisableIdentity>());

                foreach ((MonoBehaviourPrototype state, MonoBehaviour component) in _foundChildComponents)
                    state.LinkReferencesToMonoBehaviour(component, referencePool);
                _foundChildComponents = null;
            }
            private IEnumerator Start()
            {
                yield return new WaitForEndOfFrame();
                foreach (var child in ChildrenToSerialise)
                    child.GetOrAddComponent<SerialisableIdentity>().Regenerate();
            }

            public struct GameObjectState
            {
                public TransformPrototype Transform;
                public MonoBehaviourPrototype[] Components;
            }
        }

    }
}
