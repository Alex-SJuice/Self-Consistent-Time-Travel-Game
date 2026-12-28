using Godot;
using System;

public partial class PastPlayer : CharacterBody3D
{
	[Export]public float Speed = 5.0f;
	[Export]public float JumpVelocity = 4.5f;
	[Export]public float CameraSensitivity = 0.005f;

	private int UID = 0;
	private Recording _recording;

	private Node3D _neck;
	private Camera3D _head;

	private DesyncChecker _desyncChecker;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_head = GetNode<Camera3D>("Neck/Camera3D");
		_neck = GetNode<Node3D>("Neck");
		_desyncChecker = GetNode<DesyncChecker>("/root/DesyncChecker");
		ProcessMode = Node.ProcessModeEnum.Pausable;
		UID = -1;
		_recording = null;
		Name += UID;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_recording is null) { return; }
		if (_recording.EndOfReplay) { QueueFree(); return; }
		DataFrame PlayerFrame = _recording.GetNextPlayerFrame();
		if (PlayerFrame is null) { return; }
		PlayerData _frame = (PlayerData) PlayerFrame.data;

		Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		if (_frame is null) 
		{ 
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
			Velocity = velocity;
			MoveAndSlide();
			return;
		}
		
		// Handle Jump.
		if (_frame.Jump)
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = _frame.InputDirection;
		Basis headFlattend = _head.GlobalTransform.Basis.Rotated(_head.GlobalTransform.Basis.X, -_head.GlobalTransform.Basis.GetEuler().X);
		Vector3 direction = (headFlattend * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();

		Transform3D cameraTransform = _head.GlobalTransform;
		cameraTransform.Basis = _frame.ViewDirection;
		_head.GlobalTransform = cameraTransform;
		if (!_frame.ComparePosition(GlobalTransform)) 
		{
			_desyncChecker.EmitSignal(DesyncChecker.SignalName.PlayerDesync);
			QueueFree();
		}
	}

	public void RecieveRecording(Recording recording) {
		_recording = recording;
		if (_recording is null) { return; }
		GlobalTransform = _recording.BeginPlayback();
	}

	public void MakeCurrent() {
		_head.MakeCurrent();
	}
}

