using Godot;
using System;

public partial class Airborne : Motion
{
	private bool is_running = false;

    public override void enter()
    {
        GD.Print(Name);
    }

	public override void update(float delta)
	{
		get_direction();
        update_visuals(TURN_SPEED, delta);

        if (is_running == true)
        {
            update_velocity(RUN_SPEED, ACCELERATION, delta);
        } else
        {
            update_velocity(WALK_SPEED, ACCELERATION, delta);
        }

        if (player.IsOnFloor())
        {
            state_machine.change_state("Grounded");
        }
	}

    public override void handle_input(InputEvent @event)
    {
        if (Input.IsActionPressed("sprint"))
        {
            is_running = true;

            EmitSignal(SignalName.change_fov, 2.5f, 0.2f);
        } else
        {
            is_running = false;

            EmitSignal(SignalName.change_fov, 0, 0.2f);
        }
        
        if (Input.IsActionJustReleased("sprint"))
        {
            is_running = false;

            EmitSignal(SignalName.change_fov, 0, 0.2f);
        }
    }
}
