using BaseLib.Utils;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Devout.DevoutCode.Content.Powers.Flagellance;
using Devout.DevoutCode.System.Components.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.LastRites;

[Pool(typeof(TokenCardPool))]
public class ComplineToll() : DevoutCard(0, CardType.Skill, CardRarity.Ancient, TargetType.AnyEnemy, (2, 0)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CharmVar(6), new LifestealVar(6), new("Judgement", 24)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CharmedPower>(), HoverTipFactory.FromPower<LifestealPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) { }

    protected override void OnUpgrade() {
        DynamicVars["Charmed"].UpgradeValueBy(3);
        DynamicVars["Lifesteal"].UpgradeValueBy(3);
        DynamicVars["Judgement"].UpgradeValueBy(12);
    }
}