using Godot;
using System;

public partial class DesyncChecker : Node
{
	[Signal]
	public delegate void PlayerDesyncEventHandler();

	public static DesyncChecker Instance;

	public override void _Ready() 
	{
		Instance = this;
		this.PlayerDesync += async () => 
		{
			GD.Print("DESYNC!!");
			//GetTree().ChangeSceneToFile("res://scenes/level_1_present.tscn");
			//await ToSignal(GetTree().CreateTimer(3.0f), SceneTreeTimer.SignalName.Timeout);
			//GetTree().Quit();
		};
	}
}