using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Mod
{
    public class DashboardBehaviour : MonoBehaviour
    {
        public SpriteRenderer runningGlow;
        public SpriteRenderer clutchingGlow;
        public SpriteRenderer fuelGlow;

        public TextMeshPro runningText;
        public TextMeshPro clutchingText;
        public TextMeshPro fuelText;

        public List<EngineBehaviour> connectedEngines = new List<EngineBehaviour>();
        EngineBehaviour currentEngine => connectedEngines.Last();
        bool cooldown = true;
        GameObject gizmo = new GameObject("Gizmo");
        public bool textExistInDetailedView = true;
        public bool displayStats = false;

        Material VeryBright = ModAPI.FindMaterial("VeryBright");
        Material SpritesDefault = ModAPI.FindMaterial("Sprites-Default");
        void Start()
        {
            this.AddMenuButton(() => textExistInDetailedView ? "Always show text" : "Hide text", "Toggle text visibility", (DBB) =>
            {
                DBB.textExistInDetailedView = !DBB.textExistInDetailedView;
            });
            this.AddMenuButton("Toggle displaying stats", "Toggle displaying stats", (DBB) =>
            {
                DBB.displayStats = !DBB.displayStats;
            });
            

            gizmo.transform.SetParent(transform);
            gizmo.transform.localPosition = Vector3.zero;
            gizmo.transform.position = transform.position;

            runningText = ModUtils.AttachText(gizmo.transform, "running: no", false);
            runningText.transform.localPosition -= new Vector3(0, 5).ToPixels();

            fuelText = ModUtils.AttachText(gizmo.transform, "fuel: 0%", false);
            fuelText.transform.localPosition -= new Vector3(0, 11).ToPixels();

            clutchingText = ModUtils.AttachText(gizmo.transform, "clutching: no", false);
            clutchingText.transform.localPosition -= new Vector3(0, 8).ToPixels();

            StartCoroutine(ModUtils.AnonInterval(() =>
            {
                cooldown = !cooldown;
            }, new WaitForSeconds(0.5f)));
        }
        void LateUpdate()
        {
            gizmo.transform.rotation = Quaternion.identity;
        }
        public void Update()
        {
            connectedEngines.RemoveAll(engine => engine == null);
            gizmo.SetActive(!textExistInDetailedView || Global.main.ShowLimbStatus);
            if (connectedEngines.Count != 0)
            {
                runningGlow.sharedMaterial = currentEngine.isRunning ? VeryBright : SpritesDefault;
                runningGlow.color = currentEngine.isRunning ? new Color32(0, 177, 109, 50) : new Color32(0, 177, 109, 255);

                clutchingGlow.sharedMaterial = currentEngine.isClutching && cooldown ? VeryBright : SpritesDefault;
                clutchingGlow.color = currentEngine.isClutching && cooldown ? new Color32(255, 0, 0, 50) : new Color32(255, 0, 0, 255);
                if (displayStats)
                {
                    runningText.text = $"RPM: {Mathf.Round(currentEngine.RPM)}";
                    clutchingText.text = $"torque: {Mathf.Round(currentEngine.torque)}";
                }
                else
                {
                    runningText.text = $"running: {(currentEngine.isRunning ? "yes" : "no")}";
                    clutchingText.text = $"clutching: {(currentEngine.isClutching ? "yes" : "no")}";
                }

                fuelGlow.sharedMaterial = currentEngine.fuelLeft != 0 ? VeryBright : SpritesDefault;
                fuelGlow.color = currentEngine.fuelLeft != 0 ? new Color32(128, 84, 0, (byte)((currentEngine.fuelLeft / currentEngine.GetComponent<FlaskBehaviour>().Capacity) * 50)) : new Color32(64, 42, 0, 255);    
                fuelText.text = $"fuel: {Math.Round(currentEngine.fuelLeft / currentEngine.Capacity * 100)}%";
            }
            else
            {
                runningGlow.sharedMaterial = SpritesDefault;
                runningGlow.color = new Color32(0, 177, 109, 255);
                runningText.text = "connect engine";

                clutchingGlow.sharedMaterial = SpritesDefault;
                clutchingGlow.color = new Color32(255, 0, 0, 255);
                clutchingText.text = null;

                fuelGlow.sharedMaterial = SpritesDefault;
                fuelGlow.color = new Color32(64, 42, 0, 255);
                fuelText.text = null;
            }
        }
        public void Use(ActivationPropagation activation)
        {
            switch (activation.GetSignalName())
            {
                case "green":
                    textExistInDetailedView = !textExistInDetailedView;
                    break;
                case "red":
                    displayStats = !displayStats;
                    break;
            }
        }
    }
}
