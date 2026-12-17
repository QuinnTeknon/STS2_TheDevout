using Devout.DevoutCode.System.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Relocalisation.Patches;

public static class RelicReplacementPatch {
    public static class Text {
        [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.Title), MethodType.Getter)]
        public class Title {
            public static void Postfix(RelicModel __instance, ref LocString __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? title = __instance.GetType().GetLocString<RelicModel>(TypeExtensions.Title, false, __instance.Owner.Character);
                    if (title == null)
                        return;
                    foreach (KeyValuePair<string, object> var in __result.Variables)
                        title.Add(var.Key, var.Value?.ToString() ?? "");
                    __result = title;
                }
            }
        }
        [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.DynamicDescription), MethodType.Getter)]
        public class DynamicDescription {
            public static void Postfix(RelicModel __instance, ref LocString __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? description = __instance.GetType().GetLocString<RelicModel>(TypeExtensions.Description, false, __instance.Owner.Character);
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
                    LocString? description = __instance.GetType().GetLocString<RelicModel>(TypeExtensions.EventDescription, false, __instance.Owner.Character);
                    if (description == null)
                        return;
                    foreach (KeyValuePair<string, object> var in __result.Variables)
                        description.Add(var.Key, var.Value?.ToString() ?? "");
                    __result = description;
                }
            }
        }
        [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.Flavor), MethodType.Getter)]
        public class Flavour {
            public static void Postfix(RelicModel __instance, ref LocString __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? flavour = __instance.GetType().GetLocString<RelicModel>(TypeExtensions.Flavour, false, __instance.Owner.Character);
                    if (flavour == null)
                        return;
                    foreach (KeyValuePair<string, object> var in __result.Variables)
                        flavour.Add(var.Key, var.Value?.ToString() ?? "");
                    __result = flavour;
                }
            }
        }
    }
    
    public static class Visuals {
        [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.BigIcon), MethodType.Getter)]
        public class BigIcon {
            public static void Postfix(RelicModel __instance, ref Texture2D __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    if (__instance.GetType().GetLocString<RelicModel>(TypeExtensions.Title, false, __instance.Owner.Character) == null)
                        return;
                    __result = ResourceLoader.Load<Texture2D>($"res://{MainFile.ModId}/images/relics/replacements/big/{__instance.GetType().GetName().ToSnakeCase()}_{__instance.Owner.Character.GetType().GetName().ToLower()}.png");
                }
            }
        }
        [HarmonyPatch(typeof(RelicModel), nameof(RelicModel.PackedIconPath), MethodType.Getter)]
        public class PackedIconPath {
            public static void Postfix(RelicModel __instance, ref string __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    if (__instance.GetType().GetLocString<RelicModel>(TypeExtensions.Title, false, __instance.Owner.Character) == null)
                        return;
                    __result = $"res://{MainFile.ModId}/images/relics/replacements/{__instance.GetType().GetName().ToSnakeCase()}_{__instance.Owner.Character.GetType().GetName().ToLower()}.png";
                }
            }
        }
        [HarmonyPatch(typeof(RelicModel), "PackedIconOutlinePath", MethodType.Getter)]
        public class PackedIconOutlinePath {
            public static void Postfix(RelicModel __instance, ref string __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    if (__instance.GetType().GetLocString<RelicModel>(TypeExtensions.Title, false, __instance.Owner.Character) == null)
                        return;
                    __result = $"res://{MainFile.ModId}/images/relics/replacements/{__instance.GetType().GetName().ToSnakeCase()}_outline_{__instance.Owner.Character.GetType().GetName().ToLower()}.png";
                }
            }
        }
    }
}