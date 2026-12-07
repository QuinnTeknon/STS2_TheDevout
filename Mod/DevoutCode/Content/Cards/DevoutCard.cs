using BaseLib.Utils;
using Devout.DevoutCode.Content.Character;
using Devout.DevoutCode.Content.Powers.Flagellance;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Resources.Card;
using Devout.DevoutCode.System.Resources.Flagellance;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Devout.DevoutCode.Content.Cards;

[Pool(typeof(DevoutCardPool))]
public abstract class DevoutCard : BlankCard {
    public DevoutCard(
        int cost,
        CardType type,
        CardRarity rarity,
        TargetType target,
        (int piety, int penance) flagellant = default) :
        base(cost, type, rarity, target)
    {
        resources = resources.Append(new PietyCost(this, flagellant.piety))
            .Append(new PenanceCost(this, flagellant.penance));
    }
}