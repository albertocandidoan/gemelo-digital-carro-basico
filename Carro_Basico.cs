using Godot;
using System;
using TwinCAT.Ads;

public partial class Carro_Basico : Node2D
{
	private AdsClient _client;
	private bool _conectado;
	private double _tiempoComprobacion;

	private Movimiento_Carro _carro;
	private Sensor _sensorIzq;
	private Sensor _sensorDer;
	
	private Pulsador _pulsadorMarcha;   
	private Led _ledMarcha;             
	
	private Button _botonReconectar;
	private Label  _estadoConexion;
	
	// Salidas del PLC
	private uint _hMarchaIzq;
	private uint _hMarchaDer;
	private uint _hLamparaMarcha;
	
	// Entradas del PLC
	private uint _hFinalCarreraIzq;
	private uint _hFinalCarreraDer;
	private uint _hPulsadorMarcha;

	public override void _Ready()
	{
		_carro = GetNode<Movimiento_Carro>("Carro");
		_sensorIzq = GetNode<Sensor>("SensorIzq");
		_sensorDer = GetNode<Sensor>("SensorDer");
		
		_pulsadorMarcha  = GetNode<Pulsador>("%PulsadorMarcha");
		_ledMarcha       = GetNode<Led>("%LedMarcha");
		
		_botonReconectar = GetNode<Button>("%BotonReconectar");
		_estadoConexion  = GetNode<Label>("%EstadoConexion");
		
		_botonReconectar.Pressed += Conectar;
		Conectar();
	}
	
	private void Conectar()
	{
		Desconectar();
		try
		{
			_client = new AdsClient();
			_client.Connect(851);
			
			var estado = _client.ReadState();
			if (estado.AdsState != AdsState.Run)
				throw new System.Exception($"el PLC no está en Run ({estado.AdsState})");
				
			_hMarchaIzq = _client.CreateVariableHandle("MAIN.Carro.o_MarchaIzquierda");
			_hMarchaDer = _client.CreateVariableHandle("MAIN.Carro.o_MarchaDerecha");
			_hLamparaMarcha   = _client.CreateVariableHandle(_ledMarcha.VariablePLC);
		
			_hFinalCarreraIzq = _client.CreateVariableHandle(_sensorIzq.VariablePLC);
			_hFinalCarreraDer = _client.CreateVariableHandle(_sensorDer.VariablePLC);
			_hPulsadorMarcha  = _client.CreateVariableHandle(_pulsadorMarcha.VariablePLC);
				
			_conectado = true;
			ActualizarEstado();
			GD.Print("Conectado a TwinCAT");
		}
		catch (System.Exception e)
		{
			GD.PrintErr($"No se pudo conectar con el PLC: {e.Message}");
			Desconectar();
		}
	}
	
	private void Desconectar()
	{
		_conectado = false;
		_carro.MarchaIzq= false;
		_carro.MarchaDer = false;
		_ledMarcha.Encendido = false;
		
		if (_client != null)
		{
			try
			{
				if (_hMarchaIzq != 0)       _client.DeleteVariableHandle(_hMarchaIzq);
				if (_hMarchaDer != 0)       _client.DeleteVariableHandle(_hMarchaDer);
				if (_hLamparaMarcha != 0)   _client.DeleteVariableHandle(_hLamparaMarcha);
				if (_hFinalCarreraIzq != 0) _client.DeleteVariableHandle(_hFinalCarreraIzq);
				if (_hFinalCarreraDer != 0) _client.DeleteVariableHandle(_hFinalCarreraDer);
				if (_hPulsadorMarcha != 0)  _client.DeleteVariableHandle(_hPulsadorMarcha);
			}
			catch { }
			
			_client.Dispose();
			_client = null;
		}
		
		_hMarchaIzq = _hMarchaDer = _hLamparaMarcha = 0;
		_hFinalCarreraIzq = _hFinalCarreraDer = _hPulsadorMarcha = 0;
		ActualizarEstado();
	}
	
	private void ActualizarEstado()
	{
		_estadoConexion.Text = _conectado ? "PLC: conectado" : "PLC: sin conexión";
		_botonReconectar.Disabled = _conectado;   // Sólo se puede pulsar si no hay conexión
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_conectado) return;
		
		try
		{
			// Comprobar cada 0,5 s que el PLC sigue en Run
			_tiempoComprobacion += delta;
			if (_tiempoComprobacion >= 0.5)
			{
				_tiempoComprobacion = 0;
				var estado = _client.ReadState();
				if (estado.AdsState != AdsState.Run)
				{
					GD.PrintErr($"El PLC ha dejado de estar en Run ({estado.AdsState})");
					Desconectar();
					return;
				}
			}
			
			_carro.MarchaIzq = (bool)_client.ReadAny(_hMarchaIzq, typeof(bool));
			_carro.MarchaDer = (bool)_client.ReadAny(_hMarchaDer, typeof(bool));
			_ledMarcha.Encendido = (bool)_client.ReadAny(_hLamparaMarcha, typeof(bool));
		
			_client.WriteAny(_hFinalCarreraIzq, _sensorIzq.Activo);
			_client.WriteAny(_hFinalCarreraDer, _sensorDer.Activo);
			_client.WriteAny(_hPulsadorMarcha, _pulsadorMarcha.Activo);
		}
		catch (System.Exception e)
		{
			GD.PrintErr($"Conexión con el PLC perdida: {e.Message}");
			Desconectar();
		}
		
	}

	public override void _ExitTree()
	{
		Desconectar();
	}
}
