using Godot;
using System;
using System.Collections.Generic;

public class Recording
{
	public Transform3D _playerStartingTransform;
	private List<DataFrame> _playerRecording;
	private List<SceneFrame> _objectRecording;

	private int _playerPointer = 0;
	private int _objectPointer = 0;
	public bool EndOfReplay = false;

	public Recording(Transform3D playerStartingTransform)
	{
		_playerStartingTransform = playerStartingTransform;
		_playerRecording = new List<DataFrame>();
		_objectRecording = new List<SceneFrame>();
	}

	public void AddPlayerFrame(DataFrame frame) 
	{
		_playerRecording.Add(frame);
	}
	public void AddObjectFrame(SceneFrame frame) 
	{
		_objectRecording.Add(frame);
	}

	public Transform3D BeginPlayback() 
	{
		_playerPointer = 0;
		_objectPointer = 0;
		EndOfReplay = false;
		return _playerStartingTransform;
	}

	public DataFrame GetNextPlayerFrame() {
		if (_playerPointer >= _playerRecording.Count) 
		{
			EndOfReplay = true;
			return _playerRecording[_playerRecording.Count - 1]; 
		}
		var output = _playerRecording[_playerPointer];
		_playerPointer++;
		return output;
	}
}
