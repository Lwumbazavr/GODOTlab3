using Godot;

[GlobalClass]
public partial class HealthComponent : Node
{
    [Export] public float MaxHealth { get; set; } = 100f;
    [Export] public int MetalReward { get; set; } = 5;
    [Export] public bool EndsGameOnDeath { get; set; } = false;
    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    public override void _Ready() => CurrentHealth = MaxHealth;// задание здоровья в началее игры

    public void TakeDamage(float damage)// получение урона 
    {
        if (IsDead || damage <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        if (CurrentHealth <= 0) Die();
    }

    public void Heal(float amount)// воссановление хп
    {
        if (!IsDead) CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + Mathf.Max(0, amount));
    }

    private void Die() // смерть
    {
        if (IsDead) return;
        IsDead = true;
        Node3D owner = GetParent() as Node3D;
        if (EndsGameOnDeath) GameManager.Instance?.EndGame(false);
        else if (owner != null) GameManager.Instance?.OnObjectDestroyed(owner, MetalReward);
        owner?.QueueFree();
    }
}
