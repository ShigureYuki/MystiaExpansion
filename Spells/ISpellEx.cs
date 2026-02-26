using GameData.Core.Collections.NightSceneUtility;

namespace MystiaExpansion;

#pragma warning disable CA2252 // 此 API 需要选择加入预览功能

// Note: Don't register abstract class using ClassInjector.RegisterTypeInIl2Cpp, game will probably crash!
// That's why we use interface instead of abstract class here
public interface ISpellEx
{
    abstract string OnGettingSpellOwnerIdentifier();
    abstract Il2CppSystem.Collections.IEnumerator OnNegativeBuffExecute(SpellExecutionContext spellExecutionContext);
    abstract Il2CppSystem.Collections.IEnumerator OnPositiveBuffExecute(SpellExecutionContext spellExecutionContext);
    abstract Il2CppSystem.Collections.IEnumerator OnLeaveBuffExecute(SpellExecutionContext spellExecutionContext);
    abstract bool HasNegativeSpell { get; }
    abstract bool HasPositiveSpell { get; }
    abstract bool HasLeaveSpell { get; }
    abstract static void Register(Models.CharacterConfig charConfig);
    abstract static void UnRegister();
    abstract static bool Registered { get; }
}
#pragma warning restore CA2252 // 此 API 需要选择加入预览功能

[AutoLog]
public static partial class SpellEx
{
    public enum Type
    {
        Custom,
        Daiyousei,
        Koakuma,
        Custom_Reward
    }
    extension(Type type)
    {
        public void RegisterSpell(Models.CharacterConfig charConfig)
        {
            switch (type)
            {
                case Type.Custom:
                    Spell_Custom.Register(charConfig);
                    break;
                case Type.Daiyousei:
                    Spell_Daiyousei.Register(charConfig);
                    break;
                case Type.Koakuma:
                    Spell_Koakuma.Register(charConfig);
                    break;
                case Type.Custom_Reward:
                    Spell_Custom_Reward.Register(charConfig);
                    break;
                default:
                    break;
            }
        }

        public void UnRegisterSpell()
        {
            switch (type)
            {
                case Type.Custom:
                    Spell_Custom.UnRegister();
                    break;
                case Type.Daiyousei:
                    Spell_Daiyousei.UnRegister();
                    break;
                case Type.Koakuma:
                    Spell_Koakuma.UnRegister();
                    break;
                case Type.Custom_Reward:
                    Spell_Custom_Reward.UnRegister();
                    break;
                default:
                    break;
            }
        }
    }
    public static SpellBase GetSpellBase(this int id)
    {
        if (DataBaseNight.SpecialGuestSpell != null && DataBaseNight.SpecialGuestSpell.ContainsKey(id))
        {
            return DataBaseNight.WorkSceneGetSpell(id);
        }
        Log.WarningCaller($"SpecialGuestSpell not contains {id}");
        return null;
    }
}
