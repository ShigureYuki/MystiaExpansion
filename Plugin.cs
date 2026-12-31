using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using SgrYuki;
using NightScene.GuestManagementUtility;
using UnityEngine.SceneManagement;

namespace MystiaExpansion;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("SgrMystia", BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BasePlugin
{
    public static Plugin Instance;
    public static PluginInfo SgrMystiaInfo;
    private static object SgrProperty(string name) => SgrMystiaInfo?.Instance?.GetType()
        .GetProperty(name)?.GetValue(SgrMystiaInfo.Instance);
    internal static bool IsRemoteSimulation => SgrProperty("IsRemoteSimulation") is true;
    internal static Func<GuestGroupController, bool> CanAutoServeBeverage;
    internal static Action<GuestGroupController> ConfirmAutoBeverage;
    internal static int ServeDesk => SgrProperty("ServeDesk") is int desk ? desk : -1;
    internal static NightScene.UI.CookingUtility.WorkSceneStoragePannel StoragePanel =>
        SgrProperty("StoragePanel") as NightScene.UI.CookingUtility.WorkSceneStoragePannel;
    public Action<Scene, LoadSceneMode> LoadAction;

    public static ConfigEntry<bool> ConfigDebug;
    public static ConfigEntry<bool> ConfigSignatureCheck;
    public static ConfigEntry<RequestEnableMode> ConfigFoodRequestMode;
    public static ConfigEntry<RequestEnableMode> ConfigBevRequestMode;

    public static Type[] ToBePatched = [
        // SceneManager Patches
        typeof(Patch.DataBaseNightPatch),
        typeof(Patch.RunTimeStoragePatch),
        typeof(Patch.TrackedMissionDataPatch),
        typeof(Patch.DaySceneUIManagerPatch),
        typeof(MainSceneManagerPatch),
        typeof(DaySceneManagerPatch),
        typeof(UniversalGameManagerPatch),

        // DayScene Patches
        typeof(DaySceneMapPatch),

        // PrepScene Patches
        typeof(IzakayaSelectorPanelPatch),

        // ResourceEx Patches
        typeof(DataBaseCharacterPatch),
        typeof(DataBaseDayPatch),
        typeof(DataBaseCorePatch),
        typeof(DataBaseLanguagePatch),
        typeof(NightSceneLanguagePatch),
        typeof(SpecialGuestDescriberPatch),
        typeof(DaySceneMapProfilePatch),
        typeof(DialogPannelPatch),
        typeof(DataBaseSchedulerPatch),
        typeof(RunTimeDayScenePatch)
    ];

    public static bool AllPatched => PatchedException == null;
    public static Exception PatchedException = null;

    public Plugin()
    {
        Instance = this;
    }

    private void InitConfigs()
    {
        ConfigDebug = Config.Bind("General", "Debug", false, "Enable debug features and hotkeys\n启用调试功能和热键");

        ConfigSignatureCheck = Config.Bind("General", "SignatureCheck", true,
            "Enable RSA signature verification for resource pack ID ranges\n启用资源包 ID 段 RSA 签名校验");

        ConfigFoodRequestMode = Config.Bind("General", "FoodRequestMode", RequestEnableMode.FollowPackage,
            "Food request enable mode (FollowPackage by default)\n料理点单启用模式(默认跟随资源包)\n" +
            "ForceDisable: 强制关闭 | FollowPackage: 跟随资源包 | ForceEnable: 强制启用");

        ConfigBevRequestMode = Config.Bind("General", "BevRequestMode", RequestEnableMode.ForceDisable,
            "Beverage request enable mode (ForceDisable by default)\n酒水点单启用模式(默认关闭)\n" +
            "ForceDisable: 强制关闭 | FollowPackage: 跟随资源包 | ForceEnable: 强制启用");
    }

    public override void Load()
    {
        InitConfigs();

        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }
        catch { }
        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        try
        {
            ClassInjector.RegisterTypeInIl2Cpp<PluginManager>();
            ClassInjector.RegisterTypeInIl2Cpp<Spell_Custom>();
            ClassInjector.RegisterTypeInIl2Cpp<Spell_Custom_Reward>();
            ClassInjector.RegisterTypeInIl2Cpp<Spell_Daiyousei>();
            ClassInjector.RegisterTypeInIl2Cpp<Spell_Koakuma>();
            Log.LogInfo("Registered C# Types in Il2Cpp");
        }
        catch (Exception ex)
        {
            Log.LogError($"FAILED to Register Il2Cpp Type! {ex.Message}");
        }

        try
        {
            var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);

            var originalHandle = AccessTools.Method(typeof(UnityEngine.UI.CanvasScaler), "Handle");
            var postHandle = AccessTools.Method(typeof(BootstrapPatch), "Handle");
            harmony.Patch(originalHandle, postfix: new HarmonyMethod(postHandle));

            foreach (var patch in ToBePatched)
            {
                harmony.PatchAll(patch);
                Log.LogInfo($"Applied {patch.Name}");
            }

            NativeDllExtractor.Extract("MystiaExpansion.Patches.Native.Runtime.MinHook.x64.dll", MinHook.DLLFilename);
            ResourceExManager.Initialize();
        }
        catch (Exception ex)
        {
            Log.LogFatal($"FAILED to Apply Hooks! {ex.Message}");
            PatchedException = ex;
        }
        IL2CPPChainloader.Instance.Plugins.TryGetValue("SgrMystia", out SgrMystiaInfo);
        Notify.InitShowMethod();
    }

    public static void OnEnterMainScene()
    {
        MetricsReporter.OnEnterMainScene();

        if (SgrMystiaInfo == null)
        {
            Instance.Log.LogWarning("SgrMystia plugin not found, skipping integration!");
            return;
        }

        object instance = SgrMystiaInfo.Instance;
        if (instance == null)
        {
            Instance.Log.LogWarning("SgrMystia plugin instance is null!");
            return;
        }
        var type = instance.GetType();
        CanAutoServeBeverage = type.GetMethod(nameof(CanAutoServeBeverage))
            ?.CreateDelegate<Func<GuestGroupController, bool>>(instance);
        ConfirmAutoBeverage = type.GetMethod(nameof(ConfirmAutoBeverage))
            ?.CreateDelegate<Action<GuestGroupController>>(instance);
        MethodInfo initializeMethod = type.GetProperty("IsDLCInitialized", BindingFlags.Public | BindingFlags.Instance)?.GetGetMethod();
        if (initializeMethod?.Invoke(instance, null) is null)
        {
            Instance.Log.LogWarning("SgrMystia plugin IsDLCInitialized is null!");
            return;
        }
        CommandScheduler.Enqueue(() => initializeMethod.Invoke(instance, null) is true,
        execute: () =>
        {
            Instance.Log.LogMessage("SgrMystia DLC Initialized, starting integration...");
            void Register<T>(string methodName, System.Collections.Generic.IEnumerable<T> ids)
            {
                var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance, [typeof(T)]);
                if (method == null)
                {
                    Instance.Log.LogWarning($"SgrMystia does not support {methodName}");
                    return;
                }
                int count = 0;
                foreach (var id in ids)
                {
                    method.Invoke(instance, [id]);
                    count++;
                }
                Instance.Log.LogInfo($"SgrMystia {methodName}: {count}");
            }
            Register("AddDLCItem", ResourceEx.Registries.ItemRegistry.Ids);
            Register("AddDLCRecipe", ResourceExManager.LoadedRecipeIds);
            Register("AddDLCIngredient", ResourceExManager.LoadedIngredientIds);
            Register("AddDLCFoods", ResourceExManager.LoadedFoodIds);
            Register("AddDLCBeverages", ResourceExManager.LoadedBeverageIds);
            Register("AddDLCSpecialGuests", ResourceExManager.LoadedSpecialGuestIds);
            Register("AddContentPackage", ResourceExManager.LoadedPackages);
            type.GetMethod("SetClothingIds", [typeof(int[])])?.Invoke(instance, [ResourceExManager.LoadedClothes]);
        });
    }
    class BootstrapPatch
    {
        [HarmonyPostfix]
        static void Handle()
        {
            if (PluginManager.Instance == null)
            {
                Instance.Log.LogMessage("Bootstrapping Trainer...");
                try
                {
                    PluginManager.Create("PluginManager");
                    if (PluginManager.Instance != null)
                    {
                        Instance.Log.LogMessage("Trainer Bootstrapped!");
                    }
                }
                catch (Exception e)
                {
                    Instance.Log.LogMessage($"ERROR Bootstrapping Trainer: {e.Message}");
                }
            }
        }
    }
}
