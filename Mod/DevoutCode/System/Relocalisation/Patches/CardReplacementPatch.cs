using Devout.DevoutCode.System.Commands;
using Devout.DevoutCode.System.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Relocalisation.Patches;

public class CardReplacementPatch {
    public static class Text {
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.TitleLocString), MethodType.Getter)]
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
                    //GeneralCmd.TransformTo(lookalike, __instance);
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
    }
    
    public static class Attributes {
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.DynamicVars), MethodType.Getter)]
        public class DynamicVars {
            public static void Postfix(CardModel __instance, ref DynamicVarSet __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.DynamicVars;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
        public class HoverTips {
            public static void Postfix(CardModel __instance, ref IEnumerable<IHoverTip> __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.HoverTips;
                }
            }
        }
        [HarmonyPatch(typeof(CardModel), nameof(CardModel.Tags), MethodType.Getter)]
        public class CardTags {
            public static void Postfix(CardModel __instance, ref IEnumerable<CardTag> __result) {
                if (__instance is { IsMutable: true, Owner.Character: Content.Character.Devout }) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, __instance.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key.GetRawText()).FirstOrDefault() : null;
                    if (lookalike == null)
                        return;
                    __result = lookalike.Tags;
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

    public static class Mechanics {
        // [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.TryModifyCardBeingAddedToDeck), [typeof(CardModel), typeof(CardModel)], [ArgumentType.Normal, ArgumentType.Out])]
        // public class AddedToDeck {
        //     public static void Postfix(AbstractModel __instance, CardModel card, ref CardModel? newCard) {
        //         if (__instance is EventModel { IsMutable: true, Owner.Character: Content.Character.Devout } model) {
        //             LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, model.Owner.Character);
        //             CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
        //             key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Title, false, model.Owner.Character);
        //             if (lookalike == null)
        //                 return;
        //             card = GeneralCmd.TransformTo(lookalike, card).Result.Value.cardAdded;
        //             newCard = card;
        //         }
        //     }
        // }
        [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.AfterCardChangedPiles), typeof(CardModel), typeof(PileType), typeof(AbstractModel))]
        public class AfterCardChangedPiles {
            public static async void Postfix(AbstractModel __instance) {
                if (__instance is CardModel { IsMutable: true, Owner.Character: Content.Character.Devout, Pile.Type: not PileType.None } card) {
                    LocString? key = __instance.GetType().GetLocString<CardModel>(TypeExtensions.Lookalike, false, card.Owner.Character);
                    CardModel? lookalike = key != null ? ModelDb.AllCards.Where(c => c.Id.Entry == key?.GetRawText()).FirstOrDefault() : null;
                    key ??= __instance.GetType().GetLocString<CardModel>(TypeExtensions.Title, false, card.Owner.Character);
                    if (key == null)
                        return;
                    await GeneralCmd.TransformTo(lookalike.ToMutable(), card);
                }
            }
        }
    }
}