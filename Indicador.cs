using Godot;
using System;

public partial class Indicador : Label
{
	[Export] public string VariablePLC = "";
	[Export] public string Sufijo = "";			// Para valores como tiempo que tengan unidad de medida

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");
		SinDato();
	}

	public void Mostrar(object valor) => Text = $"{valor}{Sufijo}";
	public void SinDato() => Text = "—";
}
