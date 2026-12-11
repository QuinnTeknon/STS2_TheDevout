using BaseLib.Abstracts;
using Devout.DevoutCode.Content.Powers;
using Devout.DevoutCode.System.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.Content.Cards;

public abstract class PowerCard<P>((int basic, int upgrade) amounts, CardRarity rarity, (int basic, int upgrade) costs, ((int basic, int upgrade) piety, (int basic, int upgrade) penance) flagellant = default) : DevoutCard(costs.basic, CardType.Power, rarity, TargetType.Self, (flagellant.piety.basic, flagellant.penance.basic)) where P : PowerModel {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new("Power", amounts.basic)];
    public override List<(string, string)> Localization => LocManager.Instance.Language switch { _ => new CardLoc(LocString.GetIfExists("powers", typeof(P).GetLocKey(TypeExtensions.Title))?.GetFormattedText() ?? "",
                                                                                                                LocString.GetIfExists("powers", typeof(P).GetLocKey(TypeExtensions.Description))?.GetFormattedText() ?? "") 
    };

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<P>(context, Owner.Creature, DynamicVars["Power"].BaseValue, Owner.Creature, this);
    }
    
    protected override void OnUpgrade() {
        DynamicVars["Power"].UpgradeValueBy(amounts.upgrade);
        if (costs.upgrade != 0)
            EnergyCost.UpgradeBy(costs.upgrade);
        if (flagellant.piety.upgrade != 0)
            Piety?.UpgradeCostBy(flagellant.piety.upgrade);
        if (flagellant.penance.upgrade != 0)
            Penance?.UpgradeCostBy(flagellant.penance.upgrade);
    }
}