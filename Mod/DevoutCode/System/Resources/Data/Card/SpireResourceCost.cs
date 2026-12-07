using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Extensions.Enumerations;
using Devout.DevoutCode.System.Resources.Data.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Resources.Data.Card;

public class SpireResourceCost : CustomResourceCost<SpireResource> {
    public CardModel Model;
    public string Name;
    
    public virtual SpireResource? Counter => null;
    
    public SpireResourceCost(CardModel card, int value, string title, bool X = false) : base(card, value, value == DevoutCard.X || X) {
        Name = title;
        Model = card;
    }
    
    public int Get() => CostsX ? BlankCard.X : GetWithModifiers(CostModifiers.Local);

    public bool Usable(out UnplayableReason reason) {
        reason = UnplayableReason.None;
        if (Counter == null)
            reason = UnplayabilityExtensions.HasNoResource;
        else if (Get() > Counter.Amount)
            reason = UnplayabilityExtensions.ResourceCostTooHigh;
        //MainFile.Logger.Info($"USABLE[{Name} / {Model}]: {reason.ToString()} ({Counter} / {Counter?.Amount} OF {Get()})");
        return reason == UnplayableReason.None;
    }

    public new virtual SpireResourceCost Clone(CardModel newCard) => new(newCard, Canonical, Name, CostsX);
}