
using Godot;

public partial class Room1 : Node2D
{
	private Main _main;
	private InventoryUI _ui;

	public override void _Ready()
	{
		_main = GetTree().Root.GetNodeOrNull<Main>("Main");

		if (_main == null)
		{
			GD.PrintErr("Nem található a Main node!");
			return;
		}

		_ui = _main.GetUI();

		if (_ui == null)
		{
			GD.PrintErr("Nem található az InventoryUI!");
			return;
		}

		var key = GetNodeOrNull<Interactable>("Key");
		var blackboard = GetNodeOrNull<Interactable>("Blackboard");
		var desk = GetNodeOrNull<Interactable>("Desk");
		var door = GetNodeOrNull<Interactable>("Door");

		if (key == null || blackboard == null ||
			desk == null || door == null)
		{
			GD.PrintErr("Hiányzik egy Interactable node a Room1 jelenetből!");
			return;
		}

		if (GameManager.Instance == null)
		{
			GD.PrintErr("A GameManager.Instance null!");
			return;
		}

		if (GameManager.Instance.HasItem("Kulcs"))
			key.Visible = false;

		key.OnClickAction += PickUpKey;
		blackboard.OnClickAction += ExamineBlackboard;
		desk.OnClickAction += ExamineDesk;
		door.OnClickAction += TryOpenDoor;
	}

	private void PickUpKey()
	{
		GameManager.Instance.AddItem("Kulcs");

		var key = GetNodeOrNull<Interactable>("Key");
		if (key != null)
			key.Visible = false;

		_ui.Refresh(GameManager.Instance.Inventory);
		_ui.ShowMessage("Felvettél egy rozsdás kulcsot.");
	}

	private void ExamineBlackboard()
	{
		_ui.ShowMessage("A táblán ez áll: 'A kijárat kulccsal nyílik.'");
	}

	private void ExamineDesk()
	{
		_ui.ShowMessage("Egy kopott tanári asztal. Semmi érdekes.");
	}

	private void TryOpenDoor()
	{
		if (GameManager.Instance.HasItem("Kulcs"))
		{
			GameManager.Instance.RemoveItem("Kulcs");
			_ui.Refresh(GameManager.Instance.Inventory);
			_ui.ShowMessage("Az ajtó kinyílt!");

			_main.GoToRoom("res://Scenes/Room2.tscn");
		}
		else
		{
			_ui.ShowMessage(
				"Az ajtó be van zárva. Kellene valami, amivel ki lehet nyitni..."
			);
		}
	}
}
