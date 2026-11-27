using Godot;
using System;

public partial class Sensor : Area2D
{
	[Export] public string VariablePLC = "";   // ruta ADS, se configura en el Inspector
	[Export] public Color ColorActivo   = Colors.LimeGreen;
	[Export] public Color ColorInactivo = Colors.LightGray;
	
	public bool Activo { get; private set; }
	
	private ColorRect _dibujo;

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");
			
		_dibujo = GetNode<ColorRect>("ColorRect");
		_dibujo.Color = ColorInactivo;
	}

	public override void _PhysicsProcess(double delta)
	{
		Activo = HasOverlappingAreas();
		_dibujo.Color = Activo ? ColorActivo : ColorInactivo;
	}
}
