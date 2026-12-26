using Godot;
using System;

public partial class DesyncChecker : Node
{
	[Signal]
	public delegate void PlayerDesyncEventHandler();

	private GlobalState _globalState;

	public override void _Ready() 
	{
		_globalState = GetNode<GlobalState>("/root/GlobalState");
		this.PlayerDesync += () => 
		{
			GD.Print("DESYNC!!");
			//GetTree().ChangeSceneToFile("res://scenes/level_1_present.tscn");
			GetTree().Quit();
		};
	}
}