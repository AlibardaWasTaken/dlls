using System;
using System.IO;
using System.Reflection;
using UnityEngine;


namespace Throne
{
    public class ThroneBN
    {
        private const string ADDON_NAME = "Throne Knight";
        private const string ADDON_DLL = "Mods.dll";
        private const string ADDON_ENTRY = "ThroneSolider.ThroneSoliderBN";
        private const int REQUIRED_BN_API = 1;
        private const int REQUIRED_FRAMEWORK_API = 14; 

        private const string BN_ASSEMBLY = "BN_PROSTOR";
        private const string BN_API_TYPE = "BN.AddonApi";
        private const string FRAMEWORK_ASSEMBLY = "BatrixFramework";
        private const string FRAMEWORK_TYPE = "BatrixFramework.Framework";

        private static Type entry;
        private static bool broken;

        public static void OnLoad()
        {
        }

        public static void Main()
        {
            if (broken)
            {
                return;
            }
            if (entry == null && !Start())
            {
                return;
            }
            if (!BnActive())
            {
                Report("is off because Beyond Nowhere is disabled. Enable BN and restart the game.");
                return;
            }
            try
            {
                entry.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            }
            catch (Exception e)
            {
                Debug.LogError("[" + ADDON_NAME + "] Main failed: " + Unwrap(e));
            }
        }

        private static bool Start()
        {
            Assembly bn = FindLoaded(BN_ASSEMBLY);
            if (bn == null)
            {
                Report("needs Beyond Nowhere. Enable it and restart the game.");
                return false;
            }

            Type api = bn.GetType(BN_API_TYPE, false);
            int installed = api == null ? 0 : (int)api.GetField("Version", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            if (installed < REQUIRED_BN_API)
            {
                Report("needs a newer Beyond Nowhere (add-on API " + REQUIRED_BN_API + ", installed " + installed + "). Update BN.");
                broken = true;
                return false;
            }

            Assembly framework = FindLoaded(FRAMEWORK_ASSEMBLY);
            Type frameworkType = framework == null ? null : framework.GetType(FRAMEWORK_TYPE, false);
            FieldInfo apiField = frameworkType == null ? null : frameworkType.GetField("ApiVersionConst", BindingFlags.Public | BindingFlags.Static);
            int frameworkApi = apiField == null ? 0 : (int)apiField.GetValue(null);
            if (frameworkApi < REQUIRED_FRAMEWORK_API)
            {
                Report("needs a newer BatrixFramework (API " + REQUIRED_FRAMEWORK_API + ", loaded " + frameworkApi + "). Update Beyond Nowhere.");
                broken = true;
                return false;
            }

            try
            {
                Assembly asm = Assembly.Load(File.ReadAllBytes(Path.Combine(ModAPI.Metadata.MetaLocation, ADDON_DLL)));
                Type type = asm.GetType(ADDON_ENTRY, true);
                MethodInfo onLoad = type.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static);
                if (onLoad != null)
                {
                    onLoad.Invoke(null, null);
                }
                entry = type;
                return true;
            }
            catch (Exception e)
            {
                broken = true;
                Report("failed to start: " + Unwrap(e));
                return false;
            }
        }

        private static bool BnActive()
        {
            Assembly bn = FindLoaded(BN_ASSEMBLY);
            Type api = bn == null ? null : bn.GetType(BN_API_TYPE, false);
            MethodInfo check = api == null ? null : api.GetMethod("IsBnActive", BindingFlags.Public | BindingFlags.Static);
            return check == null || (bool)check.Invoke(null, null);
        }

        private static void Report(string message)
        {
            Debug.LogError("[" + ADDON_NAME + "] " + message);
            try
            {
                ModAPI.Notify("<color=red>" + ADDON_NAME + "</color> " + message);
            }
            catch (Exception)
            {
            }
        }

        private static Exception Unwrap(Exception e)
        {
            return e is TargetInvocationException && e.InnerException != null ? e.InnerException : e;
        }

        private static Assembly FindLoaded(string name)
        {
            Type domainType = Type.GetType("System.AppDomain");
            object domain = domainType.GetProperty("CurrentDomain", BindingFlags.Public | BindingFlags.Static).GetValue(null, null);
            var assemblies = (Assembly[])domainType.GetMethod("GetAssemblies", BindingFlags.Public | BindingFlags.Instance).Invoke(domain, null);
            foreach (Assembly a in assemblies)
            {
                if (a.GetName().Name == name)
                {
                    return a;
                }
            }
            return null;
        }
    }
}
