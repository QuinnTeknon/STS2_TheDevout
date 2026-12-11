using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devout.DevoutCode.Content.Powers.Buffs.Complex;

public class HearthlightPower : DevoutPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy) {
        if (!(card.IsUpgraded && card.Owner == Owner.Player && card.Pile?.Type == PileType.Hand))
            return;
        await CreatureCmd.Heal(Owner, Amount);
        await PowerCmd.Apply<TempStrengthPower>(new ThrowingPlayerChoiceContext(), Owner, Amount, Owner, null);
    }
    
    public class TempStrengthPower : CustomTemporaryPowerModelWrapper<HearthlightPower, StrengthPower>;
}