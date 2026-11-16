using Godot;

/// <summary>Simple moving projectile. Damage rules live in its DamagingComponent child.</summary>
public partial class Bullet : Area3D
{
    [Export] public float Speed { get; set; } = 18f;
    [Export] public float Damage { get; set; } = 10f;
    private Vector3 _direction = Vector3.Forward;
    private string _targetGroup = "Enemy";
    private int _damageMode = 0;
    private DamagingComponent _damagingComponent;

    public override void _Ready()
    {
        AddToGroup("Projectile");
        Color projectileColor = _targetGroup == "Core" || _targetGroup == "Player"
            ? new Color(1f, 0.16f, 0.12f)
            : new Color(0.2f, 1f, 0.3f);
        // Visual meshes are authored as child nodes in bullet.tscn.
        var material = new StandardMaterial3D
        {
            AlbedoColor = projectileColor,
            EmissionEnabled = true,
            Emission = projectileColor,
            EmissionEnergyMultiplier = 1.2f,
            Metallic = 0.25f,
            Roughness = 0.35f
        };
        GetNode<MeshInstance3D>("Visual").MaterialOverride = material;
        GetNode<MeshInstance3D>("Nose").MaterialOverride = material;
        DamagingComponent damaging = _damageMode == 1
            ? new PoisonDamagingComponent { Name = "PoisonDamagingComponent", TickDamage = 2.5f, TickCount = 4 }
            : _damageMode == 2
                ? new FreezeDamagingComponent { Name = "FreezeDamagingComponent", SlowMultiplier = 0.2f, FreezeDuration = 2.2f }
                : new DamagingComponent { Name = "DamagingComponent" };
        damaging.Damage = Damage; damaging.OneShot = true;
        damaging.TargetGroups = new Godot.Collections.Array<string> { _targetGroup };
        damaging.CollisionLayer = 0;
        damaging.CollisionMask = 3;
        // Reuse the CollisionShape3D child authored in bullet.tscn.
        var damageArea = GetNode<Node3D>("DamageArea");
        var hitShape = damageArea.GetNode<CollisionShape3D>("CollisionShape3D");
        damageArea.RemoveChild(hitShape);
        damaging.AddChild(hitShape);
        AddChild(damaging);
        damaging.Position = Vector3.Zero;
        damaging.DestroyOwnerOnHit = true;
        _damagingComponent = damaging;
    }

    public void SetDirection(Vector3 direction) => _direction = direction.Normalized();
    public void SetSpeed(float speed) => Speed = speed;
    public void SetDamage(float damage) => Damage = damage;
    public void SetTargetGroup(string group) => _targetGroup = group;
    public void SetDamageMode(int mode) => _damageMode = mode;
    public override void _PhysicsProcess(double delta)
    {
        // Sweep the whole movement segment each physics frame. A fast bullet can
        // otherwise tunnel through a small Crawler between two physics updates.
        Vector3 from = GlobalPosition;
        Vector3 to = from + _direction * Speed * (float)delta;
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        uint targetMask = _targetGroup == "Enemy" ? 2u : 1u;
        var space = GetWorld3D().DirectSpaceState;

        // A small sphere sweep is more forgiving than a zero-width ray and
        // prevents bullets from missing small or slightly vertically offset enemies.
        var hitShape = _damagingComponent?.GetNode<CollisionShape3D>("CollisionShape3D");
        var shapeQuery = new PhysicsShapeQueryParameters3D
        {
            Shape = hitShape?.Shape ?? new SphereShape3D { Radius = 0.24f },
            Transform = new Transform3D(Basis.Identity, (from + to) * 0.5f),
            CollisionMask = targetMask,
            CollideWithAreas = false,
            CollideWithBodies = true
        };
        var hits = space.IntersectShape(shapeQuery, 8);
        foreach (var hit in hits)
        {
            if (hit["collider"].AsGodotObject() is Node3D target &&
                _damagingComponent != null && _damagingComponent.TryApplyDamage(target))
                return;
        }

        query.CollisionMask = targetMask;
        query.CollideWithAreas = false;
        query.CollideWithBodies = true;
        var rayHit = space.IntersectRay(query);
        if (rayHit.Count > 0 && rayHit["collider"].AsGodotObject() is Node3D rayTarget)
        {
            if (_damagingComponent != null && _damagingComponent.TryApplyDamage(rayTarget)) return;
        }

        GlobalPosition = to;
        if (GlobalPosition.Length() > 100) QueueFree();
    }
}
