wusing Godot;
using System;

public partial class Character3d : CharacterBody3D
{
	public float speed = 5.0f;

	[Export]
	public float walkSpeed = 5.0f, mouseSense = 0.0075f, sprintSpeed = 10.0f, crouchSpeed = 3.0f, jumpVelocity = 4.5f, walkAcc = 5.0f;

	[Export]
	public float pitchMax = 0.01f, tiltMax = 0.0175f, tiltIntensity = 1.5f, tiltReturn = 3.5f, pCamFov = 90.0f;

	[Export]
	public float wallJumpFore = 5.0f, wallJumpVert = 2.0f, wallJumpSide = 7.0f, vaultVelocity = 5.5f;

	[Export]
	public int maxJumpCount = 3;

	public int jumpsTaken = 0;

	[Export]
	public Vector3 camMin = new Vector3(-0.99f,-1,-1), camMax = new Vector3(0.99f,1,1);

	

    public override void _Ready()
    {
        base._Ready();
		Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    /*
	private void EnterWorldFloor(){
		Position = new Vector3(0,10,0);
		Console.WriteLine("collided");
	}
	*/

    public override void _Process(double delta)
    {
        base._Process(delta);
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);
		
		if(@event is InputEventMouseMotion mouseMovement){
			RotateY(-mouseMovement.Relative.X * mouseSense);
			Node3D camPivot = GetNode<Node3D>("CamPivot"), handPivot = GetNode<Node3D>("HandPivotNode");
			camPivot.RotateX(-mouseMovement.Relative.Y * mouseSense);
			handPivot.RotateX(-mouseMovement.Relative.Y * mouseSense);
			//GD.Print(camPivot.Rotation.X);
			if(camPivot.Rotation.X > 1.5){
				camPivot.RotateX(1.5f - camPivot.Rotation.X);
			}
			else if(camPivot.Rotation.X < -1.5){
				camPivot.RotateX(-1.5f - camPivot.Rotation.X);
			}
			if(handPivot.Rotation.X > 1.5){
				handPivot.RotateX(1.5f - handPivot.Rotation.X);
			}
			else if(handPivot.Rotation.X < -1.5){
				handPivot.RotateX(-1.5f - handPivot.Rotation.X);
			}
		}
    }

    public override void _PhysicsProcess(double delta)
	{
		//Input.MouseMode = Input.MouseModeEnum.Captured;
		Vector3 velocity = Velocity;

		if(Input.IsActionPressed("sprint")){
			speed = sprintSpeed;
		}
		else if(Input.IsActionPressed("crouch")){
			speed = crouchSpeed;
		}
		else{
			speed = walkSpeed;
		}

		if(Input.IsActionJustPressed("reset")){
			Velocity = Vector3.Zero;
			Position = new Vector3(0,1,0);
		}

		if(Input.IsActionJustPressed("unlockMouse")){
			if(Input.MouseMode == Input.MouseModeEnum.Captured){
				Input.MouseMode = Input.MouseModeEnum.Visible;
			}
			else{
				Input.MouseMode = Input.MouseModeEnum.Captured;
			}
		}

		Vector2 inputDir = Input.GetVector("dirLeft", "dirRight", "dirFore", "dirBack");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		
		RayCast3D leftRay = GetNode<RayCast3D>("RayCastLeft"), rightRay = GetNode<RayCast3D>("RayCastRight"), frontRayD = GetNode<RayCast3D>("RayCastFrontD"), frontRayU = GetNode<RayCast3D>("RayCastFrontU");

		float vMagnitude = (float)Math.Sqrt(Velocity.X*Velocity.X + Velocity.Z * Velocity.Z);

		// Add the gravity and handle wall running.
		if (!IsOnFloor())
		{
			if(leftRay.IsColliding() && rightRay.IsColliding()){
				velocity += GetGravity() * (float)delta * (float)(1.10 - vMagnitude/sprintSpeed);
			}
			else if(leftRay.IsColliding()){
				velocity += GetGravity() * (float)delta * (float)(1.2 - vMagnitude/sprintSpeed);
				direction += Transform.Basis * new Vector3(-0.5f, 0, 0);
			}
			else if(rightRay.IsColliding()){
				velocity += GetGravity() * (float)delta * (float)(1.2 - vMagnitude/sprintSpeed);
				direction += Transform.Basis * new Vector3(0.5f, 0, 0);
			}
			else{
				velocity += GetGravity() * (float)delta;
			}
		}
		else{
			jumpsTaken = 0;
		}

		// Handle Jumps.
		if (Input.IsActionJustPressed("jump"))
		{
			//direction = Transform.Basis * direction * new Vector3(1.5f * inputDir.X, 0, inputDir.Y);
			if(IsOnFloor()){
				velocity.Y += jumpVelocity;
				jumpsTaken++;
			}
			else if(leftRay.IsColliding() && rightRay.IsColliding() && jumpsTaken <= maxJumpCount){
				velocity.Y = wallJumpVert;
				jumpsTaken++;
			}
			else if(leftRay.IsColliding() && jumpsTaken <= maxJumpCount){
				direction += Transform.Basis * new Vector3(wallJumpSide, 0, wallJumpFore*inputDir.X);
				velocity.Y = wallJumpVert;
				jumpsTaken++;
				//GD.Print("left jump");
			}
			else if(rightRay.IsColliding() && jumpsTaken <= maxJumpCount){
				direction += Transform.Basis * new Vector3(-wallJumpSide, 0, wallJumpFore*inputDir.X);
				velocity.Y = wallJumpVert;
				jumpsTaken++;
				//GD.Print("right jump");
			}
			else if(frontRayD.IsColliding() && frontRayU.IsColliding() && jumpsTaken <= maxJumpCount+1)
			{
				direction += Transform.Basis * new Vector3(0, 0, 5f);
				velocity.Y = jumpVelocity;
				jumpsTaken++;
			}

			if(frontRayD.IsColliding() && !frontRayU.IsColliding() && jumpsTaken <= maxJumpCount+1){
				velocity.Y = vaultVelocity;
				jumpsTaken++;
			}
		}

		float vY = velocity.Y;

		Camera3D pCam = GetNode<Camera3D>("CamPivot/PlayerCamera");
		Vector3 camRotation = Vector3.Zero;

		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * speed;
			velocity.Z = direction.Z * speed;
			camRotation.X = inputDir.Y*speed*pitchMax;
			camRotation.Z = -inputDir.X*speed*tiltMax;
			pCam.Rotation = pCam.Rotation.Lerp(camRotation,(float)(tiltIntensity*delta));
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, speed);
			pCam.Rotation = pCam.Rotation.Lerp(camRotation,(float)(tiltReturn*delta));
		}

		velocity = Velocity.Lerp(velocity,(float)(walkAcc*delta));

		
		
		if(velocity.X < 0.01 && velocity.X > -0.01){
			velocity.X = 0;
		}
		if(velocity.Z < 0.01 && velocity.Z > -0.01){
			velocity.Z = 0;
		}
		pCam.Fov = pCamFov + vMagnitude * 1.1f;
		velocity.Y = vY;
		Velocity = velocity;
		
		Label3D vLabel = GetNode<Label3D>("CamPivot/PlayerCamera/VelLabel");
		vLabel.Text = vMagnitude.ToString();

		MoveAndSlide();
	}
}
