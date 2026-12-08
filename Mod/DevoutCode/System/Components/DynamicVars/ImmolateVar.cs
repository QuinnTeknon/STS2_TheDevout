using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devout.DevoutCode.System.Components.DynamicVars;

public class ImmolateVar : DynamicVar {
    public const string Key = "Immolated";
    public ImmolateVar(int value = 0) : base(Key, value) { }
}