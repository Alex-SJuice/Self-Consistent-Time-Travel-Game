using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export]public float Speed = 5.0f;
	[Export]public float JumpVelocity = 4.5f;
	[Export]public float CameraSensitivity = 0.005f;

	public static bool TimeTravel = false;

	private Node3D _neck;
	private Camera3D _head;
	private RayCast3D _raycast;
	public AnimationPlayer Flashbang;
	private Label _label;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_head = GetNode<Camera3D>("Neck/Camera3D");
		_neck = GetNode<Node3D>("Neck");
		_raycast = GetNode<RayCast3D>("Neck/Camera3D/RayCast3D");
		Flashbang = GetNode<AnimationPlayer>("AnimationPlayer");
		_label = GetNode<Label>("SubViewportContainer/SubViewport/Label");

		ProcessMode = Node.ProcessModeEnum.Pausable;
		_head.MakeCurrent();
		GlobalState.Instance.RegisterPlayer(this);

		if (TimeTravel)
		{
			DesyncChecker.Instance.PlayerDesync += DesyncFunc;
			TimeTravel = false;
			Flashbang.Play("Out of Portal");
		}

	}

	private void DesyncFunc()
	{
		_label.Visible = true;
	}

	public override void _ExitTree()
	{
		DesyncChecker.Instance.PlayerDesync -= DesyncFunc;
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		
		// Handle Jump.
		bool jumped = Input.IsActionJustPressed("pl_jump") && IsOnFloor();
		if (jumped)
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("pl_left", "pl_right", "pl_forward", "pl_backward");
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

		PlayerData data = new PlayerData(jumped, inputDir, _head.GlobalTransform.Basis, GlobalTransform, Velocity.Length() / 10.0 + 0.5);
		Recorder.Instance.AddPlayerFrame(new DataFrame(data, GlobalState.Instance.CurrentTime));

		_head.GetFrustum();
	}

	public override void _Input(InputEvent @event) {
		if (@event is InputEventMouseMotion motion)
		{
			_neck.RotateY(-motion.Relative.X * CameraSensitivity);
			_head.RotateX(-motion.Relative.Y * CameraSensitivity);

			Vector3 cameraOrientation = _head.Rotation;
			cameraOrientation.X = Mathf.Clamp(cameraOrientation.X, 
				Mathf.DegToRad(-90f), Mathf.DegToRad(90f));
			_head.Rotation = cameraOrientation;
		}
		if (@event.IsActionPressed("pl_interact") && _raycast.IsColliding())
		{
			var objectHit = _raycast.GetCollider();
			if (objectHit.HasMethod("Interact"))
			{
				objectHit.Call("Interact");
			}
		}
	}

	public void MakeCurrent() {
		_head.MakeCurrent();
	}
}

