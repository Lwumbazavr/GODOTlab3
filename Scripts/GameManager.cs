using Godot;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }
    [Export] public int StartingMetal { get; set; } = 120;
    public int Metal { get; private set; }
    public bool IsGameOver { get; private set; }
    private Label _statusLabel;
    private Label _metalLabel;

    public override void _EnterTree() => Instance = this;
    public override void _ExitTree() { if (Instance == this) Instance = null; }
    public override void _Ready()
    {
        Metal = StartingMetal;
        var layer = new CanvasLayer(); AddChild(layer);
        _metalLabel = new Label { Position = new Vector2(18, 14), Text = "Металл: " + Metal };
        _metalLabel.AddThemeFontSizeOverride("font_size", 22); layer.AddChild(_metalLabel);
        _statusLabel = new Label { Position = new Vector2(18, 48), Text = "WASD — движение | ЛКМ — огонь | 1/2/3 — построить башню" };
        _statusLabel.AddThemeFontSizeOverride("font_size", 16); layer.AddChild(_statusLabel);
    }
    public bool TrySpendMetal(int amount)// фунция по построке башни через использование металла выает недостаточно металла ели его недостаточно
    {
        if (amount < 0 || Metal < amount) { ShowMessage("Недостаточно металла!"); return false; }
        Metal -= amount; RefreshHud(); return true;
    }
    public void AddMetal(int amount) { Metal += Mathf.Max(0, amount); RefreshHud(); }
    public void OnObjectDestroyed(Node3D obj, int reward)//выдача металла
    {
        if (obj.IsInGroup("Enemy")) AddMetal(reward > 0 ? reward : 0);
    }
    public void ShowMessage(string message) { if (_statusLabel != null) _statusLabel.Text = message; }
    private void RefreshHud() { if (_metalLabel != null) _metalLabel.Text = "Металл: " + Metal; }
    public void EndGame(bool victory)//конец игры
    {
        if (IsGameOver) return;
        IsGameOver = true;
        ShowMessage(victory ? "ПОБЕДА! Ядро защищено." : "ПОРАЖЕНИЕ! Игрок или ядро уничтожены.");
        GetTree().Paused = true;
    }
}
