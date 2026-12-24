using Godot;
using System;

public partial class GlobalState : Node
{
	public static bool Escaped = false;
	public static bool Change = false;

	public static int CurrentLevel = 1;
	public static int TimeFrame = 0; // 0 is present, 1 is past 1, etc

	private static TimeGate _timeGate;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.SetMouseMode(Input.MouseModeEnum.Captured);
		ProcessMode = Node.ProcessModeEnum.Always;
		GetTree().Paused = false;
		ProcessPriority = -100;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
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
	
}
