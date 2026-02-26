using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using GameData.Core.Collections.NightSceneUtility;
using GameData.Profile;
using GameData.RunTime.Common;
using MystiaExpansion.Mappers;
using SgrYuki.Utils;

namespace MystiaExpansion;

using Spell_Custom_Reward_Provider = SpellExProvider<Spell_Custom_Reward>;

[AutoLog]
public partial class Spell_Custom_Reward : SpellBase, ISpellEx
{
    public Spell_Custom_Reward(IntPtr pointer) : base(pointer)
    {
    }

    private string SpellOwner;
    public override string OnGettingSpellOwnerIdentifier() => SpellOwner;

    public List<SchedulerNode.Reward> OnNegativeBuffRewards;
    public List<SchedulerNode.Reward> OnPositiveBuffRewards;

    public override Il2CppSystem.Collections.IEnumerator OnLeaveBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        return null;
    }

    public override Il2CppSystem.Collections.IEnumerator OnNegativeBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        OnNegativeBuffRewards?.ForEach(RunTimeScheduler.ProcessReward);
        return null;
    }

    public override Il2CppSystem.Collections.IEnumerator OnPositiveBuffExecute(SpellExecutionContext spellExecutionContext)
    {
        OnPositiveBuffRewards?.ForEach(RunTimeScheduler.ProcessReward);
        return null;
    }

    public Spell_Custom_Reward_Provider Provider;
    public static ConcurrentBag<Spell_Custom_Reward> Instances = [];

    public static void Register(Models.CharacterConfig characterConfig)
    {
        var provider = Spell_Custom_Reward_Provider.RegisterStatic(characterConfig);
        var instance = provider.SpellAsset.Asset as Spell_Custom_Reward;
        instance.SpellOwner = characterConfig.name;
        instance.Provider = provider;
        instance.OnNegativeBuffRewards = characterConfig.spellCard.negativeSpell.rewards?.Select(r => r.ToReward()).ToList();
        instance.OnPositiveBuffRewards = characterConfig.spellCard.positiveSpell.rewards?.Select(r => r.ToReward()).ToList();
        Instances.Add(instance);
    }

    public static void UnRegister()
    {
        foreach (var instance in Instances) instance.Provider?.UnRegisterAssetHandle();
        Instances.Clear();
    }
    public static bool Registered => false;
}
