using BaseLib.Abstracts;
using BaseLib.Extensions;
using Devout.DevoutCode.System.Extensions;
using Godot;

namespace Devout.DevoutCode.Content.Enchantments;

public abstract class DevoutEnchantment(string? heading = null) : CustomEnchantmentModel {
    protected override string? CustomIconPath => $"{(heading != null ? $"{heading}/" : "")}{Id.Entry.RemovePrefix().ToLowerInvariant().TrimSuffix("_enchant")}.png".EnchantmentImagePath();
}