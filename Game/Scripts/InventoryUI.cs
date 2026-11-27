using Godot;
using System.Collections.Generic;

public partial class InventoryUI : CanvasLayer
{
    private HBoxContainer _itemContainer;
    private Label _messageLabel;
    private Timer _messageTimer;

    public override void _Ready()
    {
        _itemContainer = GetNode<HBoxContainer>("Panel/ItemContainer");
        _messageLabel = GetNode<Label>("MessageLabel");
        _messageTimer = GetNode<Timer>("MessageTimer");
        _messageTimer.Timeout += () => _messageLabel.Visible = false;
    }

    public void Refresh(List<string> inventory)
    {
        foreach (Node child in _itemContainer.GetChildren())
            child.QueueFree();

        foreach (string item in inventory)
        {
            var label = new Label();
            label.Text = $"[{item}]";
            label.AddThemeColorOverride("font_color", new Color(1, 0.9f, 0.2f));
            _itemContainer.AddChild(label);
        }
    }

    public void ShowMessage(string message)
    {
        _messageLabel.Text = message;
        _messageLabel.Visible = true;
        _messageTimer.Start(3.0);
    }
}
