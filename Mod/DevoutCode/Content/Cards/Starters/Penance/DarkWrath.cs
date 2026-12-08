using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Powers.Debuffs;
using Devout.DevoutCode.System.Commands;
using Devout.DevoutCode.System.Components.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Devout.DevoutCode.Content.Cards.Starters.Penance;

public class DarkWrath() : DevoutCard(1, CardType.Attack, CardRarity.Basic, TargetType.Self, (0, 2)), ITranscendenceCard {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(1, ValueProp.Move), new HitCountVar(2), new ImmolateVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ImmolatedPower>()];

    public override async Task Play(PlayerChoiceContext context, CardPlay play) { }

    protected override void OnUpgrade() {
        DynamicVars.HitCount.UpgradeValueBy(1);
        DynamicVars["Immolated"].UpgradeValueBy(1);
    }
    
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<DiesIrae>();
}