using Godot;


[GlobalClass]
public partial class PoisonDamagingComponent : DamagingComponent
{
    [Export] public float TickDamage { get; set; } = 3f;//урон за тик
    [Export] public int TickCount { get; set; } = 4;// количество тиков
    [Export] public float TickInterval { get; set; } = 0.6f;// время тика

    public override void ApplyDamage(Node3D target)// функция применения урона
    {
        base.ApplyDamage(target);
        var timer = new Timer { WaitTime = TickInterval, OneShot = false };
        target.AddChild(timer);
        int remaining = TickCount;
        timer.Timeout += () =>
        {
            if (!GodotObject.IsInstanceValid(target)) { timer.QueueFree(); return; }
            var health = target.GetNodeOrNull<HealthComponent>("HealthComponent");
            if (health == null || health.IsDead || remaining <= 0) { timer.QueueFree(); return; }
            health.TakeDamage(TickDamage);
            remaining--;
            if (remaining <= 0) timer.QueueFree();
        };
        timer.Start();
    }
}
