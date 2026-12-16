using Devout.DevoutCode.System.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.Content.Enchantments.Simple.Soulflames;

public class Soulflame : DevoutEnchantment {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new HpLossVar(3)];
    
    private bool Blocked(Player? player) => false;
    public override bool CanEnchant(CardModel card) => true;

    protected override void OnEnchant() {
        Card.AddKeyword(CardKeyword.Ethereal);
        if (!Card.CanonicalKeywords.Contains(CardKeyword.Unplayable))
            Card.EnergyCost.UpgradeBy(-DynamicVars.Energy.IntValue);
    }

    public override async Task OnPlay(PlayerChoiceContext context, CardPlay? play) => await Scorch(context, play);
    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy) {
        if (card == Card && Card.HasTurnEndInHandEffect && oldPileType == PileType.Play)
            await Scorch(new ThrowingPlayerChoiceContext(), null);
    }

    public async Task Scorch(PlayerChoiceContext context, CardPlay? play) {
        if (!Blocked(Card.Owner))
            await GeneralCmd.LoseHP(context, Card.Owner.Creature, DynamicVars.HpLoss.IntValue, Card, play);
    }
}