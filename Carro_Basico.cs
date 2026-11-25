using Godot;
using System;
using TwinCAT.Ads;

public partial class Carro_Basico : Node2D
{
	private AdsClient _client;
	private uint _hContador, _hBool;

	public override void _Ready()
	{
		_client = new AdsClient();
		_client.Connect(851);
		_hContador = _client.CreateVariableHandle("GVL_Sim.nContador");
		_hBool     = _client.CreateVariableHandle("GVL_Sim.bDesdeGodot");
		GD.Print("Conectado a TwinCAT");
	}

	public override void _PhysicsProcess(double delta)
	{
		short contador = (short)_client.ReadAny(_hContador, typeof(short));
		GD.Print($"nContador = {contador}");

		bool pulsado = Input.IsKeyPressed(Key.Space);
		_client.WriteAny(_hBool, pulsado);
	}

	public override void _ExitTree()
	{
		_client.DeleteVariableHandle(_hContador);
		_client.DeleteVariableHandle(_hBool);
		_client.Dispose();
	}
}
