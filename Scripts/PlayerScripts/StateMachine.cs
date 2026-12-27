using Godot;
using System;
using System.Collections.Generic;

public partial class StateMachine : Node
{
    [Export] public State initial_state;

    public Dictionary<string, State> state_list;
    
    private State previous_state;
    private State current_state;

    public override void _Ready()
    {
        state_list = new Dictionary<string, State>();

        for (int i = 0; i < GetChildCount(); ++i)
        {
            State state = GetChild(i) as State;
            state_list[state.Name] = state;
            state.state_machine = this;
        }
        
        current_state = initial_state;
        current_state.enter();
    }

    public override void _Process(double delta)
    {
        current_state.update((float)delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        current_state.physics_update((float)delta);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        current_state.handle_input(@event);
    }

    public void change_state(string key)
    {
        if (!state_list.ContainsKey(key) || current_state == state_list[key])
        {
            return;
        }

        current_state.exit();
        previous_state = current_state;
        current_state = state_list[key];
        current_state.enter();
    }
}
