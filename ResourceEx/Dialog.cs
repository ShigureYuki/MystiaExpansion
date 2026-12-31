using GameData.Profile;
using MystiaExpansion.Models;
using MystiaExpansion.ResourceEx.Registries;

namespace MystiaExpansion;

public static partial class ResourceExManager
{
    public static bool ExistsDialogPackage(string name) => DialogRegistry.ExistsDialogPackage(name);
    public static DialogPackageConfig GetDialogPackage(string name) => DialogRegistry.GetDialogPackage(name);
    public static DialogPackage GetBuiltDialogPackage(string name) => DialogRegistry.GetBuiltDialogPackage(name);
    private static void BuildAllDialogPackages() => DialogRegistry.BuildAllDialogPackages();
    private static void RegisterAllDialogPackages() => DialogRegistry.RegisterAllDialogPackages();
    public static System.Action<Il2CppSystem.Collections.Generic.Dictionary<int, string>> GetOverrideReplaceTextCallback(DialogPackage dialog)
        => DialogRegistry.GetOverrideReplaceTextCallback(dialog);
}
