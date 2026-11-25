using Godot;
using System;
using TwinCAT.Ads;

public partial class Carro_Basico : Node2D
{
	private AdsClient _client;
	private Movimiento_Carro _carro;
	
	private uint _hMarchaIzq;
	private uint _hMarchaDer;

	public override void _Ready()
	{
		_carro = GetNode<Movimiento_Carro>("Carro");
		
		_client = new AdsClient();
		_client.Connect(851);
		_hMarchaIzq = _client.CreateVariableHandle("MAIN.Carro.o_MarchaIzquierda");
		_hMarchaDer = _client.CreateVariableHandle("MAIN.Carro.o_MarchaDerecha");
		GD.Print("Conectado a TwinCAT");
	}

	public override void _PhysicsProcess(double delta)
	{
		_carro.MarchaIzq = (bool)_client.ReadAny(_hMarchaIzq, typeof(bool));
		_carro.MarchaDer = (bool)_client.ReadAny(_hMarchaDer, typeof(bool));
	}

	public override void _ExitTree()
	{
		_client.DeleteVariableHandle(_hMarchaIzq);
		_client.DeleteVariableHandle(_hMarchaDer);
		_client.Dispose();
	}
}
