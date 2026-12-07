using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Extensions.Enumerations;
using Devout.DevoutCode.System.Resources.Data.Card;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Resources;

public class UnplayabilityPatch {
    [HarmonyPatch("UnplayableReasonExtensions", "HasResourceCostReason")]
    public class UnplayableReasonPatch {
        public static void Postfix(ref bool __result, ref UnplayableReason reason) {
            __result |= reason.HasFlag(UnplayabilityExtensions.ResourceCostTooHigh) || reason.HasFlag(UnplayabilityExtensions.HasNoResource);
        }
    }
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.CanPlay), [typeof(UnplayableReason), typeof(AbstractModel)], [ArgumentType.Out, ArgumentType.Out])]
    public class CanPlayPatch {
        public static void Postfix(CardModel __instance, ref UnplayableReason reason, ref bool __result) {
            if (__instance is BlankCard card) {
                card.unusable = [];
                foreach (SpireResourceCost cost in card.resources) {
                    if (!cost.Usable(out UnplayableReason newReason)) {
                        reason |= newReason;
                        card.unusable.Append((cost, newReason));
                        __result = false;
                    }
                }
            }
        }
    }
}