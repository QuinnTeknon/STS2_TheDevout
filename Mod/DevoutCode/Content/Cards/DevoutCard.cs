using BaseLib.Utils;
using Devout.DevoutCode.Content.Character;
using Devout.DevoutCode.System.Resources.Card;
using Devout.DevoutCode.System.Resources.Flagellance;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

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