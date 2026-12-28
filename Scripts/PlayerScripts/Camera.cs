using Godot;
using System;

public partial class Camera : Node3D
{
    [Signal] public delegate void camera_rotateEventHandler(float value);

    [Export] public Camera3D camera3D;
    [Export] public RayCast3D raycast;
    [Export] public Node3D visuals;

    private Vector3 _camera_target_position = Vector3.Zero; // Backing field for camera_target_position
    private Vector3 camera_target_position
    {
        get => _camera_target_position;
        set => _camera_target_position = new Vector3(value.X, value.Y, Mathf.Clamp(value.Z, camera_zoom_min, camera_zoom_max));
    }
    private Vector3 previous_camera_target_position = Vector3.Zero;
    private Vector3 raycast_collision_point;

    // Settings things
    private float camera_sensitivity_h;
    private float camera_sensitivity_v;
    private float camera_sensitivity_zoom;
    private float camera_zoom_max;
    private float camera_zoom_min;
    private int camera_fov;
    float camera_offset_x;
    float camera_offset_y;

    public override void _Ready()
    {
        ConfigManager.Instance.config_update += _on_config_update;

        _on_config_update();

        raycast_collision_point = camera3D.GlobalPosition;
        camera_target_position = camera3D.Position;
        previous_camera_target_position = camera_target_position;


        Node state_machine = GetNode<Node>("../StateMachine");

        for (int i = 0; i < state_machine.GetChildCount(); ++i)
        {
            State state = state_machine.GetChild(i) as State;
            state.change_fov += _on_change_fov;
        }
    }

    public override void _Process(double delta)
    {
        camera3D.GlobalPosition = camera3D.GlobalPosition.Lerp(raycast_collision_point, 0.4f);
    }

    public override void _PhysicsProcess(double delta)
    {
        raycast.ForceRaycastUpdate();

        if (previous_camera_target_position != camera_target_position)
        {
            raycast.TargetPosition = camera_target_position;
            previous_camera_target_position = camera_target_position;
        }
        
        if (raycast.IsColliding())
        {
            raycast_collision_point = raycast.GetCollisionPoint();
        } else
        {
            raycast_collision_point = ToGlobal(camera_target_position);
        }
    }

    public override void _Input(InputEvent @event)
    {
        // Camera rotation
        if (@event is InputEventMouseMotion mouseEvent)
        {   
            // The player itself needs to be rotated so sending a signal to the player
            EmitSignal(SignalName.camera_rotate, Mathf.DegToRad(-mouseEvent.Relative.X * camera_sensitivity_h));

            visuals.RotateY(Mathf.DegToRad(mouseEvent.Relative.X * camera_sensitivity_h)); // Offset visuals rotation from player's actual rotation

            // X rotation
            RotateX(Mathf.DegToRad(-mouseEvent.Relative.Y * camera_sensitivity_v));
            RotationDegrees = new Vector3(Mathf.Clamp(RotationDegrees.X, -90, 90),  RotationDegrees.Y, RotationDegrees.Z);
        }

        if (Input.IsActionPressed("camera_zoom_out"))
        {
            camera_target_position += new Vector3(0, 0, camera_sensitivity_zoom);
        }

        if (Input.IsActionPressed("camera_zoom_in"))
        {
            camera_target_position -= new Vector3(0, 0, camera_sensitivity_zoom);
        }

        if (Input.IsActionPressed("flip_camera"))
        {
            camera_target_position *= new Vector3(-1, 1, 1);
        }
    }

    private void _on_config_update()
    {
        ConfigFile config = new ConfigFile();
        
        config.Load(ConfigManager.config_path);

        camera_sensitivity_h = (float)config.GetValue("Player", "camera_sensitivity_h");
        camera_sensitivity_v = (float)config.GetValue("Player", "camera_sensitivity_v");
        camera_sensitivity_zoom = (float)config.GetValue("Player", "camera_sensitivity_zoom");
        camera_zoom_min = (float)config.GetValue("Player", "camera_zoom_min");
        camera_zoom_max = (float)config.GetValue("Player", "camera_zoom_max");
        camera_fov = (int)config.GetValue("Player", "camera_fov");
        camera_offset_x = (float)config.GetValue("Player", "camera_offset_x");
        camera_offset_y = (float)config.GetValue("Player", "camera_offset_y");
    }

    private void _on_change_fov(float offset, float time)
    {
        Tween tween = CreateTween();
        tween.TweenProperty(camera3D, "fov", camera_fov + offset, time);
    }
}