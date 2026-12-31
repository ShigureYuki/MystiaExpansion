// Adapted from MetaMystia 37a7d28, Patches/DayScene/DaySceneUIManagerPatch.cs
using System.Linq;

using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Dynamic.Utils;

using DayScene.UI;
using DEYU.AdpUISystem.Managers;

using SgrYuki.Utils;

namespace MystiaExpansion.Patch;

[HarmonyPatch(typeof(DayScene.UI.UIManager))]
public class DaySceneUIManagerPatch
{
    // The welcome dialogue can span many frames. Consume this on the next menu.
    private static DayScene.Interactables.Collections.BehaviourComponents.CollabBehaviourComponent pending;
    [HarmonyPrefix, HarmonyPatch(typeof(DayScene.Interactables.Collections.BehaviourComponents.CollabBehaviourComponent), "OnInteract")]
    public static void OnInteract(DayScene.Interactables.Collections.BehaviourComponents.CollabBehaviourComponent __instance)
        => pending = __instance;

    private static bool ConsumePending()
    {
        var owner = pending;
        pending = null;
        return owner != null && owner.gameObject.activeInHierarchy &&
            ResourceEx.Registries.GiftRegistry.Mailboxes.Count > 0;
    }

    [HarmonyPrefix]
    [HarmonyPatch(
        nameof(UIManager.OpenAfterChatMenu),
        typeof(Il2CppReferenceArray<DaySceneChatSelectionPannel.GetSelectionConfigurationCallback>),
        typeof(string),
        typeof(DaySceneChatSelectionPannel.GeneralOpenContext.EndButtonCallback),
        typeof(Il2CppSystem.Action),
        typeof(int),
        typeof(AdpUIPanelManager.PanelVisualMode))]
    public static void OpenAfterChatMenu_Prefix(
        ref Il2CppReferenceArray<DaySceneChatSelectionPannel.GetSelectionConfigurationCallback> configurationCallbacks,
        string endButtonTitleKey,
        Il2CppSystem.Action onExitCallback,
        int indexToSelct) // ignore: typo
    {
        if (!ConsumePending()) return;
        configurationCallbacks = configurationCallbacks
            .ToIl2CppReferenceArray()
            .AddLast(GiftMailboxManager.CollabMenuSelection)
            .ToIl2CppReferenceArray();
    }
}
