# Gemelo Digital Carro Básico

## Requisitos del Sistema

### Godot
* Godot Engine 4.7.2, versión .NET [Página oficial](https://godotengine.org/download/windows/) / [GitHub](https://github.com/godotengine/godot/releases)
* .NET SDK 8 (x64), versión 8.0.428 [Página oficial](https://dotnet.microsoft.com/es-es/download/dotnet) / [Versiones de .NET 8.0](https://dotnet.microsoft.com/es-es/download/dotnet/8.0)
* Conexión a internet en la primera compilación, para descargar automáticamente el paquete `Beckhoff.TwinCAT.Ads` declarado en el archivo `.csproj`

### TwinCAT
* TwinCAT 3.1 Build 4026, entorno de ingeniería XAE (incluye el XAE Shell, el runtime XAR y el router ADS). Descarga gratuita desde la web de Beckhoff (requiere registro) [Página oficial](ENLACE)
* TwinCAT Package Manager, instalador de TwinCAT 3.1 Build 4026 [Página oficial](ENLACE)
* Licencia de prueba de TwinCAT (7 días, gratuita y renovable). Se genera desde el propio TwinCAT
* PC compatible con el runtime local de tiempo real de TwinCAT. Puede no funcionar con Hyper-V o el aislamiento del núcleo de Windows (VBS) activos, o en una máquina virtual
* Proyecto del PLC `Carro_PLC`

## Instalación

### Godot + .NET SDK
1. Descargar e instalar el .NET SDK 8 (x64). Se recomienda la versión 8.0.428, que es la utilizada en el proyecto.
2. Comprobar la instalación en una terminal (cmd o PowerShell): `dotnet --list-sdks`. Debe aparecer una versión `8.x` o superior.

<p align="center">
<img width="454" alt="Salida de dotnet --list-sdks" src="https://github.com/user-attachments/assets/b61e643c-4c2c-4cf5-836c-c4149d29c87c" />
</p>

3. Descargar y descomprimir Godot 4.7.2 .NET en cualquier carpeta. No requiere instalación. En el enlace a GitHub pueden encontrarse las distintas versiones para descargar. **Importante**: el archivo descargado debe tener en el nombre el término `mono`. En caso contrario, no es la versión .NET de Godot y no podrá utilizar los archivos de código en `C#`.

<p align="center">
<img width="206" alt="Nombre del archivo de Godot .NET" src="https://github.com/user-attachments/assets/7f05feda-e955-41ce-abf3-aa3417c3dff1" />
</p>

4. Descargar el proyecto (zip de la última *Release*) y descomprimirlo.
5. Abrir Godot y, en el **Project Manager**, pulsar **Import** y seleccionar el archivo `project.godot` del proyecto.
6. Con el proyecto abierto, pulsar **Build** (icono del martillo, arriba a la derecha). La primera vez descarga las dependencias.

### TwinCAT
1. Descargar e instalar el **TwinCAT Package Manager**.
2. Desde el Package Manager, instalar **TwinCAT 3.1 Build 4026** con el entorno de ingeniería (XAE) y el runtime (XAR). Reiniciar el PC si lo solicita.
3. Abrir el archivo `.sln` del proyecto del PLC con el **TwinCAT XAE Shell**. Si avisa de que el proyecto se creó con otra versión (4024), aceptar abrirlo con la versión instalada.
4. Cambiar la plataforma de la solución a `TwinCAT RT (x64)`, desde el desplegable de la barra de herramientas o en *Build → Configuration Manager*.
5. Si el proyecto tiene dispositivos en *I/O → Devices*, desactivarlos (clic derecho → *Disable*).
6. Comprobar que las entradas del PLC (`i_*`, en *PlcTask Inputs*) **no están enlazadas** a hardware. Si lo están, las sobrescribiría el hardware y no se recibirían las señales de Godot.
7. Compilar el proyecto: *Build → Build Solution*. Debe terminar sin errores.

### Ejecución
1. En TwinCAT, seleccionar `<Local>` como sistema destino.
2. Pulsar **Activate Configuration**. Si solicita licencia, generar la licencia de prueba de 7 días. Aceptar el reinicio en **Run Mode** (icono verde).
3. En el proyecto PLC: **Login** (aceptar la descarga del programa) y **Start**.
4. En Godot, ejecutar el proyecto (**F5**). En el panel debe aparecer **"PLC: conectado"**. Si aparece **"PLC: sin conexión"**, comprobar que el PLC está en Run y pulsar **Reconectar**.

**Nota:** la conexión de Godot está configurada para el runtime **local** de TwinCAT (puerto ADS 851). El simulador UmRT no está soportado en esta versión.
