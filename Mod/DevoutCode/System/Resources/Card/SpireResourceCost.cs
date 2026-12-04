using BaseLib.Abstracts;
using BaseLib.Utils;
using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Resources.Character;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Devout.DevoutCode.System.Resources.Card;

public class SpireResourceCost : CustomResourceCost<SpireResource> {
    public CardModel Model;
    public string Name;
    
    public NResourceCost Counter;
    
    public SpireResourceCost(CardModel card, int value, string title, bool X = false) : base(card, value, value == DevoutCard.X || X) {
        Name = title;
        Model = card;
    }
    
    public int Get() => CostsX ? DevoutCard.X : GetWithModifiers(CostModifiers.Local);
}