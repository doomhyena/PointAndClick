using Godot;

public partial class Main : Node2D
{
    private InventoryUI _ui;

    public override void _Ready()
    {
        _ui = GetNode<InventoryUI>("InventoryUI");
        GD.Print("Main _Ready, _ui = " + (_ui == null ? "NULL!" : "OK"));
    }

    public void GoToRoom(string scenePath)
    {
        var current = GetNodeOrNull("CurrentRoom");
        current?.QueueFree();

        var scene = ResourceLoader.Load<PackedScene>(scenePath);
        var room = scene.Instantiate();
        room.Name = "CurrentRoom";
        AddChild(room);
        MoveChild(room, 0);
    }

    public InventoryUI GetUI()
    {
        GD.Print("GetUI called, _ui = " + (_ui == null ? "NULL!" : "OK"));
        return _ui;
    }
}