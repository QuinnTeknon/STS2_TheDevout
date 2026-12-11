using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Powers.Buffs.Simple;

public class MartyrdomPower() : DevoutPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CharmedPower>()];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? source, CardPlay? play) {
        if (!(target?.HasPower<CharmedPower>() ?? false))
            return 1;
        if (dealer != Owner)
            return 1;
        if (!props.IsPoweredAttack())
            return 1;
        return 1 + Amount / 100m;
    }
}