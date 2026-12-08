using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Devout.DevoutCode.System.Components.DynamicVars;

public class CharmVar : DynamicVar {
    public const string Key = "Charmed";
    public CharmVar(int value = 0) : base(Key, value) { }
}