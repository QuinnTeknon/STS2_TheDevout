using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Devout.DevoutCode.System.Extensions;

public static class NodeExtensions {
    public struct Transform {
        public (int x, int y) position { get; }
        public int rotation { get; }
        public float scale { get; }
        public int height { get; }
        public Transform((int x, int y) position, int rotation, float scale, int height) {
            this.position = position;
            this.rotation = rotation;
            this.scale = scale;
            this.height = height;
        }
        public override string ToString() => $"({position}, {rotation}, {scale}, {height})";
    }
    
    public static Node2D Define(this Node2D node, Color color, float whiteness = 0, int rotation = 0, Creature? target = null, Vector2 position = default) {
        color.V = (float) (1.0 + whiteness * 14);
        node.Modulate = color;
        node.RotationDegrees += rotation;
        //node.CreateTween().TweenProperty(node, "modulate.v", 1f, 0.25f).From(1.0 + whiteness * 14);
        if (target?.GetCreatureNode() != null)
            node.GlobalPosition = target.GetCreatureNode().VfxSpawnPosition;
        else if (position != default)
            node.GlobalPosition = position;
        return node;
    }
}