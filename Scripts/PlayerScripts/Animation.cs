using Godot;
using System;

public partial class Animation : AnimationTree
{
	AnimationPlayer animation_player;

    public override void _Ready()
    {
		animation_player = GetNode<AnimationPlayer>("../AnimationPlayer");

        Node state_machine = GetNode<Node>("../StateMachine");

        for (int i = 0; i < state_machine.GetChildCount(); ++i)
        {
            State state = state_machine.GetChild(i) as State;
            state.play_animation += _on_play_animation;
        }
    }

	private void _on_play_animation(string category, string animation)
	{
		if (category == "actions")
		{
			Set("parameters/actions/transition_request", animation);
            Set("parameters/OneShot/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
		} else
		{
			Set("parameters/controller/transition_request", category);
        	Set("parameters/"+category+"/transition_request", animation);
		}
	}
}