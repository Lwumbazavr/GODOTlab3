using Godot;


[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] public float Speed { get; set; } = 5f;
    [Export] public float StopRadius { get; set; } = 0.8f;
    private CharacterBody3D _body;
    private Node3D _target;
    private double _slowTime;
    private float _slowMultiplier = 1f;
    private bool _manualControl;
    private Vector3 _manualDirection;

    public override void _Ready() => _body = GetParent() as CharacterBody3D;
    public void SetTarget(Node3D target) { _target = target; _manualControl = false; }
    public void SetManualDirection(Vector3 direction) { _manualDirection = direction.Normalized(); _manualControl = true; }

    public void ApplySlow(float multiplier, float seconds)//применение модификатора от фриз бшни
    {
        _slowMultiplier = Mathf.Clamp(multiplier, 0.05f, 1f);
        _slowTime = System.Math.Max(_slowTime, seconds);
    }

    public override void _PhysicsProcess(double delta)// просчет движения с учетом модификаторов от фриз башни 
    {
        if (_body == null) return;
        if (_slowTime > 0) _slowTime -= delta; else _slowMultiplier = 1f;
        if (_manualControl)
        {
            _body.Velocity = _manualDirection * Speed * _slowMultiplier;
            _body.MoveAndSlide();
            return;
        }
        if (_target == null || !GodotObject.IsInstanceValid(_target)) return;
        Vector3 offset = _target.GlobalPosition - _body.GlobalPosition;
        offset.Y = 0;
        if (offset.Length() <= StopRadius) { _body.Velocity = Vector3.Zero; _body.MoveAndSlide(); return; }
        Vector3 direction = offset.Normalized();
        _body.Velocity = direction * Speed * _slowMultiplier;
        _body.MoveAndSlide();
    }
}
