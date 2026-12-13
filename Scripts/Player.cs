using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [Export] public Node3D visuals;
    [Export] public StateMachine state_machine;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;

        for (int i = 0; i < state_machine.state_list_movement_index.Count; ++i)
        {
            Motion state = state_machine.state_list_movement_index[i];

            state.velocity_update += _on_velocity_update;
            state.visuals_update += _on_visuals_update;
        }
    }

    public override void _Process(double delta)
    {
        
    }

    private void _on_velocity_update(Godot.Vector3 velocity)
    {
    }

    private void _on_visuals_update(Godot.Vector3 rotation)
    {
    }
}
