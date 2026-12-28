using Godot;
using System;

public partial class Stopwatch : Node3D
{
	[Export]
	private Label3D _text;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		int seconds = (int)GlobalState.Instance.CurrentTime;
		int millis = (int)((GlobalState.Instance.CurrentTime - seconds) * 100.0);
		string text  = "";
		if (GlobalState.Instance.CurrentTime < 0) 
		{
			text += seconds > -10 ? seconds == 0 ? "-00" : "-0" + Mathf.Abs(seconds) : seconds;
			text += " : ";
			text += millis > -10 ? "0" + Mathf.Abs(millis) : Mathf.Abs(millis);
		} else 
		{
			text += seconds < 10 ? "0" + seconds : seconds;
			text += " : ";
			text += millis < 10 ? "0" + millis : millis;
		}
		
		_text.Text = text;
	}
}
