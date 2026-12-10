using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devout.DevoutCode.Content.Cards.Rewards.Uncommon;

public class StrengthFromPain() : DevoutCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy, (0, X)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(1), new RepeatVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, HoverTipFactory.FromPower<StrengthPower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        for (int i = 0; i < DynamicVars.Repeat.IntValue; i += 1)
            await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, GetResource("penance").CapturedXValue * DynamicVars.Strength.BaseValue, Owner.Creature, null);
    }

    protected override void OnUpgrade() => DynamicVars.Repeat.UpgradeValueBy(1);
}