using System.Collections.Generic;
using UnityEngine;
using MystiaExpansion.ResourceEx.Addressables;
using UnityEngine.AddressableAssets;

namespace MystiaExpansion.AssetManagement;

// Qualify paths by ZIP so two packages can use the same relative asset names.
internal static class RexAssetRegistry
{
    private static readonly Dictionary<string, (ResourcePackage zip, string path)> sources = [];
    private static readonly Dictionary<string, Sprite> sprites = [];

    internal static void Bind(LoadedResourcePackage pack)
    {
        string BindPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return path;
            var key = pack.PackageRoot + "|" + path;
            sources[key] = (pack.AssetPackage, path);
            return key;
        }
        foreach (var dialog in pack.Config.dialogPackages ?? [])
            foreach (var line in dialog.dialogList ?? [])
                foreach (var action in line.actions ?? [])
                {
                    action.sprite = BindPath(action.sprite);
                    action.sound = BindPath(action.sound);
                }
        foreach (var item in pack.Config.items ?? []) item.spritePath = BindPath(item.spritePath);
        foreach (var bundle in pack.Config.assetBundles ?? []) bundle.path = BindPath(bundle.path);
        foreach (var buff in pack.Config.buffs ?? []) buff.icon = BindPath(buff.icon);
        foreach (var spell in pack.Config.spells ?? [])
        {
            spell.vfxBundle = BindPath(spell.vfxBundle);
            if (spell.positive != null) spell.positive.portrait = BindPath(spell.positive.portrait);
            if (spell.negative != null) spell.negative.portrait = BindPath(spell.negative.portrait);
        }
    }

    internal static bool TryGetSpriteReference(string key, out AssetReferenceSprite reference)
    {
        RuntimeAddressables.Initialize(Plugin.Instance.Log);
        if (RuntimeAddressables.TryGetSpriteReference(key, out reference)) return true;
        if (!TryGetSprite(key, out var sprite)) return false;
        reference = RuntimeAddressables.RegisterSprite(key, sprite);
        return reference != null;
    }

    internal static bool TryGetAudioReference(string key, out AssetReferenceT<AudioClip> reference)
    {
        RuntimeAddressables.Initialize(Plugin.Instance.Log);
        if (RuntimeAddressables.TryGetReference<AudioClip>(key, out reference)) return true;
        if (!Contains(key) || Bytes(key) is not { } data) return false;
        var clip = WavLoader.LoadFromBytes(data, key);
        if (clip == null) return false;
        reference = RuntimeAddressables.Register(key, clip);
        return reference != null;
    }

    internal static bool Contains(string key) => sources.ContainsKey(key);
    internal static byte[] Bytes(string key) => sources[key].zip.GetBytes(sources[key].path);
    internal static bool TryGetSprite(string key, out Sprite sprite)
    {
        sprite = null;
        if (key == null || !sources.TryGetValue(key, out var source)) return false;
        if (!sprites.TryGetValue(key, out sprite) || sprite == null)
            sprites[key] = sprite = ResourceExManager.GetSprite(source.path, source.zip.PackageRoot);
        return sprite != null;
    }
}
