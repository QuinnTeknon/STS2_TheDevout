using Devout.DevoutCode.System.Resources;
using Devout.DevoutCode.System.Resources.Player;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.Content.Powers.Flagellance;

public class FlagellantPower : DevoutPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public readonly SpireResource piety;
    public readonly SpireResource penance;

    private bool Active(Player? player) => player == Owner.Player && player?.Creature.CombatState?.CurrentSide == CombatSide.Player;
    private bool Blocked(Player? player) => player?.PlayerCombatState?.Hand.Cards.Any(card => card.Rarity is CardRarity.Curse) ?? true;

    public FlagellantPower() {
        piety = new("piety", (new Vector2(0, -64), 180, -1));
        penance = new("penance", (new Vector2(0, 64), -45, -1));
    }

    public override async Task AfterCurrentHpChanged(Creature creature, decimal delta) {
        if (Active(creature.Player)) {
            if (creature.HasPower<LifestealPower>()) {
                await creature.GetPower<LifestealPower>()?.Activate();
            } else if (!Blocked(creature.Player)) {
                switch (Math.Sign(delta)) {
                    case +1: await piety.Gain(Amount, info: delta); break;
                    case -1: await penance.Gain(Amount, info: Math.Abs(delta)); break;
                }
                Flash();
            }
        }
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        piety.SetPlayer(Owner);
        penance.SetPlayer(Owner);
        piety.Set(0);
        penance.Set(0);
        return base.AfterApplied(applier, cardSource);
    }
}