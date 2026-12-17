using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Devout.DevoutCode.System.Extensions;

public static class TypeExtensions {
    public const string Title = "title";
    public const string Description = "description";
    public const string SmartDescription = "smartDescription";
    public const string EventDescription = "eventDescription";
    public const string Flavour = "flavor";
    public const string Lookalike = "lookalike";
    
    public static string GetName(this Type type) => type.ToString().Split(".").Last();
    public static string GetLocKey(this Type type, string key, bool modded = true) => ((modded ? $"{MainFile.ModId}-" : "") + type.GetName().ToSnakeCase()).ToUpper() + "." + key;

    public static LocString? GetLocString<T>(this Type type, string key, bool modded = true, AbstractModel? relocalisedFor = null) where T : AbstractModel {
        string title = type.GetLocKey(key, modded).Split(".").First() + (relocalisedFor != null ? $".replacement.{relocalisedFor.GetType().GetName().ToLower()}" : "") + "." + key;
        return LocString.GetIfExists($"{(relocalisedFor != null ? ":" : "")}{typeof(T).GetName().TrimSuffix("Model").ToLower()}s", title);
    }
}