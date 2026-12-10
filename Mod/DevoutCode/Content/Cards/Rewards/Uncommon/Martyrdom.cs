using Devout.DevoutCode.Content.Powers.Buffs.Simple;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;

namespace Devout.DevoutCode.Content.Cards.Rewards.Uncommon;

public class Martyrdom() : PowerCard<MartyrdomPower>((25, 25), CardRarity.Uncommon, (1, 0), ((0, 0), (3, -1))) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, HoverTipFactory.FromPower<CharmedPower>()];
}