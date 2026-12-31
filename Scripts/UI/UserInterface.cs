using Godot;
using System;

public partial class UserInterface : Control
{
	[Export] Control paused_ui;

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("pause_menu"))
		{
			paused_ui.Visible = !paused_ui.Visible; // Toggles visibility

			if (paused_ui.Visible == true)
			{
				Input.MouseMode = Input.MouseModeEnum.Visible;
				GetTree().Paused = true;
			} else if (paused_ui.Visible == false)
			{
				Input.MouseMode = Input.MouseModeEnum.Captured;
				GetTree().Paused = false;
			}
		}
    }
}
