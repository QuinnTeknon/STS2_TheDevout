using BaseLib.Patches.Content;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;

namespace Devout.DevoutCode.System.Extensions.Enumerations;

public static class UnplayabilityExtensions {
    [CustomEnum]
    public static UnplayableReason HasNoResource;
    [CustomEnum]
    public static UnplayableReason ResourceCostTooHigh;
    
    public static Color GetCostColor(CardCostColor costColor, Color defaultColor) {
        return costColor switch {
            CardCostColor.Unmodified => defaultColor, 
            CardCostColor.Increased => StsColors.energyBlue, 
            CardCostColor.Decreased => StsColors.green, 
            CardCostColor.InsufficientResources => StsColors.red, 
            _ => throw new ArgumentOutOfRangeException(nameof(costColor), costColor, null), 
        };
    }
}