using Godot;
using System;
using System.Threading.Tasks;

public partial class TitleScreen : Node3D
{
	[Export]
	private Button _startButton;
	[Export]
	private Button _quitButton;
	[Export]
	private AnimationPlayer _animationPlayer;
	[Export]
	private SpawnRoom _spawnRoom;

	[Signal]
	public delegate void GameStartEventHandler();

	public static TitleScreen Instance;
	
	public override void _Ready()
	{
		Instance = this;
		_quitButton.Pressed += () => 
		{
			GetTree().Quit();
		};
		_startButton.Pressed += StartGame;
	}

	
	// public override void _Process(double delta)
	// {
	// }

	public async void StartGame() 
	{
		Input.SetMouseMode(Input.MouseModeEnum.Captured);
		_spawnRoom.Open();
		_animationPlayer.Play("Start Game");
		while (_spawnRoom.Busy()) { await Task.Delay(10); }
		_spawnRoom.Close();
		await ToSignal(_animationPlayer, AnimationPlayer.SignalName.AnimationFinished);
		EmitSignal(TitleScreen.SignalName.GameStart);
	}
}
