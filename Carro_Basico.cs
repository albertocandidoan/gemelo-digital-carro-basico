using Godot;
using System;
using TwinCAT.Ads;

public partial class Carro_Basico : Node2D
{
	// Variables de conexión con PLC
	private AdsClient _client;
	private bool _conectado;
	private double _tiempoComprobacion;

	// Variables de elementos en GODOT
	private Movimiento_Carro _carro;
	private Sensor _sensorIzq;
	private Sensor _sensorDer;
	
	private Pulsador _pulsadorMarcha;   
	private Led _ledMarcha;
	private Led _ledIzq;
	private Led _ledDer;           
	
	private Button _botonReconectar;
	private Label  _estadoConexion;
	
	private EntradaNumerica _maniobrasTotales;
	private Indicador _maniobrasPendientes;
	private EntradaNumerica _tiempoEspera;
	private Indicador _tiempoPendiente;
	
	// Salidas del PLC
	private uint _hMarchaIzq;
	private uint _hMarchaDer;
	private uint _hLamparaMarcha;
	
	// Pseudosalidas del PLC
	private uint _hManiobrasPendientes;
	private uint _hTiempoPendiente;
	
	// Entradas del PLC
	private uint _hFinalCarreraIzq;
	private uint _hFinalCarreraDer;
	private uint _hPulsadorMarcha;
	
	// Pseudoentradas del PLC
	private uint _hManiobrasTotales;
	private uint _hTiempoEspera;

	public override void _Ready()
	{
		_carro = GetNode<Movimiento_Carro>("%Carro");
		_sensorIzq = GetNode<Sensor>("%SensorIzq");
		_sensorDer = GetNode<Sensor>("%SensorDer");
		
		_pulsadorMarcha  = GetNode<Pulsador>("%PulsadorMarcha");
		_ledMarcha       = GetNode<Led>("%LedMarcha");
		_ledIzq = GetNode<Led>("%LedIzq");
		_ledDer = GetNode<Led>("%LedDer");
		
		_botonReconectar = GetNode<Button>("%BotonReconectar");
		_estadoConexion  = GetNode<Label>("%EstadoConexion");
		
		_maniobrasTotales    = GetNode<EntradaNumerica>("%ManiobrasTotales");
		_maniobrasPendientes = GetNode<Indicador>("%ManiobrasPendientes");
		
		_tiempoEspera    = GetNode<EntradaNumerica>("%TiempoEspera");
		_tiempoPendiente = GetNode<Indicador>("%TiempoPendiente");
		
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
			
			// Salidas del PLC
			_hMarchaIzq = _client.CreateVariableHandle("MAIN.Carro.o_MarchaIzquierda");
			_hMarchaDer = _client.CreateVariableHandle("MAIN.Carro.o_MarchaDerecha");
			_hLamparaMarcha   = _client.CreateVariableHandle(_ledMarcha.VariablePLC);
			
			// Pseudosalidas del PLC
			_hManiobrasPendientes = _client.CreateVariableHandle(_maniobrasPendientes.VariablePLC);
			_hTiempoPendiente = _client.CreateVariableHandle(_tiempoPendiente.VariablePLC);

			// Entradas del PLC
			_hFinalCarreraIzq = _client.CreateVariableHandle(_sensorIzq.VariablePLC);
			_hFinalCarreraDer = _client.CreateVariableHandle(_sensorDer.VariablePLC);
			_hPulsadorMarcha  = _client.CreateVariableHandle(_pulsadorMarcha.VariablePLC);
			
			// Pseudoentradas del PLC
			_hManiobrasTotales = _client.CreateVariableHandle(_maniobrasTotales.VariablePLC);
			_hTiempoEspera    = _client.CreateVariableHandle(_tiempoEspera.VariablePLC);

			// Campos del PLC para Maniobras
			ushort totales = (ushort)_client.ReadAny(_hManiobrasTotales, typeof(ushort));
			_maniobrasTotales.SetValueNoSignal(totales);
			_maniobrasTotales.MarcarEnviado();
			
			// Campos del PLC para Tiempos
			uint esperaMs = (uint)_client.ReadAny(_hTiempoEspera, typeof(uint));
			_tiempoEspera.SetValueNoSignal(esperaMs / 1000.0);
			_tiempoEspera.MarcarEnviado();
			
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
		_ledIzq.Encendido = false;
		_ledDer.Encendido = false;
		_maniobrasPendientes.SinDato();
		_tiempoPendiente.SinDato();
		
		if (_client != null)
		{
			try
			{
				if (_hMarchaIzq != 0)       _client.DeleteVariableHandle(_hMarchaIzq);
				if (_hMarchaDer != 0)       _client.DeleteVariableHandle(_hMarchaDer);
				if (_hLamparaMarcha != 0)   _client.DeleteVariableHandle(_hLamparaMarcha);
				if (_hManiobrasPendientes != 0)   _client.DeleteVariableHandle(_hManiobrasPendientes);
				if (_hFinalCarreraIzq != 0) _client.DeleteVariableHandle(_hFinalCarreraIzq);
				if (_hFinalCarreraDer != 0) _client.DeleteVariableHandle(_hFinalCarreraDer);
				if (_hPulsadorMarcha != 0)  _client.DeleteVariableHandle(_hPulsadorMarcha);
				if (_hManiobrasTotales != 0)  _client.DeleteVariableHandle(_hManiobrasTotales);
				if (_hTiempoPendiente != 0) _client.DeleteVariableHandle(_hTiempoPendiente);
				if (_hTiempoEspera != 0)    _client.DeleteVariableHandle(_hTiempoEspera);
			}
			catch { }
			
			_client.Dispose();
			_client = null;
		}
		
		_hMarchaIzq = _hMarchaDer = _hLamparaMarcha = _hManiobrasPendientes = 0;
		_hFinalCarreraIzq = _hFinalCarreraDer = _hPulsadorMarcha = _hManiobrasTotales = 0;
		_hTiempoPendiente = _hTiempoEspera = 0;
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
			
			// PLC -> Godot
			_carro.MarchaIzq = (bool)_client.ReadAny(_hMarchaIzq, typeof(bool));
			_carro.MarchaDer = (bool)_client.ReadAny(_hMarchaDer, typeof(bool));
			_ledMarcha.Encendido = (bool)_client.ReadAny(_hLamparaMarcha, typeof(bool));
			_ledIzq.Encendido = _carro.MarchaIzq;
			_ledDer.Encendido = _carro.MarchaDer;
			ushort pendientes    = (ushort)_client.ReadAny(_hManiobrasPendientes, typeof(ushort));
			_maniobrasPendientes.Mostrar(pendientes);
			uint pendienteMs = (uint)_client.ReadAny(_hTiempoPendiente, typeof(uint));
			_tiempoPendiente.Mostrar($"{pendienteMs / 1000.0:0.000}");
			
			// Godot -> PLC
			_client.WriteAny(_hFinalCarreraIzq, _sensorIzq.Activo);
			_client.WriteAny(_hFinalCarreraDer, _sensorDer.Activo);
			_client.WriteAny(_hPulsadorMarcha, _pulsadorMarcha.Activo);
			
			if (_maniobrasTotales.Modificado)
			{
				_client.WriteAny(_hManiobrasTotales, (ushort)_maniobrasTotales.Value);
				_maniobrasTotales.MarcarEnviado();
			}
			
			if (_tiempoEspera.Modificado)
			{
				uint ms = (uint)System.Math.Round(_tiempoEspera.Value * 1000);
				_client.WriteAny(_hTiempoEspera, ms);
				_tiempoEspera.MarcarEnviado();
			}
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
