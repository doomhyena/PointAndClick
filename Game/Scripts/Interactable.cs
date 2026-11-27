using Godot;
using System;

public partial class Interactable : Area2D

{
	public Action OnClickAction;

	public override void _Ready()
	{
		InputPickable = true;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed)
		{
			var mousePos = GetGlobalMousePosition();
			var localPos = ToLocal(mousePos);
			
			foreach (var child in GetChildren())
			{
				if (child is CollisionShape2D col && col.Shape is RectangleShape2D rect)
				{
					var half = rect.Size / 2;
					if (localPos.X >= -half.X && localPos.X <= half.X &&
						localPos.Y >= -half.Y && localPos.Y <= half.Y)
					{
						OnClickAction?.Invoke();
						return;
					}
				}
			}
		}
	}

	public override void _MouseEnter()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.PointingHand);
	}

	public override void _MouseExit()
	{
		Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
	}
}
