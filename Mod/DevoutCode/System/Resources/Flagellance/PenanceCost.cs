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
using NResourceCost = Devout.DevoutCode.System.Resources.Data.Card.NResourceCost;

namespace Devout.DevoutCode.System.Resources.Flagellance;

public class PenanceCost : SpireResourceCost {
    public static string Title = "penance";
    public static NodeExtensions.Transform Transform = new((0, 36), -12, 1, 0);
    private static AddedNode<NCard, NResourceCost> link = new(card => {
        NResourceCost cost = NResourceUI<SpireResourceCost>.CreateUI<NResourceCost, SpireResourceCost>(null, Title, Transform, 0.7f, card);
        cost._label.Position += Vector2.Down * 4;
        return cost;
    });
    
    public PenanceCost(CardModel card, int value, bool X = false) : base(card, value, Title, value == DevoutCard.X || X) {
        Model = card;
    }
    public override PenanceCost Clone(CardModel newCard) => new(newCard, Canonical, CostsX);

    public override SpireResource? Counter => Model.Owner.Creature.GetPower<FlagellantPower>()?.penance;
}