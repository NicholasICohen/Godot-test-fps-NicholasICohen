using Godot;
using System;

public partial class Item : Node3D
{
	// Called when the node enters the scene tree for the first time.

	[Export]
	public PackedScene Projectile {get; set;}

	public bool TimerOn = true;

	public override void _Ready()
	{
	}

	public void _OnTimerTimeout(){
		TimerOn = true;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if(Input.IsActionJustPressed("lmb") && TimerOn){
			Bullet newBullet = Projectile.Instantiate<Bullet>();
			Node3D spawnNode = GetNode<Node3D>("SpawnerLocation");
			newBullet.Initialize(spawnNode.GlobalPosition,spawnNode.GlobalBasis * new Vector3(1,0,0),GetNode<Character3d>("../..").Velocity);
			GetNode<Node3D>("/root/World/ProjectileManager").AddChild(newBullet);
			GetNode<Timer>("Timer").Start();
			TimerOn = false;
		}
	}
}
