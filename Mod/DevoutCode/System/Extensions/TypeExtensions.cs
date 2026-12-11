using Godot;

namespace Devout.DevoutCode.System.Extensions;

public static class TypeExtensions {
    public const string Title = "title";
    public const string Description = "description";
    public const string SmartDescription = "smartDescription";
    
    public static string GetName(this Type type) => type.ToString().Split(".").Last();
    public static string GetLocKey(this Type type, string key, bool modded = true) => ((modded ? $"{MainFile.ModId}-" : "") + type.GetName().ToSnakeCase()).ToUpper() + "." + key;
}