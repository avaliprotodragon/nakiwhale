using Godot;
using System;

public partial class Airborne : Motion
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
        EmitSignal(SignalName.play_animation, "airborne", "placeholder");
    }

	public override void update(float delta)
	{
		get_direction();
        update_visuals(TURN_SPEED, delta);

        get_direction();
        update_visuals(TURN_SPEED, delta);

        if (direction == Vector3.Zero)
        {
            if (current_state != States.IDLE)
            {
                current_state = States.IDLE;
                EmitSignal(SignalName.change_fov, 0, 0.2f);
            }

            update_velocity(0, ACCELERATION, delta);
        } else if (!Input.IsActionPressed("sprint"))
        {
            if (current_state != States.WALKING)
            {
                current_state = States.WALKING;
                EmitSignal(SignalName.change_fov, 0, 0.2f);
            }

            update_velocity(WALK_SPEED, ACCELERATION, delta);
        } else if (Input.IsActionPressed("sprint"))
        {
            if (current_state != States.RUNNING)
            {
                current_state = States.RUNNING;
                EmitSignal(SignalName.change_fov, 2.5f, 0.2f);
            }

            update_velocity(RUN_SPEED, ACCELERATION, delta);
        }

        if (player.IsOnFloor())
        {
            EmitSignal(SignalName.play_animation, "actions", "landing");
            state_machine.change_state("Grounded");
        }
	}
}
