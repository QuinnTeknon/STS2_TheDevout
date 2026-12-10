using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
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
        AttackCommand grasp = await DamageCmd.Attack(DynamicVars.CalculatedDamage.IntValue).FromCard(this, play).Targeting(play.Target)
                                             .WithHitVfxNode(t => NHeavyBluntVfx.Create(NCombatRoom.Instance.GetCreatureNode(t).GetBottomOfHitbox()))
                                             .Execute(context);
        if (!grasp.Results.SelectMany(r => r).Any(r => r.WasTargetKilled))
            return;
        await Cmd.Wait(0.1f);
        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NStarryImpactVfx.Create(NCombatRoom.Instance.GetCreatureNode(play.Target).GetBottomOfHitbox()));
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade() {
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
        DynamicVars.Heal.UpgradeValueBy(6);
    }

    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Damnatio>();
}