using Godot;


[GlobalClass]
public partial class ShootComponent : Node3D
{
    [Export] public PackedScene BulletScene { get; set; }
    [Export] public float FireInterval { get; set; } = 0.8f;
    [Export] public float BulletDamage { get; set; } = 10f;
    [Export] public float BulletSpeed { get; set; } = 18f;
    [Export] public float Range { get; set; } = 14f;
    [Export] public string BulletTargetGroup { get; set; } = "Enemy";
    [Export] public int BulletDamageMode { get; set; } = 0;
    private Node3D _target;
    private double _cooldown;
    private bool _canShoot = true;

    public void SetTarget(Node3D target) => _target = target;
    public void SetCanShoot(bool value) => _canShoot = value;

    public override void _Process(double delta)// перервы между выстрелами
    {
        _cooldown -= delta;
        if (!_canShoot || _target == null || !GodotObject.IsInstanceValid(_target)) return;
        Vector3 direction = _target.GlobalPosition - GlobalPosition;
        if (direction.Length() > Range) return;
        direction.Y = 0;
        if (direction.LengthSquared() < 0.001f) return;
        LookAt(GlobalPosition + direction, Vector3.Up);
        if (_cooldown <= 0) { Fire(direction.Normalized()); _cooldown = FireInterval; }
    }

    public void Fire(Vector3 direction)// стрельба через вызов переменных
    {
        if (BulletScene == null) return;
        var bullet = BulletScene.Instantiate<Bullet>();
        bullet.SetDirection(direction);
        bullet.SetDamage(BulletDamage);
        bullet.SetSpeed(BulletSpeed);
        bullet.SetTargetGroup(BulletTargetGroup);
        bullet.SetDamageMode(BulletDamageMode);
        GetTree().CurrentScene.AddChild(bullet);
        bullet.GlobalPosition = GlobalPosition + direction * 0.8f;
    }
}
