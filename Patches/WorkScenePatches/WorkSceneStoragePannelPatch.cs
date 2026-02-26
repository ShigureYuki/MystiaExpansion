using HarmonyLib;
using NightScene.UI.CookingUtility;
using SgrYuki.Utils;

namespace MystiaExpansion;


[HarmonyPatch(typeof(NightScene.UI.CookingUtility.WorkSceneStoragePannel))]
[AutoLog]
public partial class WorkSceneStoragePannelPatch
{
    [HarmonyPatch(nameof(WorkSceneStoragePannel.OpenFilterPanel))]
    [HarmonyPrefix]
    public static bool OpenFilterPanel_Prefix(WorkSceneStoragePannel __instance)
    {
        return !Spell_Koakuma.CheckNegativeBuff();
    }

    [HarmonyPatch(nameof(WorkSceneStoragePannel.UpdateBevField))]
    [HarmonyPostfix]
    public static void UpdateBevField_Postfix(ref WorkSceneStoragePannel __instance)
    {
        if (Spell_Koakuma.CheckNegativeBuff())
        {
            __instance.m_Beverages.Shuffle();
            Log.InfoCaller($"shuffled Beverages");
        }
    }
}
