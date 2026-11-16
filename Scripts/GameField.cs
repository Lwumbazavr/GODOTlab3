using Godot;

public partial class GameField : Node3D
{
    [Export] public PackedScene PlayerScene { get; set; }
    [Export] public PackedScene CoreScene { get; set; }
    [Export] public PackedScene BasicTowerScene { get; set; }
    [Export] public PackedScene PoisonTowerScene { get; set; }
    [Export] public PackedScene FreezeTowerScene { get; set; }
    [Export] public PackedScene EnemyTurretScene { get; set; }
    [Export] public PackedScene CrawlerScene { get; set; }
    [Export] public float EnemySpawnInterval { get; set; } = 7f;
    [Export] public int TowerOneCost { get; set; } = 35;
    [Export] public int TowerTwoCost { get; set; } = 55;
    [Export] public int TowerThreeCost { get; set; } = 70;

    private Node3D _core;
    private double _spawnTimer;
    private int _spawnIndex;

    public override void _Ready()// ui
    {
        AddChild(new GameManager { Name = "GameManager" });
        CreateArena();
        _core = AddScene(CoreScene, new Vector3(0, 0.9f, 0));
        Camera3D camera = CreateCamera();
        PlayerController player = AddScene(PlayerScene, new Vector3(0, 0.9f, 8)) as PlayerController;
        player?.Configure(camera, this);
        AddScene(BasicTowerScene, new Vector3(-7, 0.8f, -5));
        AddScene(PoisonTowerScene, new Vector3(7, 0.8f, 5));
        AddScene(EnemyTurretScene, new Vector3(-15, 0.7f, -14));
        AddScene(EnemyTurretScene, new Vector3(15, 0.7f, -14));
        AddScene(CrawlerScene, new Vector3(14, 0.85f, 14));
        GameManager.Instance?.ShowMessage("Защити синее ядро! WASD — движение | ЛКМ — огонь | 1/2/3 — построить башню.");
    }

    public override void _Process(double delta)
    {
        if (GameManager.Instance?.IsGameOver == true) return;
        _spawnTimer += delta;
        if (_spawnTimer < EnemySpawnInterval) return;
        _spawnTimer = 0;
        _spawnIndex++;
        float x = _spawnIndex % 2 == 0 ? -16 : 16;
        AddScene(EnemyTurretScene, new Vector3(x, 0.7f, -17 + (_spawnIndex % 3) * 3));
        AddScene(CrawlerScene, new Vector3(-x, 0.85f, 17 - (_spawnIndex % 4) * 5));
    }

    private Node3D AddScene(PackedScene scene, Vector3 position)// добавление сцен врагов/ башен
    {
        if (scene == null) { GD.PushError("Не назначена PackedScene в GameField Inspector."); return null; }
        Node3D instance = scene.Instantiate<Node3D>();
        AddChild(instance);
        instance.Position = position;
        return instance;
    }

    private void CreateArena()//спавн арен
    {
        AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-55, -30, 0), LightEnergy = 1.2f });
    }

    private Camera3D CreateCamera()//создание камеры
    {
        var camera = new Camera3D { Name = "Camera3D", Projection = Camera3D.ProjectionType.Orthogonal, Size = 34, Position = new Vector3(0, 30, 0), RotationDegrees = new Vector3(-90, 0, 0), Current = true };
        AddChild(camera);
        return camera;
    }

    public bool TryBuildTower(Vector3 position, int type)// установка башни
    {
        int cost = type == 1 ? TowerOneCost : type == 2 ? TowerTwoCost : TowerThreeCost;
        if (GameManager.Instance?.TrySpendMetal(cost) != true) return false;
        PackedScene scene = type == 1 ? BasicTowerScene : type == 2 ? PoisonTowerScene : FreezeTowerScene;
        position.Y = 0.8f;
        AddScene(scene, position);
        GameManager.Instance?.ShowMessage("Башня установлена.");
        return true;
    }
}
