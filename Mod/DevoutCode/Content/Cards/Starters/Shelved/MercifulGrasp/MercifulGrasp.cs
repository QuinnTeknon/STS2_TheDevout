using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.MercifulGrasp;

public class MercifulGrasp() : DevoutCard(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, (0, 2)), ITranscendenceCard {
    protected override IEnumerable<DynamicVar> CanonicalVars => [..MakeCalculatedDamage(12, (_, creature) => creature?.GetPowerAmount<ImmolatedPower>() ?? 0, 2), new HealVar(6)];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        Vector2 origin = play.Target.GetCreatureNode().GetBottomOfHitbox();
        AttackCommand grasp = await DamageCmd.Attack(DynamicVars.CalculatedDamage.IntValue).FromCard(this, play).Targeting(play.Target)
                                             .WithHitVfxNode(t => NHeavyBluntVfx.Create(NCombatRoom.Instance.GetCreatureNode(t).GetBottomOfHitbox()))
                                             .Execute(context);
        IEnumerable<DamageResult> results = grasp.Results.SelectMany(r => r);
        if (results.Any(r => r.WasTargetKilled)) {
            await Cmd.Wait(0.1f);
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NStarryImpactVfx.Create(origin));
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
        DynamicVars.Heal.UpgradeValueBy(6);
    }

    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Damnatio>();
}