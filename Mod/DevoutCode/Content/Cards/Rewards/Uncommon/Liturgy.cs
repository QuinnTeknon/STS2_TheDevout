using Devout.DevoutCode.Content.Enchantments.Simple.Soulflames;
using Devout.DevoutCode.System.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Devout.DevoutCode.Content.Cards.Rewards.Uncommon;

public class Liturgy() : DevoutCard(X, CardType.Skill, CardRarity.Uncommon, TargetType.AnyPlayer) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(8), new RepeatVar(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, ..HoverTipFactory.FromEnchantment<Soulflame>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    private bool active;
    
    protected override void AddExtraArgsToDescription(LocString description) {
        description.Add("IsActive", active);
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType pile, AbstractModel? clonedBy) {
        if (card is Liturgy)
            if (pile == PileType.Play) {
                List<CardModel> cards = (from c in PileType.Draw.GetPile(Owner).Cards orderby c.Rarity, c.Id select c).ToList();
                List<CardModel> list = (await CardSelectCmd.FromSimpleGrid(new ThrowingPlayerChoiceContext(), cards, Owner, new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, DynamicVars.Cards.IntValue))).ToList();
                foreach (CardModel item in list)
                    EnchantCmd.Enchant(ModelDb.Enchantment<Soulflame>(), card);
                active = true;
                card.BaseReplayCount -= ResolveEnergyXValue() + (IsUpgraded ? card.DynamicVars.Repeat.IntValue : 0);
            } else if (card.Pile.Type == PileType.Play) {
                active = false;
                card.BaseReplayCount += ResolveEnergyXValue() + (IsUpgraded ? card.DynamicVars.Repeat.IntValue : 0);
            }
    }

    public override async Task Play(PlayerChoiceContext context, CardPlay play) {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
        await GeneralCmd.LoseHP(context, Owner.Creature, DynamicVars.HpLoss.BaseValue, this, play);
    }
}