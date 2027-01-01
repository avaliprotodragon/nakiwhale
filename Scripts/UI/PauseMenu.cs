using Godot;
using System;

public partial class PauseMenu : Control
{
	[Export] Control options_menu;

	private void _on_options_pressed()
	{
		options_menu.Visible = !options_menu.Visible;

		Visible = false;
	}
}
