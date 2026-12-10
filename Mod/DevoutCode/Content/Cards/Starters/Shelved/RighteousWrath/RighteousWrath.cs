using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Devout.DevoutCode.System.Components.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.RighteousWrath;

public class RighteousWrath() : DevoutCard(0, CardType.Attack, CardRarity.Basic, TargetType.AllEnemies, (2, 0)), ITranscendenceCard {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(1, ValueProp.Move), new HitCountVar(2), new ImmolateVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ImmolatedPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState).WithHitCount(DynamicVars.HitCount.IntValue).WithHitFx("vfx/vfx_starry_impact").SpawningHitVfxOnEachCreature().Execute(context);
        await PowerCmd.Apply<ImmolatedPower>(context, CombatState.HittableEnemies, DynamicVars["Immolated"].IntValue, Owner.Creature, play.Card);
    }

    protected override void OnUpgrade() {
        DynamicVars.HitCount.UpgradeValueBy(1);
        DynamicVars["Immolated"].UpgradeValueBy(2);
    }
    
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<DiesIrae>();
}