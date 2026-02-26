using GameData.CoreLanguage.Collections;
using HarmonyLib;
using NightScene.GuestManagementUtility;

namespace MystiaExpansion;

[HarmonyPatch]
[AutoLog]
public partial class SpecialGuestsControllerPatch
{
    [HarmonyPatch(typeof(SpecialGuestsController), nameof(SpecialGuestsController.GetOrderFoodText))]
    [HarmonyPostfix]
    public static void GetOrderFoodTextPostfix(GuestsManager.SpecialOrder specialOrder, ref string __result)
    {
        if (Spell_Koakuma.CheckPositiveBuff())
        {
            var ret = $"{__result} ({specialOrder.foodRequest.GetFoodTag()})";
            Log.InfoCaller($"id={specialOrder.foodRequest}, original={__result}, ret={ret}");
            __result = ret;
        }
    }
}
