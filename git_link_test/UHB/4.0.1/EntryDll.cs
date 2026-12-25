using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace HBR
{
    public class HBR
    {

        private const int REQUIRED_API = 16;
        private const string MOD_DLL = "HB_PROSTOR.dll";
        private const string MOD_ENTRY = "HB.HB";
        private static readonly string[] EXTRA_ONLOAD = { "CommonLoadABAssets" };
        private const string MOD_LOADER_DLL = "HB_Loader.dll";
        private const string MOD_LOADER_TYPE = "HBLoader.Loader";

        private const string BootstrapAssemblyName = "BatrixFramework.Bootstrap";
        private const string InstallerTypeName = "BatrixFramework.Bootstrap.Installer";
        private const string PayloadFolderName = "BatrixFramework";

        private static Type installer;
        private static Type modMain;
        private static bool frameworkReady;

        public static void OnLoad()
        {
            string meta = Path.GetFullPath(ModAPI.Metadata.MetaLocation);
            ModAPI.Metadata.MetaLocation = meta;
            string modName = ModAPI.Metadata.Name;

            try
            {
                string payload = Path.Combine(meta, PayloadFolderName);
                Assembly boot = FindLoaded(BootstrapAssemblyName);
                if (boot == null)
                {
                    boot = Assembly.Load(File.ReadAllBytes(Path.Combine(payload, "BatrixFramework.Bootstrap.dll")));
                }
                installer = boot.GetType(InstallerTypeName, true);
                MethodInfo ensure = installer.GetMethod("Ensure", BindingFlags.Public | BindingFlags.Static);
                var framework = (Assembly)ensure.Invoke(null, new object[] { payload, REQUIRED_API, modName });
                frameworkReady = framework != null;
            }
            catch (Exception e)
            {
                Debug.LogError("[" + modName + "] BatrixFramework bootstrap failed: " + e);
                return;
            }

            if (!frameworkReady || MOD_DLL == null)
            {
                return;
            }

            try
            {
                Assembly asm = LoadModAssembly(meta);
                modMain = asm.GetType(MOD_ENTRY, true);
                modMain.GetMethod("OnLoad", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
                foreach (string extra in EXTRA_ONLOAD)
                {
                    modMain.GetMethod(extra, BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("[" + modName + "] OnLoad failed: " + e);
            }
        }

        public static void Main()
        {
            string modName = ModAPI.Metadata.Name;

            if (installer != null)
            {
                try
                {
                    installer.GetMethod("OnMain", BindingFlags.Public | BindingFlags.Static)
                        .Invoke(null, new object[] { modName });
                }
                catch (Exception e)
                {
                    Debug.LogError("[" + modName + "] BatrixFramework OnMain failed: " + e);
                }
            }

            if (!frameworkReady || modMain == null)
            {
                return;
            }

            try
            {
                modMain.GetMethod("Main", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            }
            catch (Exception e)
            {
                Debug.LogError("[" + modName + "] Main failed: " + e);
            }
        }

        private static Assembly LoadModAssembly(string meta)
        {
            if (MOD_LOADER_DLL != null)
            {
                string loaderPath = Path.Combine(meta, MOD_LOADER_DLL);
                if (File.Exists(loaderPath))
                {
                    Assembly loader = null;
                    MethodInfo loadFrom = typeof(Assembly).GetMethod("LoadFrom", new Type[] { typeof(string) });
                    if (loadFrom != null)
                    {
                        loader = (Assembly)loadFrom.Invoke(null, new object[] { loaderPath });
                    }
                    if (loader == null)
                    {
                        loader = Assembly.Load(File.ReadAllBytes(loaderPath));
                    }
                    return (Assembly)loader.GetType(MOD_LOADER_TYPE, true)
                        .GetMethod("LoadMain", BindingFlags.Public | BindingFlags.Static)
                        .Invoke(null, new object[] { meta });
                }
            }
            return Assembly.Load(File.ReadAllBytes(Path.Combine(meta, MOD_DLL)));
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
