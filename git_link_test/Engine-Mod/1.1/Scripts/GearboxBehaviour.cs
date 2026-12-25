using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Mod
{
    public class GearboxBehaviour : MonoBehaviour
    {
        public Rigidbody2D mainWheel;
        public Rigidbody2D wheel;

        public bool transferRotation = true;
        public bool reverseRotation = false;

        public void Start()
        {
            this.AddMenuButton(() => (transferRotation ? "Disengage rotation" : "Transfer rotation"), "Toggle rotation transfer", (gearbox) =>
            {
                gearbox.transferRotation = !gearbox.transferRotation;
            });
            this.AddMenuButton("Reverse rotation", "Reverse rotation", (gearbox) =>
            {
                gearbox.reverseRotation = !gearbox.reverseRotation;
            });
        }
        public void Use(ActivationPropagation activation)
        {
            switch (activation.GetSignalName())
            {
                case "green":
                    transferRotation = !transferRotation;
                    break;
                case "red":
                    reverseRotation = !reverseRotation;
                    break;
            }
        }
        public void FixedUpdate()
        {
            if (transferRotation)
            {
                if (!reverseRotation)
                {
                    float wheelVelocity = wheel.angularVelocity * 0.9999f;
                    float mainVelocity = mainWheel.angularVelocity * 0.9999f;
                    wheel.angularVelocity += 0.5f * (mainVelocity - wheelVelocity);
                    mainWheel.angularVelocity += 0.5f * (wheelVelocity - mainVelocity);
                }
                else
                {
                    if (Time.frameCount % 2 == 0)
                    {
                        wheel.angularVelocity = -mainWheel.angularVelocity;
                        mainWheel.angularVelocity = -wheel.angularVelocity;
                    }
                    else
                    {
                        mainWheel.angularVelocity = -wheel.angularVelocity;
                        wheel.angularVelocity = -mainWheel.angularVelocity;
                    }
                }
            }
        }
    }
}
