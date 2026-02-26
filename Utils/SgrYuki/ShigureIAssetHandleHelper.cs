using System;
using System.Collections.Concurrent;
using GameData.Core.Collections.NightSceneUtility;

namespace SgrYuki.Utils;

[MystiaExpansion.AutoLog]
public partial class ShigureIAssetHandleHelper<T>(IntPtr pointer, T asset) : DEYU.AssetHandleUtility.IAssetHandle<T>(pointer) where T : UnityEngine.Object
{
    public static readonly ConcurrentDictionary<IntPtr, T> Registry = new();
    public override T Asset { get; } = asset;
    public static ShigureIAssetHandleHelper<T> CreateAssetHandle(T asset)
    {
        var i = DEYU.AssetHandleUtility.AssetHandleHelper.CreateNullHandleTask<T>().GetAwaiter().GetResult();
        var ret = new ShigureIAssetHandleHelper<T>(i.Pointer, asset);
        if (asset != null)
        {
            Registry[ret.Pointer] = asset;
            Log.Info($"Registry added {ret.Pointer} => {asset} ({asset?.name})");
        }
        return ret;
    }

    public void InvalidateAsset()
    {
        if (this.Pointer == IntPtr.Zero) return;
        if (Registry.TryRemove(this.Pointer, out var asset) && asset != null)
        {
            Log.Info($"Registry removed {this.Pointer} => {asset} ({asset?.name})");
        }
    }
}

public static class SpellExAssetHelper
{
    public static ShigureIAssetHandleHelper<SpellBase> CreateSpellAssetHandle<SpellT>() where SpellT : SpellBase
    {
        return ShigureIAssetHandleHelper<SpellBase>.CreateAssetHandle(UnityEngine.ScriptableObject.CreateInstance<SpellT>());
    }
}
