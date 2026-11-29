using Godot;
using System;

public partial class Pulsador : Button
{
	[Export] public string VariablePLC = "";

	public bool Activo { get; private set; }

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");

		ButtonDown += () => Activo = true;
		ButtonUp   += () => Activo = false;
	}
}
