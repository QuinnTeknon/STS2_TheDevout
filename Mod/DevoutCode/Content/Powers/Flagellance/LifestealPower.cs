using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Devout.DevoutCode.Content.Powers.Flagellance;

public class LifestealPower : DevoutPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeDeath(Creature creature) {
        if (creature != Owner)
            return;
        if (Applier == null)
            return;
        Flash();
        await CreatureCmd.Heal(Applier, Amount);
        RemoveInternal();
    }

    public override Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants) {
        RemoveInternal();
        return Task.CompletedTask;
    }
}