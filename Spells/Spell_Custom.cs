using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using GameData.Core.Collections.NightSceneUtility;
using SgrYuki.Utils;

namespace MystiaExpansion;

using Spell_Custom_Provider = SpellExProvider<Spell_Custom>;

[AutoLog]
public partial class Spell_Custom : SpellBase, ISpellEx
{
    public Spell_Custom(IntPtr pointer) : base(pointer)
    {
    }

    private string SpellOwner;
    public override string OnGettingSpellOwnerIdentifier() => SpellOwner;

    public override Il2CppSystem.Collections.IEnumerator OnLeaveBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        Il2CppSystem.Collections.IEnumerator result = null;
        foreach (var spell in OnLeaveBuffOverride)
        {
            result = spell?.OnLeaveBuffExecute(spellExecutionContext);
        }
        return result;
    }

    public override Il2CppSystem.Collections.IEnumerator OnNegativeBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        Il2CppSystem.Collections.IEnumerator result = null;
        foreach (var spell in OnNegativeBuffOverride)
        {
            result = spell?.OnNegativeBuffExecute(spellExecutionContext);
        }
        return result;
    }

    public override Il2CppSystem.Collections.IEnumerator OnPositiveBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        Il2CppSystem.Collections.IEnumerator result = null;
        foreach (var spell in OnPositiveBuffOverride)
        {
            result = spell?.OnPositiveBuffExecute(spellExecutionContext);
        }
        return result;
    }

    public List<SpellBase> OnLeaveBuffOverride = [];
    public List<SpellBase> OnNegativeBuffOverride;
    public List<SpellBase> OnPositiveBuffOverride;

    public Spell_Custom_Provider Provider;
    public static ConcurrentBag<Spell_Custom> Instances = [];

    public static void Register(Models.CharacterConfig characterConfig)
    {
        var provider = Spell_Custom_Provider.RegisterStatic(characterConfig);
        var instance = provider.SpellAsset.Asset as Spell_Custom;
        instance.SpellOwner = characterConfig.name;
        instance.Provider = provider;
        instance.OnNegativeBuffOverride = Resolve(characterConfig.spellCard.negativeSpell);
        instance.OnPositiveBuffOverride = Resolve(characterConfig.spellCard.positiveSpell);
        Instances.Add(instance);

        List<SpellBase> Resolve(Models.SpellConfig spell) => (spell?.OverrideIds() ?? [])
            .Where(id => id >= 0 && id != characterConfig.id)
            .Select(id => id.GetSpellBase()).Where(value => value != null).ToList();
    }

    public static void UnRegister()
    {
        foreach (var instance in Instances)
        {
            instance.Provider?.UnRegisterAssetHandle();
        }
        Instances.Clear();
    }
    public static bool Registered => false;
}



