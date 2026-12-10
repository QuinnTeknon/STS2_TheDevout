using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Rewards.Rare;

public class Eclipse() : DevoutCard(0, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies, (X, X)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5M, ValueProp.Move)];

    protected override bool ShouldGlowGoldInternal => Alignment().Item2;

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(Alignment().Item1).FromCard(this, play)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_starry_impact")
            .Execute(context);
    }

    protected (int, bool) Alignment() {
        var finalCost = Math.Max(Piety?.CapturedXValue ?? 0, Penance?.CapturedXValue ?? 0);
        return Piety?.CapturedXValue == Penance?.CapturedXValue
            ? (finalCost * 2, true)
            : (finalCost, false);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(1M);
    }
}