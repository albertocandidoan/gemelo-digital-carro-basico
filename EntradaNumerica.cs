using Godot;
using System;

public partial class EntradaNumerica : SpinBox
{
	[Export] public string VariablePLC = "";

	public bool Modificado { get; private set; }

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");

		ValueChanged += _ => Modificado = true;
	}

	public void MarcarEnviado() => Modificado = false;
}
