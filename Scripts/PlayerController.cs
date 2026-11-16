using Godot;

public partial class PlayerController : CharacterBody3D
{
    [Export] public float Speed { get; set; } = 8f;
    [Export] public float FireInterval { get; set; } = 0.25f;
    [Export] public float TowerSpawnDistance { get; set; } = 3.2f;
    private Camera3D _camera;
    private GameField _field;
    private MoveComponent _moveComponent;
    private ShootComponent _shootComponent;
    private double _fireCooldown;
    private Vector3 _aimPoint;
    private bool _key1WasDown, _key2WasDown, _key3WasDown;
    private int _deploymentIndex;

    public void Configure(Camera3D camera, GameField field)
    {
        _camera = camera;
        _field = field;
        _moveComponent = GetNodeOrNull<MoveComponent>("MoveComponent");
        _shootComponent = GetNodeOrNull<ShootComponent>("ShootComponent");
    }

    public override void _Ready() => AddToGroup("Player");

    public override void _PhysicsProcess(double delta)//Передвиение
    {
        if (GameManager.Instance?.IsGameOver == true) return;
        float x = (Input.IsKeyPressed(Key.D) ? 1 : 0) - (Input.IsKeyPressed(Key.A) ? 1 : 0);
        float z = (Input.IsKeyPressed(Key.S) ? 1 : 0) - (Input.IsKeyPressed(Key.W) ? 1 : 0);
        Vector3 move = new Vector3(x, 0, z).Normalized();
        if (_moveComponent != null) _moveComponent.SetManualDirection(move);
        else { Velocity = move * Speed; MoveAndSlide(); }
        UpdateAim();
        if (Input.IsMouseButtonPressed(MouseButton.Left)) Shoot(delta); else _fireCooldown = 0;
        bool k1 = Input.IsKeyPressed(Key.Key1), k2 = Input.IsKeyPressed(Key.Key2), k3 = Input.IsKeyPressed(Key.Key3);
        if (k1 && !_key1WasDown) TrySpawnTower(1);
        if (k2 && !_key2WasDown) TrySpawnTower(2);
        if (k3 && !_key3WasDown) TrySpawnTower(3);
        _key1WasDown = k1; _key2WasDown = k2; _key3WasDown = k3;
    }

    private void UpdateAim()// башни среляют по ближайшим врагам
    {
        if (_camera == null) return;
        Vector2 mouse = GetViewport().GetMousePosition();
        Vector3 origin = _camera.ProjectRayOrigin(mouse), direction = _camera.ProjectRayNormal(mouse);
        if (Mathf.Abs(direction.Y) > 0.0001f) { float distance = -origin.Y / direction.Y; if (distance > 0) _aimPoint = origin + direction * distance; }
        Vector3 look = _aimPoint - GlobalPosition; look.Y = 0;
        if (look.LengthSquared() > 0.01f) LookAt(GlobalPosition + look, Vector3.Up);
    }

    private void Shoot(double delta)// базовая стрельба
    {
        _fireCooldown -= delta;
        if (_fireCooldown > 0 || _shootComponent == null) return;
        Vector3 direction = _aimPoint - GlobalPosition; direction.Y = 0;
        if (direction.LengthSquared() < 0.01f) direction = -GlobalTransform.Basis.Z;
        _shootComponent.Fire(direction.Normalized()); _fireCooldown = FireInterval;
    }

    private void TrySpawnTower(int type) // функция спавна башни 
    {
        if (_field == null) return;
        Vector3 forward = -GlobalTransform.Basis.Z; forward.Y = 0;
        if (forward.LengthSquared() < 0.01f) forward = Vector3.Forward;
        float angle = _deploymentIndex * 0.9f;
        Vector3 side = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
        Vector3 position = GlobalPosition + (forward.Normalized() + side * 0.45f).Normalized() * TowerSpawnDistance;
        if (_field.TryBuildTower(position, type)) _deploymentIndex++;
    }
}
