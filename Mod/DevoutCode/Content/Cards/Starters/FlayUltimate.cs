using BaseLib.Utils;
using Devout.DevoutCode.System.Commands;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Starters;

[Pool(typeof(ColorlessCardPool))]
public class FlayUltimate() : DevoutCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move), new HpLossVar(2), new HitCountVar(2)];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        for (int i = 0; i < DynamicVars.HitCount.IntValue; i += 1) {
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitVfxNode(t => NScratchVfx.Create(t, i % 2 == 0)).Execute(context);
            await GeneralCmd.LoseHP(context, Owner.Creature, DynamicVars.HpLoss.BaseValue, this, play);
        }
    }

    protected override void OnUpgrade() => BaseReplayCount += 1;
}