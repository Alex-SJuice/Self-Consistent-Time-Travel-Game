using Godot;
using System;

public partial class TimeGate : Node3D
{
	private Area3D _trigger;
	// Called when the node enters the scene tree for the first time.
	[Signal]
	public delegate void TimeTravelEventHandler(int timePeriod);
	[Export]
	private int _targetTimePeriod;
	[Export]
	private bool enabled = true;

	public override void _Ready()
	{
		if (!enabled) { return; }
		ProcessPriority = 11;
		_trigger = GetNode<Area3D>("Area3D");
		_trigger.BodyEntered += HandleObject;
		GlobalState.Instance.RegisterActiveTimeGate(this);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void HandleObject(Node3D obj) {
		if (!enabled) { return; }
		if (obj is Player) {
			this.EmitSignal(TimeGate.SignalName.TimeTravel, _targetTimePeriod);
		}
	}
}
