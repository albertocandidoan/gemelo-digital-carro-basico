using Godot;
using System;

public partial class Movimiento_Carro : Area2D
{
	[Export] public float Velocidad = 150f;   // píxeles/segundo

	// Variables públicas que utiliza Carro_Basico.cs con las salidas del PLC
	public bool MarchaDer;
	public bool MarchaIzq;
	
	public override void _PhysicsProcess(double delta)
	{
		float dir = 0;
		if (MarchaDer) dir = 1;
		if (MarchaIzq)  dir = -1;
		Position += new Vector2(dir * Velocidad * (float)delta, 0);
	}
}
