using Godot;
using System;

public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;
	public const float CameraSensitivity = 0.005f;

	private int UID = 0;
	private static int _nextUID = 0;
	private PlayerData _frame;

	private Node3D _neck;
	private Camera3D _head;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_head = GetNode<Camera3D>("Neck/Camera3D");
		_neck = GetNode<Node3D>("Neck");
		ProcessMode = Node.ProcessModeEnum.Pausable;
		UID = _nextUID;
		_nextUID++;
		_frame = null;
		_head.MakeCurrent();
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		if (UID != 0 && _frame is null) 
		{ 
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
			Velocity = velocity;
			MoveAndSlide();
			return; 
		}
		
		// Handle Jump.
		bool jumped = UID == 0 ? Input.IsActionJustPressed("pl_jump") && IsOnFloor() : _frame.Jump;
		if (jumped)
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = UID == 0 ? Input.GetVector("pl_left", "pl_right", "pl_forward", "pl_backward") : _frame.InputDirection;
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

		if (UID == 0) { 
			PlayerData data = new PlayerData(jumped, inputDir, _head.GlobalTransform.Basis);
			Recorder.AddPlayerFrame(new DataFrame(data, delta));
		} else {
			Transform3D cameraTransform = _head.GlobalTransform;
			cameraTransform.Basis = _frame.ViewDirection;
			_head.GlobalTransform = cameraTransform;
		}
	}

	public override void _Input(InputEvent @event) {
		if (UID != 0) { return; }
		if (@event is InputEventMouseMotion motion)
		{
			_neck.RotateY(-motion.Relative.X * CameraSensitivity);
			_head.RotateX(-motion.Relative.Y * CameraSensitivity);

			Vector3 cameraOrientation = _head.Rotation;
			cameraOrientation.X = Mathf.Clamp(cameraOrientation.X, 
				Mathf.DegToRad(-90f), Mathf.DegToRad(90f));
			_head.Rotation = cameraOrientation;
		}
	}

	public void RecievePlaybackFrame(DataFrame frame) {
		if (frame is null) 
		{
			_frame = null;
			return; 
		}
		if(frame.data.Type == DataType.PLAYER_DATA) {
			_frame = (PlayerData)frame.data;
		}
	}
}

