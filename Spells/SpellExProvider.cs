using System.Collections.Generic;
using BepInEx;
using GameData.Core.Collections.NightSceneUtility;
using GameData.CoreLanguage.Collections;
using SgrYuki.Utils;
using UnityEngine;

namespace MystiaExpansion;

[AutoLog]
public partial class SpellExProvider<T> where T : SpellBase, ISpellEx
{
    public bool Registered { get; private set; } = false;
    public int GuestId;
    public GameData.CoreLanguage.LanguageBase PositiveSpellLang;
    public GameData.CoreLanguage.LanguageBase NegativeSpellLang;
    public Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<GameData.CoreLanguage.LanguageBase> SpellLang
        => new List<GameData.CoreLanguage.LanguageBase> { PositiveSpellLang, NegativeSpellLang }.ToIl2CppReferenceArray();

    public Sprite PositiveSpellPortrayal;
    public Sprite NegativeSpellPortrayal;

    public ShigureIAssetHandleHelper<SpellBase> SpellAsset;
    private ShigureIAssetHandleHelper<Sprite> PositiveSpellPortrayalAsset;
    private ShigureIAssetHandleHelper<Sprite> NegativeSpellPortrayalAsset;

    private SpellExProvider(Models.CharacterConfig charConfig)
    {
        var spellCardConf = charConfig.spellCard;
        string positiveSpellSpritePath = spellCardConf.positiveSpell.spritePath.IsNullOrWhiteSpace()
            ? charConfig.portraits[0].path
            : spellCardConf.positiveSpell.spritePath;
        string negativeSpellSpritePath = spellCardConf.negativeSpell.spritePath.IsNullOrWhiteSpace()
            ? charConfig.portraits[1].path
            : spellCardConf.negativeSpell.spritePath;
        GuestId = charConfig.id;
        PositiveSpellLang = new(spellCardConf.positiveSpell.name, spellCardConf.positiveSpell.description);
        NegativeSpellLang = new(spellCardConf.negativeSpell.name, spellCardConf.negativeSpell.description);
        PositiveSpellPortrayal = ResourceExManager.GetSprite(positiveSpellSpritePath, charConfig.PackageRoot, useCache: false, width: 306,
            height: 409, pixelOffsetY: -100, pixelOffsetX: -25);
        NegativeSpellPortrayal = ResourceExManager.GetSprite(negativeSpellSpritePath, charConfig.PackageRoot, useCache: false, width: 306,
            height: 409, pixelOffsetY: -100, pixelOffsetX: -25);
    }

    public static SpellExProvider<T> RegisterStatic(Models.CharacterConfig charConfig)
    {
        var ret = new SpellExProvider<T>(charConfig);
        ret.Register();
        return ret;
    }

    public void Register()
    {
        RegisterSpell();
        RegisterSpellLang();
        RegisterSpellPortrayal();

        Registered = true;
    }

    private void RegisterSpell()
    {
        SpellAsset = SpellExAssetHelper.CreateSpellAssetHandle<T>();
        DataBaseNight.SpecialGuestSpell[GuestId] = SpellAsset;

        GameData.Core.Collections.CharacterUtility.DataBaseCharacter.CharacterHasSpell[GuestId] = true;
        Log.Info($"registered spell for {GuestId}");
    }

    private void RegisterSpellLang()
    {
        DataBaseLanguage.SpellLang[GuestId] = SpellLang;
    }

    private void RegisterSpellPortrayal()
    {
        PositiveSpellPortrayalAsset = ShigureIAssetHandleHelper<Sprite>.CreateAssetHandle(PositiveSpellPortrayal);
        NegativeSpellPortrayalAsset = ShigureIAssetHandleHelper<Sprite>.CreateAssetHandle(NegativeSpellPortrayal);

        Il2CppSystem.ValueTuple<DEYU.AssetHandleUtility.IAssetHandle<Sprite>, DEYU.AssetHandleUtility.IAssetHandle<Sprite>> mySprites = new(PositiveSpellPortrayalAsset, NegativeSpellPortrayalAsset);
        DataBaseNight.SpecialGuestSpellPortrayal.AddOrUpdateItem(GuestId, mySprites);
    }

    public void UnRegisterAssetHandle()
    {
        SpellAsset?.InvalidateAsset();
        PositiveSpellPortrayalAsset?.InvalidateAsset();
        NegativeSpellPortrayalAsset?.InvalidateAsset();
        Registered = false;
    }
}
