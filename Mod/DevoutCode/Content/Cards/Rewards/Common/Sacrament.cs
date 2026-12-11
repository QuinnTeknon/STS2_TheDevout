using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devout.DevoutCode.Content.Cards.Rewards.Common;

public class Sacrament() : DevoutCard(1, CardType.Attack, CardRarity.Common, TargetType.Self) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(4), new RepeatVar(2), new CardsVar(1)];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        for (int i = 0; i < DynamicVars.Repeat.IntValue; i += 1)
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Repeat.UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}