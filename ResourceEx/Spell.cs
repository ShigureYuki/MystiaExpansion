using System.Linq;
using MystiaExpansion.Models;

namespace MystiaExpansion;

public static partial class ResourceExManager
{
    public static void RegisterAllSpells()
    {
        Log.InfoCaller("called");
        GetAllCharacterConfigs()
            .Where(c => c.spellCard != null)
            .ToList()
            .ForEach(RegisterSpell);
    }

    private static void RegisterSpell(CharacterConfig config)
    {
        config.spellCard.spellCardType.RegisterSpell(config);
    }

    public static void UnregisterAllSpells()
    {
        Log.InfoCaller("called");
        GetAllCharacterConfigs()
            .Where(c => c.spellCard != null)
            .ToList()
            .ForEach(UnregisterSpell);
    }

    private static void UnregisterSpell(CharacterConfig config)
    {
        config.spellCard.spellCardType.UnRegisterSpell();
    }
}
