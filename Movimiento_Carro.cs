using Godot;
using System;

public partial class Movimiento_Carro : Area2D
{
	[Export] public float Velocidad = 150f;   // píxeles/segundo

	public override void _PhysicsProcess(double delta)
	{
		float dir = 0;
		if (Input.IsKeyPressed(Key.Right)) dir = 1;
		if (Input.IsKeyPressed(Key.Left))  dir = -1;
		Position += new Vector2(dir * Velocidad * (float)delta, 0);
	}
}
