using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.MercifulGrasp;

public class Damnatio() : DevoutCard(2, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy, (0, 2)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [..MakeCalculatedDamage(15, (_, creature) => creature?.GetPowerAmount<ImmolatedPower>() ?? 0, 5), new HealVar(10), new("Judgement", 15)];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) { }

    protected override void OnUpgrade() {
        DynamicVars["Judgement"].UpgradeValueBy(15);
        DynamicVars.Heal.UpgradeValueBy(10);
    }
}