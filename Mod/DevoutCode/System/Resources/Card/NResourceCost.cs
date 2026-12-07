using Devout.DevoutCode.Content.Cards;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Resources.Character;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Devout.DevoutCode.System.Resources.Card;

public partial class NResourceCost : NResourceUI<SpireResourceCost> {
	public static (int x, int y) position = (-198, -260);
	public static float scale = 0.5f;
	
	
	public new NCard? Entity => (NCard) GetParent().GetParent();

	public new SpireResourceCost? Resource => Entity?.Model is BlankCard card ? card.GetResource(Title) : null;
	
	protected override int Amount => Resource?.Get() ?? 0;
	public override bool Active => Entity?.Model is BlankCard && (Resource != null && Resource.Canonical != 0);
	public override CharacterModel? Character => Entity?.Model?.Owner.Character ?? null;

	protected override float _lerpTime => 0;

	protected override string Text => Amount.ToString();
	
	protected override Color GetTextColour() => GetCostColour() switch {
		CardCostColor.Unmodified => base.GetTextColour(), 
		CardCostColor.Increased => StsColors.energyBlue, 
		CardCostColor.Decreased => StsColors.green, 
		CardCostColor.InsufficientResources => StsColors.red
	};
	protected override Color GetTextOutline() => GetCostColour() switch {
		CardCostColor.Unmodified => base.GetTextOutline(), 
		CardCostColor.Increased => StsColors.energyBlueOutline, 
		CardCostColor.Decreased => StsColors.energyGreenOutline,
		CardCostColor.InsufficientResources => StsColors.unplayableEnergyCostOutline
	};

	protected CardCostColor GetCostColour() {
		CardCostColor colour = CardCostColor.Unmodified;
		SpireResourceCost? res = Resource;
		if (res != null) {
			switch (res.Usable(out UnplayableReason reason)) {
				case true: 
					switch (Math.Sign(res.Get() - res.Canonical)) {
						case -1: colour = CardCostColor.Decreased; break;
						case +1: colour = CardCostColor.Increased; break;
					}; break;
				case false: colour = CardCostColor.InsufficientResources; break;
			}
		}
		return colour;
	}

	public override void DefineDescendants() {
		base.DefineDescendants();
		_rotationLayers.QueueFree();
	}
}