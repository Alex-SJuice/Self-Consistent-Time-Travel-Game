using Godot;
using System;
using System.Threading.Tasks;

public partial class GlobalState : Node
{
	public bool Escaped = false;
	public bool Change = false;

	public int CurrentLevel = 0; // 0 is title screen
	public int CurrentTimePeriod = 0; // 0 is present, 1 is past 1, 2 is past 2 etc.
	public static TimeGate ActiveTimeGate;
	public static SpawnRoom FinalSpawn;
	public static Player CurrentPlayer;
	public static GlobalState Instance;

	public double CurrentTime = 0.0;

	[Signal]
	public delegate void TimeGateSetEventHandler(TimeGate timeGate);
	[Signal]
	public delegate void LevelStartEventHandler(); // Fired when the time hits 0

	// Called when the node enters the scene tree for the first time.
	public async override void _Ready()
	{
		ProcessMode = Node.ProcessModeEnum.Always;
		GetTree().Paused = false;
		ProcessPriority = -100;
		Instance = this;
		while (TitleScreen.Instance is null) { await Task.Delay(10); }
		TitleScreen.Instance.GameStart += () =>
		{
			CurrentLevel = 1;
			GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile,"res://scenes/level_1_present.tscn");
			CurrentTime = -8.0;
		};
		while (DesyncChecker.Instance is null) { await Task.Delay(10); }
		DesyncChecker.Instance.PlayerDesync += async () =>
		{
			await ToSignal(GetTree().CreateTimer(3.0f), SceneTreeTimer.SignalName.Timeout);
			Player.TimeTravel = true;
			CurrentPlayer.Flashbang.Play("Into Portal");
			await ToSignal(CurrentPlayer.Flashbang, AnimationPlayer.SignalName.AnimationFinished);
			switch (CurrentLevel) 
			{
				case 1:
					GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile,"res://scenes/level_1_past_1.tscn");
					CurrentTime = -8.0;
					break;
				default:
					return;
			}
		};
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (CurrentLevel == 0) { return; }
		if (Escaped) { return; }
		if (CurrentTime <= 0.0 && CurrentTime + delta >= 0.0) {
			EmitSignal(GlobalState.SignalName.LevelStart);
		} 
		CurrentTime += delta;
	}

	public override void _Input(InputEvent @event) {
		if (CurrentLevel == 0) { return; }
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

	public async void OnTimeTravel(int newTime) 
	{
		Player.TimeTravel = true;
		CurrentPlayer.Flashbang.Play("Into Portal");
		await ToSignal(CurrentPlayer.Flashbang, AnimationPlayer.SignalName.AnimationFinished);
		switch (CurrentLevel, newTime) 
		{
			case (1, 1):
				GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile,"res://scenes/level_1_past_1.tscn");
				CurrentTime = -8.0;
				break;
			default:
				return;
		}
		CurrentTimePeriod = newTime;
	}

	public void OnLevelFinish() 
	{
		CurrentLevel++;
		CurrentTimePeriod = 0;
		switch (CurrentLevel)
		{
			case 2:
				CurrentTime = -8.0;
				// Switch to level 2
				break;
			default:
				return;
		}
	}

	public void RegisterActiveTimeGate(TimeGate gate) 
	{
		if (ActiveTimeGate is not null) 
		{
			ActiveTimeGate.TimeTravel -= OnTimeTravel;
		}
		ActiveTimeGate = gate;
		ActiveTimeGate.TimeTravel += OnTimeTravel;
		EmitSignal(GlobalState.SignalName.TimeGateSet, ActiveTimeGate);
	}

	public void RegisterFinalSpawn(SpawnRoom room)
	{
		if (FinalSpawn is not null) 
		{
			FinalSpawn.LevelFinished -= OnLevelFinish;
		}
		FinalSpawn = room;
		FinalSpawn.LevelFinished += OnLevelFinish;
	}
	public void RegisterPlayer(Player newPlayer) 
	{
		CurrentPlayer = newPlayer;
	}	
}
