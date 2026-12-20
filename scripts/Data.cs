using System;
using System.Collections.Generic;
using Godot;

public record DataFrame(Data data, double deltaTime) {}			// It would be really annoying to actually line the playback up with the delta time, so the deltaTime variable is unused, and I will just pray that the playback occurs at the same framerate as the recording :)
public record SceneFrame(List<Data> data, double deltaTime) {}	

public abstract class Data 
{  
	public DataType Type { get; protected set; }
}

public class PlayerData : Data 
{
	//public const InputEvent Inputs { get; }
	public bool Jump { get; }
	public Vector2 InputDirection { get; }
	public Basis ViewDirection { get; }			// Assuming camera frustum is constant

	public PlayerData (bool jump, Vector2 inputDirection, Basis viewDirection) 
	{
		Jump = jump;
		InputDirection = inputDirection;
		ViewDirection = viewDirection;
		Type = DataType.PLAYER_DATA;
	}
}

public enum DataType 
{
	PLAYER_DATA,
}