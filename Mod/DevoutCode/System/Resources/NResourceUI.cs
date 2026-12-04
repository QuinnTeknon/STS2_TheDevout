using System.Diagnostics.Metrics;
using Devout.DevoutCode.System.Extensions;
using Devout.DevoutCode.System.Resources.Card;
using Devout.DevoutCode.System.Resources.Character;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Devout.DevoutCode.System.Resources;

public partial class NResourceUI<T> : Control {
	
	protected static readonly StringName _v = "v";
	protected static readonly StringName _s = "s";

	protected static readonly string _gainVfxPath = SceneHelper.GetScenePath("vfx/star_gain_vfx");

	protected T? Resource;
	protected virtual int Amount => 0;
	
	public Vector2 _position;
	public int _rotation;
	public int _zIndex;
	public float _scale = 1;
	public float _textScale = 1;

	public MarginContainer? _container;
	public Control? _rotationLayers;
	public RichTextLabel? _label;
	public Control? _icon;
	
	protected ShaderMaterial? _hsv => (ShaderMaterial?) _icon?.Material;
	protected virtual float _lerpTime => 0;
	protected Tween? _hsvTween;
	protected Tween? _squeezeTween;

	protected int _displayCount;
	protected float _lerpCount;
	protected float _velocity;

	protected bool _isListeningToCombatState;
	protected virtual bool OverrideTheme => true;
	protected bool _themeOverridden;

	protected string Title;

	private Color DefaultText;
	private Color DefaultOutline;
	protected Color GetTextColour() => DefaultText;
	protected Color GetTextOutline() => DefaultOutline;
	
	public AbstractModel? Entity => null;
	public virtual CharacterModel? Character => null;
	public virtual bool Active => false;
	public virtual IEnumerable<Object> Descendants => [_label, _icon, _rotationLayers, _hsv];

	protected virtual string Text => Mathf.RoundToInt(_lerpCount).ToString();
	
	public virtual void DefineDescendants() {
		_rotationLayers = GetNode<Control>("Visual/Icon/RotationLayers");
		_label = GetNode<RichTextLabel>("Visual/Count/Label");
		_icon = GetNode<Control>("Visual/Icon");
		//MainFile.Logger.Info($"Descendants are {String.Join(", ", Descendants)}.");
	}
	
	public override void _Ready() {
		SetPosition(new Vector2(64, 1145) + _position);
		DefineDescendants();
		_icon.ZIndex = _zIndex;
		_icon.Scale = Vector2.One * _scale;
		_icon.Rotation = Single.DegreesToRadians(_rotation);
		_label.Scale = Vector2.One * _textScale;
		//MainFile.Logger.Info($"Name is '{GetName()}' | Parent: {GetParent().GetType().Name} {(((Control) GetParent()).Visible ? "⛊" : "⛉")}: {((Control) GetParent()).GlobalPosition} | Descendants: {FindChildren("*", owned: false).Select(child => $"{child.GetType().Name} {(((Control) child).Visible ? "⛊" : "⛉")}: {((Control) child).GlobalPosition}").ToArray().Join()}");
	}

	public override void _Process(double delta) {
		Visible = Active;
		if (Visible) {
			if (!_themeOverridden) {
				DefaultText = _label?.GetThemeColor(ThemeConstants.RichTextLabel.DefaultColor) ?? Colors.White;
				DefaultOutline = _label?.GetThemeColor(ThemeConstants.RichTextLabel.FontOutlineColor) ?? Colors.Black;
				if (OverrideTheme) {
					_label.AddThemeColorOverride(ThemeConstants.RichTextLabel.DefaultColor, GetTextColour());
					_label.AddThemeColorOverride(ThemeConstants.RichTextLabel.FontOutlineColor, GetTextOutline());
				}
				_themeOverridden = true;
			}
			_lerpCount = MathHelper.SmoothDamp(_lerpCount, Amount, ref _velocity, 0.1f, (float) delta);
			SetResourceText();
		}
	}

	protected void OnResourceChanged(int before, int after) {
		UpdateResourceCount(before, after);
	}

	protected void UpdateResourceCount(int before, int after) {
		if (Math.Sign(before - after) != 0) {
			_hsvTween?.Kill();
			_squeezeTween?.Kill();
			_squeezeTween = CreateTween();
			_squeezeTween.TweenMethod(Callable.From<Vector2>(UpdateSqueeze), new Vector2(1.2f, 0.8f), Vector2.One, _lerpTime);
			if (after < before) {
				_hsv.SetShaderParameter(_v, 1f);
				_lerpCount = after;
				SetResourceText();
			} else if (after > before) {
				_hsvTween = CreateTween();
				_hsvTween.TweenMethod(Callable.From<float>(UpdateShaderV), 2f, 1f, _lerpTime * 0.2);
				Node2D node = PreloadManager.Cache.GetAsset<PackedScene>(_gainVfxPath).Instantiate<Node2D>();
				this.AddChildSafely(node);
				this.MoveChildSafely(node, 0);
				node.Position = Size / 2f;
			}
		}
	}

	protected void SetResourceText() {
		if (Text.IsValidInt()) {
			int value = Text.ToInt();
			if (_displayCount != value) {
				_displayCount = value;
				_label.Text = $"[center]{value}[/center]";
				if (value == 0) {
					_hsv.SetShaderParameter(_s, 0.5f);
					_hsv.SetShaderParameter(_v, 0.85f);
				} else {
					_hsv.SetShaderParameter(_s, 1f);
					_hsv.SetShaderParameter(_v, 1f);
				}
			}
		} else {
			_label.Text = $"[center]{Text}[/center]";
		}
	}

	protected void UpdateSqueeze(Vector2 value) {
		_label.Scale = value;
	}
	protected void UpdateShaderV(float value) {
		_hsv.SetShaderParameter(_v, value);
	}

	public static T CreateUI<T, R>(R? resource, string name, NodeExtensions.Transform transform, float textSize, NCard? card = null) where T : NResourceUI<R>, new() where R: class {
		(int x, int y) pos = ((int, int)) AccessTools.Field(typeof(T), "position").GetValue(resource);
		float scale = (float) AccessTools.Field(typeof(T), "scale").GetValue(resource);
		T counter = new T {
			Name = $"{name.Capitalize()}Counter",
			MouseFilter = MouseFilterEnum.Ignore,
			Title = name,
			_position = new(transform.position.x + pos.x, transform.position.y + pos.y),
			_rotation = transform.rotation,
			_zIndex = transform.height,
			_scale = transform.scale * scale,
			_textScale = textSize,
			Resource = resource
		};
		counter.SetAnchorsPreset(LayoutPreset.BottomRight);
		if (resource != null)
			AccessTools.Field(typeof(R), "Counter").SetValue(resource, counter);
            
		var visualScene = ResourceLoader.Load<PackedScene>($"res://Devout/scenes/ui/combat/resources/{name}.tscn");
		if (visualScene != null) {
			var visual = visualScene.Instantiate<Control>();
			visual.Name = "Visual";
			visual.MouseFilter = MouseFilterEnum.Ignore;
			counter.AddChild(visual);
		}
		
		if (card != null) {
			var container = card.GetChild(0)!;
			container.AddChild(counter);
			container.MoveChild(counter, container.GetNode("%EnergyIcon").GetIndex() - 1);
			counter._label.AddThemeFontOverride(ThemeConstants.RichTextLabel.NormalFont, ResourceLoader.Load<Font>("res://themes/kreon_bold_shared.tres"));
			counter._label.AddThemeConstantOverride(ThemeConstants.Label.OutlineSize, 18);
		}
		
		return counter;
	}
}