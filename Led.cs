using Godot;
using System;

public partial class Led : Panel
{
	[Export] public string VariablePLC = "";
	[Export] public Color ColorEncendido = Colors.LimeGreen;
	[Export] public Color ColorApagado   = new Color(0.1f, 0.2f, 0.1f);

	private StyleBoxFlat _estilo;
	private bool _encendido;

	public bool Encendido
	{
		get => _encendido;
		set
		{
			if (_encendido == value) return;
			_encendido = value;
			if (_estilo != null)
				_estilo.BgColor = _encendido ? ColorEncendido : ColorApagado;
		}
	}

	public override void _Ready()
	{
		if (string.IsNullOrEmpty(VariablePLC))
			GD.PrintErr($"{Name}: no tiene VariablePLC configurada");

		var estiloBase = GetThemeStylebox("panel") as StyleBoxFlat;
		if (estiloBase == null)
		{
			GD.PrintErr($"{Name}: falta un StyleBoxFlat en Theme Overrides");
			return;
		}

		_estilo = (StyleBoxFlat)estiloBase.Duplicate();
		AddThemeStyleboxOverride("panel", _estilo);
		_estilo.BgColor = ColorApagado;
	}
}
