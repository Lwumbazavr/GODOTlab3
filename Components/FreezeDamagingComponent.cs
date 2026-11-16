using Godot;

[GlobalClass]
public partial class FreezeDamagingComponent : DamagingComponent
{
    [Export] public float SlowMultiplier { get; set; } = 0.25f;// мультипликаор замедления
    [Export] public float FreezeDuration { get; set; } = 2.5f;// длительность замедления

    public override void ApplyDamage(Node3D target)// применение мультипликаторов на цель
    {
        base.ApplyDamage(target);
        target.GetNodeOrNull<MoveComponent>("MoveComponent")?.ApplySlow(SlowMultiplier, FreezeDuration);
    }
}
