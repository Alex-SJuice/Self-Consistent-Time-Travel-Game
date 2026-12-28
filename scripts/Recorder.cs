using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;	

public partial class Recorder : Node
{
	private DesyncChecker _desyncChecker;
	public static Recorder Instance;

	private List<Recording> _recordings;
	private Recording _currentRecording;
	public bool IsLive = false;
	public bool IsRecording = false;

	public List<int> CurrentReplays;	
	private List<PastPlayer> _playbackPlayers;
	private PackedScene PlayerScene = GD.Load<PackedScene>("res://scenes/past_player.tscn");

	private int selected = 0;

	[Signal]
	public delegate void ReplayFinishedEventHandler();//int replay);

	// Called when the node enters the scene tree for the first time.
	public override async void _Ready()
	{
		_recordings = new List<Recording>();
		CurrentReplays = new List<int>();
		_playbackPlayers = new List<PastPlayer>();
		ProcessPriority = 100;
		Instance = this;

		_desyncChecker = GetNode<DesyncChecker>("/root/DesyncChecker");
		_desyncChecker.PlayerDesync += async () => {
			EndRecording();
			_recordings.RemoveAt(_recordings.Count - 1);
			CurrentReplays = new List<int>();
			_playbackPlayers = new List<PastPlayer>();
			await ToSignal(GetTree(), SceneTree.SignalName.SceneChanged);
			Playback(0);
			StartNewRecording();
		};

		while (TitleScreen.Instance is null) { await Task.Delay(10); }
		TitleScreen.Instance.GameStart += async () => 
		{
			while (GlobalState.CurrentPlayer is null) { await Task.Delay(10); }
			StartNewRecording();
		};

		await ToSignal(GlobalState.Instance, GlobalState.SignalName.TimeGateSet);
		GlobalState.ActiveTimeGate.TimeTravel += async (int timePeriod) => {
			EndRecording();
			await ToSignal(GetTree(), SceneTree.SignalName.SceneChanged);
			Playback(0);
			StartNewRecording();
		};		
	}

	public override void _Process(double delta) 
	{
		for (int i = 0; i < CurrentReplays.Count; i++) 
		{
			if (_recordings[CurrentReplays[i]].EndOfReplay) 
			{
				EmitSignal(Recorder.SignalName.ReplayFinished);//, CurrentReplays[i]);
				_playbackPlayers.RemoveAt(i);
				CurrentReplays.RemoveAt(i);
				i--;
			}
		}
	}

	public void StartNewRecording() 
	{
		_currentRecording = new Recording(GlobalState.CurrentPlayer.GlobalTransform);
		IsLive = true;
		IsRecording = true;
	}
	public void EndRecording() 
	{
		if (!IsRecording) { return; }
		_recordings.Add(_currentRecording);
		IsLive = false;
		IsRecording = false;
	}

	public void Playback(int replay) 
	{
		if (replay >= _recordings.Count) { return; }
		PastPlayer playbackPlayer = PlayerScene.Instantiate<PastPlayer>();
        GetTree().CurrentScene.AddChild(playbackPlayer);
        playbackPlayer.RecieveRecording(_recordings[replay]);
        _playbackPlayers.Add(playbackPlayer);
        CurrentReplays.Add(replay);
	}

	public void AddPlayerFrame(DataFrame frame) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddPlayerFrame(frame);
	}
	public void AddObjectFrame(SceneFrame frame) 
	{
		if (!IsLive) { return; }
		_currentRecording.AddObjectFrame(frame);
	}
}
