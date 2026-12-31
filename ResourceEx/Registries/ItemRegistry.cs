// Adapted from MetaMystia 37a7d28, ResourceEx/Registries/ItemRegistry.cs
using System.Collections.Generic;
using System.Linq;

using UnityEngine;

using GameData.Core.Collections;
using GameData.CoreLanguage.Collections;

using MystiaExpansion.AssetManagement;
using MystiaExpansion.Models;

namespace MystiaExpansion.ResourceEx.Registries;

/// <summary>
/// 物品领域注册器：持有 items 与 clothes 的物品配置，负责 Item 与语言注册。
/// 服装专属的 ClothesProfile、像素精灵与立绘由 <see cref="ClothRegistry"/> 注册。
/// </summary>
public static class ItemRegistry
{
    private static readonly Dictionary<int, ItemConfig> ItemConfigs = new();

    internal static IEnumerable<int> Ids => ItemConfigs.Keys;

    internal static void Merge(ResourceConfig config, string packageName)
    {
        foreach (var itemConfig in config?.items ?? [])
        {
            if (ItemConfigs.ContainsKey(itemConfig.id))
                ContentLog.Warning($"[{packageName}] Item ID {itemConfig.id} ({itemConfig.name}) overrides a previously loaded item");

            ItemConfigs[itemConfig.id] = itemConfig;
            ContentLog.Debug($"[{packageName}] Loaded config for item {itemConfig.name} ({itemConfig.id})");
        }
    }

    // DataBaseCore 初始化后
    internal static void RegisterAllItems()
    {
        foreach (var config in ItemConfigs.Values)
        {
            DataBaseCore.Items[config.id] = new Item(config.id);
            ContentLog.Info($"Registered Item ID {config.id} ({config.name})");
        }
    }

    // DataBaseLanguage 初始化后
    internal static void RegisterAllItemLanguages()
    {
        foreach (var config in ItemConfigs.Values)
        {
            Sprite sprite = null;
            if (!string.IsNullOrEmpty(config.spritePath) && !RexAssetRegistry.TryGetSprite(config.spritePath, out sprite))
                ContentLog.Warning($"Item ID {config.id} ({config.name}) sprite not found: {config.spritePath}");

            DataBaseLanguage.Items[config.id] = new GameData.CoreLanguage.ObjectLanguageBase(
                name: config.name,
                Description: config.description ?? "",
                visual: sprite);
            ContentLog.Debug($"Registered item language ID {config.id} ({config.name})");
        }
    }
}
