using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [Export] public Node3D visuals;
    [Export] public Node state_machine;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;

        for (int i = 0; i < state_machine.GetChildCount(); ++i)
        {
            if (state_machine.GetChild(i) is Motion)
            {
                Motion state = state_machine.GetChild(i) as Motion;

                state.velocity_update += _on_velocity_update;
                state.visuals_update += _on_visuals_update;
                state.jump += _on_jump;
            }
        }

    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity += GetGravity() * (float)delta;
        MoveAndSlide();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey key_event && key_event.Pressed)
        {
            if (key_event.Keycode == Key.Escape)
            {
                if (Input.MouseMode == Input.MouseModeEnum.Captured)
                {
                    Input.MouseMode = Input.MouseModeEnum.Visible;
                } else
                {
                    Input.MouseMode = Input.MouseModeEnum.Captured;
                }
            }
        }
    }

    private void _on_camera_rotate(float value)
    {
        RotateY(value);
    }

    private void _on_velocity_update(Vector3 new_velocity)
    {
        Velocity = new Vector3(new_velocity.X, Velocity.Y, new_velocity.Z); // Preserves current velocity's Y velocity
    }

    private void _on_visuals_update(Vector3 rotation)
    {
        visuals.Rotation = rotation;
    }

    private void _on_jump(float jump_power)
    {
        Velocity += new Vector3(0, jump_power, 0);
    }
}
