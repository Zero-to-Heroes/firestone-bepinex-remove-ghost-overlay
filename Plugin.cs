using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace RemoveGhostOverlayWhenExaminingCard;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        Config.Bind("General", "Name", MyPluginInfo.PLUGIN_NAME);
        Config.Bind("General", "Guid", MyPluginInfo.PLUGIN_GUID);
        Config.Bind("General", "Version", MyPluginInfo.PLUGIN_VERSION);
        Config.Bind("General", "DownloadLink", "https://github.com/Zero-to-Heroes/firestone-bepinex-remove-ghost-overlay");

        var harmony = new Harmony("com.firestoneapp.RemoveGhostOverlayWhenExaminingCard");
        harmony.PatchAll();
        Logger.LogInfo($"Harmony patch done");
    }
        
    [HarmonyPatch(typeof(CraftingManager), "GetAndPositionNewActor")]
    public static class LoadGhostActorIfNecessaryPatcher
    {
        [HarmonyPrefix]
        public static bool GetAndPositionNewActorPrefix(CraftingManager __instance, Actor oldActor, int numCopies, ref Actor __result)
        {
            var nonGhostActorMethod = AccessTools.Method(typeof(CraftingManager), "GetNonGhostActor");
            Actor actor = nonGhostActorMethod.Invoke(__instance, new object[] { oldActor }) as Actor;
            if (actor != null)
            {
                actor.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            }
            __result = actor;
            return false;
        }
    }
}
