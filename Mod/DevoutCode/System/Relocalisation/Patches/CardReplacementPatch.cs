using Devout.DevoutCode.System.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Relocalisation.Patches;

public class CardReplacementPatch {
    public static class Text {
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Title), MethodType.Getter)]
        public class Title {
            public static void Postfix(CardModel __instance, ref LocString __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
                    key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Title, false, __instance.Owner.Character);
                    if (key == null)
                        return;
                    if (lookalike != null)
                        key = lookalike.TitleLocString;
                    else
                        foreach (KeyValuePair<string, object> var in __result.Variables)
                            key.Add(var.Key, var.Value?.ToString() ?? "");
                    __result = key;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Description), MethodType.Getter)]
        public class Description {
            public static void Postfix(CardModel __instance, ref LocString __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
                    key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Description, false, __instance.Owner.Character);
                    if (key == null)
                        return;
                    if (lookalike != null)
                        key = lookalike.Description;
                    else
                        foreach (KeyValuePair<string, object> var in __result.Variables)
                            key.Add(var.Key, var.Value?.ToString() ?? "");
                    __result = key;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Rarity), MethodType.Getter)]
        public class Rarity {
            public static void Postfix(CardModel __instance, ref CardRarity __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.Rarity;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.EnergyCost), MethodType.Getter)]
        public class EnergyCost {
            public static void Postfix(CardModel __instance, ref CardEnergyCost __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.EnergyCost;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Type), MethodType.Getter)]
        public class Type {
            public static void Postfix(CardModel __instance, ref CardType __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.Type;
                }
            }
        }
    }
    
    public static class Visuals {
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Portrait), MethodType.Getter)]
        public class Portrait {
            public static void Postfix(CardModel __instance, ref Texture2D __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
                    key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Title, false, __instance.Owner.Character);
                    if (key == null)
                        return;
                    __result = lookalike == null ?
                        ResourceLoader.Load<Texture2D>($"res://{MainFile.ModId}/images/card_portraits/replacements/{__instance.GetType().GetName().ToSnakeCase()}_{__instance.Owner.Character.GetType().GetName().ToLower()}.png") :
                        lookalike.Portrait;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.BigPortrait), MethodType.Getter)]
        public class BigPortrait {
            public static void Postfix(CardModel __instance, ref Texture2D __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
                    key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Title, false, __instance.Owner.Character);
                    if (key == null)
                        return;
                    __result = lookalike == null ?
                        ResourceLoader.Load<Texture2D>($"res://{MainFile.ModId}/images/card_portraits/replacements/big/{__instance.GetType().GetName().ToSnakeCase()}_{__instance.Owner.Character.GetType().GetName().ToLower()}.png") :
                        lookalike.BigPortrait;
                }
            }
        }
    }
}