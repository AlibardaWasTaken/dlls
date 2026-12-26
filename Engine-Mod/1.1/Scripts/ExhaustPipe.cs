using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Mod
{
    public class ExhaustPipeTool : DistanceWireTool
    {
        public static Material material;
        private void Awake()
        {
            WireMaterial = material;
            WireWidth = 0.12f;
            WireColor = Color.white;
        }

        protected override void OnJointCreate(DistanceJoint2D joint)
        {
            var exhaustPipeWire = joint.gameObject.AddComponent<ExhaustPipeWire>();
            UndoControllerBehaviour.RegisterAction(new ObjectCreationAction(exhaustPipeWire, "exhaust pipe"));
            exhaustPipeWire.WireColor = WireColor;
            exhaustPipeWire.WireMaterial = WireMaterial;
            exhaustPipeWire.WireMaterial.mainTexture = material.mainTexture;
            exhaustPipeWire.WireWidth = WireWidth;
            exhaustPipeWire.typedJoint = joint;
            exhaustPipeWire.typedJoint.maxDistanceOnly = false;
        }
    }
    public class ExhaustPipeWire : DistanceJointWireBehaviour
    {
        bool initialized = false;
        bool destroyed = false;
        protected override void Created()
        {
            WireMaterial = ExhaustPipeTool.material;
            WireMaterial.mainTexture = ExhaustPipeTool.material.mainTexture;


            if (!initialized)
            {
                var phys = new List<PhysicalBehaviour> { physicalBehaviour, otherPhysicalBehaviour };
                try
                {
                    var engine = phys.Find(item => item.TryGetComponent(out EngineBehaviour _)).GetComponent<EngineBehaviour>();
                    try
                    {
                        var muffler = phys.Find(item => item.TryGetComponent(out MufflerBehaviour _)).GetComponent<MufflerBehaviour>();
                        engine.connectedMuffler.Add(muffler);
                        muffler.connectedEngines.Add(engine);
                    }
                    catch
                    {
                        try
                        {
                            var limb = phys.Find(item => item.TryGetComponent(out LimbBehaviour _)).GetComponent<LimbBehaviour>();
                            var originalScale = limb.transform.localScale;
                            limb.StartCoroutine(ModUtils.AnonInterval(() =>
                            {
                                if (engine.isRunning) limb.transform.localScale *= Mathf.Clamp(1.01f * Time.timeScale, 1, float.MaxValue);
                                if (limb.transform.localScale.x > originalScale.x * 1.6f) limb.Crush();
                                return !destroyed;
                            }, new WaitForSeconds(0.02f)));
                        }
                        catch { }
                    }
                }
                catch { }

                UnityEngine.Object.Destroy(lineChild.gameObject);
                initialized = true;
                Initialise();
                initialized = false;
            }
        }
        public override void OnUserDelete()
        {
            destroyed = true;
            try
            {
                var phys = new List<PhysicalBehaviour> { physicalBehaviour, otherPhysicalBehaviour };
                var engine = phys.Find(item => item.TryGetComponent(out EngineBehaviour _)).GetComponent<EngineBehaviour>();
                var muffler = phys.Find(item => item.TryGetComponent(out MufflerBehaviour _)).GetComponent<MufflerBehaviour>();

                engine.connectedMuffler.Remove(muffler);
                muffler.connectedEngines.Remove(engine);
            }
            catch { }
        }
    }
}
