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
	[Export]
	public int Level = 1;

	private Area3D _detector;
	private SlidingDoor _frontDoor;
	private SlidingDoor _backDoor;
	private Label3D _label;

	[Signal]
	public delegate void LevelFinishedEventHandler();

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_detector = GetNode<Area3D>("Area3D");
		_frontDoor = GetNode<SlidingDoor>("Front Door");
		_backDoor = GetNode<SlidingDoor>("Back Door");
		_label = GetNode<Label3D>("Label3D");
		_label.Text = "LEVEL " + Level;
		if (Entrance) 
		{
			GlobalState.Instance.LevelStart += Open;
		} else if (GlobalState.Instance.CurrentTimePeriod == EndingPeriod)
		{
			Recorder.Instance.ReplayFinished += ReplayFinishedFunc;
			_detector.BodyEntered += BodyEnteredFunc;
			GlobalState.Instance.RegisterFinalSpawn(this);
		}
	}

	private async void ReplayFinishedFunc()
	{
		await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
		Open();
	}
	private void BodyEnteredFunc(Node3D obj)
	{
		EmitSignal(SpawnRoom.SignalName.LevelFinished);
		Close();
	}

	public override void _ExitTree()
	{
		if (Entrance) 
		{
			GlobalState.Instance.LevelStart -= Open;
		} else 
		{
			Recorder.Instance.ReplayFinished -= ReplayFinishedFunc;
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

	public bool Busy()
	{
		if (_frontDoorUsed) 
		{
			return _frontDoor.Busy();
		} else 
		{
			return _backDoor.Busy();
		}
	}
}
