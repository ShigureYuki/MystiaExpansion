using HarmonyLib;
using NightScene.GuestManagementUtility;

namespace MystiaExpansion;

[HarmonyPatch(typeof(NightScene.GuestManagementUtility.GuestsManager))]
[AutoLog]
public partial class GuestsManagerPatch
{
    [HarmonyPatch(nameof(GuestsManager.GenerateOrderSession))]
    [HarmonyPostfix]
    public static void GenerateOrderSession_Postfix(GuestsManager __instance, GuestGroupController guestGroup)
    {
        Spell_Koakuma.TryTriggerPositiveBuffEffect(guestGroup);
    }
}
