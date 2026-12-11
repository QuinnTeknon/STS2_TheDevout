using Devout.DevoutCode.Content.Enchantments.Simple.Soulflames;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Devout.DevoutCode.System.Commands;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Devout.DevoutCode.Content.Cards.Rewards.Common;

public class Inquisition() : DevoutCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy, (0, 2)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<ImmolatedPower>(4),
        new PowerVar<StrengthPower>(1),
        new CardsVar(1)
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, HoverTipFactory.FromCard<Burn>(), HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<ImmolatedPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_gaze");
        VfxCmd.PlayOnCreatureCenter(Owner.Creature, "vfx/vfx_spooky_scream");
        PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars.Strength.IntValue, Owner.Creature, play.Card);
        PowerCmd.Apply<ImmolatedPower>(context, play.Target, DynamicVars["ImmolatedPower"].IntValue, Owner.Creature, play.Card);
        EnchantCmd.CreateEnchantedCards<Burn>(IsUpgraded ? ModelDb.Enchantment<Soulflame>() : null, PileType.Hand, CardPilePosition.Bottom, DynamicVars.Cards.BaseValue, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Strength.UpgradeValueBy(1);
        foreach (IHoverTip tip in HoverTipFactory.FromEnchantment<Soulflame>())
            ExtraHoverTips.AddItem(tip);
    }
}