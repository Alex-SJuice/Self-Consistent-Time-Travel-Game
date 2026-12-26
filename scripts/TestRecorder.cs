using Godot;
using System;
using System.Collections.Generic;

public partial class TestRecorder : Node
{
	public static TestRecorder Instance { get; private set; }
	private static DesyncChecker _desyncChecker;

	private static List<Recording> _recordings;
	private static Recording _currentRecording;
	public static bool IsLive = false;
	public static bool IsRecording = false;

	private static Player player;

	public static List<int> CurrentReplays;	
	private static List<PastPlayer> _playbackPlayers;
	private static PackedScene PlayerScene = GD.Load<PackedScene>("res://scenes/past_player.tscn");

	private static int selected = 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_recordings = new List<Recording>();
		CurrentReplays = new List<int>();
		_playbackPlayers = new List<PastPlayer>();
		ProcessPriority = 100;
		_desyncChecker = GetNode<DesyncChecker>("/root/DesyncChecker");
		Instance = this;

		_desyncChecker.PlayerDesync += () => {
			_recordings = new List<Recording>();
			CurrentReplays = new List<int>();
			_playbackPlayers = new List<PastPlayer>();
		};
	}

	public override void _Process(double delta) 
	{
		for (int i = 0; i < CurrentReplays.Count; i++) 
		{
			if (!_recordings[CurrentReplays[i]].EndOfReplay) 
			{
				_playbackPlayers.RemoveAt(i);
				CurrentReplays.RemoveAt(i);
				i--;
			}
		}
	}

	public override void _Input(InputEvent @event) 
	{
		if (@event is InputEventKey eventKey) 
		{
			if (eventKey.IsEcho() || !eventKey.Pressed) { return; }
			switch (eventKey.PhysicalKeycode) 
			{
				case Key.I:
					StartNewRecording();
					GD.Print("Starting recording...");
					break;
				case Key.K:
					EndRecording();
					GD.Print("Stopped and saved recording");
					break;
				case Key.O:
					Playback(selected);
					break;
				case Key.J:
					selected--;
					if (selected < 0) { selected = 0; }
					GD.Print(selected);
					break;
				case Key.L:
					selected++;
					if (selected >= _recordings.Count) { selected = _recordings.Count - 1; }
					GD.Print(selected);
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
	public static void EndRecording() 
	{
		if (!IsRecording) { return; }
		_recordings.Add(_currentRecording);
		IsLive = false;
		IsRecording = false;
	}

	public static void Playback(int replay) 
	{
		if (_recordings.Count == 0) { return; }
		PastPlayer playbackPlayer = PlayerScene.Instantiate<PastPlayer>();
        Instance.GetTree().CurrentScene.AddChild(playbackPlayer);
        playbackPlayer.RecieveRecording(_recordings[replay]);
        _playbackPlayers.Add(playbackPlayer);
        CurrentReplays.Add(replay);
	}

	public static void AddPlayerFrame(DataFrame frame) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddPlayerFrame(frame);
	}
	public static void AddObjectFrame(SceneFrame frame) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddObjectFrame(frame);
	}

	public static void RegisterPlayer(Player newPlayer) 
	{
		player = newPlayer;
	}
}
