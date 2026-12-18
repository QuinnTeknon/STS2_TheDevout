using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Devout.DevoutCode.Content.Cards.Starters;

[Pool(typeof(ColorlessCardPool))]
public class PrayUltimate() : DevoutCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(4), new RepeatVar(2)];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        for (int i = 0; i < DynamicVars.Repeat.IntValue; i += 1)
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade() => BaseReplayCount += 1;
}