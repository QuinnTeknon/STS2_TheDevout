using Devout.DevoutCode.Content.Powers.Flagellance;
using Devout.DevoutCode.System.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.HoverTips;

namespace Devout.DevoutCode.System.Resources.Data.Character;

public partial class NResourceCounter : NResourceUI<SpireResource> {
	public static (int x, int y) position = (0, 0);
	public static float scale = 1f;
	
	protected override int Amount => Resource?.Amount ?? 0;
	public new Player? Entity => Resource.Owner;
	public override bool Active => Entity?.Creature.HasPower<FlagellantPower>() ?? false;

	public override CharacterModel? Character => Entity?.Character ?? null;
	
	public LocString _locString;
	private HoverTip _hoverTip;

	protected override float _lerpTime => 1;
	protected override bool OverrideTheme => false;

	public override void _Ready() {
		base._Ready();
		(LocString, LocString) locStrings = getLocString(Resource.getName());
		_locString = locStrings.Item1;
		_hoverTip = new HoverTip(locStrings.Item2, locStrings.Item1);
		Connect(Control.SignalName.MouseEntered, Callable.From(OnHovered));
		Connect(Control.SignalName.MouseExited, Callable.From(OnUnhovered));
	}

	public override void _Process(double delta) {
		base._Process(delta);
		if (Visible) {
			int num = Resource.Amount;
			for (int i = 0; i < _rotationLayers.GetChildCount(); i++) {
				Control star = _rotationLayers.GetChild<Control>(i);
				star.RotationDegrees += (float) delta * num * (i + 1) * 5f;
				star.Modulate = star.Modulate.Alpha(num * 0.2f);
			}
		}
	}

	private void OnHovered() => NHoverTipSet.CreateAndShow(this, _hoverTip)?.SetGlobalPosition(GlobalPosition + new Vector2(-34f, -300f));
	private void OnUnhovered() => NHoverTipSet.Remove(this);

	public static (LocString, LocString) getLocString(string name) {
		string count = $"{name.ToUpper()}_COUNT";
		LocString locString = new LocString("static_hover_tips", $"{count}.description");
		locString.Add($"{name.Capitalize()}Icon", $"[img]res://Devout/images/packed/sprite_fonts/{name}_icon.png[/img]");
		LocString hovString = new LocString("static_hover_tips", $"{count}.title");
		//MainFile.Logger.Info($"{count}: '{locString.GetFormattedText()}'\n{locString.Variables}");
		return (locString, hovString);
	}
}