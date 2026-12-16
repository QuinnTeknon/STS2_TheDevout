using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Patches;

[HarmonyPatch(typeof(EnchantmentModel), nameof(EnchantmentModel.CanEnchant))]
public class CanEnchantPatch {
    public static void Postfix(ref bool __result, ref EnchantmentModel __instance, CardModel card) {
        if (card.Keywords.Contains(CardKeyword.Unplayable))
            __result = card.Pile is not { Type: PileType.Deck } && (card.Enchantment == null || __instance.IsStackable && !(card.Enchantment.GetType() != __instance.GetType()));
    }
}