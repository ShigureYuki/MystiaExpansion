using Common.UI;
using HarmonyLib;
using MainScene;

namespace MystiaExpansion;


[HarmonyPatch(typeof(MainScene.SceneManager))]
[HarmonyPatch]
[AutoLog]
public partial class MainSceneManagerPatch
{
    public static bool FirstEnterMain { get; private set; } = true;

    [HarmonyPatch(nameof(SceneManager.Awake))]
    [HarmonyPostfix]
    public static void MainScene_Awake_Postfix()
    {
        L10n.PostInitializeTable();
        if (FirstEnterMain)
        {
            Log.Info("First time entering Main Scene.");
            Plugin.OnEnterMainScene();
        }
        FirstEnterMain = false;
    }
}
