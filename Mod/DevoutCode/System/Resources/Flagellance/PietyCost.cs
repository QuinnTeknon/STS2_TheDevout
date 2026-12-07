using BaseLib.Utils;
using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.Content.Powers.Flagellance;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Resources.Data.Card;
using Devout.DevoutCode.System.Resources.Data.Character;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Devout.DevoutCode.System.Resources.Flagellance;

public class PietyCost : SpireResourceCost {
    public static string Title = "piety";
    public static NodeExtensions.Transform Transform = new((-1, -40), 180, 1, 0);
    private static AddedNode<NCard, NResourceCost> link = new(card => {
        NResourceCost cost = NResourceUI<SpireResourceCost>.CreateUI<NResourceCost, SpireResourceCost>(null, Title, Transform, 0.7f, card);
        cost._label.Position += Vector2.Down * 4;
        return cost;
    });
    
    public PietyCost(CardModel card, int value, bool X = false) : base(card, value, Title, value == DevoutCard.X || X) {
        Model = card;
    }
    public override PietyCost Clone(CardModel newCard) => new(newCard, Canonical, CostsX);
    
    public override SpireResource? Counter => Model.Owner.Creature.GetPower<FlagellantPower>()?.piety;
}