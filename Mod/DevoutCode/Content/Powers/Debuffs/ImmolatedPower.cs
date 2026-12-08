using Devout.DevoutCode.System.Commands;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Resources.Data.Character;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Platform;
using MegaCrit.Sts2.Core.Runs;

namespace Devout.DevoutCode.Content.Powers.Debuffs;

public class ImmolatedPower : DevoutPower {
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("Applier")];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        ((StringVar) DynamicVars["Applier"]).StringValue = applier == null ? "" : PlatformUtil.GetPlayerName(RunManager.Instance.NetService.Platform, Applier.Player.NetId);
        return Task.CompletedTask;
    }

    public override async Task AfterResourceGained(SpireResource res, int amount, Player gainer, object? info = null) {
        if (CheckResource("penance", res, gainer)) {
            NFireBurstVfx child = NFireBurstVfx.Create(Owner, 0.75f);
            child.Modulate = Colors.Blue.Blend(Colors.BlueViolet.Alpha(0.33)).Blend(Colors.Black.Alpha(0.5));
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(child);
            await GeneralCmd.LoseHP(new ThrowingPlayerChoiceContext(), Owner, (int)(info ?? 1), null, null);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants) {
        if (side == Owner.Side)
            await PowerCmd.Remove(this);
    }
}