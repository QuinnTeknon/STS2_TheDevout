using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Extensions;
using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Devout.DevoutCode.System.Resources.Card;

public partial class NResourceCost : NResourceUI<SpireResourceCost> {
	public static (int x, int y) position = (-198, -260);
	public static float scale = 0.5f;
	
	
	public new NCard? Entity => (NCard) GetParent().GetParent();

	public new SpireResourceCost? Resource => Entity?.Model is BlankCard card ? card.resources.Where(res => res.Name == Title).FirstOrDefault() : null;
	
	protected override int Amount => Resource?.Get() ?? 0;
	public override bool Active => Entity?.Model is BlankCard && (Resource != null && Resource.Canonical != 0);
	public override CharacterModel? Character => Entity?.Model?.Owner.Character ?? null;

	protected override float _lerpTime => 0;

	protected override string Text => Amount.ToString();

	public override void DefineDescendants() {
		base.DefineDescendants();
		_rotationLayers.QueueFree();
	}
}