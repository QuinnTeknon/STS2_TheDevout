using Devout.DevoutCode.System.Commands;
using Devout.DevoutCode.System.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Starters;

public class FlayDevout() : DevoutCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move), new HpLossVar(2)];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitVfxNode(t => NScratchVfx.Create(t, true)).Execute(context);
        await GeneralCmd.LoseHP(context, Owner.Creature, DynamicVars.HpLoss.BaseValue, this, play);
    }

    protected override void OnUpgrade() => BaseReplayCount += 1;
}