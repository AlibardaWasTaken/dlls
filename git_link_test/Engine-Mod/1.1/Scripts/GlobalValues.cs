using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Mod
{
    public static class GlobalValues
    {
        public static bool requireMuffler
        {
            get
            {
                return PlayerPrefs.GetInt("requireMuffler") == 0;
            }
            set {
                PlayerPrefs.SetInt("requireMuffler", value ? 0 : 1);
                foreach(var engine in UnityEngine.Object.FindObjectsOfType<EngineBehaviour>())
                {
                    engine.requireMuffler = value;
                }
            }
        }
        public static bool shouldOverheat
        {
            get
            {
                return PlayerPrefs.GetInt("shouldOverheat") == 0;
            }
            set
            {
                PlayerPrefs.SetInt("shouldOverheat", value ? 0 : 1);
                foreach (var engine in UnityEngine.Object.FindObjectsOfType<EngineBehaviour>())
                {
                    engine.shouldOverheat = value;
                }
            }
        }
    }
}
