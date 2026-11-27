using Godot;

public partial class Room2 : Node2D
{
	private Main _main;
	private InventoryUI _ui;

	public override void _Ready()
	{
		var main = GetTree().Root.GetNode<Main>("Main");
		_ui = main.GetUI();

		GetNode<Interactable>("Locker").OnClickAction += ExamineLocker;
		GetNode<Interactable>("Plant").OnClickAction += ExaminePlant;
		GetNode<Interactable>("Exit").OnClickAction += UseExit;
		GetNode<Interactable>("BackDoor").OnClickAction += GoBack;
	}

	private void ExamineLocker()
	{
		_ui.ShowMessage("Egy fémes szekrény. Üres, valaki már kiürítette.");
	}

	private void ExaminePlant()
	{
		_ui.ShowMessage("Egy műanyag pálma. Legalább nem kell locsolni.");
	}

	private void UseExit()
	{
		_ui.ShowMessage("Gratulálok! Sikerült kijutni az épületből! 🎉");
	}

	private void GoBack()
	{
		_main.GoToRoom("res://Scenes/Room1.tscn");
	}
}
