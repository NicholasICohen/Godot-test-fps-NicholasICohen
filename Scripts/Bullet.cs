using Godot;
using System;
using System.Numerics;
using System.Threading;

public partial class Bullet : StaticBody3D
{
	// Called when the node enters the scene tree for the first time.
	public Godot.Vector3 Velocity;
	public double rotationUpdate = 1f;

	[Export]
	public float InitialVel = 100f;

	public override void _Ready()
	{
		
	}

	public void Initialize(Godot.Vector3 spawnPos, Godot.Vector3 spawnVel, Godot.Vector3 parentVel){
		Position = spawnPos;
		Velocity = spawnVel * InitialVel + parentVel;
		if(Velocity.X > 0){
			Rotation = new Godot.Vector3(0f,-(float)Math.Atan(Velocity.Z/Velocity.X),1.5707f * Velocity.Normalized().Y);
		}
		else if(Velocity.X < 0){
			Rotation = new Godot.Vector3(0f,3.1415f - (float)Math.Atan(Velocity.Z/Velocity.X),1.5707f * Velocity.Normalized().Y);
		}
	}

	public void _LifetimeTimeout(){
		QueueFree();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{

		Velocity = Velocity - Velocity * 0.05f * (float)delta;
		Velocity = Velocity + new Godot.Vector3(0,-1f*(float)delta,0);
		MoveAndCollide(Velocity * (float)delta);
		rotationUpdate += delta;
		if(rotationUpdate > 0.25){
			rotationUpdate = 0;
			if(Velocity.X > 0){
				Rotation = new Godot.Vector3(0f,-(float)Math.Atan(Velocity.Z/Velocity.X),1.5707f * Velocity.Normalized().Y);
			}
			else if(Velocity.X < 0){
				Rotation = new Godot.Vector3(0f,3.1415f - (float)Math.Atan(Velocity.Z/Velocity.X),1.5707f * Velocity.Normalized().Y);
			}
		}
	}
}
