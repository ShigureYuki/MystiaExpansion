using GameData.RunTime.Common;
using HarmonyLib;
using SgrYuki.Utils;

namespace MystiaExpansion;

[HarmonyPatch(typeof(GameData.RunTime.Common.RunTimeAlbum))]
[AutoLog]
public static partial class RunTimeAlbumPatch
{
    [HarmonyPatch(nameof(RunTimeAlbum.ClassifyIngredientByTypeCore))]
    [HarmonyPostfix]
    public static void ClassifyIngredientByTypeCorePostfix(
        ref Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.KeyValuePair<GameData.Core.Collections.Ingredient, int>> seaFood,
        ref Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.KeyValuePair<GameData.Core.Collections.Ingredient, int>> meat,
        ref Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.KeyValuePair<GameData.Core.Collections.Ingredient, int>> veggies,
        ref Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.KeyValuePair<GameData.Core.Collections.Ingredient, int>> other)
    {
        if (Spell_Koakuma.CheckNegativeBuff())
        {
            seaFood.Shuffle();
            meat.Shuffle();
            veggies.Shuffle();
            other.Shuffle();

            if (System.Random.Shared.Next() % 2 == 0)
            {
                Il2CppGenericIEnumerableExtensions.Swap(ref seaFood, ref veggies);
                Il2CppGenericIEnumerableExtensions.Swap(ref meat, ref other);
            }
            else
            {
                Il2CppGenericIEnumerableExtensions.Swap(ref seaFood, ref meat);
                Il2CppGenericIEnumerableExtensions.Swap(ref veggies, ref other);
            }
            Log.InfoCaller($"shuffled seaFood, meat, veggies, other");
        }
    }
}

