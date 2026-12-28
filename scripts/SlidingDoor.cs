using Godot;
using System;

public partial class SlidingDoor : Node3D
{
	[Export]
	private bool _open = false;
	private bool _interactible = true;
	[Export]
	private Switch _input { get; set; }
	[Export]
	public AnimationPlayer AnimationPlayer { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (_open) {
			AnimationPlayer.Play("RESET OPEN");
		} else {
			AnimationPlayer.Play("RESET");
		}
		if (_input is null) { return; }
		_input.StateChange += SetState;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public async void SetState(bool state) {
		if (state == _open) { return; }
		if (_interactible) {
			_interactible = false;
			_open = state;
			if (_open) {
				AnimationPlayer.Play("Open");
			} else {
				AnimationPlayer.Play("Close");
			}
			await ToSignal(AnimationPlayer, AnimationPlayer.SignalName.AnimationFinished);
			_interactible = true;
		}
	}
	public bool Busy() 
	{
		return !_interactible;
	}
}
