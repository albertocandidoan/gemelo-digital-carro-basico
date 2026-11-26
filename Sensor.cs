using Godot;
using System;

public partial class Sensor : Area2D
{
	[Export] public string VariablePLC = "";   // ruta ADS, se configura en el Inspector

	public bool Activo { get; private set; }

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");
	}

	public override void _PhysicsProcess(double delta)
	{
		Activo = HasOverlappingAreas();
		GetNode<ColorRect>("ColorRect").Color = Activo ? Colors.Green : Colors.Red;
	}
}
