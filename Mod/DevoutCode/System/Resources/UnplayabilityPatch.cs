using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Extensions.Enumerations;
using Devout.DevoutCode.System.Resources.Data.Card;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Resources;

public class UnplayabilityPatch {
    [HarmonyPatch("UnplayableReasonExtensions", "HasResourceCostReason")]
    public class UnplayableReasonPatch {
        public static void Postfix(ref bool __result, ref UnplayableReason reason) {
            __result |= reason.HasFlag(UnplayabilityExtensions.ResourceCostTooHigh) || reason.HasFlag(UnplayabilityExtensions.HasNoResource);
        }
    }
    [HarmonyPatch("UnplayableReasonExtensions", "GetPlayerDialogueLine")]
    public class DialogueLinePatch {
        public static bool Prefix(ref UnplayableReason reason, ref AbstractModel? preventer, ref LocString? __result) {
            if (reason.HasFlag(UnplayabilityExtensions.ResourceCostTooHigh)) {
                BlankCard? card = (BlankCard?) preventer;
                if (card != null && card.unusable.Any()) {
                    SpireResourceCost resource = card.unusable.ElementAt(card.random.Next(card.unusable.Count())).instance;
                    __result = new LocString("unplayability", $"{resource.Name.ToUpper()}.{card.random.Next(4)}");
                }
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.CanPlay), [typeof(UnplayableReason), typeof(AbstractModel)], [ArgumentType.Out, ArgumentType.Out])]
    public class CanPlayPatch {
        public static void Postfix(CardModel __instance, ref UnplayableReason reason, ref AbstractModel? preventer, ref bool __result) {
            if (__instance is BlankCard card) {
                card.unusable = [];
                foreach (SpireResourceCost cost in card.resources) {
                    if (!cost.Usable(out UnplayableReason newReason)) {
                        reason |= newReason;
                        preventer = card;
                        card.unusable = card.unusable.Append((cost, newReason));
                        __result = false;
                    }
                }
            }
        }
    }
}