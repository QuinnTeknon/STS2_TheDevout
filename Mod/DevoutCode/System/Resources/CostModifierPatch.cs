using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Resources.Data.Card;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Resources;

public class CostModifierPatch {
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.SetToFreeThisTurn))]
    public class ThisTurn {
        public static async void Postfix(CardModel __instance) {
            if (__instance is BlankCard card) {
                foreach (SpireResourceCost cost in card.resources) {
                    cost.SetThisTurn(0);
                }
            }
        }
    }
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.SetToFreeThisCombat))]
    public class ThisCombat {
        public static async void Postfix(CardModel __instance) {
            if (__instance is BlankCard card) {
                foreach (SpireResourceCost cost in card.resources) {
                    cost.SetThisCombat(0);
                }
            }
        }
    }
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.CostsEnergyOrStars))]
    public class HasCost {
        public static void Postfix(CardModel __instance, ref bool __result) {
            if (__instance is BlankCard card) {
                foreach (SpireResourceCost cost in card.resources) {
                    __result |= cost.Canonical > 0;
                }
            }
        }
    }
}