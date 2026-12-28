using Godot;
using System;

public partial class Motion : State
{
    [Signal] public delegate void velocity_updateEventHandler(Vector3 velocity);
    [Signal] public delegate void visuals_updateEventHandler(Vector3 rotation);
    [Signal] public delegate void jumpEventHandler(float jump_power);

    public const int WALK_SPEED = 4;
    public const int RUN_SPEED = 8;
    public const float JUMP_POWER = 8.5f;
    public const int TURN_SPEED = 10;
    public const int ACCELERATION = 50;

    static Vector2 input = Vector2.Zero;
    public static Vector3 direction = Vector3.Zero;
    public static Vector3 velocity = Vector3.Zero;

    public CharacterBody3D player = null;
    public Node3D visuals = null;

    public override void _Ready()
    {
        player = Owner as CharacterBody3D;
        visuals = GetNode<Node3D>("../../Sprite3D");
    }

    public void get_direction()
    {
        input = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
        direction = (player.Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();
    }

    public void update_visuals(float turn_speed, float delta)
    {
        // Basically just lerps the visuals rotation towards the target rotation
        if (direction != Vector3.Zero)
        {
            var global_target_angle = Mathf.Atan2(direction.X, direction.Z); // Gets the target angle in global space
            var local_target_angle = global_target_angle - player.Rotation.Y + Mathf.Pi; // Gets the target angle in local space

            Vector3 visuals_rotation = visuals.Rotation;
            visuals_rotation.Y = Mathf.LerpAngle(visuals.Rotation.Y, local_target_angle, turn_speed * delta); // Lerps visuals rotation towards local target angle
            
            EmitSignal(SignalName.visuals_update, visuals_rotation);
        }
    }

    public void update_velocity(float speed, float acceleration, float delta)
    {
        velocity = velocity.MoveToward(direction * speed, acceleration * delta);
        EmitSignal(SignalName.velocity_update, velocity);
    }
}