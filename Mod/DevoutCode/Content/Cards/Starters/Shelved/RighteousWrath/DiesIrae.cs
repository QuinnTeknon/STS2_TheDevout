using Devout.DevoutCode.Content.Powers.Debuffs.Simple;
using Devout.DevoutCode.System.Components.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Starters.Shelved.RighteousWrath;

public class DiesIrae() : DevoutCard(0, CardType.Attack, CardRarity.Ancient, TargetType.AllEnemies, (2, 0)) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(2, ValueProp.Move), new HitCountVar(4), new ImmolateVar(7)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ImmolatedPower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Retain];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) { }

    protected override void OnUpgrade() {
        DynamicVars.HitCount.UpgradeValueBy(1);
        DynamicVars["Immolated"].UpgradeValueBy(3);
    }
}