using Godot;
using System;
using System.Collections.Generic;

public partial class Recorder : Node
{
	public static Recorder Instance { get; private set; }

	private static List<Recording> _recordings;
	private static Recording _currentRecording;
	public static bool IsLive = false;
	public static bool IsRecording = false;

	public static bool PlayingBack = false;

	private static Player player;
	private static PackedScene PlayerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
	private static Player playbackPlayer;
	private static Camera3D otherCamera;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_recordings = new List<Recording>();
		ProcessPriority = 100;
		player = GetNode<Player>("/root/Node3D/Player");
		otherCamera = GetNode<Camera3D>("/root/Node3D/Camera3D");
		Instance = this;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (PlayingBack) {
			var frame = _recordings[0].GetNextFrame();
			playbackPlayer.RecievePlaybackFrame(frame.PlayerFrame);
		} else if (IsLive) {
			_currentRecording.NewFrame(delta);
		}
	}
	public override void _Input(InputEvent @event) 
	{
		if (@event is InputEventKey eventKey) 
		{
			if (eventKey.IsEcho() || !eventKey.Pressed) { return; }
			switch (eventKey.PhysicalKeycode) {
				case Key.U:
					StartNewRecording();
					GD.Print("Starting recording...");
					break;
				case Key.I:
					PauseRecording();
					GD.Print("pause");
					break;
				case Key.O:
					UnpauseRecording();
					GD.Print("unpause");
					break;
				case Key.P:
					EndRecording();
					GD.Print("Stopped and saved recording");
					break;
				case Key.L:
					PlaybackLatest();
					break;

			}
		}
	}

	public static void StartNewRecording() 
	{
		_currentRecording = new Recording(player.GlobalTransform);
		IsLive = true;
		IsRecording = true;
	}
	public static void PauseRecording() 
	{
		IsLive = false;
	}
	public static void UnpauseRecording() 
	{
		if (_currentRecording is null) { return; }
		IsLive = true;
	}
	public static void EndRecording() 
	{
		_currentRecording.StopRecording();
		_recordings.Add(_currentRecording);
		IsLive = false;
		IsRecording = false;
	}

	public static void PlaybackLatest() {
		PlayingBack = true;
		playbackPlayer = PlayerScene.Instantiate<Player>();
		playbackPlayer.Name = "replay";
        Instance.GetTree().CurrentScene.AddChild(playbackPlayer);
		playbackPlayer.GlobalTransform = _recordings[0].BeginPlayback();
		otherCamera.MakeCurrent();
	}

	public static void AddPlayerFrame(DataFrame frame) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddPlayerFrame(frame);
	}
	public static void AddObjectData(Data data) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddObjectData(data);
	}
}
