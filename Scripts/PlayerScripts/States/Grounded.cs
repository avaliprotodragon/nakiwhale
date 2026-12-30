using Godot;
using System;

public partial class Grounded : Motion
{
    enum States
    {
        IDLE,
        WALKING,
        RUNNING
    }

    private States current_state = States.IDLE;

    public override void enter()
    {
        current_state = States.IDLE;
        EmitSignal(SignalName.play_animation, "grounded", "idle");
    }

	public override void update(float delta)
	{
		get_direction();
        update_visuals(TURN_SPEED, delta);

        if (direction == Vector3.Zero)
        {
            if (current_state != States.IDLE)
            {
                current_state = States.IDLE;
                EmitSignal(SignalName.change_fov, 0, 0.2f);
                EmitSignal(SignalName.play_animation, "grounded", "idle");
            }

            update_velocity(0, ACCELERATION, delta);
        } else if (!Input.IsActionPressed("sprint"))
        {
            if (current_state != States.WALKING)
            {
                current_state = States.WALKING;
                EmitSignal(SignalName.change_fov, 0, 0.2f);
                EmitSignal(SignalName.play_animation, "grounded", "walking");
            }

            update_velocity(WALK_SPEED, ACCELERATION, delta);
        } else if (Input.IsActionPressed("sprint"))
        {
            if (current_state != States.RUNNING)
            {
                current_state = States.RUNNING;
                EmitSignal(SignalName.change_fov, 2.5f, 0.2f);
                EmitSignal(SignalName.play_animation, "grounded", "running");
            }

            update_velocity(RUN_SPEED, ACCELERATION, delta);
        }

        if (!player.IsOnFloor())
        {
            state_machine.change_state("Airborne");
        }
	}

    public override void handle_input(InputEvent @event)
    {
        if (@event.IsActionPressed("jump"))
        {
            EmitSignal(SignalName.play_animation, "actions", "jumping");
            EmitSignal(SignalName.jump, JUMP_POWER);
            GetViewport().SetInputAsHandled();
        }
    }
}