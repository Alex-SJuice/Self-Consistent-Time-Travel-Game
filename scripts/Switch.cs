using Godot;
using System;

public partial class Switch : StaticBody3D
{
	[Export]
	private bool _state = false;
	private bool _interactible = true;
	[Export]
	public AnimationPlayer AnimationPlayer { get; set; }

	[Signal]
	public delegate void StateChangeEventHandler(bool newState);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_state) {
			AnimationPlayer.Play("TurnOn");
		} else {
			AnimationPlayer.Play("TurnOff");
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public async void Interact() {
		if (_interactible) {
			_interactible = false;
			_state = !_state;
			this.EmitSignal(Switch.SignalName.StateChange, _state);
			if (_state) {
				AnimationPlayer.Play("TurnOn");
			} else {
				AnimationPlayer.Play("TurnOff");
			}
			await ToSignal(AnimationPlayer, AnimationPlayer.SignalName.AnimationFinished);
			_interactible = true;
		}
	}
}
