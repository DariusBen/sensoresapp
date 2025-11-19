using System.Threading.Channels;
using Sensores.Core.Interfaces;
using Sensores.Core.Entidades;

namespace Sensores.Core.Servicios;

//Aca va el core de la app. Donde procesa todo 
public  class ProcesadorSensores
{
    private readonly ILectorSensores _lectorSensores;
    private readonly ILectorEstadisticas _lectorEstadistica;
    private readonly IEnumerable<IArchivoSalida> _archivosSalida;
    private readonly IArchivoEstadisticas _ArchivoEstadisticas;

    public ProcesadorSensores(ILectorSensores lectorSensores, ILectorEstadisticas lectorEstadistica,
                              IEnumerable<IArchivoSalida> archivosSalida, IArchivoEstadisticas archivoEstadisticas)
    {
        _lectorSensores = lectorSensores;
        _lectorEstadistica = lectorEstadistica;
        _archivosSalida = archivosSalida;
        _ArchivoEstadisticas = archivoEstadisticas;
    }

    public async Task<EstadisticasSensores> ProcesarAsync(string pathOrigen, 
                                                          IList<string> formatosSeleccionados,
                                                          Dictionary<string, string> pathDestinoPorTipoArchivo,
                                                          string pathDestinoResumen,
                                                          CancellationToken cancellationToken = default)
    {

        ValidarParametros(pathOrigen, formatosSeleccionados, pathDestinoPorTipoArchivo, pathDestinoResumen);

        var escritoresSeleccionados = _archivosSalida.Where(e => formatosSeleccionados.Contains(e.TipoArchivo))
                                                     .ToList();

        var canales = CrearCanales(escritoresSeleccionados);

        var tareasEscritura = IniciarTareasGrabacionDeArchivos(escritoresSeleccionados, canales, pathDestinoPorTipoArchivo, cancellationToken);

        await foreach (var datosSensor in _lectorSensores.LeerAsync(pathOrigen, cancellationToken))
        {
            _lectorEstadistica.LeerDatosSensor(datosSensor);

            foreach (var canal in canales.Values)
            {
                await canal.Writer.WriteAsync(datosSensor, cancellationToken);
            }
        }

        foreach (var canal in canales.Values)
        {
            canal.Writer.Complete();
        }

        await Task.WhenAll(tareasEscritura);

        var estadisticas = _lectorEstadistica.ObtenerResumenSensores();

        await _ArchivoEstadisticas.EscribirAsync(estadisticas, pathDestinoResumen, cancellationToken);

        return estadisticas;
    }

    private static void ValidarParametros(string pathOrigen, IList<string> formatosSeleccionados, 
                                          Dictionary<string, string> pathDestinoPorTipoArchivo, string pathDestinoResumen)
    {
        if (string.IsNullOrWhiteSpace(pathOrigen))
            throw new ArgumentException("El Path de entrada es obligatorio.");

        if (!File.Exists(pathOrigen))
            throw new FileNotFoundException("No se encontró el archivo de entrada.");

        if (!formatosSeleccionados.Any())
            throw new ArgumentException("Debe seleccionarse al menos un formato de salida.");

        if (string.IsNullOrWhiteSpace(pathDestinoResumen))
            throw new ArgumentException("El Path de salida del resumen es obligatorio.");

    }

    private static Dictionary<string, Channel<DatosSensor>> CrearCanales(IEnumerable<IArchivoSalida> formatosDeSalida)
    {
        var canales = new Dictionary<string, Channel<DatosSensor>>();

        foreach (var formatoDeSalida in formatosDeSalida)
        {
            var canal = Channel.CreateUnbounded<DatosSensor>(new UnboundedChannelOptions
            {
                SingleWriter = true,
                SingleReader = true
            });

            canales[formatoDeSalida.TipoArchivo] = canal;
        }

        return canales;
    }

    private static List<Task> IniciarTareasGrabacionDeArchivos(IEnumerable<IArchivoSalida> archivosSalida,
                                                    Dictionary<string, Channel<DatosSensor>> canales,
                                                    Dictionary<string, string> pathDestinoPorTipoArchivo,
                                                    CancellationToken cancellationToken)
    {
        var tareas = new List<Task>();

        foreach (var archivo in archivosSalida)
        {
            var formato = archivo.TipoArchivo;

            tareas.Add(archivo.EscribirAsync(canales[formato].Reader, pathDestinoPorTipoArchivo[formato], cancellationToken));
        }

        return tareas;
    }
}
