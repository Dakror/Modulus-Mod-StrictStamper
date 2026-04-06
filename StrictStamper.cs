using UnityEngine;
using HarmonyLib;
using UnityModManagerNet;
using System.Reflection;
using System;
using Data.FactoryFloor.Behaviours;

namespace StrictStamper
{
    static class Main
    {
        public static bool enabled;
        public static UnityModManager.ModEntry mod;

        static bool Load(UnityModManager.ModEntry modEntry)
        {
            var harmony = new Harmony(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            mod = modEntry;
            modEntry.OnToggle = OnToggle;

            return true;
        }

        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            enabled = value;

            return true;
        }
    }

    [HarmonyPatch(typeof(StamperBehaviour), "TryStampShape")]
    static class StamperBehaviour_TryStampShape_Patch
    {
        static bool Prefix(StamperBehaviour __instance, bool ____hasStampShape0, bool ____hasStampShape1, bool ____isConfigured)
        {
            if (!Main.enabled)
                return true;

            if (____hasStampShape0 || ____hasStampShape1 || !____isConfigured)
            {
                __instance.EndActivity();
                return false;
            }

            return true;
        }
    }
}