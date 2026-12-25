using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Mod
{
    public class EngineBehaviour : FlaskBehaviour
    {
        public RotorBehaviour rotor => GetComponent<RotorBehaviour>();
        public PhysicalBehaviour phys => rotor.PhysicalBehaviour;

        public float RPM;
        public float torque;

        public float fuelConsumption;
        public float fuelCapacity;
        public float fuelLeft => GetAmount(Liquid.GetLiquid(GasolineEM.ID)) + GetAmount(Liquid.GetLiquid(HyperFuelEM.ID));

        public float maxTemperature;
        public float overheatSpeed;
        public bool shouldOverheat = GlobalValues.shouldOverheat;

        public bool isRunning = false;
        public bool isClutching = false;
        public List<MufflerBehaviour> connectedMuffler = new List<MufflerBehaviour>();
        public bool requireMuffler = GlobalValues.requireMuffler;

        private Dictionary<string, float> defaultValues = new Dictionary<string, float>();

        public AudioClip startSFX;
        public AudioSource runningSFX => gameObject.GetOrAddComponent<AudioSource>();

        private bool coolDown = true;
        public override bool AllowsTransfer
        {
            get
            {
                ForceRecalculateTotalLiquidAmount();
                return ScaledLiquidAmount < 0.95f;
            }
        }
        private bool Destroyed => GetComponent<DamagableMachineryBehaviour>().Destroyed;
        ModMenu configMenu = new ModMenu("Engine Config");

        private void AddOnce(string key, float value)
        {
            if (!defaultValues.ContainsKey(key))
            {
                defaultValues.Add(key, value);
            }
        }

        public void Start()
        {
            AddOnce(nameof(RPM), RPM);
            AddOnce(nameof(torque), torque);
            AddOnce(nameof(fuelConsumption), fuelConsumption);
            AddOnce(nameof(overheatSpeed), overheatSpeed);
            AddOnce(nameof(maxTemperature), maxTemperature);
            Capacity = fuelCapacity;

            GetComponent<DamagableMachineryBehaviour>().TemperatureThreshold = shouldOverheat ? maxTemperature : float.MaxValue;

            rotor.ActiveLight.gameObject.SetActive(false);
            phys.ContextMenuOptions.Buttons.RemoveAll((button) => button.LabelGetter().ToLower().Contains("rotor"));
            this.AddMenuButton(() => requireMuffler ? "Disable muffler" : "Enable muffler", "Toggle muffler requirement", (engine) =>
            {
                GlobalValues.requireMuffler = !this.requireMuffler;
            });
            this.AddMenuButton(() => shouldOverheat ? "Disable overheat" : "Enable overheat", "Toggle overheating", (engine) =>
            {
                GlobalValues.shouldOverheat = !this.shouldOverheat;
                GetComponent<DamagableMachineryBehaviour>().TemperatureThreshold = shouldOverheat ? maxTemperature : float.MaxValue;
            });
            this.AddMenuButton(() => isClutching ? "Disable clutching" : "Enable clutching", "Toggle clutching", (engine) =>
            {
                engine.isClutching = !engine.isClutching;
            });

            SetSpeedTorque();

            #region CONFIG TOOLS


            foreach (var key in defaultValues.Keys)
            {
                this.configMenu.AddButton($"Set {key}", async () =>
                {
                    this.configMenu.dialog.Close();
                    defaultValues[key] = await ModUtils.DialogTextEntry(defaultValues[key], $"Set {key}", $"Current: {defaultValues[key]}");
                    this.configMenu.Show();
                });
            }
            this.AddMenuButton("<color=yellow>CONFIG</color>", "Edit config", (_) =>
            {
                configMenu.Show();
            });
            #endregion
        }
        public void SetSpeedTorque()
        {
            connectedMuffler.RemoveAll(item => item == null);
            if (connectedMuffler.Count() == 0 && isRunning && requireMuffler)
            {
                if (!Destroyed) ModAPI.Notify("<color=red>Connect muffler to the gm<color=white>");
                GetComponent<DamagableMachineryBehaviour>().ForceBreak();
            }
            isRunning = isRunning && fuelLeft > 0 && !Destroyed;
            var multiplier = 1 + (Mathf.Clamp(phys.Charge / 90, 0, 1) + this.SpecificLiquidScaledAmount(HyperFuelEM.ID)) / 2;

            rotor.Hinge.useMotor = isRunning;
            rotor.Activated = isRunning;
            RPM = defaultValues[nameof(RPM)];
            RPM += (multiplier - 1) * 1000;
            RPM *= !isRunning || isClutching ? 0 : 1;

            rotor.SetSpeed(RPM);
            torque = defaultValues[nameof(torque)];
            torque *= multiplier;
            torque *= isClutching || !isRunning ? 0 : 1;

            rotor.CancelInvoke("FixedUpdate");
            var motor = rotor.Hinge.motor;
            motor.maxMotorTorque = torque;
            rotor.Hinge.motor = motor;
            rotor.CancelInvoke("FixedUpdate");
            StartCoroutine(ModUtils.AnonCoroutine(() =>
            {
                rotor.CancelInvoke("FixedUpdate");
                motor = rotor.Hinge.motor;
                motor.maxMotorTorque = torque;
                rotor.Hinge.motor = motor;
                rotor.CancelInvoke("FixedUpdate");
            }, new WaitForEndOfFrame()));

            overheatSpeed = defaultValues[nameof(overheatSpeed)];
            overheatSpeed /= multiplier * 2;
            fuelConsumption = defaultValues[nameof(fuelConsumption)];
            fuelConsumption /= multiplier;
            fuelConsumption /= multiplier;
            if (isRunning)
            {
                if (!runningSFX.isPlaying)
                {
                    runningSFX.Play();
                }
            }
            else
            {
                runningSFX.Stop();
            }
        }
        public void Use(ActivationPropagation activation)
        {
            switch (activation.GetSignalName())
            {
                case "green":
                    if (coolDown)
                    {
                        if (connectedMuffler.Any() || fuelLeft == 0 || !requireMuffler)
                        {
                            if (isRunning)
                            {
                                isRunning = false;
                                SetSpeedTorque();
                            }
                            else
                            {
                                coolDown = false;
                                phys.PlayClipOnce(startSFX);
                                StartCoroutine(ModUtils.AnonCoroutine(() =>
                                {
                                    isRunning = fuelLeft > 0;
                                    coolDown = true;
                                    SetSpeedTorque();
                                }, new WaitForSeconds(startSFX.length)));
                            }
                        }
                        else
                        {
                            if (!Destroyed) ModAPI.Notify("<color=red>Connect muffler to the engine!</color>");
                            GetComponent<DamagableMachineryBehaviour>().ForceBreak();
                        }
                    }
                    break;
                case "red":
                    isClutching = !isClutching;
                    SetSpeedTorque();
                    break;
            }
        }
        public void FixedUpdate()
        {
            SetSpeedTorque();
            if (isRunning)
            {
                ForceSetAllLiquid(TotalLiquidAmount - (fuelCapacity / fuelConsumption * 0.02f) * Time.timeScale);
                if (shouldOverheat)
                {
                    phys.Temperature += maxTemperature / overheatSpeed * 0.02f * Time.timeScale;
                }
            }
        }
    }
}
