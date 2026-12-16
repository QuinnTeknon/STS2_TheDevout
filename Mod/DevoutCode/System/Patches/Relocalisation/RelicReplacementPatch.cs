using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Patches.Relocalisation;

public static class RelicReplacementPatch {
    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DynamicDescription), MethodType.Getter)]
    public class DynamicDescription {
        public static void Postfix(RelicModel __instance, ref LocString __result) {
            if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                LocString? description = LocString.GetIfExists("relic", __instance.Id.Entry + ".description");
                if (description == null)
                    return;
                foreach (KeyValuePair<string, object> var in __result.Variables)
                    description.Add(var.Key, var.Value?.ToString() ?? "");
                __result = description;
            }
        }
    }
    [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DynamicEventDescription), MethodType.Getter)]
    public class DynamicEventDescription {
        public static void Postfix(RelicModel __instance, ref LocString __result) {
            if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                LocString? description = LocString.GetIfExists("relic", __instance.Id.Entry + ".eventDescription");
                if (description == null)
                    return;
                foreach (KeyValuePair<string, object> var in __result.Variables)
                    description.Add(var.Key, var.Value?.ToString() ?? "");
                __result = description;
            }
        }
    }
}