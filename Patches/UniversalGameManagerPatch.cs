using System.Collections.Generic;
using Common.UI;
using HarmonyLib;

namespace MystiaExpansion;


[HarmonyPatch(typeof(Common.UI.UniversalGameManager))]
[AutoLog]
public partial class UniversalGameManagerPatch
{
    [HarmonyPatch(nameof(UniversalGameManager.OpenDialogMenu))]
    [HarmonyPrefix]
    public static bool OpenDialogMenu_Prefix(ref GameData.Profile.DialogPackage dialogPackage, Il2CppSystem.Action onFinishCallback, ref Il2CppSystem.Action<Dictionary<int, string>> overrideReplaceTextCallback, DEYU.AdpUISystem.Managers.AdpUIPanelManager.PanelVisualMode previousPanelVisualMode = DEYU.AdpUISystem.Managers.AdpUIPanelManager.PanelVisualMode.HideVisual)
    {
        Log.Info($"OpenDialogMenu_Prefix called for dialogPackage: {dialogPackage?.name} onFinishCallback: {onFinishCallback != null} overrideReplaceTextCallback: {overrideReplaceTextCallback != null} previousPanelVisualMode: {previousPanelVisualMode}");

        if (dialogPackage == null)
        {
            // dialogPackage 为空时，直接调用原方法，将 onFinishCallback 传递下去
            return true;
        }

        if (dialogPackage.dialogContext == null)
        {
            if (Dialog.ExampleDialog == null)
            {
                Dialog.DumpExampleDialog();
            }
            dialogPackage.dialogContext = Dialog.ExampleDialog.dialogContext;
            Log.Info($"Replaced dialogPackage.dialogContext with ExampleDialog.dialogContext");
        }
        if (ResourceExManager.ExistsDialogPackage(dialogPackage.name) && overrideReplaceTextCallback == null)
        {
            UniversalGameManager.OpenDialogMenu(
                dialogPackage,
                onFinishCallback: onFinishCallback,
                overrideReplaceTextCallback: ResourceExManager.GetOverrideReplaceTextCallback(dialogPackage),
                previousPanelVisualMode: previousPanelVisualMode
            );
            return false;
        }
        return true;
    }

    [HarmonyPatch(nameof(UniversalGameManager.LoadScene))]
    [HarmonyPrefix]
    public static void LoadScene_Prefix(Scene scene)
    {
        Log.LogInfo($"LoadScene called, scene {scene}");
    }
}
