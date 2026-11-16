using Godot;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export] public string TargetGroup { get; set; } = "Enemy";
    [Export] public ShootComponent ShootComponent { get; set; }
    [Export] public MoveComponent MoveComponent { get; set; }
    [Export] public float DetectionRange { get; set; } = 40f;

    public override void _Ready()
    {

        ShootComponent ??= GetParent()?.GetNodeOrNull<ShootComponent>("ShootComponent");
        MoveComponent ??= GetParent()?.GetNodeOrNull<MoveComponent>("MoveComponent");
        var shape = GetNodeOrNull<CollisionShape3D>("CollisionShape3D")?.Shape;
        if (shape is SphereShape3D sphere && sphere.Radius > 0)
            DetectionRange = sphere.Radius;
    }

    public override void _Process(double delta)//проверка на наличие таргетов и из зачемание
    {
        Node3D closest = null;
        float bestDistanceSquared = DetectionRange * DetectionRange;

        foreach (Node candidateNode in GetTree().GetNodesInGroup(TargetGroup))
        {
            if (candidateNode is not Node3D candidate || candidate == GetParent())
                continue;
            if (!GodotObject.IsInstanceValid(candidate) || candidate.IsQueuedForDeletion())
                continue;

            float distanceSquared = GlobalPosition.DistanceSquaredTo(candidate.GlobalPosition);
            if (distanceSquared < bestDistanceSquared)
            {
                bestDistanceSquared = distanceSquared;
                closest = candidate;
            }
        }

        ShootComponent?.SetTarget(closest);
        MoveComponent?.SetTarget(closest);
    }
}
