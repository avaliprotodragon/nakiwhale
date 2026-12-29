using Godot;
using System;

public partial class ConfigManager : Node
{
    [Signal] public delegate void config_updateEventHandler();

    public static ConfigManager Instance { get; private set; }

    public const string config_path = "user://settings.cfg";

    public override void _Ready()
    {
        Instance = this;

        instantiate_config_file();
    }

    private void instantiate_config_file()
    {
        ConfigFile config = new ConfigFile();

        Error error = config.Load(config_path);

        if (error == Error.FileNotFound) // Creates config file if none is found
        {
            config.SetValue("Player", "camera_sensitivity_h", 0.4f);
            config.SetValue("Player", "camera_sensitivity_v", 0.35f);
            config.SetValue("Player", "camera_sensitivity_zoom", 0.5f);
            config.SetValue("Player", "camera_zoom_min", 0.5f);
            config.SetValue("Player", "camera_zoom_max", 8f);
            config.SetValue("Player", "camera_fov", 80);
            config.SetValue("Player", "camera_offset_x", 0.469f);
            config.SetValue("Player", "camera_offset_y", 0.457f);

            config.Save(config_path);
        }
        else if (error != Error.Ok) // Sends error if file can't be loaded
        {
            GD.PrintErr($"Failed to load config file: {error}");
        }
    }

    public void save_config(ConfigFile config)
    {
        config.Save(config_path);
        EmitSignal(SignalName.config_update);
    }
}
