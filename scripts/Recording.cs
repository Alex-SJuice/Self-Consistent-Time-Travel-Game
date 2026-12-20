using Godot;
using System;
using System.Collections.Generic;

public class Recording
{
	private Transform3D _playerStartingTransform;
	private List<DataFrame> _playerRecording;
	private List<SceneFrame> _objectRecording;

	private List<Data> _currentObjectFrame;

	private int pointer = 0;

	// Called when the node enters the scene tree for the first time.
	public Recording(Transform3D playerStartingTransform)
	{
		_playerStartingTransform = playerStartingTransform;
		_playerRecording = new List<DataFrame>();
		_objectRecording = new List<SceneFrame>();
		_currentObjectFrame = new List<Data>();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public void NewFrame(double delta)
	{
		_objectRecording.Add(new SceneFrame(_currentObjectFrame, delta));
		_currentObjectFrame = new List<Data>();
		if (_playerRecording.Count != _objectRecording.Count) {
			GD.Print(_playerRecording.Count > _objectRecording.Count);
		}
	}

	public void AddPlayerFrame(DataFrame frame) 
	{
		if (_playerRecording.Count > _objectRecording.Count) { return; }
		_playerRecording.Add(frame);
	}
	public void AddObjectData(Data data) 
	{
		_currentObjectFrame.Add(data);
	}

	public Transform3D BeginPlayback() 
	{
		pointer = 0;
		return _playerStartingTransform;
	}
	public void StopRecording() 
	{
		_playerRecording.Add(null);
		_objectRecording.Add(null);
	}
	public (DataFrame PlayerFrame, SceneFrame ObjectFrame) GetNextFrame() {
		if (pointer >= _playerRecording.Count) { return (_playerRecording[_playerRecording.Count - 1], _objectRecording[_playerRecording.Count - 1]); }
		var output = (_playerRecording[pointer], _objectRecording[pointer]);
		pointer++;
		return output;
	}
}
