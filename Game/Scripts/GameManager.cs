using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public List<string> Inventory { get; private set; } = new();

    public override void _Ready()
    {
        Instance = this;
    }

    public void AddItem(string item)
    {
        if (!Inventory.Contains(item))
        {
            Inventory.Add(item);
            GD.Print($"Felvéve: {item}");
        }
    }

    public bool HasItem(string item) => Inventory.Contains(item);

    public void RemoveItem(string item) => Inventory.Remove(item);
}
