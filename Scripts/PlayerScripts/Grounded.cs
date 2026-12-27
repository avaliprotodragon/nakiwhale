using Godot;
using System;

public partial class Grounded : Motion
{
    public override void enter()
    {
        GD.Print(Name);
    }

	public override void update(float delta)
	{
		get_direction();
        update_visuals(TURN_SPEED, delta);
        update_velocity(WALK_SPEED, ACCELERATION, delta);
	}
}
