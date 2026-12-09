using BaseLib.Abstracts;
using BaseLib.Utils;
using Devout.DevoutCode.Content.Cards.Shelved.MercifulGrasp;
using Devout.DevoutCode.Content.Powers.Debuffs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Devout.DevoutCode.Content.Cards.Shelved.WeightOfSin;

[Pool(typeof(TokenCardPool))]
public class WeightOfSin() : DevoutCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy, (2, 0)), ITranscendenceCard {
    protected override IEnumerable<DynamicVar> CanonicalVars => [..MakeCalculatedDamage(10, (_, creature) => creature?.GetPowerAmount<ImmolatedPower>() ?? 0, 2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ImmolatedPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await DamageCmd.Attack(DynamicVars.CalculatedDamage.BaseValue).FromCard(this, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "heavy_attack.mp3").WithHitVfxSpawnedAtBase().Execute(context);
    }

    protected override void OnUpgrade() {
        DynamicVars.CalculatedDamage.UpgradeValueBy(4);
        DynamicVars.ExtraDamage.UpgradeValueBy(1);
    }
    
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Damnatio>();
}