using Godot;
using System;

public partial class State : Node
{
    public StateMachine state_machine;

    public virtual void enter() {}
    public virtual void exit() {}
    
    public virtual void ready() {}
    public virtual void update(float delta) {}
    public virtual void physics_update(float delta) {}
    public virtual void handle_input(InputEvent @event) {}
}
