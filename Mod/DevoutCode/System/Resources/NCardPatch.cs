using System.Resources;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Devout.DevoutCode.System.Resources;

[HarmonyPatch(typeof(NCard), nameof(NCard._Ready))]
public class NCardReadyPatch {
    public static void Postfix(NCard __instance) {
        
    }
}