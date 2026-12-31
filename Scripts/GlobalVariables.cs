using Godot;
using System;

public partial class GlobalVariables : Node
{
    public float master_volume;
    public float music_volume;
    public float sfx_volume;

    // Misc
    public string current_playlist;
    public NodePath previously_selected_menu;


    public float time_of_day;


    public static GlobalVariables Instance { get; private set; }
    public override void _Ready()
    {
        Instance = this;
    }
}
