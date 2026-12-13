using Godot;
using System;

public partial class GlobalVariables : Node
{
    public static GlobalVariables Instance { get; private set; }

    // Settings

    public float camera3D_sensitivity_horizontal;
    public float camera3D_sensitivity_vertical;
    public float camera3D_sensitivity_zoom;
    public float camera3D_fov;
    public float camera3D_position_x;
    public float camera3D_position_y;

    public float master_volume;
    public float music_volume;
    public float sfx_volume;

    // Misc
    public string current_playlist;
    public NodePath previously_selected_menu;

    public override void _Ready()
    {
        Instance = this;
    }
}
