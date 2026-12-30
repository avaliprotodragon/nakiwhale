using Godot;
using System;

public partial class AudioManager : Node3D
{
	private AudioStreamPlayer3D footsteps;
	private AudioStreamPlayer3D attacks;
	private AudioStreamPlayer3D sounds;

	public override void _Ready()
	{
		footsteps = GetNode<AudioStreamPlayer3D>("Footsteps");
		attacks = GetNode<AudioStreamPlayer3D>("Attacks");
		sounds = GetNode<AudioStreamPlayer3D>("Sounds");

		Node state_machine = GetNode<Node>("../StateMachine");

		for (int i = 0; i < state_machine.GetChildCount(); ++i)
		{
			State state = state_machine.GetChild(i) as State;
			state.play_sound += _play_sound;
		}
	}

	private void _play_sound(string sound)
    {
        sounds.Set("parameters/switch_to_clip", sound);
        sounds.Play();
    }
}
