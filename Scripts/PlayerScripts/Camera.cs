using Godot;
using System;

public partial class Camera : Node3D
{
    [Signal] public delegate void camera_rotateEventHandler(float value);

    [Export] public Camera3D camera3D;
    [Export] public RayCast3D raycast;
    [Export] public Node3D visuals;
    [Export] public float CameraZoomMaximum = 8;
    [Export] public float CameraZoomMinimum = 0.5f;

    private Vector3 camera_target_position = Vector3.Zero;
    private Vector3 previous_camera_target_position = Vector3.Zero;

    private Vector3 raycast_collision_point;

    public override void _Ready()
    {
        GlobalVariables.Instance.camera3D_sensitivity_horizontal = 0.4f;
        GlobalVariables.Instance.camera3D_sensitivity_vertical = 0.35f;
        GlobalVariables.Instance.camera3D_sensitivity_zoom = 0.5f;
        GlobalVariables.Instance.camera3D_fov = 85;

        raycast_collision_point = camera3D.GlobalPosition;
        camera_target_position = camera3D.Position;
        previous_camera_target_position = camera_target_position;

        GlobalVariables.Instance.camera3D_position_x = camera_target_position.X;
        GlobalVariables.Instance.camera3D_position_y = camera_target_position.Y;
        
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
            EmitSignal(SignalName.camera_rotate, Mathf.DegToRad(-mouseEvent.Relative.X * GlobalVariables.Instance.camera3D_sensitivity_horizontal));

            visuals.RotateY(Mathf.DegToRad(mouseEvent.Relative.X * GlobalVariables.Instance.camera3D_sensitivity_horizontal)); // Offset visuals rotation from player's actual rotation

            // X rotation
            RotateX(Mathf.DegToRad(-mouseEvent.Relative.Y * GlobalVariables.Instance.camera3D_sensitivity_vertical));
            RotationDegrees = new Vector3 (Mathf.Clamp(RotationDegrees.X, -90, 90),  RotationDegrees.Y, RotationDegrees.Z);
        }


        if (Input.IsActionPressed("camera_zoom_out"))
        {
            camera_target_position += new Vector3(0, 0, GlobalVariables.Instance.camera3D_sensitivity_zoom);
            camera_target_position = new Vector3(camera_target_position.X, camera_target_position.Y, Mathf.Clamp(camera_target_position.Z, CameraZoomMinimum, CameraZoomMaximum));
        }

        if (Input.IsActionPressed("camera_zoom_in"))
        {
            camera_target_position -= new Vector3(0, 0, GlobalVariables.Instance.camera3D_sensitivity_zoom);
            camera_target_position = new Vector3(camera_target_position.X, camera_target_position.Y, Mathf.Clamp(camera_target_position.Z, CameraZoomMinimum, CameraZoomMaximum));
        }

        if (Input.IsActionPressed("flip_camera"))
        {
            camera_target_position *= new Vector3(-1, 1, 1);
            GlobalVariables.Instance.camera3D_position_x *= -1;
        }

    }
}
