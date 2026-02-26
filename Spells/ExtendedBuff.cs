using GameData.CoreLanguage.Collections;
using NightScene.EventUtility;

namespace MystiaExpansion;

public static class ExtendedBuffExtension
{
    extension(ExtendedBuff.Type t)
    {
        public EventManager.BuffType GameBuffType() => (EventManager.BuffType)t;
    }
    public static ExtendedCustomBuff ToExtendedBuff(this Models.BuffConfig buffConfig, string packageRootPath) => ExtendedCustomBuff.FromConfig(buffConfig, packageRootPath);

    public static void RegisterBuff(this Models.CharacterConfig charConfig)
    {
        charConfig.spellCard.positiveBuff?.ToExtendedBuff(charConfig.PackageRoot)?.Register();
        charConfig.spellCard.negativeBuff?.ToExtendedBuff(charConfig.PackageRoot)?.Register();
    }
}

[AutoLog]
public partial class ExtendedBuff(ExtendedBuff.Type type)
{
    public enum Type
    {
        Null = 1000,
        Daiyousei,
        Koakuma_Positive,
        Koakuma_Negative,
        ExtendedBuffEnd = 9999
    }
    public virtual Type BuffType { get; protected set; } = type;
    public string BuffName;
    public string BuffDescription;  // 可以使用 $a 来替换剩余次数或者剩余时间
    public string BuffSpritePackageRootPath;
    public string BuffSpritePath;
    public EventManager.BuffType BuffSpriteFallback = EventManager.BuffType.Null;

    public void Register()
    {
        if (BuffType > Type.Null && BuffType <= Type.ExtendedBuffEnd)
        {
            var buffSprite = ResourceExManager.GetSprite(BuffSpritePath, BuffSpritePackageRootPath, useCache: false) ?? BuffSpriteFallback.RefBuffLang().Visual;
            GameData.CoreLanguage.ObjectLanguageBase buffDescription = new(BuffName, BuffDescription, buffSprite);
            DataBaseLanguage.BuffDescription[BuffType.GameBuffType()] = buffDescription;
            Log.Info($"Registered {BuffType}");
        }
        else
        {
            Log.Warning($"BuffType {BuffType} is invalid, skip register");
        }
    }
}

[AutoLog]
public partial class ExtendedCustomBuff : ExtendedBuff
{
    // BuffId should be greater or equal to 10000
    public int BuffId;
    public override Type BuffType => (Type)BuffId;

    private ExtendedCustomBuff() : base(Type.Null) { }

    public static ExtendedCustomBuff FromConfig(Models.BuffConfig buffConfig, string packageRootPath)
    {
        if (ValidateId(buffConfig.id))
        {
            return new ExtendedCustomBuff
            {
                BuffId = buffConfig.id,
                BuffName = buffConfig.name,
                BuffDescription = buffConfig.description,
                BuffSpritePackageRootPath = packageRootPath,
                BuffSpritePath = buffConfig.spritePath,
                BuffSpriteFallback = buffConfig.spriteFallback
            };
        }
        else
        {
            Log.Warning($"Buff id {buffConfig.id} is invalid, will not generate buff");
            return null;
        }
    }

    private static bool ValidateId(int id) => id > (int)Type.ExtendedBuffEnd;
}
