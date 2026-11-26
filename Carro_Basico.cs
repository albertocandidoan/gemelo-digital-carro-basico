using Godot;
using System;
using TwinCAT.Ads;

public partial class Carro_Basico : Node2D
{
	private AdsClient _client;
	private Movimiento_Carro _carro;
	private Sensor _sensorIzq;
	private Sensor _sensorDer;
	
	// Salidas del PLC
	private uint _hMarchaIzq;
	private uint _hMarchaDer;
	
	// Entradas del PLC
	private uint _hFinalCarreraIzq;
	private uint _hFinalCarreraDer;

	public override void _Ready()
	{
		_carro = GetNode<Movimiento_Carro>("Carro");
		_sensorIzq = GetNode<Sensor>("SensorIzq");
		_sensorDer = GetNode<Sensor>("SensorDer");
		
		_client = new AdsClient();
		_client.Connect(851);
		
		_hMarchaIzq = _client.CreateVariableHandle("MAIN.Carro.o_MarchaIzquierda");
		_hMarchaDer = _client.CreateVariableHandle("MAIN.Carro.o_MarchaDerecha");
		
		_hFinalCarreraIzq = _client.CreateVariableHandle(_sensorIzq.VariablePLC);
		_hFinalCarreraDer = _client.CreateVariableHandle(_sensorDer.VariablePLC);
		
		GD.Print("Conectado a TwinCAT");
	}

	public override void _PhysicsProcess(double delta)
	{
		_carro.MarchaIzq = (bool)_client.ReadAny(_hMarchaIzq, typeof(bool));
		_carro.MarchaDer = (bool)_client.ReadAny(_hMarchaDer, typeof(bool));
		
		_client.WriteAny(_hFinalCarreraIzq, _sensorIzq.Activo);
		_client.WriteAny(_hFinalCarreraDer, _sensorDer.Activo);
	}

	public override void _ExitTree()
	{
		_client.DeleteVariableHandle(_hMarchaIzq);
		_client.DeleteVariableHandle(_hMarchaDer);
		_client.DeleteVariableHandle(_hFinalCarreraIzq);
		_client.DeleteVariableHandle(_hFinalCarreraDer);
		_client.Dispose();
	}
}
