using Godot;
using System;

public partial class GlobalState : Node
{
	public bool Escaped = false;
	public bool Change = false;

	public int CurrentLevel = 1;
	public int CurrentTimePeriod = 0; // 0 is present, 1 is past 1, 2 is past 2 etc.
	public static TimeGate ActiveTimeGate;
	public static GlobalState Instance;

	public double CurrentTime = -10.0;

	[Signal]
	public delegate void TimeGateSetEventHandler(TimeGate timeGate);
	[Signal]
	public delegate void LevelStartEventHandler(); // Fired when the time hits 0

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.SetMouseMode(Input.MouseModeEnum.Captured);
		ProcessMode = Node.ProcessModeEnum.Always;
		GetTree().Paused = false;
		ProcessPriority = -100;
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Escaped) { return; }
		if (CurrentTime <= 0.0 && CurrentTime + delta >= 0.0) {
			EmitSignal(GlobalState.SignalName.LevelStart);
		} 
		CurrentTime += delta;
	}

	public override void _Input(InputEvent @event) {
		if (@event.IsActionPressed("escape")) {
			Escaped = !Escaped;
			if (Escaped) {
				Input.SetMouseMode(Input.MouseModeEnum.Visible);
				GetTree().Paused = true;
			} else {
				Input.SetMouseMode(Input.MouseModeEnum.Captured);
				GetTree().Paused = false;
			}
			Change = true;
		} else {
			Change = false;
		}
	}

	public void OnTimeTravel(int newTime) {
		GD.Print(CurrentLevel);
		GD.Print(newTime);
		switch (CurrentLevel, newTime) {
			case (1, 1):
				GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile,"res://scenes/level_1_past_1.tscn");
				CurrentTime = -10.0;
				break;
			default:
				return;
		}
		CurrentTimePeriod = newTime;
	}

	public void RegisterActiveTimeGate(TimeGate gate) {
		if (ActiveTimeGate is not null) {
			ActiveTimeGate.TimeTravel -= OnTimeTravel;
		}
		ActiveTimeGate = gate;
		ActiveTimeGate.TimeTravel += OnTimeTravel;
		EmitSignal(GlobalState.SignalName.TimeGateSet, ActiveTimeGate);
	}
	
}
