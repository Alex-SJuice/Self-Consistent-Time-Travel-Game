using Godot;
using System;

public partial class SpawnRoom : Node3D
{
	[Export]
	public bool Entrance;
	[Export]
	public int EndingPeriod;
	[Export]
	private bool _frontDoorUsed;

	private Area3D _detector;
	private SlidingDoor _frontDoor;
	private SlidingDoor _backDoor;

	[Signal]
	public delegate void LevelFinishedEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_detector = GetNode<Area3D>("Area3D");
		_frontDoor = GetNode<SlidingDoor>("Front Door");
		_backDoor = GetNode<SlidingDoor>("Back Door");
		if (Entrance) 
		{
			GlobalState.Instance.LevelStart += Open;
		} else if (GlobalState.Instance.CurrentTimePeriod == EndingPeriod)
		{
			Recorder.Instance.ReplayFinished += async () => {
				await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
				Open();
			};
			_detector.BodyEntered += (Node3D obj) => {
				GD.Print("You did it!");
				EmitSignal(SpawnRoom.SignalName.LevelFinished);
				Close();
			};
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{		
	}

	public void Open() 
	{
		if (_frontDoorUsed) 
		{
			_frontDoor.SetState(true);
		} else 
		{
			_backDoor.SetState(true);
		}
	}
	public void Close()
	{
		if (_frontDoorUsed) 
		{
			_frontDoor.SetState(false);
		} else 
		{
			_backDoor.SetState(false);
		}
	}
}
