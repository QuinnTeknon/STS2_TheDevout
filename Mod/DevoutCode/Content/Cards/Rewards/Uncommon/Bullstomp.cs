using BaseLib.Extensions;
using Devout.DevoutCode.System.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Rewards.Uncommon;

public class Bullstomp() : DevoutCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(30, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play) {
        Vector2 origin = play.Target.GetCreatureNode().VfxSpawnPosition;
        AttackCommand stomp = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target)
                                             .WithHitVfxNode(t => NHeavyBluntVfx.Create(NCombatRoom.Instance.GetCreatureNode(t).GetBottomOfHitbox()))
                                             .Execute(context);
        IEnumerable<DamageResult> results = stomp.Results.SelectMany(r => r);
        if (results.Any(r => r.WasTargetKilled)) {
            DamageResult result = results.First();
            GD.Load<PackedScene>("res://scenes/vfx/vfx_flying_slash.tscn").Instantiate<Node2D>().Define(Colors.White, whiteness: 1, rotation: 180, position: origin);
            GD.Load<PackedScene>("res://scenes/vfx/vfx_flying_slash.tscn").Instantiate<Node2D>().Define(Colors.White, whiteness: 1, position: origin);
            await DamageCmd.Attack(result.OverkillDamage).WithNoAttackerAnim().FromCard(this, play).TargetingAllOpponents(CombatState).WithValueProp(ValueProp.Unpowered).WithHitVfxNode(NBigSlashImpactVfx.Create).Execute(context);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(15);
    }
}