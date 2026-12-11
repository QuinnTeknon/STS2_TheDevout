using BaseLib.Abstracts;
using BaseLib.Utils;
using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Devout.DevoutCode.Content.Powers.Flagellance;
using Devout.DevoutCode.System.Components.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.LastRites;

[Pool(typeof(TokenCardPool))]
public class LastRites() : DevoutCard(0, CardType.Skill, CardRarity.Basic, TargetType.AnyEnemy, (2, 0)), ITranscendenceCard {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CharmVar(2), new LifestealVar(3)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<CharmedPower>(), HoverTipFactory.FromPower<LifestealPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) { }

    protected override void OnUpgrade() {
        DynamicVars["Charmed"].UpgradeValueBy(1);
        DynamicVars["Lifesteal"].UpgradeValueBy(1);
    }
    
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<ComplineToll>();
}