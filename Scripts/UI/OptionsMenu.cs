using Godot;
using System;

public partial class OptionsMenu : Control
{
	[Export] Control pause_menu;

	private void _on_back_pressed()
	{
		pause_menu.Visible = !pause_menu.Visible;

		Visible = false;
	}
}
