using Godot;


[GlobalClass]
public partial class DamagingComponent : Area3D
{
    [Export] public float Damage { get; set; } = 10f;
    [Export] public Godot.Collections.Array<string> TargetGroups { get; set; } = new() { "Enemy" };
    [Export] public bool OneShot { get; set; } = true;
    [Export] public bool DestroyOwnerOnHit { get; set; } = false;
    private bool _triggered;

    public override void _Ready() => BodyEntered += OnBodyEntered;

    private void OnBodyEntered(Node3D body) => TryApplyDamage(body);


    public bool TryApplyDamage(Node3D target)
    {
        if (_triggered || !GodotObject.IsInstanceValid(target) || !CanDamage(target)) return false;
        ApplyDamage(target);
        if (OneShot)
        {
            _triggered = true;
            if (DestroyOwnerOnHit) GetParent()?.QueueFree();
            else QueueFree();
        }
        return true;
    }

    protected bool CanDamage(Node3D target)// проверка на налииче врагов в пое зрения
    {
        if (target == GetParent()) return false;
        if (TargetGroups.Count == 0) return true;
        foreach (string group in TargetGroups) if (target.IsInGroup(group)) return true;
        return false;
    }

    public virtual void ApplyDamage(Node3D target)//получение урона
    {
        target.GetNodeOrNull<HealthComponent>("HealthComponent")?.TakeDamage(Damage);
    }
}
