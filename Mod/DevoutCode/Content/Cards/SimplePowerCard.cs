using BaseLib.Abstracts;
using Devout.DevoutCode.System.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.Content.Cards;

public abstract class SimplePowerCard<P>((int basic, int upgrade) amounts, CardRarity rarity, (int basic, int upgrade) costs, ((int basic, int upgrade) piety, (int basic, int upgrade) penance) flagellant = default) : PowerCard<P>(amounts, rarity, costs, flagellant) where P : PowerModel {
    public override List<(string, string)> Localization => LocManager.Instance.Language switch { _ => new CardLoc(Title, $"Gain {{Power:diff()}} [gold]{LocString.GetIfExists("powers", typeof(P).GetLocKey(TypeExtensions.Title, false))?.GetFormattedText()}[/gold].") };
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, HoverTipFactory.FromPower<P>()];
}